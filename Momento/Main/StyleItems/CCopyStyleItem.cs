using System;
using System.Drawing;
using System.Windows.Forms;

namespace Momento.Main.StyleItems
{
    using Momento.Properties;

    public class CCopyStyleItem : CStyleItem
    {
        public CCopyStyleItem()
        {
            CopyFromSource = false;
        }

        public override void Apply(ref ScrapBase scrap, Point clickpoint)
        {
            Image image = null;
            try
            {
                if (CopyFromSource)
                {
                    image = (Image)scrap.Image.Clone();
                }
                else
                {
                    image = scrap.GetViewImage();
                }
                Clipboard.Clear();
                for (var i = 0; i < 5; i++)
                {
                    Clipboard.SetImage(image);
                    if (Clipboard.ContainsImage())
                    {
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("CStyleItem Apply Exception:" + ex.Message);
            }
            finally
            {
                if (image != null)
                {
                    image.Dispose();
                }
            }
        }

        public override string GetDisplayName()
        {
            return "复制到剪贴板";
        }

        public override string GetDescription()
        {
            return "将参考图作为图像复制到剪贴板里。";
        }

        protected override ToolBoxForm GetToolBoxForm()
        {
            return new CopyStyleItemPanel(this);
        }

        protected override void SetTunedStyleItem(CStyleItem newOwn)
        {
            var ccopyStyleItem = (CCopyStyleItem)newOwn;
            CopyFromSource = ccopyStyleItem.CopyFromSource;
        }

        public override Bitmap GetIcon()
        {
            return Resources.Icon_Copy;
        }

        public bool CopyFromSource;
    }
}
