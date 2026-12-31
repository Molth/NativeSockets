using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Represents a contiguous region of arbitrary native memory.
    /// </summary>
    /// <typeparam name="T">The unmanaged element type.</typeparam>
    [StructLayout(LayoutKind.Sequential)]
    internal readonly unsafe struct NativeScratchBuffer<T> : IIsCreated, IDisposable, IEquatable<NativeScratchBuffer<T>> where T : unmanaged
    {
        /// <summary>
        ///     A pointer to the underlying buffer.
        /// </summary>
        private readonly T* _buffer;

        /// <summary>
        ///     The number of elements in the buffer.
        /// </summary>
        private readonly int _length;

        /// <summary>
        ///     Indicates whether the memory buffer was allocated by this instance. <see langword="true" /> if the
        ///     instance allocated its own memory; <see langword="false" /> if the buffer was provided by the caller.
        /// </summary>
        private readonly bool _allocated;

        /// <summary>
        ///     Initializes a new instance from an already prepared buffer, length, and ownership flag.
        /// </summary>
        /// <param name="buffer">Pointer to the existing native memory buffer.</param>
        /// <param name="length">The number of elements in the buffer.</param>
        /// <param name="allocated">
        ///     <see langword="true" /> if this instance allocated the buffer; otherwise, <see langword="false" />.
        /// </param>
        private NativeScratchBuffer(T* buffer, int length, bool allocated)
        {
            _buffer = buffer;
            _length = length;
            _allocated = allocated;
        }

        /// <summary>
        ///     Creates a scoped array that references the specified span.
        /// </summary>
        /// <param name="buffer">The span to wrap.</param>
        /// <returns>
        ///     A scoped array that references the memory of <paramref name="buffer" /> without taking ownership.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NativeScratchBuffer<T> From([MustBePinned] Span<T> buffer)
        {
            var ptr = UnsafeHelpers.AsPointer(ref MemoryMarshal.GetReference(buffer));
            return new NativeScratchBuffer<T>(ptr, buffer.Length, false);
        }

        /// <summary>
        ///     Creates a scoped array with the specified number of elements, using the natural
        ///     alignment of <typeparamref name="T" /> and without zero-initializing the allocated memory.
        /// </summary>
        /// <param name="length">The number of elements to allocate.</param>
        /// <returns>A newly allocated scoped array.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="length" /> is negative.</exception>
        /// <exception cref="OutOfMemoryException">Thrown when memory allocation fails.</exception>
        /// <exception cref="OverflowException">
        ///     Thrown when the byte count required for <paramref name="length" /> elements exceeds the maximum
        ///     native-sized unsigned integer on a 32-bit process.
        /// </exception>
        /// <exception cref="OverflowException">
        ///     Thrown when the required allocation size including alignment and allocation overhead exceeds the maximum
        ///     native-sized unsigned integer on a 32-bit process in the .NET Standard 2.1 or .NET 5 builds.
        /// </exception>
        /// <exception cref="OverflowException">
        ///     Thrown when the required allocation size including alignment and allocation overhead is representable as
        ///     a native-sized unsigned integer but exceeds the maximum native-sized signed integer on a 32-bit process
        ///     in the .NET Standard 2.1 or .NET 5 builds.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NativeScratchBuffer<T> Create(int length)
        {
            ThrowHelpers.ThrowIfNegative(length, ExceptionArgument.length);
            var ptr = NativeMemoryAllocator.AlignedAlloc<T>(Usize.FromI32Unchecked(length));
            return new NativeScratchBuffer<T>(ptr, length, true);
        }

        /// <summary>
        ///     Gets a value that indicates whether this has been allocated or initialized.
        /// </summary>
        public bool IsCreated => _buffer != null;

        /// <summary>
        ///     Gets a pointer to the underlying buffer.
        /// </summary>
        public T* Buffer => _buffer;

        /// <summary>
        ///     Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Dispose()
        {
            if (!_allocated)
                return;

            NativeMemoryAllocator.AlignedFree(_buffer);
        }

        /// <summary>
        ///     Creates a new span over the underlying buffer.
        /// </summary>
        /// <returns>A span over the elements in this scoped array.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Span<T> AsSpan() => MemoryMarshal.CreateSpan(ref Unsafe.AsRef<T>(_buffer), _length);

        /// <summary>
        ///     Indicates whether the current object is equal to another object.
        /// </summary>
        /// <param name="other">The value to compare with this instance.</param>
        /// <returns>
        ///     <see langword="true" /> if this instance is equal to
        ///     the other object; otherwise, <see langword="false" />.
        /// </returns>
        public bool Equals(NativeScratchBuffer<T> other) => NativeBitwise.Equals(ref Unsafe.AsRef(in this), ref other);

        /// <summary>
        ///     Indicates whether the current object is equal to another object.
        /// </summary>
        /// <param name="obj">The object to compare with this instance.</param>
        /// <returns>
        ///     <see langword="true" /> if this instance is equal to
        ///     the other object; otherwise, <see langword="false" />.
        /// </returns>
        public override bool Equals(object? obj) => obj is NativeScratchBuffer<T> other && other.Equals(this);

        /// <summary>
        ///     Returns the hash code for this instance.
        /// </summary>
        /// <returns>The hash code for this instance.</returns>
        public override int GetHashCode() => NativeHashCode.GetHashCode(this);

        /// <summary>
        ///     Indicates whether the current object is equal to another object.
        /// </summary>
        /// <param name="left">The first value to compare.</param>
        /// <param name="right">The second value to compare.</param>
        /// <returns>
        ///     <see langword="true" /> if this instance is equal to
        ///     the other object; otherwise, <see langword="false" />.
        /// </returns>
        public static bool operator ==(NativeScratchBuffer<T> left, NativeScratchBuffer<T> right) => left.Equals(right);

        /// <summary>
        ///     Indicates whether the current object is not equal to another object.
        /// </summary>
        /// <param name="left">The first value to compare.</param>
        /// <param name="right">The second value to compare.</param>
        /// <returns>
        ///     <see langword="true" /> if this instance is not equal to
        ///     the other object; otherwise, <see langword="false" />.
        /// </returns>
        public static bool operator !=(NativeScratchBuffer<T> left, NativeScratchBuffer<T> right) => !left.Equals(right);
    }
}