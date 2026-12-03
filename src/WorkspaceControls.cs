using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace VaumisDevLauncher
{
    // Preserve native Button semantics and keyboard access; paint only the visual surface.
    internal sealed class WorkspaceButton : Button
    {
        internal bool Dark=true;
        internal string Glyph="";
        private bool hover,pressed;
        private static GraphicsPath Rounded(Rectangle r,int radius)
        {
            int d=Math.Max(2,Math.Min(radius*2,Math.Min(r.Width,r.Height)));
            var p=new GraphicsPath();
            p.AddArc(r.X,r.Y,d,d,180,90);p.AddArc(r.Right-d,r.Y,d,d,270,90);
            p.AddArc(r.Right-d,r.Bottom-d,d,d,0,90);p.AddArc(r.X,r.Bottom-d,d,d,90,90);p.CloseFigure();
            return p;
        }
        private void DrawGlyph(Graphics g,Rectangle r,Color color)
        {
            if(String.IsNullOrEmpty(Glyph))return;
            var old=g.Save();
            try
            {
                g.TranslateTransform(r.X,r.Y);g.ScaleTransform(r.Width/20f,r.Height/20f);
                using(var p=new Pen(color,1.55f){StartCap=LineCap.Round,EndCap=LineCap.Round,LineJoin=LineJoin.Round})
                {
                    if(Glyph=="Home"){g.DrawLines(p,new[]{new Point(2,9),new Point(10,2),new Point(18,9)});g.DrawLines(p,new[]{new Point(4,8),new Point(4,18),new Point(16,18),new Point(16,8)});g.DrawRectangle(p,8,12,4,6);}
                    else if(Glyph=="Connection"){g.DrawArc(p,1,2,18,14,220,100);g.DrawArc(p,4,7,12,9,220,100);g.DrawEllipse(p,9,15,2,2);}
                    else if(Glyph=="Clients"){g.DrawRectangle(p,2,4,16,12);g.DrawLines(p,new[]{new Point(5,8),new Point(8,10),new Point(5,12)});g.DrawLine(p,10,12,15,12);}
                    else if(Glyph=="Settings"){g.DrawEllipse(p,4,4,12,12);g.DrawEllipse(p,8,8,4,4);for(int i=0;i<8;i++){double t=i*Math.PI/4;g.DrawLine(p,(float)(10+6*Math.Cos(t)),(float)(10+6*Math.Sin(t)),(float)(10+9*Math.Cos(t)),(float)(10+9*Math.Sin(t)));}}
                    else if(Glyph=="Launch"){g.DrawLines(p,new[]{new Point(5,3),new Point(16,10),new Point(5,17),new Point(5,3)});}
                    else if(Glyph=="Check"){g.DrawLines(p,new[]{new Point(3,10),new Point(8,15),new Point(17,5)});}
                }
            }
            finally{g.Restore(old);}
        }
        protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);hover=true;Invalidate();}
        protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);hover=false;pressed=false;Invalidate();}
        protected override void OnMouseDown(MouseEventArgs e){base.OnMouseDown(e);if(e.Button==MouseButtons.Left){pressed=true;Invalidate();}}
        protected override void OnMouseUp(MouseEventArgs e){base.OnMouseUp(e);pressed=false;Invalidate();}
        protected override void OnMouseCaptureChanged(EventArgs e){base.OnMouseCaptureChanged(e);if(!Capture){pressed=false;Invalidate();}}
        protected override void OnEnabledChanged(EventArgs e){base.OnEnabledChanged(e);hover=false;pressed=false;Invalidate();}
        public override Size GetPreferredSize(Size proposedSize)
        {
            Size native=base.GetPreferredSize(proposedSize);
            Size measured=TextRenderer.MeasureText(Text,Font);
            return new Size(Math.Max(native.Width,measured.Width+Padding.Horizontal+20+(String.IsNullOrEmpty(Glyph)?0:26)),Math.Max(native.Height,measured.Height+Padding.Vertical+12));
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            if(SystemInformation.HighContrast){base.OnPaint(e);return;}
            Color bg=Enabled?BackColor:Dark?Color.FromArgb(43,46,50):Color.FromArgb(225,221,213);
            if(Enabled&&(hover||pressed))bg=pressed?ControlPaint.Dark(bg,0.15f):Dark?ControlPaint.Light(bg,0.12f):ControlPaint.Dark(bg,0.06f);
            Color fg=Enabled?ForeColor:Dark?Color.FromArgb(157,166,176):Color.FromArgb(108,112,116);
            Color border=Enabled?FlatAppearance.BorderColor:Dark?Color.FromArgb(65,70,76):Color.FromArgb(194,190,182);
            if(Width<4||Height<4)return;
            e.Graphics.Clear(Parent==null?BackColor:Parent.BackColor);
            e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;
            using(var path=Rounded(new Rectangle(1,1,Width-3,Height-3),7))
            {
                using(var brush=new SolidBrush(bg))e.Graphics.FillPath(brush,path);
                if(FlatAppearance.BorderSize>0)using(var pen=new Pen(border))e.Graphics.DrawPath(pen,path);
            }
            bool rtl=RightToLeft==RightToLeft.Yes;
            if(Object.Equals(Tag,"nav-active"))
            {
                using(var mark=new SolidBrush(Dark?Color.FromArgb(86,198,199):Color.FromArgb(17,109,117)))e.Graphics.FillRectangle(mark,rtl?Width-4:1,7,3,Math.Max(1,Height-14));
            }
            Rectangle text=Rectangle.Inflate(ClientRectangle,-12,-2);
            if(!String.IsNullOrEmpty(Glyph))
            {
                DrawGlyph(e.Graphics,new Rectangle(rtl?Width-30:12,(Height-18)/2,18,18),fg);
                if(!rtl)text.X+=25;text.Width=Math.Max(0,text.Width-25);
            }
            TextFormatFlags flags=TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix;
            flags|=TextAlign==ContentAlignment.MiddleLeft?TextFormatFlags.Left:TextAlign==ContentAlignment.MiddleRight?TextFormatFlags.Right:TextFormatFlags.HorizontalCenter;
            if(RightToLeft==RightToLeft.Yes)flags|=TextFormatFlags.RightToLeft;
            TextRenderer.DrawText(e.Graphics,Text,Font,text,fg,flags);
            if(Focused&&ShowFocusCues&&Width>8&&Height>8)ControlPaint.DrawFocusRectangle(e.Graphics,Rectangle.Inflate(ClientRectangle,-4,-4),fg,bg);
        }
    }
    internal sealed class WorkspaceCard : TableLayoutPanel
    {
        internal bool Dark=true;
        internal WorkspaceCard(){DoubleBuffered=true;}
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if(SystemInformation.HighContrast||Width<3||Height<3)return;
            using(var pen=new Pen(Dark?Color.FromArgb(52,56,62):Color.FromArgb(215,209,199)))
                e.Graphics.DrawRectangle(pen,0,0,Width-1,Height-1);
        }
    }
    internal sealed class WorkspaceCombo : ComboBox
    {
        internal bool Dark=true;
        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            // The drop-down remains the native accessible list; paint only its closed arrow.
            if(m.Msg!=0x000F||!Dark||SystemInformation.HighContrast||!IsHandleCreated||Width<24||Height<10)return;
            using(Graphics g=Graphics.FromHwnd(Handle))
            {
                int w=SystemInformation.VerticalScrollBarWidth;
                Rectangle r=new Rectangle(Width-w-2,2,w,Height-4);
                using(var brush=new SolidBrush(Color.FromArgb(51,55,60)))g.FillRectangle(brush,r);
                int x=r.Left+r.Width/2,y=r.Top+r.Height/2;
                using(var pen=new Pen(Color.FromArgb(207,214,220),1.5f))
                    g.DrawLines(pen,new[]{new Point(x-4,y-2),new Point(x,y+2),new Point(x+4,y-2)});
            }
        }
    }
    internal sealed class WorkspaceProgress : Control
    {
        internal int Minimum,Maximum=6,Value;
        internal WorkspaceProgress(){SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer,true);AccessibleRole=AccessibleRole.ProgressBar;}
        protected override void OnPaint(PaintEventArgs e)
        {
            Color bg=SystemInformation.HighContrast?SystemColors.Control:BackColor;
            Color fill=SystemInformation.HighContrast?SystemColors.Highlight:ForeColor;
            int steps=Math.Max(1,Maximum-Minimum);
            int gap=3,available=Math.Max(0,Width-gap*(steps-1));
            using(var empty=new SolidBrush(bg))
            using(var complete=new SolidBrush(fill))
            {
                for(int i=0;i<steps;i++)
                {
                    int start=i*available/steps+i*gap,end=(i+1)*available/steps+i*gap;
                    int x=RightToLeft==RightToLeft.Yes?Width-end:start;
                    e.Graphics.FillRectangle(i<Value-Minimum?complete:empty,x,0,end-start,Height);
                }
            }
        }
    }
}
