using System.Drawing;

namespace Momento.Main.StyleItems
{
    using Momento.Properties;

    public class COpacityStyleItem : CStyleItem
    {
        public COpacityStyleItem()
        {
            Opacity = 100;
            Absolute = true;
        }

        public int Opacity
        {
            get => (int)(_opacity * 100.0);
            set => _opacity = value / 100.0;
        }

        public override void Apply(ref ScrapBase scrap, Point clickpoint)
        {
            if (Absolute)
            {
                if (_opacity > 1.0)
                {
                    scrap.ActiveOpacity = 1.0;
                    return;
                }
                if (_opacity < 0.01)
                {
                    scrap.ActiveOpacity = 0.01;
                    return;
                }
                scrap.ActiveOpacity = _opacity;
                return;
            }
            else
            {
                if (scrap.ActiveOpacity + _opacity > 1.0)
                {
                    scrap.ActiveOpacity = 1.0;
                    return;
                }
                if (scrap.ActiveOpacity + _opacity < 0.01)
                {
                    scrap.ActiveOpacity = 0.01;
                    return;
                }
                scrap.ActiveOpacity += _opacity;
                return;
            }
        }

        public override string GetDisplayName()
        {
            return "不透明度";
        }

        public override string GetDescription()
        {
            return "设置不透明的参考图。";
        }

        protected override ToolBoxForm GetToolBoxForm()
        {
            return new OpacityStyleItemPanel(this);
        }

        protected override void SetTunedStyleItem(CStyleItem newOwn)
        {
            var copacityStyleItem = (COpacityStyleItem)newOwn;
            Opacity = copacityStyleItem.Opacity;
            Absolute = copacityStyleItem.Absolute;
        }

        public override Bitmap GetIcon()
        {
            return Resources.Icon_Opacoty;
        }

        protected double _opacity;

        public bool Absolute;
    }
}
