namespace Momento.Main.Style
{
    public class COptionStyle : CPreStyle
    {
        public COptionStyle()
        {
            _styleid = -10;
            _stylename = "选项";
        }

        public override void Apply(ref ScrapBase scrap)
        {
            var bindForm = scrap.Manager.BindForm;
            bindForm.Option();
        }
    }
}
