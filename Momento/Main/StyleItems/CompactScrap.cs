using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Momento.Main.StyleItems
{
    public partial class CompactScrap : BaseForm
    {
        public CompactScrap(ScrapBase scrap, CCompactStyleItem item, Point clickpoint)
        {
            InitializeComponent();
            this.scrap = scrap;
            _thumbnail = scrap.GetViewImage();
            _dragmode = false;
            if (clickpoint == Point.Empty)
            {
                _clickpoint = new Point(base.Width / 2, base.Height / 2);
            }
            else
            {
                _clickpoint = clickpoint;
            }
            _pen = new Pen(Color.FromArgb(item.LineColor), 1f);
            if (!item.SoldLine)
            {
                _pen.DashStyle = DashStyle.Dash;
                _pen.DashPattern = new float[]
                {
                    4f,
                    4f
                };
            }
            else
            {
                _pen.DashStyle = DashStyle.Solid;
            }
            if (item.LineColor == Color.Fuchsia.ToArgb())
            {
                BackColor = Color.Magenta;
                base.TransparencyKey = Color.Magenta;
            }
            base.Opacity = item.Opacity / 100.0;
        }

        private void CompactScrap_Load(object sender, EventArgs e)
        {
            if (scrap != null)
            {
                scrap.Visible = false;
                scrap.StyleForm = this;
                ConvertScrapPosToCompact();
            }
        }

        private void CompactScrap_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (scrap != null)
            {
                scrap.Visible = true;
                scrap.StyleForm = null;
                scrap.RemoveStyle(typeof(CCompactStyleItem));
                ConvertCompactPosToScrap();
            }
        }

        private void CompactScrap_DoubleClick(object sender, EventArgs e)
        {
            _thumbnail.Dispose();
            base.Close();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(Color.Green);
            TransparencyKey = Color.Green;

            e.Graphics.DrawImageUnscaled(_thumbnail, new Point(-_clickpoint.X + base.Width / 2, -_clickpoint.Y + base.Height / 2));
            e.Graphics.DrawRectangle(Pens.White, new Rectangle(0, 0, base.Width - 1, base.Height - 1));
            e.Graphics.DrawRectangle(_pen, new Rectangle(0, 0, base.Width - 1, base.Height - 1));
        }

        private void DragStart(Point pt)
        {
            _dragmode = true;
            _dragpoint = pt;
        }

        private void DragEnd()
        {
            _dragmode = false;
        }

        private void DragMove(Point pt)
        {
            if (_dragmode)
            {
                base.Left += pt.X - _dragpoint.X;
                base.Top += pt.Y - _dragpoint.Y;

                if (scrap != null)
                {
                    ConvertCompactPosToScrap();
                    scrap.fireScrapLocationChangedEvent();
                }
            }
        }

        private void CompactScrap_MouseDown(object sender, MouseEventArgs e)
        {
            DragStart(e.Location);
        }

        private void CompactScrap_MouseUp(object sender, MouseEventArgs e)
        {
            DragEnd();
        }

        private void CompactScrap_MouseMove(object sender, MouseEventArgs e)
        {
            DragMove(e.Location);
        }

        private void CompactScrap_Leave(object sender, EventArgs e)
        {
            DragEnd();
        }

        private void CompactScrap_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Return || e.KeyCode == Keys.Return)
            {
                base.Close();
            }
        }

        private void ConvertScrapPosToCompact()
        {
            var left = scrap.Left + _clickpoint.X - base.Width / 2;
            var top = scrap.Top + _clickpoint.Y - base.Height / 2;
            base.Left = left;
            base.Top = top;
        }

        private void ConvertCompactPosToScrap()
        {
            var left = base.Left + base.Width / 2 - _clickpoint.X;
            var top = base.Top + base.Height / 2 - _clickpoint.Y;
            scrap.Left = left;
            scrap.Top = top;
        }

        public ScrapBase scrap;

        private Image _thumbnail;

        private bool _dragmode;

        private Point _dragpoint;

        private Pen _pen;

        private Point _clickpoint;
    }
}
