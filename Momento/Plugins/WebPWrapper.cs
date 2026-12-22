// Wrapper for WebP format in C#. (MIT) Jose M. Piñeiro
// https://github.com/JosePineiro/WebP-wrapper
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

namespace WebPWrapper
{
    internal static class WebP
    {
        private const int DecoderAbiVersion = 0x0208;

        // libwebp 会写入完整结构，末尾还有 5 个预留的 uint32_t。
        [StructLayout(LayoutKind.Sequential, Size = 40)]
        private struct WebPBitstreamFeatures
        {
            public int Width;
            public int Height;
            public int HasAlpha;
            public int HasAnimation;
            public int Format;
        }

        public static Bitmap Decode(byte[] rawWebP)
        {
            if (rawWebP == null)
            {
                throw new ArgumentNullException(nameof(rawWebP));
            }

            Momento.Plugins.ResourceExtractor.ExtractWebP();
            var size = new UIntPtr((uint)rawWebP.Length);
            WebPBitstreamFeatures features;
            var status = Environment.Is64BitProcess
                ? GetFeatures64(rawWebP, size, out features, DecoderAbiVersion)
                : GetFeatures32(rawWebP, size, out features, DecoderAbiVersion);
            if (status != 0 || features.Width <= 0 || features.Height <= 0)
            {
                throw new InvalidDataException($"无法读取 WebP 图像信息（状态码 {status}）。");
            }

            bool alpha = features.HasAlpha != 0;
            var format = alpha ? PixelFormat.Format32bppArgb : PixelFormat.Format24bppRgb;
            // GDI+ 每行按 4 字节对齐，在申请位图之前检查解码缓冲区大小。
            long stride = ((long)features.Width * (alpha ? 4 : 3) + 3) & ~3L;
            if (stride > int.MaxValue / features.Height)
            {
                throw new InvalidDataException("WebP 图像尺寸过大。");
            }

            var bitmap = new Bitmap(features.Width, features.Height, format);
            try
            {
                var bounds = new Rectangle(Point.Empty, bitmap.Size);
                var pixels = bitmap.LockBits(bounds, ImageLockMode.WriteOnly, format);
                try
                {
                    var capacity = new UIntPtr(checked((uint)(pixels.Stride * pixels.Height)));
                    IntPtr result;
                    if (alpha)
                    {
                        result = Environment.Is64BitProcess
                            ? DecodeBgra64(rawWebP, size, pixels.Scan0, capacity, pixels.Stride)
                            : DecodeBgra32(rawWebP, size, pixels.Scan0, capacity, pixels.Stride);
                    }
                    else
                    {
                        result = Environment.Is64BitProcess
                            ? DecodeBgr64(rawWebP, size, pixels.Scan0, capacity, pixels.Stride)
                            : DecodeBgr32(rawWebP, size, pixels.Scan0, capacity, pixels.Stride);
                    }

                    if (result == IntPtr.Zero)
                    {
                        throw new InvalidDataException("无法解码 WebP 图像。");
                    }
                }
                finally
                {
                    bitmap.UnlockBits(pixels);
                }

                return bitmap;
            }
            catch
            {
                bitmap.Dispose();
                throw;
            }
        }

        [DllImport("libwebp_x86.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "WebPGetFeaturesInternal")]
        private static extern int GetFeatures32([In] byte[] data, UIntPtr size, out WebPBitstreamFeatures features, int version);

        [DllImport("libwebp_x64.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "WebPGetFeaturesInternal")]
        private static extern int GetFeatures64([In] byte[] data, UIntPtr size, out WebPBitstreamFeatures features, int version);

        [DllImport("libwebp_x86.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "WebPDecodeBGRInto")]
        private static extern IntPtr DecodeBgr32([In] byte[] data, UIntPtr size, IntPtr output, UIntPtr capacity, int stride);

        [DllImport("libwebp_x64.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "WebPDecodeBGRInto")]
        private static extern IntPtr DecodeBgr64([In] byte[] data, UIntPtr size, IntPtr output, UIntPtr capacity, int stride);

        [DllImport("libwebp_x86.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "WebPDecodeBGRAInto")]
        private static extern IntPtr DecodeBgra32([In] byte[] data, UIntPtr size, IntPtr output, UIntPtr capacity, int stride);

        [DllImport("libwebp_x64.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "WebPDecodeBGRAInto")]
        private static extern IntPtr DecodeBgra64([In] byte[] data, UIntPtr size, IntPtr output, UIntPtr capacity, int stride);
    }
}
