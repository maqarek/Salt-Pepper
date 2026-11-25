using System;
using System.Runtime.InteropServices;

namespace Salt_Pepper.Services
{
    internal static class NativeMethods
    {
        [DllImport("Asm.dll", CallingConvention = CallingConvention.Cdecl)]
        internal static extern void GenerateNoiseAsm(
            IntPtr buffer,
            int width,
            int stride,
            int noisePercent,
            int startY,
            int endY);

        [DllImport("Asm.dll", CallingConvention = CallingConvention.Cdecl)]
        internal static extern void ReduceNoiseAsm(
            IntPtr inputBuffer,
            IntPtr outputBuffer,
            int width,
            int height,
            int stride,
            int startY,
            int endY);
    }
}
