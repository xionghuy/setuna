using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace com.clearunit
{
    internal class DesCrypto
    {
        public static byte[] DesEncrypto(string target, byte[] key, byte[] iv)
        {
            return DesCrypto.Crypto(Encoding.Unicode.GetBytes(target), key, iv, DesCrypto.CryptoMode.Encrypt);
        }

        public static byte[] DesDecrypto(byte[] target, byte[] key, byte[] iv)
        {
            return DesCrypto.Crypto(target, key, iv, DesCrypto.CryptoMode.Decrypt);
        }

        private static byte[] Crypto(byte[] target, byte[] key, byte[] iv, DesCrypto.CryptoMode mode)
        {
            byte[] result;
            try
            {
                var tripleDESCryptoServiceProvider = new TripleDESCryptoServiceProvider();
                var memoryStream = new MemoryStream();
                ICryptoTransform transform;
                if (mode == DesCrypto.CryptoMode.Encrypt)
                {
                    transform = tripleDESCryptoServiceProvider.CreateEncryptor(key, iv);
                }
                else
                {
                    transform = tripleDESCryptoServiceProvider.CreateDecryptor(key, iv);
                }
                var cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
                cryptoStream.Write(target, 0, target.Length);
                cryptoStream.Close();
                result = memoryStream.ToArray();
                memoryStream.Close();
            }
            catch
            {
                var array = new byte[1];
                result = array;
            }
            return result;
        }

        public enum CryptoMode
        {
            Encrypt,
            Decrypt
        }
    }
}
