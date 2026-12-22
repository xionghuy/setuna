namespace Momento.Main
{
    public interface IScrapStyleListener
    {
        void ScrapCreated(object sender, ScrapEventArgs e);

        void ScrapInactived(object sender, ScrapEventArgs e);

        void ScrapInactiveMouseOver(object sender, ScrapEventArgs e);

        void ScrapInactiveMouseOut(object sender, ScrapEventArgs e);
    }
}
