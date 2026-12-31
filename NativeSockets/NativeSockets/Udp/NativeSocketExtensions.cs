using System;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Provides extension methods for <see cref="NativeSocket" />.
    /// </summary>
    public static unsafe class NativeSocketExtensions
    {
        /// <summary>
        ///     Enables or disables dual-mode (Ipv6/Ipv4) on an Ipv6 socket.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="dualMode">true to enable dual-mode; false to disable.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError SetDualMode(this NativeSocket socket, bool dualMode)
        {
            var optionValue = dualMode ? 0 : 1;
            return socket.SetOption(SocketOptionLevel.IPv6, SocketOptionName.IPv6Only, MemoryMarshalHelpers.AsReadOnlyBytes(ref optionValue));
        }

        /// <summary>
        ///     Sets whether the socket allows its local socket address to be reused.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="reuseAddress">true to allow the local socket address to be reused; false to disallow.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError SetReuseAddress(this NativeSocket socket, bool reuseAddress)
        {
            var optionValue = reuseAddress ? 1 : 0;

            if (!OsName.IsWindows())
            {
                var error = socket.SetOption(SocketOptionLevel.Socket, SocketOptionName.ReuseUnicastPort, MemoryMarshalHelpers.AsReadOnlyBytes(ref optionValue));
                if (error != SocketError.Success)
                    return error;
            }

            return socket.SetOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, MemoryMarshalHelpers.AsReadOnlyBytes(ref optionValue));
        }

        /// <summary>
        ///     Sets whether the socket should not fragment Ipv4 packets.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="dontFragment">true to not fragment packets; false otherwise.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError SetDontFragment(this NativeSocket socket, bool dontFragment)
        {
            var optionValue = dontFragment ? OsName.IsLinux() ? 2 : 1 : 0;
            return socket.SetOption(SocketOptionLevel.IP, SocketOptionName.DontFragment, MemoryMarshalHelpers.AsReadOnlyBytes(ref optionValue));
        }

        /// <summary>
        ///     Sets whether the socket should not route packets.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="dontRoute">true to not route packets; false otherwise.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError SetDontRoute(this NativeSocket socket, bool dontRoute)
        {
            var optionValue = dontRoute ? 1 : 0;
            return socket.SetOption(SocketOptionLevel.Socket, SocketOptionName.DontRoute, MemoryMarshalHelpers.AsReadOnlyBytes(ref optionValue));
        }

        /// <summary>
        ///     Sets whether the socket can send broadcast packets.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="enableBroadcast">true to enable broadcasting; false to disable.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError SetEnableBroadcast(this NativeSocket socket, bool enableBroadcast)
        {
            var optionValue = enableBroadcast ? 1 : 0;
            return socket.SetOption(SocketOptionLevel.Socket, SocketOptionName.Broadcast, MemoryMarshalHelpers.AsReadOnlyBytes(ref optionValue));
        }

        /// <summary>
        ///     Sets the Ipv4 time-to-live or Ipv6 hop limit for the socket.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="ttl">The time-to-live value or hop limit.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError SetTtl(this NativeSocket socket, int ttl) => socket.IsIpv4 ? socket.SetOption(SocketOptionLevel.IP, SocketOptionName.IpTimeToLive, MemoryMarshalHelpers.AsReadOnlyBytes(ref ttl)) : socket.SetOption(SocketOptionLevel.IPv6, SocketOptionName.HopLimit, MemoryMarshalHelpers.AsReadOnlyBytes(ref ttl));

        /// <summary>
        ///     Sets the size of the send buffer for the socket.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="sendBufferSize">The size of the send buffer, in bytes.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError SetSendBufferSize(this NativeSocket socket, int sendBufferSize) => socket.SetOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, MemoryMarshalHelpers.AsReadOnlyBytes(ref sendBufferSize));

        /// <summary>
        ///     Sets the size of the receive buffer for the socket.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="receiveBufferSize">The size of the receive buffer, in bytes.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError SetReceiveBufferSize(this NativeSocket socket, int receiveBufferSize) => socket.SetOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, MemoryMarshalHelpers.AsReadOnlyBytes(ref receiveBufferSize));

        /// <summary>
        ///     Sets the send timeout for the socket.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="milliseconds">The send timeout in milliseconds, or <c>0</c> for no timeout.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError SetSendTimeout(this NativeSocket socket, int milliseconds)
        {
            if (!OsName.IsWindows())
            {
                UnixTimeValue timeout = default;
                UnixNativeLib.MillisecondsToTimeValue(milliseconds, ref timeout);

                return socket.SetOption(SocketOptionLevel.Socket, SocketOptionName.SendTimeout, MemoryMarshalHelpers.AsReadOnlyBytes(ref timeout));
            }

            return socket.SetOption(SocketOptionLevel.Socket, SocketOptionName.SendTimeout, MemoryMarshalHelpers.AsReadOnlyBytes(ref milliseconds));
        }

        /// <summary>
        ///     Sets the receive timeout for the socket.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="milliseconds">The receive timeout in milliseconds, or <c>0</c> for no timeout.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError SetReceiveTimeout(this NativeSocket socket, int milliseconds)
        {
            if (!OsName.IsWindows())
            {
                UnixTimeValue timeout = default;
                UnixNativeLib.MillisecondsToTimeValue(milliseconds, ref timeout);

                return socket.SetOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveTimeout, MemoryMarshalHelpers.AsReadOnlyBytes(ref timeout));
            }

            return socket.SetOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveTimeout, MemoryMarshalHelpers.AsReadOnlyBytes(ref milliseconds));
        }

        /// <summary>
        ///     Binds a socket to a socket address.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="socketAddress">The <see cref="NativeSocketAddress" /> to bind to.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError Bind(this NativeSocket socket, NativeSocketAddress socketAddress) => socket.IsIpv4 ? SocketPal.BindIpv4(socket.Handle, (sockaddr_in4*)&socketAddress) : SocketPal.BindIpv6(socket.Handle, (sockaddr_in6*)&socketAddress);

        /// <summary>
        ///     Connects a socket to a socket address.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="socketAddress">The <see cref="NativeSocketAddress" /> to connect to.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError Connect(this NativeSocket socket, NativeSocketAddress socketAddress) => socket.IsIpv4 ? SocketPal.ConnectIpv4(socket.Handle, (sockaddr_in4*)&socketAddress) : SocketPal.ConnectIpv6(socket.Handle, (sockaddr_in6*)&socketAddress);

        /// <summary>
        ///     Sets a socket option.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="level">The option level.</param>
        /// <param name="name">The option name.</param>
        /// <param name="value">The option value.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        /// <remarks>
        ///     Supported options and their value formats depend on the platform.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError SetOption(this NativeSocket socket, SocketOptionLevel level, SocketOptionName name, ReadOnlySpan<byte> value)
        {
            fixed (void* pValue = &MemoryMarshal.GetReference(value))
            {
                return SocketPal.SetOption(socket.Handle, level, name, pValue, value.Length);
            }
        }

        /// <summary>
        ///     Gets a socket option.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="level">The option level.</param>
        /// <param name="name">The option name.</param>
        /// <param name="value">The buffer to receive the option value, sliced to the actual length on success.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        /// <remarks>
        ///     Supported options and their value formats depend on the platform.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError GetOption(this NativeSocket socket, SocketOptionLevel level, SocketOptionName name, ref Span<byte> value)
        {
            var length = value.Length;
            SocketError error;
            fixed (void* pValue = &MemoryMarshal.GetReference(value))
            {
                error = SocketPal.GetOption(socket.Handle, level, name, pValue, &length);
            }

            if (error == SocketError.Success)
                value = value.Slice(0, length);

            return error;
        }

        /// <summary>
        ///     Sets a socket option.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="level">The native option level.</param>
        /// <param name="name">The native option name.</param>
        /// <param name="value">The option value.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError SetRawOption(this NativeSocket socket, int level, int name, ReadOnlySpan<byte> value)
        {
            fixed (void* pValue = &MemoryMarshal.GetReference(value))
            {
                return SocketPal.SetRawOption(socket.Handle, level, name, pValue, value.Length);
            }
        }

        /// <summary>
        ///     Gets a socket option.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="level">The native option level.</param>
        /// <param name="name">The native option name.</param>
        /// <param name="value">The buffer to receive the option value, sliced to the actual length on success.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError GetRawOption(this NativeSocket socket, int level, int name, ref Span<byte> value)
        {
            var length = value.Length;
            SocketError error;
            fixed (void* pValue = &MemoryMarshal.GetReference(value))
            {
                error = SocketPal.GetRawOption(socket.Handle, level, name, pValue, &length);
            }

            if (error == SocketError.Success)
                value = value.Slice(0, length);

            return error;
        }

        /// <summary>
        ///     Sets a socket's blocking mode.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="blocking">true for blocking; false for non-blocking.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError SetBlocking(this NativeSocket socket, bool blocking) => SocketPal.SetBlocking(socket.Handle, blocking);

        /// <summary>
        ///     Polls a socket for pending events.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError Poll(this NativeSocket socket, int microseconds, SelectMode mode, out bool status) => SocketPal.Poll(socket.Handle, microseconds, mode, out status);

        /// <summary>
        ///     Polls a socket for pending events.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError PollFlags(this NativeSocket socket, int microseconds, SelectModeFlags inFlags, out SelectModeFlags outFlags) => SocketPal.PollFlags(socket.Handle, microseconds, inFlags, out outFlags);

        /// <summary>
        ///     Gets the local name (socket address) of a socket.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="socketAddress">
        ///     When this method returns successfully, contains the local
        ///     <see cref="NativeSocketAddress" />.
        /// </param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        [return: MustBeUsed]
        public static SocketError GetName(this NativeSocket socket, out NativeSocketAddress socketAddress)
        {
            Unsafe.SkipInit(out socketAddress);

            SocketError result;
            fixed (void* pAddress = &socketAddress)
            {
                result = socket.IsIpv4 ? SocketPal.GetNameIpv4(socket.Handle, (sockaddr_in4*)pAddress) : SocketPal.GetNameIpv6(socket.Handle, (sockaddr_in6*)pAddress);
            }

            if (socket.IsIpv4 && result == SocketError.Success)
                UnsafeUtilities.Set(ref Unsafe.AddByteOffset(ref Unsafe.As<NativeSocketAddress, byte>(ref socketAddress), Isize.FromI32Unchecked(16)), U8.FromI32Unchecked(0), Usize.FromI32Unchecked(12));

            return result;
        }

        /// <summary>
        ///     Sends data on a connected socket.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static IoResult Send(this NativeSocket socket, ReadOnlySpan<byte> buffer, SocketFlags socketFlags)
        {
            fixed (void* pBuffer = &MemoryMarshal.GetReference(buffer))
            {
                return SocketPal.Send(socket.Handle, pBuffer, buffer.Length, socketFlags);
            }
        }

        /// <summary>
        ///     Sends data to a socket address.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static IoResult SendTo(this NativeSocket socket, ReadOnlySpan<byte> buffer, SocketFlags socketFlags, in NativeSocketAddress socketAddress)
        {
            fixed (void* pBuffer = &MemoryMarshal.GetReference(buffer))
            {
                fixed (void* pAddress = &socketAddress)
                {
                    return socket.IsIpv4 ? SocketPal.SendToIpv4(socket.Handle, pBuffer, buffer.Length, socketFlags, (sockaddr_in4*)pAddress) : SocketPal.SendToIpv6(socket.Handle, pBuffer, buffer.Length, socketFlags, (sockaddr_in6*)pAddress);
                }
            }
        }

        /// <summary>
        ///     Receives data on a connected socket.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static IoResult Receive(this NativeSocket socket, Span<byte> buffer, SocketFlags socketFlags)
        {
            fixed (void* pBuffer = &MemoryMarshal.GetReference(buffer))
            {
                return SocketPal.Receive(socket.Handle, pBuffer, buffer.Length, socketFlags);
            }
        }

        /// <summary>
        ///     Receives data from a socket.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        [return: MustBeUsed]
        public static IoResult ReceiveFrom(this NativeSocket socket, Span<byte> buffer, SocketFlags socketFlags, out NativeSocketAddress socketAddress)
        {
            Unsafe.SkipInit(out socketAddress);

            IoResult result;
            fixed (void* pBuffer = &MemoryMarshal.GetReference(buffer))
            {
                fixed (void* pAddress = &socketAddress)
                {
                    result = socket.IsIpv4 ? SocketPal.ReceiveFromIpv4(socket.Handle, pBuffer, buffer.Length, socketFlags, (sockaddr_in4*)pAddress) : SocketPal.ReceiveFromIpv6(socket.Handle, pBuffer, buffer.Length, socketFlags, (sockaddr_in6*)pAddress);
                }
            }

            if (socket.IsIpv4 && result.SocketError == SocketError.Success)
                UnsafeUtilities.Set(ref Unsafe.AddByteOffset(ref Unsafe.As<NativeSocketAddress, byte>(ref socketAddress), Isize.FromI32Unchecked(16)), U8.FromI32Unchecked(0), Usize.FromI32Unchecked(12));

            return result;
        }

        /// <summary>
        ///     Sends data from multiple buffers on a connected socket.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static IoResult SendVectored(this NativeSocket socket, ReadOnlySpan<NativeIoSlice> buffers, SocketFlags socketFlags)
        {
            fixed (NativeIoSlice* pBuffer = &MemoryMarshal.GetReference(buffers))
            {
                return SocketPal.SendVectored(socket.Handle, pBuffer, buffers.Length, socketFlags);
            }
        }

        /// <summary>
        ///     Sends data from multiple buffers to a socket address.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static IoResult SendToVectored(this NativeSocket socket, ReadOnlySpan<NativeIoSlice> buffers, SocketFlags socketFlags, in NativeSocketAddress socketAddress)
        {
            fixed (NativeIoSlice* pBuffer = &MemoryMarshal.GetReference(buffers))
            {
                fixed (void* pAddress = &socketAddress)
                {
                    return socket.IsIpv4 ? SocketPal.SendToVectoredIpv4(socket.Handle, pBuffer, buffers.Length, socketFlags, (sockaddr_in4*)pAddress) : SocketPal.SendToVectoredIpv6(socket.Handle, pBuffer, buffers.Length, socketFlags, (sockaddr_in6*)pAddress);
                }
            }
        }

        /// <summary>
        ///     Receives data into multiple buffers on a connected socket.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static IoResult ReceiveVectored(this NativeSocket socket, Span<NativeIoSlice> buffers, SocketFlags socketFlags)
        {
            fixed (NativeIoSlice* pBuffer = &MemoryMarshal.GetReference(buffers))
            {
                return SocketPal.ReceiveVectored(socket.Handle, pBuffer, buffers.Length, socketFlags);
            }
        }

        /// <summary>
        ///     Receives data into multiple buffers from a socket.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        [return: MustBeUsed]
        public static IoResult ReceiveFromVectored(this NativeSocket socket, Span<NativeIoSlice> buffers, SocketFlags socketFlags, out NativeSocketAddress socketAddress)
        {
            Unsafe.SkipInit(out socketAddress);

            IoResult result;
            fixed (NativeIoSlice* pBuffer = &MemoryMarshal.GetReference(buffers))
            {
                fixed (void* pAddress = &socketAddress)
                {
                    result = socket.IsIpv4 ? SocketPal.ReceiveFromVectoredIpv4(socket.Handle, pBuffer, buffers.Length, socketFlags, (sockaddr_in4*)pAddress) : SocketPal.ReceiveFromVectoredIpv6(socket.Handle, pBuffer, buffers.Length, socketFlags, (sockaddr_in6*)pAddress);
                }
            }

            if (socket.IsIpv4 && result.SocketError == SocketError.Success)
                UnsafeUtilities.Set(ref Unsafe.AddByteOffset(ref Unsafe.As<NativeSocketAddress, byte>(ref socketAddress), Isize.FromI32Unchecked(16)), U8.FromI32Unchecked(0), Usize.FromI32Unchecked(12));

            return result;
        }
    }
}