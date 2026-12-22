using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace Momento.Main.StyleItems
{
    internal partial class PicasaStyleItemPanel : ToolBoxForm
    {
        public PicasaStyleItemPanel()
        {
        }

        public PicasaStyleItemPanel(CPicasaUploaderStyleItem item) : base(item)
        {
        }

        protected override void SetStyleToForm(object style)
        {
            var cpicasaUploaderStyleItem = (CPicasaUploaderStyleItem)style;
            InitializeComponent();
            Text = cpicasaUploaderStyleItem.GetDisplayName();
            string text2;
            var text = text2 = "";
            if (cpicasaUploaderStyleItem.ID.Length > 0)
            {
                text2 = PicasaBar.Decrypto(cpicasaUploaderStyleItem.ID);
            }
            if (cpicasaUploaderStyleItem.Pass.Length > 0)
            {
                text = PicasaBar.Decrypto(cpicasaUploaderStyleItem.Pass);
            }
            txtID.Text = text2;
            txtPass.Text = text;
            comboBox1.SelectedIndex = cpicasaUploaderStyleItem.Manage;
        }

        protected override void OKCheck(ref bool cancel)
        {
            base.OKCheck(ref cancel);
            if (comboBox1.SelectedIndex == 0 && (txtID.TextLength == 0 || txtPass.TextLength == 0))
            {
                cancel = true;
                MessageBox.Show("请输入帐号和密码。");
                return;
            }
            if (comboBox1.SelectedIndex == 0 && txtID.TextLength == 0)
            {
                cancel = true;
                MessageBox.Show("请输入帐号。");
            }
        }

        protected override object GetStyleFromForm()
        {
            var cpicasaUploaderStyleItem = new CPicasaUploaderStyleItem();
            if (comboBox1.SelectedIndex == 1)
            {
                txtPass.Text = "";
            }
            if (comboBox1.SelectedIndex == 2)
            {
                txtID.Text = "";
                txtPass.Text = "";
            }
            cpicasaUploaderStyleItem.ID = PicasaBar.Encrypto(txtID.Text);
            cpicasaUploaderStyleItem.Pass = PicasaBar.Encrypto(txtPass.Text);
            cpicasaUploaderStyleItem.Manage = (byte)comboBox1.SelectedIndex;
            return cpicasaUploaderStyleItem;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBox1.SelectedIndex)
            {
                case 0:
                    txtID.Enabled = true;
                    txtPass.Enabled = true;
                    return;
                case 1:
                    txtID.Enabled = true;
                    txtPass.Enabled = false;
                    return;
                case 2:
                    txtID.Enabled = false;
                    txtPass.Enabled = false;
                    return;
                default:
                    return;
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start(linkLabel1.Text);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(linkLabel1.Text);
        }
    }
}
