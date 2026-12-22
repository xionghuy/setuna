using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Momento
{
    public partial class ClickCapture : BaseForm
    {
        public event ClickCapture.ClipCaptureDelegate ClickCaptureEvent;

        public ClickCapture(bool[] values)
        {
            InitializeComponent();
            ClickFlags = values;
            CursorRect = new Rectangle(0, 0, 1, 1);
            ClickPosition = ClickCapture.ClickPositionType.CP0;
        }

        public bool[] ClickFlags
        {
            set
            {
                if (value.Length < 10)
                {
                    return;
                }
                CC1 = value[1];
                CC2 = value[2];
                CC3 = value[3];
                CC4 = value[4];
                CC6 = value[6];
                CC7 = value[7];
                CC8 = value[8];
                CC9 = value[9];
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (Cursor.Position == LastMousePosition)
            {
                return;
            }
            var screen = Screen.FromPoint(Cursor.Position);
            if (MaximumSize != screen.Bounds.Size)
            {
                MaximumSize = screen.Bounds.Size;
            }
            int num4;
            int num3;
            int num2;
            var num = num2 = (num3 = (num4 = int.MaxValue));
            if (CC8)
            {
                num2 = Cursor.Position.Y - screen.Bounds.Top;
            }
            if (CC4)
            {
                num = Cursor.Position.X - screen.Bounds.Left;
            }
            if (CC6)
            {
                num3 = screen.Bounds.Right - Cursor.Position.X;
            }
            if (CC2)
            {
                num4 = screen.Bounds.Bottom - Cursor.Position.Y;
            }
            var num5 = Math.Min(num2, num4);
            num5 = Math.Min(num5, num);
            num5 = Math.Min(num5, num3);
            var clickPositionType = ClickCapture.ClickPositionType.CP0;
            if (num5 < 2147483647)
            {
                if (num5 == num2)
                {
                    clickPositionType = ClickCapture.ClickPositionType.CP8;
                }
                else if (num5 == num)
                {
                    clickPositionType = ClickCapture.ClickPositionType.CP4;
                }
                else if (num5 == num3)
                {
                    clickPositionType = ClickCapture.ClickPositionType.CP6;
                }
                else if (num5 == num4)
                {
                    clickPositionType = ClickCapture.ClickPositionType.CP2;
                }
                else
                {
                    clickPositionType = ClickCapture.ClickPositionType.CP0;
                }
            }
            double num9;
            double num8;
            double num7;
            var num6 = num7 = (num8 = (num9 = double.MaxValue));
            if (CC7)
            {
                var num10 = Cursor.Position.X - screen.Bounds.Left;
                var num11 = Cursor.Position.Y - screen.Bounds.Top;
                num7 = Math.Abs(Math.Sqrt(num10 * num10 + num11 * num11));
            }
            if (CC9)
            {
                var num10 = screen.Bounds.Right - Cursor.Position.X;
                var num11 = Cursor.Position.Y - screen.Bounds.Top;
                num6 = Math.Abs(Math.Sqrt(num10 * num10 + num11 * num11));
            }
            if (CC1)
            {
                var num10 = Cursor.Position.X - screen.Bounds.Left;
                var num11 = screen.Bounds.Bottom - Cursor.Position.Y;
                num8 = Math.Abs(Math.Sqrt(num10 * num10 + num11 * num11));
            }
            if (CC3)
            {
                var num10 = screen.Bounds.Right - Cursor.Position.X;
                var num11 = screen.Bounds.Bottom - Cursor.Position.Y;
                num9 = Math.Abs(Math.Sqrt(num10 * num10 + num11 * num11));
            }
            var num12 = Math.Min(num7, num6);
            num12 = Math.Min(num12, num8);
            num12 = Math.Min(num12, num9);
            if (num12 < 1.7976931348623157E+308)
            {
                if (num12 == num7)
                {
                    if (clickPositionType != ClickCapture.ClickPositionType.CP4 && clickPositionType != ClickCapture.ClickPositionType.CP8 && num12 < num5)
                    {
                        clickPositionType = ClickCapture.ClickPositionType.CP7;
                    }
                }
                else if (num12 == num6)
                {
                    if (clickPositionType != ClickCapture.ClickPositionType.CP6 && clickPositionType != ClickCapture.ClickPositionType.CP8 && num12 < num5)
                    {
                        clickPositionType = ClickCapture.ClickPositionType.CP9;
                    }
                }
                else if (num12 == num8)
                {
                    if (clickPositionType != ClickCapture.ClickPositionType.CP4 && clickPositionType != ClickCapture.ClickPositionType.CP2 && num12 < num5)
                    {
                        clickPositionType = ClickCapture.ClickPositionType.CP1;
                    }
                }
                else if (num12 == num9 && clickPositionType != ClickCapture.ClickPositionType.CP6 && clickPositionType != ClickCapture.ClickPositionType.CP2 && num12 < num5)
                {
                    clickPositionType = ClickCapture.ClickPositionType.CP3;
                }
            }
            if (ClickPosition != clickPositionType)
            {
                ClickPosition = clickPositionType;
                LastMousePosition = Cursor.Position;
                switch (clickPositionType)
                {
                    case ClickCapture.ClickPositionType.CP7:
                        SetBoundsCore(screen.Bounds.Left, screen.Bounds.Top, 1, 1, BoundsSpecified.All);
                        break;
                    case ClickCapture.ClickPositionType.CP8:
                        SetBoundsCore(screen.Bounds.Left, screen.Bounds.Top, screen.Bounds.Width, 1, BoundsSpecified.All);
                        break;
                    case ClickCapture.ClickPositionType.CP9:
                        SetBoundsCore(screen.Bounds.Right - 1, screen.Bounds.Top, 1, 1, BoundsSpecified.All);
                        break;
                    case ClickCapture.ClickPositionType.CP4:
                        SetBoundsCore(screen.Bounds.Left, screen.Bounds.Top, 1, screen.Bounds.Height, BoundsSpecified.All);
                        break;
                    case ClickCapture.ClickPositionType.CP6:
                        SetBoundsCore(screen.Bounds.Right - 1, screen.Bounds.Top, 1, screen.Bounds.Height, BoundsSpecified.All);
                        break;
                    case ClickCapture.ClickPositionType.CP1:
                        SetBoundsCore(screen.Bounds.Left, screen.Bounds.Bottom - 1, 1, 1, BoundsSpecified.All);
                        break;
                    case ClickCapture.ClickPositionType.CP2:
                        SetBoundsCore(screen.Bounds.Left, screen.Bounds.Bottom - 1, screen.Bounds.Width, 1, BoundsSpecified.All);
                        break;
                    case ClickCapture.ClickPositionType.CP3:
                        SetBoundsCore(screen.Bounds.Right - 1, screen.Bounds.Bottom - 1, 1, 1, BoundsSpecified.All);
                        break;
                }
                if (clickPositionType == ClickCapture.ClickPositionType.CP0 && base.Visible)
                {
                    base.Visible = false;
                }
                if (clickPositionType != ClickCapture.ClickPositionType.CP0 && !base.Visible)
                {
                    base.Visible = true;
                }
                Refresh();
            }
            CursorRect.Location = Cursor.Position;
            if (base.Bounds.IntersectsWith(CursorRect))
            {
                try
                {
                    ClickCapture.Win32Api.SetWindowPos((int)base.Handle, 0, 0, 0, 0, 0, 83U);
                }
                catch
                {
                    Console.WriteLine("SetWindowPos Error");
                }
            }
        }

        private ClickCapture.ClickPositionType ClickPosition { get; set; }

        private Point LastMousePosition { get; set; }

        public void Restart()
        {
            base.Visible = true;
            timer1.Start();
        }

        public void Stop()
        {
            timer1.Stop();
            base.Visible = false;
        }

        private void ClickCapture_Click(object sender, EventArgs e)
        {
            if (ClickCaptureEvent != null)
            {
                ClickCaptureEvent(sender, e);
            }
        }

        private bool CC7;

        private bool CC8;

        private bool CC9;

        private bool CC4;

        private bool CC6;

        private bool CC1;

        private bool CC2;

        private bool CC3;

        private Rectangle CursorRect;

        public delegate void ClipCaptureDelegate(object sender, EventArgs e);

        private class Win32Api
        {
            [DllImport("user32.dll")]
            public static extern bool SetWindowPos(int hWnd, int hWndAfter, int X, int Y, int cx, int cy, uint uFlags);
        }

        private enum ClickPositionType
        {
            CP7,
            CP8,
            CP9,
            CP4,
            CP6,
            CP1,
            CP2,
            CP3,
            CP0
        }
    }
}
