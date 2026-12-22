namespace Momento.Main
{
    public partial class ContextStyleMenuStrip : global::System.Windows.Forms.ContextMenuStrip
    {
        public ContextStyleMenuStrip()
        {
            InitializeComponent();
        }

        public ContextStyleMenuStrip(global::System.ComponentModel.IContainer container)
        {
            container.Add(this);

            InitializeComponent();
        }

        public ScrapBase Scrap
        {
            get => _scrap;
            set => _scrap = value;
        }

        private ScrapBase _scrap;

        private void ContextStyleMenuStrip_Opened(object sender, System.EventArgs e)
        {
            Layer.LayerManager.Instance.SuspendRefresh();
        }

        private void ContextStyleMenuStrip_Closed(object sender, System.Windows.Forms.ToolStripDropDownClosedEventArgs e)
        {
            Layer.LayerManager.Instance.ResumeRefresh();
        }
    }
}
