using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace Momento.Main.StyleItems
{
    public partial class ScrapDrawForm : BaseForm
    {
        public ScrapDrawForm(ScrapBase scrap)
        {
            InitializeComponent();
            _scrap = scrap;
            var p = new Point(scrap.ClientRectangle.X + scrap.ClientSize.Width / 2, scrap.ClientRectangle.Y + scrap.ClientSize.Height / 2);
            p = scrap.PointToScreen(p);
            _baseimg = new Bitmap(scrap.Image.Width + 100, scrap.Image.Height + 100, PixelFormat.Format24bppRgb);
            CaptureForm.CopyFromScreen(_baseimg, new Point(p.X - scrap.Image.Width / 2 - 50, p.Y - scrap.Image.Height / 2 - 50), includeCursor: false);
            var colorMatrix = new ColorMatrix();
            var num = 0.298912f;
            var num2 = 0.586611f;
            var num3 = 0.114478f;
            colorMatrix[0, 0] = (colorMatrix[0, 1] = (colorMatrix[0, 2] = num * 0.5f));
            colorMatrix[1, 0] = (colorMatrix[1, 1] = (colorMatrix[1, 2] = num2 * 0.5f));
            colorMatrix[2, 0] = (colorMatrix[2, 1] = (colorMatrix[2, 2] = num3 * 0.5f));
            colorMatrix[3, 3] = (colorMatrix[4, 4] = 1f);
            using (var imageAttributes = new ImageAttributes())
            using (var graphics = Graphics.FromImage(_baseimg))
            {
                imageAttributes.SetColorMatrix(colorMatrix);
                graphics.DrawImageUnscaled(scrap.Image, 50, 50);
                graphics.DrawImage(_baseimg, new Rectangle(0, 0, _baseimg.Width, _baseimg.Height), 0, 0, _baseimg.Width, _baseimg.Height, GraphicsUnit.Pixel, imageAttributes);
            }
            base.Width = _baseimg.Width;
            base.Height = _baseimg.Height;
            base.Left = p.X - base.Width / 2;
            base.Top = p.Y - base.Height / 2;
            _scrap.Hide();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (_baseimg != null)
            {
                e.Graphics.DrawImageUnscaled(_baseimg, 0, 0);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            if (_scrap != null)
            {
                _scrap.Show();
            }
        }

        protected ScrapBase _scrap;
    }
}
