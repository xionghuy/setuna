using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace Momento.Main
{
    internal class MomentoListBox : ListBox
    {
        [Description("アイテムの区切り線を表示するかどうかの値を取得または設定します。")]
        [Browsable(true)]
        public bool ItemLine { get; set; }

        [Description("アイテムの区切り線の色を設定します。")]
        public Color ItemLineColor { get; set; }

        [Description("アイテムの左のスペースを指定します。")]
        public int LeftSpace { get; set; }

        public MomentoListBox()
        {
            DrawMode = DrawMode.OwnerDrawFixed;
            DoubleBuffered = true;
            ItemHeight = 20;
            Font = new Font(Font.FontFamily, 10f);
            IsDrag = false;
            _mouseDrag = default(Point);
            _dragmove = false;
            _delkeyitem = false;
            LeftSpace = 2;
            ItemLine = false;
            ItemLineColor = Color.Gray;
        }

        [Browsable(true)]
        [Description("アイテムをドラッグして並び替えが行えるかを取得、設定します。")]
        public bool ItemDragMove
        {
            get => _dragmove;
            set => _dragmove = value;
        }

        [Browsable(true)]
        [Description("Deleteキーでアイテムの削除を行えるかを取得、設定します。")]
        public bool ItemKeyDelete
        {
            get => _delkeyitem;
            set => _delkeyitem = value;
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index < 0)
            {
                return;
            }
            if (base.Items.Count <= 0)
            {
                return;
            }
            e.DrawBackground();
            var bounds = new Rectangle(e.Bounds.Location, e.Bounds.Size);
            bounds.Y += 2;
            bounds.X += LeftSpace;
            bounds.Width -= bounds.X + 2;
            if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
            {
                if ((e.State & DrawItemState.Focus) != DrawItemState.Focus)
                {
                    e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(239, 247, 252)), e.Bounds);
                }
                else if (IsDrag)
                {
                    e.Graphics.FillRectangle(Brushes.Moccasin, e.Bounds);
                }
                else
                {
                    e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(206, 230, 247)), e.Bounds);
                }
            }
            var genericDefault = StringFormat.GenericDefault;
            genericDefault.FormatFlags = StringFormatFlags.NoWrap;
            if (ItemLine)
            {
                e.Graphics.DrawLine(new Pen(Color.AliceBlue), new Point(e.Bounds.Left - 1, e.Bounds.Top), new Point(e.Bounds.Right, e.Bounds.Top));
                e.Graphics.DrawLine(new Pen(ItemLineColor), new Point(e.Bounds.Left - 1, e.Bounds.Bottom - 1), new Point(e.Bounds.Right, e.Bounds.Bottom - 1));
            }
            e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;
            e.Graphics.SmoothingMode = SmoothingMode.HighQuality;
            e.Graphics.TextRenderingHint = TextRenderingHint.AntiAlias;
            DrawItemString(e.Graphics, base.Items[e.Index], e.Font, Brushes.Black, bounds, genericDefault, e.Index);
        }

        protected virtual void DrawItemString(Graphics g, object item, Font font, Brush brush, Rectangle bounds, StringFormat sf, int index)
        {
            g.DrawString(item.ToString(), font, brush, bounds, sf);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left && ItemDragMove)
            {
                if (base.IndexFromPoint(e.Location) >= 0)
                {
                    _mouseDrag = new Point(e.X, e.Y);
                    return;
                }
            }
            else
            {
                IsDrag = false;
                _mouseDrag = Point.Empty;
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            IsDrag = false;
            _mouseDrag = Point.Empty;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_mouseDrag != Point.Empty)
            {
                var rectangle = new Rectangle(_mouseDrag.X - SystemInformation.DragSize.Width / 2, _mouseDrag.Y - SystemInformation.DragSize.Height / 2, SystemInformation.DragSize.Width, SystemInformation.DragSize.Height);
                if (!rectangle.Contains(e.X, e.Y))
                {
                    _idxDragItem = base.IndexFromPoint(_mouseDrag);
                    if (_idxDragItem < 0)
                    {
                        return;
                    }
                    _objDragItem = base.Items[_idxDragItem];
                    IsDrag = true;
                    _mouseDrag = Point.Empty;
                    Cursor = Cursors.HSplit;
                }
            }
            if (IsDrag)
            {
                var num = base.IndexFromPoint(e.Location);
                if (num >= 0 && num != _idxDragItem)
                {
                    base.BeginUpdate();
                    base.Items.RemoveAt(_idxDragItem);
                    base.Items.Insert(num, _objDragItem);
                    SelectedIndex = num;
                    base.EndUpdate();
                    _idxDragItem = num;
                    return;
                }
            }
            else if (Cursor != Cursors.Default)
            {
                Cursor = Cursors.Default;
            }
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            if (SelectedIndex >= 0 && !IsDrag && ItemKeyDelete && e.KeyCode == Keys.Delete)
            {
                var selectedIndex = SelectedIndex;
                base.Items.RemoveAt(SelectedIndex);
                if (selectedIndex < base.Items.Count)
                {
                    SelectedIndex = selectedIndex;
                    return;
                }
                if (selectedIndex > 0)
                {
                    SelectedIndex = selectedIndex - 1;
                    return;
                }
            }
            else
            {
                base.OnKeyUp(e);
            }
        }

        protected bool IsDrag;

        protected Point _mouseDrag;

        protected int _idxDragItem;

        protected object _objDragItem;

        protected bool _dragmove;

        protected bool _delkeyitem;
    }
}
