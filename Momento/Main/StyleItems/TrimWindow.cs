using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Momento.Main.StyleItems
{
    internal sealed class TrimWindow : ScrapDrawForm
    {
        public TrimWindow(ScrapBase scrap) : base(scrap)
        {
            penCenter = new Pen(Color.Gray)
            {
                DashStyle = DashStyle.Dot
            };
            TrimRight = scrap.Image.Width;
            TrimBottom = scrap.Image.Height;
            TrimLeft = 0;
            TrimTop = 0;
            _locmouse = TrimWindow.Locate.None;
            _locsel = TrimWindow.Locate.None;
            _drag = false;
        }

        public int TrimLeft
        {
            get => _sleft;
            set
            {
                if (value < 0)
                {
                    value = 0;
                }
                if (value > TrimRight - 10)
                {
                    value = TrimRight - 10;
                }
                _sleft = value;
                _arealeft.X = TrimLeft - 1 - 3 + 50;
                _arealeft.Y = 0;
                _arealeft.Width = 7;
                _arealeft.Height = base.Height;
            }
        }

        public int TrimRight
        {
            get => _sright;
            set
            {
                if (value < TrimLeft + 10)
                {
                    value = TrimLeft + 10;
                }
                if (value > _scrap.Image.Width)
                {
                    value = _scrap.Image.Width;
                }
                _sright = value;
                _arearight.X = TrimRight - 3 + 50;
                _arearight.Y = 0;
                _arearight.Width = 7;
                _arearight.Height = base.Height;
            }
        }

        public int TrimTop
        {
            get => _stop;
            set
            {
                if (value < 0)
                {
                    value = 0;
                }
                if (value > TrimBottom - 10)
                {
                    value = TrimBottom - 10;
                }
                _stop = value;
                _areatop.X = 0;
                _areatop.Y = TrimTop - 1 - 3 + 50;
                _areatop.Width = base.Width;
                _areatop.Height = 7;
            }
        }

        public int TrimBottom
        {
            get => _sbottom;
            set
            {
                if (value < TrimTop + 10)
                {
                    value = TrimTop + 10;
                }
                if (value > _scrap.Image.Height)
                {
                    value = _scrap.Image.Height;
                }
                _sbottom = value;
                _areabottom.X = 0;
                _areabottom.Y = TrimBottom - 3 + 50;
                _areabottom.Width = base.Width;
                _areabottom.Height = 7;
            }
        }

        public Rectangle TrimRectangle => new Rectangle
        {
            Width = TrimRight - TrimLeft,
            Height = TrimBottom - TrimTop
        };

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.DrawImage(_scrap.Image, TrimLeft + 50, TrimTop + 50, new Rectangle(TrimLeft, TrimTop, TrimRight - TrimLeft + 1, TrimBottom - TrimTop + 1), GraphicsUnit.Pixel);
            e.Graphics.DrawLine(penCenter, new PointF(TrimRectangle.Width / 2f + TrimLeft + 50f, 50f), new PointF(TrimRectangle.Width / 2f + TrimLeft + 50f, _baseimg.Height - 50f));
            e.Graphics.DrawLine(penCenter, new PointF(0f, TrimRectangle.Height / 2f + TrimTop + 50f), new PointF(_baseimg.Width, TrimRectangle.Height / 2f + TrimTop + 50f));
            e.Graphics.DrawLine(Pens.SkyBlue, new Point(TrimLeft - 1 + 50, 0), new Point(TrimLeft - 1 + 50, _baseimg.Height));
            e.Graphics.DrawLine(Pens.SkyBlue, new Point(TrimRight + 50, 0), new Point(TrimRight + 50, _baseimg.Height));
            e.Graphics.DrawLine(Pens.SkyBlue, new Point(0, TrimTop - 1 + 50), new Point(_baseimg.Width, TrimTop - 1 + 50));
            e.Graphics.DrawLine(Pens.SkyBlue, new Point(0, TrimBottom + 50), new Point(_baseimg.Width, TrimBottom + 50));
            if ((_locsel & TrimWindow.Locate.Left) != TrimWindow.Locate.None)
            {
                e.Graphics.DrawLine(Pens.Orange, new Point(TrimLeft - 1 + 50, 0), new Point(TrimLeft - 1 + 50, _baseimg.Height));
            }
            if ((_locsel & TrimWindow.Locate.Right) != TrimWindow.Locate.None)
            {
                e.Graphics.DrawLine(Pens.Orange, new Point(TrimRight + 50, 0), new Point(TrimRight + 50, _baseimg.Height));
            }
            if ((_locsel & TrimWindow.Locate.Top) != TrimWindow.Locate.None)
            {
                e.Graphics.DrawLine(Pens.Orange, new Point(0, TrimTop - 1 + 50), new Point(_baseimg.Width, TrimTop - 1 + 50));
            }
            if ((_locsel & TrimWindow.Locate.Bottom) != TrimWindow.Locate.None)
            {
                e.Graphics.DrawLine(Pens.Orange, new Point(0, TrimBottom + 50), new Point(_baseimg.Width, TrimBottom + 50));
            }
            e.Graphics.DrawString(TrimRectangle.Width.ToString() + " x " + TrimRectangle.Height.ToString(), Control.DefaultFont, Brushes.Black, 2f, 3f);
            e.Graphics.DrawString(TrimRectangle.Width.ToString() + " x " + TrimRectangle.Height.ToString(), Control.DefaultFont, Brushes.Black, 3f, 2f);
            e.Graphics.DrawString(TrimRectangle.Width.ToString() + " x " + TrimRectangle.Height.ToString(), Control.DefaultFont, Brushes.Black, 4f, 3f);
            e.Graphics.DrawString(TrimRectangle.Width.ToString() + " x " + TrimRectangle.Height.ToString(), Control.DefaultFont, Brushes.Black, 3f, 4f);
            e.Graphics.DrawString(TrimRectangle.Width.ToString() + " x " + TrimRectangle.Height.ToString(), Control.DefaultFont, Brushes.Black, 2f, 2f);
            e.Graphics.DrawString(TrimRectangle.Width.ToString() + " x " + TrimRectangle.Height.ToString(), Control.DefaultFont, Brushes.Black, 4f, 2f);
            e.Graphics.DrawString(TrimRectangle.Width.ToString() + " x " + TrimRectangle.Height.ToString(), Control.DefaultFont, Brushes.Black, 2f, 4f);
            e.Graphics.DrawString(TrimRectangle.Width.ToString() + " x " + TrimRectangle.Height.ToString(), Control.DefaultFont, Brushes.Black, 4f, 4f);
            e.Graphics.DrawString(TrimRectangle.Width.ToString() + " x " + TrimRectangle.Height.ToString(), Control.DefaultFont, Brushes.White, 3f, 3f);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            _locsel = _locmouse;
            _drag = (_locsel != TrimWindow.Locate.None);
            Refresh();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _drag = false;
        }

        protected override void OnDoubleClick(EventArgs e)
        {
            base.OnDoubleClick(e);
            if (_locsel == TrimWindow.Locate.None)
            {
                return;
            }
            if ((_locsel & TrimWindow.Locate.Left) != TrimWindow.Locate.None)
            {
                TrimLeft = 0;
            }
            if ((_locsel & TrimWindow.Locate.Right) != TrimWindow.Locate.None)
            {
                TrimRight = _scrap.Image.Width;
            }
            if ((_locsel & TrimWindow.Locate.Top) != TrimWindow.Locate.None)
            {
                TrimTop = 0;
            }
            if ((_locsel & TrimWindow.Locate.Bottom) != TrimWindow.Locate.None)
            {
                TrimBottom = _scrap.Image.Height;
            }
            Refresh();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Left)
            {
                if ((_locsel & TrimWindow.Locate.Left) != TrimWindow.Locate.None)
                {
                    TrimLeft--;
                }
                if ((_locsel & TrimWindow.Locate.Right) != TrimWindow.Locate.None)
                {
                    TrimRight--;
                }
                Refresh();
                return;
            }
            if (e.KeyCode == Keys.Right)
            {
                if ((_locsel & TrimWindow.Locate.Left) != TrimWindow.Locate.None)
                {
                    TrimLeft++;
                }
                if ((_locsel & TrimWindow.Locate.Right) != TrimWindow.Locate.None)
                {
                    TrimRight++;
                }
                Refresh();
                return;
            }
            if (e.KeyCode == Keys.Up)
            {
                if ((_locsel & TrimWindow.Locate.Top) != TrimWindow.Locate.None)
                {
                    TrimTop--;
                }
                if ((_locsel & TrimWindow.Locate.Bottom) != TrimWindow.Locate.None)
                {
                    TrimBottom--;
                }
                Refresh();
                return;
            }
            if (e.KeyCode == Keys.Down)
            {
                if ((_locsel & TrimWindow.Locate.Top) != TrimWindow.Locate.None)
                {
                    TrimTop++;
                }
                if ((_locsel & TrimWindow.Locate.Bottom) != TrimWindow.Locate.None)
                {
                    TrimBottom++;
                }
                Refresh();
                return;
            }
            if (e.KeyCode == Keys.Escape)
            {
                base.DialogResult = DialogResult.Cancel;
                base.Close();
                return;
            }
            if (e.KeyCode == Keys.Return)
            {
                base.DialogResult = DialogResult.OK;
                base.Close();
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_drag)
            {
                if ((_locsel & TrimWindow.Locate.Left) != TrimWindow.Locate.None)
                {
                    TrimLeft = e.X - 50;
                }
                if ((_locsel & TrimWindow.Locate.Right) != TrimWindow.Locate.None)
                {
                    TrimRight = e.X - 50;
                }
                if ((_locsel & TrimWindow.Locate.Top) != TrimWindow.Locate.None)
                {
                    TrimTop = e.Y - 50;
                }
                if ((_locsel & TrimWindow.Locate.Bottom) != TrimWindow.Locate.None)
                {
                    TrimBottom = e.Y - 50;
                }
                Refresh();
                return;
            }
            bool flag4;
            bool flag3;
            bool flag2;
            var flag = flag2 = (flag3 = (flag4 = false));
            _locmouse = TrimWindow.Locate.None;
            if (_arealeft.IntersectsWith(new Rectangle(e.X, e.Y, 1, 1)))
            {
                flag2 = true;
                _locmouse |= TrimWindow.Locate.Left;
            }
            else if (_arearight.IntersectsWith(new Rectangle(e.X, e.Y, 1, 1)))
            {
                flag = true;
                _locmouse |= TrimWindow.Locate.Right;
            }
            if (_areatop.IntersectsWith(new Rectangle(e.X, e.Y, 1, 1)))
            {
                flag3 = true;
                _locmouse |= TrimWindow.Locate.Top;
            }
            else if (_areabottom.IntersectsWith(new Rectangle(e.X, e.Y, 1, 1)))
            {
                flag4 = true;
                _locmouse |= TrimWindow.Locate.Bottom;
            }
            if ((flag2 && flag3) || (flag && flag4))
            {
                Cursor = Cursors.SizeNWSE;
                return;
            }
            if ((flag2 && flag4) || (flag && flag3))
            {
                Cursor = Cursors.SizeNESW;
                return;
            }
            if (flag2 || flag)
            {
                Cursor = Cursors.SizeWE;
                return;
            }
            if (flag3 || flag4)
            {
                Cursor = Cursors.SizeNS;
                return;
            }
            Cursor = Cursors.Default;
        }

        private int _sleft;

        private int _sright;

        private int _stop;

        private int _sbottom;

        private Rectangle _arealeft;

        private Rectangle _arearight;

        private Rectangle _areatop;

        private Rectangle _areabottom;

        private TrimWindow.Locate _locmouse;

        private TrimWindow.Locate _locsel;

        private bool _drag;

        private Pen penCenter;

        private enum Locate
        {
            None,
            Left,
            Right,
            Top = 4,
            Bottom = 8
        }
    }
}
