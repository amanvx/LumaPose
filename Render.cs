using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
partial class LumaPose
{
    Bitmap torso;
    bool night;
    int Byte(double v)
    {
        return (int)Math.Max(0, Math.Min(255, v));
    }
    void Torso(Graphics g, float dx, float h, float dy)
    {
        if (torso == null || night != dark)
        {
            if (torso != null)
                torso.Dispose();
            night = dark;
            torso = new Bitmap(960, 800);
            int[] pixels = new int[960 * 800];
            for (int j = 0; j < 800; j++)
            {
                double y = j * .5 + 48, t = Math.Max(0, y - 142),
                       w = 44 + 4 * Math.Pow(Math.Min(1, y / 142), 4) + 169 * (1 - Math.Exp(-Math.Pow(t / 66, 1.58)));
                for (int i = 0; i < 960; i++)
                {
                    double x = Math.Abs(i - 480) * .5, edge = 1 + 16 * Pulse((y - 260) / 59),
                           alpha = Math.Max(0, Math.Min(1, .5 + (w - x) / edge)) *
                                   Math.Exp(-Math.Pow(Math.Max(0, y - 253 + x * x * .00032) / 83, 2));
                    double hot = Math.Min(1, 1.22 * Pulse(x / 47) * Pulse((y - 179) / 76)), side = Math.Min(1, x / 165),
                           a = Pulse(x / 85);
                    double r = dark ? 18 + 17 * a + 191 * hot : 255 - 85 * side,
                           b = dark ? 215 + 40 * a : 57 + 165 * side + 50 * (1 - hot),
                           v = dark ? 44 + 32 * a + 164 * hot : 134 + 66 * hot;
                    pixels[j * 960 + i] = (Byte(alpha * 255) << 24) | (Byte(r) << 16) | (Byte(v) << 8) | Byte(b);
                }
            }
            var data = torso.LockBits(new Rectangle(0, 0, 960, 800), System.Drawing.Imaging.ImageLockMode.WriteOnly,
                                      torso.PixelFormat);
            System.Runtime.InteropServices.Marshal.Copy(pixels, 0, data.Scan0, pixels.Length);
            torso.UnlockBits(data);
        }
        var state = g.Save();
        g.TranslateTransform(dx, dy * .45f);
        using (var m = new Matrix(1, 0, (h - dx) / 220, 1, 0, 0)) g.MultiplyTransform(m);
        g.DrawImage(torso, -240, 48, 480, 400);
        g.Restore(state);
    }
}

