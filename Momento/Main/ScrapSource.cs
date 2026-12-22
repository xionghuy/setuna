using System;
using System.Drawing;

namespace Momento.Main
{
    public abstract class ScrapSource : IDisposable
    {
        public virtual bool IsDone { set; get; } = false;

        public abstract Image GetImage();

        public virtual Point GetPosition()
        {
            return Point.Empty;
        }

        public virtual void Dispose()
        {
        }
    }
}
