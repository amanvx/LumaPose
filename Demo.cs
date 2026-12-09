using System;
using System.Drawing;
using System.Windows.Forms;
partial class LumaPose
{
    double? demoTime;
    void ExportDemo()
    {
        ClientSize = new Size(1280,720);
        System.IO.Directory.CreateDirectory("frames");
        using(var frame = new Bitmap(1280,720))
        using(var g = Graphics.FromImage(frame))
        using(var title = new Font("Segoe UI",27,FontStyle.Bold))
        using(var text = new Font("Segoe UI",15))
        for(int i=0;i<540;i++)
        {
            double t=i/30.0;
            demoTime=t;
            left=t>=3 && t<8;
            right=t>=8 && t<12;
            dark=t<12 || t>=15;
            stick=true;
            tx=.66*Math.Sin(t*1.6);
            ty=.36*Math.Cos(t*1.9);
            if(i==26)Play(2);
            if(i==90)Play(4);
            if(i==142)Play(5);
            if(i==192)Play(9);
            if(i==360)Play(6);
            if(i==465)Play(4);
            val[3]=right?(int)(50+49*Math.Sin(t*2)):75;
            g.ResetTransform();
            OnPaint(new PaintEventArgs(g,ClientRectangle));
            g.ResetTransform();
            int x=left?340:52;
            string label=t<3?"A little character for Windows":t<8?"14 keyboard gestures":t<12?"Pose the head and tune the glow":t<15?"Switch to the warm palette":"Move the pointer. Say hello.";
            Brush ink=dark?Brushes.White:Brushes.Black;
            g.DrawString("LumaPose",title,ink,x,592);
            g.DrawString(label,text,ink,x+2,646);
            frame.Save("frames/"+i.ToString("D4")+".png");
        }
    }
}
