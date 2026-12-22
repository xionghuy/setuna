namespace Momento.Main.StyleItems
{
	partial class ScrapDrawForm
	{
		protected override void Dispose(bool disposing)
		{
			if (this._baseimg != null)
			{
				this._baseimg.Dispose();
				this._baseimg = null;
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
            this.SuspendLayout();
            // 
            // ScrapDrawForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(292, 266);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ScrapDrawForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "TrimWindow";
            this.TopMost = true;
            this.ResumeLayout(false);
		}

		protected global::System.Drawing.Image _baseimg;
	}
}
