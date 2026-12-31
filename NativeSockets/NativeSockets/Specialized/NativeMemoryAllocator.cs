using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     This class contains methods that are mainly used to manage native memory.
    /// </summary>
    internal static unsafe class NativeMemoryAllocator
    {
        /// <summary>
        ///     Allocates aligned storage for unmanaged elements.
        /// </summary>
        /// <param name="elementCount">The count, in elements, of the block to allocate.</param>
        /// <typeparam name="T">The unmanaged element type of the block to allocate.</typeparam>
        /// <returns>A pointer to the allocated aligned block of memory.</returns>
        /// <exception cref="OverflowException">
        ///     Thrown when the byte count required for <paramref name="elementCount" /> elements exceeds the maximum native-sized
        ///     unsigned integer.
        /// </exception>
        /// <exception cref="OverflowException">
        ///     Thrown when the required allocation size including alignment and allocation overhead exceeds the maximum
        ///     native-sized unsigned integer in the .NET Standard 2.1 or .NET 5 builds.
        /// </exception>
        /// <exception cref="OverflowException">
        ///     Thrown when the required allocation size including alignment and allocation overhead is representable as
        ///     a native-sized unsigned integer but exceeds the maximum native-sized signed integer in the .NET Standard
        ///     2.1 or .NET 5 builds.
        /// </exception>
        /// <exception cref="OutOfMemoryException">Thrown when memory allocation fails.</exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T* AlignedAlloc<T>(nuint elementCount) where T : unmanaged
        {
            var byteCount = elementCount * Usize.FromI32Unchecked(Unsafe.SizeOf<T>());
            return (T*)AlignedAlloc(byteCount, UnsafeUtilities.AlignOf<T>());
        }

        /// <summary>
        ///     Allocates aligned storage for unmanaged elements and clears the requested bytes.
        /// </summary>
        /// <param name="elementCount">The count, in elements, of the block to allocate.</param>
        /// <typeparam name="T">The unmanaged element type of the block to allocate.</typeparam>
        /// <returns>A pointer to the allocated and zeroed aligned block of memory.</returns>
        /// <exception cref="OverflowException">
        ///     Thrown when the byte count required for <paramref name="elementCount" /> elements exceeds the maximum native-sized
        ///     unsigned integer.
        /// </exception>
        /// <exception cref="OverflowException">
        ///     Thrown when the required allocation size including alignment and allocation overhead exceeds the maximum
        ///     native-sized unsigned integer in the .NET Standard 2.1 or .NET 5 builds.
        /// </exception>
        /// <exception cref="OverflowException">
        ///     Thrown when the required allocation size including alignment and allocation overhead is representable as
        ///     a native-sized unsigned integer but exceeds the maximum native-sized signed integer in the .NET Standard
        ///     2.1 or .NET 5 builds.
        /// </exception>
        /// <exception cref="OutOfMemoryException">Thrown when memory allocation fails.</exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T* AlignedAllocZeroed<T>(nuint elementCount) where T : unmanaged
        {
            var byteCount = elementCount * Usize.FromI32Unchecked(Unsafe.SizeOf<T>());
            return (T*)AlignedAllocZeroed(byteCount, UnsafeUtilities.AlignOf<T>());
        }

        /// <summary>
        ///     Allocates an aligned block of memory of the specified size and alignment, in bytes.
        /// </summary>
        /// <param name="byteCount">The size, in bytes, of the block to allocate.</param>
        /// <param name="alignment">
        ///     The alignment, in bytes, of the block to allocate. This must be a power of <c>2</c>.
        /// </param>
        /// <returns>A pointer to the allocated aligned block of memory.</returns>
        /// <exception cref="ArgumentException">
        ///     Thrown when <paramref name="alignment" /> is not a power of two.
        /// </exception>
        /// <exception cref="OverflowException">
        ///     Thrown when the required allocation size including alignment and allocation overhead exceeds the maximum
        ///     native-sized unsigned integer in the .NET Standard 2.1 or .NET 5 builds.
        /// </exception>
        /// <exception cref="OverflowException">
        ///     Thrown when the required allocation size including alignment and allocation overhead is representable as
        ///     a native-sized unsigned integer but exceeds the maximum native-sized signed integer in the .NET Standard
        ///     2.1 or .NET 5 builds.
        /// </exception>
        /// <exception cref="OutOfMemoryException">Thrown when memory allocation fails.</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void* AlignedAlloc(nuint byteCount, nuint alignment)
        {
#if NET6_0_OR_GREATER
            return NativeMemory.AlignedAlloc(byteCount, alignment);
#else
            ThrowHelpers.ThrowIfAlignmentNotBePow2(alignment, ExceptionArgument.alignment);
            var byteOffset = alignment.WrappingAdd(Usize.FromI32Unchecked(Unsafe.SizeOf<nuint>()).WrappingSub(Usize.FromI32Unchecked(1)));
            var allocationSize = Isize.FromUsize(byteCount + byteOffset);
            var ptr = (void*)Usize.FromIsizeUnchecked(Marshal.AllocHGlobal(allocationSize));
            var result = (void*)(Usize.FromPtrUnchecked(ptr).WrappingAdd(byteOffset) & ~alignment.WrappingSub(Usize.FromI32Unchecked(1)));
            Unsafe.Subtract(ref Unsafe.AsRef<nuint>(result), 1) = Usize.FromPtrUnchecked(ptr);
            return result;
#endif
        }

        /// <summary>
        ///     Allocates and zeroes an aligned block of memory of the specified size and alignment, in bytes.
        /// </summary>
        /// <param name="byteCount">The size, in bytes, of the block to allocate.</param>
        /// <param name="alignment">
        ///     The alignment, in bytes, of the block to allocate. This must be a power of <c>2</c>.
        /// </param>
        /// <returns>A pointer to the allocated and zeroed aligned block of memory.</returns>
        /// <exception cref="ArgumentException">
        ///     Thrown when <paramref name="alignment" /> is not a power of two.
        /// </exception>
        /// <exception cref="OverflowException">
        ///     Thrown when the required allocation size including alignment and allocation overhead exceeds the maximum
        ///     native-sized unsigned integer in the .NET Standard 2.1 or .NET 5 builds.
        /// </exception>
        /// <exception cref="OverflowException">
        ///     Thrown when the required allocation size including alignment and allocation overhead is representable as
        ///     a native-sized unsigned integer but exceeds the maximum native-sized signed integer in the .NET Standard
        ///     2.1 or .NET 5 builds.
        /// </exception>
        /// <exception cref="OutOfMemoryException">Thrown when memory allocation fails.</exception>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void* AlignedAllocZeroed(nuint byteCount, nuint alignment)
        {
            var result = AlignedAlloc(byteCount, alignment);
            UnsafeUtilities.Set(ref Unsafe.AsRef<byte>(result), U8.FromI32Unchecked(0), byteCount);
            return result;
        }

        /// <summary>
        ///     Frees an aligned block of memory.
        /// </summary>
        /// <param name="ptr">A pointer to the aligned block of memory that should be freed.</param>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void AlignedFree(void* ptr)
        {
#if NET6_0_OR_GREATER
            NativeMemory.AlignedFree(ptr);
#else
            if (ptr == null)
                return;

            Marshal.FreeHGlobal(Isize.FromUsizeUnchecked(Unsafe.Subtract(ref Unsafe.AsRef<nuint>(ptr), 1)));
#endif
        }
    }
}