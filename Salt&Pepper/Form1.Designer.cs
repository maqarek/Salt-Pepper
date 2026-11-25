#nullable enable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Salt_Pepper
{
    partial class Form1
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
                DisposeBitmaps();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            tlpImages = new TableLayoutPanel();
            pnlOriginal = new Panel();
            lblOriginalTitle = new Label();
            pictureBoxOriginal = new PictureBox();
            pnlNoisy = new Panel();
            lblNoisyTitle = new Label();
            pictureBoxNoisy = new PictureBox();
            pnlReduced = new Panel();
            lblReducedTitle = new Label();
            pictureBoxReduced = new PictureBox();

            grpActions = new GroupBox();
            btnLoadImage = new Button();
            btnGenerateNoise = new Button();
            btnRunFilter = new Button();
            btnSaveResult = new Button();
            btnBenchmark = new Button();

            grpSettings = new GroupBox();
            lblLibrary = new Label();
            radioCSharp = new RadioButton();
            radioAsm = new RadioButton();
            lblNoiseVal = new Label();
            trackBarNoise = new TrackBar();
            lblThreadsVal = new Label();
            trackBarThreads = new TrackBar();
            numThreads = new NumericUpDown();
            lblDetectedCores = new Label();

            grpMetrics = new GroupBox();
            lblImageInfo = new Label();
            lblGenTimeTitle = new Label();
            lblGenTimeVal = new Label();
            lblRedTimeTitle = new Label();
            lblRedTimeVal = new Label();

            tlpImages.SuspendLayout();
            pnlOriginal.SuspendLayout();
            pnlNoisy.SuspendLayout();
            pnlReduced.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxOriginal).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxNoisy).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxReduced).BeginInit();
            grpActions.SuspendLayout();
            grpSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackBarNoise).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBarThreads).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numThreads).BeginInit();
            grpMetrics.SuspendLayout();
            SuspendLayout();

            tlpImages.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tlpImages.ColumnCount = 3;
            tlpImages.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            tlpImages.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            tlpImages.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            tlpImages.RowCount = 1;
            tlpImages.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpImages.Location = new Point(12, 12);
            tlpImages.Name = "tlpImages";
            tlpImages.Size = new Size(996, 340);
            tlpImages.Controls.Add(pnlOriginal, 0, 0);
            tlpImages.Controls.Add(pnlNoisy, 1, 0);
            tlpImages.Controls.Add(pnlReduced, 2, 0);

            pnlOriginal.Dock = DockStyle.Fill;
            pnlOriginal.Padding = new Padding(4);
            pnlOriginal.Controls.Add(pictureBoxOriginal);
            pnlOriginal.Controls.Add(lblOriginalTitle);

            lblOriginalTitle.Dock = DockStyle.Top;
            lblOriginalTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblOriginalTitle.Height = 24;
            lblOriginalTitle.Text = "1. Original Image";
            lblOriginalTitle.TextAlign = ContentAlignment.MiddleCenter;

            pictureBoxOriginal.BackColor = Color.FromArgb(245, 245, 245);
            pictureBoxOriginal.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxOriginal.Dock = DockStyle.Fill;
            pictureBoxOriginal.Name = "pictureBoxOriginal";
            pictureBoxOriginal.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxOriginal.TabStop = false;

            pnlNoisy.Dock = DockStyle.Fill;
            pnlNoisy.Padding = new Padding(4);
            pnlNoisy.Controls.Add(pictureBoxNoisy);
            pnlNoisy.Controls.Add(lblNoisyTitle);

            lblNoisyTitle.Dock = DockStyle.Top;
            lblNoisyTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblNoisyTitle.Height = 24;
            lblNoisyTitle.Text = "2. Noisy";
            lblNoisyTitle.TextAlign = ContentAlignment.MiddleCenter;

            pictureBoxNoisy.BackColor = Color.FromArgb(245, 245, 245);
            pictureBoxNoisy.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxNoisy.Dock = DockStyle.Fill;
            pictureBoxNoisy.Name = "pictureBoxNoisy";
            pictureBoxNoisy.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxNoisy.TabStop = false;

            pnlReduced.Dock = DockStyle.Fill;
            pnlReduced.Padding = new Padding(4);
            pnlReduced.Controls.Add(pictureBoxReduced);
            pnlReduced.Controls.Add(lblReducedTitle);

            lblReducedTitle.Dock = DockStyle.Top;
            lblReducedTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblReducedTitle.Height = 24;
            lblReducedTitle.Text = "3. Denoised";
            lblReducedTitle.TextAlign = ContentAlignment.MiddleCenter;

            pictureBoxReduced.BackColor = Color.FromArgb(245, 245, 245);
            pictureBoxReduced.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxReduced.Dock = DockStyle.Fill;
            pictureBoxReduced.Name = "pictureBoxReduced";
            pictureBoxReduced.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxReduced.TabStop = false;

            grpActions.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpActions.Location = new Point(16, 360);
            grpActions.Name = "grpActions";
            grpActions.Size = new Size(988, 66);
            grpActions.Text = "Actions";
            grpActions.Controls.Add(btnLoadImage);
            grpActions.Controls.Add(btnGenerateNoise);
            grpActions.Controls.Add(btnRunFilter);
            grpActions.Controls.Add(btnSaveResult);
            grpActions.Controls.Add(btnBenchmark);

            btnLoadImage.Location = new Point(16, 24);
            btnLoadImage.Name = "btnLoadImage";
            btnLoadImage.Size = new Size(150, 30);
            btnLoadImage.TabIndex = 0;
            btnLoadImage.Text = "Load Image...";
            btnLoadImage.UseVisualStyleBackColor = true;
            btnLoadImage.Click += btnLoadImage_Click;

            btnGenerateNoise.Enabled = false;
            btnGenerateNoise.Location = new Point(180, 24);
            btnGenerateNoise.Name = "btnGenerateNoise";
            btnGenerateNoise.Size = new Size(150, 30);
            btnGenerateNoise.TabIndex = 1;
            btnGenerateNoise.Text = "Generate Noise";
            btnGenerateNoise.UseVisualStyleBackColor = true;
            btnGenerateNoise.Click += btnGenerateNoise_Click;

            btnRunFilter.Enabled = false;
            btnRunFilter.Location = new Point(344, 24);
            btnRunFilter.Name = "btnRunFilter";
            btnRunFilter.Size = new Size(150, 30);
            btnRunFilter.TabIndex = 2;
            btnRunFilter.Text = "Reduce Noise";
            btnRunFilter.UseVisualStyleBackColor = true;
            btnRunFilter.Click += btnRunFilter_Click;

            btnSaveResult.Enabled = false;
            btnSaveResult.Location = new Point(508, 24);
            btnSaveResult.Name = "btnSaveResult";
            btnSaveResult.Size = new Size(150, 30);
            btnSaveResult.TabIndex = 3;
            btnSaveResult.Text = "Save Result...";
            btnSaveResult.UseVisualStyleBackColor = true;
            btnSaveResult.Click += btnSaveResult_Click;

            btnBenchmark.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBenchmark.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBenchmark.Location = new Point(806, 24);
            btnBenchmark.Name = "btnBenchmark";
            btnBenchmark.Size = new Size(166, 30);
            btnBenchmark.TabIndex = 4;
            btnBenchmark.Text = "Automated Benchmark...";
            btnBenchmark.UseVisualStyleBackColor = true;
            btnBenchmark.Click += btnBenchmark_Click;

            grpSettings.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpSettings.Location = new Point(16, 434);
            grpSettings.Name = "grpSettings";
            grpSettings.Size = new Size(650, 166);
            grpSettings.Text = "Parameters";
            grpSettings.Controls.Add(lblLibrary);
            grpSettings.Controls.Add(radioCSharp);
            grpSettings.Controls.Add(radioAsm);
            grpSettings.Controls.Add(lblNoiseVal);
            grpSettings.Controls.Add(trackBarNoise);
            grpSettings.Controls.Add(lblThreadsVal);
            grpSettings.Controls.Add(trackBarThreads);
            grpSettings.Controls.Add(numThreads);
            grpSettings.Controls.Add(lblDetectedCores);

            lblLibrary.AutoSize = true;
            lblLibrary.Location = new Point(16, 26);
            lblLibrary.Text = "Compute Library:";

            radioCSharp.AutoSize = true;
            radioCSharp.Checked = true;
            radioCSharp.Location = new Point(135, 24);
            radioCSharp.Name = "radioCSharp";
            radioCSharp.TabIndex = 0;
            radioCSharp.TabStop = true;
            radioCSharp.Text = "C#";
            radioCSharp.UseVisualStyleBackColor = true;

            radioAsm.AutoSize = true;
            radioAsm.Location = new Point(265, 24);
            radioAsm.Name = "radioAsm";
            radioAsm.TabIndex = 1;
            radioAsm.Text = "ASM x64";
            radioAsm.UseVisualStyleBackColor = true;

            lblNoiseVal.AutoSize = true;
            lblNoiseVal.Location = new Point(16, 56);
            lblNoiseVal.Name = "lblNoiseVal";
            lblNoiseVal.Text = "Noise Intensity: 10%";

            trackBarNoise.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            trackBarNoise.AutoSize = false;
            trackBarNoise.LargeChange = 10;
            trackBarNoise.Location = new Point(16, 74);
            trackBarNoise.Maximum = 100;
            trackBarNoise.Minimum = 1;
            trackBarNoise.Name = "trackBarNoise";
            trackBarNoise.Size = new Size(618, 32);
            trackBarNoise.SmallChange = 1;
            trackBarNoise.TabIndex = 2;
            trackBarNoise.TickFrequency = 10;
            trackBarNoise.Value = 10;
            trackBarNoise.Scroll += trackBarNoise_Scroll;

            lblThreadsVal.AutoSize = true;
            lblThreadsVal.Location = new Point(16, 112);
            lblThreadsVal.Name = "lblThreadsVal";
            lblThreadsVal.Text = "Threads:";

            lblDetectedCores.AutoSize = true;
            lblDetectedCores.ForeColor = SystemColors.GrayText;
            lblDetectedCores.Location = new Point(120, 112);
            lblDetectedCores.Name = "lblDetectedCores";
            lblDetectedCores.Text = "Detected logical cores: -";

            trackBarThreads.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            trackBarThreads.AutoSize = false;
            trackBarThreads.LargeChange = 4;
            trackBarThreads.Location = new Point(16, 130);
            trackBarThreads.Maximum = 64;
            trackBarThreads.Minimum = 1;
            trackBarThreads.Name = "trackBarThreads";
            trackBarThreads.Size = new Size(548, 32);
            trackBarThreads.SmallChange = 1;
            trackBarThreads.TabIndex = 3;
            trackBarThreads.TickFrequency = 8;
            trackBarThreads.Value = 1;
            trackBarThreads.Scroll += trackBarThreads_Scroll;

            numThreads.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            numThreads.Location = new Point(572, 132);
            numThreads.Maximum = 64;
            numThreads.Minimum = 1;
            numThreads.Name = "numThreads";
            numThreads.Size = new Size(62, 23);
            numThreads.TabIndex = 4;
            numThreads.Value = 1;
            numThreads.ValueChanged += numThreads_ValueChanged;

            grpMetrics.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            grpMetrics.Location = new Point(676, 434);
            grpMetrics.Name = "grpMetrics";
            grpMetrics.Size = new Size(328, 166);
            grpMetrics.Text = "Execution Metrics";
            grpMetrics.Controls.Add(lblImageInfo);
            grpMetrics.Controls.Add(lblGenTimeTitle);
            grpMetrics.Controls.Add(lblGenTimeVal);
            grpMetrics.Controls.Add(lblRedTimeTitle);
            grpMetrics.Controls.Add(lblRedTimeVal);

            lblImageInfo.AutoSize = true;
            lblImageInfo.Location = new Point(16, 28);
            lblImageInfo.Name = "lblImageInfo";
            lblImageInfo.Text = "Image: No image loaded";

            lblGenTimeTitle.AutoSize = true;
            lblGenTimeTitle.Location = new Point(16, 66);
            lblGenTimeTitle.Text = "Noise Generation Time:";

            lblGenTimeVal.AutoSize = true;
            lblGenTimeVal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblGenTimeVal.Location = new Point(16, 86);
            lblGenTimeVal.Name = "lblGenTimeVal";
            lblGenTimeVal.Text = "-";

            lblRedTimeTitle.AutoSize = true;
            lblRedTimeTitle.Location = new Point(16, 114);
            lblRedTimeTitle.Text = "Median Filter Time:";

            lblRedTimeVal.AutoSize = true;
            lblRedTimeVal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblRedTimeVal.ForeColor = Color.FromArgb(0, 102, 204);
            lblRedTimeVal.Location = new Point(16, 134);
            lblRedTimeVal.Name = "lblRedTimeVal";
            lblRedTimeVal.Text = "-";

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1020, 612);
            MinimumSize = new Size(880, 560);
            Font = new Font("Segoe UI", 9F);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Salt & Pepper Noise Reduction";

            Controls.Add(tlpImages);
            Controls.Add(grpActions);
            Controls.Add(grpSettings);
            Controls.Add(grpMetrics);

            tlpImages.ResumeLayout(false);
            pnlOriginal.ResumeLayout(false);
            pnlNoisy.ResumeLayout(false);
            pnlReduced.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxOriginal).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxNoisy).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxReduced).EndInit();
            grpActions.ResumeLayout(false);
            grpSettings.ResumeLayout(false);
            grpSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackBarNoise).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBarThreads).EndInit();
            ((System.ComponentModel.ISupportInitialize)numThreads).EndInit();
            grpMetrics.ResumeLayout(false);
            grpMetrics.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpImages = null!;
        private Panel pnlOriginal = null!;
        private Label lblOriginalTitle = null!;
        private PictureBox pictureBoxOriginal = null!;
        private Panel pnlNoisy = null!;
        private Label lblNoisyTitle = null!;
        private PictureBox pictureBoxNoisy = null!;
        private Panel pnlReduced = null!;
        private Label lblReducedTitle = null!;
        private PictureBox pictureBoxReduced = null!;

        private GroupBox grpActions = null!;
        private Button btnLoadImage = null!;
        private Button btnGenerateNoise = null!;
        private Button btnRunFilter = null!;
        private Button btnSaveResult = null!;
        private Button btnBenchmark = null!;

        private GroupBox grpSettings = null!;
        private Label lblLibrary = null!;
        private RadioButton radioCSharp = null!;
        private RadioButton radioAsm = null!;
        private Label lblNoiseVal = null!;
        private TrackBar trackBarNoise = null!;
        private Label lblThreadsVal = null!;
        private TrackBar trackBarThreads = null!;
        private NumericUpDown numThreads = null!;
        private Label lblDetectedCores = null!;

        private GroupBox grpMetrics = null!;
        private Label lblImageInfo = null!;
        private Label lblGenTimeTitle = null!;
        private Label lblGenTimeVal = null!;
        private Label lblRedTimeTitle = null!;
        private Label lblRedTimeVal = null!;
    }
}
