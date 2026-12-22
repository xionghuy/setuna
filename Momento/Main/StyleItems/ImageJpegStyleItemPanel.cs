using System;
using System.IO;
using System.Windows.Forms;

namespace Momento.Main.StyleItems
{
    internal partial class ImageJpegStyleItemPanel : ToolBoxForm
    {
        public ImageJpegStyleItemPanel()
        {
        }

        public ImageJpegStyleItemPanel(CImageJpegStyleItem item) : base(item)
        {
        }

        protected override void SetStyleToForm(object style)
        {
            var cimageJpegStyleItem = (CImageJpegStyleItem)style;
            InitializeComponent();
            Text = cimageJpegStyleItem.GetDisplayName();
            txtFolder.Text = cimageJpegStyleItem.SaveFolder;
            barQuality.Value = cimageJpegStyleItem.Quality;
            chkShowParam.Checked = cimageJpegStyleItem.ShowPreview;
            chkWindow.Checked = cimageJpegStyleItem.HaveMargin;
            chkCopy.Checked = cimageJpegStyleItem.CopyPath;
            switch (cimageJpegStyleItem.FileNameType)
            {
                case CImageStyleItem.EnumFileName.SaveAs:
                    rdoSaveAs.Checked = true;
                    break;
                case CImageStyleItem.EnumFileName.ScrapName:
                    rdoScrapName.Checked = true;
                    break;
                case CImageStyleItem.EnumFileName.UseName:
                    rdoName.Checked = true;
                    break;
            }
            cmbDupli.SelectedIndex = (int)cimageJpegStyleItem.DupliType;
            txtName.Text = cimageJpegStyleItem.FileName;
        }

        protected override object GetStyleFromForm()
        {
            var cimageJpegStyleItem = new CImageJpegStyleItem
            {
                SaveFolder = txtFolder.Text,
                Quality = barQuality.Value,
                ShowPreview = chkShowParam.Checked,
                HaveMargin = chkWindow.Checked,
                CopyPath = chkCopy.Checked
            };
            if (rdoSaveAs.Checked)
            {
                cimageJpegStyleItem.FileNameType = CImageStyleItem.EnumFileName.SaveAs;
            }
            else if (rdoScrapName.Checked)
            {
                cimageJpegStyleItem.FileNameType = CImageStyleItem.EnumFileName.ScrapName;
            }
            else
            {
                cimageJpegStyleItem.FileNameType = CImageStyleItem.EnumFileName.UseName;
            }
            cimageJpegStyleItem.DupliType = (CImageStyleItem.EnumDupliType)cmbDupli.SelectedIndex;
            cimageJpegStyleItem.FileName = txtName.Text;
            return cimageJpegStyleItem;
        }

        private void barQuality_Scroll(object sender, EventArgs e)
        {
            lblQuality.Text = barQuality.Value.ToString();
        }

        private void rdoSaveAs_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoSaveAs.Checked)
            {
                cmbDupli.Enabled = false;
            }
            else
            {
                cmbDupli.Enabled = true;
            }
            if (rdoName.Checked)
            {
                txtName.Enabled = true;
                return;
            }
            txtName.Enabled = false;
        }

        private void btnRef_Click(object sender, EventArgs e)
        {
            folderBrowserDialog1.RootFolder = Environment.SpecialFolder.MyComputer;
            folderBrowserDialog1.SelectedPath = txtFolder.Text;
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                txtFolder.Text = folderBrowserDialog1.SelectedPath;
            }
        }

        protected override void OKCheck(ref bool cancel)
        {
            cancel = true;
            if (txtFolder.Text != "")
            {
                try
                {
                    Path.GetFullPath(txtFolder.Text);
                }
                catch
                {
                    MessageBox.Show("文件夹名无效。", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtFolder.Focus();
                    return;
                }
            }
            if (!rdoSaveAs.Checked && rdoName.Checked)
            {
                if (txtName.Text == "")
                {
                    MessageBox.Show("没有指定文件名。", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtName.Focus();
                    return;
                }
                var invalidFileNameChars = Path.GetInvalidFileNameChars();
                foreach (var value in invalidFileNameChars)
                {
                    if (txtName.Text.IndexOf(value) > -1)
                    {
                        MessageBox.Show("文件名无效。", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        txtName.Focus();
                        return;
                    }
                }
            }
            cancel = false;
        }
    }
}
