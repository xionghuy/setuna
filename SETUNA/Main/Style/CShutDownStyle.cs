namespace SETUNA.Main.Style
{
    public class CShutDownStyle : CPreStyle
    {
        public CShutDownStyle()
        {
            _styleid = -11;
            _stylename = "退出SETUNA";
        }

        public override void Apply(ref ScrapBase scrap)
        {
            var bindForm = scrap.Manager.BindForm;
            bindForm.Close();
        }
    }
}
