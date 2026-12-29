using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Momento.Main
{
    // 选项侧栏和托盘菜单共用同一套导航样式。
    internal static class MenuAppearance
    {
        private static readonly Color Background = Color.FromArgb(244, 244, 245);
        internal static readonly Color Hover = Color.FromArgb(234, 234, 236);
        internal static readonly Color Selected = Color.FromArgb(224, 224, 226);

        internal static void StylePanel(Control panel)
        {
            var font = new Font("Microsoft YaHei UI", 9F);
            panel.Font = font;
            panel.BackColor = Background;
            panel.Disposed += (s, e) => font.Dispose();
        }

        internal static void StyleTray(ContextMenuStrip menu)
        {
            if (SystemInformation.HighContrast)
            {
                return;
            }
            StylePanel(menu);
            var renderer = new TrayRenderer();
            Configure(menu, renderer);
            foreach (ToolStripItem item in menu.Items)
            {
                if (item is ToolStripMenuItem entry && entry.HasDropDownItems)
                {
                    Configure((ToolStripDropDownMenu)entry.DropDown, renderer);
                }
            }
        }

        private static int Px(ToolStrip menu, int value) => (int)Math.Round(value * menu.DeviceDpi / 96.0);

        private static void Configure(ToolStripDropDownMenu menu, TrayRenderer renderer)
        {
            menu.Renderer = renderer;
            menu.Opening += (s, e) =>
            {
                // 参考图名单和回收站每次展开时都会重新生成菜单项。
                int pad = Px(menu, 6);
                int gap = Px(menu, 4);
                menu.SuspendLayout();
                try
                {
                    for (int i = 0; i < menu.Items.Count; i++)
                    {
                        if (menu.Items[i] is ToolStripMenuItem item)
                        {
                            item.Padding = new Padding(0, pad, 0, pad);
                            item.Margin = new Padding(0, i == 0 ? gap : 0, 0, i == menu.Items.Count - 1 ? gap : 0);
                        }
                    }
                }
                finally
                {
                    menu.ResumeLayout();
                }
            };
        }

        private sealed class TrayRenderer : ToolStripRenderer
        {
            protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
            {
                using (var brush = new SolidBrush(Background))
                {
                    e.Graphics.FillRectangle(brush, e.AffectedBounds);
                }
            }

            protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
            {
                using (var pen = new Pen(Color.FromArgb(196, 196, 199)))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
                }
            }

            protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
            {
                if (!e.Item.Enabled || !(e.Item.Selected || e.Item.Pressed))
                {
                    return;
                }
                int inset = Px(e.ToolStrip, e.Item.Image == null ? 6 : 2);
                using (var brush = new SolidBrush(e.Item.Pressed ? Selected : Hover))
                {
                    e.Graphics.FillRectangle(brush, inset, 0, e.Item.Width - 2 * inset, e.Item.Height);
                }
            }

            protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
            {
                int inset = Px(e.ToolStrip, 16);
                int y = e.Item.Height / 2;
                using (var pen = new Pen(Color.FromArgb(218, 218, 221)))
                {
                    e.Graphics.DrawLine(pen, inset, y, e.Item.Width - inset, y);
                }
            }

            protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
            {
                var text = e.TextRectangle;
                text.Y = (e.Item.Height - text.Height) / 2;
                if (e.Item.Image == null)
                {
                    // 纯文本命令与侧栏对齐，缩略图条目沿用系统测量出的图文间距。
                    text.X = Px(e.ToolStrip, 14);
                }
                e.TextRectangle = text;
                e.TextColor = e.Item.Enabled ? Color.Black : SystemColors.GrayText;
                base.OnRenderItemText(e);
            }

            protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
            {
                var menu = e.Item.Owner;
                float x = e.ArrowRectangle.Left + e.ArrowRectangle.Width / 2f;
                float y = e.ArrowRectangle.Top + e.ArrowRectangle.Height / 2f;
                float size = Px(menu, 4);
                float dx = e.Direction == ArrowDirection.Left ? -size : size;
                var state = e.Graphics.Save();
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var pen = new Pen(e.Item.Selected ? SystemColors.Highlight : SystemColors.GrayText, size / 3f))
                {
                    e.Graphics.DrawLines(pen, new[] { new PointF(x - dx / 2, y - size),
                        new PointF(x + dx / 2, y), new PointF(x - dx / 2, y + size) });
                }
                e.Graphics.Restore(state);
            }
        }
    }
}
