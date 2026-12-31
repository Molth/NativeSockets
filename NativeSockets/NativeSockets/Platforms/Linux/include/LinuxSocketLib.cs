using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using static NativeSockets.UnixNativeLibName;
using static NativeSockets.UnixSocketLib;
using static NativeSockets.LinuxSocketOption;
using static NativeSockets.LinuxSocketFlags;

#pragma warning disable CS8981 // The type name only contains lower-cased ascii characters. Such names may become reserved for the language.
#pragma warning disable SYSLIB1054 // Use 'LibraryImportAttribute' instead of 'DllImportAttribute' to generate P/Invoke marshalling code at compile time.

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Provides Unix-specific socket operations using libc functions.
    /// </summary>
    internal static unsafe class LinuxSocketLib
    {
        /// <summary>
        ///     ioctl request that sets or clears the non-blocking flag on
        ///     a file descriptor (FIONBIO). Linux-specific request code.
        /// </summary>
        public const nuint FIONBIO = 0x5421;

        /// <summary>
        ///     Converts an integer value to the <see cref="msghdr.msg_iovlen" /> field of a <see cref="msghdr" /> structure.
        /// </summary>
        /// <param name="value">The integer value representing the number of I/O vectors.</param>
        /// <returns>The value.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static nuint __get_msg_iovlen(int value) => Usize.FromI32Unchecked(value);

        /// <summary>
        ///     Sets a socket option.
        /// </summary>
        /// <param name="__socketHandle_native">The native socket handle.</param>
        /// <param name="optionLevel">The option level.</param>
        /// <param name="optionName">The option name.</param>
        /// <param name="__optionValue_native">Pointer to the option value.</param>
        /// <param name="__optionLength_native">The length of the option value in bytes.</param>
        /// <returns>0 on success; otherwise -1.</returns>
        public static int __setsockopt(int __socketHandle_native, SocketOptionLevel optionLevel, SocketOptionName optionName, void* __optionValue_native, uint __optionLength_native) => _setsockopt(__socketHandle_native, ToNativeSocketOptionLevel(optionLevel), ToNativeSocketOptionName(optionLevel, optionName), __optionValue_native, __optionLength_native);

        /// <summary>
        ///     Gets a socket option.
        /// </summary>
        /// <param name="__socketHandle_native">The native socket handle.</param>
        /// <param name="optionLevel">The option level.</param>
        /// <param name="optionName">The option name.</param>
        /// <param name="__optionValue_native">Pointer to a buffer that receives the option value.</param>
        /// <param name="__optionLength_native">
        ///     Pointer to the buffer length in bytes. On success, receives the length reported for the option.
        /// </param>
        /// <returns>0 on success; otherwise -1.</returns>
        public static int __getsockopt(int __socketHandle_native, SocketOptionLevel optionLevel, SocketOptionName optionName, void* __optionValue_native, uint* __optionLength_native) => _getsockopt(__socketHandle_native, ToNativeSocketOptionLevel(optionLevel), ToNativeSocketOptionName(optionLevel, optionName), __optionValue_native, __optionLength_native);

        /// <summary>
        ///     Sends data on a connected socket.
        /// </summary>
        /// <param name="__socketHandle_native">The native socket handle.</param>
        /// <param name="__pinnedBuffer_native">Pointer to the buffer containing the data to send.</param>
        /// <param name="__len_native">The length of the buffer in bytes.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <returns>The number of bytes sent, or -1 on error.</returns>
        public static nint __send(int __socketHandle_native, void* __pinnedBuffer_native, nuint __len_native, SocketFlags socketFlags) => _send(__socketHandle_native, __pinnedBuffer_native, __len_native, ToNativeSendSocketFlags(socketFlags));

        /// <summary>
        ///     Receives data on a connected socket.
        /// </summary>
        /// <param name="__socketHandle_native">The native socket handle.</param>
        /// <param name="__pinnedBuffer_native">Pointer to the buffer where received data will be stored.</param>
        /// <param name="__len_native">The length of the buffer in bytes.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <returns>The number of bytes received, or -1 on error.</returns>
        public static nint __recv(int __socketHandle_native, void* __pinnedBuffer_native, nuint __len_native, SocketFlags socketFlags) => _recv(__socketHandle_native, __pinnedBuffer_native, __len_native, ToNativeReceiveSocketFlags(socketFlags));

        /// <summary>
        ///     Sends data to a socket address.
        /// </summary>
        /// <param name="__socketHandle_native">The native socket handle.</param>
        /// <param name="__pinnedBuffer_native">Pointer to the buffer containing the data to send.</param>
        /// <param name="__len_native">The length of the buffer in bytes.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <param name="__socketAddress_native">Pointer to the destination socket address.</param>
        /// <param name="__socketAddressSize_native">The size of the destination socket address in bytes.</param>
        /// <returns>The number of bytes sent, or -1 on error.</returns>
        public static nint __sendto(int __socketHandle_native, void* __pinnedBuffer_native, nuint __len_native, SocketFlags socketFlags, sockaddr* __socketAddress_native, uint __socketAddressSize_native) => _sendto(__socketHandle_native, __pinnedBuffer_native, __len_native, ToNativeSendSocketFlags(socketFlags), __socketAddress_native, __socketAddressSize_native);

        /// <summary>
        ///     Receives data from a socket and captures the sender's socket address.
        /// </summary>
        /// <param name="__socketHandle_native">The native socket handle.</param>
        /// <param name="__pinnedBuffer_native">Pointer to the buffer where received data will be stored.</param>
        /// <param name="__len_native">The maximum length of the buffer in bytes.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <param name="__socketAddress_native">Pointer to a buffer that receives the sender's socket address on success.</param>
        /// <param name="__socketAddressSize_native">
        ///     Pointer to the buffer size in bytes. On success, receives the socket address size.
        /// </param>
        /// <returns>The number of bytes received, or -1 on error.</returns>
        public static nint __recvfrom(int __socketHandle_native, void* __pinnedBuffer_native, nuint __len_native, SocketFlags socketFlags, sockaddr* __socketAddress_native, uint* __socketAddressSize_native) => _recvfrom(__socketHandle_native, __pinnedBuffer_native, __len_native, ToNativeReceiveSocketFlags(socketFlags), __socketAddress_native, __socketAddressSize_native);

        /// <summary>
        ///     Sends data from multiple buffers using a socket.
        /// </summary>
        /// <param name="__socketHandle_native">The socket file descriptor.</param>
        /// <param name="__msg_native">Pointer to a <see cref="msghdr" /> structure describing the message.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <returns>The number of bytes sent, or -1 on error.</returns>
        public static nint __sendmsg(int __socketHandle_native, msghdr* __msg_native, SocketFlags socketFlags) => _sendmsg(__socketHandle_native, __msg_native, ToNativeSendSocketFlags(socketFlags));

        /// <summary>
        ///     Receives data into multiple buffers from a socket.
        /// </summary>
        /// <param name="__socketHandle_native">The socket file descriptor.</param>
        /// <param name="__msg_native">
        ///     Pointer to a <see cref="msghdr" /> structure that will receive the message.
        /// </param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <returns>The number of bytes received, or -1 on error.</returns>
        public static nint __recvmsg(int __socketHandle_native, msghdr* __msg_native, SocketFlags socketFlags)
        {
            var result = _recvmsg(__socketHandle_native, __msg_native, ToNativeReceiveSocketFlags(socketFlags));

            if (__msg_native != null)
                __msg_native->msg_flags = (int)FromNativeReceiveSocketFlags(__msg_native->msg_flags);

            return result;
        }

        /// <summary>
        ///     Polls a set of sockets for I/O activity.
        /// </summary>
        /// <param name="fds">Pointer to an array of <see cref="pollfd" /> structures.</param>
        /// <param name="nfds">The number of structures in the array.</param>
        /// <param name="timeout">The timeout in milliseconds; -1 for infinite.</param>
        /// <returns>The number of descriptors with reported events, 0 on timeout, or -1 on error.</returns>
        [DllImport(DLL_NAME_LIBC, EntryPoint = "poll", CallingConvention = CALLING_CONVENTION, SetLastError = true)]
        public static extern int __poll(pollfd* fds, nuint nfds, int timeout);

        /// <summary>
        ///     Represents a message header used with <c>sendmsg</c> and <c>recvmsg</c> on Unix-like systems.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        public struct msghdr
        {
            /// <summary>
            ///     Optional destination or sender socket address.
            /// </summary>
            public void* msg_name;

            /// <summary>
            ///     Size of the socket address pointed to by <see cref="msg_name" />, in bytes.
            /// </summary>
            public uint msg_namelen;

            /// <summary>
            ///     Pointer to an array of <see cref="iovec" /> structures describing the scatter/gather buffers.
            /// </summary>
            public iovec* msg_iov;

            /// <summary>
            ///     Number of elements in the <see cref="msg_iov" /> array.
            /// </summary>
            public nuint msg_iovlen;

            /// <summary>
            ///     Pointer to ancillary data (control messages).
            /// </summary>
            public void* msg_control;

            /// <summary>
            ///     Length of the ancillary data buffer.
            /// </summary>
            public nuint msg_controllen;

            /// <summary>
            ///     Flags received or set for the message.
            /// </summary>
            public int msg_flags;
        }
    }
}