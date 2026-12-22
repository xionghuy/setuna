using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Momento.Main.Style
{
    public class CPasteStyle : CPreStyle
    {
        public CPasteStyle()
        {
            _styleid = -13;
            _stylename = "从剪贴板中粘贴截图";
        }

        public override void Apply(ref ScrapBase scrap)
        {
            Image image = null;
            if (Clipboard.ContainsImage())
            {
                image = Clipboard.GetImage();
            }
            else if (Clipboard.ContainsText())
            {
                var text = Clipboard.GetText();
                if (File.Exists(text))
                {
                    FileStream fileStream = null;
                    try
                    {
                        fileStream = new FileStream(text, FileMode.Open, FileAccess.Read);
                        image = (Bitmap)Image.FromStream(fileStream);
                        fileStream.Close();
                        fileStream = null;
                    }
                    catch
                    {
                    }
                    finally
                    {
                        if (fileStream != null)
                        {
                            fileStream.Close();
                        }
                    }
                }
            }
            if (image != null)
            {
                scrap.Manager.AddScrap(image, scrap.Left, scrap.Top, image.Width, image.Height);
            }
        }
    }
}
