namespace Momento.Main
{
    public interface IScrapRemovedListener
    {
        void ScrapRemoved(object sender, ScrapEventArgs e);
    }
}
