using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Salt_Pepper.Services
{
    internal sealed class BenchmarkDataset
    {
        public string Name { get; }
        public int Width { get; }
        public int Height { get; }
        public int Stride { get; }
        public byte[] NoisyBuffer { get; }

        public string Resolution => $"{Width}x{Height}";

        public BenchmarkDataset(string name, int width, int height, int stride, byte[] noisyBuffer)
        {
            Name = name;
            Width = width;
            Height = height;
            Stride = stride;
            NoisyBuffer = noisyBuffer;
        }
    }

    internal sealed class BenchmarkResult
    {
        public string DatasetName { get; init; } = string.Empty;
        public string Resolution { get; init; } = string.Empty;
        public string Library { get; init; } = string.Empty;
        public int Threads { get; init; }
        public double[] RunsMs { get; init; } = Array.Empty<double>();
        public double AverageMs { get; init; }
    }

    internal sealed class BenchmarkProgress
    {
        public int CompletedSteps { get; init; }
        public int TotalSteps { get; init; }
        public string StatusMessage { get; init; } = string.Empty;
        public BenchmarkResult? LatestResult { get; init; }
    }

    internal static class BenchmarkRunner
    {
        public static readonly int[] ThreadConfigurations = { 1, 2, 4, 8, 16, 32, 64 };
        public const int WarmupRuns = 1;
        public const int MeasuredRuns = 5;

        public static Task<List<BenchmarkResult>> RunAsync(
            IReadOnlyList<BenchmarkDataset> datasets,
            IProgress<BenchmarkProgress>? progress,
            CancellationToken cancellationToken)
        {
            return Task.Run(() =>
            {
                ComputeLibrary[] libraries = { ComputeLibrary.CSharp, ComputeLibrary.Asm };
                int totalSteps = datasets.Count * libraries.Length * ThreadConfigurations.Length;
                int completedSteps = 0;

                var results = new List<BenchmarkResult>(totalSteps);

                foreach (BenchmarkDataset dataset in datasets)
                {
                    byte[] outputBuffer = new byte[dataset.NoisyBuffer.Length];

                    foreach (ComputeLibrary library in libraries)
                    {
                        string libLabel = library == ComputeLibrary.Asm ? "ASM x64" : "C#";

                        foreach (int threads in ThreadConfigurations)
                        {
                            cancellationToken.ThrowIfCancellationRequested();

                            progress?.Report(new BenchmarkProgress
                            {
                                CompletedSteps = completedSteps,
                                TotalSteps = totalSteps,
                                StatusMessage = $"Testing {libLabel} | {dataset.Name} | {threads} threads..."
                            });

                            for (int w = 0; w < WarmupRuns; w++)
                            {
                                ImageProcessor.RunFilterTimed(
                                    dataset.NoisyBuffer,
                                    outputBuffer,
                                    dataset.Width,
                                    dataset.Height,
                                    dataset.Stride,
                                    threads,
                                    library);
                            }

                            double[] runs = new double[MeasuredRuns];
                            for (int r = 0; r < MeasuredRuns; r++)
                            {
                                cancellationToken.ThrowIfCancellationRequested();
                                runs[r] = ImageProcessor.RunFilterTimed(
                                    dataset.NoisyBuffer,
                                    outputBuffer,
                                    dataset.Width,
                                    dataset.Height,
                                    dataset.Stride,
                                    threads,
                                    library);
                            }

                            var result = new BenchmarkResult
                            {
                                DatasetName = dataset.Name,
                                Resolution = dataset.Resolution,
                                Library = libLabel,
                                Threads = threads,
                                RunsMs = runs,
                                AverageMs = runs.Average()
                            };

                            results.Add(result);
                            completedSteps++;

                            progress?.Report(new BenchmarkProgress
                            {
                                CompletedSteps = completedSteps,
                                TotalSteps = totalSteps,
                                StatusMessage = $"Finished {libLabel} | {dataset.Name} | {threads} threads: {result.AverageMs:F3} ms",
                                LatestResult = result
                            });
                        }
                    }
                }

                return results;
            }, cancellationToken);
        }

        public static void ExportToCsv(IEnumerable<BenchmarkResult> results, string filePath)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Dataset,Resolution,Library,Threads,Run1_ms,Run2_ms,Run3_ms,Run4_ms,Run5_ms,Average_ms");

            CultureInfo inv = CultureInfo.InvariantCulture;
            foreach (BenchmarkResult r in results)
            {
                string r1 = r.RunsMs.Length > 0 ? r.RunsMs[0].ToString("F4", inv) : "";
                string r2 = r.RunsMs.Length > 1 ? r.RunsMs[1].ToString("F4", inv) : "";
                string r3 = r.RunsMs.Length > 2 ? r.RunsMs[2].ToString("F4", inv) : "";
                string r4 = r.RunsMs.Length > 3 ? r.RunsMs[3].ToString("F4", inv) : "";
                string r5 = r.RunsMs.Length > 4 ? r.RunsMs[4].ToString("F4", inv) : "";
                string avg = r.AverageMs.ToString("F4", inv);

                sb.AppendLine($"{r.DatasetName},{r.Resolution},{r.Library},{r.Threads},{r1},{r2},{r3},{r4},{r5},{avg}");
            }

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }
    }
}
