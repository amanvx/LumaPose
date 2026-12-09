using System;
using System.IO;

partial class LumaPose
{
    void RememberPalette(string folder)
    {
        string file = Path.Combine(folder, "palette.txt");
        try
        {
            if (File.Exists(file)) dark = File.ReadAllText(file).Trim() != "warm";
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
        FormClosed += delegate {
            try
            {
                Directory.CreateDirectory(folder);
                File.WriteAllText(file, dark ? "blue" : "warm");
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        };
    }

    static void TestPalette()
    {
        string folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        using (var first = new LumaPose())
        {
            first.RememberPalette(folder);
            first.dark = false;
            first.OnFormClosed(new System.Windows.Forms.FormClosedEventArgs(
                System.Windows.Forms.CloseReason.UserClosing));
        }
        using (var second = new LumaPose())
        {
            second.RememberPalette(folder);
            if (second.dark) throw new Exception("Warm palette did not persist");
        }
        File.Delete(Path.Combine(folder, "palette.txt"));
        Directory.Delete(folder);
    }
}
