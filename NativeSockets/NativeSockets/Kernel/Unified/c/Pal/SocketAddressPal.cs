using System;
using System.Net;
using System.Runtime.CompilerServices;

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Provides methods for <see cref="SocketAddress" />.
    /// </summary>
    internal static class SocketAddressPal
    {
        /// <summary>
        ///     Copies raw address data from a byte span into a <see cref="SocketAddress" />. The
        ///     first two bytes of both buffers are skipped.
        /// </summary>
        /// <param name="destination">The destination <see cref="SocketAddress" /> to populate.</param>
        /// <param name="source">The source byte span containing the raw address data.</param>
        /// <param name="size">
        ///     The exclusive end offset of the copied range, in bytes. It must be at least
        ///     <c>2</c> and no greater than the size of either buffer.
        /// </param>
        /// <exception cref="NullReferenceException">
        ///     Thrown when <paramref name="destination" /> is null in builds targeting .NET 8 or later.
        /// </exception>
        /// <exception cref="NullReferenceException">
        ///     Thrown when <paramref name="destination" /> is null and <paramref name="size" /> is greater than <c>2</c>
        ///     in builds targeting .NET Standard 2.1 or .NET 5 through .NET 7.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     Thrown when <paramref name="size" /> is less than <c>2</c> in builds targeting .NET 8 or later.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     Thrown when <paramref name="size" /> exceeds the size of <paramref name="source" /> in builds targeting .NET 8 or
        ///     later.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     Thrown when <paramref name="size" /> exceeds <c>destination.Buffer.Length</c> in builds targeting .NET 8 or later.
        /// </exception>
        /// <exception cref="IndexOutOfRangeException">
        ///     Thrown when <paramref name="size" /> is greater than <c>2</c> and exceeds the size of
        ///     <paramref name="source" /> in builds targeting .NET Standard 2.1 or .NET 5 through .NET 7.
        /// </exception>
        /// <exception cref="IndexOutOfRangeException">
        ///     Thrown when <paramref name="size" /> is greater than <c>2</c> and exceeds the size of
        ///     <paramref name="destination" /> in builds targeting .NET Standard 2.1 or .NET 5 through .NET 7.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void CopyToSocketAddressWithoutFamily(SocketAddress destination, ReadOnlySpan<byte> source, int size)
        {
#if NET8_0_OR_GREATER
            source.Slice(2, size.WrappingSub(2)).CopyTo(destination.Buffer.Span.Slice(2, size.WrappingSub(2)));
#else
            for (var i = 2; i < size; i = i.WrappingAdd(1))
                destination[i] = source[i];
#endif
        }

        /// <summary>
        ///     Copies raw address data from a <see cref="SocketAddress" /> into a byte span. The
        ///     first two bytes of both buffers are skipped.
        /// </summary>
        /// <param name="destination">The destination byte span to receive the raw address data.</param>
        /// <param name="source">The source <see cref="SocketAddress" /> containing the address data.</param>
        /// <param name="size">
        ///     The exclusive end offset of the copied range, in bytes. It must be at least
        ///     <c>2</c> and no greater than the size of either buffer.
        /// </param>
        /// <exception cref="NullReferenceException">
        ///     Thrown when <paramref name="source" /> is null in builds targeting .NET 8 or later.
        /// </exception>
        /// <exception cref="NullReferenceException">
        ///     Thrown when <paramref name="source" /> is null and <paramref name="size" /> is greater than <c>2</c>
        ///     in builds targeting .NET Standard 2.1 or .NET 5 through .NET 7.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     Thrown when <paramref name="size" /> is less than <c>2</c> in builds targeting .NET 8 or later.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     Thrown when <paramref name="size" /> exceeds <c>source.Buffer.Length</c> in builds targeting .NET 8 or later.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     Thrown when <paramref name="size" /> exceeds the size of <paramref name="destination" /> in builds targeting .NET 8
        ///     or later.
        /// </exception>
        /// <exception cref="IndexOutOfRangeException">
        ///     Thrown when <paramref name="size" /> is greater than <c>2</c> and exceeds the size of
        ///     <paramref name="source" /> in builds targeting .NET Standard 2.1 or .NET 5 through .NET 7.
        /// </exception>
        /// <exception cref="IndexOutOfRangeException">
        ///     Thrown when <paramref name="size" /> is greater than <c>2</c> and exceeds the size of
        ///     <paramref name="destination" /> in builds targeting .NET Standard 2.1 or .NET 5 through .NET 7.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void CopyToBytesWithoutFamily(Span<byte> destination, SocketAddress source, int size)
        {
#if NET8_0_OR_GREATER
            source.Buffer.Span.Slice(2, size.WrappingSub(2)).CopyTo(destination.Slice(2, size.WrappingSub(2)));
#else
            for (var i = 2; i < size; i = i.WrappingAdd(1))
                destination[i] = source[i];
#endif
        }
    }
}