using System.Runtime.CompilerServices;

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Provides conversions from 32-bit signed integers to 16-bit unsigned integers.
    /// </summary>
    internal static class U16
    {
        /// <summary>
        ///     Converts a 32-bit signed integer to a 16-bit unsigned integer using an unchecked conversion.
        /// </summary>
        /// <param name="value">The value to convert.</param>
        /// <returns>The converted value.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ushort FromI32Unchecked(int value) => unchecked((ushort)value);
    }
}