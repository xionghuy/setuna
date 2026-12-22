namespace Momento.Main.Style
{
    public class CCaptureStyle : CPreStyle
    {
        public CCaptureStyle()
        {
            _styleid = -9;
            _stylename = "制作参考图";
        }

        public override void Apply(ref ScrapBase scrap)
        {
            var bindForm = scrap.Manager.BindForm;
            bindForm.StartCapture();
        }
    }
}
