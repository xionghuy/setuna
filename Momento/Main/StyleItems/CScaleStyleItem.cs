using System.Drawing;
using System.Drawing.Drawing2D;

namespace Momento.Main.StyleItems
{
    using Momento.Properties;

    public class CScaleStyleItem : CStyleItem
    {
        public CScaleStyleItem()
        {
            Value = 100;
        }

        public int Value
        {
            get => _scalevalue;
            set => _scalevalue = value;
        }

        public CScaleStyleItem.ScaleSetType SetType
        {
            get => _fixed;
            set => _fixed = value;
        }

        public InterpolationMode InterpolationMode
        {
            get => _interpolationmode;
            set
            {
                try
                {
                    _interpolationmode = value;
                }
                catch
                {
                    _interpolationmode = InterpolationMode.HighQualityBicubic;
                }
            }
        }

        public override string GetDisplayName()
        {
            return "缩放参考图";
        }

        public override string GetDescription()
        {
            return "用于缩小/扩大参考图。";
        }

        public override void Apply(ref ScrapBase scrap, Point clickpoint)
        {
            if (_fixed == CScaleStyleItem.ScaleSetType.Fixed)
            {
                scrap.Scale = _scalevalue;
            }
            else
            {
                scrap.Scale += _scalevalue;
            }
            if (_interpolationmode != InterpolationMode.Invalid)
            {
                if (_interpolationmode != InterpolationMode.Low)
                {
                    scrap.InterpolationMode = _interpolationmode;
                }
                else
                {
                    var interpolationMode = scrap.InterpolationMode;
                    if (interpolationMode != InterpolationMode.High)
                    {
                        switch (interpolationMode)
                        {
                            case InterpolationMode.HighQualityBilinear:
                                scrap.InterpolationMode = InterpolationMode.HighQualityBicubic;
                                break;
                            case InterpolationMode.HighQualityBicubic:
                                scrap.InterpolationMode = InterpolationMode.NearestNeighbor;
                                break;
                            default:
                                scrap.InterpolationMode = InterpolationMode.High;
                                break;
                        }
                    }
                    else
                    {
                        scrap.InterpolationMode = InterpolationMode.HighQualityBilinear;
                    }
                }
            }
            scrap.Refresh();
        }

        protected override ToolBoxForm GetToolBoxForm()
        {
            return new ScaleStyleItemPanel(this);
        }

        protected override void SetTunedStyleItem(CStyleItem newOwn)
        {
            var cscaleStyleItem = (CScaleStyleItem)newOwn;
            Value = cscaleStyleItem.Value;
            SetType = cscaleStyleItem.SetType;
            InterpolationMode = cscaleStyleItem.InterpolationMode;
        }

        public override Bitmap GetIcon()
        {
            return Resources.Icon_Scale;
        }

        protected int _scalevalue;

        protected CScaleStyleItem.ScaleSetType _fixed;

        protected InterpolationMode _interpolationmode;

        public enum ScaleSetType
        {
            Fixed,
            Increment
        }
    }
}
