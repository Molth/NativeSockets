using System.Runtime.CompilerServices;

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Contains generic, low-level functionality for manipulating managed and unmanaged pointers.
    /// </summary>
    internal static unsafe class UnsafeHelpers
    {
        /// <summary>
        ///     Returns a pointer to the specified by-ref parameter.
        /// </summary>
        /// <param name="value">The value whose address to return.</param>
        /// <typeparam name="T">The type of the value to get a pointer to.</typeparam>
        /// <returns>A pointer to <paramref name="value" />.</returns>
        /// <remarks>
        ///     The returned pointer is not tracked by the garbage collector, so it is valid only while
        ///     <paramref name="value" /> refers to a location that is alive and is not relocated.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T* AsPointer<T>([MustBePinned] ref T value) where T : unmanaged => (T*)Unsafe.AsPointer(ref value);
    }
}