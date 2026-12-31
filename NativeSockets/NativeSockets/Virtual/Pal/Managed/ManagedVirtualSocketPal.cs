using System;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Provides managed virtual socket operations backed by <see cref="Socket" />.
    /// </summary>
    internal static unsafe class ManagedVirtualSocketPal
    {
        /// <summary>
        ///     Reusable input buffer containing the Boolean value passed to <c>WSAIoctl</c> when applying
        ///     <see cref="WindowsNativeLibName.SIO_UDP_CONNRESET" />. A zero value disables the connection‑reset
        ///     notification behavior on Windows UDP sockets.
        /// </summary>
        private static readonly byte[] SIO_UDP_CONNRESET_NEW_BEHAVIOR_BUFFER = new byte[4];

        /// <summary>
        ///     Gets a value that indicates whether a virtual socket has been created.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <returns>true if the virtual socket has been created; otherwise false.</returns>
        public static bool IsCreated(VirtualSocket socket) => socket.TryGetSocket(out _) == SocketError.Success;

        /// <summary>
        ///     Creates a virtual socket for the specified address family (Ipv4 or Ipv6).
        /// </summary>
        /// <param name="ipv6"><see langword="true" /> to create an Ipv6 socket; <see langword="false" /> for Ipv4.</param>
        /// <param name="socket">When this method returns successfully, contains the created virtual socket.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     Exceptions from creating the managed socket or its handle are caught and reported as the
        ///     <see cref="SocketError" /> instead of being thrown.
        /// </remarks>
        [return: MustBeUsed]
        public static SocketError Create(bool ipv6, out VirtualSocket socket)
        {
            var addressFamily = ipv6 ? AddressFamily.InterNetworkV6 : AddressFamily.InterNetwork;

            try
            {
                var s = new Socket(addressFamily, SocketType.Dgram, ProtocolType.Udp);

                if (OsName.IsWindows())
                {
                    try
                    {
                        s.IOControl(I32.FromU32Unchecked(WindowsNativeLibName.SIO_UDP_CONNRESET), SIO_UDP_CONNRESET_NEW_BEHAVIOR_BUFFER, null);
                    }
                    catch
                    {
                    }
                }

                var gcHandle = GCHandle.Alloc(s);
                socket = VirtualSocket.From(GCHandle.ToIntPtr(gcHandle), addressFamily);
                return SocketError.Success;
            }
            catch (SocketException ex)
            {
                socket = VirtualSocket.From(Isize.FromI32Unchecked(0), addressFamily);
                return ex.SocketErrorCode;
            }
            catch
            {
                socket = VirtualSocket.From(Isize.FromI32Unchecked(0), addressFamily);
                return SocketError.SocketError;
            }
        }

        /// <summary>
        ///     Closes a virtual socket.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     Exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [return: MustBeUsed]
        public static SocketError Close(VirtualSocket socket)
        {
            var error = socket.TryGetSocket(out var s);
            if (error != SocketError.Success)
                return error;

            error = ManagedVirtualSocketPalImpl.Close(s!);

            try
            {
                GCHandle.FromIntPtr(socket.Handle).Free();
            }
            catch
            {
                if (error == SocketError.Success)
                    error = SocketError.NotSocket;
            }

            return error;
        }

        /// <summary>
        ///     Enables or disables dual-mode (Ipv6/Ipv4) on an Ipv6 socket.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="dualMode">true to enable dual-mode; false to disable.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     Exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [return: MustBeUsed]
        public static SocketError SetDualMode(VirtualSocket socket, bool dualMode)
        {
            var error = socket.TryGetSocket(out var s);
            if (error != SocketError.Success)
                return error;

            return ManagedVirtualSocketPalImpl.SetDualMode(s!, dualMode);
        }

        /// <summary>
        ///     Sets whether the socket allows its local socket address to be reused.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="reuseAddress">true to allow the local socket address to be reused; false to disallow.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     Exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [return: MustBeUsed]
        public static SocketError SetReuseAddress(VirtualSocket socket, bool reuseAddress)
        {
            var error = socket.TryGetSocket(out var s);
            if (error != SocketError.Success)
                return error;

            return ManagedVirtualSocketPalImpl.SetReuseAddress(s!, reuseAddress);
        }

        /// <summary>
        ///     Sets whether the socket should not fragment Ipv4 packets.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="dontFragment">true to not fragment packets; false otherwise.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     Exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [return: MustBeUsed]
        public static SocketError SetDontFragment(VirtualSocket socket, bool dontFragment)
        {
            var error = socket.TryGetSocket(out var s);
            if (error != SocketError.Success)
                return error;

            return ManagedVirtualSocketPalImpl.SetDontFragment(s!, dontFragment);
        }

        /// <summary>
        ///     Sets whether the socket should not route packets.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="dontRoute">true to not route packets; false otherwise.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     Exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [return: MustBeUsed]
        public static SocketError SetDontRoute(VirtualSocket socket, bool dontRoute)
        {
            var error = socket.TryGetSocket(out var s);
            if (error != SocketError.Success)
                return error;

            return ManagedVirtualSocketPalImpl.SetDontRoute(s!, dontRoute);
        }

        /// <summary>
        ///     Sets whether the socket can send broadcast packets.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="enableBroadcast">true to enable broadcasting; false to disable.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     Exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [return: MustBeUsed]
        public static SocketError SetEnableBroadcast(VirtualSocket socket, bool enableBroadcast)
        {
            var error = socket.TryGetSocket(out var s);
            if (error != SocketError.Success)
                return error;

            return ManagedVirtualSocketPalImpl.SetEnableBroadcast(s!, enableBroadcast);
        }

        /// <summary>
        ///     Sets the Ipv4 time-to-live or Ipv6 hop limit for the socket.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="ttl">The time-to-live value or hop limit.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     Exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [return: MustBeUsed]
        public static SocketError SetTtl(VirtualSocket socket, int ttl)
        {
            var error = socket.TryGetSocket(out var s);
            if (error != SocketError.Success)
                return error;

            return ManagedVirtualSocketPalImpl.SetTtl(s!, ttl);
        }

        /// <summary>
        ///     Sets the size of the send buffer for the socket.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="sendBufferSize">The size of the send buffer, in bytes.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     Exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [return: MustBeUsed]
        public static SocketError SetSendBufferSize(VirtualSocket socket, int sendBufferSize)
        {
            var error = socket.TryGetSocket(out var s);
            if (error != SocketError.Success)
                return error;

            return ManagedVirtualSocketPalImpl.SetSendBufferSize(s!, sendBufferSize);
        }

        /// <summary>
        ///     Sets the size of the receive buffer for the socket.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="receiveBufferSize">The size of the receive buffer, in bytes.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     Exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [return: MustBeUsed]
        public static SocketError SetReceiveBufferSize(VirtualSocket socket, int receiveBufferSize)
        {
            var error = socket.TryGetSocket(out var s);
            if (error != SocketError.Success)
                return error;

            return ManagedVirtualSocketPalImpl.SetReceiveBufferSize(s!, receiveBufferSize);
        }

        /// <summary>
        ///     Sets the send timeout for the socket.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="milliseconds">
        ///     The send timeout in milliseconds, or <c>0</c> for no timeout.
        ///     <c>-1</c> also disables the timeout on this backend.
        /// </param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     Exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [return: MustBeUsed]
        public static SocketError SetSendTimeout(VirtualSocket socket, int milliseconds)
        {
            var error = socket.TryGetSocket(out var s);
            if (error != SocketError.Success)
                return error;

            return ManagedVirtualSocketPalImpl.SetSendTimeout(s!, milliseconds);
        }

        /// <summary>
        ///     Sets the receive timeout for the socket.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="milliseconds">
        ///     The receive timeout in milliseconds, or <c>0</c> for no timeout.
        ///     <c>-1</c> also disables the timeout on this backend.
        /// </param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     Exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [return: MustBeUsed]
        public static SocketError SetReceiveTimeout(VirtualSocket socket, int milliseconds)
        {
            var error = socket.TryGetSocket(out var s);
            if (error != SocketError.Success)
                return error;

            return ManagedVirtualSocketPalImpl.SetReceiveTimeout(s!, milliseconds);
        }

        /// <summary>
        ///     Binds a socket to a socket address.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="socketAddress">The <see cref="NativeSocketAddress" /> to bind to.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="OutOfMemoryException">Thrown when memory allocation fails while preparing the socket address.</exception>
        /// <remarks>
        ///     Exceptions from the socket operation are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [return: MustBeUsed]
        public static SocketError Bind(VirtualSocket socket, NativeSocketAddress socketAddress)
        {
            var error = socket.TryGetSocket(out var s);
            if (error != SocketError.Success)
                return error;

            return ManagedVirtualSocketPalImpl.Bind(s!, socketAddress);
        }

        /// <summary>
        ///     Connects a socket to a socket address.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="socketAddress">The <see cref="NativeSocketAddress" /> to connect to.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="OutOfMemoryException">Thrown when memory allocation fails while preparing the socket address.</exception>
        /// <remarks>
        ///     Exceptions from the socket operation are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [return: MustBeUsed]
        public static SocketError Connect(VirtualSocket socket, NativeSocketAddress socketAddress)
        {
            var error = socket.TryGetSocket(out var s);
            if (error != SocketError.Success)
                return error;

            return ManagedVirtualSocketPalImpl.Connect(s!, socketAddress);
        }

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
        ///             <description>Supported options and their value formats depend on the platform.</description>
        ///         </item>
        ///         <item>
        ///             <description>
        ///                 Exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///                 thrown.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        [return: MustBeUsed]
        public static SocketError SetOption(VirtualSocket socket, SocketOptionLevel level, SocketOptionName name, ReadOnlySpan<byte> value)
        {
            var error = socket.TryGetSocket(out var s);
            if (error != SocketError.Success)
                return error;

            return ManagedVirtualSocketPalImpl.SetOption(s!, level, name, value);
        }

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
        ///             <description>Supported options and their value formats depend on the platform.</description>
        ///         </item>
        ///         <item>
        ///             <description>
        ///                 Exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///                 thrown.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        [return: MustBeUsed]
        public static SocketError GetOption(VirtualSocket socket, SocketOptionLevel level, SocketOptionName name, ref Span<byte> value)
        {
            var error = socket.TryGetSocket(out var s);
            if (error != SocketError.Success)
                return error;

            return ManagedVirtualSocketPalImpl.GetOption(s!, level, name, ref value);
        }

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
        ///                 The .NET Standard 2.1 build returns <see cref="SocketError.VersionNotSupported" />
        ///                 for this operation.
        ///             </description>
        ///         </item>
        ///         <item>
        ///             <description>
        ///                 Exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///                 thrown.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        [return: MustBeUsed]
        public static SocketError SetRawOption(VirtualSocket socket, int level, int name, ReadOnlySpan<byte> value)
        {
            var error = socket.TryGetSocket(out var s);
            if (error != SocketError.Success)
                return error;

            return ManagedVirtualSocketPalImpl.SetRawOption(s!, level, name, value);
        }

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
        ///                 The .NET Standard 2.1 build returns <see cref="SocketError.VersionNotSupported" />
        ///                 for this operation.
        ///             </description>
        ///         </item>
        ///         <item>
        ///             <description>
        ///                 Exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///                 thrown.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        [return: MustBeUsed]
        public static SocketError GetRawOption(VirtualSocket socket, int level, int name, ref Span<byte> value)
        {
            var error = socket.TryGetSocket(out var s);
            if (error != SocketError.Success)
                return error;

            return ManagedVirtualSocketPalImpl.GetRawOption(s!, level, name, ref value);
        }

        /// <summary>
        ///     Sets a socket's blocking mode.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="blocking">true for blocking; false for non-blocking.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     Exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [return: MustBeUsed]
        public static SocketError SetBlocking(VirtualSocket socket, bool blocking)
        {
            var error = socket.TryGetSocket(out var s);
            if (error != SocketError.Success)
                return error;

            return ManagedVirtualSocketPalImpl.SetBlocking(s!, blocking);
        }

        /// <summary>
        ///     Polls a socket for pending events.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="microseconds">
        ///     The timeout in microseconds. Specify <c>0</c> to check immediately
        ///     or <c>-1</c> to wait without a timeout.
        /// </param>
        /// <param name="mode">The select mode.</param>
        /// <param name="status">
        ///     On success, <see langword="true" /> if the socket is ready for the requested mode;
        ///     otherwise, <see langword="false" />.
        /// </param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     Exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [return: MustBeUsed]
        public static SocketError Poll(VirtualSocket socket, int microseconds, SelectMode mode, out bool status)
        {
            var error = socket.TryGetSocket(out var s);
            if (error != SocketError.Success)
            {
                status = default;
                return error;
            }

            return ManagedVirtualSocketPalImpl.Poll(s!, microseconds, mode, out status);
        }

        /// <summary>
        ///     Polls a socket for pending events.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <param name="microseconds">
        ///     The timeout in microseconds. Specify <c>0</c> to check immediately
        ///     or <c>-1</c> to wait without a timeout.
        /// </param>
        /// <param name="inFlags">The polling flags to check.</param>
        /// <param name="outFlags">
        ///     On success, the flags for ready events, or <see cref="SelectModeFlags.None" />
        ///     if no requested events are ready.
        /// </param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the polling list for <see cref="SelectModeFlags.SelectRead" />.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the polling list for <see cref="SelectModeFlags.SelectWrite" />
        ///     .
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the polling list for <see cref="SelectModeFlags.SelectError" />
        ///     .
        /// </exception>
        /// <remarks>
        ///     Socket exceptions and object disposal during polling are reported as the <see cref="SocketError" /> instead of
        ///     being thrown.
        /// </remarks>
        [return: MustBeUsed]
        public static SocketError PollFlags(VirtualSocket socket, int microseconds, SelectModeFlags inFlags, out SelectModeFlags outFlags)
        {
            var error = socket.TryGetSocket(out var s);
            if (error != SocketError.Success)
            {
                outFlags = default;
                return error;
            }

            return ManagedVirtualSocketPalImpl.PollFlags(s!, microseconds, inFlags, out outFlags);
        }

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
        ///                 On .NET 8 or later, an implicit bind during <see cref="SendTo" />
        ///                 can leave the local socket address unavailable to this method.
        ///             </description>
        ///         </item>
        ///         <item>
        ///             <description>
        ///                 Exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///                 thrown.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        [SkipLocalsInit]
        [return: MustBeUsed]
        public static SocketError GetName(VirtualSocket socket, out NativeSocketAddress socketAddress)
        {
            var error = socket.TryGetSocket(out var s);
            if (error != SocketError.Success)
            {
                Unsafe.SkipInit(out socketAddress);
                return error;
            }

            return ManagedVirtualSocketPalImpl.GetName(s!, out socketAddress);
        }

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
        ///                 Exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///                 thrown.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        [return: MustBeUsed]
        public static IoResult Send(VirtualSocket socket, ReadOnlySpan<byte> buffer, SocketFlags socketFlags)
        {
            var error = socket.TryGetSocket(out var s);
            if (error != SocketError.Success)
                return IoResult.Err(error);

            return ManagedVirtualSocketPalImpl.Send(s!, buffer, socketFlags);
        }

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
        [return: MustBeUsed]
        public static IoResult SendTo(VirtualSocket socket, ReadOnlySpan<byte> buffer, SocketFlags socketFlags, in NativeSocketAddress socketAddress)
        {
            var error = socket.TryGetSocket(out var s);
            if (error != SocketError.Success)
                return IoResult.Err(error);

            return ManagedVirtualSocketPalImpl.SendTo(s!, buffer, socketFlags, socketAddress);
        }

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
        ///                 Exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///                 thrown.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        [return: MustBeUsed]
        public static IoResult Receive(VirtualSocket socket, Span<byte> buffer, SocketFlags socketFlags)
        {
            var error = socket.TryGetSocket(out var s);
            if (error != SocketError.Success)
                return IoResult.Err(error);

            return ManagedVirtualSocketPalImpl.Receive(s!, buffer, socketFlags);
        }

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
        /// <exception cref="OutOfMemoryException">Thrown when memory allocation fails while preparing the receive socket address.</exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the socket buffers in the .NET Standard 2.1
        ///     or .NET 5 builds and <paramref name="buffer" /> is non-empty.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while returning the socket buffer to the array pool in the .NET
        ///     Standard 2.1 or .NET 5 builds and <paramref name="buffer" /> is non-empty.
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
        [SkipLocalsInit]
        [return: MustBeUsed]
        public static IoResult ReceiveFrom(VirtualSocket socket, Span<byte> buffer, SocketFlags socketFlags, out NativeSocketAddress socketAddress)
        {
            var error = socket.TryGetSocket(out var s);
            if (error != SocketError.Success)
            {
                Unsafe.SkipInit(out socketAddress);
                return IoResult.Err(error);
            }

            return ManagedVirtualSocketPalImpl.ReceiveFrom(s!, buffer, socketFlags, out socketAddress);
        }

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
        [return: MustBeUsed]
        public static IoResult SendVectored(VirtualSocket socket, ReadOnlySpan<NativeIoSlice> buffers, SocketFlags socketFlags)
        {
            var error = socket.TryGetSocket(out var s);
            if (error != SocketError.Success)
                return IoResult.Err(error);

            return ManagedVirtualSocketPalImpl.SendVectored(s!, buffers, socketFlags);
        }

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
        [return: MustBeUsed]
        public static IoResult SendToVectored(VirtualSocket socket, ReadOnlySpan<NativeIoSlice> buffers, SocketFlags socketFlags, in NativeSocketAddress socketAddress)
        {
            var error = socket.TryGetSocket(out var s);
            if (error != SocketError.Success)
                return IoResult.Err(error);

            return ManagedVirtualSocketPalImpl.SendToVectored(s!, buffers, socketFlags, socketAddress);
        }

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
        [return: MustBeUsed]
        public static IoResult ReceiveVectored(VirtualSocket socket, Span<NativeIoSlice> buffers, SocketFlags socketFlags)
        {
            var error = socket.TryGetSocket(out var s);
            if (error != SocketError.Success)
                return IoResult.Err(error);

            return ManagedVirtualSocketPalImpl.ReceiveVectored(s!, buffers, socketFlags);
        }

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
        [SkipLocalsInit]
        [return: MustBeUsed]
        public static IoResult ReceiveFromVectored(VirtualSocket socket, Span<NativeIoSlice> buffers, SocketFlags socketFlags, out NativeSocketAddress socketAddress)
        {
            var error = socket.TryGetSocket(out var s);
            if (error != SocketError.Success)
            {
                Unsafe.SkipInit(out socketAddress);
                return IoResult.Err(error);
            }

            return ManagedVirtualSocketPalImpl.ReceiveFromVectored(s!, buffers, socketFlags, out socketAddress);
        }

        /// <summary>
        ///     Gets the virtual socket pal implementation for this class.
        /// </summary>
        /// <returns>The <see cref="VirtualSocketPalImpl" /> for the managed implementation.</returns>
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