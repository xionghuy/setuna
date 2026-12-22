using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace Momento.Main.StyleItems
{
    internal partial class MarginStyleItemPanel : ToolBoxForm
    {
        public MarginStyleItemPanel(CMarginStyleItem style) : base(style)
        {
        }

        protected override void SetStyleToForm(object style)
        {
            var cmarginStyleItem = (CMarginStyleItem)style;
            InitializeComponent();
            imgBackground = new Bitmap(picPreview.Width, picPreview.Height, PixelFormat.Format24bppRgb);
            using (var graphics = Graphics.FromImage(imgBackground))
            {
                graphics.CopyFromScreen(new Point(0, 0), new Point(0, 0), imgBackground.Size);
            }
            imgScrap = Momento.Resources.Image.SampleImage;
            picSample = new PictureBox
            {
                Image = imgScrap,
                Size = imgScrap.Size
            };
            frmPrev = new Form
            {
                TopLevel = false,
                Parent = picPreview,
                Text = "sample"
            };
            frmPrev.Controls.Add(picSample);
            ResizeSample();
            frmPrev.Show();
            numMargin.Value = cmarginStyleItem.MarginSize;
            pictureBox1.BackColor = cmarginStyleItem.GetMarginColor();
            chkTopMost.Checked = cmarginStyleItem.TopMost;
            switch (cmarginStyleItem.BorderStyle)
            {
                case 0:
                    rdo3D.Checked = true;
                    break;
                case 1:
                    rdoSolid.Checked = true;
                    break;
                case 2:
                    rdoWindow.Checked = true;
                    break;
                default:
                    throw new Exception();
            }
            Text = cmarginStyleItem.GetDisplayName();
            rdoWindow_CheckedChanged(null, null);
            frmPrev.Paint += Sample_Paint;
        }

        protected override object GetStyleFromForm()
        {
            var cmarginStyleItem = new CMarginStyleItem
            {
                MarginSize = (int)numMargin.Value
            };
            cmarginStyleItem.SetMarginColor(pictureBox1.BackColor);
            if (rdoWindow.Checked)
            {
                cmarginStyleItem.BorderStyle = 2;
            }
            else if (rdoSolid.Checked)
            {
                cmarginStyleItem.BorderStyle = 1;
            }
            else if (rdo3D.Checked)
            {
                cmarginStyleItem.BorderStyle = 0;
            }
            cmarginStyleItem.TopMost = chkTopMost.Checked;
            return cmarginStyleItem;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            var dialogResult = colorDialog1.ShowDialog();
            if (dialogResult == DialogResult.OK)
            {
                pictureBox1.BackColor = colorDialog1.Color;
                rdoWindow_CheckedChanged(null, null);
            }
        }

        private void picPreview_Paint(object sender, PaintEventArgs e)
        {
            if (imgBackground != null)
            {
                e.Graphics.DrawImageUnscaled(imgBackground, new Point(0, 0));
            }
        }

        private void MarginStyleItemPanel_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (imgBackground != null)
            {
                imgBackground.Dispose();
                imgBackground = null;
                GC.Collect();
            }
        }

        private void ResizeSample()
        {
            if (frmPrev == null)
            {
                return;
            }
            frmPrev.MinimizeBox = false;
            frmPrev.MaximizeBox = false;
            frmPrev.ControlBox = false;
            if (rdoWindow.Checked)
            {
                frmPrev.ClientSize = new Size(picSample.Width + 1, picSample.Height + 1);
                frmPrev.BackColor = SystemColors.Control;
                picSample.Left = 0;
                picSample.Top = 0;
            }
            else if (rdoSolid.Checked)
            {
                frmPrev.ClientSize = new Size(picSample.Width + (int)numMargin.Value * 2, picSample.Height + (int)numMargin.Value * 2);
                frmPrev.BackColor = pictureBox1.BackColor;
                picSample.Left = (int)numMargin.Value;
                picSample.Top = (int)numMargin.Value;
            }
            else if (rdo3D.Checked)
            {
                frmPrev.ClientSize = new Size(picSample.Width + 2, picSample.Height + 2);
                frmPrev.BackColor = Color.FromArgb(25, 25, 25);
                picSample.Left = 1;
                picSample.Top = 1;
            }
            frmPrev.Left = (picPreview.Width - frmPrev.Width) / 2;
            frmPrev.Top = (picPreview.Height - frmPrev.Height) / 2;
            frmPrev.Refresh();
        }

        private void rdoWindow_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoWindow.Checked)
            {
                frmPrev.FormBorderStyle = FormBorderStyle.FixedDialog;
            }
            else if (rdoSolid.Checked)
            {
                frmPrev.FormBorderStyle = FormBorderStyle.None;
            }
            else if (rdo3D.Checked)
            {
                frmPrev.FormBorderStyle = FormBorderStyle.None;
            }
            ResizeSample();
        }

        private void Sample_Paint(object sender, PaintEventArgs e)
        {
            if (rdo3D.Checked)
            {
                using (var pen = new Pen(Color.FromArgb(243, 243, 243)))
                {
                    e.Graphics.DrawLine(pen, 0, 0, 0, frmPrev.Height);
                    e.Graphics.DrawLine(pen, 0, 0, frmPrev.Width, 0);
                }
            }
        }

        private Form frmPrev;

        private PictureBox picSample;

        private System.Drawing.Image imgBackground;

        private System.Drawing.Image imgScrap;
    }
}
