using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Salt_Pepper.Services;

namespace Salt_Pepper
{
    public partial class Form1 : Form
    {
        private Bitmap? originalBitmap;
        private Bitmap? noisyBitmap;
        private Bitmap? reducedBitmap;

        private byte[]? pixelBuffer;
        private byte[]? noisyBuffer;

        private int imgWidth;
        private int imgHeight;
        private int imgStride;

        private int noisePercent = 10;
        private int numOfThreads = 1;
        private bool updatingThreadsControl;

        public Form1()
        {
            InitializeComponent();
            InitializeDefaults();
        }

        private void InitializeDefaults()
        {
            int detectedCores = Environment.ProcessorCount;
            numOfThreads = Math.Clamp(detectedCores, 1, 64);

            updatingThreadsControl = true;
            trackBarThreads.Value = numOfThreads;
            numThreads.Value = numOfThreads;
            updatingThreadsControl = false;

            lblDetectedCores.Text = $"Detected: {detectedCores} logical cores";
            lblNoiseVal.Text = $"Noise Intensity: {noisePercent}%";
        }

        private ComputeLibrary SelectedLibrary =>
            radioAsm.Checked ? ComputeLibrary.Asm : ComputeLibrary.CSharp;

        private void btnLoadImage_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Filter = "Image files|*.bmp;*.png;*.jpg|All files|*.*",
                Title = "Select an image to process"
            };

            if (ofd.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                Bitmap loaded = ImageHelper.LoadAs24bppRgb(ofd.FileName);

                DisposeBitmaps();
                originalBitmap = loaded;
                noisyBuffer = null;

                imgWidth = originalBitmap.Width;
                imgHeight = originalBitmap.Height;
                pixelBuffer = ImageHelper.BitmapToByteArray(originalBitmap, out imgStride);

                pictureBoxOriginal.Image = originalBitmap;
                pictureBoxNoisy.Image = null;
                pictureBoxReduced.Image = null;

                lblImageInfo.Text = $"Image: {Path.GetFileName(ofd.FileName)}";
                lblGenTimeVal.Text = "-";
                lblRedTimeVal.Text = "-";

                btnGenerateNoise.Enabled = true;
                btnRunFilter.Enabled = false;
                btnSaveResult.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Could not load image:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGenerateNoise_Click(object? sender, EventArgs e)
        {
            if (pixelBuffer == null)
            {
                MessageBox.Show(this, "Please load an image first.", "No Image",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                ComputeLibrary lib = SelectedLibrary;
                noisyBuffer = ImageProcessor.GenerateNoise(
                    pixelBuffer,
                    imgWidth,
                    imgHeight,
                    imgStride,
                    noisePercent,
                    numOfThreads,
                    lib,
                    out double elapsedMs);

                noisyBitmap?.Dispose();
                noisyBitmap = ImageHelper.ByteArrayToBitmap(noisyBuffer, imgWidth, imgHeight, imgStride);
                pictureBoxNoisy.Image = noisyBitmap;

                reducedBitmap?.Dispose();
                reducedBitmap = null;
                pictureBoxReduced.Image = null;

                lblGenTimeVal.Text = $"{elapsedMs:F3} ms";
                lblRedTimeVal.Text = "-";

                btnRunFilter.Enabled = true;
                btnSaveResult.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Noise generation failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRunFilter_Click(object? sender, EventArgs e)
        {
            if (noisyBuffer == null)
            {
                MessageBox.Show(this, "Please generate noise on the image first.", "No Noisy Image",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                ComputeLibrary lib = SelectedLibrary;
                byte[] outputBuffer = ImageProcessor.ReduceNoise(
                    noisyBuffer,
                    imgWidth,
                    imgHeight,
                    imgStride,
                    numOfThreads,
                    lib,
                    out double elapsedMs);

                reducedBitmap?.Dispose();
                reducedBitmap = ImageHelper.ByteArrayToBitmap(outputBuffer, imgWidth, imgHeight, imgStride);
                pictureBoxReduced.Image = reducedBitmap;

                lblRedTimeVal.Text = $"{elapsedMs:F3} ms";
                btnSaveResult.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Noise reduction failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveResult_Click(object? sender, EventArgs e)
        {
            if (reducedBitmap == null)
            {
                MessageBox.Show(this, "There is no denoised image to save yet.", "Nothing to Save",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "PNG Image|*.png|Bitmap Image|*.bmp|JPEG Image|*.jpg",
                FileName = "denoised_result.png",
                Title = "Save Denoised Image"
            };

            if (sfd.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                ImageHelper.SaveBitmap(reducedBitmap, sfd.FileName);
                MessageBox.Show(this, $"Image saved to:\n{sfd.FileName}", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Could not save image:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBenchmark_Click(object? sender, EventArgs e)
        {
            using var benchmarkForm = new BenchmarkForm(noisePercent);
            benchmarkForm.ShowDialog(this);
        }

        private void trackBarNoise_Scroll(object? sender, EventArgs e)
        {
            noisePercent = trackBarNoise.Value;
            lblNoiseVal.Text = $"Noise Intensity: {noisePercent}%";
        }

        private void trackBarThreads_Scroll(object? sender, EventArgs e)
        {
            if (updatingThreadsControl) return;

            updatingThreadsControl = true;
            numOfThreads = trackBarThreads.Value;
            numThreads.Value = numOfThreads;
            updatingThreadsControl = false;
        }

        private void numThreads_ValueChanged(object? sender, EventArgs e)
        {
            if (updatingThreadsControl) return;

            updatingThreadsControl = true;
            numOfThreads = (int)numThreads.Value;
            trackBarThreads.Value = numOfThreads;
            updatingThreadsControl = false;
        }

        private void DisposeBitmaps()
        {
            pictureBoxOriginal.Image = null;
            pictureBoxNoisy.Image = null;
            pictureBoxReduced.Image = null;

            originalBitmap?.Dispose();
            originalBitmap = null;

            noisyBitmap?.Dispose();
            noisyBitmap = null;

            reducedBitmap?.Dispose();
            reducedBitmap = null;
        }
    }
}
