using Emgu.CV;
using Emgu.CV.Structure;

namespace Algorithms.Tools
{
    public class Tools
    {
        #region Copy
        public static Image<Gray, byte> Copy(Image<Gray, byte> inputImage)
        {
            Image<Gray, byte> result = inputImage.Clone();
            return result;
        }

        public static Image<Bgr, byte> Copy(Image<Bgr, byte> inputImage)
        {
            Image<Bgr, byte> result = inputImage.Clone();
            return result;
        }
        #endregion

        #region Invert
        public static Image<Gray, byte> Invert(Image<Gray, byte> inputImage)
        {
            Image<Gray, byte> result = new Image<Gray, byte>(inputImage.Size);

            for (int y = 0; y < inputImage.Height; ++y)
            {
                for (int x = 0; x < inputImage.Width; ++x)
                {
                    result.Data[y, x, 0] = (byte)(255 - inputImage.Data[y, x, 0]);
                }
            }
            return result;
        }

        public static Image<Bgr, byte> Invert(Image<Bgr, byte> inputImage)
        {
            Image<Bgr, byte> result = new Image<Bgr, byte>(inputImage.Size);

            for (int y = 0; y < inputImage.Height; ++y)
            {
                for (int x = 0; x < inputImage.Width; ++x)
                {
                    result.Data[y, x, 0] = (byte)(255 - inputImage.Data[y, x, 0]);
                    result.Data[y, x, 1] = (byte)(255 - inputImage.Data[y, x, 1]);
                    result.Data[y, x, 2] = (byte)(255 - inputImage.Data[y, x, 2]);
                }
            }
            return result;
        }
        #endregion

        #region Binary
        public static Image<Gray, byte> BinaryIm(Image<Gray, byte> inputImage, byte T)
        {
            Image<Gray, byte> result = new Image<Gray, byte>(inputImage.Size);

            for (int y = 0; y < inputImage.Height; ++y)
            {
                for (int x = 0; x < inputImage.Width; ++x)
                {
                    if (inputImage.Data[y,x,0] > T)
                        result.Data[y, x, 0] = 255;
                    else
                        result.Data[y, x, 0] = 0;
                }
            }
            return result;
        }
        #endregion

        #region Mirror
        public static Image<Gray, byte> MirrorIm(Image<Gray, byte> inputImage)
        {
            Image<Gray, byte> result = new Image<Gray, byte>(inputImage.Size);

            for (int y = 0; y < inputImage.Height; ++y)
            {
                for (int x = 0; x < inputImage.Width; ++x)
                {
                    int newX = inputImage.Width - x - 1;
                    result.Data[y, x, 0] = (byte)(inputImage.Data[y, newX, 0]);
                }
            }
            return result;
        }

        public static Image<Bgr, byte> MirrorIm(Image<Bgr, byte> inputImage)
        {
            Image<Bgr, byte> result = new Image<Bgr, byte>(inputImage.Size);

            for (int y = 0; y < inputImage.Height; ++y)
            {
                for (int x = 0; x < inputImage.Width; ++x)
                {
                    int newX = inputImage.Width - x - 1;
                    result.Data[y, x, 0] = (byte)(inputImage.Data[y, newX, 0]);
                    result.Data[y, x, 1] = (byte)(inputImage.Data[y, newX, 1]);
                    result.Data[y, x, 2] = (byte)(inputImage.Data[y, newX, 2]);

            
                }
            }
            return result;
        }
        #endregion


        #region Rotate ClockWise
        public static Image<Gray, byte> ClockWiseIm(Image<Gray, byte> inputImage)
        {
            System.Drawing.Size newSize = new System.Drawing.Size(inputImage.Height, inputImage.Width);
            Image<Gray, byte> result = new Image<Gray, byte>(newSize);

            for (int y = 0; y < inputImage.Height; ++y)
            {
                for (int x = 0; x < inputImage.Width; ++x)
                {
                    int newX = inputImage.Height - 1 - y;
                    int newY = x;
                    result.Data[newY, newX, 0] = inputImage.Data[y, x, 0];
                }
            }
            return result;
        }

        public static Image<Bgr, byte> ClockWiseIm(Image<Bgr, byte> inputImage)
        {
            System.Drawing.Size newSize = new System.Drawing.Size(inputImage.Height, inputImage.Width);
            Image<Bgr, byte> result = new Image<Bgr, byte>(newSize);

            for (int y = 0; y < inputImage.Height; ++y)
            {
                for (int x = 0; x < inputImage.Width; ++x)
                {
                    int newY = x;
                    int newX = inputImage.Height - 1 - y;

                    result.Data[newY, newX, 0] = inputImage.Data[y, x, 0];
                    result.Data[newY, newX, 1] = inputImage.Data[y, x, 1];
                    result.Data[newY, newX, 2] = inputImage.Data[y, x, 2];
                }
            }
            return result;
        }
        #endregion

        #region Rotate AntiClockWise
        public static Image<Gray, byte> AntiClockWiseIm(Image<Gray, byte> inputImage)
        {
            System.Drawing.Size newSize = new System.Drawing.Size(inputImage.Height, inputImage.Width);
            Image<Gray, byte> result = new Image<Gray, byte>(newSize);

            for (int y = 0; y < inputImage.Height; ++y)
            {
                for (int x = 0; x < inputImage.Width; ++x)
                {
                    int newX = y;
                    int newY = inputImage.Width - 1 - x;
                    result.Data[newY, newX, 0] = inputImage.Data[y, x, 0];
                }
            }
            return result;
        }

        public static Image<Bgr, byte> AntiClockWiseIm(Image<Bgr, byte> inputImage)
        {
            System.Drawing.Size newSize = new System.Drawing.Size(inputImage.Height, inputImage.Width);
            Image<Bgr, byte> result = new Image<Bgr, byte>(newSize);

            for (int y = 0; y < inputImage.Height; ++y)
            {
                for (int x = 0; x < inputImage.Width; ++x)
                {
                    int newX = y;
                    int newY = inputImage.Width - 1 - x;

                    result.Data[newY, newX, 0] = inputImage.Data[y, x, 0];
                    result.Data[newY, newX, 1] = inputImage.Data[y, x, 1];
                    result.Data[newY, newX, 2] = inputImage.Data[y, x, 2];
                }
            }
            return result;
        }
        #endregion

        #region Crop
        public static Image<Gray, byte> CropIm(Image<Gray, byte> inputImage, int x, int y, int width, int height)
        {
            inputImage.ROI = new System.Drawing.Rectangle(x, y, width, height);
            Image<Gray, byte> result = inputImage.Copy();
            inputImage.ROI = System.Drawing.Rectangle.Empty;

            return result;
        }

        public static Image<Bgr, byte> CropIm(Image<Bgr, byte> inputImage, int x, int y, int width, int height)
        {
            inputImage.ROI = new System.Drawing.Rectangle(x, y, width, height);
            Image<Bgr, byte> result = inputImage.Copy();
            inputImage.ROI = System.Drawing.Rectangle.Empty;

            return result;
        }
        #endregion

        #region Convert color image to grayscale image
        public static Image<Gray, byte> Convert(Image<Bgr, byte> inputImage)
        {
            Image<Gray, byte> result = inputImage.Convert<Gray, byte>();
            return result;
        }
        #endregion
    }
}