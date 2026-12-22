using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace Momento.Main
{
    internal enum DrawingTool
    {
        Pen,
        Rectangle
    }

    // 笔迹始终用原图坐标保存。预览和写回使用同一套绘制逻辑。
    internal sealed class ScrapBrush
    {
        internal static readonly Color InkColor = Color.FromArgb(240, 54, 54);
        private readonly DrawingTool tool;
        private readonly Size imageSize;
        private readonly List<List<PointF>> strokes = new List<List<PointF>>();
        private List<PointF> current;

        public ScrapBrush(Size imageSize, DrawingTool tool = DrawingTool.Pen)
        {
            this.imageSize = imageSize;
            this.tool = tool;
        }

        public bool HasStrokes => strokes.Count > 0;

        private PointF ToImage(Point point, Rectangle bounds)
        {
            var mapped = new PointF((point.X - bounds.X) * (float)imageSize.Width / bounds.Width,
                                    (point.Y - bounds.Y) * (float)imageSize.Height / bounds.Height);
            if (tool == DrawingTool.Rectangle)
            {
                mapped.X = Math.Max(0, Math.Min(imageSize.Width - 1, mapped.X));
                mapped.Y = Math.Max(0, Math.Min(imageSize.Height - 1, mapped.Y));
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

        public bool Move(Point point, Rectangle bounds, bool square = false)
        {
            if (current == null)
            {
                return false;
            }
            var next = ToImage(point, bounds);
            if (tool == DrawingTool.Rectangle && square)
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
            if (tool == DrawingTool.Rectangle && current.Count == 2)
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
            if (tool == DrawingTool.Rectangle && current != null && !HasArea(current))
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

        public void Draw(Graphics graphics, Rectangle bounds)
        {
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

        public Bitmap Render(Image image)
        {
            var result = new Bitmap(image.Width, image.Height, PixelFormat.Format32bppArgb);
            using (var graphics = Graphics.FromImage(result))
            {
                graphics.DrawImageUnscaled(image, 0, 0);
                Draw(graphics, new Rectangle(Point.Empty, imageSize));
            }
            return result;
        }
    }
}
