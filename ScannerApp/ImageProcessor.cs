using System;
using System.Drawing;
using System.Drawing.Drawing2D; 
using System.Drawing.Imaging;

namespace ScannerApp
{
    public static class ImageProcessor
    {
        public static Image RotateImage(Image sourceImage)
        {
            if (sourceImage == null) return null;
            
            Bitmap newBitmap = new Bitmap(sourceImage.Width, sourceImage.Height, PixelFormat.Format32bppArgb);
            
            newBitmap.SetResolution(sourceImage.HorizontalResolution, sourceImage.VerticalResolution);
            
            using (Graphics g = Graphics.FromImage(newBitmap))
            {
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.DrawImage(sourceImage, 0, 0);
            }
            
            newBitmap.RotateFlip(RotateFlipType.Rotate90FlipNone);
            
            return newBitmap;
        }
        
        public static Image RescaleImage(Image image, int targetDpi)
        {
            if (image == null) return null;
            
            if (targetDpi == 150 && image.Height > 3000)
            {
                int newWidth = image.Width / 2;
                int newHeight = image.Height / 2;
                return ResizeBitmap(image, newWidth, newHeight, targetDpi);
            }
            
            if (targetDpi == 600 && image.Height < 5000)
            {
                int newWidth = image.Width * 2;
                int newHeight = image.Height * 2;
                return ResizeBitmap(image, newWidth, newHeight, targetDpi);
            }

            return new Bitmap(image); 
        }

        public static Image ResizeBitmap(Image image, int width, int height, float dpi)
        {
            Bitmap result = new Bitmap(width, height);
            result.SetResolution(dpi, dpi);

            using (Graphics g = Graphics.FromImage(result))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;

                g.DrawImage(image, 0, 0, width, height);
            }
            return result;
        }
        
        public static Image ConvertToGrayscale(Image sourceImage)
        {
            if (sourceImage == null) return null;
            Bitmap newBitmap = new Bitmap(sourceImage.Width, sourceImage.Height, PixelFormat.Format32bppArgb);
            
            newBitmap.SetResolution(sourceImage.HorizontalResolution, sourceImage.VerticalResolution);

            using (Graphics g = Graphics.FromImage(newBitmap))
            {
                ColorMatrix colorMatrix = new ColorMatrix(
                   new float[][] {
                      new float[] {.3f, .3f, .3f, 0, 0},
                      new float[] {.59f, .59f, .59f, 0, 0},
                      new float[] {.11f, .11f, .11f, 0, 0},
                      new float[] {0, 0, 0, 1, 0},
                      new float[] {0, 0, 0, 0, 1}
                   });
                ImageAttributes attributes = new ImageAttributes();
                attributes.SetColorMatrix(colorMatrix);
                g.DrawImage(sourceImage, new Rectangle(0, 0, sourceImage.Width, sourceImage.Height),
                   0, 0, sourceImage.Width, sourceImage.Height, GraphicsUnit.Pixel, attributes);
            }
            return newBitmap;
        }

        public static void SaveImage(Image image, string filePath, ImageFormat format)
        {
            if (image == null) return;
            using (Bitmap temp = new Bitmap(image)) 
            {
                temp.SetResolution(image.HorizontalResolution, image.VerticalResolution);
                temp.Save(filePath, format); 
            }
        }
    }
}