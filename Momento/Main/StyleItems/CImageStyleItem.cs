using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace Momento.Main.StyleItems
{
    public abstract class CImageStyleItem : CStyleItem
    {
        private static readonly PixelFormat[] indexedPixelFormats = { PixelFormat.Undefined, PixelFormat.DontCare, PixelFormat.Format16bppArgb1555, PixelFormat.Format1bppIndexed, PixelFormat.Format4bppIndexed, PixelFormat.Format8bppIndexed };

        public CImageStyleItem()
        {
            HaveMargin = false;
            CopyPath = false;
            FileNameType = CImageStyleItem.EnumFileName.SaveAs;
            DupliType = CImageStyleItem.EnumDupliType.OverWrite;
        }

        public override void Apply(ref ScrapBase scrap, Point clickpoint)
        {
            var path = "";
            try
            {
                var codec = GetImageCodecInfo();
                if (codec == null)
                {
                    return;
                }

                using (var bitmap = HaveMargin ? scrap.GetViewImage() : CopyImage(scrap.Image))
                using (var parameters = GetEncoderParams(scrap, bitmap, codec))
                {
                    if (parameters == null)
                    {
                        return;
                    }

                    path = GetSavePath(scrap);
                    if (string.IsNullOrEmpty(path))
                    {
                        return;
                    }
                    Directory.CreateDirectory(Path.GetDirectoryName(path));
                    bitmap.Save(path, codec, parameters);
                    if (CopyPath)
                    {
                        Clipboard.SetText(path);
                    }
                }
            }
            catch
            {
                MessageBox.Show(path + "\n无法保存。", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Hand);
                throw;
            }
        }

        private static Bitmap CopyImage(Image image)
        {
            var format = image.PixelFormat;
            if (Array.IndexOf(indexedPixelFormats, format) != -1)
            {
                format = PixelFormat.Format24bppRgb;
            }
            var bitmap = new Bitmap(image.Width, image.Height, format);
            try
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    graphics.DrawImage(image, 0, 0, image.Width, image.Height);
                }
                return bitmap;
            }
            catch
            {
                bitmap.Dispose();
                throw;
            }
        }

        internal static EncoderParameters QualityParameters(int quality)
        {
            var parameters = new EncoderParameters(1);
            parameters.Param[0] = new EncoderParameter(Encoder.Quality, quality);
            return parameters;
        }

        private string GetSavePath(ScrapBase scrap)
        {
            var name = FileNameType == EnumFileName.UseName ? FileName : scrap.Name;
            if (FileNameType != EnumFileName.SaveAs)
            {
                if (!Path.HasExtension(name))
                {
                    name = Path.ChangeExtension(name, Extension);
                }

                var path = Path.Combine(SaveFolder, name);
                if (!File.Exists(path) || DupliType == EnumDupliType.OverWrite)
                {
                    return path;
                }
                if (DupliType == EnumDupliType.Sequence)
                {
                    var stem = Path.GetFileNameWithoutExtension(name);
                    var extension = Path.GetExtension(name);
                    for (var i = 1; i < int.MaxValue; i++)
                    {
                        var candidate = Path.Combine(SaveFolder, $"{stem} ({i}){extension}");
                        if (!File.Exists(candidate))
                        {
                            return candidate;
                        }
                    }
                    return "";
                }

                var result = MessageBox.Show("相同的文件名已存在。\n覆盖？", Application.ProductName,
                    MessageBoxButtons.YesNoCancel, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button2);
                if (result != DialogResult.No)
                {
                    return result == DialogResult.Yes ? path : "";
                }
            }

            using (var dialog = new SaveFileDialog
            {
                InitialDirectory = SaveFolder,
                FileName = name,
                DefaultExt = Extension,
                Filter = FileFilter,
                RestoreDirectory = true
            })
            {
                Layer.LayerManager.Instance.SuspendRefresh();
                try
                {
                    return dialog.ShowDialog() == DialogResult.OK ? dialog.FileName : "";
                }
                finally
                {
                    Layer.LayerManager.Instance.ResumeRefresh();
                }
            }
        }

        private ImageCodecInfo GetImageCodecInfo()
        {
            var imageFormat = GetImageFormat();
            ImageCodecInfo imageCodecInfo = null;
            foreach (var imageCodecInfo2 in ImageCodecInfo.GetImageEncoders())
            {
                if (imageCodecInfo2.FormatID == imageFormat.Guid)
                {
                    imageCodecInfo = imageCodecInfo2;
                    break;
                }
            }
            if (imageCodecInfo == null)
            {
                MessageBox.Show("因为利用可以的编码器没找到，不能保存图像。", GetDisplayName(), MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
            return imageCodecInfo;
        }

        protected virtual string Extension => "";

        protected virtual string FileFilter => "所有文件 (*.*)|*.*";

        protected abstract EncoderParameters GetEncoderParams(ScrapBase scrap, Image image, ImageCodecInfo codec);

        protected abstract ImageFormat GetImageFormat();

        public string SaveFolder;

        public bool HaveMargin;

        public bool CopyPath;

        public CImageStyleItem.EnumFileName FileNameType;

        public CImageStyleItem.EnumDupliType DupliType;

        public string FileName;

        public enum EnumFileName
        {
            SaveAs,
            ScrapName,
            UseName
        }

        public enum EnumDupliType
        {
            OverWrite,
            Sequence,
            Select
        }
    }
}
