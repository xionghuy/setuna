using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Windows.Globalization;
using Windows.Graphics.Imaging;
using Windows.Media.Ocr;

namespace Momento.Main
{
    internal static class TextRecognition
    {
        // Windows OCR 会在中文词之间插入空格。仅合并相邻中文字符或标点，保留英文分词。
        private const string Chinese = @"[\u3400-\u9fff\uf900-\ufaff\u3001-\u303f\uff01-\uff65]";
        private static readonly Regex ChineseSpaces = new Regex("(?<=" + Chinese + ") +(?=" + Chinese + ")");

        internal static string NormalizeLine(string text) => ChineseSpaces.Replace(text, "");

        public static Task<string> RecognizeAsync(Bitmap image, CancellationToken cancellation)
        {
            // x86 版 Momento 在 64 位 Windows 上也可以调用独立的 x64 引擎。
            if (Environment.Is64BitOperatingSystem)
            {
                return RapidOcr.RecognizeAsync(image, cancellation);
            }

            // 仅在无法启动 x64 进程的 32 位系统上使用原有的本地识别。
            return Task.Run(async () =>
            {
                var engine = OcrEngine.TryCreateFromLanguage(new Language("zh-CN"))
                    ?? OcrEngine.TryCreateFromUserProfileLanguages()
                    ?? OcrEngine.AvailableRecognizerLanguages.Select(OcrEngine.TryCreateFromLanguage)
                        .FirstOrDefault(item => item != null);
                if (engine == null)
                {
                    throw new InvalidOperationException("未找到可用的文字识别语言。请在 Windows 语言设置中安装对应语言的 OCR 组件。");
                }

                var longest = Math.Max(image.Width, image.Height);
                var scale = Math.Min(1.0, (double)OcrEngine.MaxImageDimension / longest);
                var result = await ReadAsync(engine, image, scale);

                // 小字易漏识别。仅对较小且以小字为主的截图重试，避免放大已清晰的标题。
                if (longest <= 1600 && longest * 2 <= OcrEngine.MaxImageDimension)
                {
                    var words = result.Lines.SelectMany(line => line.Words).ToList();
                    if (words.Count(word => word.BoundingRect.Height < 20) * 2 >= words.Count)
                    {
                        var enlarged = await ReadAsync(engine, image, 2);
                        if (enlarged.Lines.Count > 0)
                        {
                            result = enlarged;
                        }
                    }
                }
                return string.Join(Environment.NewLine,
                    result.Lines.Select(line => NormalizeLine(line.Text))).Trim();
            }, cancellation);
        }

        private static async Task<OcrResult> ReadAsync(OcrEngine engine, Bitmap image, double scale)
        {
            using (var bitmap = CreateBitmap(image, scale))
            {
                return await engine.RecognizeAsync(bitmap);
            }
        }

        private static SoftwareBitmap CreateBitmap(Bitmap image, double scale)
        {
            var width = Math.Max(1, (int)Math.Round(image.Width * scale));
            var height = Math.Max(1, (int)Math.Round(image.Height * scale));
            var bounds = new Rectangle(0, 0, width, height);
            var pixels = new byte[checked(width * height * 4)];

            // 统一为紧密排列的 BGRA 像素，透明贴图用白底识别。
            using (var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb))
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    graphics.Clear(Color.White);
                    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    graphics.PixelOffsetMode = PixelOffsetMode.Half;
                    graphics.DrawImage(image, bounds);
                }

                var data = bitmap.LockBits(bounds, ImageLockMode.ReadOnly, bitmap.PixelFormat);
                try
                {
                    Marshal.Copy(data.Scan0, pixels, 0, pixels.Length);
                }
                finally
                {
                    bitmap.UnlockBits(data);
                }
            }

            return SoftwareBitmap.CreateCopyFromBuffer(pixels.AsBuffer(), BitmapPixelFormat.Bgra8,
                width, height, BitmapAlphaMode.Ignore);
        }
    }
}
