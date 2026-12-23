using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using iLand.Native;

namespace iLand.Helpers;

/// <summary>Menyalin sebagian layar menjadi gambar (lewat GDI, API resmi Windows).</summary>
public static class ScreenGrabber
{
    /// <summary>Ambil area layar berukuran piksel fisik. Mengembalikan null jika gagal.</summary>
    public static BitmapSource? Grab(Rect pixelBounds)
    {
        int x = (int)Math.Round(pixelBounds.X);
        int y = (int)Math.Round(pixelBounds.Y);
        int width = (int)Math.Round(pixelBounds.Width);
        int height = (int)Math.Round(pixelBounds.Height);

        if (width <= 0 || height <= 0)
        {
            return null;
        }

        IntPtr screenDc = NativeMethods.GetDC(IntPtr.Zero);
        if (screenDc == IntPtr.Zero)
        {
            return null;
        }

        IntPtr memoryDc = IntPtr.Zero;
        IntPtr bitmap = IntPtr.Zero;
        IntPtr previousBitmap = IntPtr.Zero;

        // Piksel ditulis langsung ke memori WriteableBitmap (satu salinan saja), tanpa array perantara seukuran layar.
        WriteableBitmap? result = null;

        try
        {
            memoryDc = NativeMethods.CreateCompatibleDC(screenDc);
            bitmap = NativeMethods.CreateCompatibleBitmap(screenDc, width, height);
            if (memoryDc == IntPtr.Zero || bitmap == IntPtr.Zero)
            {
                return null;
            }

            previousBitmap = NativeMethods.SelectObject(memoryDc, bitmap);

            // CAPTUREBLT ikut menyertakan window "layered" (misalnya overlay aplikasi lain).
            bool copied = NativeMethods.BitBlt(
                memoryDc, 0, 0, width, height, screenDc, x, y,
                NativeMethods.SRCCOPY | NativeMethods.CAPTUREBLT);
            if (!copied)
            {
                return null;
            }

            var header = new NativeMethods.BitmapInfoHeader
            {
                biSize = (uint)Marshal.SizeOf<NativeMethods.BitmapInfoHeader>(),
                biWidth = width,
                biHeight = -height, // negatif = baris dari atas ke bawah
                biPlanes = 1,
                biBitCount = 32,
                biCompression = 0
            };

            // Bgr32: byte alpha dari GDI selalu 0, jadi diabaikan (kalau tidak, gambar jadi transparan).
            result = new WriteableBitmap(width, height, 96, 96, PixelFormats.Bgr32, null);
            result.Lock();
            int lines;
            try
            {
                lines = NativeMethods.GetDIBitsToBuffer(
                    memoryDc, bitmap, 0, (uint)height, result.BackBuffer, ref header, NativeMethods.DIB_RGB_COLORS);
                if (lines == height)
                {
                    result.AddDirtyRect(new Int32Rect(0, 0, width, height));
                }
            }
            finally
            {
                result.Unlock();
            }

            if (lines != height)
            {
                return null;
            }
        }
        finally
        {
            // Semua objek GDI harus dilepas, kalau tidak aplikasi akan kehabisan handle.
            if (previousBitmap != IntPtr.Zero)
            {
                NativeMethods.SelectObject(memoryDc, previousBitmap);
            }
            if (bitmap != IntPtr.Zero)
            {
                NativeMethods.DeleteObject(bitmap);
            }
            if (memoryDc != IntPtr.Zero)
            {
                NativeMethods.DeleteDC(memoryDc);
            }
            NativeMethods.ReleaseDC(IntPtr.Zero, screenDc);
        }

        if (result is null)
        {
            return null;
        }

        result.Freeze(); // bitmap beku aman dipakai antar thread
        return result;
    }
}
