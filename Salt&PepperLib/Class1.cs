using System;

namespace CSharpLib
{
    public static class AlgorytmCSharp
    {
        public static void GenerateNoiseCsharp(byte[] buffer, int width, int stride, int noisePercent, int startY, int endY)
        {
            if (noisePercent <= 0)
            {
                return;
            }

            Random random = new Random();

            for (int y = startY; y < endY; y++)
            {
                int rowOffset = y * stride;

                for (int x = 0; x < width; x++)
                {
                    if (random.Next(100) < noisePercent)
                    {
                        byte noiseValue = random.Next(2) == 0 ? (byte)0 : (byte)255;
                        int pixelIndex = rowOffset + (x * 3);

                        buffer[pixelIndex] = noiseValue;
                        buffer[pixelIndex + 1] = noiseValue;
                        buffer[pixelIndex + 2] = noiseValue;
                    }
                }
            }
        }

        public static void ReduceNoiseCsharp(
            byte[] inputBuffer,
            byte[] outputBuffer,
            int width,
            int height,
            int stride,
            int startY,
            int endY)
        {
            byte[] window = new byte[9];

            int yStart = Math.Max(1, startY);
            int yEnd = Math.Min(height - 1, endY);

            for (int y = yStart; y < yEnd; y++)
            {
                int rowOffset = y * stride;

                for (int x = 1; x < width - 1; x++)
                {
                    int pixelOffset = rowOffset + (x * 3);

                    for (int c = 0; c < 3; c++)
                    {
                        int center = pixelOffset + c;

                        window[0] = inputBuffer[center - stride - 3];
                        window[1] = inputBuffer[center - stride];
                        window[2] = inputBuffer[center - stride + 3];
                        window[3] = inputBuffer[center - 3];
                        window[4] = inputBuffer[center];
                        window[5] = inputBuffer[center + 3];
                        window[6] = inputBuffer[center + stride - 3];
                        window[7] = inputBuffer[center + stride];
                        window[8] = inputBuffer[center + stride + 3];

                        Array.Sort(window);
                        outputBuffer[center] = window[4];
                    }
                }
            }
        }
    }
}
