using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace Momento.Main
{
    internal enum DrawingTool
    {
        Pen,
        Rectangle,
        ColorMosaic
    }

    // 笔迹始终用原图坐标保存。预览和写回使用同一套绘制逻辑。
    internal sealed class ScrapBrush : IDisposable
    {
        internal static readonly Color InkColor = Color.FromArgb(240, 54, 54);
        private readonly DrawingTool tool;
        private readonly Size imageSize;
        private readonly List<List<PointF>> strokes = new List<List<PointF>>();
        private List<PointF> current;
        private const int CellSize = 10;
        private Bitmap colorGrid;

        public ScrapBrush(Size imageSize, DrawingTool tool = DrawingTool.Pen)
        {
            this.imageSize = imageSize;
            this.tool = tool;
        }

        public bool HasStrokes => strokes.Count > 0;
        public bool IsMosaic => tool == DrawingTool.ColorMosaic;
        private bool IsBox => tool == DrawingTool.Rectangle || IsMosaic;

        public void Dispose()
        {
            colorGrid?.Dispose();
            colorGrid = null;
        }

        private PointF ToImage(Point point, Rectangle bounds)
        {
            var mapped = new PointF((point.X - bounds.X) * (float)imageSize.Width / bounds.Width,
                                    (point.Y - bounds.Y) * (float)imageSize.Height / bounds.Height);
            if (IsBox)
            {
                // 描边落在像素中心，马赛克则可以延伸到最右、最下的像素边界。
                int inset = tool == DrawingTool.Rectangle ? 1 : 0;
                mapped.X = Math.Max(0, Math.Min(imageSize.Width - inset, mapped.X));
                mapped.Y = Math.Max(0, Math.Min(imageSize.Height - inset, mapped.Y));
            }
            return mapped;
        }

        public void Start(Point point, Rectangle bounds)
        {
            End();
            if (!bounds.Contains(point))
            {
                return;
            }
            current = new List<PointF> { ToImage(point, bounds) };
            strokes.Add(current);
        }

        public void SelectAll()
        {
            if (IsMosaic)
            {
                End();
                strokes.Add(new List<PointF> { PointF.Empty, new PointF(imageSize.Width, imageSize.Height) });
            }
        }

        public bool Move(Point point, Rectangle bounds, bool square = false)
        {
            if (current == null)
            {
                return false;
            }
            var next = ToImage(point, bounds);
            if (IsBox && square)
            {
                float dx = next.X - current[0].X;
                float dy = next.Y - current[0].Y;
                float side = Math.Min(Math.Abs(dx), Math.Abs(dy));
                next = new PointF(current[0].X + Math.Sign(dx) * side, current[0].Y + Math.Sign(dy) * side);
            }
            if (next == current[current.Count - 1])
            {
                return false;
            }
            // 框选只保留起点和当前对角点，移动时替换预览。
            if (IsBox && current.Count == 2)
            {
                current[1] = next;
            }
            else
            {
                current.Add(next);
            }
            return true;
        }

        private static bool HasArea(List<PointF> points)
        {
            return points.Count == 2 && points[0].X != points[1].X && points[0].Y != points[1].Y;
        }

        public void End()
        {
            if (IsBox && current != null && !HasArea(current))
            {
                strokes.RemoveAt(strokes.Count - 1);
            }
            current = null;
        }

        public void Undo()
        {
            current = null;
            if (HasStrokes)
            {
                strokes.RemoveAt(strokes.Count - 1);
            }
        }

        public void Draw(Graphics graphics, Rectangle bounds, Image image)
        {
            if (IsMosaic && HasStrokes)
            {
                DrawMosaic(graphics, bounds, image);
                return;
            }
            graphics.DrawImage(image, bounds);
            if (!HasStrokes)
            {
                return;
            }
            var state = graphics.Save();
            graphics.SetClip(bounds, CombineMode.Intersect);
            graphics.TranslateTransform(bounds.X, bounds.Y);
            graphics.ScaleTransform((float)bounds.Width / imageSize.Width, (float)bounds.Height / imageSize.Height);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var color = new SolidBrush(InkColor))
            using (var pen = new Pen(color, 3)
            {
                StartCap = LineCap.Round, EndCap = LineCap.Round,
                LineJoin = tool == DrawingTool.Rectangle ? LineJoin.Miter : LineJoin.Round
            })
            {
                foreach (var stroke in strokes)
                {
                    if (tool == DrawingTool.Rectangle)
                    {
                        if (HasArea(stroke))
                        {
                            var a = stroke[0];
                            var b = stroke[1];
                            graphics.DrawRectangle(pen, Math.Min(a.X, b.X), Math.Min(a.Y, b.Y),
                                Math.Abs(a.X - b.X), Math.Abs(a.Y - b.Y));
                        }
                    }
                    else if (stroke.Count == 1)
                    {
                        var p = stroke[0];
                        graphics.FillEllipse(color, p.X - pen.Width / 2, p.Y - pen.Width / 2, pen.Width, pen.Width);
                    }
                    else
                    {
                        graphics.DrawLines(pen, stroke.ToArray());
                    }
                }
            }
            graphics.Restore(state);
        }

        private void DrawMosaic(Graphics graphics, Rectangle bounds, Image image)
        {
            var state = graphics.Save();
            graphics.SetClip(bounds, CombineMode.Intersect);
            graphics.TranslateTransform(bounds.X, bounds.Y);
            graphics.ScaleTransform((float)bounds.Width / imageSize.Width, (float)bounds.Height / imageSize.Height);
            using (var selection = new Region())
            {
                selection.MakeEmpty();
                foreach (var stroke in strokes)
                {
                    if (!HasArea(stroke))
                    {
                        continue;
                    }
                    var a = stroke[0];
                    var b = stroke[1];
                    // 按原图整像素向外取整，缩放后拖框也不会漏掉边缘。
                    selection.Union(Rectangle.FromLTRB(
                        (int)Math.Floor(Math.Min(a.X, b.X)), (int)Math.Floor(Math.Min(a.Y, b.Y)),
                        (int)Math.Ceiling(Math.Max(a.X, b.X)), (int)Math.Ceiling(Math.Max(a.Y, b.Y))));
                }
                // 选区内只绘制马赛克，避免半透明图像或多个重叠框重复叠色。
                var beforeClip = graphics.Save();
                graphics.ExcludeClip(selection);
                graphics.DrawImage(image, new Rectangle(Point.Empty, imageSize));
                graphics.Restore(beforeClip);
                if (!selection.IsEmpty(graphics))
                {
                    colorGrid = colorGrid ?? CreateColorGrid(image);
                    graphics.SetClip(selection, CombineMode.Intersect);
                    graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
                    graphics.PixelOffsetMode = PixelOffsetMode.Half;
                    graphics.DrawImage(colorGrid, new Rectangle(0, 0, colorGrid.Width * CellSize, colorGrid.Height * CellSize),
                        0, 0, colorGrid.Width, colorGrid.Height, GraphicsUnit.Pixel);
                }
            }
            graphics.Restore(state);
        }

        // 每格只缓存一个颜色。预乘通道求和后按总透明度还原，透明像素不污染颜色。
        private static Bitmap CreateColorGrid(Image image)
        {
            if (!(image is Bitmap source))
            {
                using (var copy = new Bitmap(image))
                {
                    return CreateColorGrid(copy);
                }
            }
            int width = source.Width, height = source.Height;
            var grid = new Bitmap((width + CellSize - 1) / CellSize, (height + CellSize - 1) / CellSize);
            var rows = new byte[width * 4 * CellSize];
            var data = source.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadOnly, PixelFormat.Format32bppPArgb);
            try
            {
                for (int top = 0; top < height; top += CellSize)
                {
                    int h = Math.Min(CellSize, height - top);
                    for (int y = 0; y < h; y++)
                    {
                        Marshal.Copy(IntPtr.Add(data.Scan0, (top + y) * data.Stride), rows, y * width * 4, width * 4);
                    }
                    for (int left = 0; left < width; left += CellSize)
                    {
                        int w = Math.Min(CellSize, width - left);
                        int a = 0, r = 0, g = 0, b = 0;
                        for (int y = 0; y < h; y++)
                        {
                            int offset = (y * width + left) * 4;
                            for (int x = 0; x < w; x++)
                            {
                                b += rows[offset++];
                                g += rows[offset++];
                                r += rows[offset++];
                                a += rows[offset++];
                            }
                        }
                        if (a != 0)
                        {
                            int count = w * h;
                            grid.SetPixel(left / CellSize, top / CellSize, Color.FromArgb((a + count / 2) / count,
                                (r * 255 + a / 2) / a, (g * 255 + a / 2) / a, (b * 255 + a / 2) / a));
                        }
                    }
                }
                return grid;
            }
            finally
            {
                source.UnlockBits(data);
            }
        }

        public Bitmap Render(Image image)
        {
            var result = new Bitmap(image.Width, image.Height, PixelFormat.Format32bppArgb);
            using (var graphics = Graphics.FromImage(result))
            {
                Draw(graphics, new Rectangle(Point.Empty, imageSize), image);
            }
            return result;
        }
    }
}
