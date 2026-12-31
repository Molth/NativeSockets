#if !NET6_0_OR_GREATER
using System;
using System.Buffers;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;

// ReSharper disable ALL

namespace NativeSockets
{
    internal static partial class ManagedVirtualSocketPalImpl
    {
        /// <summary>
        ///     The thread-local <see cref="IPEndPoint" /> used to receive Ipv4 socket addresses.
        /// </summary>
        [ThreadStatic]
        private static IPEndPoint? _receiveIpv4;

        /// <summary>
        ///     The thread-local <see cref="IPEndPoint" /> used to receive Ipv6 socket addresses.
        /// </summary>
        [ThreadStatic]
        private static IPEndPoint? _receiveIpv6;

        /// <summary>
        ///     Gets the reusable <see cref="IPEndPoint" /> used to receive the sender's socket address.
        /// </summary>
        /// <param name="socket">The managed socket.</param>
        /// <returns>The reusable <see cref="IPEndPoint" />.</returns>
        /// <exception cref="OutOfMemoryException">Thrown when memory allocation fails.</exception>
        /// <exception cref="NullReferenceException">Thrown if <paramref name="socket" /> is null.</exception>
        private static EndPoint GetReceiveFromIpEndPoint(Socket socket) => socket.AddressFamily == AddressFamily.InterNetwork ? _receiveIpv4 ??= new IPEndPoint(IPAddress.Any, 0) : _receiveIpv6 ??= new IPEndPoint(IPAddress.IPv6Any, 0);

        /// <summary>
        ///     Sends data to a socket address.
        /// </summary>
        /// <param name="socket">The managed socket.</param>
        /// <param name="buffer">The data buffer.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <param name="socketAddress">The destination <see cref="NativeSocketAddress" />.</param>
        /// <returns>
        ///     An <see cref="IoResult" /> containing the number of bytes transferred on success, or the socket error on failure.
        /// </returns>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the destination <see cref="IPEndPoint" /> and the address
        ///     family of <paramref name="socket" /> matches that of <paramref name="socketAddress" />.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the socket buffers and <paramref name="buffer" /> is
        ///     non-empty and the address family of <paramref name="socket" /> matches that of
        ///     <paramref name="socketAddress" />.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while returning the socket buffer to the array pool
        ///     and <paramref name="buffer" /> is non-empty and the address family of <paramref name="socket" /> matches
        ///     that of <paramref name="socketAddress" />.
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
        ///         <item>
        ///             <description>
        ///                 Do not use custom <see cref="EndPoint" /> types or any other approach that reuses a
        ///                 single instance to reduce allocations. The underlying <see cref="Socket" />
        ///                 internally caches <c>_rightEndPoint</c>; since the cached value is a reference,
        ///                 the next <see cref="Socket.SendTo(byte[], int, int, SocketFlags, EndPoint)" /> call goes to
        ///                 the previously cached address again, and the
        ///                 next <see cref="Socket.ReceiveFrom(byte[], int, int, SocketFlags, ref EndPoint)" /> call
        ///                 also returns the previously cached address again.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        [return: MustBeUsed]
        public static IoResult SendTo(Socket socket, ReadOnlySpan<byte> buffer, SocketFlags socketFlags, in NativeSocketAddress socketAddress)
        {
            if (socket.AddressFamily != socketAddress.Family)
                return IoResult.Err(SocketError.AddressFamilyNotSupported);

            var error = socketAddress.ToIpEndPoint(out var ipEndPoint);
            if (error != SocketError.Success)
                return IoResult.Err(error);

            var array = ArrayPool<byte>.Shared.Rent(buffer.Length);

            try
            {
                buffer.CopyTo(array);
                var num = socket.SendTo(array, 0, buffer.Length, WindowsSocketFlags.ToNativeSendSocketFlags(socketFlags), ipEndPoint!);

                return num >= 0 ? IoResult.Ok(num) : IoResult.Err(SocketError.SocketError);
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
            finally
            {
                if (array is { Length: > 0 })
                    ArrayPool<byte>.Shared.Return(array);
            }
        }

        /// <summary>
        ///     Receives data from a socket.
        /// </summary>
        /// <param name="socket">The managed socket.</param>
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
        ///     Thrown when memory allocation fails while preparing the receive
        ///     <see cref="IPEndPoint" />.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the socket buffers and <paramref name="buffer" /> is non-empty.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while returning the socket buffer to the array pool and
        ///     <paramref name="buffer" /> is non-empty.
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
        ///         <item>
        ///             <description>
        ///                 Do not use custom <see cref="EndPoint" /> types or any other approach that reuses a
        ///                 single instance to reduce allocations. The underlying <see cref="Socket" />
        ///                 internally caches <c>_rightEndPoint</c>; since the cached value is a reference,
        ///                 the next <see cref="Socket.ReceiveFrom(byte[], int, int, SocketFlags, ref EndPoint)" /> call
        ///                 returns the previously cached address again,
        ///                 and the next <see cref="Socket.SendTo(byte[], int, int, SocketFlags, EndPoint)" /> call also
        ///                 goes to the previously cached address again.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        [SkipLocalsInit]
        [return: MustBeUsed]
        public static IoResult ReceiveFrom(Socket socket, Span<byte> buffer, SocketFlags socketFlags, out NativeSocketAddress socketAddress)
        {
            Unsafe.SkipInit(out socketAddress);

            var ipEndPoint = GetReceiveFromIpEndPoint(socket);

            var array = ArrayPool<byte>.Shared.Rent(buffer.Length);

            try
            {
                var num = socket.ReceiveFrom(array, 0, buffer.Length, WindowsSocketFlags.ToNativeReceiveSocketFlags(socketFlags), ref ipEndPoint);

                if (num >= 0)
                {
                    array.AsSpan(0, num).CopyTo(buffer);

                    NativeSocketAddress.FromIpEndPoint((IPEndPoint)ipEndPoint, out socketAddress);

                    return IoResult.Ok(num);
                }

                return IoResult.Err(SocketError.SocketError);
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
            finally
            {
                if (array is { Length: > 0 })
                    ArrayPool<byte>.Shared.Return(array);
            }
        }

        /// <summary>
        ///     Sends data from multiple buffers on a connected socket.
        /// </summary>
        /// <param name="socket">The managed socket.</param>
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
        public static IoResult SendVectored(Socket socket, ReadOnlySpan<NativeIoSlice> buffers, SocketFlags socketFlags)
        {
            byte[]? array;
            ReadOnlySpan<byte> buffer;

            switch (buffers.Length)
            {
                case 0:
                    array = null;
                    buffer = Array.Empty<byte>();
                    break;

                case 1:
                    array = null;
                    buffer = buffers[0].AsReadOnlySpan();
                    break;

                default:
                    BuildSendBuffer(buffers, out array, out var bufferLength);
                    buffer = array.AsSpan(0, bufferLength);
                    break;
            }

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
            finally
            {
                if (array is { Length: > 0 })
                    ArrayPool<byte>.Shared.Return(array);
            }
        }

        /// <summary>
        ///     Sends data from multiple buffers to a socket address.
        /// </summary>
        /// <param name="socket">The managed socket.</param>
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
        ///     Thrown when memory allocation fails while preparing the destination <see cref="IPEndPoint" /> and the address
        ///     family of <paramref name="socket" /> matches that of <paramref name="socketAddress" />.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the socket buffers and the combined byte length of
        ///     <paramref name="buffers" /> is positive and the address family of <paramref name="socket" /> matches
        ///     that of <paramref name="socketAddress" />.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while returning the socket buffer to the array pool
        ///     and the combined byte length of <paramref name="buffers" /> is positive and the address family of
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
        ///         <item>
        ///             <description>
        ///                 Do not use custom <see cref="EndPoint" /> types or any other approach that reuses a
        ///                 single instance to reduce allocations. The underlying <see cref="Socket" />
        ///                 internally caches <c>_rightEndPoint</c>; since the cached value is a reference,
        ///                 the next <see cref="Socket.SendTo(byte[], int, int, SocketFlags, EndPoint)" /> call goes to
        ///                 the previously cached address again, and the
        ///                 next <see cref="Socket.ReceiveFrom(byte[], int, int, SocketFlags, ref EndPoint)" /> call
        ///                 also returns the previously cached address again.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        [return: MustBeUsed]
        public static IoResult SendToVectored(Socket socket, ReadOnlySpan<NativeIoSlice> buffers, SocketFlags socketFlags, in NativeSocketAddress socketAddress)
        {
            if (socket.AddressFamily != socketAddress.Family)
                return IoResult.Err(SocketError.AddressFamilyNotSupported);

            var error = socketAddress.ToIpEndPoint(out var ipEndPoint);
            if (error != SocketError.Success)
                return IoResult.Err(error);

            byte[] array;
            int bufferLength;

            switch (buffers.Length)
            {
                case 0:
                    array = Array.Empty<byte>();
                    bufferLength = 0;
                    break;

                default:
                    BuildSendBuffer(buffers, out array, out bufferLength);
                    break;
            }

            try
            {
                var num = socket.SendTo(array, 0, bufferLength, WindowsSocketFlags.ToNativeSendSocketFlags(socketFlags), ipEndPoint!);

                return num >= 0 ? IoResult.Ok(num) : IoResult.Err(SocketError.SocketError);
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
            finally
            {
                if (array is { Length: > 0 })
                    ArrayPool<byte>.Shared.Return(array);
            }
        }

        /// <summary>
        ///     Receives data into multiple buffers on a connected socket.
        /// </summary>
        /// <param name="socket">The managed socket.</param>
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
        public static IoResult ReceiveVectored(Socket socket, Span<NativeIoSlice> buffers, SocketFlags socketFlags)
        {
            byte[]? array;
            Span<byte> buffer;

            switch (buffers.Length)
            {
                case 0:
                    array = null;
                    buffer = Array.Empty<byte>();
                    break;

                case 1:
                    array = null;
                    buffer = buffers[0].AsSpan();
                    break;

                default:
                    RentBuffer(buffers, out array, out var bufferLength);
                    buffer = array.AsSpan(0, bufferLength);
                    break;
            }

            try
            {
                var num = socket.Receive(buffer, WindowsSocketFlags.ToNativeReceiveSocketFlags(socketFlags), out var socketError);

                if (socketError == SocketError.Success)
                {
                    CopyReceived(array, buffers, buffer.Slice(0, num));

                    return IoResult.Ok(num);
                }

                return IoResult.Err(socketError);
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
            finally
            {
                if (array is { Length: > 0 })
                    ArrayPool<byte>.Shared.Return(array);
            }
        }

        /// <summary>
        ///     Receives data into multiple buffers from a socket.
        /// </summary>
        /// <param name="socket">The managed socket.</param>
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
        ///     Thrown when memory allocation fails while preparing the receive <see cref="IPEndPoint" />.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the socket buffers and the combined byte length of
        ///     <paramref name="buffers" /> is positive.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while returning the socket buffer to the array pool
        ///     and the combined byte length of <paramref name="buffers" /> is positive.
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
        ///         <item>
        ///             <description>
        ///                 Do not use custom <see cref="EndPoint" /> types or any other approach that reuses a
        ///                 single instance to reduce allocations. The underlying <see cref="Socket" />
        ///                 internally caches <c>_rightEndPoint</c>; since the cached value is a reference,
        ///                 the next <see cref="Socket.ReceiveFrom(byte[], int, int, SocketFlags, ref EndPoint)" /> call
        ///                 returns the previously cached address again,
        ///                 and the next <see cref="Socket.SendTo(byte[], int, int, SocketFlags, EndPoint)" /> call also
        ///                 goes to the previously cached address again.
        ///             </description>
        ///         </item>
        ///     </list>
        /// </remarks>
        [SkipLocalsInit]
        [return: MustBeUsed]
        public static IoResult ReceiveFromVectored(Socket socket, Span<NativeIoSlice> buffers, SocketFlags socketFlags, out NativeSocketAddress socketAddress)
        {
            Unsafe.SkipInit(out socketAddress);

            var ipEndPoint = GetReceiveFromIpEndPoint(socket);

            byte[] array;
            int bufferLength;

            switch (buffers.Length)
            {
                case 0:
                    array = Array.Empty<byte>();
                    bufferLength = 0;
                    break;

                default:
                    RentBuffer(buffers, out array, out bufferLength);
                    break;
            }

            try
            {
                var num = socket.ReceiveFrom(array, 0, bufferLength, WindowsSocketFlags.ToNativeReceiveSocketFlags(socketFlags), ref ipEndPoint);

                if (num >= 0)
                {
                    CopyReceived(array, buffers, array.AsSpan(0, num));

                    NativeSocketAddress.FromIpEndPoint((IPEndPoint)ipEndPoint, out socketAddress);

                    return IoResult.Ok(num);
                }

                return IoResult.Err(SocketError.SocketError);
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
            finally
            {
                if (array is { Length: > 0 })
                    ArrayPool<byte>.Shared.Return(array);
            }
        }
    }
}
#endif