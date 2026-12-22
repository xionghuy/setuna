using System.Drawing;

namespace Momento.Main.StyleItems
{
    using Momento.Properties;

    public class CRotateStyleItem : CStyleItem
    {
        public CRotateStyleItem()
        {
            Rotate = 0;
            VerticalReflection = false;
            HorizonReflection = false;
        }

        public override void Apply(ref ScrapBase scrap, Point clickpoint)
        {
            var flag = false;
            var image = scrap.Image;
            var rotate = Rotate;
            if (rotate != 90)
            {
                if (rotate != 180)
                {
                    if (rotate == 270)
                    {
                        image.RotateFlip(RotateFlipType.Rotate270FlipNone);
                        flag = true;
                    }
                }
                else
                {
                    image.RotateFlip(RotateFlipType.Rotate180FlipNone);
                }
            }
            else
            {
                image.RotateFlip(RotateFlipType.Rotate90FlipNone);
                flag = true;
            }
            if (VerticalReflection)
            {
                image.RotateFlip(RotateFlipType.Rotate180FlipX);
            }
            if (HorizonReflection)
            {
                image.RotateFlip(RotateFlipType.RotateNoneFlipX);
            }
            if (flag)
            {
                var width = scrap.ClientSize.Width;
                var height = scrap.ClientSize.Height;
                var left = scrap.Location.X + (width - height) / 2;
                var top = scrap.Location.Y + (height - width) / 2;
                scrap.SuspendLayout();
                scrap.ClientSize = new Size(height, width);
                scrap.Left = left;
                scrap.Top = top;
                scrap.ResumeLayout();
            }
            scrap.Refresh();
        }

        public override string GetDisplayName()
        {
            return "旋转和翻转";
        }

        public override string GetDescription()
        {
            return "旋转和翻转参考图。";
        }

        protected override ToolBoxForm GetToolBoxForm()
        {
            return new RotateStyleItemPanel(this);
        }

        protected override void SetTunedStyleItem(CStyleItem newOwn)
        {
            var crotateStyleItem = (CRotateStyleItem)newOwn;
            Rotate = crotateStyleItem.Rotate;
            VerticalReflection = crotateStyleItem.VerticalReflection;
            HorizonReflection = crotateStyleItem.HorizonReflection;
        }

        public override Bitmap GetIcon()
        {
            return Resources.Icon_Rotate;
        }

        public int Rotate;

        public bool VerticalReflection;

        public bool HorizonReflection;
    }
}
