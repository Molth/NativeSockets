using System;
using System.Net.Sockets;

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Provides native virtual socket operations backed by <see cref="NativeSocket" />.
    /// </summary>
    internal static unsafe class NativeVirtualSocketPal
    {
        /// <summary>
        ///     Gets a value that indicates whether a virtual socket has been created.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <returns>true if the virtual socket has been created; otherwise false.</returns>
        public static bool IsCreated(VirtualSocket socket) => socket.Handle != Isize.FromI32Unchecked(-1);

        /// <summary>
        ///     Creates a virtual socket for the specified address family (Ipv4 or Ipv6).
        /// </summary>
        /// <param name="ipv6"><see langword="true" /> to create an Ipv6 socket; <see langword="false" /> for Ipv4.</param>
        /// <param name="socket">When this method returns successfully, contains the created virtual socket.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [return: MustBeUsed]
        public static SocketError Create(bool ipv6, out VirtualSocket socket)
        {
            var addressFamily = ipv6 ? AddressFamily.InterNetworkV6 : AddressFamily.InterNetwork;

            var error = NativeSocketPal.Startup();
            if (error != SocketError.Success)
            {
                socket = VirtualSocket.From(Isize.FromI32Unchecked(-1), addressFamily);
                return error;
            }

            error = NativeSocket.Create(ipv6, out var s);
            if (error != SocketError.Success)
            {
                NativeSocketPal.Cleanup();

                socket = VirtualSocket.From(Isize.FromI32Unchecked(-1), addressFamily);
                return error;
            }

            socket = VirtualSocket.From(s.Handle, addressFamily);
            return error;
        }

        /// <summary>
        ///     Closes a virtual socket.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [return: MustBeUsed]
        public static SocketError Close(VirtualSocket socket)
        {
            var error = NativeSocket.Close(socket.AsNativeSocket());
            if (error != SocketError.Success)
            {
                if (error != SocketError.NotSocket)
                    NativeSocketPal.Cleanup();

                return error;
            }

            return NativeSocketPal.Cleanup();
        }

        /// <summary>
        ///     Enables or disables dual mode (Ipv6/Ipv4) on an Ipv6 socket.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="dualMode">true to enable dual mode; false to disable.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [return: MustBeUsed]
        public static SocketError SetDualMode(VirtualSocket socket, bool dualMode) => socket.AsNativeSocket().SetDualMode(dualMode);

        /// <summary>
        ///     Sets whether the socket allows its local socket address to be reused.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="reuseAddress">true to allow the local socket address to be reused; false to disallow.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [return: MustBeUsed]
        public static SocketError SetReuseAddress(VirtualSocket socket, bool reuseAddress) => socket.AsNativeSocket().SetReuseAddress(reuseAddress);

        /// <summary>
        ///     Sets whether the socket should not fragment Ipv4 packets.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="dontFragment">true to not fragment packets; false otherwise.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [return: MustBeUsed]
        public static SocketError SetDontFragment(VirtualSocket socket, bool dontFragment) => socket.AsNativeSocket().SetDontFragment(dontFragment);

        /// <summary>
        ///     Sets whether the socket should not route packets.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="dontRoute">true to not route packets; false otherwise.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [return: MustBeUsed]
        public static SocketError SetDontRoute(VirtualSocket socket, bool dontRoute) => socket.AsNativeSocket().SetDontRoute(dontRoute);

        /// <summary>
        ///     Sets whether the socket can send broadcast packets.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="enableBroadcast">true to enable broadcasting; false to disable.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [return: MustBeUsed]
        public static SocketError SetEnableBroadcast(VirtualSocket socket, bool enableBroadcast) => socket.AsNativeSocket().SetEnableBroadcast(enableBroadcast);

        /// <summary>
        ///     Sets the Ipv4 time-to-live or Ipv6 hop limit for the socket.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="ttl">The time-to-live value or hop limit.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [return: MustBeUsed]
        public static SocketError SetTtl(VirtualSocket socket, int ttl) => socket.AsNativeSocket().SetTtl(ttl);

        /// <summary>
        ///     Sets the size of the send buffer for the socket.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="sendBufferSize">The size of the send buffer, in bytes.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [return: MustBeUsed]
        public static SocketError SetSendBufferSize(VirtualSocket socket, int sendBufferSize) => socket.AsNativeSocket().SetSendBufferSize(sendBufferSize);

        /// <summary>
        ///     Sets the size of the receive buffer for the socket.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="receiveBufferSize">The size of the receive buffer, in bytes.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [return: MustBeUsed]
        public static SocketError SetReceiveBufferSize(VirtualSocket socket, int receiveBufferSize) => socket.AsNativeSocket().SetReceiveBufferSize(receiveBufferSize);

        /// <summary>
        ///     Sets the send timeout for the socket.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="milliseconds">The send timeout in milliseconds, or <c>0</c> for no timeout.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [return: MustBeUsed]
        public static SocketError SetSendTimeout(VirtualSocket socket, int milliseconds) => socket.AsNativeSocket().SetSendTimeout(milliseconds);

        /// <summary>
        ///     Sets the receive timeout for the socket.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="milliseconds">The receive timeout in milliseconds, or <c>0</c> for no timeout.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [return: MustBeUsed]
        public static SocketError SetReceiveTimeout(VirtualSocket socket, int milliseconds) => socket.AsNativeSocket().SetReceiveTimeout(milliseconds);

        /// <summary>
        ///     Binds a socket to a socket address.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="socketAddress">The <see cref="NativeSocketAddress" /> to bind to.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [return: MustBeUsed]
        public static SocketError Bind(VirtualSocket socket, NativeSocketAddress socketAddress) => socket.AsNativeSocket().Bind(socketAddress);

        /// <summary>
        ///     Connects a socket to a socket address.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="socketAddress">The <see cref="NativeSocketAddress" /> to connect to.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [return: MustBeUsed]
        public static SocketError Connect(VirtualSocket socket, NativeSocketAddress socketAddress) => socket.AsNativeSocket().Connect(socketAddress);

        /// <summary>
        ///     Sets a socket option.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="level">The option level.</param>
        /// <param name="name">The option name.</param>
        /// <param name="value">The option value.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [return: MustBeUsed]
        public static SocketError SetOption(VirtualSocket socket, SocketOptionLevel level, SocketOptionName name, ReadOnlySpan<byte> value) => socket.AsNativeSocket().SetOption(level, name, value);

        /// <summary>
        ///     Gets a socket option.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="level">The option level.</param>
        /// <param name="name">The option name.</param>
        /// <param name="value">The buffer to receive the option value, sliced to the actual length on success.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [return: MustBeUsed]
        public static SocketError GetOption(VirtualSocket socket, SocketOptionLevel level, SocketOptionName name, ref Span<byte> value) => socket.AsNativeSocket().GetOption(level, name, ref value);

        /// <summary>
        ///     Sets a socket option.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="level">The native option level.</param>
        /// <param name="name">The native option name.</param>
        /// <param name="value">The option value.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [return: MustBeUsed]
        public static SocketError SetRawOption(VirtualSocket socket, int level, int name, ReadOnlySpan<byte> value) => socket.AsNativeSocket().SetRawOption(level, name, value);

        /// <summary>
        ///     Gets a socket option.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="level">The native option level.</param>
        /// <param name="name">The native option name.</param>
        /// <param name="value">The buffer to receive the option value, sliced to the actual length on success.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [return: MustBeUsed]
        public static SocketError GetRawOption(VirtualSocket socket, int level, int name, ref Span<byte> value) => socket.AsNativeSocket().GetRawOption(level, name, ref value);

        /// <summary>
        ///     Sets a socket's blocking mode.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="blocking">true for blocking; false for non-blocking.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [return: MustBeUsed]
        public static SocketError SetBlocking(VirtualSocket socket, bool blocking) => socket.AsNativeSocket().SetBlocking(blocking);

        /// <summary>
        ///     Polls a socket for pending events.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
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
        [return: MustBeUsed]
        public static SocketError Poll(VirtualSocket socket, int microseconds, SelectMode mode, out bool status) => socket.AsNativeSocket().Poll(microseconds, mode, out status);

        /// <summary>
        ///     Polls a socket for pending events.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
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
        [return: MustBeUsed]
        public static SocketError PollFlags(VirtualSocket socket, int microseconds, SelectModeFlags inFlags, out SelectModeFlags outFlags) => socket.AsNativeSocket().PollFlags(microseconds, inFlags, out outFlags);

        /// <summary>
        ///     Gets the local name (socket address) of a socket.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="socketAddress">
        ///     When this method returns successfully, contains the local
        ///     <see cref="NativeSocketAddress" />.
        /// </param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [return: MustBeUsed]
        public static SocketError GetName(VirtualSocket socket, out NativeSocketAddress socketAddress) => socket.AsNativeSocket().GetName(out socketAddress);

        /// <summary>
        ///     Sends data on a connected socket.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="buffer">The data buffer.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <returns>
        ///     An <see cref="IoResult" /> containing the number of bytes transferred on success, or the socket error on failure.
        /// </returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        /// <remarks>
        ///     Only the following flag value is honored:
        ///     <see cref="SocketFlags.DontRoute" />. Any other flags are silently ignored.
        /// </remarks>
        [return: MustBeUsed]
        public static IoResult Send(VirtualSocket socket, ReadOnlySpan<byte> buffer, SocketFlags socketFlags) => socket.AsNativeSocket().Send(buffer, socketFlags);

        /// <summary>
        ///     Sends data to a socket address.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="buffer">The data buffer.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <param name="socketAddress">The destination <see cref="NativeSocketAddress" />.</param>
        /// <returns>
        ///     An <see cref="IoResult" /> containing the number of bytes transferred on success, or the socket error on failure.
        /// </returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        /// <remarks>
        ///     Only the following flag value is honored:
        ///     <see cref="SocketFlags.DontRoute" />. Any other flags are silently ignored.
        /// </remarks>
        [return: MustBeUsed]
        public static IoResult SendTo(VirtualSocket socket, ReadOnlySpan<byte> buffer, SocketFlags socketFlags, in NativeSocketAddress socketAddress) => socket.AsNativeSocket().SendTo(buffer, socketFlags, socketAddress);

        /// <summary>
        ///     Receives data on a connected socket.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="buffer">The receive buffer.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <returns>
        ///     An <see cref="IoResult" /> containing the number of bytes transferred on success, or the socket error on failure.
        /// </returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        /// <remarks>
        ///     Only the following flag value is honored:
        ///     <see cref="SocketFlags.Peek" />. Any other flags are silently ignored.
        /// </remarks>
        [return: MustBeUsed]
        public static IoResult Receive(VirtualSocket socket, Span<byte> buffer, SocketFlags socketFlags) => socket.AsNativeSocket().Receive(buffer, socketFlags);

        /// <summary>
        ///     Receives data from a socket.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="buffer">The receive buffer.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <param name="socketAddress">
        ///     When this method returns successfully, contains the sender's
        ///     <see cref="NativeSocketAddress" />.
        /// </param>
        /// <returns>
        ///     An <see cref="IoResult" /> containing the number of bytes transferred on success, or the socket error on failure.
        /// </returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        /// <remarks>
        ///     Only the following flag value is honored:
        ///     <see cref="SocketFlags.Peek" />. Any other flags are silently ignored.
        /// </remarks>
        [return: MustBeUsed]
        public static IoResult ReceiveFrom(VirtualSocket socket, Span<byte> buffer, SocketFlags socketFlags, out NativeSocketAddress socketAddress) => socket.AsNativeSocket().ReceiveFrom(buffer, socketFlags, out socketAddress);

        /// <summary>
        ///     Sends data from multiple buffers on a connected socket.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="buffers">The span of descriptors that reference the buffers containing the data to send.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <returns>
        ///     An <see cref="IoResult" /> containing the number of bytes transferred on success, or the socket error on failure.
        /// </returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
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
        [return: MustBeUsed]
        public static IoResult SendVectored(VirtualSocket socket, ReadOnlySpan<NativeIoSlice> buffers, SocketFlags socketFlags) => socket.AsNativeSocket().SendVectored(buffers, socketFlags);

        /// <summary>
        ///     Sends data from multiple buffers to a socket address.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="buffers">The span of descriptors that reference the buffers containing the data to send.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <param name="socketAddress">The destination <see cref="NativeSocketAddress" />.</param>
        /// <returns>
        ///     An <see cref="IoResult" /> containing the number of bytes transferred on success, or the socket error on failure.
        /// </returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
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
        [return: MustBeUsed]
        public static IoResult SendToVectored(VirtualSocket socket, ReadOnlySpan<NativeIoSlice> buffers, SocketFlags socketFlags, in NativeSocketAddress socketAddress) => socket.AsNativeSocket().SendToVectored(buffers, socketFlags, socketAddress);

        /// <summary>
        ///     Receives data into multiple buffers on a connected socket.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="buffers">The span of descriptors that reference the buffers to receive data into.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <returns>
        ///     An <see cref="IoResult" /> containing the number of bytes transferred on success, or the socket error on failure.
        /// </returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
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
        ///                 If the data was truncated, returns <see cref="IoResult.Err" /> with
        ///                 <see cref="SocketError.MessageSize" />, even if the underlying operation succeeded.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        [return: MustBeUsed]
        public static IoResult ReceiveVectored(VirtualSocket socket, Span<NativeIoSlice> buffers, SocketFlags socketFlags) => socket.AsNativeSocket().ReceiveVectored(buffers, socketFlags);

        /// <summary>
        ///     Receives data into multiple buffers from a socket.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="buffers">The span of descriptors that reference the buffers to receive data into.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <param name="socketAddress">
        ///     When this method returns successfully, contains the sender's
        ///     <see cref="NativeSocketAddress" />.
        /// </param>
        /// <returns>
        ///     An <see cref="IoResult" /> containing the number of bytes transferred on success, or the socket error on failure.
        /// </returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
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
        ///                 If the data was truncated, returns <see cref="IoResult.Err" /> with
        ///                 <see cref="SocketError.MessageSize" />, even if the underlying operation succeeded.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        [return: MustBeUsed]
        public static IoResult ReceiveFromVectored(VirtualSocket socket, Span<NativeIoSlice> buffers, SocketFlags socketFlags, out NativeSocketAddress socketAddress) => socket.AsNativeSocket().ReceiveFromVectored(buffers, socketFlags, out socketAddress);

        /// <summary>
        ///     Gets the virtual socket PAL implementation for this class.
        /// </summary>
        /// <returns>The <see cref="VirtualSocketPalImpl" /> for the native implementation.</returns>
        public static VirtualSocketPalImpl GetImpl()
        {
            VirtualSocketPalImpl impl;
            impl.IsCreated = &IsCreated;
            impl.Create = &Create;
            impl.Close = &Close;
            impl.SetDualMode = &SetDualMode;
            impl.SetReuseAddress = &SetReuseAddress;
            impl.SetDontFragment = &SetDontFragment;
            impl.SetDontRoute = &SetDontRoute;
            impl.SetEnableBroadcast = &SetEnableBroadcast;
            impl.SetTtl = &SetTtl;
            impl.SetSendBufferSize = &SetSendBufferSize;
            impl.SetReceiveBufferSize = &SetReceiveBufferSize;
            impl.SetSendTimeout = &SetSendTimeout;
            impl.SetReceiveTimeout = &SetReceiveTimeout;
            impl.Bind = &Bind;
            impl.Connect = &Connect;
            impl.SetOption = &SetOption;
            impl.GetOption = &GetOption;
            impl.SetRawOption = &SetRawOption;
            impl.GetRawOption = &GetRawOption;
            impl.SetBlocking = &SetBlocking;
            impl.Poll = &Poll;
            impl.PollFlags = &PollFlags;
            impl.GetName = &GetName;
            impl.Send = &Send;
            impl.SendTo = &SendTo;
            impl.Receive = &Receive;
            impl.ReceiveFrom = &ReceiveFrom;
            impl.SendVectored = &SendVectored;
            impl.SendToVectored = &SendToVectored;
            impl.ReceiveVectored = &ReceiveVectored;
            impl.ReceiveFromVectored = &ReceiveFromVectored;
            return impl;
        }
    }
}