using System;
using System.Windows.Forms;

namespace Momento.Main
{
    public partial class HotkeyMsg : BaseForm
    {
        public Keys HotKey
        {
            set
            {
                _key = value;
                var text = "";
                if ((_key & Keys.Control) == Keys.Control)
                {
                    text += "Ctrl + ";
                }
                if ((_key & Keys.Shift) == Keys.Shift)
                {
                    text += "Shift + ";
                }
                if ((_key & Keys.Alt) == Keys.Alt)
                {
                    text += "Alt + ";
                }
                text += (_key & Keys.KeyCode).ToString();
                lblKey.Text = text;
            }
        }

        public HotkeyMsg()
        {
            InitializeComponent();
            using (var icon = new System.Drawing.Icon(Icon, pictureBox1.Size))
            {
                pictureBox1.Image = icon.ToBitmap();
            }
            pictureBox1.Disposed += (s, e) => pictureBox1.Image?.Dispose();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            base.DialogResult = DialogResult.Cancel;
            base.Close();
        }

        private Keys _key;
    }
}
