using System;
using System.Buffers;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Provides managed virtual socket operations backed by <see cref="Socket" />.
    /// </summary>
    internal static partial class ManagedVirtualSocketPalImpl
    {
        /// <summary>
        ///     The thread-local set of socket lists to check for readability, writability, and errors.
        /// </summary>
        [ThreadStatic]
        private static CheckLists _checkLists;

        /// <summary>
        ///     Closes a managed socket.
        /// </summary>
        /// <param name="socket">The managed socket.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     Exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [return: MustBeUsed]
        public static SocketError Close(Socket socket)
        {
            try
            {
                socket.Dispose();
                return SocketError.Success;
            }
            catch (SocketException ex)
            {
                return ex.SocketErrorCode;
            }
            catch (ObjectDisposedException)
            {
                return SocketError.NotSocket;
            }
            catch
            {
                return SocketError.SocketError;
            }
        }

        /// <summary>
        ///     Enables or disables dual-mode (Ipv6/Ipv4) on an Ipv6 socket.
        /// </summary>
        /// <param name="socket">The managed socket.</param>
        /// <param name="dualMode">true to enable dual-mode; false to disable.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     Exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [return: MustBeUsed]
        public static SocketError SetDualMode(Socket socket, bool dualMode)
        {
            try
            {
                socket.DualMode = dualMode;
                return SocketError.Success;
            }
            catch (SocketException ex)
            {
                return ex.SocketErrorCode;
            }
            catch (ObjectDisposedException)
            {
                return SocketError.NotSocket;
            }
            catch
            {
                return SocketError.SocketError;
            }
        }

        /// <summary>
        ///     Sets whether the socket allows its local socket address to be reused.
        /// </summary>
        /// <param name="socket">The managed socket.</param>
        /// <param name="reuseAddress">true to allow the local socket address to be reused; false to disallow.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     Exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [return: MustBeUsed]
        public static SocketError SetReuseAddress(Socket socket, bool reuseAddress)
        {
            try
            {
                socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, reuseAddress);
                return SocketError.Success;
            }
            catch (SocketException ex)
            {
                return ex.SocketErrorCode;
            }
            catch (ObjectDisposedException)
            {
                return SocketError.NotSocket;
            }
            catch
            {
                return SocketError.SocketError;
            }
        }

        /// <summary>
        ///     Sets whether the socket should not fragment Ipv4 packets.
        /// </summary>
        /// <param name="socket">The managed socket.</param>
        /// <param name="dontFragment">true to not fragment packets; false otherwise.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     Exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [return: MustBeUsed]
        public static SocketError SetDontFragment(Socket socket, bool dontFragment)
        {
            try
            {
                socket.DontFragment = dontFragment;
                return SocketError.Success;
            }
            catch (SocketException ex)
            {
                return ex.SocketErrorCode;
            }
            catch (ObjectDisposedException)
            {
                return SocketError.NotSocket;
            }
            catch (NotSupportedException)
            {
                return SocketError.AddressFamilyNotSupported;
            }
            catch
            {
                return SocketError.SocketError;
            }
        }

        /// <summary>
        ///     Sets whether the socket should not route packets.
        /// </summary>
        /// <param name="socket">The managed socket.</param>
        /// <param name="dontRoute">true to not route packets; false otherwise.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     Exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [return: MustBeUsed]
        public static SocketError SetDontRoute(Socket socket, bool dontRoute)
        {
            try
            {
                socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.DontRoute, dontRoute);
                return SocketError.Success;
            }
            catch (SocketException ex)
            {
                return ex.SocketErrorCode;
            }
            catch (ObjectDisposedException)
            {
                return SocketError.NotSocket;
            }
            catch
            {
                return SocketError.SocketError;
            }
        }

        /// <summary>
        ///     Sets whether the socket can send broadcast packets.
        /// </summary>
        /// <param name="socket">The managed socket.</param>
        /// <param name="enableBroadcast">true to enable broadcasting; false to disable.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     Exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [return: MustBeUsed]
        public static SocketError SetEnableBroadcast(Socket socket, bool enableBroadcast)
        {
            try
            {
                socket.EnableBroadcast = enableBroadcast;
                return SocketError.Success;
            }
            catch (SocketException ex)
            {
                return ex.SocketErrorCode;
            }
            catch (ObjectDisposedException)
            {
                return SocketError.NotSocket;
            }
            catch
            {
                return SocketError.SocketError;
            }
        }

        /// <summary>
        ///     Sets the Ipv4 time-to-live or Ipv6 hop limit for the socket.
        /// </summary>
        /// <param name="socket">The managed socket.</param>
        /// <param name="ttl">The time-to-live value or hop limit.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     Exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [return: MustBeUsed]
        public static SocketError SetTtl(Socket socket, int ttl)
        {
            try
            {
                if (socket.AddressFamily == AddressFamily.InterNetwork)
                    socket.SetSocketOption(SocketOptionLevel.IP, SocketOptionName.IpTimeToLive, ttl);
                else
                    socket.SetSocketOption(SocketOptionLevel.IPv6, SocketOptionName.HopLimit, ttl);

                return SocketError.Success;
            }
            catch (SocketException ex)
            {
                return ex.SocketErrorCode;
            }
            catch (ObjectDisposedException)
            {
                return SocketError.NotSocket;
            }
            catch
            {
                return SocketError.SocketError;
            }
        }

        /// <summary>
        ///     Sets the size of the send buffer for the socket.
        /// </summary>
        /// <param name="socket">The managed socket.</param>
        /// <param name="sendBufferSize">The size of the send buffer, in bytes.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     Exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [return: MustBeUsed]
        public static SocketError SetSendBufferSize(Socket socket, int sendBufferSize)
        {
            try
            {
                socket.SendBufferSize = sendBufferSize;
                return SocketError.Success;
            }
            catch (SocketException ex)
            {
                return ex.SocketErrorCode;
            }
            catch (ObjectDisposedException)
            {
                return SocketError.NotSocket;
            }
            catch (ArgumentOutOfRangeException)
            {
                return SocketError.InvalidArgument;
            }
            catch
            {
                return SocketError.SocketError;
            }
        }

        /// <summary>
        ///     Sets the size of the receive buffer for the socket.
        /// </summary>
        /// <param name="socket">The managed socket.</param>
        /// <param name="receiveBufferSize">The size of the receive buffer, in bytes.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     Exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [return: MustBeUsed]
        public static SocketError SetReceiveBufferSize(Socket socket, int receiveBufferSize)
        {
            try
            {
                socket.ReceiveBufferSize = receiveBufferSize;
                return SocketError.Success;
            }
            catch (SocketException ex)
            {
                return ex.SocketErrorCode;
            }
            catch (ObjectDisposedException)
            {
                return SocketError.NotSocket;
            }
            catch (ArgumentOutOfRangeException)
            {
                return SocketError.InvalidArgument;
            }
            catch
            {
                return SocketError.SocketError;
            }
        }

        /// <summary>
        ///     Sets the send timeout for the socket.
        /// </summary>
        /// <param name="socket">The managed socket.</param>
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
        public static SocketError SetSendTimeout(Socket socket, int milliseconds)
        {
            try
            {
                socket.SendTimeout = milliseconds;
                return SocketError.Success;
            }
            catch (SocketException ex)
            {
                return ex.SocketErrorCode;
            }
            catch (ObjectDisposedException)
            {
                return SocketError.NotSocket;
            }
            catch (ArgumentOutOfRangeException)
            {
                return SocketError.InvalidArgument;
            }
            catch
            {
                return SocketError.SocketError;
            }
        }

        /// <summary>
        ///     Sets the receive timeout for the socket.
        /// </summary>
        /// <param name="socket">The managed socket.</param>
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
        public static SocketError SetReceiveTimeout(Socket socket, int milliseconds)
        {
            try
            {
                socket.ReceiveTimeout = milliseconds;
                return SocketError.Success;
            }
            catch (SocketException ex)
            {
                return ex.SocketErrorCode;
            }
            catch (ObjectDisposedException)
            {
                return SocketError.NotSocket;
            }
            catch (ArgumentOutOfRangeException)
            {
                return SocketError.InvalidArgument;
            }
            catch
            {
                return SocketError.SocketError;
            }
        }

        /// <summary>
        ///     Binds a socket to a socket address.
        /// </summary>
        /// <param name="socket">The managed socket.</param>
        /// <param name="socketAddress">The <see cref="NativeSocketAddress" /> to bind to.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="OutOfMemoryException">Thrown when memory allocation fails while preparing the socket address.</exception>
        /// <remarks>
        ///     Exceptions from the socket operation are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [return: MustBeUsed]
        public static SocketError Bind(Socket socket, NativeSocketAddress socketAddress)
        {
            var error = socketAddress.ToIpEndPoint(out var ipEndPoint);
            if (error != SocketError.Success)
                return error;

            try
            {
                socket.Bind(ipEndPoint!);
                return SocketError.Success;
            }
            catch (SocketException ex)
            {
                return ex.SocketErrorCode;
            }
            catch (ObjectDisposedException)
            {
                return SocketError.NotSocket;
            }
            catch (SecurityException)
            {
                return SocketError.AccessDenied;
            }
            catch
            {
                return SocketError.SocketError;
            }
        }

        /// <summary>
        ///     Connects a socket to a socket address.
        /// </summary>
        /// <param name="socket">The managed socket.</param>
        /// <param name="socketAddress">The <see cref="NativeSocketAddress" /> to connect to.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="OutOfMemoryException">Thrown when memory allocation fails while preparing the socket address.</exception>
        /// <remarks>
        ///     Exceptions from the socket operation are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [return: MustBeUsed]
        public static SocketError Connect(Socket socket, NativeSocketAddress socketAddress)
        {
            var error = socketAddress.ToIpEndPoint(out var ipEndPoint);
            if (error != SocketError.Success)
                return error;

            try
            {
                socket.Connect(ipEndPoint!);
                return SocketError.Success;
            }
            catch (SocketException ex)
            {
                return ex.SocketErrorCode;
            }
            catch (ObjectDisposedException)
            {
                return SocketError.NotSocket;
            }
            catch (SecurityException)
            {
                return SocketError.AccessDenied;
            }
            catch (InvalidOperationException)
            {
                return SocketError.IsConnected;
            }
            catch
            {
                return SocketError.SocketError;
            }
        }

        /// <summary>
        ///     Sets a socket option.
        /// </summary>
        /// <param name="socket">The managed socket.</param>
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
        public static SocketError SetOption(Socket socket, SocketOptionLevel level, SocketOptionName name, ReadOnlySpan<byte> value)
        {
            try
            {
                socket.SetSocketOption(level, name, value.ToArray());
                return SocketError.Success;
            }
            catch (SocketException ex)
            {
                return ex.SocketErrorCode;
            }
            catch (ObjectDisposedException)
            {
                return SocketError.NotSocket;
            }
            catch
            {
                return SocketError.SocketError;
            }
        }

        /// <summary>
        ///     Gets a socket option.
        /// </summary>
        /// <param name="socket">The managed socket.</param>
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
        public static SocketError GetOption(Socket socket, SocketOptionLevel level, SocketOptionName name, ref Span<byte> value)
        {
            try
            {
                var bytes = socket.GetSocketOption(level, name, value.Length).AsSpan();
                if (bytes.TryCopyTo(value))
                {
                    value = value.Slice(0, bytes.Length);
                    return SocketError.Success;
                }

                return SocketError.NoBufferSpaceAvailable;
            }
            catch (SocketException ex)
            {
                return ex.SocketErrorCode;
            }
            catch (ObjectDisposedException)
            {
                return SocketError.NotSocket;
            }
            catch
            {
                return SocketError.SocketError;
            }
        }

        /// <summary>
        ///     Sets a socket option.
        /// </summary>
        /// <param name="socket">The managed socket.</param>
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
        public static SocketError SetRawOption(Socket socket, int level, int name, ReadOnlySpan<byte> value)
        {
#if NET5_0_OR_GREATER
            try
            {
                socket.SetRawSocketOption(level, name, value);
                return SocketError.Success;
            }
            catch (SocketException ex)
            {
                return ex.SocketErrorCode;
            }
            catch (ObjectDisposedException)
            {
                return SocketError.NotSocket;
            }
            catch
            {
                return SocketError.SocketError;
            }
#else
            return SocketError.VersionNotSupported;
#endif
        }

        /// <summary>
        ///     Gets a socket option.
        /// </summary>
        /// <param name="socket">The managed socket.</param>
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
        public static SocketError GetRawOption(Socket socket, int level, int name, ref Span<byte> value)
        {
#if NET5_0_OR_GREATER
            try
            {
                var length = socket.GetRawSocketOption(level, name, value);
                value = value.Slice(0, length);
                return SocketError.Success;
            }
            catch (SocketException ex)
            {
                return ex.SocketErrorCode;
            }
            catch (ObjectDisposedException)
            {
                return SocketError.NotSocket;
            }
            catch
            {
                return SocketError.SocketError;
            }
#else
            return SocketError.VersionNotSupported;
#endif
        }

        /// <summary>
        ///     Sets a socket's blocking mode.
        /// </summary>
        /// <param name="socket">The managed socket.</param>
        /// <param name="blocking">true for blocking; false for non-blocking.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     Exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [return: MustBeUsed]
        public static SocketError SetBlocking(Socket socket, bool blocking)
        {
            try
            {
                socket.Blocking = blocking;
                return SocketError.Success;
            }
            catch (SocketException ex)
            {
                return ex.SocketErrorCode;
            }
            catch (ObjectDisposedException)
            {
                return SocketError.NotSocket;
            }
            catch
            {
                return SocketError.SocketError;
            }
        }

        /// <summary>
        ///     Polls a socket for pending events.
        /// </summary>
        /// <param name="socket">The managed socket.</param>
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
        public static SocketError Poll(Socket socket, int microseconds, SelectMode mode, out bool status)
        {
            try
            {
                status = socket.Poll(microseconds, mode);
                return SocketError.Success;
            }
            catch (SocketException ex)
            {
                status = default;
                return ex.SocketErrorCode;
            }
            catch (ObjectDisposedException)
            {
                status = default;
                return SocketError.NotSocket;
            }
            catch (NotSupportedException)
            {
                status = default;
                return SocketError.InvalidArgument;
            }
            catch
            {
                status = default;
                return SocketError.SocketError;
            }
        }

        /// <summary>
        ///     Polls a socket for pending events.
        /// </summary>
        /// <param name="socket">The managed socket.</param>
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
        /// <exception cref="ArgumentException">
        ///     Thrown when <paramref name="socket" /> is null and <paramref name="inFlags" /> includes at least one of
        ///     <see cref="SelectModeFlags.SelectRead" />, <see cref="SelectModeFlags.SelectWrite" /> or
        ///     <see cref="SelectModeFlags.SelectError" />.
        /// </exception>
        /// <remarks>
        ///     Socket exceptions and object disposal during polling are reported as the <see cref="SocketError" /> instead of
        ///     being thrown.
        /// </remarks>
        [return: MustBeUsed]
        public static SocketError PollFlags(Socket socket, int microseconds, SelectModeFlags inFlags, out SelectModeFlags outFlags)
        {
            List<Socket>? checkRead;
            List<Socket>? checkWrite;
            List<Socket>? checkError;

            if ((inFlags & SelectModeFlags.SelectRead) == 0)
            {
                checkRead = null;
            }
            else
            {
                checkRead = _checkLists.CheckRead ??= new List<Socket>();
                checkRead.Add(socket);
            }

            if ((inFlags & SelectModeFlags.SelectWrite) == 0)
            {
                checkWrite = null;
            }
            else
            {
                checkWrite = _checkLists.CheckWrite ??= new List<Socket>();
                checkWrite.Add(socket);
            }

            if ((inFlags & SelectModeFlags.SelectError) == 0)
            {
                checkError = null;
            }
            else
            {
                checkError = _checkLists.CheckError ??= new List<Socket>();
                checkError.Add(socket);
            }

            outFlags = 0;

            if (checkRead == null && checkWrite == null && checkError == null)
                return SocketError.InvalidArgument;

            try
            {
                Socket.Select(checkRead, checkWrite, checkError, microseconds);

                if (checkRead != null && checkRead.Count != 0)
                    outFlags |= SelectModeFlags.SelectRead;

                if (checkWrite != null && checkWrite.Count != 0)
                    outFlags |= SelectModeFlags.SelectWrite;

                if (checkError != null && checkError.Count != 0)
                    outFlags |= SelectModeFlags.SelectError;

                return SocketError.Success;
            }
            catch (SocketException ex)
            {
                return ex.SocketErrorCode;
            }
            catch (ObjectDisposedException)
            {
                return SocketError.NotSocket;
            }
            finally
            {
                checkRead?.Clear();
                checkWrite?.Clear();
                checkError?.Clear();
            }
        }

        /// <summary>
        ///     Gets the local name (socket address) of a socket.
        /// </summary>
        /// <param name="socket">The managed socket.</param>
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
        public static SocketError GetName(Socket socket, out NativeSocketAddress socketAddress)
        {
            Unsafe.SkipInit(out socketAddress);

            try
            {
                var ipEndPoint = (IPEndPoint?)socket.LocalEndPoint;
                return ipEndPoint == null ? SocketError.AddressNotAvailable : NativeSocketAddress.FromIpEndPoint(ipEndPoint, out socketAddress);
            }
            catch (SocketException ex)
            {
                return ex.SocketErrorCode;
            }
            catch (ObjectDisposedException)
            {
                return SocketError.NotSocket;
            }
            catch
            {
                return SocketError.SocketError;
            }
        }

        /// <summary>
        ///     Sends data on a connected socket.
        /// </summary>
        /// <param name="socket">The managed socket.</param>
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
        public static IoResult Send(Socket socket, ReadOnlySpan<byte> buffer, SocketFlags socketFlags)
        {
            try
            {
                var num = socket.Send(buffer, WindowsSocketFlags.ToNativeSendSocketFlags(socketFlags), out var socketError);

                return socketError == SocketError.Success ? IoResult.Ok(num) : IoResult.Err(socketError);
            }
            catch (SocketException ex)
            {
                return IoResult.Err(ex.SocketErrorCode);
            }
            catch (ObjectDisposedException)
            {
                return IoResult.Err(SocketError.NotSocket);
            }
            catch
            {
                return IoResult.Err(SocketError.SocketError);
            }
        }

        /// <summary>
        ///     Receives data on a connected socket.
        /// </summary>
        /// <param name="socket">The managed socket.</param>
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
        public static IoResult Receive(Socket socket, Span<byte> buffer, SocketFlags socketFlags)
        {
            try
            {
                var num = socket.Receive(buffer, WindowsSocketFlags.ToNativeReceiveSocketFlags(socketFlags), out var socketError);

                return socketError == SocketError.Success ? IoResult.Ok(num) : IoResult.Err(socketError);
            }
            catch (SocketException ex)
            {
                return IoResult.Err(ex.SocketErrorCode);
            }
            catch (ObjectDisposedException)
            {
                return IoResult.Err(SocketError.NotSocket);
            }
            catch
            {
                return IoResult.Err(SocketError.SocketError);
            }
        }

        /// <summary>
        ///     Rents a single pooled array large enough to hold the combined buffers.
        /// </summary>
        /// <param name="buffers">The span of descriptors that reference the buffers containing the data to send.</param>
        /// <param name="array">
        ///     When this method returns, contains the pooled array holding the combined buffers.
        /// </param>
        /// <param name="bufferLength">
        ///     When this method returns, contains the total length of the combined buffers in bytes.
        /// </param>
        /// <exception cref="OverflowException">
        ///     Thrown when the combined byte length of <paramref name="buffers" /> exceeds <see cref="int.MaxValue" />.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the socket buffers and the combined byte length of
        ///     <paramref name="buffers" /> is positive.
        /// </exception>
        private static void RentBuffer(ReadOnlySpan<NativeIoSlice> buffers, out byte[] array, out int bufferLength)
        {
            bufferLength = 0;
            for (var i = 0; i < buffers.Length; i = i.WrappingAdd(1))
                bufferLength = bufferLength + buffers[i].Length;

            array = bufferLength == 0 ? Array.Empty<byte>() : ArrayPool<byte>.Shared.Rent(bufferLength);
        }

        /// <summary>
        ///     Copies the buffers into a single pooled array.
        /// </summary>
        /// <param name="buffers">The span of descriptors that reference the buffers containing the data to send.</param>
        /// <param name="array">
        ///     When this method returns, contains the pooled array holding the combined buffers.
        /// </param>
        /// <param name="bufferLength">
        ///     When this method returns, contains the total length of the combined buffers in bytes.
        /// </param>
        /// <exception cref="OverflowException">
        ///     Thrown when the combined byte length of <paramref name="buffers" /> exceeds <see cref="int.MaxValue" />.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the socket buffers and the combined byte length of
        ///     <paramref name="buffers" /> is positive.
        /// </exception>
        private static void BuildSendBuffer(ReadOnlySpan<NativeIoSlice> buffers, out byte[] array, out int bufferLength)
        {
            RentBuffer(buffers, out array, out bufferLength);
            var buffer = array.AsSpan(0, bufferLength);

            var offset = 0;
            for (var i = 0; i < buffers.Length; i = i.WrappingAdd(1))
            {
                buffers[i].AsReadOnlySpan().CopyTo(buffer.Slice(offset));
                offset = offset.WrappingAdd(buffers[i].Length);
            }
        }

        /// <summary>
        ///     Copies the received bytes from the pooled array back into the buffers.
        /// </summary>
        /// <param name="array">
        ///     The pooled array holding the received bytes, or null when a single buffer was used.
        /// </param>
        /// <param name="destination">The span of descriptors that reference the buffers to copy the received bytes into.</param>
        /// <param name="source">The received bytes.</param>
        private static void CopyReceived(byte[]? array, Span<NativeIoSlice> destination, Span<byte> source)
        {
            if (array == null)
                return;

            var offset = 0;
            for (var i = 0; i < destination.Length && offset < source.Length; i = i.WrappingAdd(1))
            {
                var length = Math.Min(destination[i].Length, source.Length.WrappingSub(offset));
                source.Slice(offset, length).CopyTo(destination[i].AsSpan());
                offset = offset.WrappingAdd(length);
            }
        }

        /// <summary>
        ///     The lists of sockets to check for readability, writability, and errors.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        private struct CheckLists
        {
            /// <summary>
            ///     The list of sockets to check for readability.
            /// </summary>
            public List<Socket>? CheckRead;

            /// <summary>
            ///     The list of sockets to check for writability.
            /// </summary>
            public List<Socket>? CheckWrite;

            /// <summary>
            ///     The list of sockets to check for errors.
            /// </summary>
            public List<Socket>? CheckError;
        }
    }
}