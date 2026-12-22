using System.ComponentModel;
using System.Drawing;
using System.Drawing.Text;
using Momento.Main.StyleItems;

namespace Momento.Main
{
    internal class StyleItemListBox : MomentoListBox
    {
        [Browsable(true)]
        [Description("アイテム説明用のフォントです。")]
        public Font HelpFont { get; set; }

        [Description("アイテム説明用フォント色です。")]
        [Browsable(true)]
        public Color HelpForeColor { get; set; }

        [Browsable(true)]
        [Description("終端アイテムで表示を無効にするか。")]
        public bool TerminateEnd { get; set; }

        public StyleItemListBox()
        {
            ItemHeight = 39;
            base.LeftSpace = 34;
            TerminateEnd = false;
            HelpFont = new Font(Font, FontStyle.Regular);
            HelpForeColor = Color.Gray;
        }

        protected override void DrawItemString(Graphics g, object item, Font font, Brush brush, Rectangle bounds, StringFormat sf, int index)
        {
            if (index < 0)
            {
                return;
            }
            var rectangle = bounds;
            string item2;
            string item3;
            if (!base.DesignMode)
            {
                var cstyleItem = (CStyleItem)item;
                item2 = cstyleItem.GetDisplayName();
                item3 = cstyleItem.GetDescription();
                var icon = cstyleItem.GetIcon();
                if (icon != null)
                {
                    g.DrawImage(icon, 2, rectangle.Top + 2);
                }
            }
            else
            {
                item2 = item.ToString();
                item3 = item.ToString();
            }
            if (TerminateEnd && !base.DesignMode)
            {
                var terminate = GetTerminate();
                if (index > terminate && terminate >= 0)
                {
                    brush = Brushes.Gray;
                }
            }
            base.DrawItemString(g, item2, Font, brush, bounds, sf, index);
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            sf.FormatFlags -= 4096;
            bounds.Y += (int)Font.GetHeight() + 2;
            bounds.Height = ItemHeight - ((int)Font.GetHeight() + 2 + 2);
            base.DrawItemString(g, item3, HelpFont, new SolidBrush(HelpForeColor), bounds, sf, index);
        }

        protected int GetTerminate()
        {
            var result = -1;
            for (var i = 0; i < base.Items.Count; i++)
            {
                var cstyleItem = (CStyleItem)base.Items[i];
                if (cstyleItem.IsTerminate)
                {
                    result = i;
                    break;
                }
            }
            return result;
        }
    }
}
