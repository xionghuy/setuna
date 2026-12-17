using System.Windows.Forms;

namespace SETUNA.Main.Style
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
