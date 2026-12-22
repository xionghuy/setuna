using System.Drawing;

namespace Momento.Main.StyleItems
{
    using Momento.Properties;

    public class CCompactStyleItem : CStyleItem
    {
        public CCompactStyleItem()
        {
            Opacity = 100;
            LineColor = Color.Blue.ToArgb();
            SoldLine = false;
        }

        public override void Apply(ref ScrapBase scrap, Point clickpoint)
        {
            var compactScrap = new CompactScrap(scrap, this, clickpoint);
            compactScrap.Show();
        }

        public override string GetDisplayName()
        {
            return "收缩";
        }

        public override string GetDescription()
        {
            return "将参考图的尺寸收缩。\n之后的自动操作将不被使用。";
        }

        protected override ToolBoxForm GetToolBoxForm()
        {
            return new CompactStyleItemPanel(this);
        }

        protected override void SetTunedStyleItem(CStyleItem newOwn)
        {
            var ccompactStyleItem = (CCompactStyleItem)newOwn;
            Opacity = ccompactStyleItem.Opacity;
            LineColor = ccompactStyleItem.LineColor;
            SoldLine = ccompactStyleItem.SoldLine;
        }

        public override bool IsTerminate => true;

        public override Bitmap GetIcon()
        {
            return Resources.Icon_Compact;
        }

        public static int OpacityMinValue = 10;

        public static int OpacityMaxValue = 100;

        public byte Opacity;

        public int LineColor;

        public bool SoldLine;
    }
}
