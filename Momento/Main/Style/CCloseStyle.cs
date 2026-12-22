using System.Drawing;
using Momento.Main.StyleItems;

namespace Momento.Main.Style
{
    public class CCloseStyle : CPreStyle
    {
        public CCloseStyle()
        {
            _styleid = -1;
            _stylename = "关闭";
        }

        public override void Apply(ref ScrapBase scrap)
        {
            var ccloseStyleItem = new CCloseStyleItem();
            ccloseStyleItem.Apply(ref scrap, Point.Empty);
        }
    }
}
