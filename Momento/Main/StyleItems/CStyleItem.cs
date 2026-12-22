using System;
using System.Drawing;
using System.Windows.Forms;

namespace Momento.Main.StyleItems
{
    public abstract class CStyleItem : ICloneable
    {
        public CStyleItem()
        {
        }

        public override string ToString()
        {
            return GetDisplayName();
        }

        public bool IsSetting => !(GetToolBoxForm() is NothingStyleItemPanel);

        public void StyleItemSetting()
        {
            var toolBoxForm = GetToolBoxForm();
            toolBoxForm.ShowDialog();
            if (toolBoxForm.DialogResult == DialogResult.OK)
            {
                SetTunedStyleItem((CStyleItem)toolBoxForm.StyleItem);
            }
        }

        public virtual bool IsTerminate => false;

        public virtual bool IsInitApply => true;

        public abstract void Apply(ref ScrapBase scrap, Point clickpoint);

        public abstract string GetDisplayName();

        public abstract string GetDescription();

        protected abstract ToolBoxForm GetToolBoxForm();

        protected abstract void SetTunedStyleItem(CStyleItem newOwn);

        public abstract Bitmap GetIcon();

        public object Clone()
        {
            return base.MemberwiseClone();
        }
    }
}
