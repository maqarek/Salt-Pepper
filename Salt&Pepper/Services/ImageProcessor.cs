using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using CSharpLib;

namespace Salt_Pepper.Services
{
    internal enum ComputeLibrary
    {
        CSharp,
        Asm
    }

    internal static class ImageProcessor
    {
        public static byte[] GenerateNoise(
            byte[] sourceBuffer,
            int width,
            int height,
            int stride,
            int noisePercent,
            int threadCount,
            ComputeLibrary library,
            out double elapsedMs)
        {
            byte[] noisyBuffer = (byte[])sourceBuffer.Clone();
            int effectiveThreads = Math.Clamp(threadCount, 1, Math.Max(1, height));
            var options = new ParallelOptions { MaxDegreeOfParallelism = effectiveThreads };

            Stopwatch sw = new Stopwatch();

            if (library == ComputeLibrary.Asm)
            {
                GCHandle handle = GCHandle.Alloc(noisyBuffer, GCHandleType.Pinned);
                try
                {
                    IntPtr ptrBuffer = handle.AddrOfPinnedObject();
                    sw.Start();
                    Parallel.For(0, effectiveThreads, options, i =>
                    {
                        int startY = (int)((long)i * height / effectiveThreads);
                        int endY = (int)((long)(i + 1) * height / effectiveThreads);
                        NativeMethods.GenerateNoiseAsm(ptrBuffer, width, stride, noisePercent, startY, endY);
                    });
                    sw.Stop();
                }
                finally
                {
                    handle.Free();
                }
            }
            else
            {
                sw.Start();
                Parallel.For(0, effectiveThreads, options, i =>
                {
                    int startY = (int)((long)i * height / effectiveThreads);
                    int endY = (int)((long)(i + 1) * height / effectiveThreads);
                    AlgorytmCSharp.GenerateNoiseCsharp(noisyBuffer, width, stride, noisePercent, startY, endY);
                });
                sw.Stop();
            }

            elapsedMs = sw.Elapsed.TotalMilliseconds;
            return noisyBuffer;
        }

        public static byte[] ReduceNoise(
            byte[] noisyBuffer,
            int width,
            int height,
            int stride,
            int threadCount,
            ComputeLibrary library,
            out double elapsedMs)
        {
            byte[] outputBuffer = (byte[])noisyBuffer.Clone();
            elapsedMs = RunFilterTimed(noisyBuffer, outputBuffer, width, height, stride, threadCount, library);
            return outputBuffer;
        }

        public static double RunFilterTimed(
            byte[] inputBuffer,
            byte[] outputBuffer,
            int width,
            int height,
            int stride,
            int threadCount,
            ComputeLibrary library)
        {
            int effectiveThreads = Math.Clamp(threadCount, 1, Math.Max(1, height));
            var options = new ParallelOptions { MaxDegreeOfParallelism = effectiveThreads };
            Stopwatch sw = new Stopwatch();

            if (library == ComputeLibrary.Asm)
            {
                GCHandle handleIn = GCHandle.Alloc(inputBuffer, GCHandleType.Pinned);
                GCHandle handleOut = GCHandle.Alloc(outputBuffer, GCHandleType.Pinned);
                try
                {
                    IntPtr ptrIn = handleIn.AddrOfPinnedObject();
                    IntPtr ptrOut = handleOut.AddrOfPinnedObject();

                    sw.Start();
                    Parallel.For(0, effectiveThreads, options, i =>
                    {
                        int startY = (int)((long)i * height / effectiveThreads);
                        int endY = (int)((long)(i + 1) * height / effectiveThreads);
                        NativeMethods.ReduceNoiseAsm(ptrIn, ptrOut, width, height, stride, startY, endY);
                    });
                    sw.Stop();
                }
                finally
                {
                    handleIn.Free();
                    handleOut.Free();
                }
            }
            else
            {
                sw.Start();
                Parallel.For(0, effectiveThreads, options, i =>
                {
                    int startY = (int)((long)i * height / effectiveThreads);
                    int endY = (int)((long)(i + 1) * height / effectiveThreads);
                    AlgorytmCSharp.ReduceNoiseCsharp(inputBuffer, outputBuffer, width, height, stride, startY, endY);
                });
                sw.Stop();
            }

            return sw.Elapsed.TotalMilliseconds;
        }
    }
}
