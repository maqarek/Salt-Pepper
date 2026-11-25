using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

namespace Salt_Pepper.Services
{
    internal static class ImageHelper
    {
        public static Bitmap LoadAs24bppRgb(string filePath)
        {
            using Bitmap tempBmp = new Bitmap(filePath);
            Bitmap converted = new Bitmap(tempBmp.Width, tempBmp.Height, PixelFormat.Format24bppRgb);

            using (Graphics g = Graphics.FromImage(converted))
            {
                g.DrawImage(tempBmp, 0, 0, tempBmp.Width, tempBmp.Height);
            }

            return converted;
        }

        public static byte[] BitmapToByteArray(Bitmap bmp, out int strideOut)
        {
            Rectangle rect = new Rectangle(0, 0, bmp.Width, bmp.Height);
            BitmapData bmpData = bmp.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);

            try
            {
                strideOut = bmpData.Stride;
                int totalBytes = strideOut * bmp.Height;
                byte[] buffer = new byte[totalBytes];
                Marshal.Copy(bmpData.Scan0, buffer, 0, totalBytes);
                return buffer;
            }
            finally
            {
                bmp.UnlockBits(bmpData);
            }
        }

        public static Bitmap ByteArrayToBitmap(byte[] buffer, int width, int height, int stride)
        {
            Bitmap bmp = new Bitmap(width, height, PixelFormat.Format24bppRgb);
            Rectangle rect = new Rectangle(0, 0, width, height);
            BitmapData bmpData = bmp.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

            try
            {
                Marshal.Copy(buffer, 0, bmpData.Scan0, Math.Min(buffer.Length, bmpData.Stride * height));
                return bmp;
            }
            finally
            {
                bmp.UnlockBits(bmpData);
            }
        }

        public static void SaveBitmap(Bitmap bmp, string filePath)
        {
            string ext = Path.GetExtension(filePath).ToLowerInvariant();
            ImageFormat format = ext switch
            {
                ".bmp" => ImageFormat.Bmp,
                ".jpg" or ".jpeg" => ImageFormat.Jpeg,
                _ => ImageFormat.Png
            };

            bmp.Save(filePath, format);
        }

        public static byte[] CreateSyntheticBuffer(int width, int height, out int stride)
        {
            stride = ((width * 3) + 3) & ~3;
            byte[] buffer = new byte[stride * height];

            for (int y = 0; y < height; y++)
            {
                int rowOffset = y * stride;
                byte gVal = (byte)(y * 255 / Math.Max(1, height - 1));

                for (int x = 0; x < width; x++)
                {
                    int idx = rowOffset + (x * 3);
                    byte rVal = (byte)(x * 255 / Math.Max(1, width - 1));
                    byte bVal = (byte)(((x / 32) ^ (y / 32)) % 2 == 0 ? 180 : 60);

                    buffer[idx] = bVal;
                    buffer[idx + 1] = gVal;
                    buffer[idx + 2] = rVal;
                }
            }

            return buffer;
        }
    }
}
