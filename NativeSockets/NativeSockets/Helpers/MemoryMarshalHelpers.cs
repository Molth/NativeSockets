using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Provides byte spans over unmanaged values.
    /// </summary>
    internal static class MemoryMarshalHelpers
    {
        /// <summary>
        ///     Casts to a Span of byte.
        /// </summary>
        /// <param name="value">The value to reinterpret as bytes.</param>
        /// <typeparam name="T">The type of the value to reinterpret as bytes.</typeparam>
        /// <returns>A span over the bytes that represent <paramref name="value" />.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Span<byte> AsBytes<T>(ref T value) where T : unmanaged
#if NET9_0_OR_GREATER
            , allows ref struct
#endif
            => MemoryMarshal.CreateSpan(ref Unsafe.As<T, byte>(ref value), Unsafe.SizeOf<T>());

        /// <summary>
        ///     Casts to a ReadOnlySpan of byte.
        /// </summary>
        /// <param name="value">The value to reinterpret as bytes.</param>
        /// <typeparam name="T">The type of the value to reinterpret as bytes.</typeparam>
        /// <returns>A read-only span over the bytes that represent <paramref name="value" />.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ReadOnlySpan<byte> AsReadOnlyBytes<T>(ref T value) where T : unmanaged
#if NET9_0_OR_GREATER
            , allows ref struct
#endif
            => MemoryMarshal.CreateReadOnlySpan(ref Unsafe.As<T, byte>(ref value), Unsafe.SizeOf<T>());
    }
}