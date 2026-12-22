using System.Drawing;

namespace Momento.Main.StyleItems
{
    using Momento.Properties;

    public class CCloseStyleItem : CStyleItem
    {
        public override void Apply(ref ScrapBase scrap, Point clickpoint)
        {
            scrap.Close();
        }

        public override string GetDisplayName()
        {
            return "关闭";
        }

        public override string GetDescription()
        {
            return "关闭参考图。\n之后的自动操作将不被使用。";
        }

        protected override ToolBoxForm GetToolBoxForm()
        {
            return new NothingStyleItemPanel(this);
        }

        protected override void SetTunedStyleItem(CStyleItem newOwn)
        {
        }

        public override bool IsTerminate => true;

        public override Bitmap GetIcon()
        {
            return Resources.Icon_Close;
        }
    }
}
