using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace Momento.Main.StyleItems
{
    internal partial class CompactStyleItemPanel : ToolBoxForm
    {
        public CompactStyleItemPanel()
        {
        }

        public CompactStyleItemPanel(CCompactStyleItem item) : base(item)
        {
        }

        protected override void SetStyleToForm(object style)
        {
            var ccompactStyleItem = (CCompactStyleItem)style;
            InitializeComponent();
            Text = ccompactStyleItem.GetDisplayName();
            numOpacity.Minimum = CCompactStyleItem.OpacityMinValue;
            numOpacity.Maximum = CCompactStyleItem.OpacityMaxValue;
            numOpacity.Value = ccompactStyleItem.Opacity;
            barOpacity.Minimum = CCompactStyleItem.OpacityMinValue;
            barOpacity.Maximum = CCompactStyleItem.OpacityMaxValue;
            barOpacity.Value = ccompactStyleItem.Opacity;
            picLineColor.BackColor = Color.FromArgb(ccompactStyleItem.LineColor);
            rdoSolid.Checked = ccompactStyleItem.SoldLine;
            rdoDashed.Checked = !ccompactStyleItem.SoldLine;
            cm = new ColorMatrix
            {
                Matrix00 = 1f,
                Matrix11 = 1f,
                Matrix22 = 1f,
                Matrix33 = (float)(numOpacity.Value / 100m),
                Matrix44 = 1f
            };
            ia = new ImageAttributes();
            ia.SetColorMatrix(cm);
            imgBackground = new Bitmap(picPreview.Width, picPreview.Height, PixelFormat.Format24bppRgb);
            using (var graphics = Graphics.FromImage(imgBackground))
            {
                graphics.CopyFromScreen(new Point(0, 0), new Point(0, 0), imgBackground.Size);
            }
            imgScrap = new Bitmap(50, 50, PixelFormat.Format24bppRgb);
            using (var graphics2 = Graphics.FromImage(imgScrap))
            {
                graphics2.DrawImageUnscaled(Momento.Resources.Image.SampleImage, imgScrap.Width / 2 - Momento.Resources.Image.SampleImage.Width / 2, imgScrap.Height / 2 - Momento.Resources.Image.SampleImage.Height / 2);
            }
            UpdateLine();
        }

        protected override object GetStyleFromForm()
        {
            return new CCompactStyleItem
            {
                Opacity = (byte)numOpacity.Value,
                LineColor = picLineColor.BackColor.ToArgb(),
                SoldLine = rdoSolid.Checked
            };
        }

        private void numOpacity_Enter(object sender, EventArgs e)
        {
            var numericUpDown = (NumericUpDown)sender;
            numericUpDown.Select(0, numericUpDown.Value.ToString().Length);
        }

        private void barOpacity_Scroll(object sender, EventArgs e)
        {
            numOpacity.Value = barOpacity.Value;
        }

        private void numOpacity_ValueChanged(object sender, EventArgs e)
        {
            if (barOpacity.Value != (int)numOpacity.Value)
            {
                barOpacity.Value = (int)numOpacity.Value;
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
                e.Graphics.DrawImage(imgScrap, new Rectangle((imgBackground.Width - imgScrap.Width) / 2, (imgBackground.Height - imgScrap.Height) / 2, imgScrap.Width, imgScrap.Height), 0, 0, imgScrap.Width, imgScrap.Height, GraphicsUnit.Pixel, ia);
            }
        }

        private void OpacityStyleItemPanel_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (imgBackground != null)
            {
                imgBackground.Dispose();
                imgBackground = null;
                if (imgScrap != null)
                {
                    imgScrap.Dispose();
                    imgScrap = null;
                }
                GC.Collect();
            }
        }

        private void numPreview_ValueChanged()
        {
            if (cm != null && ia != null)
            {
                cm.Matrix33 = (float)(numOpacity.Value / 100m);
                ia.SetColorMatrix(cm);
            }
            Refresh();
        }

        private void picLineColor_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = picLineColor.BackColor;
            var dialogResult = colorDialog1.ShowDialog();
            if (dialogResult == DialogResult.OK)
            {
                picLineColor.BackColor = colorDialog1.Color;
            }
            UpdateLine();
        }

        private void barOpacity_ValueChanged(object sender, EventArgs e)
        {
            numPreview_ValueChanged();
        }

        private void UpdateLine()
        {
            if (imgScrap == null)
            {
                return;
            }
            using (var graphics = Graphics.FromImage(imgScrap))
            {
                var pen = new Pen(picLineColor.BackColor);
                if (rdoDashed.Checked)
                {
                    pen.DashStyle = DashStyle.Dash;
                    pen.DashPattern = new float[]
                    {
                        4f,
                        4f
                    };
                }
                graphics.DrawRectangle(new Pen(Color.White), 0, 0, imgScrap.Width - 1, imgScrap.Height - 1);
                graphics.DrawRectangle(pen, 0, 0, imgScrap.Width - 1, imgScrap.Height - 1);
            }
            picPreview.Refresh();
        }

        private void rdoSolid_CheckedChanged(object sender, EventArgs e)
        {
            UpdateLine();
        }

        private System.Drawing.Image imgBackground;

        private System.Drawing.Image imgScrap;

        private ImageAttributes ia;

        private ColorMatrix cm;
    }
}
