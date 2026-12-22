using System;
using System.Windows.Forms;

namespace Momento.Main.StyleItems
{
    public partial class ToolBoxForm : BaseForm
    {
        public ToolBoxForm()
        {
            InitializeComponent();
        }

        public ToolBoxForm(object style)
        {
            InitializeComponent();
            SetStyleToForm(style);
        }

        private void cmdOK_Click(object sender, EventArgs e)
        {
            var flag = false;
            OKCheck(ref flag);
            if (flag)
            {
                return;
            }
            base.DialogResult = DialogResult.OK;
            base.Close();
        }

        private void cmdCancel_Click(object sender, EventArgs e)
        {
            base.DialogResult = DialogResult.Cancel;
            base.Close();
        }

        public object StyleItem => GetStyleFromForm();

        protected virtual void SetStyleToForm(object style)
        {
            throw new Exception("SetStyleToForm未实现");
        }

        protected virtual object GetStyleFromForm()
        {
            throw new Exception("GetStyleFromForm未实现");
        }

        protected virtual void OKCheck(ref bool cancel)
        {
        }
    }
}
