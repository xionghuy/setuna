using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Momento.Plugins;

namespace Momento.Main
{
    internal static class RapidOcr
    {
        private const string Detection = "ch_PP-OCRv4_det_infer.onnx";
        private const string Orientation = "ch_ppocr_mobile_v2.0_cls_infer.onnx";
        private const string Recognition = "rec_ch_PP-OCRv4_infer.onnx";
        private const string Dictionary = "dict_chinese.txt";
        private const string Engine = "RapidOCR-json.exe";
        private static readonly SemaphoreSlim EngineSlot = new SemaphoreSlim(1, 1);

        // 不同贴图共享一个执行名额，避免同时加载多份模型。
        public static async Task<string> RecognizeAsync(Bitmap image, CancellationToken cancellation)
        {
            await EngineSlot.WaitAsync(cancellation).ConfigureAwait(false);
            try
            {
                return await Task.Run(() => Recognize(image, cancellation), cancellation).ConfigureAwait(false);
            }
            finally
            {
                EngineSlot.Release();
            }
        }

        internal static string PrepareEngine(string directory, CancellationToken cancellation)
        {
            // 只在首次使用或缓存损坏时写文件。原生引擎要求模型位于工作目录下的 models 子目录。
            foreach (var name in new[] { Detection, Orientation, Recognition, Dictionary })
            {
                cancellation.ThrowIfCancellationRequested();
                ResourceExtractor.ExtractResourceToFile("Momento.RapidOCR." + name, Path.Combine(directory, "models", name));
            }
            cancellation.ThrowIfCancellationRequested();
            ResourceExtractor.ExtractResourceToFile("Momento.RapidOCR.ThirdPartyNotices.txt", Path.Combine(directory, "ThirdPartyNotices.txt"));
            var exe = Path.Combine(directory, Engine);
            ResourceExtractor.ExtractResourceToFile("Momento.RapidOCR." + Engine, exe);
            return exe;
        }

        private static string Recognize(Bitmap image, CancellationToken cancellation)
        {
            var directory = Path.Combine(ResourceExtractor.RuntimeDirectory, "RapidOCR-0.2.0");
            var exe = PrepareEngine(directory, cancellation);
            cancellation.ThrowIfCancellationRequested();
            var input = EncodeImage(image);
            cancellation.ThrowIfCancellationRequested();
            var start = new ProcessStartInfo
            {
                FileName = exe,
                WorkingDirectory = directory,
                Arguments = $"--ensureAscii=1 --models=models --det={Detection} --cls={Orientation} " +
                            $"--rec={Recognition} --keys={Dictionary} --maxSideLen=1920 --numThread=2 --unClipRatio=1.6",
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                StandardOutputEncoding = Encoding.UTF8
            };
            using (var engine = Process.Start(start))
            using (var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellation))
            {
                // 管道模式不会在输入结束后自行退出。收起面板、超时和退出程序都要释放子进程。
                void Stop()
                {
                    try
                    {
                        if (!engine.HasExited)
                        {
                            engine.Kill();
                        }
                    }
                    catch (InvalidOperationException) { } // 进程已自行退出
                }

                EventHandler onExit = (s, e) => Stop();
                AppDomain.CurrentDomain.ProcessExit += onExit;
                timeout.CancelAfter(TimeSpan.FromSeconds(30));
                try
                {
                    using (timeout.Token.Register(Stop))
                    {
                        string line;
                        do
                        {
                            line = engine.StandardOutput.ReadLine();
                            if (line == null)
                            {
                                throw new IOException("RapidOCR 未完成初始化。");
                            }
                        } while (line.Trim() != "OCR init completed.");

                        // .NET Framework 在 UTF-8 控制台会自动写入 BOM。先单独结束这一行，
                        // 消费引擎对它的响应，让图片请求严格以左花括号开头。
                        if (engine.StandardInput.Encoding.GetPreamble().Length > 0)
                        {
                            engine.StandardInput.WriteLine();
                            engine.StandardOutput.ReadLine();
                        }

                        // 只经过本机匿名管道，不创建临时截图，也不占用剪贴板。
                        engine.StandardInput.Write("{\"image_base64\":\"");
                        engine.StandardInput.Write(input);
                        engine.StandardInput.WriteLine("\"}");
                        engine.StandardInput.Flush();
                        return ParseResult(engine.StandardOutput.ReadLine());
                    }
                }
                catch (Exception) when (timeout.IsCancellationRequested)
                {
                    cancellation.ThrowIfCancellationRequested();
                    throw new InvalidOperationException("识别超时，请尝试缩小截图范围。");
                }
                finally
                {
                    AppDomain.CurrentDomain.ProcessExit -= onExit;
                    Stop();
                    engine.WaitForExit(2000);
                }
            }
        }

        private static string EncodeImage(Bitmap image)
        {
            var longest = Math.Max(image.Width, image.Height);
            var scale = longest <= 800 ? 2.0 : Math.Min(1.0, 1920.0 / longest);
            var width = Math.Max(1, (int)Math.Round(image.Width * scale));
            var height = Math.Max(1, (int)Math.Round(image.Height * scale));
            using (var bitmap = new Bitmap(width, height, PixelFormat.Format24bppRgb))
            using (var stream = new MemoryStream())
            {
                using (var g = Graphics.FromImage(bitmap))
                {
                    g.Clear(Color.White);
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.PixelOffsetMode = PixelOffsetMode.Half;
                    g.DrawImage(image, 0, 0, width, height);
                }
                bitmap.Save(stream, ImageFormat.Png);
                return Convert.ToBase64String(stream.GetBuffer(), 0, (int)stream.Length);
            }
        }

        internal static string ParseResult(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                throw new InvalidOperationException("本地识别引擎已退出，请重试。");
            }
            var result = JObject.Parse(json);
            var code = (int?)result["code"];
            if (code == 101)
            {
                return string.Empty;
            }
            if (code != 100 || !(result["data"] is JArray blocks))
            {
                throw new InvalidOperationException("本地文字识别失败，请重试。");
            }

            // 文本框的返回顺序可能与阅读顺序不同。先按中心高度分行，再从左向右拼接。
            var fields = blocks.Where(b => !string.IsNullOrWhiteSpace((string)b["text"])).Select(block =>
            {
                var box = block["box"];
                var top = box.Min(p => (double)p[1]);
                var bottom = box.Max(p => (double)p[1]);
                return new
                {
                    Left = box.Min(p => (double)p[0]),
                    Center = (top + bottom) / 2,
                    Height = bottom - top,
                    Text = TextRecognition.NormalizeLine(((string)block["text"]).Trim())
                };
            }).OrderBy(field => field.Center).ToList();

            var text = new StringBuilder();
            for (int first = 0; first < fields.Count;)
            {
                var row = fields[first];
                int next = first + 1;
                while (next < fields.Count &&
                    fields[next].Center - row.Center < Math.Min(row.Height, fields[next].Height) / 2)
                {
                    next++;
                }
                if (text.Length > 0)
                {
                    text.AppendLine();
                }
                var cells = fields.GetRange(first, next - first).OrderBy(field => field.Left);
                text.Append(string.Join(" ", cells.Select(cell => cell.Text)));
                first = next;
            }
            return text.ToString();
        }
    }
}
