using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Diagnostics;
partial class LumaPose : Form
{
    Stopwatch clock = Stopwatch.StartNew();
    double T
    {
        get {
            return demoTime ?? clock.Elapsed.TotalSeconds;
        }
    }
    double start = -10, down = -1, last = -10, x, y, tx, ty, body;
    int act = -1;
    bool sleep, dark;
    string keys = "BDQWSTNHLOXKEZ";
    string[] names = ("Blink|Double blink|Wink left|Wink right|Smile|Tilt|Nod|Shake|Look " +
                      "around|Surprise|Squint|Think|Listen|Sleep / wake").Split('|');

    void Play(int i)
    {
        sleep = i == 13 && !sleep;
        act = i;
        start = T;
    }
    public LumaPose()
    {
        Text = "LumaPose";
        ClientSize = new Size(580, 680);
        MinimumSize = new Size(340, 420);
        DoubleBuffered = true;
        ResizeRedraw = true;
        KeyPreview = true;
        Setup();
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        MouseLeave += delegate
        {
            HoverAt(-500, 5000);
        };
        FormClosed += delegate
        {
            hints.Dispose();
            if (torso != null)
                torso.Dispose();
        };
        KeyDown += (o, e) =>
        {
            int i = keys.IndexOf((char)e.KeyValue);
            if (i >= 0 && !e.Modifiers.HasFlag(Keys.Control))
                Play(i);
        };

        var timer = new Timer { Interval = 16 };
        timer.Tick += delegate
        {
            if (down >= 0 && T - down > .55)
            {
                Play(12);
                down = -1;
            }
            Invalidate();
        };
        FormClosed += delegate
        {
            timer.Dispose();
        };
        timer.Start();
    }
    static float F(double v)
    {
        return (float)v;
    }
    static double S(double v)
    {
        return Math.Sin(v);
    }
    static double Pulse(double v)
    {
        return Math.Exp(-v * v);
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        Color bg = dark ? Color.Black : Color.FromArgb(250, 249, 247);
        g.Clear(bg);
        double t = T, a = t - start, p = a < 1.6 ? Math.Pow(S(Math.PI * a / 1.6), 2) : 0, b = S(breath),
               wave = p * S(10 * a);
        double u = (stick || follow && t - last < 4) ? tx : .16 * S(t * .83),
               v = (stick || follow && t - last < 4) ? ty : .09 * S(t * .61);
        if (act == 7)
            u += wave;
        if (act == 6)
            v += wave;
        if (act == 8)
            u += p * S(5 * a);
        if (act == 11)
        {
            u -= p;
            v -= p;
        }
        if (sleep)
        {
            u = 0;
            v = .65;
        }
        Animate(t, Clamp(u), Clamp(v), p);
        g.ScaleTransform(Unit, Unit);
        zoom = Math.Min((W - L - R) / 510f, Hgt / 720f) * (.65f + val[7] * .007f);
        head = Hgt * .39f;
        g.TranslateTransform(C, head);
        g.ScaleTransform(zoom, zoom);
        float dx = F(19 * x * (4 + val[9] * .12) / 10), dy = F(3 * b + 12 * y + 8 * rest - 3 * grin), h = F(body * 12);
        Torso(g, dx, h, dy);
        g.TranslateTransform(dx, dy);
        g.RotateTransform(F(4 * x + tilt + .65 * S(breath * .62) + 6 * rest));
        double yaw = x * (.029 + val[6] * .0004) * (4 + val[9] * .12), pitch = y * .026 * (4 + val[9] * .12);
        // Project the original sculpt's latitude rings and trace their convex hull.
        var pts = new System.Collections.Generic.List<PointF>();
        for (int i = 0; i <= 64; i++)
        {
            double Y = -.02 + .58 * Math.Cos(Math.PI * i / 64), q = (.13 - Y) / .73, j = Math.Max(0, q);
            j = j * j * (3 - 2 * j);
            double r = Math.Sqrt(Math.Max(0, 1 - Math.Pow(q < 0 ? -q * .73 / .43 : q, q < 0 ? 2 : 1.68)));
            for (int k = 0; k < 80; k++)
            {
                double f = k * Math.PI / 40, c = Math.Cos(f), X = .41 * r * S(f),
                       Z = -.045 + .19 * j + (c >= 0 ? .44 - .085 * j : .48 - .13 * j) * r * c;
                pts.Add(new PointF(F(200 * (X * Math.Cos(yaw) + Z * S(yaw))),
                                   F(200 * (-Y * Math.Cos(pitch) + (Z * Math.Cos(yaw) - X * S(yaw)) * S(pitch)))));
            }
        }
        pts.Sort((l, r) => l.X == r.X ? l.Y.CompareTo(r.Y) : l.X.CompareTo(r.X));
        var hull = new System.Collections.Generic.List<PointF>();
        for (int pass = 0; pass < 2; pass++)
        {
            int m = hull.Count;
            foreach (var z in pts)
            {
                while (hull.Count >= m + 2)
                {
                    var A = hull[hull.Count - 2];
                    var B = hull[hull.Count - 1];
                    if ((B.X - A.X) * (z.Y - A.Y) > (B.Y - A.Y) * (z.X - A.X))
                        break;
                    hull.RemoveAt(hull.Count - 1);
                }
                hull.Add(z);
            }
            hull.RemoveAt(hull.Count - 1);
            pts.Reverse();
        }
        using (var brush = new LinearGradientBrush(new Point(0, -114), new Point(0, 124), Color.White, Color.Black))
        {
            brush.InterpolationColors =
                new ColorBlend { Positions = new float[] { 0, .29f, .61f, .81f, 1 },
                                 Colors = dark ? new[] { Color.FromArgb(32, 58, 241), Color.FromArgb(50, 90, 249),
                                                         Color.FromArgb(79, 132, 249), Color.FromArgb(108, 159, 255),
                                                         Color.FromArgb(225, 249, 255) }
                                               : new[] { Color.FromArgb(161, 135, 222), Color.FromArgb(219, 102, 153),
                                                         Color.FromArgb(247, 97, 110), Color.Coral, Color.Gold } };
            var poly = hull.ToArray();
            g.FillPolygon(brush, poly);
            var saved = g.Save();
            using (var mask = new GraphicsPath())
            {
                mask.AddPolygon(poly);
                g.SetClip(mask);
                using (var shade = new LinearGradientBrush(new Point(-110, 0), new Point(110, 0), Color.Transparent,
                                                           Color.FromArgb(val[5], 0, 0, 30)))
                    g.FillPolygon(shade, poly);
                for (int n = 22; n > 0; n--)
                    using (var rim = new Pen(Color.FromArgb(n == 1 ? 90 : 4, 185, 225, 255), n))
                    {
                        rim.LineJoin = LineJoin.Round;
                        g.DrawPolygon(rim, poly);
                    }
            }
            g.Restore(saved);
        }
        foreach (int side in new[] { -1, 1 })
        {
            double blink = Pulse((t - blinkStart - .09) * 15);
            if (act == 0 || act == 1 || act == (side < 0 ? 2 : 3))
                blink = Math.Max(blink, Pulse((a - .18) * (act < 2 ? 13 : 5)));
            if (act == 1)
                blink += Pulse((a - .46) * 13);
            blink = Math.Max(blink, val[side < 0 ? 0 : 1] / 100.0);
            float open = F((1 - rest) * Math.Max(0, 1 - blink) * (1 + aperture));
            var state = g.Save();
            g.TranslateTransform(F(side * 33 * Math.Cos(yaw) + 74 * S(yaw) + 7 * gazeX),
                                 F(1 + 72 * S(pitch) + 6 * gazeY));
            g.RotateTransform(-side * 6);
            g.ScaleTransform((.55f + val[8] * .009f), (.55f + val[8] * .009f));
            using (var path = new GraphicsPath())
            {

                // Interpolate both eyelids continuously from an open dome to a smiling arc.
                float smile = F(grin * Math.Min(1, open * 3)), height = 2 + 12 * open * (1 - smile);
                float top = -height - 10 * smile, baseY = height * .45f + 5 * smile;
                path.AddBezier(-13, baseY, -13, top * 1.38f, 13, top * 1.38f, 13, baseY);
                path.AddBezier(13, baseY, 8, baseY - 16 * smile, -8, baseY - 16 * smile, -13, baseY);
                path.CloseFigure();
                for (int n = 36; n > 0; n--)
                    using (var pen = new Pen(Color.FromArgb(Byte(val[3] * .38 * Pulse(n / 16.0)), 225, 240, 255),
                                             n * (.25f + val[4] * .018f)) { LineJoin = LineJoin.Round })
                        g.DrawPath(pen, path);
                g.FillPath(Brushes.White, path);
            }
            g.Restore(state);
        }
        UI(g);
    }
    [STAThread]
    static void Main(string[] args)
    {
        SetProcessDPIAware();
        Application.EnableVisualStyles();
        using (var app = new LumaPose())
        {
            if (Array.IndexOf(args, "--test") >= 0) { app.TestPoses(); TestPalette(); }
            if (Array.IndexOf(args, "--test") >= 0)
            {
                double slow = 0, fast = 0, sv = 0, fv = 0;
                for (int frame = 0; frame < 30; frame++)
                    Spring(ref slow, ref sv, 1, 10, 1.0 / 30);
                for (int frame = 0; frame < 120; frame++)
                    Spring(ref fast, ref fv, 1, 10, 1.0 / 120);
                if (Math.Abs(slow - fast) > 1e-8 || slow < .99)
                    throw new Exception("Spring timing");
                int caption;
                int result = DwmGetWindowAttribute(app.Handle, 35, out caption, 4);
                System.IO.File.WriteAllText("caption-check.txt", app.captionStatus + " " + result + " " + caption);
                if (result == 0 && caption != 0)
                    throw new Exception("Caption");
                using (var bmp = new Bitmap(1120, 720)) for (int i = 0; i < 14; i++)
                {
                    app.Play(i);
                    app.dark = i % 2 == 0;
                    app.start -= .8;
                    using (var g = Graphics.FromImage(bmp)) app.OnPaint(new PaintEventArgs(g, app.ClientRectangle));
                    if (bmp.GetPixel(560, 280) == bmp.GetPixel(5, 100))
                        throw new Exception("Missing head");
                }
                app.right = true;
                app.OnMouseDown(new MouseEventArgs(MouseButtons.Left, 1, (int)((app.W - 90) * app.Unit), 135, 0));
                if (!app.stick || app.tx <= 0 || app.ty >= 0)
                    throw new Exception("Joystick");
                app.OnMouseDown(
                    new MouseEventArgs(MouseButtons.Left, 1, (int)Math.Round((app.W - 90) * app.Unit), 338, 0));
                if (Math.Abs(app.val[0] - 50) > 1)
                    throw new Exception("Slider");
                app.val[0] = 0;
                app.stick = false;
                app.dark = true;
                app.sleep = false;
                app.act = -1;
                app.left = app.right = true;
                app.ClientSize = new Size(1600, 950);
                using (var shot = new Bitmap(1600, 950))
                {
                    using (var g = Graphics.FromImage(shot)) app.OnPaint(new PaintEventArgs(g, app.ClientRectangle));
                    shot.Save("Preview.png");
                }
                app.CaptureFrame();
                return;
            }
            if (Array.IndexOf(args, "--demo") >= 0) { app.ExportDemo(); return; }
            app.RememberPalette(settingsFolder);
            app.EnablePoses();
            Application.Run(app);
        }
    }
}




