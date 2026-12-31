using System;
using System.Net.Sockets;

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Provides managed socket extension operations backed by <see cref="Socket" />.
    /// </summary>
    internal static unsafe class SocketExtensionsManagedImpl
    {
        /// <summary>
        ///     Sends data to a socket address.
        /// </summary>
        /// <param name="socket">The socket.</param>
        /// <param name="buffer">The data buffer.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <param name="socketAddress">The destination <see cref="NativeSocketAddress" />.</param>
        /// <param name="socketError">When this method returns, contains the error code of the operation.</param>
        /// <returns>The number of bytes sent, or -1 on error.</returns>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the destination socket address and the address
        ///     family of <paramref name="socket" /> matches that of <paramref name="socketAddress" />.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the socket buffers in the .NET Standard 2.1
        ///     or .NET 5 builds and <paramref name="buffer" /> is non-empty and the address family of
        ///     <paramref name="socket" /> matches that of <paramref name="socketAddress" />.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while returning the socket buffer to the array pool in the .NET
        ///     Standard 2.1 or .NET 5 builds and <paramref name="buffer" /> is non-empty and the address family of
        ///     <paramref name="socket" /> matches that of <paramref name="socketAddress" />.
        /// </exception>
        /// <exception cref="NullReferenceException">Thrown if <paramref name="socket" /> is null.</exception>
        /// <remarks>
        ///     <list type="bullet">
        ///         <item>
        ///             <description>
        ///                 Only the following flag value is honored:
        ///                 <see cref="SocketFlags.DontRoute" />. Any other flags are silently ignored.
        ///             </description>
        ///         </item>
        ///         <item>
        ///             <description>
        ///                 Exceptions from the socket operation are caught and reported as the <see cref="SocketError" /> instead
        ///                 of being
        ///                 thrown.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        public static int SendTo(Socket socket, ReadOnlySpan<byte> buffer, SocketFlags socketFlags, in NativeSocketAddress socketAddress, [MustBeUsed] out SocketError socketError)
        {
            var result = ManagedVirtualSocketPalImpl.SendTo(socket, buffer, socketFlags, socketAddress);
            socketError = result.SocketError;
            return result.BytesTransferred;
        }

        /// <summary>
        ///     Receives data from a socket.
        /// </summary>
        /// <param name="socket">The socket.</param>
        /// <param name="buffer">The receive buffer.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <param name="socketAddress">
        ///     When this method returns successfully, contains the sender's
        ///     <see cref="NativeSocketAddress" />.
        /// </param>
        /// <param name="socketError">When this method returns, contains the error code of the operation.</param>
        /// <returns>The number of bytes received, or -1 on error.</returns>
        /// <exception cref="OutOfMemoryException">Thrown when memory allocation fails while preparing the receive socket address.</exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the socket buffers in the .NET Standard 2.1
        ///     or .NET 5 builds and <paramref name="buffer" /> is non-empty.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while returning the socket buffer to the array pool in the .NET
        ///     Standard 2.1 or .NET 5 builds and <paramref name="buffer" /> is non-empty.
        /// </exception>
        /// <exception cref="NullReferenceException">Thrown if <paramref name="socket" /> is null.</exception>
        /// <remarks>
        ///     <list type="bullet">
        ///         <item>
        ///             <description>
        ///                 Only the following flag value is honored:
        ///                 <see cref="SocketFlags.Peek" />. Any other flags are silently ignored.
        ///             </description>
        ///         </item>
        ///         <item>
        ///             <description>
        ///                 Exceptions from the socket operation are caught and reported as the <see cref="SocketError" /> instead
        ///                 of being
        ///                 thrown.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        public static int ReceiveFrom(Socket socket, Span<byte> buffer, SocketFlags socketFlags, out NativeSocketAddress socketAddress, [MustBeUsed] out SocketError socketError)
        {
            var result = ManagedVirtualSocketPalImpl.ReceiveFrom(socket, buffer, socketFlags, out socketAddress);
            socketError = result.SocketError;
            return result.BytesTransferred;
        }

        /// <summary>
        ///     Sends data from multiple buffers on a connected socket.
        /// </summary>
        /// <param name="socket">The socket.</param>
        /// <param name="buffers">The span of descriptors that reference the buffers containing the data to send.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <param name="socketError">When this method returns, contains the error code of the operation.</param>
        /// <returns>The number of bytes sent, or -1 on error.</returns>
        /// <exception cref="OverflowException">
        ///     Thrown when the combined byte length of <paramref name="buffers" /> exceeds <see cref="int.MaxValue" />.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the socket buffers and the combined byte length of
        ///     <paramref name="buffers" /> is positive and <paramref name="buffers" /> contains more than one
        ///     descriptor.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while returning the socket buffer to the array pool
        ///     and the combined byte length of <paramref name="buffers" /> is positive and <paramref name="buffers" />
        ///     contains more than one descriptor.
        /// </exception>
        /// <remarks>
        ///     <list type="bullet">
        ///         <item>
        ///             <description>
        ///                 Only the following flag value is honored:
        ///                 <see cref="SocketFlags.DontRoute" />. Any other flags are silently ignored.
        ///             </description>
        ///         </item>
        ///         <item>
        ///             <description>
        ///                 Exceptions from the socket operation are caught and reported as the <see cref="SocketError" /> instead
        ///                 of being
        ///                 thrown.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        public static int SendVectored(Socket socket, ReadOnlySpan<NativeIoSlice> buffers, SocketFlags socketFlags, [MustBeUsed] out SocketError socketError)
        {
            var result = ManagedVirtualSocketPalImpl.SendVectored(socket, buffers, socketFlags);
            socketError = result.SocketError;
            return result.BytesTransferred;
        }

        /// <summary>
        ///     Sends data from multiple buffers to a socket address.
        /// </summary>
        /// <param name="socket">The socket.</param>
        /// <param name="buffers">The span of descriptors that reference the buffers containing the data to send.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <param name="socketAddress">The destination <see cref="NativeSocketAddress" />.</param>
        /// <param name="socketError">When this method returns, contains the error code of the operation.</param>
        /// <returns>The number of bytes sent, or -1 on error.</returns>
        /// <exception cref="OverflowException">
        ///     Thrown when the combined byte length of <paramref name="buffers" /> exceeds <see cref="int.MaxValue" />
        ///     and the address family of <paramref name="socket" /> matches that of <paramref name="socketAddress" />.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the destination socket address and the address
        ///     family of <paramref name="socket" /> matches that of <paramref name="socketAddress" />.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the socket buffers and the combined byte length of
        ///     <paramref name="buffers" /> is positive and the address family of <paramref name="socket" /> matches
        ///     that of <paramref name="socketAddress" /> in builds targeting .NET Standard 2.1 or .NET 5.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the socket buffers and the combined byte length of
        ///     <paramref name="buffers" /> is positive and the address family of <paramref name="socket" /> matches
        ///     that of <paramref name="socketAddress" /> and <paramref name="buffers" /> contains more than one
        ///     descriptor in builds targeting .NET 6 or later.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while returning the socket buffer to the array pool
        ///     and the combined byte length of <paramref name="buffers" /> is positive and the address family of
        ///     <paramref name="socket" /> matches that of <paramref name="socketAddress" /> in builds targeting .NET
        ///     Standard 2.1 or .NET 5.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while returning the socket buffer to the array pool
        ///     and the combined byte length of <paramref name="buffers" /> is positive and the address family of
        ///     <paramref name="socket" /> matches that of <paramref name="socketAddress" /> and
        ///     <paramref name="buffers" /> contains more than one descriptor in builds targeting .NET 6 or later.
        /// </exception>
        /// <exception cref="NullReferenceException">Thrown if <paramref name="socket" /> is null.</exception>
        /// <remarks>
        ///     <list type="bullet">
        ///         <item>
        ///             <description>
        ///                 Only the following flag value is honored:
        ///                 <see cref="SocketFlags.DontRoute" />. Any other flags are silently ignored.
        ///             </description>
        ///         </item>
        ///         <item>
        ///             <description>
        ///                 Exceptions from the socket operation are caught and reported as the <see cref="SocketError" /> instead
        ///                 of being
        ///                 thrown.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        public static int SendToVectored(Socket socket, ReadOnlySpan<NativeIoSlice> buffers, SocketFlags socketFlags, in NativeSocketAddress socketAddress, [MustBeUsed] out SocketError socketError)
        {
            var result = ManagedVirtualSocketPalImpl.SendToVectored(socket, buffers, socketFlags, socketAddress);
            socketError = result.SocketError;
            return result.BytesTransferred;
        }

        /// <summary>
        ///     Receives data into multiple buffers on a connected socket.
        /// </summary>
        /// <param name="socket">The socket.</param>
        /// <param name="buffers">The span of descriptors that reference the buffers to receive data into.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <param name="socketError">When this method returns, contains the error code of the operation.</param>
        /// <returns>The number of bytes received, or -1 on error.</returns>
        /// <exception cref="OverflowException">
        ///     Thrown when the combined byte length of <paramref name="buffers" /> exceeds <see cref="int.MaxValue" />.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the socket buffers and the combined byte length of
        ///     <paramref name="buffers" /> is positive and <paramref name="buffers" /> contains more than one
        ///     descriptor.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while returning the socket buffer to the array pool
        ///     and the combined byte length of <paramref name="buffers" /> is positive and <paramref name="buffers" />
        ///     contains more than one descriptor.
        /// </exception>
        /// <remarks>
        ///     <list type="bullet">
        ///         <item>
        ///             <description>
        ///                 Only the following flag value is honored:
        ///                 <see cref="SocketFlags.Peek" />. Any other flags are silently ignored.
        ///             </description>
        ///         </item>
        ///         <item>
        ///             <description>
        ///                 Exceptions from the socket operation are caught and reported as the <see cref="SocketError" /> instead
        ///                 of being
        ///                 thrown.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        public static int ReceiveVectored(Socket socket, Span<NativeIoSlice> buffers, SocketFlags socketFlags, [MustBeUsed] out SocketError socketError)
        {
            var result = ManagedVirtualSocketPalImpl.ReceiveVectored(socket, buffers, socketFlags);
            socketError = result.SocketError;
            return result.BytesTransferred;
        }

        /// <summary>
        ///     Receives data into multiple buffers from a socket.
        /// </summary>
        /// <param name="socket">The socket.</param>
        /// <param name="buffers">The span of descriptors that reference the buffers to receive data into.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <param name="socketAddress">
        ///     When this method returns successfully, contains the sender's
        ///     <see cref="NativeSocketAddress" />.
        /// </param>
        /// <param name="socketError">When this method returns, contains the error code of the operation.</param>
        /// <returns>The number of bytes received, or -1 on error.</returns>
        /// <exception cref="OverflowException">
        ///     Thrown when the combined byte length of <paramref name="buffers" /> exceeds <see cref="int.MaxValue" />.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the receive socket address.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the socket buffers and the combined byte length of
        ///     <paramref name="buffers" /> is positive in builds targeting .NET Standard 2.1 or .NET 5.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the socket buffers and the combined byte length of
        ///     <paramref name="buffers" /> is positive and <paramref name="buffers" /> contains more than one
        ///     descriptor in builds targeting .NET 6 or later.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while returning the socket buffer to the array pool
        ///     and the combined byte length of <paramref name="buffers" /> is positive in builds targeting .NET
        ///     Standard 2.1 or .NET 5.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while returning the socket buffer to the array pool
        ///     and the combined byte length of <paramref name="buffers" /> is positive and <paramref name="buffers" />
        ///     contains more than one descriptor in builds targeting .NET 6 or later.
        /// </exception>
        /// <exception cref="NullReferenceException">Thrown if <paramref name="socket" /> is null.</exception>
        /// <remarks>
        ///     <list type="bullet">
        ///         <item>
        ///             <description>
        ///                 Only the following flag value is honored:
        ///                 <see cref="SocketFlags.Peek" />. Any other flags are silently ignored.
        ///             </description>
        ///         </item>
        ///         <item>
        ///             <description>
        ///                 Exceptions from the socket operation are caught and reported as the <see cref="SocketError" /> instead
        ///                 of being
        ///                 thrown.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        public static int ReceiveFromVectored(Socket socket, Span<NativeIoSlice> buffers, SocketFlags socketFlags, out NativeSocketAddress socketAddress, [MustBeUsed] out SocketError socketError)
        {
            var result = ManagedVirtualSocketPalImpl.ReceiveFromVectored(socket, buffers, socketFlags, out socketAddress);
            socketError = result.SocketError;
            return result.BytesTransferred;
        }

        /// <summary>
        ///     Gets the socket extensions implementation for this class.
        /// </summary>
        /// <returns>The <see cref="SocketExtensionsImpl" /> for the managed implementation.</returns>
        public static SocketExtensionsImpl GetImpl()
        {
            SocketExtensionsImpl impl;
            impl.Poll = &ManagedVirtualSocketPalImpl.Poll;
            impl.PollFlags = &ManagedVirtualSocketPalImpl.PollFlags;
            impl.SendTo = &SendTo;
            impl.ReceiveFrom = &ReceiveFrom;
            impl.SendVectored = &SendVectored;
            impl.SendToVectored = &SendToVectored;
            impl.ReceiveVectored = &ReceiveVectored;
            impl.ReceiveFromVectored = &ReceiveFromVectored;
            return impl;
        }
    }
}