using System.Drawing;
using System.Drawing.Imaging;

namespace Momento.Main.StyleItems
{
    using Momento.Properties;

    public class CImagePngStyleItem : CImageStyleItem
    {
        public CImagePngStyleItem()
        {
            Quality = 100;
            ShowPreview = true;
        }

        protected override EncoderParameters GetEncoderParams(ScrapBase scrap, Image image, ImageCodecInfo codec)
        {
            return QualityParameters(Quality);
        }

        protected override ImageFormat GetImageFormat()
        {
            return ImageFormat.Png;
        }

        public override string GetDisplayName()
        {
            return "保存为PNG格式";
        }

        public override string GetDescription()
        {
            return "用PNG格式的图像保存参考图。";
        }

        protected override ToolBoxForm GetToolBoxForm()
        {
            return new ImagePngStyleItemPanel(this);
        }

        protected override void SetTunedStyleItem(CStyleItem newOwn)
        {
            var cimagePngStyleItem = (CImagePngStyleItem)newOwn;
            SaveFolder = cimagePngStyleItem.SaveFolder;
            Quality = cimagePngStyleItem.Quality;
            ShowPreview = cimagePngStyleItem.ShowPreview;
            HaveMargin = cimagePngStyleItem.HaveMargin;
            CopyPath = cimagePngStyleItem.CopyPath;
            FileNameType = cimagePngStyleItem.FileNameType;
            DupliType = cimagePngStyleItem.DupliType;
            FileName = cimagePngStyleItem.FileName;
        }

        protected override string Extension => "png";

        protected override string FileFilter => "Png格式(.png)|*.png|所有文件 (*.*)|*.*";

        public override Bitmap GetIcon()
        {
            return Resources.Icon_Png;
        }

        public int Quality;

        public bool ShowPreview;
    }
}
