using System;

namespace SeamCarving
{
    public static class SeamCarvingBonus
    {
        public const double Protect = 1e6;
        public const double Erase = -1e6;

        // ---------- 1) Forward energy ----------
        private static double Diff(RGBPixel a, RGBPixel b)
        {
            int r = a.red - b.red, g = a.green - b.green, bl = a.blue - b.blue;
            return Math.Sqrt(r * r + g * g + bl * bl);
        }

        // mask may be null
        public static int[] FindVerticalSeam_Forward(RGBPixel[,] img, double[,] mask)
        {
            int h = img.GetLength(0), w = img.GetLength(1);
            double[,] m = new double[h, w];
            int[,] parent = new int[h, w];

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    RGBPixel left = img[y, Math.Max(0, x - 1)];
                    RGBPixel right = img[y, Math.Min(w - 1, x + 1)];
                    double cu = Diff(right, left); // new edge between left and right
                    double extra = (mask == null) ? 0 : mask[y, x];

                    if (y == 0) { m[y, x] = cu + extra; continue; }

                    RGBPixel up = img[y - 1, x];
                    double best = double.PositiveInfinity;
                    if (x > 0)
                    {
                        best = m[y - 1, x - 1] + cu + Diff(up, left);
                        parent[y, x] = x - 1;
                    }
                    if (m[y - 1, x] + cu < best)
                    {
                        best = m[y - 1, x] + cu;
                        parent[y, x] = x;
                    }
                    if (x < w - 1 && m[y - 1, x + 1] + cu + Diff(up, right) < best)
                    {
                        best = m[y - 1, x + 1] + cu + Diff(up, right);
                        parent[y, x] = x + 1;
                    }
                    m[y, x] = best + extra;
                }
            }

            int minX = 0;
            for (int x = 1; x < w; x++)
                if (m[h - 1, x] < m[h - 1, minX]) minX = x;

            int[] seam = new int[h];
            seam[h - 1] = minX;
            for (int y = h - 1; y > 0; y--)
                seam[y - 1] = parent[y, seam[y]];
            return seam;
        }

        // ---------- 2) Optimal seam ordering (transport map) ----------
        private static double SeamCost(double[,] energy, int[] seam, bool vertical)
        {
            double sum = 0;
            for (int i = 0; i < seam.Length; i++)
                sum += vertical ? energy[i, seam[i]] : energy[seam[i], i];
            return sum;
        }

        // removeW must be < width, removeH must be < height
        public static RGBPixel[,] ResizeOptimalOrder(RGBPixel[,] img, int removeW, int removeH)
        {
            // Rolling row: images[c] = best image after r horizontal and c vertical seams
            RGBPixel[][,] images = new RGBPixel[removeW + 1][,];
            double[] t = new double[removeW + 1];

            for (int r = 0; r <= removeH; r++)
            {
                for (int c = 0; c <= removeW; c++)
                {
                    if (r == 0 && c == 0) { images[0] = img; continue; }

                    double best = double.PositiveInfinity;
                    RGBPixel[,] result = null;

                    if (c > 0) // come from the left: remove a vertical seam
                    {
                        double[,] e = SeamCarvingAlgorithms.CalculateEnergy(images[c - 1]);
                        int[] s = SeamCarvingAlgorithms.FindVerticalSeam_DP(e);
                        best = t[c - 1] + SeamCost(e, s, true);
                        result = SeamCarvingAlgorithms.RemoveVerticalSeam(images[c - 1], s);
                    }
                    if (r > 0) // come from above: remove a horizontal seam
                    {
                        double[,] e = SeamCarvingAlgorithms.CalculateEnergy(images[c]);
                        int[] s = SeamCarvingAlgorithms.FindHorizontalSeam_DP(e);
                        double cost = t[c] + SeamCost(e, s, false);
                        if (cost < best)
                        {
                            best = cost;
                            result = SeamCarvingAlgorithms.RemoveHorizontalSeam(images[c], s);
                        }
                    }
                    t[c] = best;
                    images[c] = result;
                }
            }
            return images[removeW];
        }

        // ---------- 3) Protection / removal mask ----------
        // Rectangle is in image pixel coordinates; value is Protect or Erase
        public static void MarkRegion(double[,] mask, int left, int top, int width, int height, double value)
        {
            for (int y = Math.Max(0, top); y < Math.Min(mask.GetLength(0), top + height); y++)
                for (int x = Math.Max(0, left); x < Math.Min(mask.GetLength(1), left + width); x++)
                    mask[y, x] = value;
        }

        private static double[,] RemoveFromMask(double[,] mask, int[] seam)
        {
            int h = mask.GetLength(0), w = mask.GetLength(1);
            double[,] result = new double[h, w - 1];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w - 1; x++)
                    result[y, x] = mask[y, x < seam[y] ? x : x + 1];
            return result;
        }

        // Removes 'count' vertical seams, keeping the mask aligned with the image
        public static RGBPixel[,] CarveWithMask(RGBPixel[,] img, ref double[,] mask, int count)
        {
            for (int i = 0; i < count; i++)
            {
                double[,] energy = SeamCarvingAlgorithms.CalculateEnergy(img);
                for (int y = 0; y < energy.GetLength(0); y++)
                    for (int x = 0; x < energy.GetLength(1); x++)
                        energy[y, x] += mask[y, x];

                int[] seam = SeamCarvingAlgorithms.FindVerticalSeam_DP(energy);
                img = SeamCarvingAlgorithms.RemoveVerticalSeam(img, seam);
                mask = RemoveFromMask(mask, seam);
            }
            return img;
        }
    }
}
