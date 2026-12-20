using System.Runtime.InteropServices;

#pragma warning disable CS8981 // The type name only contains lower-cased ascii characters. Such names may become reserved for the language.

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Represents a scatter/gather buffer used with sendmsg/recvmsg on Unix-like systems.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    internal readonly unsafe struct iovec
    {
        /// <summary>
        ///     Pointer to the data buffer.
        /// </summary>
        public readonly void* iov_base;

        /// <summary>
        ///     The length of the data buffer in bytes.
        /// </summary>
        public readonly nuint iov_len;

        /// <summary>
        ///     Initializes a new instance from an already prepared native buffer descriptor.
        /// </summary>
        /// <param name="iovBase">Pointer to the data buffer.</param>
        /// <param name="iovLen">The length of the buffer in bytes.</param>
        private iovec(void* iovBase, nuint iovLen)
        {
            iov_base = iovBase;
            iov_len = iovLen;
        }

        /// <summary>
        ///     Creates a native scatter/gather buffer descriptor from an external buffer.
        /// </summary>
        /// <param name="iovBase">Pointer to the data buffer.</param>
        /// <param name="iovLen">The length of the buffer in bytes.</param>
        /// <returns>A descriptor for the specified buffer.</returns>
        public static iovec From(void* iovBase, nuint iovLen) => new(iovBase, iovLen);
    }
}