namespace Momento
{
	sealed partial class Mainform
	{
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
            this.components = new System.ComponentModel.Container();
            this.button1 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.timPool = new System.Windows.Forms.Timer(this.components);
            this.windowTimer = new System.Windows.Forms.Timer(this.components);
            this.momentoIcon = new System.Windows.Forms.NotifyIcon(this.components);
            this.momentoIconMenu = new Momento.Main.ContextStyleMenuStrip(this.components);
            this.subMenu = new Momento.Main.ContextStyleMenuStrip(this.components);
            this.delayInitTimer = new System.Windows.Forms.Timer(this.components);
            this.subMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.Font = new System.Drawing.Font("微软雅黑", 14F);
            this.button1.ForeColor = System.Drawing.Color.Gray;
            this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.button1.Location = new System.Drawing.Point(0, 0);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(253, 54);
            this.button1.TabIndex = 0;
            this.button1.Text = "截取";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button4
            // 
            this.button4.Dock = System.Windows.Forms.DockStyle.Right;
            this.button4.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.button4.ForeColor = System.Drawing.Color.Gray;
            this.button4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.button4.Location = new System.Drawing.Point(252, 0);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(44, 54);
            this.button4.TabIndex = 4;
            this.button4.Text = "选项";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // timPool
            // 
            this.timPool.Tick += new System.EventHandler(this.timPool_Tick);
            // 
            // windowTimer
            // 
            this.windowTimer.Enabled = true;
            this.windowTimer.Interval = 500;
            this.windowTimer.Tick += new System.EventHandler(this.window_Tick);
            // 
            // momentoIcon
            // 
            this.momentoIcon.ContextMenuStrip = this.momentoIconMenu;
            this.momentoIcon.Text = "Momento";
            this.momentoIcon.DoubleClick += new System.EventHandler(this.momentoIcon_MouseDoubleClick);
            this.momentoIcon.MouseClick += new System.Windows.Forms.MouseEventHandler(this.momentoIcon_MouseClick);
            // 
            // momentoIconMenu
            // 
            this.momentoIconMenu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.momentoIconMenu.Name = "momentoIconMenu";
            this.momentoIconMenu.Scrap = null;
            this.momentoIconMenu.Size = new System.Drawing.Size(61, 4);
            // 
            // subMenu
            // 
            this.subMenu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.subMenu.Name = "subMenu";
            this.subMenu.Scrap = null;
            this.subMenu.Size = new System.Drawing.Size(148, 50);
            // 
            // delayInitTimer
            // 
            this.delayInitTimer.Interval = 1000;
            this.delayInitTimer.Tick += new System.EventHandler(this.delayInitTimer_Tick);
            // 
            // Mainform
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(296, 54);
            this.ContextMenuStrip = this.momentoIconMenu;
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button1);
            this.Icon = global::Momento.Properties.Resources.AppIcon;
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(100, 60);
            this.Name = "Mainform";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Momento";
            this.TopMost = true;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Mainform_FormClosing);
            this.Load += new System.EventHandler(this.Mainform_Load);
            this.subMenu.ResumeLayout(false);
            this.ResumeLayout(false);
		}

		private global::System.ComponentModel.IContainer components;

		private global::System.Windows.Forms.Button button1;

		private global::System.Windows.Forms.Button button4;

		private global::System.Windows.Forms.NotifyIcon momentoIcon;

		private global::Momento.Main.ContextStyleMenuStrip momentoIconMenu;

		private global::Momento.Main.ContextStyleMenuStrip subMenu;

		private global::System.Windows.Forms.Timer timPool;

        private global::System.Windows.Forms.Timer windowTimer;
        private System.Windows.Forms.Timer delayInitTimer;
    }
}
