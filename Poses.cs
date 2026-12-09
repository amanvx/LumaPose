using System;
using System.IO;
using System.Globalization;
using System.Windows.Forms;

partial class LumaPose
{
    static readonly string settingsFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "LumaPose");
    static readonly CultureInfo invariant = CultureInfo.InvariantCulture;

    string EncodePose()
    {
        return (stick ? tx : x).ToString("R", invariant) + "|" +
               (stick ? ty : y).ToString("R", invariant) + "|" + string.Join(",", val);
    }

    bool ApplyPose(string data)
    {
        string[] parts = data.Split('|');
        double horizontal, vertical;
        if (parts.Length != 3 ||
            !double.TryParse(parts[0], NumberStyles.Float, invariant, out horizontal) ||
            !double.TryParse(parts[1], NumberStyles.Float, invariant, out vertical) ||
            !(Math.Abs(horizontal) <= 1 && Math.Abs(vertical) <= 1)) return false;
        string[] values = parts[2].Split(',');
        int[] next = new int[val.Length];
        if (values.Length != next.Length) return false;
        for (int i = 0; i < next.Length; i++)
            if (!int.TryParse(values[i], out next[i]) || next[i] < 0 || next[i] > 100) return false;
        val = next;
        tx = horizontal;
        ty = vertical;
        stick = true;
        sleep = false;
        act = -1;
        return true;
    }

    void PoseSlot(int slot, bool save)
    {
        string path = Path.Combine(settingsFolder, "pose-" + slot + ".txt");
        try
        {
            if (save)
            {
                Directory.CreateDirectory(settingsFolder);
                File.WriteAllText(path, EncodePose());
            }
            else if (!File.Exists(path) || !ApplyPose(File.ReadAllText(path)))
            {
                MessageBox.Show(this, "Save a pose in this slot first.", "LumaPose");
                return;
            }
            hints.Show("Pose " + slot + (save ? " saved" : " restored"), this, 20, 65, 1400);
        }
        catch (IOException ex) { MessageBox.Show(this, ex.Message, "LumaPose"); }
        catch (UnauthorizedAccessException ex) { MessageBox.Show(this, ex.Message, "LumaPose"); }
    }

    void EnablePoses()
    {
        var menu = new ContextMenuStrip();
        for (int i = 1; i <= 3; i++)
        {
            int slot = i;
            menu.Items.Add("Save pose " + i + "    Ctrl+" + i, null, delegate { PoseSlot(slot, true); });
            menu.Items.Add("Restore pose " + i + "    " + i, null, delegate { PoseSlot(slot, false); });
        }
        ContextMenuStrip = menu;
        KeyDown += (sender, e) => {
            int slot = e.KeyValue - (int)Keys.D0;
            if (slot >= 1 && slot <= 3 && !e.Alt && !e.Shift)
            {
                PoseSlot(slot, e.Control);
                e.SuppressKeyPress = true;
            }
        };
    }

    void TestPoses()
    {
        stick = true;
        tx = -.75;
        ty = .25;
        string pose = EncodePose();
        val[0] = 99;
        if (!ApplyPose(pose) || EncodePose() != pose || ApplyPose("NaN|0|1") ||
            ApplyPose(pose.Replace("75", "999")) || EncodePose() != pose)
            throw new Exception("Pose round-trip or input validation failed");
        stick = false;
        tx = ty = 0;
    }
}
