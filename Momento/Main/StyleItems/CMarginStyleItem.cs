using System.Drawing;
using System.Windows.Forms;

namespace Momento.Main.StyleItems
{
    using Momento.Properties;

    public class CMarginStyleItem : CStyleItem
    {
        public CMarginStyleItem()
        {
            MarginSize = 1;
            TopMost = true;
            SetMarginColor(Color.DarkGray);
            BorderStyle = 1;
        }

        public override void Apply(ref ScrapBase scrap, Point clickpoint)
        {
            var padding = scrap.Padding;
            switch (BorderStyle)
            {
                case 0:
                    scrap.FormBorderStyle = FormBorderStyle.None;
                    scrap.SolidFrame = false;
                    padding.All = 1;
                    scrap.BackColor = Color.FromArgb(25, 25, 25);
                    scrap.ActiveMargin = padding.All;
                    scrap.ShowInTaskbar = false;
                    scrap.TopMost = true;
                    break;
                case 1:
                    scrap.FormBorderStyle = FormBorderStyle.None;
                    scrap.SolidFrame = true;
                    padding.All = MarginSize;
                    scrap.BackColor = GetMarginColor();
                    scrap.ActiveMargin = padding.All;
                    scrap.ShowInTaskbar = false;
                    scrap.TopMost = true;
                    return;
                case 2:
                    if (scrap.FormBorderStyle != FormBorderStyle.FixedDialog)
                    {
                        scrap.FormBorderStyle = FormBorderStyle.FixedDialog;
                        scrap.SolidFrame = true;
                        padding.All = 0;
                        scrap.BackColor = Color.Black;
                        scrap.ActiveMargin = padding.All;
                        scrap.ShowInTaskbar = true;
                        scrap.TopMost = TopMost;
                        return;
                    }
                    break;
                default:
                    return;
            }
        }

        public void SetMarginColor(Color color)
        {
            MarginColorRed = color.R;
            MarginColorGreen = color.G;
            MarginColorBlue = color.B;
        }

        public Color GetMarginColor()
        {
            return Color.FromArgb(MarginColorRed, MarginColorGreen, MarginColorBlue);
        }

        public override string GetDisplayName()
        {
            return "边框";
        }

        public override string GetDescription()
        {
            return "设置参考图的边框的种类。";
        }

        protected override ToolBoxForm GetToolBoxForm()
        {
            return new MarginStyleItemPanel(this);
        }

        protected override void SetTunedStyleItem(CStyleItem newOwn)
        {
            var cmarginStyleItem = (CMarginStyleItem)newOwn;
            MarginSize = cmarginStyleItem.MarginSize;
            BorderStyle = cmarginStyleItem.BorderStyle;
            SetMarginColor(cmarginStyleItem.GetMarginColor());
            TopMost = cmarginStyleItem.TopMost;
        }

        public override Bitmap GetIcon()
        {
            return Resources.Icon_Frame;
        }

        public int MarginSize;

        public byte MarginColorRed;

        public byte MarginColorGreen;

        public byte MarginColorBlue;

        public int BorderStyle;

        public bool TopMost;
    }
}
