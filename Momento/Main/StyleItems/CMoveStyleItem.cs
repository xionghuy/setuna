using System.Drawing;

namespace Momento.Main.StyleItems
{
    using Momento.Properties;

    public class CMoveStyleItem : CStyleItem
    {
        public int Top
        {
            get => _top;
            set
            {
                if (value > CMoveStyleItem.MAX_MOVE)
                {
                    _top = CMoveStyleItem.MAX_MOVE;
                    return;
                }
                if (value < -CMoveStyleItem.MAX_MOVE)
                {
                    _top = -CMoveStyleItem.MAX_MOVE;
                    return;
                }
                _top = value;
            }
        }

        public int Left
        {
            get => _left;
            set
            {
                if (value > CMoveStyleItem.MAX_MOVE)
                {
                    _left = CMoveStyleItem.MAX_MOVE;
                    return;
                }
                if (value < -CMoveStyleItem.MAX_MOVE)
                {
                    _left = -CMoveStyleItem.MAX_MOVE;
                    return;
                }
                _left = value;
            }
        }

        public CMoveStyleItem()
        {
            Top = 0;
            Left = 0;
        }

        public override string GetDisplayName()
        {
            return "参考图的移动";
        }

        public override string GetDescription()
        {
            return "上下左右移动参考图。";
        }

        public override void Apply(ref ScrapBase scrap, Point clickpoint)
        {
            var targetLocation = new Point(scrap.TargetLocation.X, scrap.TargetLocation.Y);
            targetLocation.X += Left;
            targetLocation.Y += Top;
            scrap.TargetLocation = targetLocation;
        }

        protected override ToolBoxForm GetToolBoxForm()
        {
            return new MoveStyleItemPanel(this);
        }

        protected override void SetTunedStyleItem(CStyleItem newOwn)
        {
            var cmoveStyleItem = (CMoveStyleItem)newOwn;
            Top = cmoveStyleItem.Top;
            Left = cmoveStyleItem.Left;
        }

        public override Bitmap GetIcon()
        {
            return Resources.Icon_Move;
        }

        public static int MAX_MOVE = 1000;

        protected int _top;

        protected int _left;
    }
}
