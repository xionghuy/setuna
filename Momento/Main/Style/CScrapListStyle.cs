using System.Windows.Forms;

namespace Momento.Main.Style
{
    public class CScrapListStyle : CPreStyle
    {
        public CScrapListStyle()
        {
            _styleid = -6;
            _stylename = "参考图名单";
        }

        public override ToolStripItem GetToolStrip(ScrapBook scrapbook)
        {
            return new ToolStripScrapList(base.GetDisplayName(), scrapbook);
        }
    }
}
