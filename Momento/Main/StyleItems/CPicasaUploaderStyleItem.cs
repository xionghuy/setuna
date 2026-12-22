using System.Drawing;
using System.Windows.Forms;

namespace Momento.Main.StyleItems
{
    using Momento.Properties;

    public class CPicasaUploaderStyleItem : CStyleItem
    {
        public string AlbumName
        {
            get => "Momento";
            set
            {
            }
        }

        public string AlbumComment
        {
            get => "用 Momento 上传的相册。";
            set
            {
            }
        }

        public bool IsPublic
        {
            get => false;
            set
            {
            }
        }

        public byte[] ID
        {
            get => _id ?? new byte[0];
            set => _id = value;
        }

        public byte[] Pass
        {
            get => _pass ?? new byte[0];
            set => _pass = value;
        }

        public byte Manage
        {
            get => _manage;
            set
            {
                if (value > 2)
                {
                    value = 2;
                }
                _manage = value;
            }
        }

        public override void Apply(ref ScrapBase scrap, Point clickpoint)
        {
            var scrapBase = scrap;
            var picasaBar = new PicasaBar
            {
                SendImage = scrapBase.Image,
                ID = ID,
                Pass = Pass,
                AlbumName = AlbumName,
                AlbumComment = AlbumComment,
                AlbumPublic = IsPublic,
                StartPosition = FormStartPosition.Manual,
                TopMost = true
            };
            picasaBar.Left = scrap.Left + scrap.Width / 2 - picasaBar.Width / 2;
            picasaBar.Top = scrap.Top + scrap.Height / 2 - picasaBar.Height / 2;
            picasaBar.Show();
        }

        public override string GetDisplayName()
        {
            return "上传到Picasa";
        }

        public override string GetDescription()
        {
            return "把参考图上传到Picasa网络相册。";
        }

        protected override ToolBoxForm GetToolBoxForm()
        {
            return new PicasaStyleItemPanel(this);
        }

        protected override void SetTunedStyleItem(CStyleItem newOwn)
        {
            var cpicasaUploaderStyleItem = (CPicasaUploaderStyleItem)newOwn;
            ID = cpicasaUploaderStyleItem.ID;
            Pass = cpicasaUploaderStyleItem.Pass;
            Manage = cpicasaUploaderStyleItem.Manage;
        }

        public override Bitmap GetIcon()
        {
            return Resources.Icon_Picasa;
        }

        private byte[] _id;

        private byte[] _pass;

        private byte _manage;
    }
}
