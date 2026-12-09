using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
partial class LumaPose
{
    float Unit
    {
        get {
            return ClientSize.Width >= 1250 ? 1.3f : 1.12f;
        }
    }
    int W
    {
        get {
            return (int)(ClientSize.Width / Unit);
        }
    }
    int Hgt
    {
        get {
            return (int)(ClientSize.Height / Unit);
        }
    }
    bool left, right, follow = true, stick;
    int scroll, ls, drag = -1;
    int[] val = { 0, 0, 0, 75, 50, 0, 35, 50, 50, 50 };
    string[] labels =
        "lEyeBlink rEyeBlink smileEyes glow glowWidth shading perspective size eyeSize movement".Split(' ');
    int L
    {
        get {
            return left ? 205 : 0;
        }
    }
    int R
    {
        get {
            return right ? 270 : 0;
        }
    }
    int C
    {
        get {
            return (W + L - R) / 2;
        }
    }
    int Y(int i)
    {
        return 281 + i * 53 + (i >= 3 ? 29 : 0) + (i >= 5 ? 29 : 0) - scroll;
    }
    double Clamp(double d)
    {
        return Math.Max(-1, Math.Min(1, d));
    }
    void Setup()
    {
        Text = "LumaPose";
        dark = true;
        FormBorderStyle = FormBorderStyle.Sizable;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1120, 720);
        MinimumSize = new Size(620, 460);
        BackColor = Color.Black;
        Resize += delegate
        {
            if (W < 870 && left && right)
                left = false;
        };
        KeyDown += (o, e) =>
        {
            if (e.KeyCode == Keys.Escape)
            {
                left = right = false;
            }
            if (e.KeyCode == Keys.F11)
                Max();
            if (e.KeyCode == Keys.F1)
                left = !left;
            if (e.KeyCode == Keys.F2)
                right = !right;
            if (W < 870 && left && right)
            {
                if (e.KeyCode == Keys.F1)
                    right = false;
                else
                    left = false;
            }
        };
        MouseWheel += (o, e) =>
        {
            if (right && e.X / Unit > W - R)
                scroll = Math.Max(0, Math.Min(Math.Max(0, 940 - Hgt), scroll - e.Delta / 2));
            else
                ls = Math.Max(0, Math.Min(Math.Max(0, 780 - Hgt), ls - e.Delta / 2));
        };
        MouseDown += (o, e) =>
        {
            if (e.Button != MouseButtons.Left) return;
            int X = (int)(e.X / Unit), H = (int)(e.Y / Unit);
            if (H < 54)
            {
                if (X < 126)
                {
                    left = !left;
                    if (W < 870 && left)
                        right = false;
                }
                else if (X > W - 126)
                {
                    right = !right;
                    if (W < 870 && right)
                        left = false;
                }
                else if (Math.Abs(X - C) < 62)
                {
                    if (X < C - 20)
                        dark = !dark;
                    else if (X > C + 20)
                        Play(12);
                    else
                    {
                        follow = !follow;
                        stick = false;
                    }
                }
                else if (e.Clicks == 2)
                    Max();
                else
                {
                    ReleaseCapture();
                    SendMessage(Handle, 161, 2, 0);
                }
                return;
            }
            if (X < L)
            {
                foreach (var pair in rows)
                    if (Math.Abs(H - pair.Key) < 17)
                        Play(pair.Value);
                return;
            }
            if (X >= W - R)
            {
                if (H + scroll < 245)
                {
                    drag = 10;
                    stick = true;
                }
                else
                    for (int i = 0; i < 10; i++)
                        if (Math.Abs(H - Y(i) - 21) < 22)
                            drag = i;
                if (H + scroll > 870)
                {
                    val = new[] { 0, 0, 0, 75, 50, 0, 35, 50, 50, 50 };
                    stick = false;
                    tx = ty = 0;
                }
                MoveInput(X, H);
                return;
            }
            down = T;
            if (e.Clicks == 2)
            {
                Play(2);
                down = -1;
            }
            MoveInput(X, H);
        };
        MouseMove += (o, e) => HoverAt((int)(e.X / Unit), (int)(e.Y / Unit));
        MouseMove += (o, e) => MoveInput((int)(e.X / Unit), (int)(e.Y / Unit));
        MouseUp += (o, e) =>
        {
            if (down >= 0 && T - down < .55 && Math.Abs(e.X / Unit - C) < 85 * zoom &&
                Math.Abs(e.Y / Unit - head) < 122 * zoom)
                Play(sleep ? 13 : 4);
            down = -1;
            drag = -1;
        };
    }
    float zoom, head;
    void MoveInput(int X, int H)
    {
        if (drag == 10)
        {
            tx = Clamp((X - W + 135) / 65.0);
            ty = Clamp((H + scroll - 154) / 65.0);
        }
        else if (drag >= 0)
            val[drag] = (int)Math.Round(50 + 50 * Clamp((X - W + 90) / 61.0));
        else if (follow && !stick && X > L && X < W - R && H > 54)
        {
            tx = Clamp((X - C) * 2.0 / (W - L - R));
            ty = Clamp((H - head) * 2.0 / Hgt);
            last = T;
        }
    }
    void Max()
    {
        WindowState = WindowState == FormWindowState.Maximized ? FormWindowState.Normal : FormWindowState.Maximized;
    }
    [System.Runtime.InteropServices.DllImport("user32")]
    static extern bool ReleaseCapture();
    [System.Runtime.InteropServices.DllImport("user32")]
    static extern IntPtr SendMessage(IntPtr h, int m, int w, int l);
    [System.Runtime.InteropServices.DllImport("user32")]
    static extern bool SetProcessDPIAware();

    System.Collections.Generic.Dictionary<int, int> rows = new System.Collections.Generic.Dictionary<int, int>();
    static Color Gray(int n)
    {
        return Color.FromArgb(n, n, n);
    }
    static Color blue = Color.FromArgb(99, 157, 255);
    void Box(Graphics g, Color c, float x, float y, float w, float h, float d)
    {
        using (var path = new GraphicsPath()) using (var br = new SolidBrush(c))
        {
            path.AddArc(x, y, d, d, 180, 90);
            path.AddArc(x + w - d, y, d, d, 270, 90);
            path.AddArc(x + w - d, y + h - d, d, d, 0, 90);
            path.AddArc(x, y + h - d, d, d, 90, 90);
            path.CloseFigure();
            g.FillPath(br, path);
        }
    }
    void Txt(Graphics g, string s, int x, int y, Color c, float size = 15, string face = "Segoe UI")
    {
        using (var f = new Font(face, size, GraphicsUnit.Pixel)) using (var b = new SolidBrush(c))
            g.DrawString(s, f, b, x, y);
    }
    void UI(Graphics g)
    {
        g.ResetTransform();
        g.ScaleTransform(Unit, Unit);
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        Color white = Gray(248), muted = Gray(164);
        rows.Clear();
        if (left)
        {
            g.FillRectangle(Brushes.Black, 0, 0, L, Hgt);
            Box(g, Gray(19), 0, 0, L, Hgt, 2);
            int yy = 66 - ls;
            foreach (int i in new[] { -1, 0, 1, 2, 3, 10, -2, 4, 9, 11, 12, -3, 5, 6, 7, 8, -4, 13 })
            {
                if (i < 0)
                {
                    Txt(g, new[] { "Eyes", "Expressions", "Head", "State" }[-i - 1], 15, yy, muted, 12);
                    yy += 30;
                    continue;
                }
                rows[yy + 8] = i;
                Highlight(g, i + 5, 8, yy - 6, 188, 32);
                if (act == i && (sleep || T - start < 1.6))
                    Box(g, Gray(49), 8, yy - 6, 188, 30, 14);
                Txt(g, "◉◍◒◓☺↶↕↔◎!◐…♪☾".Substring(i, 1), 17, yy - 4, blue, 19, "Segoe UI Symbol");
                Txt(g, i == 13 && sleep ? "Wake" : names[i], 46, yy, white);
                Txt(g, keys[i].ToString(), 177, yy, muted, 12);
                yy += 39;
                if (i == 10 || i == 12 || i == 8)
                    yy += 15;
            }
            Box(g, Gray(19), 0, 0, L, 54, 2);
        }
        if (right)
        {
            int a = W - R;
            Box(g, Gray(23), a, 0, R, Hgt, 2);
            Txt(g, "Joystick", a + 17, 58 - scroll, muted);
            Box(g, Gray(51), a + 10, 80 - scroll, 250, 159, 18);
            Box(g, Gray(69), a + 60, 79 - scroll, 150, 150, 36);
            using (var pen = new Pen(Gray(145)) { DashStyle = DashStyle.Dash })
            {
                g.DrawLine(pen, a + 70, 154 - scroll, a + 200, 154 - scroll);
                g.DrawLine(pen, a + 135, 89 - scroll, a + 135, 219 - scroll);
            }
            Box(g, blue, a + 124 + F(stick ? 65 * tx : 0), 143 - scroll + F(stick ? 65 * ty : 0), 22, 22, 22);
            for (int i = 0; i < 10; i++)
            {
                int y = Y(i);
                if (i == 0 || i == 3 || i == 5)
                    Txt(g, i == 0 ? "Eyes" : i == 3 ? "Glow" : "Render", a + 17, y - 30, muted);
                Box(g, Gray(34), a + 10, y - 6, 250, 52, 12);
                Txt(g, labels[i], a + 19, y, white, 14, "Consolas");
                Txt(g, val[i].ToString(), a + 222, y, muted, 13);
                int k = a + 119 + val[i] * 122 / 100;
                Box(g, Gray(85), a + 119, y + 19, 122, 5, 5);
                if (k > a + 122)
                    Box(g, blue, a + 119, y + 19, k - a - 119, 5, 4);
                Box(g, white, k - 10, y + 11, 21, 21, 21);
            }
            Txt(g, "Reset controls", a + 18, 884 - scroll, blue);
            Box(g, Gray(23), a, 0, R, 54, 2);
            Box(g, Gray(115), W - 7, 56 + scroll * (Hgt - 60) / 940, 3, Math.Min(Hgt - 60, (Hgt - 60) * Hgt / 940), 3);
        }
        foreach (int z in new[] { 10, W - 120 })
        {
            bool active = z == 10 ? left : right;
            Box(g, active ? Color.FromArgb(31, 65, 103) : Gray(30), z, 7, 110, 42, 10);
            Highlight(g, z == 10 ? 0 : 1, z, 7, 110, 42);
            g.DrawRectangle(Pens.White, z + 12, 21, 16, 14);
            int k = z + (z == 10 ? 17 : 23);
            g.DrawLine(Pens.White, k, 21, k, 35);
            Txt(g, z == 10 ? "Gestures" : "Inspector", z + 34, 17, white, 15);
        }
        Box(g, Gray(27), C - 60, 7, 120, 42, 10);
        for (int k = 0; k < 3; k++)
            Highlight(g, k + 2, C - 58 + k * 40, 10, 36, 36);
        Txt(g, dark ? "☼" : "☾", C - 52, 12, white, 22, "Segoe UI Symbol");
        using (var pen = new Pen(follow && !stick ? blue : white, 1.6f))
        {
            g.DrawEllipse(pen, C - 10, 22, 20, 12);
            g.DrawEllipse(pen, C - 3, 25, 6, 6);
        }
        using (var pen = new Pen(white, 1.6f))
        {
            g.DrawArc(pen, C + 34, 19, 13, 14, 150, 241);
            g.DrawBezier(pen, C + 46, 30, C + 40, 33, C + 41, 42, C + 34, 35);
            g.DrawArc(pen, C + 37, 23, 6, 8, 160, 220);
        }
    }
}


