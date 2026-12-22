using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace Momento.Main.StyleItems
{
    internal partial class RotateStyleItemPanel : ToolBoxForm
    {
        public RotateStyleItemPanel()
        {
        }

        public RotateStyleItemPanel(CRotateStyleItem item) : base(item)
        {
        }

        protected override void SetStyleToForm(object style)
        {
            var crotateStyleItem = (CRotateStyleItem)style;
            InitializeComponent();
            Text = crotateStyleItem.GetDisplayName();
            var rotate = crotateStyleItem.Rotate;
            if (rotate != 90)
            {
                if (rotate != 180)
                {
                    if (rotate != 270)
                    {
                        rdoNone.Checked = true;
                    }
                    else
                    {
                        rdoLeft90.Checked = true;
                    }
                }
                else
                {
                    rdo180.Checked = true;
                }
            }
            else
            {
                rdoRight90.Checked = true;
            }
            chkVertical.Checked = crotateStyleItem.VerticalReflection;
            chkHorizon.Checked = crotateStyleItem.HorizonReflection;
            imgBackground = new Bitmap(picPreview.Width, picPreview.Height, PixelFormat.Format24bppRgb);
            using (var graphics = Graphics.FromImage(imgBackground))
            {
                graphics.CopyFromScreen(new Point(0, 0), new Point(0, 0), imgBackground.Size);
            }
            imgScrap = (System.Drawing.Image)Momento.Resources.Image.SampleImage.Clone();
            RotateSample();
        }

        protected override object GetStyleFromForm()
        {
            var crotateStyleItem = new CRotateStyleItem();
            if (rdoRight90.Checked)
            {
                crotateStyleItem.Rotate = 90;
            }
            else if (rdo180.Checked)
            {
                crotateStyleItem.Rotate = 180;
            }
            else if (rdoLeft90.Checked)
            {
                crotateStyleItem.Rotate = 270;
            }
            else
            {
                crotateStyleItem.Rotate = 0;
            }
            crotateStyleItem.VerticalReflection = chkVertical.Checked;
            crotateStyleItem.HorizonReflection = chkHorizon.Checked;
            return crotateStyleItem;
        }

        private void RotateStyleItemPanel_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (imgBackground != null)
            {
                imgBackground.Dispose();
                imgBackground = null;
                imgScrap.Dispose();
                imgScrap = null;
                GC.Collect();
            }
        }

        private void picPreview_Paint(object sender, PaintEventArgs e)
        {
            if (imgBackground != null)
            {
                e.Graphics.DrawImageUnscaled(imgBackground, new Point(0, 0));
            }
            if (imgScrap != null)
            {
                e.Graphics.DrawImage(imgScrap, new Rectangle((imgBackground.Width - imgScrap.Width) / 2, (imgBackground.Height - imgScrap.Height) / 2, imgScrap.Width, imgScrap.Height), new Rectangle(0, 0, imgScrap.Width, imgScrap.Height), GraphicsUnit.Pixel);
            }
        }

        private void RotateSample()
        {
            if (imgScrap != null)
            {
                imgScrap.Dispose();
            }
            imgScrap = (System.Drawing.Image)Momento.Resources.Image.SampleImage.Clone();
            if (rdoRight90.Checked)
            {
                imgScrap.RotateFlip(RotateFlipType.Rotate90FlipNone);
            }
            if (rdo180.Checked)
            {
                imgScrap.RotateFlip(RotateFlipType.Rotate180FlipNone);
            }
            if (rdoLeft90.Checked)
            {
                imgScrap.RotateFlip(RotateFlipType.Rotate270FlipNone);
            }
            if (chkHorizon.Checked)
            {
                imgScrap.RotateFlip(RotateFlipType.RotateNoneFlipX);
            }
            if (chkVertical.Checked)
            {
                imgScrap.RotateFlip(RotateFlipType.Rotate180FlipX);
            }
            picPreview.Refresh();
        }

        private void rdoNone_CheckedChanged(object sender, EventArgs e)
        {
            RotateSample();
        }

        private System.Drawing.Image imgBackground;

        private System.Drawing.Image imgScrap;
    }
}
