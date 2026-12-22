using System.Collections.Generic;

namespace Momento.Main.Style
{
    public abstract class CPreStyles
    {
        public static List<CStyle> GetPreStyleList()
        {
            return new List<CStyle>
            {
                new CCloseStyle(),
                new CSeparatorStyle(),
                new CScrapListStyle(),
                new CDustBoxStyle(),
                new CDustEraseStyle(),
                new CDustScrapStyle(),
                new CCaptureStyle(),
                new CPasteStyle(),
                new COptionStyle(),
                new CShutDownStyle(),
            };
        }

        public static CStyle GetPreStyle(int style_id)
        {
            var preStyleList = CPreStyles.GetPreStyleList();
            foreach (var cstyle in preStyleList)
            {
                if (cstyle.StyleID == style_id)
                {
                    return cstyle;
                }
            }
            return null;
        }
    }
}
