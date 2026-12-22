using System.Windows.Forms;

namespace Momento.Main.Style
{
    public class CSeparatorStyle : CPreStyle
    {
        public CSeparatorStyle()
        {
            _styleid = -4;
            _stylename = "[分隔符]";
        }

        public override ToolStripItem GetToolStrip()
        {
            return new ToolStripSeparator();
        }
    }
}
