using System;
using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Provides unaligned read and write operations for primitive values in byte memory with a specific endianness.
    /// </summary>
    internal static class BinaryPrimitivesHelpers
    {
        /// <summary>
        ///     Writes a <see cref="UInt16" /> to the beginning of the span in big-endian order.
        /// </summary>
        /// <param name="destination">
        ///     The byte span to write to.
        ///     It must contain at least 2 bytes.
        /// </param>
        /// <param name="value">The value to write.</param>
        /// <remarks>
        ///     The bytes are written as big-endian on every platform, and the write does not require
        ///     alignment. The length of <paramref name="destination" /> is not validated; if the span is shorter
        ///     than 2 bytes, the write extends past the span, which is undefined behavior and may fault.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void WriteU16Be(Span<byte> destination, ushort value)
        {
            if (BitConverter.IsLittleEndian)
                value = BinaryPrimitives.ReverseEndianness(value);

            Unsafe.WriteUnaligned(ref MemoryMarshal.GetReference(destination), value);
        }

        /// <summary>
        ///     Writes a <see cref="UInt32" /> to the beginning of the span in big-endian order.
        /// </summary>
        /// <param name="destination">
        ///     The byte span to write to.
        ///     It must contain at least 4 bytes.
        /// </param>
        /// <param name="value">The value to write.</param>
        /// <remarks>
        ///     The bytes are written as big-endian on every platform, and the write does not require
        ///     alignment. The length of <paramref name="destination" /> is not validated; if the span is shorter
        ///     than 4 bytes, the write extends past the span, which is undefined behavior and may fault.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void WriteU32Be(Span<byte> destination, uint value)
        {
            if (BitConverter.IsLittleEndian)
                value = BinaryPrimitives.ReverseEndianness(value);

            Unsafe.WriteUnaligned(ref MemoryMarshal.GetReference(destination), value);
        }

        /// <summary>
        ///     Reads a <see cref="UInt16" /> from the beginning of the span in big-endian order.
        /// </summary>
        /// <param name="source">
        ///     The byte span to read from.
        ///     It must contain at least 2 bytes.
        /// </param>
        /// <returns>The value read in big-endian order.</returns>
        /// <remarks>
        ///     The bytes are interpreted as big-endian on every platform, and the read does not require
        ///     alignment. The length of <paramref name="source" /> is not validated; if the span is shorter
        ///     than 2 bytes, the read extends past the span, which is undefined behavior and may fault.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ushort ReadU16Be(ReadOnlySpan<byte> source)
        {
            var result = Unsafe.ReadUnaligned<ushort>(ref MemoryMarshal.GetReference(source));
            if (BitConverter.IsLittleEndian)
                result = BinaryPrimitives.ReverseEndianness(result);

            return result;
        }

        /// <summary>
        ///     Reads an <see cref="Int32" /> from the beginning of the span in big-endian order.
        /// </summary>
        /// <param name="source">
        ///     The byte span to read from.
        ///     It must contain at least 4 bytes.
        /// </param>
        /// <returns>The value read in big-endian order.</returns>
        /// <remarks>
        ///     The bytes are interpreted as big-endian on every platform, and the read does not require
        ///     alignment. The length of <paramref name="source" /> is not validated; if the span is shorter
        ///     than 4 bytes, the read extends past the span, which is undefined behavior and may fault.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int ReadI32Be(ReadOnlySpan<byte> source)
        {
            var result = Unsafe.ReadUnaligned<int>(ref MemoryMarshal.GetReference(source));
            if (BitConverter.IsLittleEndian)
                result = BinaryPrimitives.ReverseEndianness(result);

            return result;
        }

        /// <summary>
        ///     Reads a <see cref="UInt32" /> from the specified byte offset in little-endian order.
        /// </summary>
        /// <param name="source">
        ///     The byte span to read from.
        ///     It must contain at least 4 bytes starting at <paramref name="start" />.
        /// </param>
        /// <param name="start">The zero-based byte offset of the value to read.</param>
        /// <returns>The value read in little-endian order.</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     Thrown when <paramref name="start" /> is negative.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     Thrown when <paramref name="start" /> is greater than the length of <paramref name="source" />.
        /// </exception>
        /// <remarks>
        ///     The bytes are interpreted as little-endian on every platform, and the read does not require
        ///     alignment. Only <paramref name="start" /> is validated when slicing; the remaining length is not
        ///     checked. If the span ends before 4 bytes have been read, the read extends past the span, which is
        ///     undefined behavior and may fault.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint ReadU32Le(ReadOnlySpan<byte> source, int start) => ReadU32Le(ref MemoryMarshal.GetReference(source.Slice(start)));

        /// <summary>
        ///     Reads a <see cref="UInt64" /> from the specified byte offset in little-endian order.
        /// </summary>
        /// <param name="source">
        ///     The byte span to read from.
        ///     It must contain at least 8 bytes starting at <paramref name="start" />.
        /// </param>
        /// <param name="start">The zero-based byte offset of the value to read.</param>
        /// <returns>The value read in little-endian order.</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     Thrown when <paramref name="start" /> is negative.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     Thrown when <paramref name="start" /> is greater than the length of <paramref name="source" />.
        /// </exception>
        /// <remarks>
        ///     The bytes are interpreted as little-endian on every platform, and the read does not require
        ///     alignment. Only <paramref name="start" /> is validated when slicing; the remaining length is not
        ///     checked. If the span ends before 8 bytes have been read, the read extends past the span, which is
        ///     undefined behavior and may fault.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ulong ReadU64Le(ReadOnlySpan<byte> source, int start) => ReadU64Le(ref MemoryMarshal.GetReference(source.Slice(start)));

        /// <summary>
        ///     Reads an unaligned <see cref="UInt32" /> in little-endian order.
        /// </summary>
        /// <param name="source">The first of 4 readable bytes.</param>
        /// <returns>The value read in little-endian order.</returns>
        /// <remarks>
        ///     The read does not require alignment. The source is not validated, so callers must ensure that at
        ///     least 4 readable bytes are available. Otherwise, the result is undefined and the read may fault.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint ReadU32Le(ref byte source)
        {
            var result = Unsafe.ReadUnaligned<uint>(ref source);
            if (BitConverter.IsLittleEndian)
                return result;

            return BinaryPrimitives.ReverseEndianness(result);
        }

        /// <summary>
        ///     Reads an unaligned <see cref="UInt64" /> in little-endian order.
        /// </summary>
        /// <param name="source">The first of 8 readable bytes.</param>
        /// <returns>The value read in little-endian order.</returns>
        /// <remarks>
        ///     The read does not require alignment. The source is not validated, so callers must ensure that at
        ///     least 8 readable bytes are available. Otherwise, the result is undefined and the read may fault.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ulong ReadU64Le(ref byte source)
        {
            var result = Unsafe.ReadUnaligned<ulong>(ref source);
            if (BitConverter.IsLittleEndian)
                return result;

            return BinaryPrimitives.ReverseEndianness(result);
        }
    }
}