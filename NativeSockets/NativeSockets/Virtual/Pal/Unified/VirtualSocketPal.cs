using System;
using System.Net.Sockets;
using System.Runtime.CompilerServices;

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Provides platform-abstracted virtual socket operations.
    /// </summary>
    internal static unsafe class VirtualSocketPal
    {
        /// <summary>
        ///     The virtual socket PAL implementation selected during initialization.
        /// </summary>
        private static readonly VirtualSocketPalImpl Impl;

        /// <summary>
        ///     Initializes the static members of this class.
        /// </summary>
        static VirtualSocketPal() => Impl = NativeSocketPal.IsSupported ? NativeVirtualSocketPal.GetImpl() : ManagedVirtualSocketPal.GetImpl();

        /// <summary>
        ///     Gets a value that indicates whether a virtual socket has been created.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <returns>true if the virtual socket has been created; otherwise false.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsCreated(VirtualSocket socket) => Impl.IsCreated(socket);

        /// <summary>
        ///     Creates a virtual socket for the specified address family (Ipv4 or Ipv6).
        /// </summary>
        /// <param name="ipv6"><see langword="true" /> to create an Ipv6 socket; <see langword="false" /> for Ipv4.</param>
        /// <param name="socket">When this method returns successfully, contains the created virtual socket.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     When <see cref="NativeSocketPal.IsSupported" /> is <see langword="false" />, exceptions from creating
        ///     the managed socket or its handle are caught and reported as the <see cref="SocketError" /> instead of
        ///     being thrown.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError Create(bool ipv6, out VirtualSocket socket) => Impl.Create(ipv6, out socket);

        /// <summary>
        ///     Closes a virtual socket.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     When <see cref="NativeSocketPal.IsSupported" /> is <see langword="false" />,
        ///     exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError Close(VirtualSocket socket) => Impl.Close(socket);

        /// <summary>
        ///     Enables or disables dual mode (Ipv6/Ipv4) on an Ipv6 socket.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="dualMode">true to enable dual mode; false to disable.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     When <see cref="NativeSocketPal.IsSupported" /> is <see langword="false" />,
        ///     exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError SetDualMode(VirtualSocket socket, bool dualMode) => Impl.SetDualMode(socket, dualMode);

        /// <summary>
        ///     Sets whether the socket allows its local socket address to be reused.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="reuseAddress">true to allow the local socket address to be reused; false to disallow.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     When <see cref="NativeSocketPal.IsSupported" /> is <see langword="false" />,
        ///     exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError SetReuseAddress(VirtualSocket socket, bool reuseAddress) => Impl.SetReuseAddress(socket, reuseAddress);

        /// <summary>
        ///     Sets whether the socket should not fragment Ipv4 packets.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="dontFragment">true to not fragment packets; false otherwise.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     When <see cref="NativeSocketPal.IsSupported" /> is <see langword="false" />,
        ///     exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError SetDontFragment(VirtualSocket socket, bool dontFragment) => Impl.SetDontFragment(socket, dontFragment);

        /// <summary>
        ///     Sets whether the socket should not route packets.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="dontRoute">true to not route packets; false otherwise.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     When <see cref="NativeSocketPal.IsSupported" /> is <see langword="false" />,
        ///     exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError SetDontRoute(VirtualSocket socket, bool dontRoute) => Impl.SetDontRoute(socket, dontRoute);

        /// <summary>
        ///     Sets whether the socket can send broadcast packets.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="enableBroadcast">true to enable broadcasting; false to disable.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     When <see cref="NativeSocketPal.IsSupported" /> is <see langword="false" />,
        ///     exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError SetEnableBroadcast(VirtualSocket socket, bool enableBroadcast) => Impl.SetEnableBroadcast(socket, enableBroadcast);

        /// <summary>
        ///     Sets the Ipv4 time-to-live or Ipv6 hop limit for the socket.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="ttl">The time-to-live value or hop limit.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     When <see cref="NativeSocketPal.IsSupported" /> is <see langword="false" />,
        ///     exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError SetTtl(VirtualSocket socket, int ttl) => Impl.SetTtl(socket, ttl);

        /// <summary>
        ///     Sets the size of the send buffer for the socket.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="sendBufferSize">The size of the send buffer, in bytes.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     When <see cref="NativeSocketPal.IsSupported" /> is <see langword="false" />,
        ///     exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError SetSendBufferSize(VirtualSocket socket, int sendBufferSize) => Impl.SetSendBufferSize(socket, sendBufferSize);

        /// <summary>
        ///     Sets the size of the receive buffer for the socket.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="receiveBufferSize">The size of the receive buffer, in bytes.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     When <see cref="NativeSocketPal.IsSupported" /> is <see langword="false" />,
        ///     exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError SetReceiveBufferSize(VirtualSocket socket, int receiveBufferSize) => Impl.SetReceiveBufferSize(socket, receiveBufferSize);

        /// <summary>
        ///     Sets the send timeout for the socket.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="milliseconds">The send timeout in milliseconds, or <c>0</c> for no timeout.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     When <see cref="NativeSocketPal.IsSupported" /> is <see langword="false" />,
        ///     exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError SetSendTimeout(VirtualSocket socket, int milliseconds) => Impl.SetSendTimeout(socket, milliseconds);

        /// <summary>
        ///     Sets the receive timeout for the socket.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="milliseconds">The receive timeout in milliseconds, or <c>0</c> for no timeout.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     When <see cref="NativeSocketPal.IsSupported" /> is <see langword="false" />,
        ///     exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError SetReceiveTimeout(VirtualSocket socket, int milliseconds) => Impl.SetReceiveTimeout(socket, milliseconds);

        /// <summary>
        ///     Binds a socket to a socket address.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="socketAddress">The <see cref="NativeSocketAddress" /> to bind to.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the socket address in the managed socket backend.
        /// </exception>
        /// <remarks>
        ///     When <see cref="NativeSocketPal.IsSupported" /> is <see langword="false" />,
        ///     exceptions from the socket operation are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError Bind(VirtualSocket socket, NativeSocketAddress socketAddress) => Impl.Bind(socket, socketAddress);

        /// <summary>
        ///     Connects a socket to a socket address.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="socketAddress">The <see cref="NativeSocketAddress" /> to connect to.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the socket address in the managed socket backend.
        /// </exception>
        /// <remarks>
        ///     When <see cref="NativeSocketPal.IsSupported" /> is <see langword="false" />,
        ///     exceptions from the socket operation are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError Connect(VirtualSocket socket, NativeSocketAddress socketAddress) => Impl.Connect(socket, socketAddress);

        /// <summary>
        ///     Sets a socket option.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="level">The option level.</param>
        /// <param name="name">The option name.</param>
        /// <param name="value">The option value.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     <list type="bullet">
        ///         <item>
        ///             <description>Supported options and their value formats depend on the platform and backend.</description>
        ///         </item>
        ///         <item>
        ///             <description>
        ///                 When <see cref="NativeSocketPal.IsSupported" /> is <see langword="false" />,
        ///                 exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///                 thrown.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError SetOption(VirtualSocket socket, SocketOptionLevel level, SocketOptionName name, ReadOnlySpan<byte> value) => Impl.SetOption(socket, level, name, value);

        /// <summary>
        ///     Gets a socket option.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="level">The option level.</param>
        /// <param name="name">The option name.</param>
        /// <param name="value">The buffer to receive the option value, sliced to the actual length on success.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     <list type="bullet">
        ///         <item>
        ///             <description>Supported options and their value formats depend on the platform and backend.</description>
        ///         </item>
        ///         <item>
        ///             <description>
        ///                 When <see cref="NativeSocketPal.IsSupported" /> is <see langword="false" />,
        ///                 exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///                 thrown.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError GetOption(VirtualSocket socket, SocketOptionLevel level, SocketOptionName name, ref Span<byte> value) => Impl.GetOption(socket, level, name, ref value);

        /// <summary>
        ///     Sets a socket option.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="level">The native option level.</param>
        /// <param name="name">The native option name.</param>
        /// <param name="value">The option value.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     <list type="bullet">
        ///         <item>
        ///             <description>
        ///                 On the managed backend, the .NET Standard 2.1 build returns
        ///                 <see cref="SocketError.VersionNotSupported" /> for this operation.
        ///             </description>
        ///         </item>
        ///         <item>
        ///             <description>
        ///                 When <see cref="NativeSocketPal.IsSupported" /> is <see langword="false" />,
        ///                 exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///                 thrown.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError SetRawOption(VirtualSocket socket, int level, int name, ReadOnlySpan<byte> value) => Impl.SetRawOption(socket, level, name, value);

        /// <summary>
        ///     Gets a socket option.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="level">The native option level.</param>
        /// <param name="name">The native option name.</param>
        /// <param name="value">The buffer to receive the option value, sliced to the actual length on success.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     <list type="bullet">
        ///         <item>
        ///             <description>
        ///                 On the managed backend, the .NET Standard 2.1 build returns
        ///                 <see cref="SocketError.VersionNotSupported" /> for this operation.
        ///             </description>
        ///         </item>
        ///         <item>
        ///             <description>
        ///                 When <see cref="NativeSocketPal.IsSupported" /> is <see langword="false" />,
        ///                 exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///                 thrown.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError GetRawOption(VirtualSocket socket, int level, int name, ref Span<byte> value) => Impl.GetRawOption(socket, level, name, ref value);

        /// <summary>
        ///     Sets a socket's blocking mode.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="blocking">true for blocking; false for non-blocking.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     When <see cref="NativeSocketPal.IsSupported" /> is <see langword="false" />,
        ///     exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError SetBlocking(VirtualSocket socket, bool blocking) => Impl.SetBlocking(socket, blocking);

        /// <summary>
        ///     Polls a socket for pending events.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="microseconds">
        ///     The timeout in microseconds. Specify <c>0</c> to check immediately or <c>-1</c> to wait without a
        ///     timeout. When the Linux, Apple or FreeBSD native socket backend is selected, a non-negative timeout is
        ///     truncated to whole milliseconds.
        /// </param>
        /// <param name="mode">The select mode.</param>
        /// <param name="status">
        ///     On success, <see langword="true" /> if the socket is ready for the requested mode;
        ///     otherwise, <see langword="false" />.
        /// </param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     When <see cref="NativeSocketPal.IsSupported" /> is <see langword="false" />,
        ///     exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError Poll(VirtualSocket socket, int microseconds, SelectMode mode, out bool status) => Impl.Poll(socket, microseconds, mode, out status);

        /// <summary>
        ///     Polls a socket for pending events.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="microseconds">
        ///     The timeout in microseconds. Specify <c>0</c> to check immediately or <c>-1</c> to wait without a
        ///     timeout. When the Linux, Apple or FreeBSD native socket backend is selected, a non-negative timeout is
        ///     truncated to whole milliseconds.
        /// </param>
        /// <param name="inFlags">The polling flags to check.</param>
        /// <param name="outFlags">
        ///     On success, the flags for ready events, or <see cref="SelectModeFlags.None" />
        ///     if no requested events are ready.
        /// </param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the polling list for
        ///     <see cref="SelectModeFlags.SelectRead" /> in the managed socket backend.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the polling list for
        ///     <see cref="SelectModeFlags.SelectWrite" /> in the managed socket backend.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the polling list for
        ///     <see cref="SelectModeFlags.SelectError" /> in the managed socket backend.
        /// </exception>
        /// <remarks>
        ///     When <see cref="NativeSocketPal.IsSupported" /> is <see langword="false" />,
        ///     socket exceptions and object disposal during polling are reported as the <see cref="SocketError" /> instead of
        ///     being thrown.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError PollFlags(VirtualSocket socket, int microseconds, SelectModeFlags inFlags, out SelectModeFlags outFlags) => Impl.PollFlags(socket, microseconds, inFlags, out outFlags);

        /// <summary>
        ///     Gets the local name (socket address) of a socket.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="socketAddress">
        ///     When this method returns successfully, contains the local
        ///     <see cref="NativeSocketAddress" />.
        /// </param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     <list type="bullet">
        ///         <item>
        ///             <description>
        ///                 When the managed backend targets .NET 8 or later, an implicit bind during <see cref="SendTo" />
        ///                 can leave the local socket address unavailable to this method.
        ///             </description>
        ///         </item>
        ///         <item>
        ///             <description>
        ///                 When <see cref="NativeSocketPal.IsSupported" /> is <see langword="false" />,
        ///                 exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///                 thrown.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError GetName(VirtualSocket socket, out NativeSocketAddress socketAddress) => Impl.GetName(socket, out socketAddress);

        /// <summary>
        ///     Sends data on a connected socket.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="buffer">The data buffer.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <returns>
        ///     An <see cref="IoResult" /> containing the number of bytes transferred on success, or the socket error on failure.
        /// </returns>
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
        ///                 When <see cref="NativeSocketPal.IsSupported" /> is <see langword="false" />,
        ///                 exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///                 thrown.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static IoResult Send(VirtualSocket socket, ReadOnlySpan<byte> buffer, SocketFlags socketFlags) => Impl.Send(socket, buffer, socketFlags);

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
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the destination socket address in the managed socket
        ///     backend and the address family of <paramref name="socket" /> matches that of
        ///     <paramref name="socketAddress" />.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the socket buffers in the managed socket backend in
        ///     builds targeting .NET Standard 2.1 or .NET 5 and <paramref name="buffer" /> is non-empty
        ///     and the address family of <paramref name="socket" /> matches that of <paramref name="socketAddress" />.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while returning the socket buffer to the array pool in the managed
        ///     socket backend in builds targeting .NET Standard 2.1 or .NET 5 and <paramref name="buffer" /> is
        ///     non-empty and the address family of <paramref name="socket" /> matches that of
        ///     <paramref name="socketAddress" />.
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
        ///                 When <see cref="NativeSocketPal.IsSupported" /> is <see langword="false" />,
        ///                 exceptions from the socket operation are caught and reported as the <see cref="SocketError" /> instead
        ///                 of being
        ///                 thrown.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static IoResult SendTo(VirtualSocket socket, ReadOnlySpan<byte> buffer, SocketFlags socketFlags, in NativeSocketAddress socketAddress) => Impl.SendTo(socket, buffer, socketFlags, socketAddress);

        /// <summary>
        ///     Receives data on a connected socket.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="buffer">The receive buffer.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <returns>
        ///     An <see cref="IoResult" /> containing the number of bytes transferred on success, or the socket error on failure.
        /// </returns>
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
        ///                 When <see cref="NativeSocketPal.IsSupported" /> is <see langword="false" />,
        ///                 exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///                 thrown.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static IoResult Receive(VirtualSocket socket, Span<byte> buffer, SocketFlags socketFlags) => Impl.Receive(socket, buffer, socketFlags);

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
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the receive socket address in the managed socket backend.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the socket buffers in the managed socket backend in
        ///     builds targeting .NET Standard 2.1 or .NET 5 and <paramref name="buffer" /> is non-empty.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while returning the socket buffer to the array pool in the managed
        ///     socket backend in builds targeting .NET Standard 2.1 or .NET 5 and <paramref name="buffer" /> is
        ///     non-empty.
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
        ///                 When <see cref="NativeSocketPal.IsSupported" /> is <see langword="false" />,
        ///                 exceptions from the socket operation are caught and reported as the <see cref="SocketError" /> instead
        ///                 of being
        ///                 thrown.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static IoResult ReceiveFrom(VirtualSocket socket, Span<byte> buffer, SocketFlags socketFlags, out NativeSocketAddress socketAddress) => Impl.ReceiveFrom(socket, buffer, socketFlags, out socketAddress);

        /// <summary>
        ///     Sends data from multiple buffers on a connected socket.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="buffers">The span of descriptors that reference the buffers containing the data to send.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <returns>
        ///     An <see cref="IoResult" /> containing the number of bytes transferred on success, or the socket error on failure.
        /// </returns>
        /// <exception cref="OverflowException">
        ///     Thrown when the managed socket backend is selected and the combined byte length of
        ///     <paramref name="buffers" /> exceeds <see cref="int.MaxValue" />.
        /// </exception>
        /// <exception cref="OverflowException">
        ///     Thrown when the required native buffer descriptor allocation size overflows a signed native-sized
        ///     integer in the .NET Standard 2.1 or .NET 5 builds on 32-bit Windows and the native socket backend is
        ///     selected and <paramref name="buffers" /> contains more than <c>32</c> descriptors.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the native buffer descriptors on Windows and the
        ///     native socket backend is selected and <paramref name="buffers" /> contains more than <c>32</c>
        ///     descriptors.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the socket buffers in the managed socket backend
        ///     and the combined byte length of <paramref name="buffers" /> is positive and <paramref name="buffers" />
        ///     contains more than one descriptor.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while returning the socket buffer to the array pool in the managed
        ///     socket backend and the combined byte length of <paramref name="buffers" /> is positive
        ///     and <paramref name="buffers" /> contains more than one descriptor.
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
        ///                 When <see cref="NativeSocketPal.IsSupported" /> is <see langword="false" />,
        ///                 exceptions from the socket operation are caught and reported as the <see cref="SocketError" /> instead
        ///                 of being
        ///                 thrown.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static IoResult SendVectored(VirtualSocket socket, ReadOnlySpan<NativeIoSlice> buffers, SocketFlags socketFlags) => Impl.SendVectored(socket, buffers, socketFlags);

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
        /// <exception cref="OverflowException">
        ///     Thrown when the managed socket backend is selected and the combined byte length of
        ///     <paramref name="buffers" /> exceeds <see cref="int.MaxValue" /> and the address family of
        ///     <paramref name="socket" /> matches that of <paramref name="socketAddress" />.
        /// </exception>
        /// <exception cref="OverflowException">
        ///     Thrown when the required native buffer descriptor allocation size overflows a signed native-sized
        ///     integer in the .NET Standard 2.1 or .NET 5 builds on 32-bit Windows and the native socket backend is
        ///     selected and <paramref name="buffers" /> contains more than <c>32</c> descriptors.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the native buffer descriptors on Windows and the
        ///     native socket backend is selected and <paramref name="buffers" /> contains more than <c>32</c>
        ///     descriptors.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the destination socket address in the managed socket
        ///     backend and the address family of <paramref name="socket" /> matches that of
        ///     <paramref name="socketAddress" />.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the socket buffers in the managed socket backend
        ///     and the combined byte length of <paramref name="buffers" /> is positive and the address family of
        ///     <paramref name="socket" /> matches that of <paramref name="socketAddress" /> in builds targeting .NET
        ///     Standard 2.1 or .NET 5.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the socket buffers in the managed socket backend
        ///     and the combined byte length of <paramref name="buffers" /> is positive and the address family of
        ///     <paramref name="socket" /> matches that of <paramref name="socketAddress" /> and
        ///     <paramref name="buffers" /> contains more than one descriptor in builds targeting .NET 6 or later.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while returning the socket buffer to the array pool in the managed
        ///     socket backend and the combined byte length of <paramref name="buffers" /> is positive
        ///     and the address family of <paramref name="socket" /> matches that of <paramref name="socketAddress" />
        ///     in builds targeting .NET Standard 2.1 or .NET 5.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while returning the socket buffer to the array pool in the managed
        ///     socket backend and the combined byte length of <paramref name="buffers" /> is positive
        ///     and the address family of <paramref name="socket" /> matches that of <paramref name="socketAddress" />
        ///     and <paramref name="buffers" /> contains more than one descriptor in builds targeting .NET 6 or later.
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
        ///                 When <see cref="NativeSocketPal.IsSupported" /> is <see langword="false" />,
        ///                 exceptions from the socket operation are caught and reported as the <see cref="SocketError" /> instead
        ///                 of being
        ///                 thrown.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static IoResult SendToVectored(VirtualSocket socket, ReadOnlySpan<NativeIoSlice> buffers, SocketFlags socketFlags, in NativeSocketAddress socketAddress) => Impl.SendToVectored(socket, buffers, socketFlags, socketAddress);

        /// <summary>
        ///     Receives data into multiple buffers on a connected socket.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="buffers">The span of descriptors that reference the buffers to receive data into.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <returns>
        ///     An <see cref="IoResult" /> containing the number of bytes transferred on success, or the socket error on failure.
        /// </returns>
        /// <exception cref="OverflowException">
        ///     Thrown when the managed socket backend is selected and the combined byte length of
        ///     <paramref name="buffers" /> exceeds <see cref="int.MaxValue" />.
        /// </exception>
        /// <exception cref="OverflowException">
        ///     Thrown when the required native buffer descriptor allocation size overflows a signed native-sized
        ///     integer in the .NET Standard 2.1 or .NET 5 builds on 32-bit Windows and the native socket backend is
        ///     selected and <paramref name="buffers" /> contains more than <c>32</c> descriptors.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the native buffer descriptors on Windows and the
        ///     native socket backend is selected and <paramref name="buffers" /> contains more than <c>32</c>
        ///     descriptors.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the socket buffers in the managed socket backend
        ///     and the combined byte length of <paramref name="buffers" /> is positive and <paramref name="buffers" />
        ///     contains more than one descriptor.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while returning the socket buffer to the array pool in the managed
        ///     socket backend and the combined byte length of <paramref name="buffers" /> is positive
        ///     and <paramref name="buffers" /> contains more than one descriptor.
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
        ///                 When the native socket backend is selected, if the data was truncated, returns
        ///                 <see cref="IoResult.Err" /> with
        ///                 <see cref="SocketError.MessageSize" />, even if the underlying operation succeeded.
        ///             </description>
        ///         </item>
        ///         <item>
        ///             <description>
        ///                 When <see cref="NativeSocketPal.IsSupported" /> is <see langword="false" />,
        ///                 exceptions from the socket operation are caught and reported as the <see cref="SocketError" /> instead
        ///                 of being
        ///                 thrown.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static IoResult ReceiveVectored(VirtualSocket socket, Span<NativeIoSlice> buffers, SocketFlags socketFlags) => Impl.ReceiveVectored(socket, buffers, socketFlags);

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
        /// <exception cref="OverflowException">
        ///     Thrown when the managed socket backend is selected and the combined byte length of
        ///     <paramref name="buffers" /> exceeds <see cref="int.MaxValue" />.
        /// </exception>
        /// <exception cref="OverflowException">
        ///     Thrown when the required native buffer descriptor allocation size overflows a signed native-sized
        ///     integer in the .NET Standard 2.1 or .NET 5 builds on 32-bit Windows and the native socket backend is
        ///     selected and <paramref name="buffers" /> contains more than <c>32</c> descriptors.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the native buffer descriptors on Windows and the
        ///     native socket backend is selected and <paramref name="buffers" /> contains more than <c>32</c>
        ///     descriptors.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the receive socket address in the managed socket backend.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the socket buffers in the managed socket backend
        ///     and the combined byte length of <paramref name="buffers" /> is positive in builds targeting .NET
        ///     Standard 2.1 or .NET 5.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the socket buffers in the managed socket backend
        ///     and the combined byte length of <paramref name="buffers" /> is positive and <paramref name="buffers" />
        ///     contains more than one descriptor in builds targeting .NET 6 or later.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while returning the socket buffer to the array pool in the managed
        ///     socket backend and the combined byte length of <paramref name="buffers" /> is positive in builds
        ///     targeting .NET Standard 2.1 or .NET 5.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while returning the socket buffer to the array pool in the managed
        ///     socket backend and the combined byte length of <paramref name="buffers" /> is positive
        ///     and <paramref name="buffers" /> contains more than one descriptor in builds targeting .NET 6 or later.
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
        ///                 When the native socket backend is selected, if the data was truncated, returns
        ///                 <see cref="IoResult.Err" /> with
        ///                 <see cref="SocketError.MessageSize" />, even if the underlying operation succeeded.
        ///             </description>
        ///         </item>
        ///         <item>
        ///             <description>
        ///                 When <see cref="NativeSocketPal.IsSupported" /> is <see langword="false" />,
        ///                 exceptions from the socket operation are caught and reported as the <see cref="SocketError" /> instead
        ///                 of being
        ///                 thrown.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static IoResult ReceiveFromVectored(VirtualSocket socket, Span<NativeIoSlice> buffers, SocketFlags socketFlags, out NativeSocketAddress socketAddress) => Impl.ReceiveFromVectored(socket, buffers, socketFlags, out socketAddress);
    }
}