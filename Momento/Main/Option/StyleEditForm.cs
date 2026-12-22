using System;
using System.Windows.Forms;
using Momento.Main.KeyItems;
using Momento.Main.Style;
using Momento.Main.StyleItems;

namespace Momento.Main.Option
{
    public partial class StyleEditForm : BaseForm
    {
        public StyleEditForm(CStyle trgStyle, KeyItemBook keybook)
        {
            InitializeComponent();
            base.ResizeRedraw = true;
            _trgStyle = trgStyle;
            _keybook = keybook;
            cmKey = Keys.None;
            if (_trgStyle == null)
            {
                _trgStyle = new CStyle();
            }
            txtStyleName.Text = _trgStyle.GetName();
            RefreshStyleItemList();
            RefreshAllStyleItemList();
            RefreshKeyItemList();
            txtStyleName_TextChanged(txtStyleName, new EventArgs());
        }

        public CStyle Style => _trgStyle;

        private void RefreshStyleItemList()
        {
            var selectedIndex = listStyleItem.SelectedIndex;
            listStyleItem.Items.Clear();
            for (var i = 0; i < _trgStyle.Items.Length; i++)
            {
                listStyleItem.Items.Add(_trgStyle.Items[i]);
            }
            listStyleItem.SelectedIndex = selectedIndex;
        }

        private void RefreshAllStyleItemList()
        {
            var allStyleItems = StyleItemDictionary.GetAllStyleItems();
            listAllStyleItem.BeginUpdate();
            listAllStyleItem.Items.Clear();
            for (var i = 0; i < allStyleItems.Length; i++)
            {
                listAllStyleItem.Items.Add(allStyleItems[i]);
            }
            listAllStyleItem.EndUpdate();
        }

        private void RefreshKeyItemList()
        {
            listKeys.Items.Clear();
            for (var i = 0; i < _trgStyle.KeyItems.Length; i++)
            {
                listKeys.Items.Add(_trgStyle.KeyItems[i]);
            }
        }

        private void btnItemDelete_Click(object sender, EventArgs e)
        {
            if (listStyleItem.SelectedItem != null)
            {
                var selectedIndex = listStyleItem.SelectedIndex;
                listStyleItem.Items.Remove(listStyleItem.SelectedItem);
                if (selectedIndex <= listStyleItem.Items.Count - 1)
                {
                    listStyleItem.SelectedIndex = selectedIndex;
                    return;
                }
                listStyleItem.SelectedIndex = listStyleItem.Items.Count - 1;
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            InsertStyleItem();
        }

        private void listAllStyleItem_DoubleClick(object sender, EventArgs e)
        {
            var listBox = (ListBox)sender;
            if (listBox.SelectedItem != null)
            {
                InsertStyleItem();
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (txtStyleName.Text.Trim().Length == 0)
            {
                MessageBox.Show("请输入自动操作名。", Text, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                txtStyleName.Focus();
                return;
            }
            WriteValue();
            base.DialogResult = DialogResult.OK;
            base.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            base.DialogResult = DialogResult.Cancel;
            base.Close();
        }

        private void WriteValue()
        {
            _trgStyle.StyleName = txtStyleName.Text.Trim();
            _trgStyle.ClearStyle();
            for (var i = 0; i < listStyleItem.Items.Count; i++)
            {
                _trgStyle.AddStyle((CStyleItem)listStyleItem.Items[i]);
            }
            _trgStyle.ClearKey();
            for (var j = 0; j < listKeys.Items.Count; j++)
            {
                var key = (Keys)((KeyItem)listKeys.Items[j])._key;
                var keyItem = _keybook.FindKeyItem(key);
                if (keyItem != null)
                {
                    keyItem.Deparent();
                }
                _trgStyle.AddKeyItem(key);
            }
        }

        private void InsertStyleItem()
        {
            if (listAllStyleItem.SelectedItem != null)
            {
                var cstyleItem = (CStyleItem)((CStyleItem)listAllStyleItem.SelectedItem).Clone();
                if (cstyleItem.IsSetting)
                {
                    cstyleItem.StyleItemSetting();
                }
                if (listStyleItem.SelectedIndex == -1)
                {
                    listStyleItem.Items.Add(cstyleItem);
                    listStyleItem.SelectedIndex = listStyleItem.Items.Count - 1;
                    return;
                }
                listStyleItem.Items.Insert(listStyleItem.SelectedIndex + 1, cstyleItem);
                listStyleItem.SelectedIndex++;
            }
        }

        private void listStyleItem_DoubleClick(object sender, EventArgs e)
        {
            if (listStyleItem.SelectedItem != null)
            {
                ((CStyleItem)listStyleItem.SelectedItem).StyleItemSetting();
            }
        }

        private void btnItemUp_Click(object sender, EventArgs e)
        {
            if (listStyleItem.SelectedItem != null && listStyleItem.SelectedIndex > 0)
            {
                var selectedIndex = listStyleItem.SelectedIndex;
                var value = (CStyleItem)listStyleItem.SelectedItem;
                listStyleItem.Items[selectedIndex] = listStyleItem.Items[selectedIndex - 1];
                listStyleItem.Items[selectedIndex - 1] = value;
                listStyleItem.SelectedIndex = selectedIndex - 1;
            }
        }

        private void btnItemDown_Click(object sender, EventArgs e)
        {
            if (listStyleItem.SelectedItem != null && listStyleItem.SelectedIndex + 1 < listStyleItem.Items.Count)
            {
                var selectedIndex = listStyleItem.SelectedIndex;
                var value = (CStyleItem)listStyleItem.SelectedItem;
                listStyleItem.Items[selectedIndex] = listStyleItem.Items[selectedIndex + 1];
                listStyleItem.Items[selectedIndex + 1] = value;
                listStyleItem.SelectedIndex = selectedIndex + 1;
            }
        }

        private void btnKeyEntry_Click(object sender, EventArgs e)
        {
            if (hotkey.Hotkey != Keys.None)
            {
                var item = new KeyItem(hotkey.Hotkey);
                listKeys.Items.Add(item);
                toolTip1.Hide(label5);
            }
        }

        private void btnKeyDelete_Click(object sender, EventArgs e)
        {
            if (listKeys.SelectedIndex >= 0)
            {
                listKeys.Items.RemoveAt(listKeys.SelectedIndex);
            }
        }

        private void StyleEditForm_Shown(object sender, EventArgs e)
        {
            txtStyleName.Focus();
        }

        private void hotkey_KeyUp(object sender, KeyEventArgs e)
        {
            toolTip1.Active = false;
            if (cmKey != e.KeyData)
            {
                cmKey = e.KeyData;
                var keys = hotkey.Hotkey;
                if (keys != Keys.None)
                {
                    var keyItem = _keybook.FindKeyItem(keys);
                    if (keyItem != null)
                    {
                        var text = "「登记」，然后按目前的分配方式。";
                        toolTip1.Active = true;
                        toolTip1.ToolTipTitle = "「" + keyItem.ParentStyle.StyleName + "」被分配。";
                        toolTip1.Show(text, label5);
                    }
                }
            }
        }

        private void txtStyleName_TextChanged(object sender, EventArgs e)
        {
            btnOk.Enabled = (txtStyleName.TextLength > 0);
        }

        protected CStyle _trgStyle;

        protected KeyItemBook _keybook;

        private Keys cmKey;
    }
}
