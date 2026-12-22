using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace Momento.Main.StyleItems
{
    using Momento.Properties;

    public class CTrimStyleItem : CStyleItem
    {
        public override void Apply(ref ScrapBase scrap, Point clickpoint)
        {
            using (var trimWindow = new TrimWindow(scrap))
            {
                if (trimWindow.ShowDialog() == DialogResult.OK)
                {
                    using (var bitmap = new Bitmap(trimWindow.TrimRectangle.Width, trimWindow.TrimRectangle.Height, PixelFormat.Format24bppRgb))
                    {
                        using (var graphics = Graphics.FromImage(bitmap))
                        {
                            graphics.DrawImage(scrap.Image, 0, 0, new Rectangle(trimWindow.TrimLeft, trimWindow.TrimTop, trimWindow.TrimRectangle.Width, trimWindow.TrimRectangle.Height), GraphicsUnit.Pixel);
                        }
                        scrap.Image = bitmap;
                        scrap.Left += trimWindow.TrimLeft;
                        scrap.Top += trimWindow.TrimTop;
                        scrap.Focus();
                    }
                }
            }
            scrap.Refresh();
        }

        public override string GetDisplayName()
        {
            return "修剪";
        }

        public override string GetDescription()
        {
            return "您可以删除不需要的部分。";
        }

        protected override ToolBoxForm GetToolBoxForm()
        {
            return new NothingStyleItemPanel(this);
        }

        protected override void SetTunedStyleItem(CStyleItem newOwn)
        {
        }

        public override Bitmap GetIcon()
        {
            return Resources.Icon_Trim;
        }
    }
}
