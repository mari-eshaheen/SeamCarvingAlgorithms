using System;

namespace SeamCarving
{
    // Do not change the class name or any function signature.
    // You can add helper functions inside this class if needed.
    public class SeamCarvingAlgorithms
    {
        // 1. Calculate Dual-Gradient energy for each pixel in imageMatrix [Height, Width]
        public static double[,] CalculateEnergy(RGBPixel[,] imageMatrix)
        {
            int height = imageMatrix.GetLength(0);
            int width = imageMatrix.GetLength(1);
            double[,] energy = new double[height, width];

            for (int y = 0; y < height; y++)
            {
                int up = (y - 1 + height) % height;
                int down = (y + 1) % height;

                for (int x = 0; x < width; x++)
                {
                    int left = (x - 1 + width) % width;
                    int right = (x + 1) % width;

                    int rx = imageMatrix[y, right].red - imageMatrix[y, left].red;
                    int gx = imageMatrix[y, right].green - imageMatrix[y, left].green;
                    int bx = imageMatrix[y, right].blue - imageMatrix[y, left].blue;

                    int ry = imageMatrix[down, x].red - imageMatrix[up, x].red;
                    int gy = imageMatrix[down, x].green - imageMatrix[up, x].green;
                    int by = imageMatrix[down, x].blue - imageMatrix[up, x].blue;

                    int dx2 = rx * rx + gx * gx + bx * bx;
                    int dy2 = ry * ry + gy * gy + by * by;

                    energy[y, x] = Math.Sqrt(dx2 + dy2);
                }
            }
            return energy;
        }

        // 2. Find minimum vertical seam using Dynamic Programming (returns column index per row, length = Height)
        public static int[] FindVerticalSeam_DP(double[,] energyMatrix)
        {
            // Write your code here
            throw new NotImplementedException();
        }

        // 3. Find minimum vertical seam using DAG Shortest Path (returns column index per row, length = Height)
        public static int[] FindVerticalSeam_DAG(double[,] energyMatrix)
        {
            // Write your code here
            throw new NotImplementedException();
        }

        // 4. Find minimum horizontal seam using Dynamic Programming (returns row index per column, length = Width)
        public static int[] FindHorizontalSeam_DP(double[,] energyMatrix)
        {
            // Write your code here
            throw new NotImplementedException();
        }

        // 5. Remove vertical seam and return new image of size [Height, Width - 1]
        public static RGBPixel[,] RemoveVerticalSeam(RGBPixel[,] imageMatrix, int[] seam)
        {
            int height = imageMatrix.GetLength(0);
            int width = imageMatrix.GetLength(1);
            RGBPixel[,] result = new RGBPixel[height, width - 1];

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width - 1; x++)
                {
                    int source = (x < seam[y]) ? x : x + 1;
                    result[y, x] = imageMatrix[y, source];
                }
            }
            return result;
        }

        // 6. Remove horizontal seam and return new image of size [Height - 1, Width]
        public static RGBPixel[,] RemoveHorizontalSeam(RGBPixel[,] imageMatrix, int[] seam)
        {
            int height = imageMatrix.GetLength(0);
            int width = imageMatrix.GetLength(1);
            RGBPixel[,] result = new RGBPixel[height - 1, width];

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height - 1; y++)
                {
                    int source = (y < seam[x]) ? y : y + 1;
                    result[y, x] = imageMatrix[source, x];
                }
            }
            return result;
        }
    }
}
