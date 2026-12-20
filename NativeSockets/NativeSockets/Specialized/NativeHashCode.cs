using System;
using System.Runtime.CompilerServices;

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Computes hash codes for unmanaged values and byte buffers.
    /// </summary>
    internal static class NativeHashCode
    {
        /// <summary>
        ///     Default seed value used for hash code calculation.
        /// </summary>
        private static readonly nuint DefaultSeed = NativeRandom.Next<nuint>();

        /// <summary>
        ///     Computes the hash code for the byte representation of the specified value.
        /// </summary>
        /// <param name="obj">The value to hash.</param>
        /// <typeparam name="T">The unmanaged type to hash.</typeparam>
        /// <returns>The hash code for <paramref name="obj" />.</returns>
        /// <remarks>
        ///     This method does not check whether <paramref name="obj" /> is a null reference. Passing a reference
        ///     such as the one returned by <see cref="Unsafe.NullRef{T}()" /> reads address zero, which is
        ///     undefined behavior; callers must verify the reference first.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int GetHashCode<T>(in T obj) where T : unmanaged
#if NET9_0_OR_GREATER
            , allows ref struct
#endif
            => GetHashCode(MemoryMarshalHelpers.AsReadOnlyBytes(ref Unsafe.AsRef(in obj)));

        /// <summary>
        ///     Computes the hash code for the specified bytes.
        /// </summary>
        /// <param name="buffer">The bytes to hash.</param>
        /// <returns>The hash code for the specified bytes.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int GetHashCode(ReadOnlySpan<byte> buffer)
        {
            if (!Environment.Is64BitProcess)
                return XxHash32.HashToU32(buffer, U32.FromUsizeUnchecked(DefaultSeed)).GetHashCode();

#if NET5_0_OR_GREATER
            if (FoldHash64.IsHardwareAccelerated)
                return FoldHash64.HashToU64(buffer, U64.FromUsizeUnchecked(DefaultSeed)).GetHashCode();
#endif

            return XxHash64.HashToU64(buffer, U64.FromUsizeUnchecked(DefaultSeed)).GetHashCode();
        }
    }
}