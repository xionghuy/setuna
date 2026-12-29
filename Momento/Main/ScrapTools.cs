using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace Momento.Main
{
    // 独立的从属窗体，不参与贴图的缩放、复制、保存或层级排序。
    internal sealed class ScrapTools : Form
    {
        private static readonly Color Accent = Color.FromArgb(29, 99, 212);
        private static readonly Color Border = Color.FromArgb(205, 213, 224);
        private readonly ToolTip hints = new ToolTip { ShowAlways = true, InitialDelay = 350, ReshowDelay = 100 };
        private readonly ScrapBase scrap;
        private readonly Button rectangle;
        private readonly Button pen;
        private readonly Button mosaic;
        private readonly Button colorMosaic;
        private readonly Button wholeImage;
        private readonly Button recognize;
        private readonly Button done;
        private readonly Button undo;
        private readonly Button cancel;
        private readonly Button close;
        private readonly Button copy;
        private readonly Label title;
        private readonly TextBox output;
        private bool drawing;
        private bool reading;
        private CancellationTokenSource recognition;

        protected override bool ShowWithoutActivation => true;

        public ScrapTools(ScrapBase scrap)
        {
            this.scrap = scrap;
            Text = "贴图工具";
            FormBorderStyle = FormBorderStyle.None;
            MinimumSize = new Size(1, 1);
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            AutoScaleMode = AutoScaleMode.None;
            DoubleBuffered = true;
            BackColor = Color.White;
            ForeColor = Color.FromArgb(37, 48, 66);
            Font = SystemFonts.MessageBoxFont;

            rectangle = AddTool("框选", ScrapBrush.InkColor, (s, e) => scrap.BeginDrawing(DrawingTool.Rectangle));
            pen = AddTool("画笔", ScrapBrush.InkColor, (s, e) => scrap.BeginDrawing(DrawingTool.Pen));
            mosaic = AddTool("马赛克", ScrapBrush.InkColor, (s, e) => scrap.BeginDrawing(DrawingTool.Mosaic));
            hints.SetToolTip(mosaic, "灰阶马赛克（完全遮挡）");
            colorMosaic = AddTool("彩色马赛克", Accent, (s, e) => scrap.BeginDrawing(DrawingTool.ColorMosaic));
            hints.SetToolTip(colorMosaic, "彩色马赛克（保留原图色彩）");
            wholeImage = AddTool("整图马赛克", Accent, (s, e) => scrap.MosaicAll(), "Ctrl+A");
            recognize = AddTool("提取文字", ScrapBrush.InkColor, RecognizeClick);
            done = AddTool("完成", Color.FromArgb(14, 151, 102), (s, e) => FinishDrawing(true), "Enter");
            undo = AddTool("撤销", Accent, (s, e) => scrap.UndoStroke(), "Ctrl+Z");
            cancel = AddTool("取消", ForeColor, (s, e) => FinishDrawing(false), "Esc");
            title = new Label { Text = "提取文字", TextAlign = ContentAlignment.MiddleLeft };
            output = new TextBox
            {
                AccessibleName = "识别结果",
                Multiline = true,
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                BackColor = Color.White,
                ForeColor = ForeColor,
                ScrollBars = ScrollBars.Vertical
            };
            Controls.Add(title);
            Controls.Add(output);
            close = AddButton(new Button { Text = "收起" }, (s, e) => CloseResult());
            copy = AddButton(new Button { Text = "复制全部" }, CopyClick);
            copy.BackColor = Accent;
            copy.ForeColor = Color.White;
            copy.FlatAppearance.MouseOverBackColor = Color.FromArgb(24, 82, 179);
            DpiChanged += (s, e) => FollowScrap();
            SetMode();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                recognition?.Cancel();
                hints.Dispose();
            }
            base.Dispose(disposing);
        }

        // 避免窗口激活时给第一个图标加上默认按钮的黑色边框。
        private sealed class IconButton : Button
        {
            public override void NotifyDefault(bool value) { }
        }

        private Button AddButton(Button button, EventHandler click)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.Cursor = Cursors.Hand;
            button.BackColor = Color.White;
            button.UseVisualStyleBackColor = false;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(237, 244, 255);
            button.Click += click;
            Controls.Add(button);
            return button;
        }

        private Button AddTool(string label, Color color, EventHandler click, string shortcut = null)
        {
            var button = AddButton(new IconButton { AccessibleName = label, ForeColor = color }, click);
            hints.SetToolTip(button, shortcut == null ? label : $"{label} ({shortcut})");
            button.Paint += PaintToolIcon;
            return button;
        }

        private int Px(int value) => (int)Math.Round(value * scrap.DeviceDpi / 96.0);

        internal static Rectangle GetToolBounds(Rectangle owner, Rectangle work, Size size, int gap)
        {
            int x = owner.Right + gap;
            if (x + size.Width > work.Right && owner.Left - work.Left > work.Right - owner.Right)
            {
                x = owner.Left - gap - size.Width;
            }
            x = Math.Max(work.Left, Math.Min(x, work.Right - size.Width));
            int y = Math.Max(work.Top, Math.Min(owner.Top, work.Bottom - size.Height));
            return new Rectangle(new Point(x, y), size);
        }

        public void FollowScrap()
        {
            if (IsDisposed || Disposing)
            {
                return;
            }
            var work = Screen.FromControl(scrap).WorkingArea;
            int width = Px(reading ? 280 : 36);
            int rows = !drawing ? 5 : scrap.CanMosaicAll ? 4 : 3;
            int height = reading ? Math.Max(Px(200), Math.Min(scrap.Height, Px(440))) : Px(4) + Px(32) * rows;
            Bounds = GetToolBounds(scrap.Bounds, work, new Size(width, height), Px(4));

            if (reading)
            {
                title.SetBounds(Px(12), Px(4), Px(156), Px(30));
                close.SetBounds(width - Px(64), Px(4), Px(60), Px(30));
                output.SetBounds(Px(12), Px(44), width - Px(20), height - Px(96));
                copy.SetBounds(Px(10), height - Px(42), width - Px(20), Px(32));
            }
            else
            {
                int side = Px(32);
                int margin = (width - side) / 2;
                (drawing ? done : rectangle).SetBounds(margin, margin, side, side);
                (drawing ? undo : pen).SetBounds(margin, margin + side, side, side);
                (drawing ? cancel : mosaic).SetBounds(margin, margin + 2 * side, side, side);
                (drawing ? wholeImage : colorMosaic).SetBounds(margin, margin + 3 * side, side, side);
                recognize.SetBounds(margin, margin + 4 * side, side, side);
            }
        }

        private void SetMode()
        {
            rectangle.Visible = pen.Visible = mosaic.Visible = colorMosaic.Visible = recognize.Visible = !drawing && !reading;
            wholeImage.Visible = drawing && scrap.CanMosaicAll;
            done.Visible = undo.Visible = cancel.Visible = drawing;
            title.Visible = output.Visible = copy.Visible = close.Visible = reading;
            FollowScrap();
            Invalidate(true);
        }

        public void ShowDrawing(bool enabled)
        {
            drawing = enabled;
            SetMode();
        }

        private void FinishDrawing(bool apply)
        {
            scrap.EndDrawing(apply);
            scrap.Activate();
        }

        private async void RecognizeClick(object sender, EventArgs e)
        {
            var request = new CancellationTokenSource();
            recognition = request;
            reading = true;
            output.Text = "正在识别…";
            copy.Text = "复制全部";
            copy.Enabled = false;
            SetMode();
            try
            {
                // 使用独立快照，识别期间用户仍可关闭或编辑贴图。
                using (var image = new Bitmap(scrap.Image))
                {
                    var text = await TextRecognition.RecognizeAsync(image, request.Token);
                    if (IsDisposed || request.IsCancellationRequested)
                    {
                        return;
                    }
                    copy.Enabled = text.Length > 0;
                    output.Text = copy.Enabled ? text : "未识别到文字，请尝试截取更清晰的图片。";
                }
            }
            catch (Exception error)
            {
                if (!IsDisposed && !request.IsCancellationRequested)
                {
                    output.Text = error is InvalidOperationException ? error.Message :
                        "本地文字识别失败，请检查用户缓存目录的写入权限和磁盘空间。";
                }
            }
            finally
            {
                if (recognition == request)
                {
                    recognition = null;
                }
                request.Dispose();
            }
        }

        private void CopyClick(object sender, EventArgs e)
        {
            try
            {
                Clipboard.SetText(output.Text);
                copy.Text = "已复制";
            }
            catch (ExternalException)
            {
                copy.Text = "剪贴板忙，请重试";
            }
        }

        private void CloseResult()
        {
            recognition?.Cancel();
            reading = false;
            output.Clear();
            SetMode();
            scrap.Activate();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Alt+F4 只退出当前工具，避免从属窗体被单独销毁。
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                if (reading)
                {
                    CloseResult();
                }
                else
                {
                    scrap.Activate();
                }
            }
            base.OnFormClosing(e);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (reading && keyData == Keys.Escape)
            {
                CloseResult();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (var line = new Pen(Border))
            {
                e.Graphics.DrawRectangle(line, 0, 0, Width - 1, Height - 1);
                if (reading)
                {
                    e.Graphics.DrawLine(line, Px(8), Px(37), Width - Px(8), Px(37));
                }
            }
        }

        private void PaintToolIcon(object sender, PaintEventArgs e)
        {
            var button = (Button)sender;
            var g = e.Graphics;
            if (button == wholeImage)
            {
                TextRenderer.DrawText(g, "整图", button.Font, button.ClientRectangle, button.ForeColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
                return;
            }
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TranslateTransform(button.Width / 2f, button.Height / 2f);
            float scale = button.Width / 36f;
            g.ScaleTransform(scale, scale);
            using (var stroke = new Pen(button.ForeColor, 2f)
            {
                StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round
            })
            {
                if (sender == rectangle)
                {
                    g.DrawRectangle(stroke, -8, -8, 16, 16);
                }
                else if (sender == pen)
                {
                    g.DrawPolygon(stroke, new[] { new Point(-9, 9), new Point(-8, 4), new Point(5, -9),
                        new Point(9, -5), new Point(-4, 8) });
                    g.DrawLine(stroke, 2, -6, 6, -2);
                    g.DrawLine(stroke, 1, 9, 9, 9);
                }
                else if (sender == mosaic || sender == colorMosaic)
                {
                    using (var tile = new SolidBrush(button.ForeColor))
                    {
                        for (int y = -1; y <= 1; y++)
                        {
                            for (int x = -1; x <= 1; x++)
                            {
                                var color = sender == mosaic ? button.ForeColor :
                                    x == -1 ? Color.Coral : x == 0 ? Color.SeaGreen : Accent;
                                tile.Color = (x + y) % 2 == 0 ? color : Color.FromArgb(110, color);
                                g.FillRectangle(tile, x * 7 - 2.5f, y * 7 - 2.5f, 5, 5);
                            }
                        }
                    }
                }
                else if (sender == recognize)
                {
                    for (int i = 0; i < 4; i++)
                    {
                        g.DrawLines(stroke, new[] { new Point(-9, -5), new Point(-9, -9), new Point(-5, -9) });
                        g.RotateTransform(90);
                    }
                    g.DrawLine(stroke, -4, -4, 4, -4);
                    g.DrawLine(stroke, 0, -4, 0, 5);
                }
                else if (sender == done)
                {
                    g.DrawLines(stroke, new[] { new Point(-9, 0), new Point(-3, 6), new Point(9, -6) });
                }
                else if (sender == undo)
                {
                    g.DrawLines(stroke, new[] { new Point(-3, -9), new Point(-9, -3), new Point(-3, 3) });
                    g.DrawLine(stroke, -9, -3, 3, -3);
                    g.DrawArc(stroke, -3, -3, 12, 12, -90, 180);
                    g.DrawLine(stroke, 3, 9, -4, 9);
                }
                else if (sender == cancel)
                {
                    g.DrawLine(stroke, -7, -7, 7, 7);
                    g.DrawLine(stroke, -7, 7, 7, -7);
                }
            }
        }
    }
}
