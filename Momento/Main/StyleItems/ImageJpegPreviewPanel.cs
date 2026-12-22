using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace Momento.Main.StyleItems
{
    internal partial class ImageJpegPreviewPanel : ToolBoxForm
    {
        public ImageJpegPreviewPanel(CImageJpegStyleItem item, Image img, ImageCodecInfo icodec) : base(item)
        {
            _img = img;
            _icodec = icodec;
            UpdatePreview();
        }

        protected override void SetStyleToForm(object style)
        {
            var cimageJpegStyleItem = (CImageJpegStyleItem)style;
            InitializeComponent();
            Text = cimageJpegStyleItem.GetDisplayName();
            barQuality.Value = cimageJpegStyleItem.Quality;
            lastqvalue = barQuality.Value;
            timer1.Start();
        }

        protected override object GetStyleFromForm()
        {
            return new CImageJpegStyleItem
            {
                Quality = barQuality.Value
            };
        }

        private int UpdatePreview()
        {
            var value = barQuality.Value;
            if (_icodec == null)
            {
                return value;
            }
            lblQuality.Text = barQuality.Value.ToString();
            using (var stream = new MemoryStream())
            using (var parameters = CImageStyleItem.QualityParameters(value))
            {
                _img.Save(stream, _icodec, parameters);
                lblSize.Text = (stream.Length / 1024f).ToString("#,#.0") + " KB";
                stream.Position = 0;
                using (var decoded = new Bitmap(stream))
                {
                    var previous = picPreview.Image;
                    picPreview.Image = new Bitmap(decoded);
                    previous?.Dispose();
                }
            }
            return value;
        }

        private void picPreview_MouseDown(object sender, MouseEventArgs e)
        {
            dragpt = new Point(e.X, e.Y);
            dragpt = picPreview.PointToScreen(dragpt);
            dragpt = panel1.PointToClient(dragpt);
            panel1.Capture = true;
            drag = true;
        }

        private void picPreview_MouseUp(object sender, MouseEventArgs e)
        {
            panel1.Capture = false;
            drag = false;
        }

        private void picPreview_MouseMove(object sender, MouseEventArgs e)
        {
            if (drag)
            {
                var x = picPreview.Location.X - (dragpt.X - e.X);
                var y = picPreview.Location.Y - (dragpt.Y - e.Y);
                dragpt = new Point(e.X, e.Y);
                picPreview.SetBounds(x, y, 0, 0, BoundsSpecified.Location);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
                picPreview?.Image?.Dispose();
            }
            base.Dispose(disposing);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            var value = barQuality.Value;
            if (value != lastqvalue)
            {
                lastqvalue = UpdatePreview();
            }
        }

        private readonly Image _img;

        private readonly ImageCodecInfo _icodec;

        private bool drag;

        private Point dragpt;

        private int lastqvalue;
    }
}
