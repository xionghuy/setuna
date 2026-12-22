using System;

namespace Momento.Main.KeyItems
{
    public interface IKeyItemListener
    {
        void ParentMove(object sender, EventArgs e);
    }
}
