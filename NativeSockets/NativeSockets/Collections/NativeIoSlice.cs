using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Represents a contiguous region of arbitrary native memory.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public readonly unsafe struct NativeIoSlice : IIsCreated, IDisposable, IEquatable<NativeIoSlice>
    {
        /// <summary>
        ///     A pointer to the underlying buffer.
        /// </summary>
        private readonly void* _buffer;

        /// <summary>
        ///     The length of the slice in bytes.
        /// </summary>
        private readonly nuint _length;

        /// <summary>
        ///     Initializes a new instance from an already prepared buffer and length.
        /// </summary>
        /// <param name="buffer">A pointer to the existing native memory buffer.</param>
        /// <param name="length">The number of bytes in the buffer.</param>
        private NativeIoSlice(void* buffer, nuint length)
        {
            _buffer = buffer;
            _length = length;
        }

        /// <summary>
        ///     Allocates a slice with the specified number of bytes, using the natural
        ///     alignment of byte and without zero-initializing the allocated memory.
        /// </summary>
        /// <param name="length">The number of bytes to allocate.</param>
        /// <returns>A newly allocated slice.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="length" /> is negative.</exception>
        /// <exception cref="OutOfMemoryException">Thrown when memory allocation fails.</exception>
        /// <exception cref="OverflowException">
        ///     Thrown when the required allocation size including alignment and allocation overhead exceeds the maximum
        ///     native-sized signed integer on a 32-bit process in the .NET Standard 2.1 or .NET 5 builds.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NativeIoSlice Create(int length)
        {
            ThrowHelpers.ThrowIfNegative(length, ExceptionArgument.length);
            var size = Usize.FromI32Unchecked(length);
            return new NativeIoSlice(NativeMemoryAllocator.AlignedAlloc<byte>(size), size);
        }

        /// <summary>
        ///     Allocates a slice with the specified number of bytes, using the
        ///     natural alignment of byte and optionally zero-initializing the memory.
        /// </summary>
        /// <param name="length">The number of bytes to allocate.</param>
        /// <param name="zeroed">
        ///     <see langword="true" /> to zero-initialize the allocated
        ///     memory; otherwise, the memory content is undefined.
        /// </param>
        /// <returns>A newly allocated slice.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="length" /> is negative.</exception>
        /// <exception cref="OutOfMemoryException">Thrown when memory allocation fails.</exception>
        /// <exception cref="OverflowException">
        ///     Thrown when the required allocation size including alignment and allocation overhead exceeds the maximum
        ///     native-sized signed integer on a 32-bit process in the .NET Standard 2.1 or .NET 5 builds.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NativeIoSlice Create(int length, bool zeroed)
        {
            ThrowHelpers.ThrowIfNegative(length, ExceptionArgument.length);
            var size = Usize.FromI32Unchecked(length);
            var buffer = zeroed ? NativeMemoryAllocator.AlignedAllocZeroed<byte>(size) : NativeMemoryAllocator.AlignedAlloc<byte>(size);
            return new NativeIoSlice(buffer, size);
        }

        /// <summary>
        ///     Creates a slice that wraps an existing native memory buffer.
        /// </summary>
        /// <param name="buffer">The native buffer to wrap.</param>
        /// <param name="length">The number of bytes in the buffer.</param>
        /// <returns>
        ///     A slice that wraps <paramref name="buffer" /> and has <paramref name="length" /> bytes.
        /// </returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="length" /> is negative.</exception>
        /// <remarks>
        ///     The returned slice owns <paramref name="buffer" />: disposing it releases
        ///     the buffer, which must therefore come from a compatible aligned allocation.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NativeIoSlice From(void* buffer, int length)
        {
            ThrowHelpers.ThrowIfNegative(length, ExceptionArgument.length);
            return new NativeIoSlice(buffer, Usize.FromI32Unchecked(length));
        }

        /// <summary>
        ///     Creates a slice that wraps an existing native memory buffer.
        /// </summary>
        /// <param name="buffer">The native buffer to wrap.</param>
        /// <returns>
        ///     A slice that wraps <paramref name="buffer" />.
        /// </returns>
        /// <remarks>
        ///     The returned slice owns <paramref name="buffer" />: disposing it releases
        ///     the buffer, which must therefore come from a compatible aligned allocation.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NativeIoSlice From([MustBePinned] Span<byte> buffer) => From(Unsafe.AsPointer(ref MemoryMarshal.GetReference(buffer)), buffer.Length);

        /// <summary>
        ///     Gets a value that indicates whether this has been allocated or initialized.
        /// </summary>
        public bool IsCreated => _buffer != null;

        /// <summary>
        ///     Gets a value that indicates whether this is empty.
        /// </summary>
        public bool IsEmpty => _length == Usize.FromI32Unchecked(0);

        /// <summary>
        ///     Gets a pointer to the underlying buffer.
        /// </summary>
        public void* Buffer => _buffer;

        /// <summary>
        ///     Gets the length of the slice in bytes.
        /// </summary>
        public int Length => I32.FromUsizeUnchecked(_length);

        /// <summary>
        ///     Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Dispose() => NativeMemoryAllocator.AlignedFree(_buffer);

        /// <summary>
        ///     Creates a new span over the underlying buffer.
        /// </summary>
        /// <returns>A span over all bytes in this slice.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Span<byte> AsSpan() => MemoryMarshal.CreateSpan(ref Unsafe.AsRef<byte>(_buffer), Length);

        /// <summary>
        ///     Creates a new read-only span over the underlying buffer.
        /// </summary>
        /// <returns>A read-only span over all bytes in this slice.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ReadOnlySpan<byte> AsReadOnlySpan() => MemoryMarshal.CreateReadOnlySpan(ref Unsafe.AsRef<byte>(_buffer), Length);

        /// <summary>
        ///     Indicates whether the current object is equal to another object.
        /// </summary>
        /// <param name="other">The value to compare with this instance.</param>
        /// <returns>
        ///     <see langword="true" /> if this instance is equal to
        ///     the other object; otherwise, <see langword="false" />.
        /// </returns>
        public bool Equals(NativeIoSlice other) => NativeBitwise.Equals(ref Unsafe.AsRef(in this), ref other);

        /// <summary>
        ///     Indicates whether the current object is equal to another object.
        /// </summary>
        /// <param name="obj">The object to compare with this instance.</param>
        /// <returns>
        ///     <see langword="true" /> if this instance is equal to
        ///     the other object; otherwise, <see langword="false" />.
        /// </returns>
        public override bool Equals(object? obj) => obj is NativeIoSlice other && other.Equals(this);

        /// <summary>
        ///     Returns the hash code for this instance.
        /// </summary>
        /// <returns>The hash code for this instance.</returns>
        public override int GetHashCode() => NativeHashCode.GetHashCode(this);

        /// <summary>
        ///     Returns the string representation of this instance.
        /// </summary>
        /// <returns>The string representation of this instance.</returns>
        public override string ToString() => "NativeIoSlice";

        /// <summary>
        ///     Indicates whether the current object is equal to another object.
        /// </summary>
        /// <param name="left">The first value to compare.</param>
        /// <param name="right">The second value to compare.</param>
        /// <returns>
        ///     <see langword="true" /> if this instance is equal to
        ///     the other object; otherwise, <see langword="false" />.
        /// </returns>
        public static bool operator ==(NativeIoSlice left, NativeIoSlice right) => left.Equals(right);

        /// <summary>
        ///     Indicates whether the current object is not equal to another object.
        /// </summary>
        /// <param name="left">The first value to compare.</param>
        /// <param name="right">The second value to compare.</param>
        /// <returns>
        ///     <see langword="true" /> if this instance is not equal to
        ///     the other object; otherwise, <see langword="false" />.
        /// </returns>
        public static bool operator !=(NativeIoSlice left, NativeIoSlice right) => !left.Equals(right);
    }
}