using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using SETUNA.Main.KeyItems;
using SETUNA.Main.Style;

namespace SETUNA.Main.Option
{
    public partial class OptionForm : BaseForm
    {
        public OptionForm(SetunaOption opt)
        {
            InitializeComponent();
            InitializeSidebar();
            _so = opt;
            LoadSetunaOption();
        }

        private void LoadSetunaOption()
        {
            Prepare_SetunaAll();
            chkCC7.Checked = _so.Setuna.ClickCapture7;
            chkCC8.Checked = _so.Setuna.ClickCapture8;
            chkCC9.Checked = _so.Setuna.ClickCapture9;
            chkCC4.Checked = _so.Setuna.ClickCapture4;
            chkCC6.Checked = _so.Setuna.ClickCapture6;
            chkCC1.Checked = _so.Setuna.ClickCapture1;
            chkCC2.Checked = _so.Setuna.ClickCapture2;
            chkCC3.Checked = _so.Setuna.ClickCapture3;
            listStyles.BeginUpdate();
            listStyles.Items.Clear();
            for (var i = 0; i < _so.Styles.Count; i++)
            {
                listStyles.Items.Add(_so.Styles[i]);
            }
            listStyles.EndUpdate();
            _createStyleId = _so.Scrap.CreateStyleID;
            _wclickStyleId = _so.Scrap.WClickStyleID;
            chkScrapImageDrag.Checked = _so.Scrap.ImageDrag;
            chkInactiveAlphaChange.Checked = _so.Scrap.InactiveAlphaChange;
            numInactiveAlpha.Value = _so.Scrap.InactiveAlphaValue;
            chkMouseOverAlphaChange.Checked = _so.Scrap.MouseOverAlphaChange;
            numMouseOverAlpha.Value = _so.Scrap.MouseOverAlphaValue;
            Prepare_ScrapMenu();
            RefreshStyleList_Scrap();

            checkBox_topMost.Checked = _so.Setuna.TopMostEnabled;
            checkBox_autoStartup.Checked = Startup.AutoStartup.IsSetup();
            checkBox_cursor.Checked = _so.Setuna.CursorEnabled;
            checkBox_fullscreenCursor.Checked = _so.Setuna.FullscreenCursor;
            checkBox_magnifier.Checked = _so.Setuna.MagnifierEnabled;

            radioButton1_fullscreenCursor.Checked = _so.Setuna.FullscreenCursorSolid;
            radioButton2_fullscreenCursor.Checked = !_so.Setuna.FullscreenCursorSolid;
            pictureBox_fullscreenCursor.BackColor = _so.Setuna.FullscreenCursorLineColor;

            checkBox_transparent.Checked = _so.Setuna.BackgroundTransparentEnabled;
        }

        private void WriteSetunaOption()
        {
            _so.ScrapHotKeys[0] = hotkeyControl1.Hotkey;
            _so.ScrapHotKeys[1] = hotkeyControl2.Hotkey;
            _so.ScrapHotKeyEnable = checkBox1.Checked;
            if (rdoExeTypeApp.Checked)
            {
                _so.Setuna.AppType = SetunaOption.SetunaOptionData.ApplicationType.ApplicationMode;
            }
            else
            {
                _so.Setuna.AppType = SetunaOption.SetunaOptionData.ApplicationType.ResidentMode;
            }
            _so.Setuna.ShowMainWindow = chkShowMainWindow.Checked;
            if (rdoDupNone.Checked)
            {
                _so.Setuna.DupType = SetunaOption.SetunaOptionData.OpeningType.Normal;
            }
            else
            {
                _so.Setuna.DupType = SetunaOption.SetunaOptionData.OpeningType.Capture;
            }
            _so.Setuna.SelectLineSolid = rdoSelLineTypeSolid.Checked;
            _so.Setuna.SelectLineColorR = picSelectAreaLineColor.BackColor.R;
            _so.Setuna.SelectLineColorG = picSelectAreaLineColor.BackColor.G;
            _so.Setuna.SelectLineColorB = picSelectAreaLineColor.BackColor.B;
            _so.Setuna.SelectBackColorR = picSelectAreaBackColor.BackColor.R;
            _so.Setuna.SelectBackColorG = picSelectAreaBackColor.BackColor.G;
            _so.Setuna.SelectBackColorB = picSelectAreaBackColor.BackColor.B;
            _so.Setuna.SelectAreaTransparent = (int)numSelectAreaTrans.Value;
            _so.Setuna.DustBoxEnable = chkDustBox.Checked;
            _so.Setuna.DustBoxCapacity = (ushort)numDustBox.Value;
            _so.Scrap.CreateStyleID = _createStyleId;
            _so.Scrap.WClickStyleID = _wclickStyleId;
            _so.Scrap.ImageDrag = chkScrapImageDrag.Checked;
            _so.Scrap.InactiveAlphaChange = chkInactiveAlphaChange.Checked;
            _so.Scrap.InactiveAlphaValue = (sbyte)numInactiveAlpha.Value;
            _so.Scrap.MouseOverAlphaChange = chkMouseOverAlphaChange.Checked;
            _so.Scrap.MouseOverAlphaValue = (sbyte)numMouseOverAlpha.Value;
            _so.Setuna.ClickCapture7 = chkCC7.Checked;
            _so.Setuna.ClickCapture8 = chkCC8.Checked;
            _so.Setuna.ClickCapture9 = chkCC9.Checked;
            _so.Setuna.ClickCapture4 = chkCC4.Checked;
            _so.Setuna.ClickCapture6 = chkCC6.Checked;
            _so.Setuna.ClickCapture1 = chkCC1.Checked;
            _so.Setuna.ClickCapture2 = chkCC2.Checked;
            _so.Setuna.ClickCapture3 = chkCC3.Checked;
            _so.Styles.Clear();
            for (var i = 0; i < listStyles.Items.Count; i++)
            {
                _so.Styles.Add((CStyle)listStyles.Items[i]);
            }
            _so.Scrap.SubMenuStyles = GetStyleIDList_Menu();

            _so.Setuna.TopMostEnabled = checkBox_topMost.Checked;
            Startup.AutoStartup.Set(checkBox_autoStartup.Checked);
            _so.Setuna.CursorEnabled = checkBox_cursor.Checked;
            _so.Setuna.FullscreenCursor = checkBox_fullscreenCursor.Checked;
            _so.Setuna.MagnifierEnabled = checkBox_magnifier.Checked;

            _so.Setuna.FullscreenCursorSolid = radioButton1_fullscreenCursor.Checked;
            _so.Setuna.FullscreenCursorColorR = pictureBox_fullscreenCursor.BackColor.R;
            _so.Setuna.FullscreenCursorColorG = pictureBox_fullscreenCursor.BackColor.G;
            _so.Setuna.FullscreenCursorColorB = pictureBox_fullscreenCursor.BackColor.B;

            _so.Setuna.BackgroundTransparentEnabled = checkBox_transparent.Checked;

            foreach (var item in Mainform.Instance.scrapBook)
            {
                item.Refresh();
            }
        }

        private void Prepare_SetunaAll()
        {
            hotkeyControl1.Hotkey = _so.ScrapHotKeys[0];
            hotkeyControl2.Hotkey = _so.ScrapHotKeys[1];
            checkBox1.Checked = _so.ScrapHotKeyEnable;
            rdoSelLineTypeSolid.Checked = _so.Setuna.SelectLineSolid;
            rdoSelLineTypeDotted.Checked = !_so.Setuna.SelectLineSolid;
            picSelectAreaLineColor.BackColor = _so.Setuna.SelectLineColor;
            picSelectAreaBackColor.BackColor = _so.Setuna.SelectBackColor;
            numSelectAreaTrans.Value = _so.Setuna.SelectAreaTransparent;
            chkDustBox.Checked = _so.Setuna.DustBoxEnable;
            numDustBox.Value = _so.Setuna.DustBoxCapacity;
            if (_so.Setuna.AppType == SetunaOption.SetunaOptionData.ApplicationType.ApplicationMode)
            {
                rdoExeTypeApp.Checked = true;
            }
            else
            {
                rdoExeTypeResident.Checked = true;
            }
            chkShowMainWindow.Checked = _so.Setuna.ShowMainWindow;
            if (_so.Setuna.DupType == SetunaOption.SetunaOptionData.OpeningType.Normal)
            {
                rdoDupNone.Checked = true;
            }
            else
            {
                rdoDupCapture.Checked = true;
            }
        }

        private void InitializeSidebar()
        {
            // .NET Framework 的 Icon.ToBitmap 无法直接读取 ICO 中的 PNG 图层。
            using (var icon = new Icon(Properties.Resources.AppIcon, 256, 256))
            using (var nativeIcon = Icon.FromHandle(icon.Handle))
            {
                sidebarLogo.Image = nativeIcon.ToBitmap();
            }
            sidebarLogo.Disposed += (s, e) => sidebarLogo.Image?.Dispose();

            BindMenuItem(lblMenuAll, pageAll, "SETUNA 常规设置。");
            BindMenuItem(lblMenuCapture, pageCapture, "进行有关截取的设置。");
            BindMenuItem(lblMenuScrap, pageScrap, "进行参考图的常规设置。");
            BindMenuItem(lblMenuStyle, pageStyle, "创建一个由多个操作组合而成的自动操作。");
            BindMenuItem(lblMenuMenu, pageScrapMenu, "设置右键单击参考图时的菜单。");
            BindMenuItem(lblMenuMisc, pageMisc, "设置鼠标样式等选项。");
        }

        private void BindMenuItem(Label item, TabPage page, string hint)
        {
            void UpdateSelection()
            {
                item.BackColor = tabControl1.SelectedTab == page
                    ? Color.FromArgb(224, 224, 226)
                    : panel1.BackColor;
            }

            item.Click += (s, e) => tabControl1.SelectedTab = page;
            item.MouseEnter += (s, e) =>
            {
                lblComment.Text = hint;
                if (tabControl1.SelectedTab != page)
                {
                    item.BackColor = Color.FromArgb(234, 234, 236);
                }
            };
            item.MouseLeave += (s, e) =>
            {
                lblComment.Text = string.Empty;
                UpdateSelection();
            };
            tabControl1.SelectedIndexChanged += (s, e) => UpdateSelection();
            UpdateSelection();
        }

        private void tabControl1_TabIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab == pageScrapMenu)
            {
                RefreshScrapMenuStyleList_Menu();
                RefreshScrapMenuList_Menu(GetStyleIDList_Menu());
            }
        }

        private void SetStyleList_Scrap(ComboBox combo)
        {
            var cstyle = new CStyle
            {
                StyleID = 0,
                StyleName = ""
            };
            combo.BeginUpdate();
            combo.Items.Clear();
            combo.Items.Add(cstyle);
            for (var i = 0; i < listStyles.Items.Count; i++)
            {
                combo.Items.Add(listStyles.Items[i]);
            }
            combo.EndUpdate();
        }

        private int FindStyle_Scrap(ComboBox combo, int styleId)
        {
            var result = 0;
            if (styleId != 0)
            {
                for (var i = 0; i < combo.Items.Count; i++)
                {
                    var cstyle = (CStyle)combo.Items[i];
                    if (cstyle.StyleID == styleId)
                    {
                        result = i;
                        break;
                    }
                }
            }
            return result;
        }

        private void RefreshStyleList_Scrap()
        {
            SetStyleList_Scrap(cmbCreateStyle);
            SetStyleList_Scrap(cmbWClickStyle);
            cmbCreateStyle.SelectedIndex = FindStyle_Scrap(cmbCreateStyle, _createStyleId);
            cmbWClickStyle.SelectedIndex = FindStyle_Scrap(cmbWClickStyle, _wclickStyleId);
        }

        private void cmbCreateStyle_SelectionChangeCommitted(object sender, EventArgs e)
        {
            var cstyle = (CStyle)cmbCreateStyle.SelectedItem;
            if (cstyle.StyleName != "")
            {
                _createStyleId = cstyle.StyleID;
                return;
            }
            _createStyleId = 0;
        }

        private void cmbWClickStyle_SelectionChangeCommitted(object sender, EventArgs e)
        {
            var cstyle = (CStyle)cmbWClickStyle.SelectedItem;
            if (cstyle.StyleName != "")
            {
                _wclickStyleId = cstyle.StyleID;
                return;
            }
            _wclickStyleId = 0;
        }

        private void EditStyle_ScrapStyle()
        {
            if (listStyles.SelectedItem != null)
            {
                GetKeyItemBook_ScrapStyle(out var keybook);
                var selectedIndex = listStyles.SelectedIndex;
                var styleEditForm = new StyleEditForm((CStyle)listStyles.SelectedItem, keybook)
                {
                    Text = ((CStyle)listStyles.SelectedItem).StyleName + "的相关编辑"
                };
                var dialogResult = styleEditForm.ShowDialog();
                if (dialogResult == DialogResult.OK)
                {
                    listStyles.Items[selectedIndex] = styleEditForm.Style;
                    RefreshStyleList_Scrap();
                }
            }
        }

        private void SelectStyle_ScrapStyle()
        {
            listStyleItems.Items.Clear();
            listKeyItems.Items.Clear();
            if (listStyles.SelectedItem != null)
            {
                var cstyle = (CStyle)listStyles.SelectedItem;
                for (var i = 0; i < cstyle.Items.Length; i++)
                {
                    listStyleItems.Items.Add(cstyle.Items[i]);
                }
                for (var j = 0; j < cstyle.KeyItems.Length; j++)
                {
                    listKeyItems.Items.Add(cstyle.KeyItems[j]);
                }
            }
        }

        private void GetKeyItemBook_ScrapStyle(out KeyItemBook keybook)
        {
            keybook = new KeyItemBook();
            for (var i = 0; i < listStyles.Items.Count; i++)
            {
                var cstyle = (CStyle)listStyles.Items[i];
                keybook.AddKeyItem(cstyle.KeyItems);
            }
        }

        private void btnNewStyle_Click(object sender, EventArgs e)
        {
            GetKeyItemBook_ScrapStyle(out var keybook);
            var cstyle = new CStyle();
            using (var styleEditForm = new StyleEditForm(cstyle, keybook))
            {
                styleEditForm.Text = "新建自动操作";
                var dialogResult = styleEditForm.ShowDialog();
                if (dialogResult == DialogResult.OK)
                {
                    cstyle.MakeStyleID();
                    listStyles.Items.Add(cstyle);
                    RefreshStyleList_Scrap();
                }
            }
        }

        private void btnCopy_Click_1(object sender, EventArgs e)
        {
            if (listStyles.SelectedItem != null)
            {
                GetKeyItemBook_ScrapStyle(out var keybook);
                var cstyle = ((CStyle)listStyles.SelectedItem).DeepCopy();
                cstyle.StyleName = "";
                cstyle.ClearKey();
                var dialogResult = new StyleEditForm(cstyle, keybook)
                {
                    Text = "新建自动操作"
                }.ShowDialog();
                if (dialogResult == DialogResult.OK)
                {
                    cstyle.MakeStyleID();
                    listStyles.Items.Add(cstyle);
                }
            }
        }

        private void btnEditStyle_Click(object sender, EventArgs e)
        {
            EditStyle_ScrapStyle();
        }

        private void btnDeleteStyle_Click(object sender, EventArgs e)
        {
            if (listStyles.SelectedItem != null)
            {
                var styleID = ((CStyle)listStyles.SelectedItem).StyleID;
                listStyles.Items.Remove(listStyles.SelectedItem);
                if (_createStyleId == styleID)
                {
                    _createStyleId = 0;
                }
                RefreshStyleList_Scrap();
            }
        }

        private void listStyles_DoubleClick(object sender, EventArgs e)
        {
            EditStyle_ScrapStyle();
        }

        private void listStyles_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectStyle_ScrapStyle();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            WriteSetunaOption();
            base.DialogResult = DialogResult.OK;
            base.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            base.DialogResult = DialogResult.Cancel;
            base.Close();
        }

        private void pictureBox_Click(object sender, EventArgs e)
        {
            var colorDialog = new ColorDialog();
            var dialogResult = colorDialog.ShowDialog();
            if (dialogResult == DialogResult.OK)
            {
                var pictureBox = (PictureBox)sender;
                pictureBox.BackColor = colorDialog.Color;
            }
        }

        private void Prepare_ScrapMenu()
        {
            listScrapMenuItems.Items.Clear();
            foreach (var item in CPreStyles.GetPreStyleList())
            {
                listScrapMenuItems.Items.Add(item);
            }
            RefreshScrapMenuList_Menu(_so.Scrap.SubMenuStyles);
        }

        private void RefreshScrapMenuStyleList_Menu()
        {
            base.SuspendLayout();
            SetStyleList_Menu(listScrapMenuStyles);
            base.ResumeLayout();
        }

        private void RefreshScrapMenuList_Menu(List<int> style_ids)
        {
            listScrapMenuList.BeginUpdate();
            listScrapMenuList.Items.Clear();
            foreach (var num in style_ids)
            {
                var source = num >= 0 ? listStyles : listScrapMenuItems;
                foreach (CStyle style in source.Items)
                {
                    if (style.StyleID == num)
                    {
                        listScrapMenuList.Items.Add(style);
                        break;
                    }
                }
            }
            listScrapMenuList.EndUpdate();
        }

        private List<int> GetStyleIDList_Menu()
        {
            var list = new List<int>();
            foreach (var obj in listScrapMenuList.Items)
            {
                var cstyle = (CStyle)obj;
                list.Add(cstyle.StyleID);
            }
            return list;
        }

        private void SetStyleList_Menu(ListBox list)
        {
            list.BeginUpdate();
            list.Items.Clear();
            for (var i = 0; i < listStyles.Items.Count; i++)
            {
                var item = (CStyle)listStyles.Items[i];
                list.Items.Add(item);
            }
            list.EndUpdate();
        }

        private void listScrapMenuStyles_Enter(object sender, EventArgs e)
        {
            listScrapMenuItems.ClearSelected();
        }

        private void listScrapMenuItems_Enter(object sender, EventArgs e)
        {
            listScrapMenuStyles.ClearSelected();
        }

        private void btnScrapMenuMove_Click(object sender, EventArgs e)
        {
            if (listScrapMenuStyles.SelectedIndex >= 0)
            {
                listScrapMenuStyles_MouseDoubleClick(null, null);
                return;
            }
            if (listScrapMenuItems.SelectedIndex >= 0)
            {
                listScrapMenuItems_MouseDoubleClick(null, null);
            }
        }

        private void listScrapMenuStyles_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            var selectedIndex = listScrapMenuList.Items.Add(listScrapMenuStyles.SelectedItem);
            listScrapMenuList.SelectedIndex = selectedIndex;
        }

        private void listScrapMenuItems_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            var selectedIndex = listScrapMenuList.Items.Add(listScrapMenuItems.SelectedItem);
            listScrapMenuList.SelectedIndex = selectedIndex;
        }

        private void btnInitialize_Click(object sender, EventArgs e)
        {
            var dialogResult = MessageBox.Show("进行设置内容的初始化。", Application.ProductName, MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2);
            if (dialogResult == DialogResult.OK)
            {
                _so = SetunaOption.GetDefaultOption();
                LoadSetunaOption();
            }
        }

        public SetunaOption Option => _so;

        private void rdoExeTypeResident_CheckedChanged(object sender, EventArgs e)
        {
            chkShowMainWindow.Enabled = rdoExeTypeResident.Checked;
        }

        private void chkCC_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                var checkBox = (CheckBox)sender;
                if (checkBox.Checked)
                {
                    checkBox.BackColor = Color.FromArgb(223, 241, 255);
                }
                else
                {
                    checkBox.BackColor = SystemColors.Window;
                }
            }
            catch
            {
            }
        }

        private SetunaOption _so;

        private int _createStyleId;

        private int _wclickStyleId;

        private void OptionForm_Shown(object sender, EventArgs e)
        {
            TopMost = true;

            Layer.LayerManager.Instance.SuspendRefresh();
        }

        private void OptionForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Layer.LayerManager.Instance.ResumeRefresh();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start(Cache.CacheManager.Path);
        }
    }
}
