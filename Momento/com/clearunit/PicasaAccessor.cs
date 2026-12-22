using System;
using System.Collections;
using System.ComponentModel;
using System.IO;
using System.Net;
using System.Text;
using System.Xml;

namespace com.clearunit
{
    internal class PicasaAccessor
    {
        public PicasaAccessor()
        {
            Auth = "";
            LoginErrorCode = PicasaLoginError.None;
        }

        private string LoginUrl => "https://www.google.com/accounts/ClientLogin";

        private string Url => "https://picasaweb.google.com/data/feed/api/user/" + ID;

        private string AlbumFeedUrl => "https://picasaweb.google.com/data/feed/api/user/" + ID + "?kind=album";

        private string UploadUrl => "https://picasaweb.google.com/data/feed/api/user/" + ID + "/album/";

        public bool ClientLogin(string id, string pass)
        {
            ID = id;
            Auth = "";
            LoginErrorCode = PicasaLoginError.None;
            UploadErrorCode = PicasaUploadError.None;
            var result = false;
            var utf = Encoding.UTF8;
            var text = "";
            var hashtable = new Hashtable
            {
                ["accountType"] = "GOOGLE",
                ["Email"] = id,
                ["Passwd"] = pass,
                ["service"] = "lh2",
                ["source"] = "Clearup-PicasaAccessor-1.00"
            };
            foreach (var obj in hashtable.Keys)
            {
                var text2 = (string)obj;
                text += string.Format("{0}={1}&", text2, hashtable[text2]);
            }
            var bytes = Encoding.ASCII.GetBytes(text);
            var httpWebRequest = (HttpWebRequest)WebRequest.Create(LoginUrl);
            httpWebRequest.Method = "POST";
            httpWebRequest.ContentType = "application/x-www-form-urlencoded";
            httpWebRequest.ContentLength = bytes.Length;
            var requestStream = httpWebRequest.GetRequestStream();
            requestStream.Write(bytes, 0, bytes.Length);
            requestStream.Close();
            HttpWebResponse httpWebResponse;
            try
            {
                httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
            }
            catch (WebException ex)
            {
                httpWebResponse = (HttpWebResponse)ex.Response;
                Console.WriteLine(ex.ToString());
            }
            var responseStream = httpWebResponse.GetResponseStream();
            var streamReader = new StreamReader(responseStream, utf);
            var text3 = streamReader.ReadToEnd();
            streamReader.Close();
            responseStream.Close();
            if (httpWebResponse.StatusCode == HttpStatusCode.OK)
            {
                var array = text3.Split(new string[]
                {
                    "\n"
                }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var text4 in array)
                {
                    var array3 = text4.Split(new char[]
                    {
                        '='
                    });
                    if (array3.Length >= 2 && array3[0] == "Auth")
                    {
                        Auth = array3[1];
                        result = true;
                    }
                }
            }
            else if (httpWebResponse.StatusCode == HttpStatusCode.Forbidden)
            {
                var array4 = text3.Split(new string[]
                {
                    "\n"
                }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var text5 in array4)
                {
                    var array6 = text5.Split(new char[]
                    {
                        '='
                    });
                    if (array6.Length > 2 && array6[0] == "Error")
                    {
                        if (array6[1] == "BadAuthentication")
                        {
                            LoginErrorCode = PicasaLoginError.BadAuthentication;
                        }
                        else if (array6[1] == "NotVerified")
                        {
                            LoginErrorCode = PicasaLoginError.NotVerified;
                        }
                        else if (array6[1] == "TermsNotAgreed")
                        {
                            LoginErrorCode = PicasaLoginError.TermsNotAgreed;
                        }
                        else if (array6[1] == "CaptchaRequired")
                        {
                            LoginErrorCode = PicasaLoginError.CaptchaRequired;
                        }
                        else if (array6[1] == "AccountDeleted")
                        {
                            LoginErrorCode = PicasaLoginError.AccountDeleted;
                        }
                        else if (array6[1] == "AccountDisabled")
                        {
                            LoginErrorCode = PicasaLoginError.AccountDisabled;
                        }
                        else if (array6[1] == "ServiceDisabled")
                        {
                            LoginErrorCode = PicasaLoginError.ServiceDisabled;
                        }
                        else if (array6[1] == "ServiceUnavailable")
                        {
                            LoginErrorCode = PicasaLoginError.ServiceUnavailable;
                        }
                        else
                        {
                            LoginErrorCode = PicasaLoginError.Unknown;
                        }
                    }
                }
            }
            else
            {
                LoginErrorCode = PicasaLoginError.ConnectionError;
            }
            return result;
        }

        public string CreateAlbum(string title, string description, bool isPublic)
        {
            if (Auth.Length == 0)
            {
                throw new Exception("您还没有登录Picasa服务。");
            }
            var xmlDocument = new XmlDocument();
            var xmlElement = xmlDocument.CreateElement("entry");
            xmlElement.Attributes.Append(xmlDocument.CreateAttribute("xmlns")).Value = "http://www.w3.org/2005/Atom";
            xmlElement.Attributes.Append(xmlDocument.CreateAttribute("xmlns:gphoto")).Value = "http://schemas.google.com/photos/2007";
            xmlDocument.AppendChild(xmlElement);
            var xmlElement2 = xmlDocument.CreateElement("title");
            xmlElement2.Attributes.Append(xmlDocument.CreateAttribute("type")).Value = "text";
            xmlElement2.InnerText = title;
            xmlElement.AppendChild(xmlElement2);
            var xmlElement3 = xmlDocument.CreateElement("summary");
            xmlElement3.Attributes.Append(xmlDocument.CreateAttribute("type")).Value = "text";
            xmlElement3.InnerText = description;
            xmlElement.AppendChild(xmlElement3);
            xmlElement.AppendChild(xmlDocument.CreateElement("gphoto-xmlc-access")).InnerText = (isPublic ? "public" : "private");
            xmlElement.AppendChild(xmlDocument.CreateElement("gphoto-xmlc-commentingEnabled")).InnerText = "false";
            var xmlElement4 = xmlDocument.CreateElement("category");
            xmlElement4.Attributes.Append(xmlDocument.CreateAttribute("scheme")).Value = "http://schemas.google.com/g/2005#kind";
            xmlElement4.Attributes.Append(xmlDocument.CreateAttribute("term")).Value = "http://schemas.google.com/photos/2007#album";
            xmlElement.AppendChild(xmlElement4);
            return CreateAlbum(xmlDocument);
        }

        private string CreateAlbum(XmlDocument document)
        {
            var result = "";
            var utf = Encoding.UTF8;
            new Hashtable();
            var s = document.InnerXml.Replace("-xmlc-", ":");
            var bytes = Encoding.UTF8.GetBytes(s);
            var httpWebRequest = (HttpWebRequest)WebRequest.Create(Url);
            httpWebRequest.Method = "POST";
            httpWebRequest.ContentType = "application/atom+xml";
            httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "GoogleLogin auth=" + Auth);
            httpWebRequest.ContentLength = bytes.Length;
            var requestStream = httpWebRequest.GetRequestStream();
            requestStream.Write(bytes, 0, bytes.Length);
            requestStream.Close();
            HttpWebResponse httpWebResponse;
            try
            {
                httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
            }
            catch (WebException ex)
            {
                httpWebResponse = (HttpWebResponse)ex.Response;
                Console.WriteLine(ex.ToString());
            }
            var responseStream = httpWebResponse.GetResponseStream();
            var streamReader = new StreamReader(responseStream, utf);
            var xml = streamReader.ReadToEnd();
            streamReader.Close();
            responseStream.Close();
            if (httpWebResponse.StatusCode == HttpStatusCode.Created)
            {
                var xmlDocument = new XmlDocument();
                xmlDocument.LoadXml(xml);
                result = xmlDocument["entry"]["gphoto:id"].InnerText;
            }
            return result;
        }

        public string ExistAlbum(string albumname)
        {
            if (Auth.Length == 0)
            {
                throw new Exception("您还没有登录Picasa服务。");
            }
            var utf = Encoding.UTF8;
            var httpWebRequest = (HttpWebRequest)WebRequest.Create(AlbumFeedUrl);
            httpWebRequest.Method = "GET";
            httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "GoogleLogin auth=" + Auth);
            HttpWebResponse httpWebResponse;
            try
            {
                httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
            }
            catch (WebException ex)
            {
                httpWebResponse = (HttpWebResponse)ex.Response;
                Console.WriteLine(ex.ToString());
            }
            var responseStream = httpWebResponse.GetResponseStream();
            var streamReader = new StreamReader(responseStream, utf);
            var xml = streamReader.ReadToEnd();
            streamReader.Close();
            responseStream.Close();
            if (httpWebResponse.StatusCode == HttpStatusCode.OK)
            {
                var xmlDocument = new XmlDocument();
                xmlDocument.LoadXml(xml);
                var elementsByTagName = xmlDocument["feed"].GetElementsByTagName("entry");
                foreach (var obj in elementsByTagName)
                {
                    var xmlElement = (XmlElement)obj;
                    if (xmlElement["title"].InnerText == albumname)
                    {
                        return xmlElement["gphoto:id"].InnerText;
                    }
                }
            }
            return "";
        }

        public bool UploadPhoto(string album, string imgfile, BackgroundWorker bgw, int progress)
        {
            var result = false;
            var utf = Encoding.UTF8;
            var s = "";
            Encoding.ASCII.GetBytes(s);
            var httpWebRequest = (HttpWebRequest)WebRequest.Create(UploadUrl + album);
            httpWebRequest.Method = "POST";
            httpWebRequest.ContentType = "image/jpg";
            httpWebRequest.Headers.Add("Slug: " + Path.GetFileName(imgfile));
            httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "GoogleLogin auth=" + Auth);
            var fileStream = new FileStream(imgfile, FileMode.Open, FileAccess.Read);
            httpWebRequest.ContentLength = fileStream.Length;
            var requestStream = httpWebRequest.GetRequestStream();
            var array = new byte[4096];
            var num = 100 - progress;
            var num2 = 0;
            for (; ; )
            {
                var num3 = fileStream.Read(array, 0, array.Length);
                if (num3 == 0)
                {
                    break;
                }
                requestStream.Write(array, 0, num3);
                num2 += (int)(num3 / (float)httpWebRequest.ContentLength * num);
                bgw.ReportProgress(num2);
            }
            fileStream.Close();
            requestStream.Close();
            bgw.ReportProgress(100);
            HttpWebResponse httpWebResponse;
            try
            {
                httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
            }
            catch (WebException ex)
            {
                httpWebResponse = (HttpWebResponse)ex.Response;
                Console.WriteLine(ex.ToString());
            }
            var responseStream = httpWebResponse.GetResponseStream();
            var streamReader = new StreamReader(responseStream, utf);
            streamReader.ReadToEnd();
            streamReader.Close();
            responseStream.Close();
            if (httpWebResponse.StatusCode == HttpStatusCode.Created || httpWebResponse.StatusCode == HttpStatusCode.OK)
            {
                result = true;
            }
            else
            {
                var statusCode = httpWebResponse.StatusCode;
                switch (statusCode)
                {
                    case HttpStatusCode.BadRequest:
                        UploadErrorCode = PicasaUploadError.BadRequest;
                        return result;
                    case HttpStatusCode.Unauthorized:
                        UploadErrorCode = PicasaUploadError.UnAuthorized;
                        return result;
                    case HttpStatusCode.PaymentRequired:
                        break;
                    case HttpStatusCode.Forbidden:
                        UploadErrorCode = PicasaUploadError.Forbidden;
                        return result;
                    case HttpStatusCode.NotFound:
                        UploadErrorCode = PicasaUploadError.NotFound;
                        return result;
                    default:
                        if (statusCode == HttpStatusCode.Conflict)
                        {
                            UploadErrorCode = PicasaUploadError.Conflict;
                            return result;
                        }
                        if (statusCode == HttpStatusCode.InternalServerError)
                        {
                            UploadErrorCode = PicasaUploadError.InternalServerError;
                            return result;
                        }
                        break;
                }
                UploadErrorCode = PicasaUploadError.Unknown;
            }
            return result;
        }

        public PicasaLoginError LoginErrorCode;

        public PicasaUploadError UploadErrorCode;

        private string Auth;

        private string ID;
    }
}
