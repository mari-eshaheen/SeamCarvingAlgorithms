using System;
using System.Drawing;
using System.Windows.Forms;

namespace SeamCarving
{
    public partial class MainForm
    {
        private double[,] bonusMask;
        private RGBPixel[,] maskOwner;
        private Point dragStart;

        private void AddBonusButtons()
        {
            AddButton("Forward Energy", 0, BonusForward);
            AddButton("Optimal Order", 1, BonusOptimal);
            AddButton("Carve with Mask", 2, BonusMaskCarve);

            picOriginal.MouseDown += (s, e) => dragStart = e.Location;
            picOriginal.MouseUp += BonusMarkRegion;
        }

        private void AddButton(string text, int index, Action action)
        {
            Button b = new Button();
            b.Text = text;
            b.Size = new Size(115, 30);
            b.Location = new Point(numTargetHeight.Right + 25 + index * 122, numTargetHeight.Top - 4);
            b.Click += (s, e) =>
            {
                if (originalImage == null) { MessageBox.Show("Please load an image first."); return; }
                try
                {
                    Cursor = Cursors.WaitCursor;
                    action();
                    ImageOperations.DisplayImage(currentImage, picProcessed);
                    lblStatus.Text = string.Format("{0}: result is {1}x{2}", text,
                        ImageOperations.GetWidth(currentImage), ImageOperations.GetHeight(currentImage));
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
                finally { Cursor = Cursors.Default; }
            };
            numTargetHeight.Parent.Controls.Add(b);
            b.BringToFront();
        }

        private int SeamsW() { return Math.Max(0, ImageOperations.GetWidth(currentImage) - (int)numTargetWidth.Value); }
        private int SeamsH() { return Math.Max(0, ImageOperations.GetHeight(currentImage) - (int)numTargetHeight.Value); }

        private void BonusForward()
        {
            int count = SeamsW();
            for (int i = 0; i < count; i++)
            {
                int[] seam = SeamCarvingBonus.FindVerticalSeam_Forward(currentImage, null);
                currentImage = SeamCarvingAlgorithms.RemoveVerticalSeam(currentImage, seam);
            }
        }

        private void BonusOptimal()
        {
            currentImage = SeamCarvingBonus.ResizeOptimalOrder(currentImage, SeamsW(), SeamsH());
        }

        // Always starts from the original image, so the mask lines up with it
        private void BonusMaskCarve()
        {
            if (bonusMask == null || maskOwner != originalImage)
                throw new InvalidOperationException("Drag on the left image first (left = protect, right = remove).");

            double[,] mask = (double[,])bonusMask.Clone();
            currentImage = (RGBPixel[,])originalImage.Clone();
            currentImage = SeamCarvingBonus.CarveWithMask(currentImage, ref mask, SeamsW());
        }

        private void BonusMarkRegion(object sender, MouseEventArgs e)
        {
            if (originalImage == null) return;
            if (bonusMask == null || maskOwner != originalImage)
            {
                bonusMask = new double[originalImage.GetLength(0), originalImage.GetLength(1)];
                maskOwner = originalImage;
            }

            Point a = ToImage(dragStart), b = ToImage(e.Location);
            bool erase = e.Button == MouseButtons.Right;
            SeamCarvingBonus.MarkRegion(bonusMask, Math.Min(a.X, b.X), Math.Min(a.Y, b.Y),
                Math.Abs(a.X - b.X) + 1, Math.Abs(a.Y - b.Y) + 1,
                erase ? SeamCarvingBonus.Erase : SeamCarvingBonus.Protect);
            lblStatus.Text = string.Format("Marked {0} region, {1} px wide",
                erase ? "REMOVE" : "PROTECT", Math.Abs(a.X - b.X) + 1);
        }

        // Converts a mouse position on the picture box to image pixel coordinates
        private Point ToImage(Point p)
        {
            double iw = originalImage.GetLength(1), ih = originalImage.GetLength(0);
            double bw = picOriginal.ClientSize.Width, bh = picOriginal.ClientSize.Height;

            if (picOriginal.SizeMode == PictureBoxSizeMode.StretchImage)
                return new Point((int)(p.X * iw / bw), (int)(p.Y * ih / bh));
            if (picOriginal.SizeMode == PictureBoxSizeMode.Zoom)
            {
                double scale = Math.Min(bw / iw, bh / ih);
                return new Point((int)((p.X - (bw - iw * scale) / 2) / scale),
                                 (int)((p.Y - (bh - ih * scale) / 2) / scale));
            }
            if (picOriginal.SizeMode == PictureBoxSizeMode.CenterImage)
                return new Point((int)(p.X - (bw - iw) / 2), (int)(p.Y - (bh - ih) / 2));
            return p;
        }
    }
}
