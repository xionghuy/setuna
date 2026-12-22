using System.Drawing;

namespace Momento.Main
{
    public class ScrapSourceImage : ScrapSource
    {
        public override bool IsDone => true;

        public ScrapSourceImage(Image img, Point position)
        {
            this.img = (Image)img.Clone();
            this.position = position;
        }

        public override Image GetImage()
        {
            return img;
        }

        public override Point GetPosition()
        {
            return position;
        }

        public override void Dispose()
        {
            base.Dispose();
            if (img != null)
            {
                img.Dispose();
                img = null;
            }
        }

        private Image img;

        private Point position;
    }
}
