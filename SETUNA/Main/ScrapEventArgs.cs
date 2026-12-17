using System;

namespace SETUNA.Main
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
