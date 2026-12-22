using System.Windows.Forms;

namespace Momento.Main.Style
{
    public class CDustScrapStyle : CPreStyle
    {
        public CDustScrapStyle()
        {
            _styleid = -12;
            _stylename = "关闭所有截图";
        }

        public override void Apply(ref ScrapBase scrap)
        {
            Layer.LayerManager.Instance.SuspendRefresh();
            var result = MessageBox.Show(Mainform.Instance, "是否关闭所有截图", "提示", MessageBoxButtons.YesNo);
            Layer.LayerManager.Instance.ResumeRefresh();

            if (result == DialogResult.Yes)
            {
                scrap.Manager.CloseAllScrap();
            }
        }
    }
}
