using System;
using System.Drawing;
using System.Windows.Forms;
using Momento.Main.Style;

namespace Momento.Main
{
    internal class ToolStripStyleButton : ToolStripMenuItem
    {
        public ToolStripStyleButton(CStyle style) : base(style.StyleName)
        {
            _style = style;
        }

        protected override void OnClick(EventArgs e)
        {
            if (_style != null)
            {
                var scrap = ((ContextStyleMenuStrip)base.Owner).Scrap;
                _style.Apply(ref scrap);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_image != null)
                {
                    _image.Dispose();
                }
                _image = null;
            }
            base.Dispose(disposing);
        }

        private CStyle _style;

        private Image _image;
    }
}
