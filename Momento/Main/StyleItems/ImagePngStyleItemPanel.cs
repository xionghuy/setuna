using System;
using System.IO;
using System.Windows.Forms;

namespace Momento.Main.StyleItems
{
    internal partial class ImagePngStyleItemPanel : ToolBoxForm
    {
        public ImagePngStyleItemPanel()
        {
        }

        public ImagePngStyleItemPanel(CImagePngStyleItem item) : base(item)
        {
        }

        protected override void SetStyleToForm(object style)
        {
            var cimagePngStyleItem = (CImagePngStyleItem)style;
            InitializeComponent();
            Text = cimagePngStyleItem.GetDisplayName();
            txtFolder.Text = cimagePngStyleItem.SaveFolder;
            chkWindow.Checked = cimagePngStyleItem.HaveMargin;
            chkCopy.Checked = cimagePngStyleItem.CopyPath;
            switch (cimagePngStyleItem.FileNameType)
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
            cmbDupli.SelectedIndex = (int)cimagePngStyleItem.DupliType;
            txtName.Text = cimagePngStyleItem.FileName;
        }

        protected override object GetStyleFromForm()
        {
            var cimagePngStyleItem = new CImagePngStyleItem
            {
                SaveFolder = txtFolder.Text,
                HaveMargin = chkWindow.Checked,
                CopyPath = chkCopy.Checked
            };
            if (rdoSaveAs.Checked)
            {
                cimagePngStyleItem.FileNameType = CImageStyleItem.EnumFileName.SaveAs;
            }
            else if (rdoScrapName.Checked)
            {
                cimagePngStyleItem.FileNameType = CImageStyleItem.EnumFileName.ScrapName;
            }
            else
            {
                cimagePngStyleItem.FileNameType = CImageStyleItem.EnumFileName.UseName;
            }
            cimagePngStyleItem.DupliType = (CImageStyleItem.EnumDupliType)cmbDupli.SelectedIndex;
            cimagePngStyleItem.FileName = txtName.Text;
            return cimagePngStyleItem;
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
