using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Momento.Main.StyleItems;

namespace Momento.Main.Tests
{
    [TestClass]
    public class ImageFileTests
    {
        [TestMethod]
        public void FromPathPreservesWebPAlpha()
        {
            AssertWebP(
                "UklGRjIAAABXRUJQVlA4TCYAAAAvDAACEA9AkG0b2naF/4T7PGkP/I93gpCAmOL/QlHyIaL/gxDnGg==",
                PixelFormat.Format32bppArgb, Color.FromArgb(128, 3, 23, 165));
        }

        [TestMethod]
        public void FromPathDecodesOpaqueWebPWithRowPadding()
        {
            AssertWebP(
                "UklGRjAAAABXRUJQVlA4TCQAAAAvDAACAA9AIECZKkzwE+7zpM1/vBOEBMQU/xeKkg8R/R+EONc=",
                PixelFormat.Format24bppRgb, Color.FromArgb(255, 3, 24, 165));
        }

        [TestMethod]
        public void SavingWithSequencePreservesPreviousImages()
        {
            var directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            var scrap = new ScrapBase();
            try
            {
                using (var bitmap = new Bitmap(37, 19))
                {
                    scrap.Image = bitmap;
                }

                CheckSave(new CImageJpegStyleItem { ShowPreview = false }, "jpg", ImageFormat.Jpeg);
                CheckSave(new CImagePngStyleItem(), "png", ImageFormat.Png);
                CheckSave(new CImageBmpStyleItem(), "bmp", ImageFormat.Bmp);
            }
            finally
            {
                scrap.Dispose();
                if (Directory.Exists(directory))
                {
                    Directory.Delete(directory, true);
                }
            }

            void CheckSave(CImageStyleItem item, string extension, ImageFormat format)
            {
                item.SaveFolder = directory;
                item.FileNameType = CImageStyleItem.EnumFileName.UseName;
                item.FileName = "sample";
                item.DupliType = CImageStyleItem.EnumDupliType.Sequence;
                item.Apply(ref scrap, Point.Empty);
                item.Apply(ref scrap, Point.Empty);

                foreach (var name in new[] { "sample", "sample (1)" })
                {
                    using (var saved = Image.FromFile(Path.Combine(directory, name + "." + extension)))
                    {
                        Assert.AreEqual(scrap.Image.Size, saved.Size);
                        Assert.AreEqual(format.Guid, saved.RawFormat.Guid);
                    }
                }
            }
        }

        private static void AssertWebP(string base64, PixelFormat format, Color background)
        {
            var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".webp");
            try
            {
                File.WriteAllBytes(path, Convert.FromBase64String(base64));
                using (var bitmap = BitmapUtils.FromPath(path))
                {
                    Assert.IsNotNull(bitmap);
                    Assert.AreEqual(new Size(13, 9), bitmap.Size);
                    Assert.AreEqual(format, bitmap.PixelFormat);
                    Assert.AreEqual(Color.Crimson.ToArgb(), bitmap.GetPixel(3, 5).ToArgb());
                    Assert.AreEqual(background.ToArgb(), bitmap.GetPixel(1, 1).ToArgb());
                }
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
