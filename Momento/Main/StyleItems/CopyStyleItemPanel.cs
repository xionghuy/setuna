namespace Momento.Main.StyleItems
{
    internal partial class CopyStyleItemPanel : ToolBoxForm
    {
        public CopyStyleItemPanel()
        {
        }

        public CopyStyleItemPanel(CCopyStyleItem item) : base(item)
        {
        }

        protected override void SetStyleToForm(object style)
        {
            var ccopyStyleItem = (CCopyStyleItem)style;
            InitializeComponent();
            Text = ccopyStyleItem.GetDisplayName();
            chkWindow.Checked = !ccopyStyleItem.CopyFromSource;
        }

        protected override object GetStyleFromForm()
        {
            return new CCopyStyleItem
            {
                CopyFromSource = !chkWindow.Checked
            };
        }
    }
}
