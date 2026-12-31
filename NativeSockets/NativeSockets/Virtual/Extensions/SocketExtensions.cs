using System;
using System.Net.Sockets;
using System.Runtime.CompilerServices;

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Provides extension methods for <see cref="Socket" />.
    /// </summary>
    public static unsafe class SocketExtensions
    {
        /// <summary>
        ///     The socket extensions implementation selected during initialization.
        /// </summary>
        private static readonly SocketExtensionsImpl Impl;

        /// <summary>
        ///     Initializes the static members of this class.
        /// </summary>
        static SocketExtensions() => Impl = NativeSocketPal.IsSupported ? SocketExtensionsNativeImpl.GetImpl() : SocketExtensionsManagedImpl.GetImpl();

        /// <summary>
        ///     Polls a socket for pending events.
        /// </summary>
        /// <param name="socket">The socket.</param>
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
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="socket" /> is null.</exception>
        /// <remarks>
        ///     When <see cref="NativeSocketPal.IsSupported" /> is <see langword="false" />, exceptions from the socket
        ///     operation are caught and reported as the <see cref="SocketError" /> instead of being thrown.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError Poll(this Socket socket, int microseconds, SelectMode mode, out bool status)
        {
            ThrowHelpers.ThrowIfNull(socket, ExceptionArgument.socket);
            return Impl.Poll(socket, microseconds, mode, out status);
        }

        /// <summary>
        ///     Polls a socket for pending events.
        /// </summary>
        /// <param name="socket">The socket.</param>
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
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="socket" /> is null.</exception>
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
        public static SocketError PollFlags(this Socket socket, int microseconds, SelectModeFlags inFlags, out SelectModeFlags outFlags)
        {
            ThrowHelpers.ThrowIfNull(socket, ExceptionArgument.socket);
            return Impl.PollFlags(socket, microseconds, inFlags, out outFlags);
        }

        /// <summary>
        ///     Sends data to a socket address.
        /// </summary>
        /// <param name="socket">The socket.</param>
        /// <param name="buffer">The data buffer.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <param name="socketAddress">The destination <see cref="NativeSocketAddress" />.</param>
        /// <param name="socketError">When this method returns, contains the error code of the operation.</param>
        /// <returns>The number of bytes sent, or -1 on error.</returns>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="socket" /> is null.</exception>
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
        public static int SendTo(this Socket socket, ReadOnlySpan<byte> buffer, SocketFlags socketFlags, in NativeSocketAddress socketAddress, [MustBeUsed] out SocketError socketError)
        {
            ThrowHelpers.ThrowIfNull(socket, ExceptionArgument.socket);
            return Impl.SendTo(socket, buffer, socketFlags, socketAddress, out socketError);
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
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="socket" /> is null.</exception>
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
        public static int ReceiveFrom(this Socket socket, Span<byte> buffer, SocketFlags socketFlags, out NativeSocketAddress socketAddress, [MustBeUsed] out SocketError socketError)
        {
            ThrowHelpers.ThrowIfNull(socket, ExceptionArgument.socket);
            return Impl.ReceiveFrom(socket, buffer, socketFlags, out socketAddress, out socketError);
        }

        /// <summary>
        ///     Sends data from multiple buffers on a connected socket.
        /// </summary>
        /// <param name="socket">The socket.</param>
        /// <param name="buffers">The span of descriptors that reference the buffers containing the data to send.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <param name="socketError">When this method returns, contains the error code of the operation.</param>
        /// <returns>The number of bytes sent, or -1 on error.</returns>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="socket" /> is null.</exception>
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
        public static int SendVectored(this Socket socket, ReadOnlySpan<NativeIoSlice> buffers, SocketFlags socketFlags, [MustBeUsed] out SocketError socketError)
        {
            ThrowHelpers.ThrowIfNull(socket, ExceptionArgument.socket);
            return Impl.SendVectored(socket, buffers, socketFlags, out socketError);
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
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="socket" /> is null.</exception>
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
        public static int SendToVectored(this Socket socket, ReadOnlySpan<NativeIoSlice> buffers, SocketFlags socketFlags, in NativeSocketAddress socketAddress, [MustBeUsed] out SocketError socketError)
        {
            ThrowHelpers.ThrowIfNull(socket, ExceptionArgument.socket);
            return Impl.SendToVectored(socket, buffers, socketFlags, socketAddress, out socketError);
        }

        /// <summary>
        ///     Receives data into multiple buffers on a connected socket.
        /// </summary>
        /// <param name="socket">The socket.</param>
        /// <param name="buffers">The span of descriptors that reference the buffers to receive data into.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <param name="socketError">When this method returns, contains the error code of the operation.</param>
        /// <returns>The number of bytes received, or -1 on error.</returns>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="socket" /> is null.</exception>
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
        ///                 When the native socket backend is selected, if the data was truncated, the returned value is
        ///                 <c>-1</c> and
        ///                 <paramref name="socketError" /> is <see cref="SocketError.MessageSize" />,
        ///                 even if the underlying operation succeeded.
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
        public static int ReceiveVectored(this Socket socket, Span<NativeIoSlice> buffers, SocketFlags socketFlags, [MustBeUsed] out SocketError socketError)
        {
            ThrowHelpers.ThrowIfNull(socket, ExceptionArgument.socket);
            return Impl.ReceiveVectored(socket, buffers, socketFlags, out socketError);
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
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="socket" /> is null.</exception>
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
        ///                 When the native socket backend is selected, if the data was truncated, the returned value is
        ///                 <c>-1</c> and
        ///                 <paramref name="socketError" /> is <see cref="SocketError.MessageSize" />,
        ///                 even if the underlying operation succeeded.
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
        public static int ReceiveFromVectored(this Socket socket, Span<NativeIoSlice> buffers, SocketFlags socketFlags, out NativeSocketAddress socketAddress, [MustBeUsed] out SocketError socketError)
        {
            ThrowHelpers.ThrowIfNull(socket, ExceptionArgument.socket);
            return Impl.ReceiveFromVectored(socket, buffers, socketFlags, out socketAddress, out socketError);
        }
    }
}