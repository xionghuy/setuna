using System.Windows.Forms;

namespace Momento.Main.Style
{
    public class CDustBoxStyle : CPreStyle
    {
        public CDustBoxStyle()
        {
            _styleid = -7;
            _stylename = "回收站";
        }

        public override ToolStripItem GetToolStrip(ScrapBook scrapbook)
        {
            return new ToolStripDustboxList(base.GetDisplayName(), scrapbook);
        }
    }
}
