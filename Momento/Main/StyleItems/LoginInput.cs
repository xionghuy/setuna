using System;
using System.Windows.Forms;

namespace Momento.Main.StyleItems
{
    public partial class LoginInput : BaseForm
    {
        public string ID
        {
            get => txtID.Text;
            set => txtID.Text = value;
        }

        public string Pass
        {
            get => txtPass.Text;
            set => txtPass.Text = value;
        }

        public string GroupTitle
        {
            set => groupBox1.Text = value;
        }

        public LoginInput()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (txtID.TextLength == 0)
            {
                txtID.Focus();
                return;
            }
            if (txtPass.TextLength == 0)
            {
                txtPass.Focus();
                return;
            }
            base.DialogResult = DialogResult.OK;
            base.Close();
        }

        private void LoginInput_Shown(object sender, EventArgs e)
        {
            if (txtID.TextLength > 0)
            {
                txtPass.Focus();
                return;
            }
            txtID.Focus();
        }
    }
}
