using System;

namespace Momento.Main
{
    public class ScrapEventArgs : EventArgs
    {
        public ScrapEventArgs(ScrapBase targetscrap)
        {
            scrap = targetscrap;
        }

        public ScrapBase scrap;
    }
}
