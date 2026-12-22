using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace Momento.Main.StyleItems
{
    using Momento.Properties;

    public class CImageJpegStyleItem : CImageStyleItem
    {
        public CImageJpegStyleItem()
        {
            Quality = 100;
            ShowPreview = true;
        }

        protected override EncoderParameters GetEncoderParams(ScrapBase scrap, Image image, ImageCodecInfo codec)
        {
            var quality = Quality;
            if (ShowPreview)
            {
                using (var preview = new ImageJpegPreviewPanel(this, image, codec))
                {
                    if (preview.ShowDialog(scrap) != DialogResult.OK)
                    {
                        return null;
                    }
                    quality = ((CImageJpegStyleItem)preview.StyleItem).Quality;
                }
            }
            return QualityParameters(quality);
        }

        protected override ImageFormat GetImageFormat()
        {
            return ImageFormat.Jpeg;
        }

        public override string GetDisplayName()
        {
            return "保存为JPEG格式";
        }

        public override string GetDescription()
        {
            return "用JPEG格式的图像保存参考图。";
        }

        protected override ToolBoxForm GetToolBoxForm()
        {
            return new ImageJpegStyleItemPanel(this);
        }

        protected override void SetTunedStyleItem(CStyleItem newOwn)
        {
            var cimageJpegStyleItem = (CImageJpegStyleItem)newOwn;
            SaveFolder = cimageJpegStyleItem.SaveFolder;
            Quality = cimageJpegStyleItem.Quality;
            ShowPreview = cimageJpegStyleItem.ShowPreview;
            HaveMargin = cimageJpegStyleItem.HaveMargin;
            CopyPath = cimageJpegStyleItem.CopyPath;
            FileNameType = cimageJpegStyleItem.FileNameType;
            DupliType = cimageJpegStyleItem.DupliType;
            FileName = cimageJpegStyleItem.FileName;
        }

        protected override string Extension => "jpg";

        protected override string FileFilter => "Jpeg格式 (.jpg)|*.jpg|所有文件 (*.*)|*.*";

        public override Bitmap GetIcon()
        {
            return Resources.Icon_Jpeg;
        }

        public int Quality;

        public bool ShowPreview;
    }
}
