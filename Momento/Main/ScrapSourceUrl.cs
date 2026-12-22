using System.Drawing;

namespace Momento.Main
{
    public class ScrapSourceUrl : ScrapSource
    {
        public ScrapSourceUrl(string url, Point point, int width = 0, int height = 0)
        {
            this.point = point;
            BitmapUtils.DownloadImage(url, image =>
            {
                if (width != 0 && height != 0)
                {
                    image = image.ScaleToSize(width, height);
                }

                this.image = image;

                IsDone = true;
            });
        }

        public override Image GetImage()
        {
            return image;
        }

        public override Point GetPosition()
        {
            return point;
        }

        private Image image;

        private Point point;
    }
}
