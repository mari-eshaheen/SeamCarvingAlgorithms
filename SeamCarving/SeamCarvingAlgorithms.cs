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
            int height = energyMatrix.GetLength(0);
            int width = energyMatrix.GetLength(1);

            double[,] costGrid = new double[height, width];
            int[,] parent = new int[height, width];

            // Base case: first row
            for (int x = 0; x < width; x++)
            {
                costGrid[0, x] = energyMatrix[0, x];
                parent[0, x] = -7;   // no parent (required by your spec)
            }

            // Fill the remaining rows
            for (int y = 1; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    // Check x - 1, then x, then x + 1
                    int bestX = (x > 0) ? x - 1 : x;

                    for (int prevX = bestX + 1; prevX <= x + 1 && prevX < width; prevX++)
                    {
                        if (costGrid[y - 1, prevX] < costGrid[y - 1, bestX])
                            bestX = prevX;
                    }

                    costGrid[y, x] = energyMatrix[y, x] + costGrid[y - 1, bestX];
                    parent[y, x] = bestX;
                }
            }

            // Smallest total in the last row
            int minX = 0;
            for (int x = 1; x < width; x++)
            {
                if (costGrid[height - 1, x] < costGrid[height - 1, minX])
                    minX = x;
            }

            // Backtrack
            int[] seam = new int[height];
            seam[height - 1] = minX;
            for (int y = height - 1; y > 0; y--)
                seam[y - 1] = parent[y, seam[y]];

            return seam;
        }

        // 3. Find minimum vertical seam using DAG Shortest Path (returns column index per row, length = Height)
        public static int[] FindVerticalSeam_DAG(double[,] energyMatrix)
        {
            int height = energyMatrix.GetLength(0);
            int width = energyMatrix.GetLength(1);

            double[,] distTo = new double[height, width];
            int[,] prevColMap = new int[height, width];

            // Initialize: row 0 costs its own energy, the rest are infinity
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    distTo[y, x] = (y == 0) ? energyMatrix[0, x] : double.PositiveInfinity;
                    if (y == 0)
                        prevColMap[y, x] = -7;   // no parent (required by your spec)
                }
            }

            // Rows in order are already a topological order
            for (int y = 0; y < height - 1; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    for (int nextX = x - 1; nextX <= x + 1; nextX++)
                    {
                        if (nextX < 0 || nextX >= width)
                            continue;

                        double newDist = distTo[y, x] + energyMatrix[y + 1, nextX];
                        if (newDist < distTo[y + 1, nextX])   // strict < keeps the leftmost parent
                        {
                            distTo[y + 1, nextX] = newDist;
                            prevColMap[y + 1, nextX] = x;
                        }
                    }
                }
            }

            // Find the cheapest end point in the last row
            int minX = 0;
            for (int x = 1; x < width; x++)
            {
                if (distTo[height - 1, x] < distTo[height - 1, minX])
                    minX = x;
            }

            // Trace back to the top
            int[] seam = new int[height];
            seam[height - 1] = minX;
            for (int y = height - 1; y > 0; y--)
                seam[y - 1] = prevColMap[y, seam[y]];

            return seam;
        }

        // 4. Find minimum horizontal seam using Dynamic Programming (returns row index per column, length = Width)
        public static int[] FindHorizontalSeam_DP(double[,] energyMatrix)
        {
            int height = energyMatrix.GetLength(0);
            int width = energyMatrix.GetLength(1);
            double[,] m = new double[height, width];
            int[,] parent = new int[height, width];

            // Base case: first column
            for (int y = 0; y < height; y++)
                m[y, 0] = energyMatrix[y, 0];

            // Fill column by column, left to right
            for (int x = 1; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    // Check y-1, y, y+1; strict '<' keeps the smallest row on ties
                    int best = Math.Max(0, y - 1);
                    int last = Math.Min(height - 1, y + 1);
                    for (int py = best + 1; py <= last; py++)
                        if (m[py, x - 1] < m[best, x - 1])
                            best = py;

                    m[y, x] = energyMatrix[y, x] + m[best, x - 1];
                    parent[y, x] = best;
                }
            }

            // Cheapest end point in the last column
            int minY = 0;
            for (int y = 1; y < height; y++)
                if (m[y, width - 1] < m[minY, width - 1])
                    minY = y;

            // Backtrack from right to left
            int[] seam = new int[width];
            seam[width - 1] = minY;
            for (int x = width - 1; x > 0; x--)
                seam[x - 1] = parent[seam[x], x];

            return seam;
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
