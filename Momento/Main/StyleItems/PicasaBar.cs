using System;
using System.ComponentModel;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using System.Windows.Forms;
using com.clearunit;

namespace Momento.Main.StyleItems
{
    public partial class PicasaBar : BaseForm
    {
        public byte[] ID
        {
            private get => _id ?? new byte[0];
            set => _id = value;
        }

        public byte[] Pass
        {
            private get => _pass ?? new byte[0];
            set => _pass = value;
        }

        public string AlbumName
        {
            get => _albumname;
            set => _albumname = value;
        }

        public string AlbumComment
        {
            get => _albumcomment;
            set => _albumcomment = value;
        }

        public bool AlbumPublic
        {
            get => _albumaccess;
            set => _albumaccess = value;
        }

        public System.Drawing.Image SendImage
        {
            private get => _img;
            set => _img = (System.Drawing.Image)value.Clone();
        }

        private static byte[] Key
        {
            get
            {
                var array = new byte[16];
                var width = Momento.Resources.Image.Crypt.Width;
                var height = Momento.Resources.Image.Crypt.Height;
                array[0] = Momento.Resources.Image.Crypt.GetPixel(10, 8).R;
                array[1] = Momento.Resources.Image.Crypt.GetPixel(4, 9).G;
                array[2] = Momento.Resources.Image.Crypt.GetPixel(array[0] % width, array[1] % height).B;
                array[3] = Momento.Resources.Image.Crypt.GetPixel(array[1] % width, array[2] % height).R;
                array[4] = Momento.Resources.Image.Crypt.GetPixel(array[2] % width, array[3] % height).G;
                array[5] = Momento.Resources.Image.Crypt.GetPixel(array[3] % width, array[4] % height).G;
                array[6] = Momento.Resources.Image.Crypt.GetPixel(array[4] % width, array[5] % height).R;
                array[7] = Momento.Resources.Image.Crypt.GetPixel(array[5] % width, array[6] % height).B;
                array[8] = Momento.Resources.Image.Crypt.GetPixel(array[6] % width, array[7] % height).G;
                array[9] = Momento.Resources.Image.Crypt.GetPixel(array[7] % width, array[8] % height).R;
                array[10] = Momento.Resources.Image.Crypt.GetPixel(array[8] % width, array[9] % height).G;
                array[11] = Momento.Resources.Image.Crypt.GetPixel(array[9] % width, array[10] % height).B;
                array[12] = Momento.Resources.Image.Crypt.GetPixel(array[10] % width, array[11] % height).R;
                array[13] = Momento.Resources.Image.Crypt.GetPixel(array[11] % width, array[12] % height).G;
                array[14] = Momento.Resources.Image.Crypt.GetPixel(array[12] % width, array[13] % height).R;
                array[15] = Momento.Resources.Image.Crypt.GetPixel(array[13] % width, array[14] % height).G;
                return array;
            }
        }

        private static byte[] Iv
        {
            get
            {
                var array = new byte[8];
                var width = Momento.Resources.Image.Crypt.Width;
                var height = Momento.Resources.Image.Crypt.Height;
                array[0] = Momento.Resources.Image.Crypt.GetPixel(6, 3).R;
                array[1] = Momento.Resources.Image.Crypt.GetPixel(18, 2).G;
                array[2] = Momento.Resources.Image.Crypt.GetPixel(array[0] % width, array[1] % height).B;
                array[3] = Momento.Resources.Image.Crypt.GetPixel(array[1] % width, array[2] % height).R;
                array[4] = Momento.Resources.Image.Crypt.GetPixel(array[2] % width, array[3] % height).G;
                array[5] = Momento.Resources.Image.Crypt.GetPixel(array[3] % width, array[4] % height).G;
                array[6] = Momento.Resources.Image.Crypt.GetPixel(array[4] % width, array[5] % height).R;
                array[7] = Momento.Resources.Image.Crypt.GetPixel(array[5] % width, array[6] % height).B;
                return array;
            }
        }

        public static byte[] Encrypto(string strv)
        {
            return DesCrypto.DesEncrypto(strv, PicasaBar.Key, PicasaBar.Iv);
        }

        public static string Decrypto(byte[] cary)
        {
            var bytes = DesCrypto.DesDecrypto(cary, PicasaBar.Key, PicasaBar.Iv);
            return Encoding.Unicode.GetString(bytes);
        }

        public PicasaBar()
        {
            InitializeComponent();
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            var text = "";
            var picasaAccessor = new PicasaAccessor();
            try
            {
                backgroundWorker1.ReportProgress(5);
                text = Path.GetTempFileName();
                var imageCodecInfo = GetImageCodecInfo();
                var quality = System.Drawing.Imaging.Encoder.Quality;
                var encoderParameters = new EncoderParameters(1);
                var encoderParameter = new EncoderParameter(quality, 100L);
                encoderParameters.Param[0] = encoderParameter;
                SendImage.Save(text, imageCodecInfo, encoderParameters);
                backgroundWorker1.ReportProgress(10);
                if (!picasaAccessor.ClientLogin(_strID, _strPass))
                {
                    switch (picasaAccessor.LoginErrorCode)
                    {
                        case PicasaLoginError.BadAuthentication:
                        case PicasaLoginError.NotVerified:
                        case PicasaLoginError.CaptchaRequired:
                        case PicasaLoginError.AccountDeleted:
                        case PicasaLoginError.AccountDisabled:
                            _error = "无法登录。";
                            goto IL_119;
                        case PicasaLoginError.TermsNotAgreed:
                            _error = "不同意的条款和条件。";
                            goto IL_119;
                        case PicasaLoginError.ServiceDisabled:
                            _error = "Picasa服务当前无法使用。";
                            goto IL_119;
                        case PicasaLoginError.ServiceUnavailable:
                            _error = "Picasa服务未启动。";
                            goto IL_119;
                        case PicasaLoginError.ConnectionError:
                            _error = "无法连接。";
                            goto IL_119;
                    }
                    _error = "登录失败。";
                IL_119:
                    e.Cancel = true;
                }
                else
                {
                    backgroundWorker1.ReportProgress(20);
                    var text2 = picasaAccessor.ExistAlbum(AlbumName);
                    if (text2.Length == 0)
                    {
                        text2 = picasaAccessor.CreateAlbum(AlbumName, AlbumComment, AlbumPublic);
                    }
                    backgroundWorker1.ReportProgress(30);
                    if (text2.Length == 0)
                    {
                        _error = "无法创建相册。\n\n※要使用此功能，您需要同意使用Picasa服务协议。\n请登陆 https://picasaweb.google.com/ 详细确认。";
                        e.Cancel = true;
                    }
                    else
                    {
                        if (!picasaAccessor.UploadPhoto(AlbumName, text, backgroundWorker1, 30))
                        {
                            switch (picasaAccessor.UploadErrorCode)
                            {
                                case PicasaUploadError.BadRequest:
                                case PicasaUploadError.UnAuthorized:
                                case PicasaUploadError.Conflict:
                                    _error = "上传失败。";
                                    break;
                                case PicasaUploadError.Forbidden:
                                    _error = "访问被禁止。";
                                    break;
                                case PicasaUploadError.NotFound:
                                    _error = "无法找到所需的数据。";
                                    break;
                                case PicasaUploadError.InternalServerError:
                                    _error = "内部服务器错误。";
                                    break;
                                default:
                                    _error = "上传失败。";
                                    break;
                            }
                            e.Cancel = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _error = ex.Message;
                e.Cancel = true;
            }
            finally
            {
                if (text.Length > 0 && File.Exists(text))
                {
                    File.Delete(text);
                }
                SendImage.Dispose();
            }
        }

        private void backgroundWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            progressBar1.Value = e.ProgressPercentage;
        }

        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (e.Cancelled)
            {
                MessageBox.Show(this, _error, "上传到Picasa");
            }
            base.Close();
        }

        protected ImageCodecInfo GetImageCodecInfo()
        {
            var jpeg = ImageFormat.Jpeg;
            ImageCodecInfo imageCodecInfo = null;
            foreach (var imageCodecInfo2 in ImageCodecInfo.GetImageEncoders())
            {
                if (imageCodecInfo2.FormatID == jpeg.Guid)
                {
                    imageCodecInfo = imageCodecInfo2;
                    break;
                }
            }
            if (imageCodecInfo == null)
            {
                MessageBox.Show("因为没找到可以利用的编码器，不能保存图像。", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
            return imageCodecInfo;
        }

        private void PicasaBar_Shown(object sender, EventArgs e)
        {
            _strID = (_strPass = "");
            if (ID.Length > 0)
            {
                _strID = PicasaBar.Decrypto(ID);
            }
            if (Pass.Length > 0)
            {
                _strPass = PicasaBar.Decrypto(Pass);
            }
            if (_strID.Length == 0 || _strPass.Length == 0)
            {
                using (var loginInput = new LoginInput())
                {
                    loginInput.ID = _strID;
                    loginInput.Pass = _strPass;
                    loginInput.GroupTitle = "输入您的谷歌帐户";
                    loginInput.Text = "上传到Picasa";
                    loginInput.TopMost = true;
                    loginInput.StartPosition = FormStartPosition.CenterParent;
                    if (loginInput.ShowDialog() != DialogResult.OK)
                    {
                        base.Close();
                        return;
                    }
                    _strID = loginInput.ID;
                    _strPass = loginInput.Pass;
                }
            }
            if (SendImage != null)
            {
                backgroundWorker1.RunWorkerAsync();
                return;
            }
            base.Close();
        }

        private byte[] _id;

        private byte[] _pass;

        private string _albumname;

        private string _albumcomment;

        private bool _albumaccess;

        private System.Drawing.Image _img;

        private string _error = "";

        private string _strID;

        private string _strPass;
    }
}
