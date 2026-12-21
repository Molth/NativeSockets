using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Provides native library functions for Unix-based systems.
    /// </summary>
    internal static class UnixNativeLib
    {
        /// <summary>
        ///     Gets the last platform invoke error on the current thread.
        /// </summary>
        /// <returns>The last platform invoke error.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int _errno() => Marshal.GetLastWin32Error();

        /// <summary>
        ///     Converts a time duration in milliseconds to a <see cref="UnixTimeValue" /> structure.
        /// </summary>
        /// <param name="milliseconds">The duration in milliseconds.</param>
        /// <param name="socketTime">The <see cref="UnixTimeValue" /> structure to fill.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void MillisecondsToTimeValue(int milliseconds, ref UnixTimeValue socketTime)
        {
            const int millicnv = 1000;
            var quotient = milliseconds / millicnv;
            var remainder = milliseconds.WrappingSub(quotient.WrappingMul(millicnv));
            socketTime.Seconds = Isize.FromI32Unchecked(quotient);
            socketTime.Microseconds = Isize.FromI32Unchecked(remainder.WrappingMul(1000));
        }
    }
}