using System.Drawing;
using System.Drawing.Imaging;

namespace Momento.Main.StyleItems
{
    using Momento.Properties;

    public class CImageBmpStyleItem : CImageStyleItem
    {
        protected override EncoderParameters GetEncoderParams(ScrapBase scrap, Image image, ImageCodecInfo codec)
        {
            return QualityParameters(100);
        }

        protected override ImageFormat GetImageFormat()
        {
            return ImageFormat.Bmp;
        }

        public override string GetDisplayName()
        {
            return "保存为BMP格式";
        }

        public override string GetDescription()
        {
            return "用BMP格式的图像保存参考图。";
        }

        protected override ToolBoxForm GetToolBoxForm()
        {
            return new ImageBmpStyleItemPanel(this);
        }

        protected override void SetTunedStyleItem(CStyleItem newOwn)
        {
            var cimageBmpStyleItem = (CImageBmpStyleItem)newOwn;
            SaveFolder = cimageBmpStyleItem.SaveFolder;
            HaveMargin = cimageBmpStyleItem.HaveMargin;
            CopyPath = cimageBmpStyleItem.CopyPath;
            FileNameType = cimageBmpStyleItem.FileNameType;
            DupliType = cimageBmpStyleItem.DupliType;
            FileName = cimageBmpStyleItem.FileName;
        }

        protected override string Extension => "bmp";

        protected override string FileFilter => "Bitmap格式 (.bmp)|*.bmp|所有文件 (*.*)|*.*";

        public override Bitmap GetIcon()
        {
            return Resources.Icon_Bmp;
        }
    }
}
