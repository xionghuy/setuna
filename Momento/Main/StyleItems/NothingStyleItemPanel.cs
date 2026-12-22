namespace Momento.Main.StyleItems
{
    internal partial class NothingStyleItemPanel : ToolBoxForm
    {
        public NothingStyleItemPanel(CStyleItem item) : base(item)
        {
        }

        protected override void SetStyleToForm(object style)
        {
            var cstyleItem = (CStyleItem)style;
            InitializeComponent();
            Text = cstyleItem.GetDisplayName();
        }

        protected override object GetStyleFromForm()
        {
            return null;
        }
    }
}
