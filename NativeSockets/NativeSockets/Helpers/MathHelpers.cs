using System.Runtime.CompilerServices;

#if NET5_0_OR_GREATER
using System;
#endif

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Provides helper methods for mathematical operations.
    /// </summary>
    internal static class MathHelpers
    {
        /// <summary>
        ///     Produces the full product of two unsigned 64-bit numbers.
        /// </summary>
        /// <param name="a">The first number to multiply.</param>
        /// <param name="b">The second number to multiply.</param>
        /// <param name="low">The low 64-bit of the product of the specified numbers.</param>
        /// <returns>The high 64-bit of the product of the specified numbers.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ulong BigMul(ulong a, ulong b, out ulong low)
        {
#if NET5_0_OR_GREATER
            return Math.BigMul(a, b, out low);
#else
            var al = U32.FromU64Unchecked(a);
            var ah = U32.FromU64Unchecked(a >> 32);
            var bl = U32.FromU64Unchecked(b);
            var bh = U32.FromU64Unchecked(b >> 32);
            var mull = U64.FromU32Unchecked(al).WrappingMul(U64.FromU32Unchecked(bl));
            var t = U64.FromU32Unchecked(ah).WrappingMul(U64.FromU32Unchecked(bl)).WrappingAdd(mull >> 32);
            var tl = U64.FromU32Unchecked(al).WrappingMul(U64.FromU32Unchecked(bh)).WrappingAdd(U64.FromU32Unchecked(U32.FromU64Unchecked(t)));
            low = (tl << 32) | U64.FromU32Unchecked(U32.FromU64Unchecked(mull));
            return U64.FromU32Unchecked(ah).WrappingMul(U64.FromU32Unchecked(bh)).WrappingAdd(t >> 32).WrappingAdd(tl >> 32);
#endif
        }
    }
}