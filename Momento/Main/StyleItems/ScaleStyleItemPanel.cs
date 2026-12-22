using System;
using System.Drawing.Drawing2D;

namespace Momento.Main.StyleItems
{
    internal partial class ScaleStyleItemPanel : ToolBoxForm
    {
        public ScaleStyleItemPanel(CScaleStyleItem item) : base(item)
        {
        }

        protected override void SetStyleToForm(object style)
        {
            var cscaleStyleItem = (CScaleStyleItem)style;
            InitializeComponent();
            cmbInterpolation.Items.Clear();
            cmbInterpolation.Items.Add(new ScaleStyleItemPanel.ComboItem<InterpolationMode>("不要更改", InterpolationMode.Invalid));
            cmbInterpolation.Items.Add(new ScaleStyleItemPanel.ComboItem<InterpolationMode>("最近邻法", InterpolationMode.NearestNeighbor));
            cmbInterpolation.Items.Add(new ScaleStyleItemPanel.ComboItem<InterpolationMode>("标准", InterpolationMode.High));
            cmbInterpolation.Items.Add(new ScaleStyleItemPanel.ComboItem<InterpolationMode>("双线性", InterpolationMode.HighQualityBilinear));
            cmbInterpolation.Items.Add(new ScaleStyleItemPanel.ComboItem<InterpolationMode>("两次立方", InterpolationMode.HighQualityBicubic));
            Text = cscaleStyleItem.GetDisplayName();
            numFixedScale.Minimum = 10m;
            numFixedScale.Maximum = 200m;
            barFixed.Minimum = 10;
            barFixed.Maximum = 200;
            numRelativeScale.Minimum = -190m;
            numRelativeScale.Maximum = 190m;
            barRelative.Minimum = -190;
            barRelative.Maximum = 190;
            numFixedScale.Value = 100m;
            barFixed.Value = 100;
            numRelativeScale.Value = 0m;
            barRelative.Value = 0;
            rdoFixed.Checked = (cscaleStyleItem.SetType == CScaleStyleItem.ScaleSetType.Fixed);
            rdoIncrement.Checked = (cscaleStyleItem.SetType == CScaleStyleItem.ScaleSetType.Increment);
            rdoFixed_CheckedChanged(this, null);
            if (rdoFixed.Checked)
            {
                numFixedScale.Value = cscaleStyleItem.Value;
            }
            else
            {
                numRelativeScale.Value = cscaleStyleItem.Value;
            }
            cmbInterpolation.SelectedIndex = 0;
            foreach (var obj in cmbInterpolation.Items)
            {
                var comboItem = (ScaleStyleItemPanel.ComboItem<InterpolationMode>)obj;
                if (comboItem.Item == cscaleStyleItem.InterpolationMode)
                {
                    cmbInterpolation.SelectedItem = comboItem;
                }
            }
        }

        protected override object GetStyleFromForm()
        {
            var cscaleStyleItem = new CScaleStyleItem();
            if (rdoFixed.Checked)
            {
                cscaleStyleItem.Value = (int)numFixedScale.Value;
            }
            else
            {
                cscaleStyleItem.Value = (int)numRelativeScale.Value;
            }
            cscaleStyleItem.SetType = (rdoFixed.Checked ? CScaleStyleItem.ScaleSetType.Fixed : CScaleStyleItem.ScaleSetType.Increment);
            cscaleStyleItem.InterpolationMode = ((ScaleStyleItemPanel.ComboItem<InterpolationMode>)cmbInterpolation.SelectedItem).Item;
            return cscaleStyleItem;
        }

        private void rdoFixed_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoFixed.Checked)
            {
                barFixed.Enabled = true;
                numFixedScale.Enabled = true;
                barRelative.Enabled = false;
                numRelativeScale.Enabled = false;
                return;
            }
            barFixed.Enabled = false;
            numFixedScale.Enabled = false;
            barRelative.Enabled = true;
            numRelativeScale.Enabled = true;
        }

        private void numFixedScale_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                barFixed.Value = (int)numFixedScale.Value;
                barRelative.Value = (int)numRelativeScale.Value;
            }
            catch
            {
            }
        }

        private void barFixed_Scroll(object sender, EventArgs e)
        {
            if (barFixed.Value != numFixedScale.Value)
            {
                numFixedScale.Value = barFixed.Value;
            }
            if (barRelative.Value != numRelativeScale.Value)
            {
                numRelativeScale.Value = barRelative.Value;
            }
        }

        private class ComboItem<T>
        {
            public ComboItem(string name, T item)
            {
                _item = item;
                _name = name;
            }

            public T Item
            {
                get => _item;
                set => _item = value;
            }

            public override string ToString()
            {
                return _name;
            }

            protected T _item;

            protected string _name;
        }
    }
}
