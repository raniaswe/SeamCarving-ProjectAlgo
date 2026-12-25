using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using ZGraphTools;

namespace SeamCarving
{
    public partial class MainForm : Form
    {
        private RGBPixel[,] originalImage;
        private RGBPixel[,] currentImage;

        public MainForm()
        {
            InitializeComponent();
            SetupBonusControls();
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.bmp;*.jpg;*.png";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                originalImage = ImageOperations.OpenImage(ofd.FileName);
                currentImage = (RGBPixel[,])originalImage.Clone();
                ImageOperations.DisplayImage(originalImage, picOriginal);
                ImageOperations.DisplayImage(currentImage, picProcessed);

                numTargetWidth.Maximum = ImageOperations.GetWidth(originalImage);
                numTargetHeight.Maximum = ImageOperations.GetHeight(originalImage);
                numTargetWidth.Value = ImageOperations.GetWidth(originalImage);
                numTargetHeight.Value = ImageOperations.GetHeight(originalImage);

                lblStatus.Text = string.Format("Loaded {0}x{1}", ImageOperations.GetWidth(originalImage), ImageOperations.GetHeight(originalImage));
            }
        }

        private void btnCarveDP_Click(object sender, EventArgs e)
        {
            if (currentImage == null)
            {
                MessageBox.Show("Please load an image first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int targetW = (int)numTargetWidth.Value;
            int targetH = (int)numTargetHeight.Value;

            try
            {
                Stopwatch sw = Stopwatch.StartNew();
                int currentW = ImageOperations.GetWidth(currentImage);
                int currentH = ImageOperations.GetHeight(currentImage);

                int seamsToRemoveW = Math.Max(0, currentW - targetW);
                int seamsToRemoveH = Math.Max(0, currentH - targetH);

                for (int i = 0; i < seamsToRemoveW; i++)
                {
                    double[,] energy = SeamCarvingAlgorithms.CalculateEnergy(currentImage);
                    int[] seam = SeamCarvingAlgorithms.FindVerticalSeam_DP(energy);
                    currentImage = SeamCarvingAlgorithms.RemoveVerticalSeam(currentImage, seam);
                }

                for (int i = 0; i < seamsToRemoveH; i++)
                {
                    double[,] energy = SeamCarvingAlgorithms.CalculateEnergy(currentImage);
                    int[] seam = SeamCarvingAlgorithms.FindHorizontalSeam_DP(energy);
                    currentImage = SeamCarvingAlgorithms.RemoveHorizontalSeam(currentImage, seam);
                }
                sw.Stop();

                ImageOperations.DisplayImage(currentImage, picProcessed);
                lblStatus.Text = string.Format("Resized (DP) to {0}x{1} in {2:F2} ms", targetW, targetH, sw.Elapsed.TotalMilliseconds);
            }
            catch (NotImplementedException ex)
            {
                MessageBox.Show(ex.Message, "Not Implemented Yet", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCarveDAG_Click(object sender, EventArgs e)
        {
            if (currentImage == null)
            {
                MessageBox.Show("Please load an image first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int targetW = (int)numTargetWidth.Value;

            try
            {
                Stopwatch sw = Stopwatch.StartNew();
                int currentW = ImageOperations.GetWidth(currentImage);
                int seamsToRemoveW = Math.Max(0, currentW - targetW);

                for (int i = 0; i < seamsToRemoveW; i++)
                {
                    double[,] energy = SeamCarvingAlgorithms.CalculateEnergy(currentImage);
                    int[] seam = SeamCarvingAlgorithms.FindVerticalSeam_DAG(energy);
                    currentImage = SeamCarvingAlgorithms.RemoveVerticalSeam(currentImage, seam);
                }
                sw.Stop();

                ImageOperations.DisplayImage(currentImage, picProcessed);
                lblStatus.Text = string.Format("Resized (DAG) to width {0} in {1:F2} ms", targetW, sw.Elapsed.TotalMilliseconds);
            }
            catch (NotImplementedException ex)
            {
                MessageBox.Show(ex.Message, "Not Implemented Yet", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHighlightSeam_Click(object sender, EventArgs e)
        {
            if (currentImage == null)
            {
                MessageBox.Show("Please load an image first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                double[,] energy = SeamCarvingAlgorithms.CalculateEnergy(currentImage);
                int[] seam = SeamCarvingAlgorithms.FindVerticalSeam_DP(energy);
                RGBPixel[,] highlighted = ImageOperations.HighlightSeam(currentImage, seam, true, Color.Red);
                ImageOperations.DisplayImage(highlighted, picProcessed);
                lblStatus.Text = "Minimum Energy Vertical Seam Highlighted in Red.";
            }
            catch (NotImplementedException ex)
            {
                MessageBox.Show(ex.Message, "Not Implemented Yet", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            if (originalImage == null) return;
            currentImage = (RGBPixel[,])originalImage.Clone();
            ImageOperations.DisplayImage(currentImage, picProcessed);
            numTargetWidth.Value = ImageOperations.GetWidth(originalImage);
            numTargetHeight.Value = ImageOperations.GetHeight(originalImage);
            lblStatus.Text = "Image reset to original.";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (currentImage == null)
            {
                MessageBox.Show("No processed image to save.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "BMP Image|*.bmp";
            sfd.FileName = string.Format("Output_{0}x{1}.bmp", ImageOperations.GetWidth(currentImage), ImageOperations.GetHeight(currentImage));
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                ImageOperations.SaveImage(currentImage, sfd.FileName);
                lblStatus.Text = "Saved output image to: " + sfd.FileName;
            }
        }

        private void btnZGraph_Click(object sender, EventArgs e)
        {
            // Sample demonstration of ZedGraph usage
            // Students can modify this to benchmark their own algorithms across varying seam counts or image dimensions
            int N = 20;
            double[] x_seams = new double[N];
            double[] y_dp = new double[N];
            double[] y_dag = new double[N];

            for (int i = 0; i < N; i++)
            {
                x_seams[i] = i + 1;
                y_dp[i] = (i + 1) * 2.5;         // Sample baseline
                y_dag[i] = (i + 1) * 3.2;        // Sample baseline
            }

            ZGraphForm zf = new ZGraphForm("Seam Carving Execution Time: DP vs DAG", "Seam Number (Iterations)", "Execution Time (ms)");
            zf.add_curve("Dynamic Programming O(W*H)", x_seams, y_dp, Color.Blue);
            zf.add_curve("DAG Shortest Path O(V+E)", x_seams, y_dag, Color.Red);
            zf.Show();
        }
                // ===== BONUS GUI =====
        private CheckBox chkForward, chkOptimal;
        private ComboBox cmbBrush;
        private double[,] mask;
        private RGBPixel[,] maskOwner; // the image the mask was painted on

        private void SetupBonusControls()
        {
            ClientSize = new Size(884, 535);

            chkForward = new CheckBox { Text = "Forward energy", Location = new Point(12, 498), AutoSize = true };
            chkOptimal = new CheckBox { Text = "Optimal order", Location = new Point(140, 498), AutoSize = true };
            cmbBrush = new ComboBox { Location = new Point(265, 496), Width = 130, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbBrush.Items.AddRange(new object[] { "Brush: Off", "Brush: Protect", "Brush: Erase" });
            cmbBrush.SelectedIndex = 0;

            Button btnBonus = new Button { Text = "Carve (Bonus)", Location = new Point(410, 494), Size = new Size(120, 30) };
            Button btnRemove = new Button { Text = "Remove Object", Location = new Point(540, 494), Size = new Size(120, 30) };
            btnBonus.Click += (s, e) => RunBonus(false);
            btnRemove.Click += (s, e) => RunBonus(true);

            picProcessed.MouseDown += PaintMask;
            picProcessed.MouseMove += PaintMask;

            Controls.AddRange(new Control[] { chkForward, chkOptimal, cmbBrush, btnBonus, btnRemove });
        }

        // Start a fresh mask whenever the image has changed (load, reset, carve)
        private void EnsureMask()
        {
            if (maskOwner == currentImage) return;
            mask = new double[currentImage.GetLength(0), currentImage.GetLength(1)];
            maskOwner = currentImage;
        }

        private void PaintMask(object sender, MouseEventArgs e)
        {
            if (currentImage == null || e.Button != MouseButtons.Left || cmbBrush.SelectedIndex == 0) return;
            EnsureMask();

            int h = mask.GetLength(0), w = mask.GetLength(1);
            // Convert mouse position to image pixel (PictureBox is in Zoom mode)
            double scale = Math.Min((double)picProcessed.ClientSize.Width / w, (double)picProcessed.ClientSize.Height / h);
            int cx = (int)((e.X - (picProcessed.ClientSize.Width - w * scale) / 2) / scale);
            int cy = (int)((e.Y - (picProcessed.ClientSize.Height - h * scale) / 2) / scale);
            int radius = Math.Max(1, (int)(8 / scale));
            double value = cmbBrush.SelectedIndex == 1 ? SeamCarvingAlgorithms.Protect : SeamCarvingAlgorithms.Erase;

            for (int y = Math.Max(0, cy - radius); y <= Math.Min(h - 1, cy + radius); y++)
                for (int x = Math.Max(0, cx - radius); x <= Math.Min(w - 1, cx + radius); x++)
                    mask[y, x] = value;

            // Show the mask: green = protect, red = erase
            RGBPixel[,] preview = (RGBPixel[,])currentImage.Clone();
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    if (mask[y, x] > 0) preview[y, x].green = 255;
                    if (mask[y, x] < 0) preview[y, x].red = 255;
                }
            ImageOperations.DisplayImage(preview, picProcessed);
        }

        private void RunBonus(bool removeObject)
        {
            if (currentImage == null)
            {
                MessageBox.Show("Please load an image first.");
                return;
            }

            try
            {
                EnsureMask();
                Cursor = Cursors.WaitCursor;
                Stopwatch sw = Stopwatch.StartNew();

                var state = new SeamCarvingAlgorithms.CarveState { Image = currentImage, Bias = mask };
                bool forward = chkForward.Checked;
                int targetW = Math.Min((int)numTargetWidth.Value, currentImage.GetLength(1));
                int targetH = Math.Min((int)numTargetHeight.Value, currentImage.GetLength(0));
                double cost;

                if (removeObject)
                    state = SeamCarvingAlgorithms.RemoveObject(state, forward);
                else if (chkOptimal.Checked)
                    state = SeamCarvingAlgorithms.OptimalResize(state, targetW, targetH, forward);
                else
                {
                    while (state.Image.GetLength(1) > targetW)
                        state = SeamCarvingAlgorithms.CarveOne(state, true, forward, out cost);
                    while (state.Image.GetLength(0) > targetH)
                        state = SeamCarvingAlgorithms.CarveOne(state, false, forward, out cost);
                }
                sw.Stop();

                // Keep the mask so protected areas stay protected
                currentImage = state.Image;
                mask = state.Bias;
                maskOwner = currentImage;

                ImageOperations.DisplayImage(currentImage, picProcessed);
                lblStatus.Text = string.Format("Result {0}x{1} in {2:F2} ms",
                    currentImage.GetLength(1), currentImage.GetLength(0), sw.Elapsed.TotalMilliseconds);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }
    }
}
