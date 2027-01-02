using System;
using System.Net.Sockets;
using System.Runtime.CompilerServices;

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Provides platform-abstracted socket operations.
    /// </summary>
    internal static unsafe class UnifiedSocketPal
    {
        /// <summary>
        ///     The platform-specific socket PAL implementation selected during initialization.
        /// </summary>
        private static readonly SocketPalImpl Impl;

        /// <summary>
        ///     Initializes the static members of this class.
        /// </summary>
        static UnifiedSocketPal()
        {
            SocketPalImpl impl;
            var isSupported = true;

            if (WindowsSocketPal.IsSupported)
            {
                impl = WindowsSocketPal.GetImpl();
            }
            else if (LinuxSocketPal.IsSupported)
            {
                impl = LinuxSocketPal.GetImpl();
            }
            else if (AppleSocketPal.IsSupported)
            {
                impl = AppleSocketPal.GetImpl();
            }
            else if (FreeBsdSocketPal.IsSupported)
            {
                impl = FreeBsdSocketPal.GetImpl();
            }
            else
            {
                impl = DummySocketPal.GetImpl();
                isSupported = false;
            }

            Impl = impl;
            IsSupported = isSupported;
        }

        /// <summary>
        ///     Gets the address family value for Ipv4 used by the current platform.
        /// </summary>
        public static ushort ADDRESS_FAMILY_INTER_NETWORK_V4 => Impl.ADDRESS_FAMILY_INTER_NETWORK_V4;

        /// <summary>
        ///     Gets the address family value for Ipv6 used by the current platform.
        /// </summary>
        public static ushort ADDRESS_FAMILY_INTER_NETWORK_V6 => Impl.ADDRESS_FAMILY_INTER_NETWORK_V6;

        /// <summary>
        ///     Gets a value indicating whether any platform-specific implementation is supported.
        /// </summary>
        public static bool IsSupported { get; }

        /// <summary>
        ///     Retrieves the last socket error code from the underlying platform.
        /// </summary>
        /// <returns>The last <see cref="SocketError" />.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SocketError GetLastSocketError() => Impl.GetLastSocketError();

        /// <summary>
        ///     Starts up the platform-specific socket subsystem.
        /// </summary>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SocketError Startup() => Impl.Startup();

        /// <summary>
        ///     Cleans up the platform-specific socket subsystem.
        /// </summary>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SocketError Cleanup() => Impl.Cleanup();

        /// <summary>
        ///     Creates a native socket handle.
        /// </summary>
        /// <param name="ipv6"><see langword="true" /> to create an Ipv6 socket; <see langword="false" /> for Ipv4.</param>
        /// <param name="socket">When this method returns, contains the native socket handle, or -1 on error.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SocketError Create(bool ipv6, out nint socket) => Impl.Create(ipv6, out socket);

        /// <summary>
        ///     Closes a native socket handle.
        /// </summary>
        /// <param name="socket">The native socket handle to close.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SocketError Close(nint socket) => Impl.Close(socket);

        /// <summary>
        ///     Binds a socket to an Ipv4 socket address.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="socketAddress">Pointer to the Ipv4 socket address.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SocketError BindIpv4(nint socket, sockaddr_in4* socketAddress) => Impl.BindIpv4(socket, socketAddress);

        /// <summary>
        ///     Binds a socket to an Ipv6 socket address.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="socketAddress">Pointer to the Ipv6 socket address.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SocketError BindIpv6(nint socket, sockaddr_in6* socketAddress) => Impl.BindIpv6(socket, socketAddress);

        /// <summary>
        ///     Connects a socket to an Ipv4 socket address.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="socketAddress">Pointer to the Ipv4 socket address.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SocketError ConnectIpv4(nint socket, sockaddr_in4* socketAddress) => Impl.ConnectIpv4(socket, socketAddress);

        /// <summary>
        ///     Connects a socket to an Ipv6 socket address.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="socketAddress">Pointer to the Ipv6 socket address.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SocketError ConnectIpv6(nint socket, sockaddr_in6* socketAddress) => Impl.ConnectIpv6(socket, socketAddress);

        /// <summary>
        ///     Sets a socket option.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="level">The option level.</param>
        /// <param name="name">The option name.</param>
        /// <param name="value">Pointer to the option value.</param>
        /// <param name="length">The length of the option value in bytes.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        /// <remarks>
        ///     Supported options and their value formats depend on the platform.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SocketError SetOption(nint socket, SocketOptionLevel level, SocketOptionName name, void* value, int length) => Impl.SetOption(socket, level, name, value, length);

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
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        /// <remarks>
        ///     Supported options and their value formats depend on the platform.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SocketError GetOption(nint socket, SocketOptionLevel level, SocketOptionName name, void* value, int* length) => Impl.GetOption(socket, level, name, value, length);

        /// <summary>
        ///     Sets a socket option.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="level">The native option level.</param>
        /// <param name="name">The native option name.</param>
        /// <param name="value">Pointer to the option value.</param>
        /// <param name="length">The length of the option value in bytes.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SocketError SetRawOption(nint socket, int level, int name, void* value, int length) => Impl.SetRawOption(socket, level, name, value, length);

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
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SocketError GetRawOption(nint socket, int level, int name, void* value, int* length) => Impl.GetRawOption(socket, level, name, value, length);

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
        public static SocketError SetBlocking(nint socket, bool blocking) => Impl.SetBlocking(socket, blocking);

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
        public static SocketError Poll(nint socket, int microseconds, SelectMode mode, out bool status) => Impl.Poll(socket, microseconds, mode, out status);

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
        public static SocketError PollFlags(nint socket, int microseconds, SelectModeFlags inFlags, out SelectModeFlags outFlags) => Impl.PollFlags(socket, microseconds, inFlags, out outFlags);

        /// <summary>
        ///     Gets the local name (socket address) of an Ipv4 socket.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="socketAddress">Pointer to a buffer that receives the local Ipv4 socket address on success.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SocketError GetNameIpv4(nint socket, sockaddr_in4* socketAddress) => Impl.GetNameIpv4(socket, socketAddress);

        /// <summary>
        ///     Gets the local name (socket address) of an Ipv6 socket.
        /// </summary>
        /// <param name="socket">The socket handle.</param>
        /// <param name="socketAddress">Pointer to a buffer that receives the local Ipv6 socket address on success.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SocketError GetNameIpv6(nint socket, sockaddr_in6* socketAddress) => Impl.GetNameIpv6(socket, socketAddress);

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
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        /// <remarks>
        ///     Only the following flag value is honored:
        ///     <see cref="SocketFlags.DontRoute" />. Any other flags are silently ignored.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IoResult Send(nint socket, void* buffer, int length, SocketFlags socketFlags) => Impl.Send(socket, buffer, length, socketFlags);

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
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        /// <remarks>
        ///     Only the following flag value is honored:
        ///     <see cref="SocketFlags.DontRoute" />. Any other flags are silently ignored.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IoResult SendToIpv4(nint socket, void* buffer, int length, SocketFlags socketFlags, sockaddr_in4* socketAddress) => Impl.SendToIpv4(socket, buffer, length, socketFlags, socketAddress);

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
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        /// <remarks>
        ///     Only the following flag value is honored:
        ///     <see cref="SocketFlags.DontRoute" />. Any other flags are silently ignored.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IoResult SendToIpv6(nint socket, void* buffer, int length, SocketFlags socketFlags, sockaddr_in6* socketAddress) => Impl.SendToIpv6(socket, buffer, length, socketFlags, socketAddress);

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
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        /// <remarks>
        ///     Only the following flag value is honored:
        ///     <see cref="SocketFlags.Peek" />. Any other flags are silently ignored.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IoResult Receive(nint socket, void* buffer, int length, SocketFlags socketFlags) => Impl.Receive(socket, buffer, length, socketFlags);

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
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        /// <remarks>
        ///     Only the following flag value is honored:
        ///     <see cref="SocketFlags.Peek" />. Any other flags are silently ignored.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IoResult ReceiveFromIpv4(nint socket, void* buffer, int length, SocketFlags socketFlags, sockaddr_in4* socketAddress) => Impl.ReceiveFromIpv4(socket, buffer, length, socketFlags, socketAddress);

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
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        /// <remarks>
        ///     Only the following flag value is honored:
        ///     <see cref="SocketFlags.Peek" />. Any other flags are silently ignored.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IoResult ReceiveFromIpv6(nint socket, void* buffer, int length, SocketFlags socketFlags, sockaddr_in6* socketAddress) => Impl.ReceiveFromIpv6(socket, buffer, length, socketFlags, socketAddress);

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
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the native buffer descriptors on Windows and
        ///     <paramref name="bufferCount" /> is greater than <c>32</c>.
        /// </exception>
        /// <exception cref="OverflowException">
        ///     Thrown when the required native buffer descriptor allocation size overflows a signed native-sized
        ///     integer in the .NET Standard 2.1 or .NET 5 builds on 32-bit Windows and <paramref name="bufferCount" />
        ///     is greater than <c>32</c>.
        /// </exception>
        /// <remarks>
        ///     Only the following flag value is honored:
        ///     <see cref="SocketFlags.DontRoute" />. Any other flags are silently ignored.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IoResult SendVectored(nint socket, NativeIoSlice* buffers, int bufferCount, SocketFlags socketFlags) => Impl.SendVectored(socket, buffers, bufferCount, socketFlags);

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
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the native buffer descriptors on Windows and
        ///     <paramref name="bufferCount" /> is greater than <c>32</c>.
        /// </exception>
        /// <exception cref="OverflowException">
        ///     Thrown when the required native buffer descriptor allocation size overflows a signed native-sized
        ///     integer in the .NET Standard 2.1 or .NET 5 builds on 32-bit Windows and <paramref name="bufferCount" />
        ///     is greater than <c>32</c>.
        /// </exception>
        /// <remarks>
        ///     Only the following flag value is honored:
        ///     <see cref="SocketFlags.DontRoute" />. Any other flags are silently ignored.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IoResult SendToVectoredIpv4(nint socket, NativeIoSlice* buffers, int bufferCount, SocketFlags socketFlags, sockaddr_in4* socketAddress) => Impl.SendToVectoredIpv4(socket, buffers, bufferCount, socketFlags, socketAddress);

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
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the native buffer descriptors on Windows and
        ///     <paramref name="bufferCount" /> is greater than <c>32</c>.
        /// </exception>
        /// <exception cref="OverflowException">
        ///     Thrown when the required native buffer descriptor allocation size overflows a signed native-sized
        ///     integer in the .NET Standard 2.1 or .NET 5 builds on 32-bit Windows and <paramref name="bufferCount" />
        ///     is greater than <c>32</c>.
        /// </exception>
        /// <remarks>
        ///     Only the following flag value is honored:
        ///     <see cref="SocketFlags.DontRoute" />. Any other flags are silently ignored.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static IoResult SendToVectoredIpv6(nint socket, NativeIoSlice* buffers, int bufferCount, SocketFlags socketFlags, sockaddr_in6* socketAddress) => Impl.SendToVectoredIpv6(socket, buffers, bufferCount, socketFlags, socketAddress);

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
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the native buffer descriptors on Windows and
        ///     <paramref name="bufferCount" /> is greater than <c>32</c>.
        /// </exception>
        /// <exception cref="OverflowException">
        ///     Thrown when the required native buffer descriptor allocation size overflows a signed native-sized
        ///     integer in the .NET Standard 2.1 or .NET 5 builds on 32-bit Windows and <paramref name="bufferCount" />
        ///     is greater than <c>32</c>.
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
        public static IoResult ReceiveVectored(nint socket, NativeIoSlice* buffers, int bufferCount, SocketFlags socketFlags) => Impl.ReceiveVectored(socket, buffers, bufferCount, socketFlags);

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
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the native buffer descriptors on Windows and
        ///     <paramref name="bufferCount" /> is greater than <c>32</c>.
        /// </exception>
        /// <exception cref="OverflowException">
        ///     Thrown when the required native buffer descriptor allocation size overflows a signed native-sized
        ///     integer in the .NET Standard 2.1 or .NET 5 builds on 32-bit Windows and <paramref name="bufferCount" />
        ///     is greater than <c>32</c>.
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
        public static IoResult ReceiveFromVectoredIpv4(nint socket, NativeIoSlice* buffers, int bufferCount, SocketFlags socketFlags, sockaddr_in4* socketAddress) => Impl.ReceiveFromVectoredIpv4(socket, buffers, bufferCount, socketFlags, socketAddress);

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
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when the current platform has no native socket implementation.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the native buffer descriptors on Windows and
        ///     <paramref name="bufferCount" /> is greater than <c>32</c>.
        /// </exception>
        /// <exception cref="OverflowException">
        ///     Thrown when the required native buffer descriptor allocation size overflows a signed native-sized
        ///     integer in the .NET Standard 2.1 or .NET 5 builds on 32-bit Windows and <paramref name="bufferCount" />
        ///     is greater than <c>32</c>.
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
        public static IoResult ReceiveFromVectoredIpv6(nint socket, NativeIoSlice* buffers, int bufferCount, SocketFlags socketFlags, sockaddr_in6* socketAddress) => Impl.ReceiveFromVectoredIpv6(socket, buffers, bufferCount, socketFlags, socketAddress);
    }
}