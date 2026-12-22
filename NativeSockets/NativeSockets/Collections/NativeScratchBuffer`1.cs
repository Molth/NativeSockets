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
        ///     Creates a scoped array with the specified number of elements.
        /// </summary>
        /// <param name="buffer">
        ///     An optional pre-allocated span that can be used as storage. If the span is shorter
        ///     than <paramref name="length" />, the instance will allocate its own memory. If
        ///     the span is long enough, it will be used directly without additional allocation.
        /// </param>
        /// <param name="length">The number of elements in the scoped array.</param>
        /// <returns>A scoped array using the supplied storage or newly allocated storage.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="length" /> is negative.</exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NativeScratchBuffer<T> CreateOrFrom([MustBePinned] Span<T> buffer, int length)
        {
            ThrowHelpers.ThrowIfNegative(length, ExceptionArgument.length);
            var shouldAllocate = buffer.Length < length;
            var ptr = !shouldAllocate ? UnsafeHelpers.AsPointer(ref MemoryMarshal.GetReference(buffer)) : NativeMemoryAllocator.AlignedAlloc<T>(Usize.FromI32Unchecked(length));
            return new NativeScratchBuffer<T>(ptr, length, shouldAllocate);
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