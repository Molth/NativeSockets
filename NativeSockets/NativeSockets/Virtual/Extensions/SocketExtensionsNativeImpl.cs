using System;
using System.Net.Sockets;

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Provides native socket extension operations backed by <see cref="NativeSocket" />.
    /// </summary>
    internal static unsafe class SocketExtensionsNativeImpl
    {
        /// <summary>
        ///     Polls a socket for pending events.
        /// </summary>
        /// <param name="socket">The socket.</param>
        /// <param name="microseconds">
        ///     The timeout in microseconds. Specify <c>0</c> to check immediately or <c>-1</c> to wait without a
        ///     timeout. On the Linux, Apple and FreeBSD native backends, a non-negative timeout is truncated to whole
        ///     milliseconds.
        /// </param>
        /// <param name="mode">The select mode.</param>
        /// <param name="status">
        ///     On success, <see langword="true" /> if the socket is ready for the requested mode;
        ///     otherwise, <see langword="false" />.
        /// </param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        /// <exception cref="NullReferenceException">Thrown if <paramref name="socket" /> is null.</exception>
        [return: MustBeUsed]
        public static SocketError Poll(Socket socket, int microseconds, SelectMode mode, out bool status) => NativeVirtualSocketPal.Poll(VirtualSocket.From(socket), microseconds, mode, out status);

        /// <summary>
        ///     Polls a socket for pending events.
        /// </summary>
        /// <param name="socket">The socket.</param>
        /// <param name="microseconds">
        ///     The timeout in microseconds. Specify <c>0</c> to check immediately or <c>-1</c> to wait without a
        ///     timeout. On the Linux, Apple and FreeBSD native backends, a non-negative timeout is truncated to whole
        ///     milliseconds.
        /// </param>
        /// <param name="inFlags">The polling flags to check.</param>
        /// <param name="outFlags">
        ///     On success, the flags for ready events, or <see cref="SelectModeFlags.None" />
        ///     if no requested events are ready.
        /// </param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        /// <exception cref="NullReferenceException">Thrown if <paramref name="socket" /> is null.</exception>
        [return: MustBeUsed]
        public static SocketError PollFlags(Socket socket, int microseconds, SelectModeFlags inFlags, out SelectModeFlags outFlags) => NativeVirtualSocketPal.PollFlags(VirtualSocket.From(socket), microseconds, inFlags, out outFlags);

        /// <summary>
        ///     Sends data to a socket address.
        /// </summary>
        /// <param name="socket">The socket.</param>
        /// <param name="buffer">The data buffer.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <param name="socketAddress">The destination <see cref="NativeSocketAddress" />.</param>
        /// <param name="socketError">When this method returns, contains the error code of the operation.</param>
        /// <returns>The number of bytes sent, or -1 on error.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        /// <exception cref="NullReferenceException">Thrown if <paramref name="socket" /> is null.</exception>
        /// <remarks>
        ///     Only the following flag value is honored:
        ///     <see cref="SocketFlags.DontRoute" />. Any other flags are silently ignored.
        /// </remarks>
        public static int SendTo(Socket socket, ReadOnlySpan<byte> buffer, SocketFlags socketFlags, in NativeSocketAddress socketAddress, [MustBeUsed] out SocketError socketError)
        {
            var result = NativeVirtualSocketPal.SendTo(VirtualSocket.From(socket), buffer, socketFlags, socketAddress);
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
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        /// <exception cref="NullReferenceException">Thrown if <paramref name="socket" /> is null.</exception>
        /// <remarks>
        ///     Only the following flag value is honored:
        ///     <see cref="SocketFlags.Peek" />. Any other flags are silently ignored.
        /// </remarks>
        public static int ReceiveFrom(Socket socket, Span<byte> buffer, SocketFlags socketFlags, out NativeSocketAddress socketAddress, [MustBeUsed] out SocketError socketError)
        {
            var result = NativeVirtualSocketPal.ReceiveFrom(VirtualSocket.From(socket), buffer, socketFlags, out socketAddress);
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
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        /// <exception cref="NullReferenceException">Thrown if <paramref name="socket" /> is null.</exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the native buffer descriptors on Windows and
        ///     <paramref name="buffers" /> contains more than <c>32</c> descriptors.
        /// </exception>
        /// <exception cref="OverflowException">
        ///     Thrown when the required native buffer descriptor allocation size overflows a signed native-sized
        ///     integer in the .NET Standard 2.1 or .NET 5 builds on 32-bit Windows and <paramref name="buffers" />
        ///     contains more than <c>32</c> descriptors.
        /// </exception>
        /// <remarks>
        ///     Only the following flag value is honored:
        ///     <see cref="SocketFlags.DontRoute" />. Any other flags are silently ignored.
        /// </remarks>
        public static int SendVectored(Socket socket, ReadOnlySpan<NativeIoSlice> buffers, SocketFlags socketFlags, [MustBeUsed] out SocketError socketError)
        {
            var result = NativeVirtualSocketPal.SendVectored(VirtualSocket.From(socket), buffers, socketFlags);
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
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        /// <exception cref="NullReferenceException">Thrown if <paramref name="socket" /> is null.</exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the native buffer descriptors on Windows and
        ///     <paramref name="buffers" /> contains more than <c>32</c> descriptors.
        /// </exception>
        /// <exception cref="OverflowException">
        ///     Thrown when the required native buffer descriptor allocation size overflows a signed native-sized
        ///     integer in the .NET Standard 2.1 or .NET 5 builds on 32-bit Windows and <paramref name="buffers" />
        ///     contains more than <c>32</c> descriptors.
        /// </exception>
        /// <remarks>
        ///     Only the following flag value is honored:
        ///     <see cref="SocketFlags.DontRoute" />. Any other flags are silently ignored.
        /// </remarks>
        public static int SendToVectored(Socket socket, ReadOnlySpan<NativeIoSlice> buffers, SocketFlags socketFlags, in NativeSocketAddress socketAddress, [MustBeUsed] out SocketError socketError)
        {
            var result = NativeVirtualSocketPal.SendToVectored(VirtualSocket.From(socket), buffers, socketFlags, socketAddress);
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
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        /// <exception cref="NullReferenceException">Thrown if <paramref name="socket" /> is null.</exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the native buffer descriptors on Windows and
        ///     <paramref name="buffers" /> contains more than <c>32</c> descriptors.
        /// </exception>
        /// <exception cref="OverflowException">
        ///     Thrown when the required native buffer descriptor allocation size overflows a signed native-sized
        ///     integer in the .NET Standard 2.1 or .NET 5 builds on 32-bit Windows and <paramref name="buffers" />
        ///     contains more than <c>32</c> descriptors.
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
        ///                 If the data was truncated, the returned value is <c>-1</c> and
        ///                 <paramref name="socketError" /> is <see cref="SocketError.MessageSize" />,
        ///                 even if the underlying operation succeeded.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        public static int ReceiveVectored(Socket socket, Span<NativeIoSlice> buffers, SocketFlags socketFlags, [MustBeUsed] out SocketError socketError)
        {
            var result = NativeVirtualSocketPal.ReceiveVectored(VirtualSocket.From(socket), buffers, socketFlags);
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
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        /// <exception cref="NullReferenceException">Thrown if <paramref name="socket" /> is null.</exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the native buffer descriptors on Windows and
        ///     <paramref name="buffers" /> contains more than <c>32</c> descriptors.
        /// </exception>
        /// <exception cref="OverflowException">
        ///     Thrown when the required native buffer descriptor allocation size overflows a signed native-sized
        ///     integer in the .NET Standard 2.1 or .NET 5 builds on 32-bit Windows and <paramref name="buffers" />
        ///     contains more than <c>32</c> descriptors.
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
        ///                 If the data was truncated, the returned value is <c>-1</c> and
        ///                 <paramref name="socketError" /> is <see cref="SocketError.MessageSize" />,
        ///                 even if the underlying operation succeeded.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        public static int ReceiveFromVectored(Socket socket, Span<NativeIoSlice> buffers, SocketFlags socketFlags, out NativeSocketAddress socketAddress, [MustBeUsed] out SocketError socketError)
        {
            var result = NativeVirtualSocketPal.ReceiveFromVectored(VirtualSocket.From(socket), buffers, socketFlags, out socketAddress);
            socketError = result.SocketError;
            return result.BytesTransferred;
        }

        /// <summary>
        ///     Gets the socket extensions implementation for this class.
        /// </summary>
        /// <returns>The <see cref="SocketExtensionsImpl" /> for the native implementation.</returns>
        public static SocketExtensionsImpl GetImpl()
        {
            SocketExtensionsImpl impl;
            impl.Poll = &Poll;
            impl.PollFlags = &PollFlags;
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