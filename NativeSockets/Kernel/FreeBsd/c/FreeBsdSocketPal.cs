using System.Net.Sockets;
using System.Runtime.CompilerServices;
using static NativeSockets.UnixSocketLib;
using static NativeSockets.BsdSocketLib;
using static NativeSockets.FreeBsdSocketLib;
using static NativeSockets.FreeBsdSocketError;

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Provides platform-abstracted socket operations.
    /// </summary>
    internal static unsafe class FreeBsdSocketPal
    {
        /// <summary>
        ///     Gets the address family value for Ipv4 used by the current platform.
        /// </summary>
        public const ushort ADDRESS_FAMILY_INTER_NETWORK_V4 = (AF_INET_4 << 8) | 16;

        /// <summary>
        ///     Gets the address family value for Ipv6 used by the current platform.
        /// </summary>
        public const ushort ADDRESS_FAMILY_INTER_NETWORK_V6 = (AF_INET_6 << 8) | 28;

        /// <summary>
        ///     Gets the address family value for Ipv4 used by the current platform.
        /// </summary>
        private const ushort AF_INET_4 = 2;

        /// <summary>
        ///     Gets the address family value for Ipv6 used by the current platform.
        /// </summary>
        private const ushort AF_INET_6 = 28;

        /// <summary>
        ///     Gets a value indicating whether the FreeBSD socket implementation is supported.
        /// </summary>
        public static bool IsSupported { get; } = OsName.IsFreeBsd();

        /// <summary>
        ///     Retrieves the last socket error code from the underlying platform.
        /// </summary>
        /// <returns>The last <see cref="SocketError" />.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SocketError GetLastSocketError() => __GetLastSocketError();

        /// <summary>
        ///     Starts up the platform-specific socket subsystem.
        /// </summary>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SocketError Startup() => SocketError.Success;

        /// <summary>
        ///     Cleans up the platform-specific socket subsystem.
        /// </summary>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SocketError Cleanup() => SocketError.Success;

        /// <summary>
        ///     Creates a native socket handle.
        /// </summary>
        /// <param name="ipv6">true to create an Ipv6 socket; false for Ipv4.</param>
        /// <param name="socket">When this method returns, contains the native socket handle, or -1 on error.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SocketError Create(bool ipv6, out nint socket)
        {
            var family = ipv6 ? AF_INET_6 : AF_INET_4;
            socket = Isize.FromI32Unchecked(_socket(I32.FromU16Unchecked(family), (int)SocketType.Dgram, (int)ProtocolType.Udp));

            return socket == Isize.FromI32Unchecked(-1) ? GetLastSocketError() : SocketError.Success;
        }

        /// <summary>
        ///     Closes a native socket handle.
        /// </summary>
        /// <param name="socket">The native socket handle to close.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SocketError Close(nint socket)
        {
            var errno = _close(I32.FromIsizeUnchecked(socket));
            return errno == 0 ? SocketError.Success : GetLastSocketError();
        }

        /// <summary>
        ///     Binds a socket to an Ipv4 socket address.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="socketAddress">Pointer to the Ipv4 socket address.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SocketError BindIpv4(nint socket, sockaddr_in4* socketAddress)
        {
            int errno;

            if (socketAddress != null)
            {
                errno = _bind(I32.FromIsizeUnchecked(socket), (sockaddr*)socketAddress, U32.FromI32Unchecked(Unsafe.SizeOf<sockaddr_in4>()));
            }
            else
            {
                sockaddr_in4 __socketAddress_native = default;
                __socketAddress_native.sin4_family = ADDRESS_FAMILY_INTER_NETWORK_V4;

                errno = _bind(I32.FromIsizeUnchecked(socket), (sockaddr*)&__socketAddress_native, U32.FromI32Unchecked(Unsafe.SizeOf<sockaddr_in4>()));
            }

            return errno == 0 ? SocketError.Success : GetLastSocketError();
        }

        /// <summary>
        ///     Binds a socket to an Ipv6 socket address.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="socketAddress">Pointer to the Ipv6 socket address.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SocketError BindIpv6(nint socket, sockaddr_in6* socketAddress)
        {
            int errno;

            if (socketAddress != null)
            {
                errno = _bind(I32.FromIsizeUnchecked(socket), (sockaddr*)socketAddress, U32.FromI32Unchecked(Unsafe.SizeOf<sockaddr_in6>()));
            }
            else
            {
                sockaddr_in6 __socketAddress_native = default;
                __socketAddress_native.sin6_family = ADDRESS_FAMILY_INTER_NETWORK_V6;

                errno = _bind(I32.FromIsizeUnchecked(socket), (sockaddr*)&__socketAddress_native, U32.FromI32Unchecked(Unsafe.SizeOf<sockaddr_in6>()));
            }

            return errno == 0 ? SocketError.Success : GetLastSocketError();
        }

        /// <summary>
        ///     Connects a socket to an Ipv4 socket address.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="socketAddress">Pointer to the Ipv4 socket address.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SocketError ConnectIpv4(nint socket, sockaddr_in4* socketAddress)
        {
            var errno = _connect(I32.FromIsizeUnchecked(socket), (sockaddr*)socketAddress, U32.FromI32Unchecked(Unsafe.SizeOf<sockaddr_in4>()));
            return errno == 0 ? SocketError.Success : GetLastSocketError();
        }

        /// <summary>
        ///     Connects a socket to an Ipv6 socket address.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="socketAddress">Pointer to the Ipv6 socket address.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SocketError ConnectIpv6(nint socket, sockaddr_in6* socketAddress)
        {
            var errno = _connect(I32.FromIsizeUnchecked(socket), (sockaddr*)socketAddress, U32.FromI32Unchecked(Unsafe.SizeOf<sockaddr_in6>()));
            return errno == 0 ? SocketError.Success : GetLastSocketError();
        }

        /// <summary>
        ///     Sets a socket option.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="level">The option level.</param>
        /// <param name="name">The option name.</param>
        /// <param name="value">Pointer to the option value.</param>
        /// <param name="length">The length of the option value in bytes.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     Supported options and their value formats depend on the platform.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SocketError SetOption(nint socket, SocketOptionLevel level, SocketOptionName name, void* value, int length)
        {
            var errno = __setsockopt(I32.FromIsizeUnchecked(socket), level, name, value, U32.FromI32Unchecked(length));
            return errno == 0 ? SocketError.Success : GetLastSocketError();
        }

        /// <summary>
        ///     Gets a socket option.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="level">The option level.</param>
        /// <param name="name">The option name.</param>
        /// <param name="value">Pointer to a buffer to receive the option value.</param>
        /// <param name="length">
        ///     Pointer to the buffer length in bytes. On success, receives the length reported for the option.
        /// </param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     Supported options and their value formats depend on the platform.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SocketError GetOption(nint socket, SocketOptionLevel level, SocketOptionName name, void* value, int* length)
        {
            var errno = __getsockopt(I32.FromIsizeUnchecked(socket), level, name, value, (uint*)length);
            return errno == 0 ? SocketError.Success : GetLastSocketError();
        }

        /// <summary>
        ///     Sets a socket option.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="level">The native option level.</param>
        /// <param name="name">The native option name.</param>
        /// <param name="value">Pointer to the option value.</param>
        /// <param name="length">The length of the option value in bytes.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SocketError SetRawOption(nint socket, int level, int name, void* value, int length)
        {
            var errno = _setsockopt(I32.FromIsizeUnchecked(socket), level, name, value, U32.FromI32Unchecked(length));
            return errno == 0 ? SocketError.Success : GetLastSocketError();
        }

        /// <summary>
        ///     Gets a socket option.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="level">The native option level.</param>
        /// <param name="name">The native option name.</param>
        /// <param name="value">Pointer to a buffer to receive the option value.</param>
        /// <param name="length">
        ///     Pointer to the buffer length in bytes. On success, receives the length reported for the option.
        /// </param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SocketError GetRawOption(nint socket, int level, int name, void* value, int* length)
        {
            var errno = _getsockopt(I32.FromIsizeUnchecked(socket), level, name, value, (uint*)length);
            return errno == 0 ? SocketError.Success : GetLastSocketError();
        }

        /// <summary>
        ///     Sets a socket's blocking mode.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="blocking">true for blocking; false for non-blocking.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SocketError SetBlocking(nint socket, bool blocking)
        {
            var intBlocking = blocking ? 0 : 1;
            var errno = _ioctl(I32.FromIsizeUnchecked(socket), FIONBIO, &intBlocking);
            return errno == 0 ? SocketError.Success : GetLastSocketError();
        }

        /// <summary>
        ///     Polls a socket for pending events.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SocketError Poll(nint socket, int microseconds, SelectMode mode, out bool status)
        {
            PollEvents inEvent = 0;
            switch (mode)
            {
                case SelectMode.SelectRead:
                    inEvent = PollEvents.POLLIN;
                    break;

                case SelectMode.SelectWrite:
                    inEvent = PollEvents.POLLOUT;
                    break;

                case SelectMode.SelectError:
                    inEvent = PollEvents.POLLPRI;
                    break;
            }

            var milliseconds = microseconds == -1 ? -1 : microseconds / 1000;

            pollfd fd;
            fd.fd = I32.FromIsizeUnchecked(socket);
            fd.events = (short)inEvent;
            fd.revents = default;

            var errno = __poll(&fd, 1U, milliseconds);
            if (errno == -1)
            {
                status = false;
                return GetLastSocketError();
            }

            var outEvents = (PollEvents)fd.revents;
            switch (mode)
            {
                case SelectMode.SelectRead:
                    status = (outEvents & (PollEvents.POLLIN | PollEvents.POLLHUP)) != 0;
                    break;

                case SelectMode.SelectWrite:
                    status = (outEvents & PollEvents.POLLOUT) != 0;
                    break;

                case SelectMode.SelectError:
                    status = (outEvents & (PollEvents.POLLERR | PollEvents.POLLPRI)) != 0;
                    break;

                default:
                    status = false;
                    break;
            }

            return SocketError.Success;
        }

        /// <summary>
        ///     Polls a socket for pending events.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SocketError PollFlags(nint socket, int microseconds, SelectModeFlags inFlags, out SelectModeFlags outFlags)
        {
            PollEvents inEvent = 0;

            if ((inFlags & SelectModeFlags.SelectRead) != 0)
                inEvent |= PollEvents.POLLIN;

            if ((inFlags & SelectModeFlags.SelectWrite) != 0)
                inEvent |= PollEvents.POLLOUT;

            if ((inFlags & SelectModeFlags.SelectError) != 0)
                inEvent |= PollEvents.POLLPRI;

            var milliseconds = microseconds == -1 ? -1 : microseconds / 1000;

            pollfd fd;
            fd.fd = I32.FromIsizeUnchecked(socket);
            fd.events = (short)inEvent;
            fd.revents = default;

            outFlags = 0;

            var errno = __poll(&fd, 1U, milliseconds);
            if (errno == -1)
                return GetLastSocketError();

            var outEvents = (PollEvents)fd.revents;

            if ((inFlags & SelectModeFlags.SelectRead) != 0 && (outEvents & (PollEvents.POLLIN | PollEvents.POLLHUP)) != 0)
                outFlags |= SelectModeFlags.SelectRead;

            if ((inFlags & SelectModeFlags.SelectWrite) != 0 && (outEvents & PollEvents.POLLOUT) != 0)
                outFlags |= SelectModeFlags.SelectWrite;

            if ((inFlags & SelectModeFlags.SelectError) != 0 && (outEvents & (PollEvents.POLLERR | PollEvents.POLLPRI)) != 0)
                outFlags |= SelectModeFlags.SelectError;

            return SocketError.Success;
        }

        /// <summary>
        ///     Gets the local name (socket address) of an Ipv4 socket.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="socketAddress">Pointer to a buffer that receives the local Ipv4 socket address on success.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        public static SocketError GetNameIpv4(nint socket, sockaddr_in4* socketAddress)
        {
            Unsafe.SkipInit(out sockaddr_in4 storage);
            var socketAddressSize = U32.FromI32Unchecked(Unsafe.SizeOf<sockaddr_in4>());

            var errno = _getsockname(I32.FromIsizeUnchecked(socket), (sockaddr*)&storage, &socketAddressSize);

            if (errno == 0 && socketAddress != null)
                Unsafe.AsRef<sockaddr_in4>(socketAddress) = storage;

            return errno == 0 ? SocketError.Success : GetLastSocketError();
        }

        /// <summary>
        ///     Gets the local name (socket address) of an Ipv6 socket.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="socketAddress">Pointer to a buffer that receives the local Ipv6 socket address on success.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        public static SocketError GetNameIpv6(nint socket, sockaddr_in6* socketAddress)
        {
            Unsafe.SkipInit(out sockaddr_in6 storage);
            var socketAddressSize = U32.FromI32Unchecked(Unsafe.SizeOf<sockaddr_in6>());

            var errno = _getsockname(I32.FromIsizeUnchecked(socket), (sockaddr*)&storage, &socketAddressSize);

            if (errno == 0 && socketAddress != null)
                Unsafe.AsRef<sockaddr_in6>(socketAddress) = storage;

            return errno == 0 ? SocketError.Success : GetLastSocketError();
        }

        /// <summary>
        ///     Sends data on a connected socket.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="buffer">Pointer to the data buffer.</param>
        /// <param name="length">Length of the buffer in bytes.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <returns>
        ///     An <see cref="IoResult" /> containing the number of bytes transferred on success, or the socket error on failure.
        /// </returns>
        /// <remarks>
        ///     Only the following flag value is honored:
        ///     <see cref="SocketFlags.DontRoute" />. Any other flags are silently ignored.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IoResult Send(nint socket, void* buffer, int length, SocketFlags socketFlags)
        {
            var num = I32.FromIsizeUnchecked(__send(I32.FromIsizeUnchecked(socket), buffer, Usize.FromI32Unchecked(length), socketFlags));

            return num >= 0 ? IoResult.Ok(num) : IoResult.Err(GetLastSocketError());
        }

        /// <summary>
        ///     Sends data to an Ipv4 socket address.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="buffer">Pointer to the data buffer.</param>
        /// <param name="length">Length of the buffer in bytes.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <param name="socketAddress">Pointer to the destination Ipv4 socket address.</param>
        /// <returns>
        ///     An <see cref="IoResult" /> containing the number of bytes transferred on success, or the socket error on failure.
        /// </returns>
        /// <remarks>
        ///     Only the following flag value is honored:
        ///     <see cref="SocketFlags.DontRoute" />. Any other flags are silently ignored.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IoResult SendToIpv4(nint socket, void* buffer, int length, SocketFlags socketFlags, sockaddr_in4* socketAddress)
        {
            if (socketAddress != null)
            {
                var num = I32.FromIsizeUnchecked(__sendto(I32.FromIsizeUnchecked(socket), buffer, Usize.FromI32Unchecked(length), socketFlags, (sockaddr*)socketAddress, U32.FromI32Unchecked(Unsafe.SizeOf<sockaddr_in4>())));

                return num >= 0 ? IoResult.Ok(num) : IoResult.Err(GetLastSocketError());
            }

            return Send(socket, buffer, length, socketFlags);
        }

        /// <summary>
        ///     Sends data to an Ipv6 socket address.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="buffer">Pointer to the data buffer.</param>
        /// <param name="length">Length of the buffer in bytes.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <param name="socketAddress">Pointer to the destination Ipv6 socket address.</param>
        /// <returns>
        ///     An <see cref="IoResult" /> containing the number of bytes transferred on success, or the socket error on failure.
        /// </returns>
        /// <remarks>
        ///     Only the following flag value is honored:
        ///     <see cref="SocketFlags.DontRoute" />. Any other flags are silently ignored.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IoResult SendToIpv6(nint socket, void* buffer, int length, SocketFlags socketFlags, sockaddr_in6* socketAddress)
        {
            if (socketAddress != null)
            {
                var num = I32.FromIsizeUnchecked(__sendto(I32.FromIsizeUnchecked(socket), buffer, Usize.FromI32Unchecked(length), socketFlags, (sockaddr*)socketAddress, U32.FromI32Unchecked(Unsafe.SizeOf<sockaddr_in6>())));

                return num >= 0 ? IoResult.Ok(num) : IoResult.Err(GetLastSocketError());
            }

            return Send(socket, buffer, length, socketFlags);
        }

        /// <summary>
        ///     Receives data on a connected socket.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="buffer">Pointer to the receive buffer.</param>
        /// <param name="length">Length of the buffer in bytes.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <returns>
        ///     An <see cref="IoResult" /> containing the number of bytes transferred on success, or the socket error on failure.
        /// </returns>
        /// <remarks>
        ///     Only the following flag value is honored:
        ///     <see cref="SocketFlags.Peek" />. Any other flags are silently ignored.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IoResult Receive(nint socket, void* buffer, int length, SocketFlags socketFlags)
        {
            var num = I32.FromIsizeUnchecked(__recv(I32.FromIsizeUnchecked(socket), buffer, Usize.FromI32Unchecked(length), socketFlags));

            return num >= 0 ? IoResult.Ok(num) : IoResult.Err(GetLastSocketError());
        }

        /// <summary>
        ///     Receives data from an Ipv4 socket.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="buffer">Pointer to the receive buffer.</param>
        /// <param name="length">Length of the buffer in bytes.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <param name="socketAddress">Pointer to a buffer that receives the sender's Ipv4 socket address on success.</param>
        /// <returns>
        ///     An <see cref="IoResult" /> containing the number of bytes transferred on success, or the socket error on failure.
        /// </returns>
        /// <remarks>
        ///     Only the following flag value is honored:
        ///     <see cref="SocketFlags.Peek" />. Any other flags are silently ignored.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        public static IoResult ReceiveFromIpv4(nint socket, void* buffer, int length, SocketFlags socketFlags, sockaddr_in4* socketAddress)
        {
            Unsafe.SkipInit(out sockaddr_in4 storage);
            var socketAddressSize = U32.FromI32Unchecked(Unsafe.SizeOf<sockaddr_in4>());

            var num = I32.FromIsizeUnchecked(__recvfrom(I32.FromIsizeUnchecked(socket), buffer, Usize.FromI32Unchecked(length), socketFlags, (sockaddr*)&storage, &socketAddressSize));

            if (num >= 0)
            {
                if (socketAddress != null)
                    Unsafe.AsRef<sockaddr_in4>(socketAddress) = storage;

                return IoResult.Ok(num);
            }

            return IoResult.Err(GetLastSocketError());
        }

        /// <summary>
        ///     Receives data from an Ipv6 socket.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="buffer">Pointer to the receive buffer.</param>
        /// <param name="length">Length of the buffer in bytes.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <param name="socketAddress">Pointer to a buffer that receives the sender's Ipv6 socket address on success.</param>
        /// <returns>
        ///     An <see cref="IoResult" /> containing the number of bytes transferred on success, or the socket error on failure.
        /// </returns>
        /// <remarks>
        ///     Only the following flag value is honored:
        ///     <see cref="SocketFlags.Peek" />. Any other flags are silently ignored.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        public static IoResult ReceiveFromIpv6(nint socket, void* buffer, int length, SocketFlags socketFlags, sockaddr_in6* socketAddress)
        {
            Unsafe.SkipInit(out sockaddr_in6 storage);
            var socketAddressSize = U32.FromI32Unchecked(Unsafe.SizeOf<sockaddr_in6>());

            var num = I32.FromIsizeUnchecked(__recvfrom(I32.FromIsizeUnchecked(socket), buffer, Usize.FromI32Unchecked(length), socketFlags, (sockaddr*)&storage, &socketAddressSize));

            if (num >= 0)
            {
                if (socketAddress != null)
                    Unsafe.AsRef<sockaddr_in6>(socketAddress) = storage;

                return IoResult.Ok(num);
            }

            return IoResult.Err(GetLastSocketError());
        }

        /// <summary>
        ///     Sends data from multiple buffers on a connected socket.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="buffers">Pointer to an array of descriptors that reference the buffers containing the data to send.</param>
        /// <param name="bufferCount">The number of buffer descriptors.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <returns>
        ///     An <see cref="IoResult" /> containing the number of bytes transferred on success, or the socket error on failure.
        /// </returns>
        /// <remarks>
        ///     Only the following flag value is honored:
        ///     <see cref="SocketFlags.DontRoute" />. Any other flags are silently ignored.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        public static IoResult SendVectored(nint socket, NativeIoSlice* buffers, int bufferCount, SocketFlags socketFlags)
        {
            msghdr msg = default;
            msg.msg_iovlen = __get_msg_iovlen(bufferCount);

            int num;

            using (var __buffers_native = Build(bufferCount <= WinSock2.MAX_STACKALLOC_VECTORED_BUFFERS ? NativeScratchBuffer<iovec>.From(stackalloc iovec[bufferCount]) : NativeScratchBuffer<iovec>.Create(bufferCount), buffers))
            {
                msg.msg_iov = __buffers_native.Buffer;
                num = I32.FromIsizeUnchecked(__sendmsg(I32.FromIsizeUnchecked(socket), &msg, socketFlags));
            }

            return num >= 0 ? IoResult.Ok(num) : IoResult.Err(GetLastSocketError());
        }

        /// <summary>
        ///     Sends data from multiple buffers to an Ipv4 socket address.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="buffers">Pointer to an array of descriptors that reference the buffers containing the data to send.</param>
        /// <param name="bufferCount">The number of buffer descriptors.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <param name="socketAddress">Pointer to the destination Ipv4 socket address.</param>
        /// <returns>
        ///     An <see cref="IoResult" /> containing the number of bytes transferred on success, or the socket error on failure.
        /// </returns>
        /// <remarks>
        ///     Only the following flag value is honored:
        ///     <see cref="SocketFlags.DontRoute" />. Any other flags are silently ignored.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        public static IoResult SendToVectoredIpv4(nint socket, NativeIoSlice* buffers, int bufferCount, SocketFlags socketFlags, sockaddr_in4* socketAddress)
        {
            if (socketAddress != null)
            {
                msghdr msg = default;
                msg.msg_name = socketAddress;
                msg.msg_namelen = U32.FromI32Unchecked(Unsafe.SizeOf<sockaddr_in4>());
                msg.msg_iovlen = __get_msg_iovlen(bufferCount);

                int num;

                using (var __buffers_native = Build(bufferCount <= WinSock2.MAX_STACKALLOC_VECTORED_BUFFERS ? NativeScratchBuffer<iovec>.From(stackalloc iovec[bufferCount]) : NativeScratchBuffer<iovec>.Create(bufferCount), buffers))
                {
                    msg.msg_iov = __buffers_native.Buffer;
                    num = I32.FromIsizeUnchecked(__sendmsg(I32.FromIsizeUnchecked(socket), &msg, socketFlags));
                }

                return num >= 0 ? IoResult.Ok(num) : IoResult.Err(GetLastSocketError());
            }

            return SendVectored(socket, buffers, bufferCount, socketFlags);
        }

        /// <summary>
        ///     Sends data from multiple buffers to an Ipv6 socket address.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="buffers">Pointer to an array of descriptors that reference the buffers containing the data to send.</param>
        /// <param name="bufferCount">The number of buffer descriptors.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <param name="socketAddress">Pointer to the destination Ipv6 socket address.</param>
        /// <returns>
        ///     An <see cref="IoResult" /> containing the number of bytes transferred on success, or the socket error on failure.
        /// </returns>
        /// <remarks>
        ///     Only the following flag value is honored:
        ///     <see cref="SocketFlags.DontRoute" />. Any other flags are silently ignored.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        public static IoResult SendToVectoredIpv6(nint socket, NativeIoSlice* buffers, int bufferCount, SocketFlags socketFlags, sockaddr_in6* socketAddress)
        {
            if (socketAddress != null)
            {
                msghdr msg = default;
                msg.msg_name = socketAddress;
                msg.msg_namelen = U32.FromI32Unchecked(Unsafe.SizeOf<sockaddr_in6>());
                msg.msg_iovlen = __get_msg_iovlen(bufferCount);

                int num;

                using (var __buffers_native = Build(bufferCount <= WinSock2.MAX_STACKALLOC_VECTORED_BUFFERS ? NativeScratchBuffer<iovec>.From(stackalloc iovec[bufferCount]) : NativeScratchBuffer<iovec>.Create(bufferCount), buffers))
                {
                    msg.msg_iov = __buffers_native.Buffer;
                    num = I32.FromIsizeUnchecked(__sendmsg(I32.FromIsizeUnchecked(socket), &msg, socketFlags));
                }

                return num >= 0 ? IoResult.Ok(num) : IoResult.Err(GetLastSocketError());
            }

            return SendVectored(socket, buffers, bufferCount, socketFlags);
        }

        /// <summary>
        ///     Receives data into multiple buffers on a connected socket.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="buffers">Pointer to an array of descriptors that reference the buffers to receive data into.</param>
        /// <param name="bufferCount">The number of buffer descriptors.</param>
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
        ///                 If the data was truncated, returns <see cref="IoResult.Err" /> with
        ///                 <see cref="SocketError.MessageSize" />, even if the underlying operation succeeded.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        public static IoResult ReceiveVectored(nint socket, NativeIoSlice* buffers, int bufferCount, SocketFlags socketFlags)
        {
            msghdr msg = default;
            msg.msg_iovlen = __get_msg_iovlen(bufferCount);

            int num;

            using (var __buffers_native = Build(bufferCount <= WinSock2.MAX_STACKALLOC_VECTORED_BUFFERS ? NativeScratchBuffer<iovec>.From(stackalloc iovec[bufferCount]) : NativeScratchBuffer<iovec>.Create(bufferCount), buffers))
            {
                msg.msg_iov = __buffers_native.Buffer;
                num = I32.FromIsizeUnchecked(__recvmsg(I32.FromIsizeUnchecked(socket), &msg, socketFlags));
            }

            if (num >= 0)
            {
                if (((SocketFlags)msg.msg_flags & SocketFlags.Truncated) != 0)
                    return IoResult.Err(SocketError.MessageSize);

                return IoResult.Ok(num);
            }

            return IoResult.Err(GetLastSocketError());
        }

        /// <summary>
        ///     Receives data into multiple buffers from an Ipv4 socket.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="buffers">Pointer to an array of descriptors that reference the buffers to receive data into.</param>
        /// <param name="bufferCount">The number of buffer descriptors.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <param name="socketAddress">Pointer to a buffer that receives the sender's Ipv4 socket address on success.</param>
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
        ///                 If the data was truncated, returns <see cref="IoResult.Err" /> with
        ///                 <see cref="SocketError.MessageSize" />, even if the underlying operation succeeded.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        public static IoResult ReceiveFromVectoredIpv4(nint socket, NativeIoSlice* buffers, int bufferCount, SocketFlags socketFlags, sockaddr_in4* socketAddress)
        {
            Unsafe.SkipInit(out sockaddr_in4 storage);

            msghdr msg = default;
            msg.msg_name = &storage;
            msg.msg_namelen = U32.FromI32Unchecked(Unsafe.SizeOf<sockaddr_in4>());
            msg.msg_iovlen = __get_msg_iovlen(bufferCount);

            int num;

            using (var __buffers_native = Build(bufferCount <= WinSock2.MAX_STACKALLOC_VECTORED_BUFFERS ? NativeScratchBuffer<iovec>.From(stackalloc iovec[bufferCount]) : NativeScratchBuffer<iovec>.Create(bufferCount), buffers))
            {
                msg.msg_iov = __buffers_native.Buffer;
                num = I32.FromIsizeUnchecked(__recvmsg(I32.FromIsizeUnchecked(socket), &msg, socketFlags));
            }

            if (num >= 0)
            {
                if (((SocketFlags)msg.msg_flags & SocketFlags.Truncated) != 0)
                    return IoResult.Err(SocketError.MessageSize);

                if (socketAddress != null)
                    Unsafe.AsRef<sockaddr_in4>(socketAddress) = storage;

                return IoResult.Ok(num);
            }

            return IoResult.Err(GetLastSocketError());
        }

        /// <summary>
        ///     Receives data into multiple buffers from an Ipv6 socket.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="buffers">Pointer to an array of descriptors that reference the buffers to receive data into.</param>
        /// <param name="bufferCount">The number of buffer descriptors.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <param name="socketAddress">Pointer to a buffer that receives the sender's Ipv6 socket address on success.</param>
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
        ///                 If the data was truncated, returns <see cref="IoResult.Err" /> with
        ///                 <see cref="SocketError.MessageSize" />, even if the underlying operation succeeded.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        public static IoResult ReceiveFromVectoredIpv6(nint socket, NativeIoSlice* buffers, int bufferCount, SocketFlags socketFlags, sockaddr_in6* socketAddress)
        {
            Unsafe.SkipInit(out sockaddr_in6 storage);

            msghdr msg = default;
            msg.msg_name = &storage;
            msg.msg_namelen = U32.FromI32Unchecked(Unsafe.SizeOf<sockaddr_in6>());
            msg.msg_iovlen = __get_msg_iovlen(bufferCount);

            int num;

            using (var __buffers_native = Build(bufferCount <= WinSock2.MAX_STACKALLOC_VECTORED_BUFFERS ? NativeScratchBuffer<iovec>.From(stackalloc iovec[bufferCount]) : NativeScratchBuffer<iovec>.Create(bufferCount), buffers))
            {
                msg.msg_iov = __buffers_native.Buffer;
                num = I32.FromIsizeUnchecked(__recvmsg(I32.FromIsizeUnchecked(socket), &msg, socketFlags));
            }

            if (num >= 0)
            {
                if (((SocketFlags)msg.msg_flags & SocketFlags.Truncated) != 0)
                    return IoResult.Err(SocketError.MessageSize);

                if (socketAddress != null)
                    Unsafe.AsRef<sockaddr_in6>(socketAddress) = storage;

                return IoResult.Ok(num);
            }

            return IoResult.Err(GetLastSocketError());
        }

        /// <summary>
        ///     Creates a <see cref="SocketPalImpl" /> populated with this platform's socket operations.
        /// </summary>
        /// <returns>A <see cref="SocketPalImpl" /> containing this platform's socket operations.</returns>
        public static SocketPalImpl GetImpl()
        {
            SocketPalImpl impl;
            impl.ADDRESS_FAMILY_INTER_NETWORK_V4 = ADDRESS_FAMILY_INTER_NETWORK_V4;
            impl.ADDRESS_FAMILY_INTER_NETWORK_V6 = ADDRESS_FAMILY_INTER_NETWORK_V6;
            impl.GetLastSocketError = &GetLastSocketError;
            impl.Startup = &Startup;
            impl.Cleanup = &Cleanup;
            impl.Create = &Create;
            impl.Close = &Close;
            impl.BindIpv4 = &BindIpv4;
            impl.BindIpv6 = &BindIpv6;
            impl.ConnectIpv4 = &ConnectIpv4;
            impl.ConnectIpv6 = &ConnectIpv6;
            impl.SetOption = &SetOption;
            impl.GetOption = &GetOption;
            impl.SetRawOption = &SetRawOption;
            impl.GetRawOption = &GetRawOption;
            impl.SetBlocking = &SetBlocking;
            impl.Poll = &Poll;
            impl.PollFlags = &PollFlags;
            impl.GetNameIpv4 = &GetNameIpv4;
            impl.GetNameIpv6 = &GetNameIpv6;
            impl.Send = &Send;
            impl.SendToIpv4 = &SendToIpv4;
            impl.SendToIpv6 = &SendToIpv6;
            impl.Receive = &Receive;
            impl.ReceiveFromIpv4 = &ReceiveFromIpv4;
            impl.ReceiveFromIpv6 = &ReceiveFromIpv6;
            impl.SendVectored = &SendVectored;
            impl.SendToVectoredIpv4 = &SendToVectoredIpv4;
            impl.SendToVectoredIpv6 = &SendToVectoredIpv6;
            impl.ReceiveVectored = &ReceiveVectored;
            impl.ReceiveFromVectoredIpv4 = &ReceiveFromVectoredIpv4;
            impl.ReceiveFromVectoredIpv6 = &ReceiveFromVectoredIpv6;
            return impl;
        }
    }
}