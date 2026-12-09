using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;

partial class LumaPose
{
    [DllImport("dwmapi.dll")]
    static extern int DwmSetWindowAttribute(IntPtr window, int attribute, ref int value, int bytes);
    [DllImport("dwmapi.dll")]
    static extern int DwmGetWindowAttribute(IntPtr window, int attribute, out int value, int bytes);

    [DllImport("user32.dll")]
    static extern bool PrintWindow(IntPtr handle, IntPtr dc, uint flags);
    void CaptureFrame()
    {
        StartPosition = FormStartPosition.Manual;
        Location = new Point(-12000, -12000);
        ShowInTaskbar = false;
        Show();
        Update();
        Application.DoEvents();
        using (var image = new Bitmap(Width, Height))
        {
            using (var graphics = Graphics.FromImage(image))
            {
                var dc = graphics.GetHdc();
                try
                {
                    PrintWindow(Handle, dc, 2);
                }
                finally
                {
                    graphics.ReleaseHdc(dc);
                }
            }
            image.Save("Window.png");
        }
        Hide();
    }
    int captionStatus;
    void Caption(int attribute, int value)
    {
        int status = DwmSetWindowAttribute(Handle, attribute, ref value, sizeof(int));
        if (attribute == 35)
            captionStatus = status;
    }
    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        Caption(19, 1);
        Caption(20, 1);
        Caption(35, 0);
        Caption(36, 0xffffff);
        Caption(34, 0x202020);
    }

    double previous, vx, vy, gazeX, gazeY, rest, grin, tilt, aperture, breath;
    double nextBlink = 2.7, blinkStart = -5;
    readonly Random random = new Random();
    readonly double[] hover = new double[19];
    readonly ToolTip hints = new ToolTip { InitialDelay = 350, ReshowDelay = 80 };
    int hot = -1;
    static double Ease(double current, double target, double speed, double dt)
    {
        return target + (current - target) * Math.Exp(-speed * dt);
    }
    // Analytic critically damped spring keeps motion consistent across frame rates.
    static void Spring(ref double position, ref double velocity, double target, double speed, double dt)
    {
        double delta = position - target, impulse = velocity + speed * delta, decay = Math.Exp(-speed * dt);
        position = target + (delta + impulse * dt) * decay;
        velocity = (velocity - speed * impulse * dt) * decay;
    }
    void Animate(double t, double u, double v, double amount)
    {
        double dt = Math.Max(0, Math.Min(.09, t - previous));
        previous = t;
        if (t >= nextBlink)
        {
            blinkStart = t;
            nextBlink = t + 2.6 + random.NextDouble() * 3.9;
        }
        rest = Ease(rest, sleep ? 1 : 0, 6, dt);
        breath += dt * (1.55 - .55 * rest);
        gazeX = Ease(gazeX, u, 22, dt);
        gazeY = Ease(gazeY, v, 22, dt);
        Spring(ref x, ref vx, u, 10, dt);
        Spring(ref y, ref vy, v, 10, dt);
        body = Ease(body, x, 3, dt);
        tilt = Ease(tilt, (act == 5 ? 22 : act == 12 ? -17 : act == 11 ? 12 : 0) * amount, 10, dt);
        aperture = Ease(aperture, (act == 9 ? .58 : act == 10 ? -.8 : 0) * amount, 15, dt);
        grin = Ease(grin, Math.Max(val[2] * .01, act == 4 ? amount : 0), 13, dt);
        for (int i = 0; i < hover.Length; i++)
            hover[i] = Ease(hover[i], hot == i ? 1 : 0, 18, dt);
    }
    void HoverAt(int px, int py)
    {
        int id = -1;
        if (py < 54)
        {
            if (px < 126)
                id = 0;
            else if (px > W - 126)
                id = 1;
            else if (Math.Abs(px - C) < 62)
                id = px < C - 20 ? 2 : px > C + 20 ? 4 : 3;
        }
        else if (px < L)
            foreach (var row in rows)
                if (Math.Abs(py - row.Key) < 17)
                    id = 5 + row.Value;
        if (id == hot)
            return;
        hot = id;
        Cursor = id >= 0 ? Cursors.Hand : Cursors.Default;
        string[] tips = { "Gestures (F1)", "Inspector (F2)", "Switch light or dark", "Toggle pointer tracking",
                          "Listen gesture (E)" };
        hints.SetToolTip(this, id < 0 ? "" : id < 5 ? tips[id] : names[id - 5] + " (" + keys[id - 5] + ")");
    }
    void Highlight(Graphics g, int id, int x, int y, int width, int height)
    {
        int opacity = (int)(hover[id] * 52);
        if (hot == id && MouseButtons == MouseButtons.Left)
            opacity = 88;
        if (opacity > 0)
            Box(g, Color.FromArgb(opacity, 139, 189, 255), x, y, width, height, 10);
    }
}

