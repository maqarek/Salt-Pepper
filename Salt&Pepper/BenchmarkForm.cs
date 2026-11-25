using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Salt_Pepper.Services;

namespace Salt_Pepper
{
    internal sealed class BenchmarkForm : Form
    {
        private readonly TextBox txtPathS;
        private readonly TextBox txtPathM;
        private readonly TextBox txtPathL;
        private readonly NumericUpDown numNoisePercent;
        private readonly DataGridView dgvResults;
        private readonly ProgressBar progressBar;
        private readonly Label lblStatus;
        private readonly Button btnStart;
        private readonly Button btnCancel;
        private readonly Button btnExportCsv;
        private readonly Button btnClose;

        private string? customFileS;
        private string? customFileM;
        private string? customFileL;

        private List<BenchmarkResult> lastResults = new();
        private CancellationTokenSource? cts;

        private const int DefaultSmallW = 800, DefaultSmallH = 600;
        private const int DefaultMediumW = 1920, DefaultMediumH = 1080;
        private const int DefaultLargeW = 3840, DefaultLargeH = 2160;

        public BenchmarkForm(int initialNoisePercent)
        {
            Text = "Automated Benchmark — C# vs ASM x64 SIMD";
            Size = new Size(920, 640);
            MinimumSize = new Size(820, 560);
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9F);

            var grpDatasets = new GroupBox
            {
                Text = "Benchmark Datasets",
                Location = new Point(12, 12),
                Size = new Size(880, 148),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            txtPathS = AddDatasetRow(grpDatasets, "Small:", $"Synthetic {DefaultSmallW}x{DefaultSmallH}", 24,
                path => customFileS = path, () => customFileS = null);
            txtPathM = AddDatasetRow(grpDatasets, "Medium:", $"Synthetic {DefaultMediumW}x{DefaultMediumH}", 56,
                path => customFileM = path, () => customFileM = null);
            txtPathL = AddDatasetRow(grpDatasets, "Large:", $"Synthetic {DefaultLargeW}x{DefaultLargeH}", 88,
                path => customFileL = path, () => customFileL = null);

            var lblNoise = new Label
            {
                Text = "Noise %:",
                Location = new Point(14, 120),
                AutoSize = true
            };
            numNoisePercent = new NumericUpDown
            {
                Minimum = 1,
                Maximum = 100,
                Value = Math.Clamp(initialNoisePercent, 1, 100),
                Location = new Point(92, 117),
                Width = 65
            };
            var lblInfo = new Label
            {
                Text = "Suite: 2 libraries × 3 datasets × 7 thread configs | 1 warmup + 5 measured runs",
                Location = new Point(172, 120),
                AutoSize = true,
                ForeColor = SystemColors.GrayText
            };

            grpDatasets.Controls.Add(lblNoise);
            grpDatasets.Controls.Add(numNoisePercent);
            grpDatasets.Controls.Add(lblInfo);

            dgvResults = new DataGridView
            {
                Location = new Point(12, 168),
                Size = new Size(880, 345),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = SystemColors.Window
            };

            dgvResults.Columns.Add("Dataset", "Dataset");
            dgvResults.Columns.Add("Resolution", "Resolution");
            dgvResults.Columns.Add("Library", "Library");
            dgvResults.Columns.Add("Threads", "Threads");
            dgvResults.Columns.Add("Run1", "Run 1 ms");
            dgvResults.Columns.Add("Run2", "Run 2 ms");
            dgvResults.Columns.Add("Run3", "Run 3 ms");
            dgvResults.Columns.Add("Run4", "Run 4 ms");
            dgvResults.Columns.Add("Run5", "Run 5 ms");
            dgvResults.Columns.Add("Average", "Average ms");

            progressBar = new ProgressBar
            {
                Location = new Point(12, 522),
                Size = new Size(880, 20),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            lblStatus = new Label
            {
                Text = "Ready. Click 'Start Benchmark' to begin.",
                Location = new Point(12, 548),
                Size = new Size(470, 20),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            btnStart = new Button
            {
                Text = "Start Benchmark",
                Location = new Point(492, 558),
                Size = new Size(120, 30),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };
            btnStart.Click += BtnStart_Click;

            btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(618, 558),
                Size = new Size(80, 30),
                Enabled = false,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };
            btnCancel.Click += (_, _) => cts?.Cancel();

            btnExportCsv = new Button
            {
                Text = "Export CSV...",
                Location = new Point(704, 558),
                Size = new Size(100, 30),
                Enabled = false,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };
            btnExportCsv.Click += BtnExportCsv_Click;

            btnClose = new Button
            {
                Text = "Close",
                Location = new Point(810, 558),
                Size = new Size(82, 30),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };
            btnClose.Click += (_, _) => Close();

            Controls.Add(grpDatasets);
            Controls.Add(dgvResults);
            Controls.Add(progressBar);
            Controls.Add(lblStatus);
            Controls.Add(btnStart);
            Controls.Add(btnCancel);
            Controls.Add(btnExportCsv);
            Controls.Add(btnClose);

            FormClosing += BenchmarkForm_FormClosing;
        }

        private TextBox AddDatasetRow(
            GroupBox parent,
            string labelText,
            string defaultDisplay,
            int y,
            Action<string> onSelectPath,
            Action onReset)
        {
            var lbl = new Label
            {
                Text = labelText,
                Location = new Point(14, y + 3),
                Size = new Size(76, 20)
            };

            var txt = new TextBox
            {
                Text = defaultDisplay,
                Location = new Point(92, y),
                Size = new Size(595, 23),
                ReadOnly = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            var btnBrowse = new Button
            {
                Text = "Browse...",
                Location = new Point(695, y - 1),
                Size = new Size(85, 25),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnBrowse.Click += (_, _) =>
            {
                using var ofd = new OpenFileDialog
                {
                    Filter = "Image files|*.bmp;*.png;*.jpg|All files|*.*",
                    Title = $"Select image for {labelText}"
                };

                if (ofd.ShowDialog(this) == DialogResult.OK)
                {
                    onSelectPath(ofd.FileName);
                    txt.Text = ofd.FileName;
                }
            };

            var btnReset = new Button
            {
                Text = "Synthetic",
                Location = new Point(786, y - 1),
                Size = new Size(80, 25),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnReset.Click += (_, _) =>
            {
                onReset();
                txt.Text = defaultDisplay;
            };

            parent.Controls.Add(lbl);
            parent.Controls.Add(txt);
            parent.Controls.Add(btnBrowse);
            parent.Controls.Add(btnReset);

            return txt;
        }

        private async void BtnStart_Click(object? sender, EventArgs e)
        {
            SetRunningState(true);
            dgvResults.Rows.Clear();
            lastResults.Clear();
            progressBar.Value = 0;
            lblStatus.Text = "Preparing datasets and applying Salt & Pepper noise...";

            cts = new CancellationTokenSource();
            int noisePercent = (int)numNoisePercent.Value;

            try
            {
                List<BenchmarkDataset> datasets = await Task.Run(
                    () => PrepareDatasets(noisePercent),
                    cts.Token);

                var progress = new Progress<BenchmarkProgress>(p =>
                {
                    progressBar.Maximum = p.TotalSteps;
                    progressBar.Value = Math.Min(p.CompletedSteps, p.TotalSteps);
                    lblStatus.Text = p.StatusMessage;

                    if (p.LatestResult != null)
                    {
                        BenchmarkResult r = p.LatestResult;
                        int rowIdx = dgvResults.Rows.Add(
                            r.DatasetName,
                            r.Resolution,
                            r.Library,
                            r.Threads,
                            r.RunsMs[0].ToString("F3"),
                            r.RunsMs[1].ToString("F3"),
                            r.RunsMs[2].ToString("F3"),
                            r.RunsMs[3].ToString("F3"),
                            r.RunsMs[4].ToString("F3"),
                            r.AverageMs.ToString("F3"));
                        dgvResults.FirstDisplayedScrollingRowIndex = rowIdx;
                    }
                });

                lastResults = await BenchmarkRunner.RunAsync(datasets, progress, cts.Token);
                lblStatus.Text = "Benchmark complete. Ready to export CSV.";
            }
            catch (OperationCanceledException)
            {
                lblStatus.Text = "Benchmark cancelled by user.";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Benchmark failed.";
                MessageBox.Show(this, $"Benchmark error:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                cts?.Dispose();
                cts = null;
                SetRunningState(false);
            }
        }

        private List<BenchmarkDataset> PrepareDatasets(int noisePercent)
        {
            int prepThreads = Math.Clamp(Environment.ProcessorCount, 1, 64);
            var list = new List<BenchmarkDataset>(3)
            {
                BuildDataset("S", customFileS, DefaultSmallW, DefaultSmallH, noisePercent, prepThreads),
                BuildDataset("M", customFileM, DefaultMediumW, DefaultMediumH, noisePercent, prepThreads),
                BuildDataset("L", customFileL, DefaultLargeW, DefaultLargeH, noisePercent, prepThreads)
            };
            return list;
        }

        private static BenchmarkDataset BuildDataset(
            string name,
            string? customFilePath,
            int defaultWidth,
            int defaultHeight,
            int noisePercent,
            int prepThreads)
        {
            byte[] baseBuffer;
            int width, height, stride;

            if (!string.IsNullOrWhiteSpace(customFilePath) && File.Exists(customFilePath))
            {
                using Bitmap bmp = ImageHelper.LoadAs24bppRgb(customFilePath);
                width = bmp.Width;
                height = bmp.Height;
                baseBuffer = ImageHelper.BitmapToByteArray(bmp, out stride);
            }
            else
            {
                width = defaultWidth;
                height = defaultHeight;
                baseBuffer = ImageHelper.CreateSyntheticBuffer(width, height, out stride);
            }

            byte[] noisyBuffer = ImageProcessor.GenerateNoise(
                baseBuffer,
                width,
                height,
                stride,
                noisePercent,
                prepThreads,
                ComputeLibrary.CSharp,
                out _);

            return new BenchmarkDataset(name, width, height, stride, noisyBuffer);
        }

        private void BtnExportCsv_Click(object? sender, EventArgs e)
        {
            if (lastResults.Count == 0)
            {
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "CSV files|*.csv|All files|*.*",
                FileName = $"benchmark_results_{DateTime.Now:yyyyMMdd_HHmmss}.csv",
                Title = "Export Benchmark Results"
            };

            if (sfd.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    BenchmarkRunner.ExportToCsv(lastResults, sfd.FileName);
                    MessageBox.Show(this, $"Results saved to:\n{sfd.FileName}", "Export Successful",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, $"Failed to export CSV:\n{ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SetRunningState(bool isRunning)
        {
            btnStart.Enabled = !isRunning;
            btnCancel.Enabled = isRunning;
            btnExportCsv.Enabled = !isRunning && lastResults.Count > 0;
            numNoisePercent.Enabled = !isRunning;
            btnClose.Enabled = !isRunning;
            Cursor = isRunning ? Cursors.WaitCursor : Cursors.Default;
        }

        private void BenchmarkForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (cts != null)
            {
                cts.Cancel();
                e.Cancel = true;
            }
        }
    }
}
