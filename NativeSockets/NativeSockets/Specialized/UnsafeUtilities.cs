using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Provides low-level helpers for copying, filling, comparing, and aligning unmanaged memory.
    /// </summary>
    internal static unsafe class UnsafeUtilities
    {
        /// <summary>
        ///     Copies a block of bytes to the destination address.
        /// </summary>
        /// <param name="destination">A reference to the first byte of the destination memory.</param>
        /// <param name="source">A reference to the first byte of the source memory.</param>
        /// <param name="byteCount">The number of bytes to copy.</param>
        /// <remarks>
        ///     <list type="bullet">
        ///         <item>
        ///             <description>
        ///                 The source and destination ranges must not overlap; use <see cref="Move" /> to copy
        ///                 between overlapping ranges.
        ///             </description>
        ///         </item>
        ///         <item>
        ///             <description>
        ///                 This method performs no bounds validation; callers must ensure that
        ///                 <paramref name="source" /> refers to a readable block of at least
        ///                 <paramref name="byteCount" /> bytes and that <paramref name="destination" />
        ///                 refers to a writable block of at least <paramref name="byteCount" /> bytes.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Copy(ref byte destination, [MustNotSelfAlias] ref byte source, nuint byteCount)
        {
            if (!Environment.Is64BitProcess || byteCount <= Usize.FromU32Unchecked(uint.MaxValue))
            {
                Unsafe.CopyBlockUnaligned(ref destination, ref source, U32.FromUsizeUnchecked(byteCount));
                return;
            }

            Move(ref destination, ref source, byteCount);
        }

        /// <summary>
        ///     Copies a block of bytes to the destination address, allowing the
        ///     source and destination ranges to overlap.
        /// </summary>
        /// <param name="destination">A reference to the first byte of the destination memory.</param>
        /// <param name="source">A reference to the first byte of the source memory.</param>
        /// <param name="byteCount">The number of bytes to copy.</param>
        /// <remarks>
        ///     This method performs no bounds validation; callers must ensure that
        ///     <paramref name="source" /> refers to a readable block of at least
        ///     <paramref name="byteCount" /> bytes and that <paramref name="destination" />
        ///     refers to a writable block of at least <paramref name="byteCount" /> bytes.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Move(ref byte destination, ref byte source, nuint byteCount)
        {
            fixed (void* pinnedDestination = &destination)
            {
                fixed (void* pinnedSource = &source)
                {
#if NET7_0_OR_GREATER
                    NativeMemory.Copy(pinnedSource, pinnedDestination, byteCount);
#else
                    Buffer.MemoryCopy(pinnedSource, pinnedDestination, U64.FromUsizeUnchecked(byteCount), U64.FromUsizeUnchecked(byteCount));
#endif
                }
            }
        }

        /// <summary>
        ///     Initializes a block of memory at the given location with the given value.
        /// </summary>
        /// <param name="startAddress">A reference to the first byte of the memory to initialize.</param>
        /// <param name="value">The value to assign to each byte.</param>
        /// <param name="byteCount">The number of bytes to initialize.</param>
        /// <remarks>
        ///     This method performs no bounds validation; callers must ensure that <paramref name="startAddress" />
        ///     refers to a writable block of at least <paramref name="byteCount" /> bytes.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Set(ref byte startAddress, byte value, nuint byteCount)
        {
#if NET7_0_OR_GREATER
            fixed (void* pinnedStartAddress = &startAddress)
            {
                NativeMemory.Fill(pinnedStartAddress, byteCount, value);
            }
#else
            for (uint count; byteCount > Usize.FromI32Unchecked(0); byteCount = byteCount.WrappingSub(Usize.FromU32Unchecked(count)), startAddress = ref Unsafe.AddByteOffset(ref startAddress, Isize.FromU32Unchecked(count)))
            {
                count = byteCount > Usize.FromU32Unchecked(uint.MaxValue) ? uint.MaxValue : U32.FromUsizeUnchecked(byteCount);
                Unsafe.InitBlockUnaligned(ref startAddress, value, count);
            }
#endif
        }

        /// <summary>
        ///     Gets the alignment, in bytes, of the specified unmanaged type.
        /// </summary>
        /// <typeparam name="T">The unmanaged type whose alignment is to be determined.</typeparam>
        /// <returns>The alignment, in bytes, of type <typeparamref name="T" />.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static nuint AlignOf<T>() where T : unmanaged
#if NET9_0_OR_GREATER
            , allows ref struct
#endif
            => Usize.FromI32Unchecked(Unsafe.SizeOf<AlignOfHelper1<T>>().WrappingSub(Unsafe.SizeOf<AlignOfHelper2<T>>()));

        /// <summary>
        ///     Determines whether the specified unmanaged type <typeparamref name="T" /> is
        ///     naturally aligned, meaning its size is a multiple of its alignment requirement.
        /// </summary>
        /// <typeparam name="T">The unmanaged type to check for alignment.</typeparam>
        /// <returns>
        ///     <see langword="true" /> if the size of <typeparamref name="T" /> is
        ///     a multiple of its alignment; otherwise, <see langword="false" />.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsAligned<T>() where T : unmanaged
#if NET9_0_OR_GREATER
            , allows ref struct
#endif
            => (Usize.FromI32Unchecked(Unsafe.SizeOf<T>()) & AlignOf<T>().WrappingSub(Usize.FromI32Unchecked(1))) == Usize.FromI32Unchecked(0);

        /// <summary>
        ///     Helper structure for calculating type alignment.
        /// </summary>
        /// <typeparam name="T">The unmanaged type being measured.</typeparam>
        [StructLayout(LayoutKind.Sequential)]
        private readonly
#if NET9_0_OR_GREATER
            ref
#endif
            struct AlignOfHelper1<T> where T : unmanaged
#if NET9_0_OR_GREATER
            , allows ref struct
#endif
        {
            /// <summary>
            ///     Padding byte used for alignment calculation.
            /// </summary>
            private readonly byte _dummy;

            /// <summary>
            ///     The typed data used for alignment measurement.
            /// </summary>
            private readonly T _data;
        }

        /// <summary>
        ///     Helper structure for calculating the padded size of a type.
        /// </summary>
        /// <typeparam name="T">The unmanaged type being measured.</typeparam>
        [StructLayout(LayoutKind.Sequential)]
        private readonly
#if NET9_0_OR_GREATER
            ref
#endif
            struct AlignOfHelper2<T> where T : unmanaged
#if NET9_0_OR_GREATER
            , allows ref struct
#endif
        {
            /// <summary>
            ///     The typed data used for padded size measurement.
            /// </summary>
            private readonly T _data;
        }
    }
}