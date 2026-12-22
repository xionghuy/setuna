namespace Momento.Main.Style
{
    public class CDustEraseStyle : CPreStyle
    {
        public CDustEraseStyle()
        {
            _styleid = -8;
            _stylename = "清空回收站";
        }

        public override void Apply(ref ScrapBase scrap)
        {
            scrap.Manager.EraseDustBox();
        }
    }
}
