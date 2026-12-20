using System.Runtime.InteropServices;

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Represents a buffer used with Winsock scatter/gather operations (WSASend, WSARecv, etc.).
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    internal readonly unsafe struct WSABuffer
    {
        /// <summary>
        ///     The length of the buffer in bytes.
        /// </summary>
        public readonly nuint Length;

        /// <summary>
        ///     Pointer to the data buffer.
        /// </summary>
        public readonly void* Pointer;

        /// <summary>
        ///     Initializes a new instance from an already prepared native buffer descriptor.
        /// </summary>
        /// <param name="length">The length of the buffer in bytes.</param>
        /// <param name="pointer">Pointer to the buffer data.</param>
        private WSABuffer(nuint length, void* pointer)
        {
            Length = length;
            Pointer = pointer;
        }

        /// <summary>
        ///     Creates a native Winsock scatter/gather buffer descriptor from an external buffer.
        /// </summary>
        /// <param name="length">The length of the buffer in bytes.</param>
        /// <param name="pointer">Pointer to the buffer data.</param>
        /// <returns>A descriptor for the specified buffer.</returns>
        public static WSABuffer From(nuint length, void* pointer) => new(length, pointer);
    }
}