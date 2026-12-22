using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Momento.Main.Option;

namespace Momento.Main
{
    public sealed partial class CaptureForm : BaseForm
    {
        [DllImport("user32.dll")]
        private static extern IntPtr GetDC(IntPtr hwnd);

        [DllImport("user32.dll")]
        private static extern int ReleaseDC(IntPtr hwnd, IntPtr hdc);

        [DllImport("gdi32.dll")]
        private static extern int BitBlt(IntPtr hDestDC, int x, int y, int nWidth, int nHeight, IntPtr hSrcDC, int xSrc, int ySrc, int dwRop);

        public Bitmap ClipBitmap => bmpClip;

        public Point ClipStart => ptClipStart;

        public Size ClipSize => ptClipSize;

        public static Screen TargetScreen => targetScreen;

        public CaptureForm.CaptureClosedDelegate OnCaptureClose
        {
            set => CaptureClosedHandler = value;
        }

        public static Image ImgSnap
        {
            get => imgSnap;
            set
            {
                if (imgSnap != null)
                {
                    imgSnap.Dispose();
                }

                imgSnap = value;
            }
        }

        public CaptureForm(MomentoOption.MomentoOptionData opt)
        {
            InitializeComponent();
            targetScreen = GetCurrentScreen();
            CaptureForm.ImgSnap = new Bitmap(targetScreen.Bounds.Width, targetScreen.Bounds.Height, PixelFormat.Format24bppRgb);
            CaptureForm.selArea = new Form
            {
                AutoScaleMode = AutoScaleMode.None,
                BackColor = Color.Blue,
                BackgroundImageLayout = ImageLayout.None,
                ControlBox = false,
                FormBorderStyle = FormBorderStyle.None,
                MaximizeBox = false,
                MinimizeBox = false,
                MinimumSize = new Size(1, 1),
                ClientSize = new Size(1, 1),
                ShowIcon = false,
                ShowInTaskbar = false,
                SizeGripStyle = SizeGripStyle.Hide,
                StartPosition = FormStartPosition.Manual,
                Text = "CaptureSelArea",
                TopMost = true,
                Left = 0,
                Top = 0,
                Width = 1,
                Height = 1,
                Visible = false
            };
            base.AddOwnedForm(CaptureForm.selArea);
            CaptureForm.selLineHor1 = new CaptureSelLine(SelLineType.Horizon, opt.SelectLineSolid, opt.SelectLineColor);
            base.AddOwnedForm(CaptureForm.selLineHor1);
            CaptureForm.selLineHor1.Show(this);
            CaptureForm.selLineHor2 = new CaptureSelLine(SelLineType.Horizon, opt.SelectLineSolid, opt.SelectLineColor);
            base.AddOwnedForm(CaptureForm.selLineHor2);
            CaptureForm.selLineHor2.Show(this);
            CaptureForm.selLineVer1 = new CaptureSelLine(SelLineType.Vertical, opt.SelectLineSolid, opt.SelectLineColor);
            base.AddOwnedForm(CaptureForm.selLineVer1);
            CaptureForm.selLineVer1.Show(this);
            CaptureForm.selLineVer2 = new CaptureSelLine(SelLineType.Vertical, opt.SelectLineSolid, opt.SelectLineColor);
            base.AddOwnedForm(CaptureForm.selLineVer2);
            CaptureForm.selLineVer2.Show(this);
            CaptureForm.selLineHor1.Visible = false;
            CaptureForm.selLineHor2.Visible = false;
            CaptureForm.selLineVer1.Visible = false;
            CaptureForm.selLineVer2.Visible = false;
            CaptureForm.selArea.Visible = false;

            fullscreenHorLine = new CaptureSelLine(SelLineType.Horizon, opt.FullscreenCursorSolid, opt.FullscreenCursorLineColor)
            {
                ShowWhiteBackground = false
            };
            InitChildForm(fullscreenHorLine);
            fullscreenVerLine = new CaptureSelLine(SelLineType.Vertical, opt.FullscreenCursorSolid, opt.FullscreenCursorLineColor)
            {
                ShowWhiteBackground = false
            };
            InitChildForm(fullscreenVerLine);

            magnifier = new Magnifier();
            base.AddOwnedForm(magnifier);
            magnifier.Show();
            magnifier.Visible = false;

            base.Opacity = 0.99000000953674316;
        }

        void InitChildForm(Form form)
        {
            base.AddOwnedForm(form);
            form.Cursor = Cursors.Cross;
            form.Opacity = 0.0099999997764825821;

            form.Show(this);
            form.Visible = false;
        }

        public void ShowCapture(MomentoOption.MomentoOptionData opt)
        {
            if (CaptureForm.ImgSnap == null)
            {
                return;
            }
            targetScreen = GetCurrentScreen();
            if (targetScreen.Bounds.Width != CaptureForm.ImgSnap.Width || targetScreen.Bounds.Height != CaptureForm.ImgSnap.Height)
            {
                CaptureForm.ImgSnap = new Bitmap(targetScreen.Bounds.Width, targetScreen.Bounds.Height, PixelFormat.Format24bppRgb);
            }
            trd = new Thread(new ThreadStart(ThreadTask))
            {
                IsBackground = true
            };
            trd.Start();
            blAreaVisible = (opt.SelectAreaTransparent != 100);
            CaptureForm.selArea.Opacity = 1f - opt.SelectAreaTransparent / 100f;
            CaptureForm.selArea.BackColor = opt.SelectBackColor;
            if (!CaptureForm.selArea.Visible)
            {
                CaptureForm.selArea.Show(this);
            }
            SetBoundsCore(targetScreen.Bounds.X, targetScreen.Bounds.Y, targetScreen.Bounds.Width, targetScreen.Bounds.Height, BoundsSpecified.All);
            CaptureForm.selLineHor1.SetPen(opt.SelectLineSolid, opt.SelectLineColor);
            CaptureForm.selLineHor1.SetBounds(targetScreen.Bounds.X, targetScreen.Bounds.Y - 10, targetScreen.Bounds.Width, 1);
            if (!CaptureForm.selLineHor1.Visible)
            {
                CaptureForm.selLineHor1.Show(this);
            }
            CaptureForm.selLineHor2.SetPen(opt.SelectLineSolid, opt.SelectLineColor);
            CaptureForm.selLineHor2.SetBounds(targetScreen.Bounds.X, targetScreen.Bounds.Y - 10, targetScreen.Bounds.Width, 1);
            if (!CaptureForm.selLineHor2.Visible)
            {
                CaptureForm.selLineHor2.Show(this);
            }
            CaptureForm.selLineVer1.SetPen(opt.SelectLineSolid, opt.SelectLineColor);
            CaptureForm.selLineVer1.SetBounds(targetScreen.Bounds.X - 10, targetScreen.Bounds.Y, 1, targetScreen.Bounds.Height);
            if (!CaptureForm.selLineVer1.Visible)
            {
                CaptureForm.selLineVer1.Show(this);
            }
            CaptureForm.selLineVer2.SetPen(opt.SelectLineSolid, opt.SelectLineColor);
            CaptureForm.selLineVer2.SetBounds(targetScreen.Bounds.X - 10, targetScreen.Bounds.Y, 1, targetScreen.Bounds.Height);
            if (!CaptureForm.selLineVer2.Visible)
            {
                CaptureForm.selLineVer2.Show(this);
            }

            fullscreenHorLine.SetPen(opt.FullscreenCursorSolid, opt.FullscreenCursorLineColor);
            fullscreenVerLine.SetPen(opt.FullscreenCursorSolid, opt.FullscreenCursorLineColor);
            fullscreenHorLine.SetBounds(targetScreen.Bounds.X, targetScreen.Bounds.Y, targetScreen.Bounds.Width, 1);
            fullscreenVerLine.SetBounds(targetScreen.Bounds.X, targetScreen.Bounds.Y, 1, targetScreen.Bounds.Height);

            Thread.Sleep(1);
            Cursor.Clip = targetScreen.Bounds;
        }

        private Screen GetCurrentScreen()
        {
            var rectangle = new Rectangle(Cursor.Position, new Size(1, 1));
            foreach (var screen in Screen.AllScreens)
            {
                if (rectangle.IntersectsWith(screen.Bounds))
                {
                    return screen;
                }
            }
            return Screen.PrimaryScreen;
        }

        private void ThreadTask()
        {
            var flag = CaptureForm.CopyFromScreen(CaptureForm.ImgSnap, new Point(targetScreen.Bounds.X, targetScreen.Bounds.Y));
            if (flag)
            {
                base.Invoke(new CaptureForm.ShowFormDelegate(ShowForm));
                return;
            }
            base.Invoke(new CaptureForm.ShowFormDelegate(CancelForm));
        }

        public static bool CopyFromScreen(Image img, Point location, bool includeCursor = true)
        {
            var source = GetDC(IntPtr.Zero);
            if (source == IntPtr.Zero)
            {
                return false;
            }

            try
            {
                using (var graphics = Graphics.FromImage(img))
                {
                    var destination = graphics.GetHdc();
                    try
                    {
                        if (BitBlt(destination, 0, 0, img.Width, img.Height, source,
                            location.X, location.Y, SRCCOPY | CAPTUREBLT) == 0)
                        {
                            return false;
                        }

                        if (includeCursor && Mainform.Instance.optMomento.Momento.CursorEnabled)
                        {
                            var cursorPos = Cursor.Position;
                            cursorPos.Offset(-location.X, -location.Y);
                            WindowsAPI.DrawCursorImageToScreenImage(cursorPos, destination);
                        }
                        return true;
                    }
                    finally
                    {
                        graphics.ReleaseHdc(destination);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return false;
            }
            finally
            {
                ReleaseDC(IntPtr.Zero, source);
            }
        }

        private void ShowForm()
        {
            Cursor.Current = Cursors.Cross;

            base.Opacity = 0.0099999997764825821;
            base.Visible = true;
            base.Opacity = 0.0099999997764825821;

            if (Mainform.Instance.optMomento.Momento.FullscreenCursor)
            {
                fullscreenHorLine.Opacity = base.Opacity;
                fullscreenHorLine.Visible = base.Visible;
                fullscreenVerLine.Opacity = base.Opacity;
                fullscreenVerLine.Visible = base.Visible;
                fullscreenHorLine.Refresh();
                fullscreenVerLine.Refresh();
            }

            if (Mainform.Instance.optMomento.Momento.MagnifierEnabled)
            {
                magnifier.Opacity = base.Opacity;
                magnifier.Visible = base.Visible;
                magnifier.Refresh();
            }

            Refresh();
            Thread.Sleep(10);
            base.Opacity = 0.99000000953674316;

            if (Mainform.Instance.optMomento.Momento.FullscreenCursor)
            {
                fullscreenHorLine.SetBounds(targetScreen.Bounds.X, targetScreen.Bounds.Y, targetScreen.Bounds.Width, 1);
                fullscreenVerLine.SetBounds(targetScreen.Bounds.X, targetScreen.Bounds.Y, 1, targetScreen.Bounds.Height);

                fullscreenHorLine.Opacity = base.Opacity;
                fullscreenVerLine.Opacity = base.Opacity;
            }

            if (Mainform.Instance.optMomento.Momento.MagnifierEnabled)
            {
                magnifier.SetLocation(magnifier.LocationType);
                magnifier.Opacity = base.Opacity;
            }
        }

        private void CancelForm()
        {
            base.DialogResult = DialogResult.Cancel;
            EndCapture();
        }

        public new void Hide()
        {
            CaptureForm.selArea.Hide();
            CaptureForm.selLineHor1.Hide();
            CaptureForm.selLineHor2.Hide();
            CaptureForm.selLineVer1.Hide();
            CaptureForm.selLineVer2.Hide();
            CaptureForm.selArea.SetBounds(targetScreen.Bounds.X, targetScreen.Bounds.Y, 1, 1);
            CaptureForm.selLineHor1.SetBounds(targetScreen.Bounds.X, targetScreen.Bounds.Y - 10, targetScreen.Bounds.Width, 1);
            CaptureForm.selLineHor2.SetBounds(targetScreen.Bounds.X, targetScreen.Bounds.Y - 10, targetScreen.Bounds.Width, 1);
            CaptureForm.selLineVer1.SetBounds(targetScreen.Bounds.X - 10, targetScreen.Bounds.Y, 1, targetScreen.Bounds.Height);
            CaptureForm.selLineVer2.SetBounds(targetScreen.Bounds.X - 10, targetScreen.Bounds.Y, 1, targetScreen.Bounds.Height);

            fullscreenHorLine.Hide();
            fullscreenVerLine.Hide();
            fullscreenHorLine.SetBounds(targetScreen.Bounds.X, targetScreen.Bounds.Y, targetScreen.Bounds.Width, 1);
            fullscreenVerLine.SetBounds(targetScreen.Bounds.X, targetScreen.Bounds.Y, 1, targetScreen.Bounds.Height);

            magnifier.Hide();

            base.Hide();
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            if (bmpClip != null)
            {
                bmpClip.Dispose();
            }
            bmpClip = null;
            base.OnClosing(e);
        }

        private void DrawSelRect()
        {
            var point = default(Point);
            var point2 = default(Point);
            ptEnd = new Point(Cursor.Position.X, Cursor.Position.Y);
            if (ptEnd.X == ptPrevEnd.X && ptEnd.Y == ptPrevEnd.Y)
            {
                return;
            }
            ptPrevEnd.X = ptEnd.X;
            ptPrevEnd.Y = ptEnd.Y;
            point.X = Math.Min(ptStart.X, ptEnd.X);
            point.Y = Math.Min(ptStart.Y, ptEnd.Y);
            point2.X = Math.Max(ptStart.X, ptEnd.X);
            point2.Y = Math.Max(ptStart.Y, ptEnd.Y);
            DrawSelectArea(point.X, point.Y, point2.X - point.X, point2.Y - point.Y, BoundsSpecified.All);
        }

        private void CaptureForm_VisibleChanged(object sender, System.EventArgs e)
        {
            if (Visible)
            {
                TopMost = true;
                Layer.LayerManager.Instance.SuspendRefresh();
            }
            else
            {
                Layer.LayerManager.Instance.ResumeRefresh();
            }
        }

        private void CaptureForm_Paint(object sender, PaintEventArgs e)
        {
            if (CaptureForm.ImgSnap != null)
            {
                e.Graphics.DrawImageUnscaled(CaptureForm.ImgSnap, 0, 0);
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
        }

        private void CaptureForm_MouseDown(object sender, MouseEventArgs e)
        {
            ptStart.X = targetScreen.Bounds.X + e.X;
            ptStart.Y = targetScreen.Bounds.Y + e.Y;
            DrawSelectArea(0, 0, 1, 1, BoundsSpecified.Size);
            blDrag = true;
        }

        private void DrawSelectArea(int x1, int y1, int x2, int y2, BoundsSpecified bound)
        {
            var rectangle = new Rectangle(CaptureForm.selArea.Location, CaptureForm.selArea.Size);
            if ((bound & BoundsSpecified.Size) != BoundsSpecified.None && blAreaVisible)
            {
                rectangle.Width = x2;
                rectangle.Height = y2;
            }
            if ((bound & BoundsSpecified.Location) != BoundsSpecified.None && blAreaVisible)
            {
                rectangle.X = x1;
                rectangle.Y = y1;
            }
            var visible = x1 != 0 || y1 != 0 || x2 != 1 || y2 != 1;
            CaptureForm.selLineHor1.Visible = visible;
            CaptureForm.selLineHor2.Visible = visible;
            CaptureForm.selLineVer1.Visible = visible;
            CaptureForm.selLineVer2.Visible = visible;
            CaptureForm.selArea.Visible = visible;
            CaptureForm.selLineHor1.SetSelSize(x1 - targetScreen.Bounds.X, x2);
            if (CaptureForm.selLineHor1.Top != y1)
            {
                CaptureForm.selLineHor1.Top = y1;
            }
            CaptureForm.selLineHor2.SetSelSize(x1 - targetScreen.Bounds.X, x2);
            if (CaptureForm.selLineHor2.Top != y1 + y2)
            {
                CaptureForm.selLineHor2.Top = y1 + y2;
            }
            CaptureForm.selLineVer1.SetSelSize(y1 - targetScreen.Bounds.Y, y2);
            if (CaptureForm.selLineVer1.Left != x1)
            {
                CaptureForm.selLineVer1.Left = x1;
            }
            CaptureForm.selLineVer2.SetSelSize(y1 - targetScreen.Bounds.Y, y2);
            if (CaptureForm.selLineVer2.Left != x1 + x2)
            {
                CaptureForm.selLineVer2.Left = x1 + x2;
            }
            if (blAreaVisible)
            {
                try
                {
                    CaptureForm.selArea.SetBounds(rectangle.X, rectangle.Y, rectangle.Width, rectangle.Height, BoundsSpecified.All);
                    CaptureForm.selArea.Refresh();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("CaptureForm DrawSelectArea Exception: " + ex.Message);
                }
            }
        }

        private void CaptureForm_MouseUp(object sender, MouseEventArgs e)
        {
            ptEnd.X = targetScreen.Bounds.X + e.X;
            ptEnd.Y = targetScreen.Bounds.Y + e.Y;
            blDrag = false;
            EntryCapture(ptStart, ptEnd);
        }

        private void CaptureForm_MouseMove(object sender, MouseEventArgs e)
        {
            if (Mainform.Instance.optMomento.Momento.FullscreenCursor)
            {
                var cursorPos = Cursor.Position;

                fullscreenHorLine.SetSelSize(0, targetScreen.Bounds.Width);
                fullscreenHorLine.Top = cursorPos.Y;
                fullscreenVerLine.SetSelSize(0, targetScreen.Bounds.Height);
                fullscreenVerLine.Left = cursorPos.X;
            }

            if (blDrag)
            {
                DrawSelRect();
            }
            else
            {
                DrawSelectArea(0, 0, 1, 1, BoundsSpecified.All);
            }

            if (Mainform.Instance.optMomento.Momento.MagnifierEnabled)
            {
                var cursorPos = Cursor.Position;
                var point = Point.Empty;
                var point2 = Point.Empty;

                if (blDrag)
                {
                    point.X = Math.Min(ptStart.X, ptEnd.X);
                    point.Y = Math.Min(ptStart.Y, ptEnd.Y);
                    point2.X = Math.Max(ptStart.X, ptEnd.X);
                    point2.Y = Math.Max(ptStart.Y, ptEnd.Y);
                }

                magnifier.SetText(cursorPos.X, cursorPos.Y, point2.X - point.X, point2.Y - point.Y);
            }
        }

        public void EntryCapture(Point lptStart, Point lptEnd)
        {
            try
            {
                var point = new Point(Math.Min(lptStart.X, lptEnd.X), Math.Min(lptStart.Y, lptEnd.Y));
                ptClipStart = point;
                var size = new Size(Math.Abs(lptStart.X - lptEnd.X), Math.Abs(lptStart.Y - lptEnd.Y));
                ptClipSize = size;
                if (size.Width < 10 || size.Height < 10)
                {
                    base.DialogResult = DialogResult.Cancel;
                }
                else
                {
                    CreateClip(point, size);
                    base.DialogResult = DialogResult.OK;
                    CaptureForm.rctLast = new Rectangle(point, size);
                }
                EndCapture();
            }
            catch (Exception ex)
            {
                Console.WriteLine("EntryCaptureException: " + ex.Message);
            }
        }

        private void EndCapture()
        {
            Hide();
            if (CaptureClosedHandler != null)
            {
                CaptureClosedHandler(this);
            }
        }

        private void CreateClip(Point pt, Size size)
        {
            if (bmpClip != null)
            {
                bmpClip.Dispose();
            }
            bmpClip = new Bitmap(size.Width, size.Height, PixelFormat.Format24bppRgb);
            using (var graphics = Graphics.FromImage(bmpClip))
            {
                graphics.DrawImageUnscaled(CaptureForm.ImgSnap, -(pt.X - targetScreen.Bounds.X), -(pt.Y - targetScreen.Bounds.Y));
            }
        }

        private void CaptureForm_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '0')
            {
                var rectangle = CaptureForm.rctLast;
                EntryCapture(new Point(rectangle.Left, rectangle.Top), new Point(rectangle.Right, rectangle.Bottom));
                return;
            }
            if (e.KeyChar == '\u001b')
            {
                base.DialogResult = DialogResult.Cancel;
                EndCapture();
            }
        }

        private void CaptureForm_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.V && Clipboard.ContainsImage())
            {
                ptClipStart = Cursor.Position;
                bmpClip = (Bitmap)Clipboard.GetImage();
                base.DialogResult = DialogResult.OK;
                EndCapture();
            }
        }

        private const int SRCCOPY = 13369376;

        private const int CAPTUREBLT = 1073741824;

        private static Image imgSnap;

        private Bitmap bmpClip;

        private bool blDrag;

        private Point ptStart;

        private Point ptEnd;

        private Point ptPrevEnd;

        private Point ptClipStart;

        private Size ptClipSize;

        private static Screen targetScreen;

        private static Form selArea;

        private static CaptureSelLine selLineVer1;

        private static CaptureSelLine selLineVer2;

        private static CaptureSelLine selLineHor1;

        private static CaptureSelLine selLineHor2;

        private bool blAreaVisible;

        private static Rectangle rctLast = new Rectangle(0, 0, 0, 0);

        public CaptureForm.CaptureClosedDelegate CaptureClosedHandler;

        private Thread trd;

        public delegate void CaptureClosedDelegate(CaptureForm cform);

        private delegate void ShowFormDelegate();

        private static CaptureSelLine fullscreenHorLine;
        private static CaptureSelLine fullscreenVerLine;

        private static Magnifier magnifier;
    }
}
