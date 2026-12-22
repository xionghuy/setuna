using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace Momento.Plugins
{
    public static class ResourceExtractor
    {
        internal static readonly string RuntimeDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Momento", "Runtime");
        private static readonly Lazy<IntPtr> WebPLibrary = new Lazy<IntPtr>(LoadWebP);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr LoadLibrary(string fileName);

        public static void ExtractWebP()
        {
            // WebPWrapper 使用 DLL 文件名调用本机函数，首次使用时按绝对路径加载一次。
            _ = WebPLibrary.Value;
        }

        private static IntPtr LoadWebP()
        {
            var name = Environment.Is64BitProcess ? "libwebp_x64.dll" : "libwebp_x86.dll";
            var path = Path.Combine(RuntimeDirectory, "WebP", name);
            ExtractResourceToFile("Momento.Plugins." + name, path);
            var handle = LoadLibrary(path);
            if (handle == IntPtr.Zero)
            {
                throw new Win32Exception(Marshal.GetLastWin32Error());
            }
            return handle;
        }

        public static void ExtractResourceToFile(string resourceName, string filename)
        {
            using (var resource = typeof(ResourceExtractor).Assembly.GetManifestResourceStream(resourceName))
            {
                if (resource == null)
                {
                    throw new InvalidOperationException("缺少内置组件 " + resourceName + "，请重新获取 Momento.exe。");
                }
                if (Matches(resource, filename))
                {
                    return;
                }

                // 写完再替换，防止中断或另一个进程读到只写了一部分的引擎或模型。
                Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(filename)));
                var temporary = filename + "." + Guid.NewGuid().ToString("N") + ".tmp";
                try
                {
                    using (var output = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                    {
                        resource.Position = 0;
                        resource.CopyTo(output);
                    }
                    if (File.Exists(filename))
                    {
                        File.Replace(temporary, filename, null);
                    }
                    else
                    {
                        File.Move(temporary, filename);
                    }
                }
                catch (IOException) when (Matches(resource, filename))
                {
                    // 另一份 Momento 已完成相同的释放。
                }
                finally
                {
                    File.Delete(temporary);
                }
            }
        }

        private static bool Matches(Stream resource, string path)
        {
            if (!File.Exists(path) || new FileInfo(path).Length != resource.Length)
            {
                return false;
            }
            using (var sha = new SHA256CryptoServiceProvider())
            using (var cached = File.OpenRead(path))
            {
                resource.Position = 0;
                return sha.ComputeHash(resource).SequenceEqual(sha.ComputeHash(cached));
            }
        }
    }
}
