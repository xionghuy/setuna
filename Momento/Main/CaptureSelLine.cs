using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Momento.Main
{
    public sealed partial class CaptureSelLine : BaseForm
    {
        public CaptureSelLine()
        {
            InitializeComponent();
            base.Width = 1;
            base.Height = 1;
            _linetype = SelLineType.Horizon;
        }

        public CaptureSelLine(SelLineType linetype, bool issolid, Color linecolor)
        {
            _linetype = linetype;
            InitializeComponent();
            pat = new float[]
            {
                4f,
                4f
            };
            base.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            penLine = new Pen(linecolor, 1f);
            SetPen(issolid, linecolor);
            base.TransparencyKey = Color.Fuchsia;
        }

        protected override CreateParams CreateParams
        {
            get
            {
                // 鼠标穿透窗体
                var cp = base.CreateParams;
                cp.ExStyle |= 0x00000020; //WS_EX_TRANSPARENT
                return cp;
            }
        }

        public bool ShowWhiteBackground { set; get; } = true;

        public void SetPen(bool issolid, Color linecolor)
        {
            penLine.Color = linecolor;
            if (!issolid)
            {
                penLine.DashStyle = DashStyle.Dash;
                penLine.DashPattern = pat;
                return;
            }
            penLine.DashStyle = DashStyle.Solid;
        }

        private void CaptureSelLine_Paint(object sender, PaintEventArgs e)
        {
            if (penLine == null)
            {
                return;
            }
            if (_linetype == SelLineType.Horizon)
            {
                if (ShowWhiteBackground)
                {
                    e.Graphics.DrawLine(Pens.White, new Point(ptSel.X, 0), new Point(ptSel.X + szSel.Width - 1, 0));
                }

                e.Graphics.DrawLine(penLine, new Point(ptSel.X, 0), new Point(ptSel.X + szSel.Width - 1, 0));
            }
            else
            {
                if (ShowWhiteBackground)
                {
                    e.Graphics.DrawLine(Pens.White, new Point(0, ptSel.Y), new Point(0, ptSel.Y + szSel.Height - 1));
                }

                e.Graphics.DrawLine(penLine, new Point(0, ptSel.Y), new Point(0, ptSel.Y + szSel.Height - 1));
            }
        }

        public void SetSelSize(int x, int width)
        {
            if (_linetype == SelLineType.Horizon)
            {
                ptSel.X = x;
                szSel.Width = width;
            }
            else
            {
                ptSel.Y = x;
                szSel.Height = width;
            }
            if (lastx == x && lastw == width)
            {
                return;
            }
            base.Invalidate();
            base.Update();
            lastx = x;
            lastw = width;
        }

        private Point ptSel;

        private Size szSel;

        private SelLineType _linetype;

        private Pen penLine;

        private int lastx;

        private int lastw;

        private float[] pat;
    }
}
