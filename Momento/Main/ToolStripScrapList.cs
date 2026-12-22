using System.Collections;

namespace Momento.Main
{
    public class ToolStripScrapList : ToolStripAbstractList
    {
        public ToolStripScrapList(string text, ScrapBook scrapbook) : base(text, scrapbook)
        {
        }

        protected override bool IsExists()
        {
            return _scrapbook != null && _scrapbook.ScrapCount > 0;
        }

        protected override ArrayList GetItems()
        {
            var arrayList = new ArrayList();
            foreach (var value in _scrapbook)
            {
                arrayList.Add(value);
            }
            return arrayList;
        }
    }
}
