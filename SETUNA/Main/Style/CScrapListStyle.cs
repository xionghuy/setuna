using System.Windows.Forms;

namespace SETUNA.Main.Style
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
