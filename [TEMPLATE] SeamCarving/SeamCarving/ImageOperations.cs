using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace SeamCarving
{
    /// <summary>
    /// Utility class provided to handle image loading, creation, and rendering.
    /// DO NOT MODIFY THIS CLASS.
    /// </summary>
    public class ImageOperations
    {
        public static RGBPixel[,] OpenImage(string ImagePath)
        {
            using (Bitmap original_bm = new Bitmap(ImagePath))
            {
                int Height = original_bm.Height;
                int Width = original_bm.Width;
                RGBPixel[,] Buffer = new RGBPixel[Height, Width];

                BitmapData bmd = original_bm.LockBits(
                    new Rectangle(0, 0, Width, Height),
                    ImageLockMode.ReadOnly,
                    PixelFormat.Format24bppRgb);

                unsafe
                {
                    int stride = bmd.Stride;
                    byte* scan0 = (byte*)bmd.Scan0;

                    for (int y = 0; y < Height; y++)
                    {
                        byte* row = scan0 + (y * stride);
                        for (int x = 0; x < Width; x++)
                        {
                            int px = x * 3;
                            Buffer[y, x].blue = row[px];
                            Buffer[y, x].green = row[px + 1];
                            Buffer[y, x].red = row[px + 2];
                        }
                    }
                }
                original_bm.UnlockBits(bmd);
                return Buffer;
            }
        }

        public static int GetHeight(RGBPixel[,] ImageMatrix) => ImageMatrix.GetLength(0);
        public static int GetWidth(RGBPixel[,] ImageMatrix) => ImageMatrix.GetLength(1);

        public static Bitmap CreateBitmap(RGBPixel[,] ImageMatrix)
        {
            int Height = GetHeight(ImageMatrix);
            int Width = GetWidth(ImageMatrix);
            Bitmap ImageBMP = new Bitmap(Width, Height, PixelFormat.Format24bppRgb);

            BitmapData bmd = ImageBMP.LockBits(
                new Rectangle(0, 0, Width, Height),
                ImageLockMode.WriteOnly,
                PixelFormat.Format24bppRgb);

            unsafe
            {
                int stride = bmd.Stride;
                byte* scan0 = (byte*)bmd.Scan0;

                for (int y = 0; y < Height; y++)
                {
                    byte* row = scan0 + (y * stride);
                    for (int x = 0; x < Width; x++)
                    {
                        int px = x * 3;
                        row[px] = ImageMatrix[y, x].blue;
                        row[px + 1] = ImageMatrix[y, x].green;
                        row[px + 2] = ImageMatrix[y, x].red;
                    }
                }
            }
            ImageBMP.UnlockBits(bmd);
            return ImageBMP;
        }

        public static void DisplayImage(RGBPixel[,] ImageMatrix, PictureBox PicBox)
        {
            if (PicBox.Image != null)
            {
                PicBox.Image.Dispose();
            }
            PicBox.Image = CreateBitmap(ImageMatrix);
        }

        public static void SaveImage(RGBPixel[,] ImageMatrix, string ImagePath)
        {
            using (Bitmap bmp = CreateBitmap(ImageMatrix))
            {
                bmp.Save(ImagePath, ImageFormat.Bmp);
            }
        }

        public static RGBPixel[,] HighlightSeam(RGBPixel[,] image, int[] seam, bool isVertical, Color highlightColor)
        {
            int H = GetHeight(image);
            int W = GetWidth(image);
            RGBPixel[,] copy = (RGBPixel[,])image.Clone();

            if (isVertical)
            {
                for (int y = 0; y < H; y++)
                {
                    int x = seam[y];
                    if (x >= 0 && x < W)
                    {
                        copy[y, x] = new RGBPixel(highlightColor.R, highlightColor.G, highlightColor.B);
                    }
                }
            }
            else
            {
                for (int x = 0; x < W; x++)
                {
                    int y = seam[x];
                    if (y >= 0 && y < H)
                    {
                        copy[y, x] = new RGBPixel(highlightColor.R, highlightColor.G, highlightColor.B);
                    }
                }
            }
            return copy;
        }
    }
}
