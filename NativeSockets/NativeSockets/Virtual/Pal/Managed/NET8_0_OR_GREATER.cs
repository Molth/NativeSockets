#if NET8_0_OR_GREATER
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
        ///     The thread-local <see cref="SocketAddress" /> used to send and receive.
        /// </summary>
        [ThreadStatic]
        private static SocketAddress? _sendReceive;

        /// <summary>
        ///     Gets a reusable <see cref="SocketAddress" />, sets its size according
        ///     to <paramref name="socketAddress" />, and copies the bytes from it.
        /// </summary>
        /// <param name="socketAddress">The <see cref="NativeSocketAddress" /> to copy from.</param>
        /// <returns>The reusable <see cref="SocketAddress" />.</returns>
        /// <exception cref="OutOfMemoryException">Thrown when memory allocation fails.</exception>
        private static SocketAddress GetSendToAddress(in NativeSocketAddress socketAddress)
        {
            var address = _sendReceive ??= new SocketAddress(AddressFamily.InterNetworkV6);
            var size = socketAddress.IsIpv4 ? 16 : 28;
            address.Size = size;
            socketAddress.AsReadOnlySpan().Slice(0, size).CopyTo(address.Buffer.Span);
            return address;
        }

        /// <summary>
        ///     Gets a reusable <see cref="SocketAddress" />.
        /// </summary>
        /// <param name="socket">The managed socket.</param>
        /// <returns>The reusable <see cref="SocketAddress" />.</returns>
        /// <exception cref="OutOfMemoryException">Thrown when memory allocation fails.</exception>
        /// <exception cref="NullReferenceException">Thrown if <paramref name="socket" /> is null.</exception>
        private static SocketAddress GetReceiveFromAddress(Socket socket)
        {
            var address = _sendReceive ??= new SocketAddress(AddressFamily.InterNetworkV6);
            address.Size = socket.AddressFamily == AddressFamily.InterNetwork ? 16 : 28;
            return address;
        }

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
        ///     Thrown when memory allocation fails while preparing the destination <see cref="SocketAddress" /> and the address
        ///     family of <paramref name="socket" /> matches that of <paramref name="socketAddress" />.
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
        [return: MustBeUsed]
        public static IoResult SendTo(Socket socket, ReadOnlySpan<byte> buffer, SocketFlags socketFlags, in NativeSocketAddress socketAddress)
        {
            if (socket.AddressFamily != socketAddress.Family)
                return IoResult.Err(SocketError.AddressFamilyNotSupported);

            var address = GetSendToAddress(socketAddress);

            try
            {
                var num = socket.SendTo(buffer, WindowsSocketFlags.ToNativeSendSocketFlags(socketFlags), address);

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
        ///     <see cref="SocketAddress" />.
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
        [SkipLocalsInit]
        [return: MustBeUsed]
        public static IoResult ReceiveFrom(Socket socket, Span<byte> buffer, SocketFlags socketFlags, out NativeSocketAddress socketAddress)
        {
            Unsafe.SkipInit(out socketAddress);

            var address = GetReceiveFromAddress(socket);

            try
            {
                var num = socket.ReceiveFrom(buffer, WindowsSocketFlags.ToNativeReceiveSocketFlags(socketFlags), address);

                if (num >= 0)
                {
                    NativeSocketAddress.FromSocketAddress(address, out socketAddress);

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
        ///     Thrown when memory allocation fails while preparing the destination <see cref="SocketAddress" /> and the address
        ///     family of <paramref name="socket" /> matches that of <paramref name="socketAddress" />.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while preparing the socket buffers and the combined byte length of
        ///     <paramref name="buffers" /> is positive and <paramref name="buffers" /> contains more than one
        ///     descriptor and the address family of <paramref name="socket" /> matches that of
        ///     <paramref name="socketAddress" />.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when memory allocation fails while returning the socket buffer to the array pool
        ///     and the combined byte length of <paramref name="buffers" /> is positive and <paramref name="buffers" />
        ///     contains more than one descriptor and the address family of <paramref name="socket" /> matches that of
        ///     <paramref name="socketAddress" />.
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
        [return: MustBeUsed]
        public static IoResult SendToVectored(Socket socket, ReadOnlySpan<NativeIoSlice> buffers, SocketFlags socketFlags, in NativeSocketAddress socketAddress)
        {
            if (socket.AddressFamily != socketAddress.Family)
                return IoResult.Err(SocketError.AddressFamilyNotSupported);

            var address = GetSendToAddress(socketAddress);

            ReadOnlySpan<byte> buffer;
            byte[]? array;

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
                var num = socket.SendTo(buffer, WindowsSocketFlags.ToNativeSendSocketFlags(socketFlags), address);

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
            Span<byte> buffer;
            byte[]? array;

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
        ///     Thrown when memory allocation fails while preparing the receive <see cref="SocketAddress" />.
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
        [SkipLocalsInit]
        [return: MustBeUsed]
        public static IoResult ReceiveFromVectored(Socket socket, Span<NativeIoSlice> buffers, SocketFlags socketFlags, out NativeSocketAddress socketAddress)
        {
            Unsafe.SkipInit(out socketAddress);

            var address = GetReceiveFromAddress(socket);

            Span<byte> buffer;
            byte[]? array;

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
                var num = socket.ReceiveFrom(buffer, WindowsSocketFlags.ToNativeReceiveSocketFlags(socketFlags), address);

                if (num >= 0)
                {
                    CopyReceived(array, buffers, buffer.Slice(0, num));

                    NativeSocketAddress.FromSocketAddress(address, out socketAddress);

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