using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Momento.Main.Tests
{
    [TestClass]
    public class ScrapToolsTests
    {
        [TestMethod]
        public void ToolsPreferRightAndFollowTopEdge()
        {
            var owner = new Rectangle(200, 70, 400, 300);
            var work = new Rectangle(0, 0, 1024, 768);
            var bounds = ScrapTools.GetToolBounds(owner, work, new Size(36, 164), 4);
            Assert.AreEqual(new Point(604, 70), bounds.Location);
        }

        [TestMethod]
        public void ResultPanelFitsOnSecondaryMonitorAtBottomRight()
        {
            var owner = new Rectangle(-450, -150, 448, 150);
            var work = new Rectangle(-1920, -1080, 1920, 1080);
            var bounds = ScrapTools.GetToolBounds(owner, work, new Size(420, 300), 9);
            Assert.IsTrue(work.Contains(bounds));
            Assert.AreEqual(owner.Left - 9, bounds.Right);
            Assert.AreEqual(work.Bottom, bounds.Bottom);
        }

        [TestMethod]
        public void BrushMapsZoomedCoordinatesAndUndoesOneStroke()
        {
            using (var original = new Bitmap(200, 100))
            {
                var brush = new ScrapBrush(original.Size);
                var view = new Rectangle(2, 2, 100, 50);
                brush.Start(new Point(12, 12), view);
                brush.Move(new Point(72, 12), view);
                brush.End();
                brush.Start(new Point(32, 32), view);
                brush.End();
                using (var result = brush.Render(original))
                {
                    Assert.AreEqual(original.Size, result.Size);
                    Assert.IsTrue(result.GetPixel(60, 60).A > 0);
                }
                brush.Undo();
                using (var result = brush.Render(original))
                {
                    Assert.AreEqual(0, result.GetPixel(60, 60).A);
                    Assert.IsTrue(result.GetPixel(60, 20).R > 200);
                    Assert.AreEqual(0, original.GetPixel(60, 20).A);
                }
                brush.Undo();
                Assert.IsFalse(brush.HasStrokes);
            }
        }

        [TestMethod]
        public void RectanglePreviewUsesOnlyLatestCornerDuringReverseDragAtHalfScale()
        {
            using (var original = new Bitmap(200, 100))
            {
                var view = new Rectangle(2, 2, 100, 50);
                var frame = new ScrapBrush(original.Size, DrawingTool.Rectangle);
                frame.Start(new Point(82, 42), view);
                frame.Move(new Point(52, 22), view);
                frame.Move(new Point(12, 12), view);
                using (var preview = frame.Render(original))
                {
                    var red = Color.FromArgb(240, 54, 54).ToArgb();
                    Assert.AreEqual(red, preview.GetPixel(20, 50).ToArgb());
                    Assert.AreEqual(red, preview.GetPixel(160, 50).ToArgb());
                    Assert.AreEqual(red, preview.GetPixel(90, 20).ToArgb());
                    Assert.AreEqual(red, preview.GetPixel(90, 80).ToArgb());
                    Assert.AreEqual(0, preview.GetPixel(100, 50).A);
                }
            }
        }

        [TestMethod]
        public void SquareModeKeepsSidesEqualDuringUnevenDrag()
        {
            using (var original = new Bitmap(100, 100))
            {
                var view = new Rectangle(Point.Empty, original.Size);
                var frame = new ScrapBrush(original.Size, DrawingTool.Rectangle);
                frame.Start(new Point(10, 10), view);
                frame.Move(new Point(70, 45), view, true);
                frame.End();
                using (var result = frame.Render(original))
                {
                    var offsets = Enumerable.Range(25, 75);
                    var right = offsets.Last(x => result.GetPixel(x, 20).A > 0);
                    var bottom = offsets.Last(y => result.GetPixel(20, y).A > 0);
                    Assert.AreEqual(right, bottom);
                }
            }
        }

        [TestMethod]
        public void UndoRemovesOnlyLastRectangle()
        {
            using (var original = new Bitmap(100, 50))
            {
                var view = new Rectangle(Point.Empty, original.Size);
                var frame = new ScrapBrush(original.Size, DrawingTool.Rectangle);
                frame.Start(new Point(5, 5), view);
                frame.Move(new Point(40, 40), view);
                frame.End();
                frame.Start(new Point(55, 5), view);
                frame.Move(new Point(90, 40), view);
                frame.End();
                frame.Undo();
                using (var result = frame.Render(original))
                {
                    Assert.IsTrue(result.GetPixel(5, 20).A > 0);
                    Assert.AreEqual(0, result.GetPixel(55, 20).A);
                }
                frame.Undo();
                Assert.IsFalse(frame.HasStrokes);
            }
        }

        [DataTestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void BoxToolsIgnoreClicksAndDragsWithZeroArea(bool mosaic)
        {
            var view = new Rectangle(0, 0, 100, 50);
            var frame = new ScrapBrush(view.Size, mosaic ? DrawingTool.Mosaic : DrawingTool.Rectangle);
            frame.Start(new Point(10, 10), view);
            frame.End();
            Assert.IsFalse(frame.HasStrokes);
            foreach (var end in new[] { new Point(10, 30), new Point(30, 10) })
            {
                frame.Start(new Point(10, 10), view);
                frame.Move(end, view);
                frame.End();
                Assert.IsFalse(frame.HasStrokes);
            }
        }

        [TestMethod]
        public void MosaicFollowsReverseDragAtHalfScaleAndLeavesOutsidePixelsUntouched()
        {
            using (var original = new Bitmap(160, 80))
            using (var brush = new ScrapBrush(original.Size, DrawingTool.Mosaic))
            {
                using (var g = Graphics.FromImage(original))
                {
                    g.Clear(Color.Blue);
                }
                var view = new Rectangle(3, 5, 80, 40);
                brush.Start(new Point(63, 35), view);
                brush.Move(new Point(10, 6), view);
                brush.Move(new Point(23, 15), view);
                using (var preview = new Bitmap(86, 50))
                using (var g = Graphics.FromImage(preview))
                {
                    brush.Draw(g, view, original);
                    Assert.AreNotEqual(Color.Blue.ToArgb(), preview.GetPixel(42, 20).ToArgb());
                    Assert.AreEqual(Color.Blue.ToArgb(), preview.GetPixel(42, 10).ToArgb());
                }
                brush.End();
                using (var result = brush.Render(original))
                {
                    Assert.AreNotEqual(Color.Blue.ToArgb(), result.GetPixel(40, 20).ToArgb());
                    Assert.AreNotEqual(Color.Blue.ToArgb(), result.GetPixel(119, 59).ToArgb());
                    Assert.AreEqual(Color.Blue.ToArgb(), result.GetPixel(79, 19).ToArgb());
                    Assert.AreEqual(Color.Blue.ToArgb(), result.GetPixel(80, 60).ToArgb());
                    Assert.AreEqual(Color.Blue.ToArgb(), original.GetPixel(79, 20).ToArgb());
                }
            }
        }

        [TestMethod]
        public void MosaicFullyReplacesUnderlyingPixelsWithSharpOpaqueGrayBlocks()
        {
            using (var clear = new Bitmap(83, 79))
            using (var colored = new Bitmap(clear.Width, clear.Height))
            using (var brush = new ScrapBrush(clear.Size, DrawingTool.Mosaic))
            {
                using (var g = Graphics.FromImage(colored))
                {
                    g.Clear(Color.Red);
                    g.FillRectangle(Brushes.Lime, 10, 12, 60, 20);
                }
                var view = new Rectangle(Point.Empty, clear.Size);
                brush.Start(Point.Empty, view);
                brush.Move(new Point(100, 100), view);
                brush.End();
                using (var first = brush.Render(clear))
                using (var second = brush.Render(colored))
                {
                    int min = 255, max = 0;
                    for (int y = 0; y < view.Height; y++)
                    {
                        for (int x = 0; x < view.Width; x++)
                        {
                            var pixel = first.GetPixel(x, y);
                            Assert.AreEqual(pixel, second.GetPixel(x, y));
                            Assert.AreEqual(255, pixel.A);
                            Assert.IsTrue(pixel.R == pixel.G && pixel.G == pixel.B);
                            Assert.AreEqual(first.GetPixel(x / 10 * 10, y / 10 * 10), pixel);
                            min = Math.Min(min, pixel.R);
                            max = Math.Max(max, pixel.R);
                        }
                    }
                    Assert.IsTrue(max - min >= 230);
                }
            }
        }

        [TestMethod]
        public void MosaicClipsAtEdgesAndUndoesOnlyLastSelection()
        {
            using (var original = new Bitmap(64, 32))
            using (var brush = new ScrapBrush(original.Size, DrawingTool.Mosaic))
            {
                var view = new Rectangle(Point.Empty, original.Size);
                brush.Start(new Point(40, 25), view);
                brush.Move(new Point(-10, -10), view);
                brush.End();
                brush.Start(new Point(20, 10), view);
                brush.Move(new Point(100, 80), view);
                brush.End();
                using (var both = brush.Render(original))
                {
                    Assert.AreEqual(255, both.GetPixel(0, 0).A);
                    Assert.AreEqual(255, both.GetPixel(63, 31).A);
                    brush.Undo();
                    using (var result = brush.Render(original))
                    {
                        Assert.AreEqual(255, result.GetPixel(30, 15).A);
                        Assert.AreEqual(both.GetPixel(30, 15), result.GetPixel(30, 15));
                        Assert.AreEqual(original.GetPixel(63, 31), result.GetPixel(63, 31));
                    }
                }
                brush.Undo();
                Assert.IsFalse(brush.HasStrokes);
            }
        }

        [TestMethod]
        public void ColorMosaicAveragesEachBlockAndClipsPartialEdgeBlocks()
        {
            using (var image = new Bitmap(23, 13, System.Drawing.Imaging.PixelFormat.Format24bppRgb))
            using (var brush = new ScrapBrush(image.Size, DrawingTool.ColorMosaic))
            {
                using (var g = Graphics.FromImage(image))
                {
                    g.Clear(Color.Red);
                    g.FillRectangle(Brushes.Blue, 5, 0, 5, 10);
                    g.FillRectangle(Brushes.Lime, 10, 0, 10, 10);
                    g.FillRectangle(Brushes.Gold, 20, 10, 3, 3);
                }
                brush.SelectAll();
                using (var result = brush.Render(image))
                {
                    var purple = Color.FromArgb(128, 0, 128).ToArgb();
                    Assert.AreEqual(purple, result.GetPixel(0, 0).ToArgb());
                    Assert.AreEqual(purple, result.GetPixel(9, 9).ToArgb());
                    Assert.AreEqual(Color.Lime.ToArgb(), result.GetPixel(10, 9).ToArgb());
                    Assert.AreEqual(Color.Red.ToArgb(), result.GetPixel(9, 10).ToArgb());
                    Assert.AreEqual(Color.Gold.ToArgb(), result.GetPixel(22, 12).ToArgb());
                    Assert.AreEqual(Color.Blue.ToArgb(), image.GetPixel(9, 9).ToArgb());
                }
            }
        }

        [TestMethod]
        public void ColorMosaicRespectsAlphaAndUndoRestoresPreviousSelection()
        {
            using (var image = new Bitmap(30, 20))
            using (var brush = new ScrapBrush(image.Size, DrawingTool.ColorMosaic))
            {
                using (var g = Graphics.FromImage(image))
                {
                    g.FillRectangle(Brushes.Red, 0, 0, 5, 20);
                    g.FillRectangle(Brushes.Blue, 10, 0, 5, 20);
                }
                var view = new Rectangle(3, 4, 15, 10);
                brush.Start(new Point(7, 12), view);
                brush.Move(new Point(4, 5), view);
                brush.End();
                brush.SelectAll();
                using (var result = brush.Render(image))
                {
                    Assert.AreEqual(Color.FromArgb(128, 255, 0, 0), result.GetPixel(3, 4));
                    Assert.AreEqual(Color.FromArgb(128, 0, 0, 255), result.GetPixel(17, 12));
                    Assert.AreEqual(0, result.GetPixel(24, 15).A);
                }
                brush.Undo();
                using (var result = brush.Render(image))
                {
                    Assert.AreEqual(128, result.GetPixel(7, 8).A);
                    Assert.AreEqual(0, result.GetPixel(8, 8).A);
                    Assert.AreEqual(255, result.GetPixel(1, 8).A);
                    Assert.AreEqual(0, result.GetPixel(17, 12).A);
                }
                brush.Undo();
                Assert.IsFalse(brush.HasStrokes);
            }
        }

        [TestMethod]
        public void RecognitionKeepsEnglishWordBoundaries()
        {
            Assert.AreEqual("截图文字 Hello World 2026", TextRecognition.NormalizeLine("截 图 文 字 Hello World 2026"));
        }

        [TestMethod]
        public void RapidOcrGroupsFieldsOnTheSameRowAndKeepsLineBreaks()
        {
            const string json = @"{""code"":100,""data"":[
                {""box"":[[60,10],[110,10],[110,30],[60,30]],""text"":""3:00 PM""},
                {""box"":[[4,12],[36,12],[36,32],[4,32]],""text"":""时 间""},
                {""box"":[[4,44],[120,44],[120,64],[4,64]],""text"":""Hello World""}]}";
            Assert.AreEqual("时间 3:00 PM" + Environment.NewLine + "Hello World", RapidOcr.ParseResult(json));
        }

        [TestMethod]
        public void RapidOcrDistinguishesNoTextFromEngineErrors()
        {
            Assert.AreEqual(string.Empty, RapidOcr.ParseResult("{\"code\":101,\"data\":\"No text\"}"));
            Assert.ThrowsException<InvalidOperationException>(() => RapidOcr.ParseResult("{\"code\":299}"));
            Assert.ThrowsException<InvalidOperationException>(() => RapidOcr.ParseResult(null));
        }

        [TestMethod]
        public void EmbeddedOcrReusesValidFilesAndRepairsMissingOrDamagedOnes()
        {
            var directory = Path.Combine(Path.GetTempPath(), "Momento-" + Guid.NewGuid().ToString("N"));
            try
            {
                var engine = RapidOcr.PrepareEngine(directory, CancellationToken.None);
                var models = Path.Combine(directory, "models");
                Assert.AreEqual(3, Directory.GetFiles(models, "*.onnx").Length);
                Assert.IsTrue(File.Exists(Path.Combine(directory, "ThirdPartyNotices.txt")));
                var dictionary = Path.Combine(models, "dict_chinese.txt");
                var original = File.ReadAllBytes(dictionary);
                // 保持长度不变，验证完整性校验能发现损坏。
                File.WriteAllBytes(dictionary, new byte[original.Length]);
                var model = Directory.GetFiles(models, "*.onnx").First();
                File.Delete(model);
                File.SetLastWriteTimeUtc(engine, new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc));
                var timestamp = File.GetLastWriteTimeUtc(engine);

                RapidOcr.PrepareEngine(directory, CancellationToken.None);
                CollectionAssert.AreEqual(original, File.ReadAllBytes(dictionary));
                Assert.IsTrue(File.Exists(model));
                Assert.AreEqual(timestamp, File.GetLastWriteTimeUtc(engine));
                Assert.AreEqual(0, Directory.GetFiles(directory, "*.tmp", SearchOption.AllDirectories).Length);
            }
            finally
            {
                if (Directory.Exists(directory))
                {
                    Directory.Delete(directory, true);
                }
            }
        }
    }
}
