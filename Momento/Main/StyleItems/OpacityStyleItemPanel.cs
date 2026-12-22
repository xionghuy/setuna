using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace Momento.Main.StyleItems
{
    internal partial class OpacityStyleItemPanel : ToolBoxForm
    {
        public OpacityStyleItemPanel()
        {
        }

        public OpacityStyleItemPanel(COpacityStyleItem item) : base(item)
        {
        }

        protected override void SetStyleToForm(object style)
        {
            var copacityStyleItem = (COpacityStyleItem)style;
            InitializeComponent();
            Text = copacityStyleItem.GetDisplayName();
            numOpacity.Minimum = 1m;
            numOpacity.Maximum = 100m;
            numOpacity.Value = 100m;
            barOpacity.Minimum = 1;
            barOpacity.Maximum = 100;
            barOpacity.Value = 100;
            numPreview.Minimum = 1m;
            numPreview.Maximum = 100m;
            numPreview.Value = 100m;
            numOpacity2.Minimum = -99m;
            numOpacity2.Maximum = 99m;
            numOpacity2.Value = 0m;
            barOpacity2.Minimum = -99;
            barOpacity2.Maximum = 99;
            barOpacity2.Value = 0;
            rdoFixed.Checked = copacityStyleItem.Absolute;
            rdoIncrement.Checked = !copacityStyleItem.Absolute;
            if (copacityStyleItem.Absolute)
            {
                numOpacity.Value = copacityStyleItem.Opacity;
                numPreview.Value = copacityStyleItem.Opacity;
            }
            else
            {
                numOpacity2.Value = copacityStyleItem.Opacity;
            }
            rdoFixed_CheckedChanged(this, null);
            cm = new ColorMatrix
            {
                Matrix00 = 1f,
                Matrix11 = 1f,
                Matrix22 = 1f,
                Matrix33 = (float)(numPreview.Value / 100m),
                Matrix44 = 1f
            };
            ia = new ImageAttributes();
            ia.SetColorMatrix(cm);
            imgBackground = new Bitmap(picPreview.Width, picPreview.Height, PixelFormat.Format24bppRgb);
            using (var graphics = Graphics.FromImage(imgBackground))
            {
                graphics.CopyFromScreen(new Point(0, 0), new Point(0, 0), imgBackground.Size);
            }
            imgScrap = Momento.Resources.Image.SampleImage;
        }

        protected override object GetStyleFromForm()
        {
            var copacityStyleItem = new COpacityStyleItem();
            if (rdoFixed.Checked)
            {
                copacityStyleItem.Opacity = (int)numOpacity.Value;
            }
            else
            {
                copacityStyleItem.Opacity = (int)numOpacity2.Value;
            }
            copacityStyleItem.Absolute = rdoFixed.Checked;
            return copacityStyleItem;
        }

        private void rdoFixed_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoFixed.Checked)
            {
                numOpacity.Enabled = true;
                numOpacity2.Enabled = false;
                barOpacity.Enabled = true;
                barOpacity2.Enabled = false;
                numOpacity.Focus();
                btnPreview.Enabled = false;
                numPreview.Enabled = false;
                numPreview.Value = numOpacity.Value;
                return;
            }
            numOpacity.Enabled = false;
            numOpacity2.Enabled = true;
            barOpacity.Enabled = false;
            barOpacity2.Enabled = true;
            numOpacity2.Focus();
            btnPreview.Enabled = true;
            numPreview.Enabled = true;
        }

        private void numOpacity_Enter(object sender, EventArgs e)
        {
            var numericUpDown = (NumericUpDown)sender;
            numericUpDown.Select(0, numericUpDown.Value.ToString().Length);
        }

        private void OpacityStyleItemPanel_Shown(object sender, EventArgs e)
        {
            if (rdoFixed.Checked)
            {
                numOpacity.Focus();
                return;
            }
            numOpacity2.Focus();
        }

        private void barOpacity_Scroll(object sender, EventArgs e)
        {
            numOpacity.Value = barOpacity.Value;
            numOpacity2.Value = barOpacity2.Value;
        }

        private void numOpacity_ValueChanged(object sender, EventArgs e)
        {
            if (barOpacity.Value != (int)numOpacity.Value)
            {
                barOpacity.Value = (int)numOpacity.Value;
            }
            if (barOpacity2.Value != (int)numOpacity2.Value)
            {
                barOpacity2.Value = (int)numOpacity2.Value;
            }
            if (rdoFixed.Checked)
            {
                numPreview.Value = numOpacity.Value;
            }
        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            if (numPreview.Value + numOpacity2.Value > numPreview.Maximum)
            {
                numPreview.Value = numPreview.Maximum;
                return;
            }
            if (numPreview.Value + numOpacity2.Value < numPreview.Minimum)
            {
                numPreview.Value = numPreview.Minimum;
                return;
            }
            numPreview.Value += numOpacity2.Value;
        }

        private void picPreview_Paint(object sender, PaintEventArgs e)
        {
            if (imgBackground != null)
            {
                e.Graphics.DrawImageUnscaled(imgBackground, new Point(0, 0));
            }
            if (imgScrap != null)
            {
                e.Graphics.DrawImage(imgScrap, new Rectangle((imgBackground.Width - imgScrap.Width) / 2, (imgBackground.Height - imgScrap.Height) / 2, imgScrap.Width, imgScrap.Height), 0, 0, imgScrap.Width, imgScrap.Height, GraphicsUnit.Pixel, ia);
            }
        }

        private void OpacityStyleItemPanel_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (imgBackground != null)
            {
                imgBackground.Dispose();
                imgBackground = null;
                GC.Collect();
            }
        }

        private void numPreview_ValueChanged(object sender, EventArgs e)
        {
            if (cm != null && ia != null)
            {
                cm.Matrix33 = (float)(numPreview.Value / 100m);
                ia.SetColorMatrix(cm);
            }
            Refresh();
        }

        private System.Drawing.Image imgBackground;

        private System.Drawing.Image imgScrap;

        private ImageAttributes ia;

        private ColorMatrix cm;
    }
}
