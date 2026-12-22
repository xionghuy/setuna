using System;

namespace Momento.Main.StyleItems
{
    public static class StyleItemDictionary
    {
        public static CStyleItem[] GetAllStyleItems()
        {
            return new CStyleItem[]
            {
                new CMoveStyleItem(),
                new CScaleStyleItem(),
                new CMarginStyleItem(),
                new COpacityStyleItem(),
                new CCloseStyleItem(),
                new CRotateStyleItem(),
                new CCopyStyleItem(),
                new CPasteStyleItem(),
                new CImageBmpStyleItem(),
                new CImageJpegStyleItem(),
                new CImagePngStyleItem(),
                new CCompactStyleItem(),
                new CTrimStyleItem(),
                new CPicasaUploaderStyleItem()
            };
        }

        public static Type[] GetStyleType()
        {
            return Array.ConvertAll(GetAllStyleItems(), item => item.GetType());
        }

        public static bool CanRestore(Type styleType)
        {
            return styleType == typeof(CScaleStyleItem)
                || styleType == typeof(CMarginStyleItem)
                || styleType == typeof(COpacityStyleItem)
                || styleType == typeof(CRotateStyleItem)
                || styleType == typeof(CCompactStyleItem);
        }
    }
}
