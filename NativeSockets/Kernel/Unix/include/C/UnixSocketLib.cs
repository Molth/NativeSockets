using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using static NativeSockets.UnixNativeLibName;

#pragma warning disable SYSLIB1054 // Use 'LibraryImportAttribute' instead of 'DllImportAttribute' to generate P/Invoke marshalling code at compile time.

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Provides Unix-specific socket operations using libc functions.
    /// </summary>
    internal static unsafe class UnixSocketLib
    {
        /// <summary>
        ///     Binds a socket to a local socket address.
        /// </summary>
        /// <param name="__socketHandle_native">The native socket handle (file descriptor).</param>
        /// <param name="__socketAddress_native">Pointer to the socket address.</param>
        /// <param name="__socketAddressSize_native">The size of the socket address in bytes.</param>
        /// <returns>0 on success; otherwise -1.</returns>
        [DllImport(DLL_NAME_LIBC, EntryPoint = "bind", CallingConvention = CALLING_CONVENTION, SetLastError = true)]
        public static extern int _bind(int __socketHandle_native, sockaddr* __socketAddress_native, uint __socketAddressSize_native);

        /// <summary>
        ///     Retrieves the local name (socket address) of a socket.
        /// </summary>
        /// <param name="__socketHandle_native">The native socket handle.</param>
        /// <param name="__socketAddress_native">Pointer to a buffer that receives the local socket address on success.</param>
        /// <param name="__socketAddressSize_native">
        ///     Pointer to the buffer size in bytes. On success, receives the socket address size.
        /// </param>
        /// <returns>0 on success; otherwise -1.</returns>
        [DllImport(DLL_NAME_LIBC, EntryPoint = "getsockname", CallingConvention = CALLING_CONVENTION, SetLastError = true)]
        public static extern int _getsockname(int __socketHandle_native, sockaddr* __socketAddress_native, uint* __socketAddressSize_native);

        /// <summary>
        ///     Creates a new socket.
        /// </summary>
        /// <param name="af">The address family (e.g., AF_INET, AF_INET6).</param>
        /// <param name="type">The socket type (e.g., SOCK_STREAM, SOCK_DGRAM).</param>
        /// <param name="protocol">The protocol (e.g., IPPROTO_TCP, IPPROTO_UDP).</param>
        /// <returns>The socket file descriptor on success; otherwise -1.</returns>
        [DllImport(DLL_NAME_LIBC, EntryPoint = "socket", CallingConvention = CALLING_CONVENTION, SetLastError = true)]
        public static extern int _socket(int af, int type, int protocol);

        /// <summary>
        ///     Performs device I/O control operations (ioctl) on a file descriptor.
        /// </summary>
        /// <param name="fd">The socket file descriptor.</param>
        /// <param name="request">The ioctl request code (e.g., FIONBIO).</param>
        /// <param name="arg">Pointer to the request argument; null when the request takes none.</param>
        /// <returns>0 on success; otherwise -1.</returns>
        [DllImport(DLL_NAME_LIBC, EntryPoint = "ioctl", CallingConvention = CALLING_CONVENTION, SetLastError = true)]
        public static extern int _ioctl(int fd, nuint request, void* arg);

        /// <summary>
        ///     Connects a socket to a remote socket address.
        /// </summary>
        /// <param name="__socketHandle_native">The native socket handle.</param>
        /// <param name="__socketAddress_native">Pointer to the socket address.</param>
        /// <param name="__socketAddressSize_native">The size of the socket address in bytes.</param>
        /// <returns>0 on success; otherwise -1.</returns>
        [DllImport(DLL_NAME_LIBC, EntryPoint = "connect", CallingConvention = CALLING_CONVENTION, SetLastError = true)]
        public static extern int _connect(int __socketHandle_native, sockaddr* __socketAddress_native, uint __socketAddressSize_native);

        /// <summary>
        ///     Closes a socket.
        /// </summary>
        /// <param name="__socketHandle_native">The native socket handle.</param>
        /// <returns>0 on success; otherwise -1.</returns>
        [DllImport(DLL_NAME_LIBC, EntryPoint = "close", CallingConvention = CALLING_CONVENTION, SetLastError = true)]
        public static extern int _close(int __socketHandle_native);

        /// <summary>
        ///     Sets a socket option.
        /// </summary>
        /// <param name="__socketHandle_native">The native socket handle.</param>
        /// <param name="__optionLevel_native">The option level.</param>
        /// <param name="__optionName_native">The option name.</param>
        /// <param name="__optionValue_native">Pointer to the option value.</param>
        /// <param name="__optionLength_native">The length of the option value in bytes.</param>
        /// <returns>0 on success; otherwise -1.</returns>
        [DllImport(DLL_NAME_LIBC, EntryPoint = "setsockopt", CallingConvention = CALLING_CONVENTION, SetLastError = true)]
        public static extern int _setsockopt(int __socketHandle_native, int __optionLevel_native, int __optionName_native, void* __optionValue_native, uint __optionLength_native);

        /// <summary>
        ///     Gets a socket option.
        /// </summary>
        /// <param name="__socketHandle_native">The native socket handle.</param>
        /// <param name="__optionLevel_native">The option level.</param>
        /// <param name="__optionName_native">The option name.</param>
        /// <param name="__optionValue_native">Pointer to a buffer that receives the option value.</param>
        /// <param name="__optionLength_native">
        ///     Pointer to the buffer length in bytes. On success, receives the length reported for the option.
        /// </param>
        /// <returns>0 on success; otherwise -1.</returns>
        [DllImport(DLL_NAME_LIBC, EntryPoint = "getsockopt", CallingConvention = CALLING_CONVENTION, SetLastError = true)]
        public static extern int _getsockopt(int __socketHandle_native, int __optionLevel_native, int __optionName_native, void* __optionValue_native, uint* __optionLength_native);

        /// <summary>
        ///     Sends data on a connected socket.
        /// </summary>
        /// <param name="__socketHandle_native">The native socket handle.</param>
        /// <param name="__pinnedBuffer_native">Pointer to the buffer containing the data to send.</param>
        /// <param name="__len_native">The length of the buffer in bytes.</param>
        /// <param name="__socketFlags_native">The native socket flags.</param>
        /// <returns>The number of bytes sent, or -1 on error.</returns>
        [DllImport(DLL_NAME_LIBC, EntryPoint = "send", CallingConvention = CALLING_CONVENTION, SetLastError = true)]
        public static extern nint _send(int __socketHandle_native, void* __pinnedBuffer_native, nuint __len_native, int __socketFlags_native);

        /// <summary>
        ///     Receives data on a connected socket.
        /// </summary>
        /// <param name="__socketHandle_native">The native socket handle.</param>
        /// <param name="__pinnedBuffer_native">Pointer to the buffer where received data will be stored.</param>
        /// <param name="__len_native">The length of the buffer in bytes.</param>
        /// <param name="__socketFlags_native">The native socket flags.</param>
        /// <returns>The number of bytes received, or -1 on error.</returns>
        [DllImport(DLL_NAME_LIBC, EntryPoint = "recv", CallingConvention = CALLING_CONVENTION, SetLastError = true)]
        public static extern nint _recv(int __socketHandle_native, void* __pinnedBuffer_native, nuint __len_native, int __socketFlags_native);

        /// <summary>
        ///     Sends data to a socket address.
        /// </summary>
        /// <param name="__socketHandle_native">The native socket handle.</param>
        /// <param name="__pinnedBuffer_native">Pointer to the buffer containing the data to send.</param>
        /// <param name="__len_native">The length of the buffer in bytes.</param>
        /// <param name="__socketFlags_native">The native socket flags.</param>
        /// <param name="__socketAddress_native">Pointer to the destination socket address.</param>
        /// <param name="__socketAddressSize_native">The size of the destination socket address in bytes.</param>
        /// <returns>The number of bytes sent, or -1 on error.</returns>
        [DllImport(DLL_NAME_LIBC, EntryPoint = "sendto", CallingConvention = CALLING_CONVENTION, SetLastError = true)]
        public static extern nint _sendto(int __socketHandle_native, void* __pinnedBuffer_native, nuint __len_native, int __socketFlags_native, sockaddr* __socketAddress_native, uint __socketAddressSize_native);

        /// <summary>
        ///     Receives data from a socket and captures the sender's socket address.
        /// </summary>
        /// <param name="__socketHandle_native">The native socket handle.</param>
        /// <param name="__pinnedBuffer_native">Pointer to the buffer where received data will be stored.</param>
        /// <param name="__len_native">The maximum length of the buffer in bytes.</param>
        /// <param name="__socketFlags_native">The native socket flags.</param>
        /// <param name="__socketAddress_native">Pointer to a buffer that receives the sender's socket address on success.</param>
        /// <param name="__socketAddressSize_native">
        ///     Pointer to the buffer size in bytes. On success, receives the socket address size.
        /// </param>
        /// <returns>The number of bytes received, or -1 on error.</returns>
        [DllImport(DLL_NAME_LIBC, EntryPoint = "recvfrom", CallingConvention = CALLING_CONVENTION, SetLastError = true)]
        public static extern nint _recvfrom(int __socketHandle_native, void* __pinnedBuffer_native, nuint __len_native, int __socketFlags_native, sockaddr* __socketAddress_native, uint* __socketAddressSize_native);

        /// <summary>
        ///     Sends data from multiple buffers using a socket.
        /// </summary>
        /// <param name="__socketHandle_native">The socket file descriptor.</param>
        /// <param name="__msg_native">Pointer to a msghdr structure describing the message.</param>
        /// <param name="__socketFlags_native">The native socket flags.</param>
        /// <returns>The number of bytes sent, or -1 on error.</returns>
        [DllImport(DLL_NAME_LIBC, EntryPoint = "sendmsg", CallingConvention = CALLING_CONVENTION, SetLastError = true)]
        public static extern nint _sendmsg(int __socketHandle_native, void* __msg_native, int __socketFlags_native);

        /// <summary>
        ///     Receives data into multiple buffers from a socket.
        /// </summary>
        /// <param name="__socketHandle_native">The socket file descriptor.</param>
        /// <param name="__msg_native">Pointer to a msghdr structure that will receive the message.</param>
        /// <param name="__socketFlags_native">The native socket flags.</param>
        /// <returns>The number of bytes received, or -1 on error.</returns>
        [DllImport(DLL_NAME_LIBC, EntryPoint = "recvmsg", CallingConvention = CALLING_CONVENTION, SetLastError = true)]
        public static extern nint _recvmsg(int __socketHandle_native, void* __msg_native, int __socketFlags_native);

        /// <summary>
        ///     Builds a <see cref="NativeScratchBuffer{T}" /> from an array of <see cref="NativeIoSlice" />.
        /// </summary>
        /// <param name="buffer">A span that can be used for temporary storage (e.g., stackalloc).</param>
        /// <param name="buffers">Pointer to an array of <see cref="NativeIoSlice" />.</param>
        /// <param name="bufferCount">The number of buffer descriptors.</param>
        /// <returns>A <see cref="NativeScratchBuffer{T}" /> that wraps the converted buffers.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NativeScratchBuffer<iovec> Build([MustBePinned] Span<iovec> buffer, NativeIoSlice* buffers, int bufferCount)
        {
            var __buffers_native = NativeScratchBuffer<iovec>.CreateOrFrom(buffer, bufferCount);
            var span = __buffers_native.AsSpan();
            for (var i = 0; i < bufferCount; i = i.WrappingAdd(1))
                span[i] = iovec.From(Unsafe.Add(ref Unsafe.AsRef<NativeIoSlice>(buffers), Isize.FromI32Unchecked(i)).Buffer, Usize.FromI32Unchecked(Unsafe.Add(ref Unsafe.AsRef<NativeIoSlice>(buffers), Isize.FromI32Unchecked(i)).Length));

            return __buffers_native;
        }
    }
}