using System.Drawing;

namespace Momento.Main
{
    public class ScrapSourcePath : ScrapSource
    {
        public override bool IsDone => true;

        public ScrapSourcePath(string path)
        {
            this.path = path;
        }

        public override Image GetImage() => BitmapUtils.FromPath(path);

        private readonly string path;
    }
}
