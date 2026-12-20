using System;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using static NativeSockets.WindowsNativeLibName;
using static NativeSockets.WindowsSocketFlags;

#pragma warning disable SYSLIB1054 // Use 'LibraryImportAttribute' instead of 'DllImportAttribute' to generate P/Invoke marshalling code at compile time.

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Provides platform-abstracted socket operations. This class
    ///     contains Windows-specific implementations using Winsock.
    /// </summary>
    internal static unsafe class WindowsSocketLib
    {
        /// <summary>
        ///     Starts up the Winsock library (WSAStartup).
        /// </summary>
        /// <param name="wVersionRequested">
        ///     The highest version of Winsock that the caller can support (e.g., 0x0202 for 2.2).
        /// </param>
        /// <param name="lpWSAData">
        ///     Pointer to a <see cref="WSAData" /> structure that receives the Winsock implementation details.
        /// </param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        [DllImport(DLL_NAME_WS2_32, EntryPoint = "WSAStartup", CallingConvention = CALLING_CONVENTION)]
        public static extern SocketError _WSAStartup(short wVersionRequested, WSAData* lpWSAData);

        /// <summary>
        ///     Cleans up the Winsock library (WSACleanup).
        /// </summary>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        [DllImport(DLL_NAME_WS2_32, EntryPoint = "WSACleanup", CallingConvention = CALLING_CONVENTION)]
        public static extern SocketError _WSACleanup();

        /// <summary>
        ///     Binds a socket to a local socket address.
        /// </summary>
        /// <param name="__socketHandle_native">The native socket handle.</param>
        /// <param name="__socketAddress_native">Pointer to the socket address.</param>
        /// <param name="__socketAddressSize_native">The size of the socket address in bytes.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        [DllImport(DLL_NAME_WS2_32, EntryPoint = "bind", CallingConvention = CALLING_CONVENTION)]
        public static extern SocketError _bind(nint __socketHandle_native, sockaddr* __socketAddress_native, int __socketAddressSize_native);

        /// <summary>
        ///     Retrieves the local name (socket address) of a socket.
        /// </summary>
        /// <param name="__socketHandle_native">The native socket handle.</param>
        /// <param name="__socketAddress_native">Pointer to a buffer that receives the local socket address on success.</param>
        /// <param name="__socketAddressSize_native">
        ///     Pointer to the buffer size in bytes. On success, receives the socket address size.
        /// </param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        [DllImport(DLL_NAME_WS2_32, EntryPoint = "getsockname", CallingConvention = CALLING_CONVENTION)]
        public static extern SocketError _getsockname(nint __socketHandle_native, sockaddr* __socketAddress_native, int* __socketAddressSize_native);

        /// <summary>
        ///     Creates a socket (WSASocketW).
        /// </summary>
        /// <param name="__addressFamily_native">The address family.</param>
        /// <param name="__socketType_native">The socket type.</param>
        /// <param name="__protocolType_native">The protocol type.</param>
        /// <param name="__protocolInfo_native">
        ///     Pointer to a WSAPROTOCOL_INFO structure (can be <see langword="null" />).
        /// </param>
        /// <param name="__group_native">Reserved; must be 0.</param>
        /// <param name="__flags_native">Socket flags (e.g., WSA_FLAG_OVERLAPPED).</param>
        /// <returns>The native socket handle on success; otherwise -1.</returns>
        [DllImport(DLL_NAME_WS2_32, EntryPoint = "WSASocketW", CallingConvention = CALLING_CONVENTION)]
        public static extern nint _WSASocketW(AddressFamily __addressFamily_native, SocketType __socketType_native, ProtocolType __protocolType_native, nint __protocolInfo_native, int __group_native, int __flags_native);

        /// <summary>
        ///     Controls the I/O mode of a socket (ioctlsocket).
        /// </summary>
        /// <param name="__socketHandle_native">The native socket handle.</param>
        /// <param name="__cmd_native">The command to perform (e.g., FIONBIO for non-blocking).</param>
        /// <param name="__argp_native">Pointer to the argument for the command.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        [DllImport(DLL_NAME_WS2_32, EntryPoint = "ioctlsocket", CallingConvention = CALLING_CONVENTION)]
        public static extern SocketError _ioctlsocket(nint __socketHandle_native, int __cmd_native, int* __argp_native);

        /// <summary>
        ///     Sets a socket option.
        /// </summary>
        /// <param name="__socketHandle_native">The native socket handle.</param>
        /// <param name="__optionLevel_native">The option level.</param>
        /// <param name="__optionName_native">The option name.</param>
        /// <param name="__optionValue_native">Pointer to the option value.</param>
        /// <param name="__optionLength_native">The length of the option value in bytes.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        [DllImport(DLL_NAME_WS2_32, EntryPoint = "setsockopt", CallingConvention = CALLING_CONVENTION)]
        public static extern SocketError _setsockopt(nint __socketHandle_native, SocketOptionLevel __optionLevel_native, SocketOptionName __optionName_native, void* __optionValue_native, int __optionLength_native);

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
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        [DllImport(DLL_NAME_WS2_32, EntryPoint = "getsockopt", CallingConvention = CALLING_CONVENTION)]
        public static extern SocketError _getsockopt(nint __socketHandle_native, SocketOptionLevel __optionLevel_native, SocketOptionName __optionName_native, void* __optionValue_native, int* __optionLength_native);

        /// <summary>
        ///     Connects a socket to a remote socket address, with optional connection data
        ///     and quality of service parameters.
        /// </summary>
        /// <param name="__socketHandle_native">The native socket handle.</param>
        /// <param name="__socketAddress_native">Pointer to the socket address of the remote endpoint.</param>
        /// <param name="__socketAddressSize_native">The size of the socket address in bytes.</param>
        /// <param name="__inBuffer_native">
        ///     Pointer to a buffer containing connection data to send to the peer; can be <see langword="null" />.
        /// </param>
        /// <param name="__outBuffer_native">
        ///     Pointer to a buffer to receive connection data from the peer; can be <see langword="null" />.
        /// </param>
        /// <param name="__sQOS_native">
        ///     Pointer to a <c>QOS</c> structure specifying the socket's
        ///     quality of service; can be <see langword="null" />.
        /// </param>
        /// <param name="__gQOS_native">
        ///     Reserved for socket groups; should be <see langword="null" />.
        /// </param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        [DllImport(DLL_NAME_WS2_32, EntryPoint = "WSAConnect", CallingConvention = CALLING_CONVENTION)]
        public static extern SocketError _WSAConnect(nint __socketHandle_native, sockaddr* __socketAddress_native, int __socketAddressSize_native, nint __inBuffer_native, nint __outBuffer_native, nint __sQOS_native, nint __gQOS_native);

        /// <summary>
        ///     Closes a socket (closesocket).
        /// </summary>
        /// <param name="__socketHandle_native">The native socket handle.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        [DllImport(DLL_NAME_WS2_32, EntryPoint = "closesocket", CallingConvention = CALLING_CONVENTION)]
        public static extern SocketError _closesocket(nint __socketHandle_native);

        /// <summary>
        ///     Sends data on a connected socket.
        /// </summary>
        /// <param name="__socketHandle_native">The native socket handle.</param>
        /// <param name="__pinnedBuffer_native">Pointer to the buffer containing the data to send.</param>
        /// <param name="__len_native">The length of the buffer in bytes.</param>
        /// <param name="__socketFlags_native">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <returns>The number of bytes sent, or -1 on error.</returns>
        [DllImport(DLL_NAME_WS2_32, EntryPoint = "send", CallingConvention = CALLING_CONVENTION)]
        public static extern int _send(nint __socketHandle_native, void* __pinnedBuffer_native, int __len_native, SocketFlags __socketFlags_native);

        /// <summary>
        ///     Sends data on a connected socket.
        /// </summary>
        /// <param name="__socketHandle_native">The native socket handle.</param>
        /// <param name="__pinnedBuffer_native">Pointer to the buffer containing the data to send.</param>
        /// <param name="__len_native">The length of the buffer in bytes.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <returns>The number of bytes sent, or -1 on error.</returns>
        public static int __send(nint __socketHandle_native, void* __pinnedBuffer_native, int __len_native, SocketFlags socketFlags) => _send(__socketHandle_native, __pinnedBuffer_native, __len_native, ToNativeSendSocketFlags(socketFlags));

        /// <summary>
        ///     Receives data on a connected socket.
        /// </summary>
        /// <param name="__socketHandle_native">The native socket handle.</param>
        /// <param name="__pinnedBuffer_native">Pointer to the buffer where received data will be stored.</param>
        /// <param name="__len_native">The length of the buffer in bytes.</param>
        /// <param name="__socketFlags_native">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <returns>The number of bytes received, or -1 on error.</returns>
        [DllImport(DLL_NAME_WS2_32, EntryPoint = "recv", CallingConvention = CALLING_CONVENTION)]
        public static extern int _recv(nint __socketHandle_native, void* __pinnedBuffer_native, int __len_native, SocketFlags __socketFlags_native);

        /// <summary>
        ///     Receives data on a connected socket.
        /// </summary>
        /// <param name="__socketHandle_native">The native socket handle.</param>
        /// <param name="__pinnedBuffer_native">Pointer to the buffer where received data will be stored.</param>
        /// <param name="__len_native">The length of the buffer in bytes.</param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <returns>The number of bytes received, or -1 on error.</returns>
        public static int __recv(nint __socketHandle_native, void* __pinnedBuffer_native, int __len_native, SocketFlags socketFlags) => _recv(__socketHandle_native, __pinnedBuffer_native, __len_native, ToNativeReceiveSocketFlags(socketFlags));

        /// <summary>
        ///     Sends data to a socket address.
        /// </summary>
        /// <param name="__socketHandle_native">The native socket handle.</param>
        /// <param name="__pinnedBuffer_native">Pointer to the buffer containing the data to send.</param>
        /// <param name="__len_native">The length of the buffer in bytes.</param>
        /// <param name="__socketFlags_native">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <param name="__socketAddress_native">Pointer to the destination socket address.</param>
        /// <param name="__socketAddressSize_native">The size of the destination socket address in bytes.</param>
        /// <returns>The number of bytes sent, or -1 on error.</returns>
        [DllImport(DLL_NAME_WS2_32, EntryPoint = "sendto", CallingConvention = CALLING_CONVENTION)]
        public static extern int _sendto(nint __socketHandle_native, void* __pinnedBuffer_native, int __len_native, SocketFlags __socketFlags_native, void* __socketAddress_native, int __socketAddressSize_native);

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
        public static int __sendto(nint __socketHandle_native, void* __pinnedBuffer_native, int __len_native, SocketFlags socketFlags, void* __socketAddress_native, int __socketAddressSize_native) => _sendto(__socketHandle_native, __pinnedBuffer_native, __len_native, ToNativeSendSocketFlags(socketFlags), __socketAddress_native, __socketAddressSize_native);

        /// <summary>
        ///     Receives data from a socket and captures the sender's socket address.
        /// </summary>
        /// <param name="__socketHandle_native">The native socket handle.</param>
        /// <param name="__pinnedBuffer_native">Pointer to the buffer where received data will be stored.</param>
        /// <param name="__len_native">The maximum length of the buffer in bytes.</param>
        /// <param name="__socketFlags_native">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <param name="__socketAddress_native">Pointer to a buffer that receives the sender's socket address on success.</param>
        /// <param name="__socketAddressSize_native">
        ///     Pointer to the buffer size in bytes. On success, receives the socket address size.
        /// </param>
        /// <returns>The number of bytes received, or -1 on error.</returns>
        [DllImport(DLL_NAME_WS2_32, EntryPoint = "recvfrom", CallingConvention = CALLING_CONVENTION)]
        public static extern int _recvfrom(nint __socketHandle_native, void* __pinnedBuffer_native, int __len_native, SocketFlags __socketFlags_native, void* __socketAddress_native, int* __socketAddressSize_native);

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
        public static int __recvfrom(nint __socketHandle_native, void* __pinnedBuffer_native, int __len_native, SocketFlags socketFlags, void* __socketAddress_native, int* __socketAddressSize_native) => _recvfrom(__socketHandle_native, __pinnedBuffer_native, __len_native, ToNativeReceiveSocketFlags(socketFlags), __socketAddress_native, __socketAddressSize_native);

        /// <summary>
        ///     Polls a set of sockets for I/O activity (select).
        /// </summary>
        /// <param name="__ignoredParameter_native">Ignored; pass 0.</param>
        /// <param name="__readfds_native">Pointer to the read file descriptor set.</param>
        /// <param name="__writefds_native">Pointer to the write file descriptor set.</param>
        /// <param name="__exceptfds_native">Pointer to the except file descriptor set.</param>
        /// <param name="__timeout_native">
        ///     Pointer to a <see cref="WindowsTimeValue" /> structure specifying the timeout.
        /// </param>
        /// <returns>The number of sockets ready, 0 on timeout, or -1 on error.</returns>
        [DllImport(DLL_NAME_WS2_32, EntryPoint = "select", CallingConvention = CALLING_CONVENTION)]
        public static extern int _select(int __ignoredParameter_native, nint* __readfds_native, nint* __writefds_native, nint* __exceptfds_native, WindowsTimeValue* __timeout_native);

        /// <summary>
        ///     Retrieves the last socket error code (WSAGetLastError).
        /// </summary>
        /// <returns>The last Winsock error code.</returns>
        [DllImport(DLL_NAME_WS2_32, EntryPoint = "WSAGetLastError", CallingConvention = CALLING_CONVENTION)]
        public static extern int _WSAGetLastError();

        /// <summary>
        ///     Performs a Winsock I/O control operation (WSAIoctl).
        /// </summary>
        /// <param name="__socketHandle_native">The native socket handle.</param>
        /// <param name="__ioControlCode_native">The control code.</param>
        /// <param name="__inBuffer_native">Pointer to the input buffer.</param>
        /// <param name="__inBufferSize_native">The size of the input buffer.</param>
        /// <param name="__outBuffer_native">Pointer to the output buffer.</param>
        /// <param name="__outBufferSize_native">The size of the output buffer.</param>
        /// <param name="__bytesTransferred_native">
        ///     Pointer to a variable that receives the number of bytes transferred.
        /// </param>
        /// <param name="__overlapped_native">
        ///     Pointer to an overlapped structure (can be <see langword="null" />).
        /// </param>
        /// <param name="__completionRoutine_native">A completion routine (can be <see langword="null" />).</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        [DllImport(DLL_NAME_WS2_32, EntryPoint = "WSAIoctl", CallingConvention = CALLING_CONVENTION)]
        public static extern SocketError _WSAIoctl(nint __socketHandle_native, int __ioControlCode_native, void* __inBuffer_native, int __inBufferSize_native, void* __outBuffer_native, int __outBufferSize_native, int* __bytesTransferred_native, nint __overlapped_native, nint __completionRoutine_native);

        /// <summary>
        ///     Sends data using Winsock scatter/gather (WSASend).
        /// </summary>
        /// <param name="__socketHandle_native">The native socket handle.</param>
        /// <param name="__buffers_native">Pointer to an array of <see cref="WSABuffer" />.</param>
        /// <param name="__bufferCount_native">The number of buffer descriptors.</param>
        /// <param name="__bytesTransferred_native">
        ///     Pointer to a variable that receives the number of bytes sent.
        /// </param>
        /// <param name="__socketFlags_native">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <param name="__overlapped_native">
        ///     Pointer to an overlapped structure (can be <see langword="null" />).
        /// </param>
        /// <param name="__completionRoutine_native">A completion routine (can be <see langword="null" />).</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        [DllImport(DLL_NAME_WS2_32, EntryPoint = "WSASend", CallingConvention = CALLING_CONVENTION)]
        public static extern SocketError _WSASend(nint __socketHandle_native, WSABuffer* __buffers_native, int __bufferCount_native, int* __bytesTransferred_native, SocketFlags __socketFlags_native, NativeOverlapped* __overlapped_native, nint __completionRoutine_native);

        /// <summary>
        ///     Sends data using Winsock scatter/gather (WSASend).
        /// </summary>
        /// <param name="__socketHandle_native">The native socket handle.</param>
        /// <param name="__buffers_native">Pointer to an array of <see cref="WSABuffer" />.</param>
        /// <param name="__bufferCount_native">The number of buffer descriptors.</param>
        /// <param name="__bytesTransferred_native">
        ///     Pointer to a variable that receives the number of bytes sent.
        /// </param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <param name="__overlapped_native">
        ///     Pointer to an overlapped structure (can be <see langword="null" />).
        /// </param>
        /// <param name="__completionRoutine_native">A completion routine (can be <see langword="null" />).</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        public static SocketError __WSASend(nint __socketHandle_native, WSABuffer* __buffers_native, int __bufferCount_native, int* __bytesTransferred_native, SocketFlags socketFlags, NativeOverlapped* __overlapped_native, nint __completionRoutine_native) => _WSASend(__socketHandle_native, __buffers_native, __bufferCount_native, __bytesTransferred_native, ToNativeSendSocketFlags(socketFlags), __overlapped_native, __completionRoutine_native);

        /// <summary>
        ///     Sends data to a socket address using Winsock scatter/gather (WSASendTo).
        /// </summary>
        /// <param name="__socketHandle_native">The native socket handle.</param>
        /// <param name="__buffers_native">Pointer to an array of <see cref="WSABuffer" />.</param>
        /// <param name="__bufferCount_native">The number of buffer descriptors.</param>
        /// <param name="__bytesTransferred_native">
        ///     Pointer to a variable that receives the number of bytes sent.
        /// </param>
        /// <param name="__socketFlags_native">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <param name="__socketAddress_native">Pointer to the destination socket address.</param>
        /// <param name="__socketAddressSize_native">The size of the destination socket address in bytes.</param>
        /// <param name="__overlapped_native">
        ///     Pointer to an overlapped structure (can be <see langword="null" />).
        /// </param>
        /// <param name="__completionRoutine_native">A completion routine (can be <see langword="null" />).</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        [DllImport(DLL_NAME_WS2_32, EntryPoint = "WSASendTo", CallingConvention = CALLING_CONVENTION)]
        public static extern SocketError _WSASendTo(nint __socketHandle_native, WSABuffer* __buffers_native, int __bufferCount_native, int* __bytesTransferred_native, SocketFlags __socketFlags_native, void* __socketAddress_native, int __socketAddressSize_native, NativeOverlapped* __overlapped_native, nint __completionRoutine_native);

        /// <summary>
        ///     Sends data to a socket address using Winsock scatter/gather (WSASendTo).
        /// </summary>
        /// <param name="__socketHandle_native">The native socket handle.</param>
        /// <param name="__buffers_native">Pointer to an array of <see cref="WSABuffer" />.</param>
        /// <param name="__bufferCount_native">The number of buffer descriptors.</param>
        /// <param name="__bytesTransferred_native">
        ///     Pointer to a variable that receives the number of bytes sent.
        /// </param>
        /// <param name="socketFlags">A bitwise combination of the <see cref="SocketFlags" /> values.</param>
        /// <param name="__socketAddress_native">Pointer to the destination socket address.</param>
        /// <param name="__socketAddressSize_native">The size of the destination socket address in bytes.</param>
        /// <param name="__overlapped_native">
        ///     Pointer to an overlapped structure (can be <see langword="null" />).
        /// </param>
        /// <param name="__completionRoutine_native">A completion routine (can be <see langword="null" />).</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        public static SocketError __WSASendTo(nint __socketHandle_native, WSABuffer* __buffers_native, int __bufferCount_native, int* __bytesTransferred_native, SocketFlags socketFlags, void* __socketAddress_native, int __socketAddressSize_native, NativeOverlapped* __overlapped_native, nint __completionRoutine_native) => _WSASendTo(__socketHandle_native, __buffers_native, __bufferCount_native, __bytesTransferred_native, ToNativeSendSocketFlags(socketFlags), __socketAddress_native, __socketAddressSize_native, __overlapped_native, __completionRoutine_native);

        /// <summary>
        ///     Receives data using Winsock scatter/gather (WSARecv).
        /// </summary>
        /// <param name="__socketHandle_native">The native socket handle.</param>
        /// <param name="__buffer_native">Pointer to an array of <see cref="WSABuffer" />.</param>
        /// <param name="__bufferCount_native">The number of buffer descriptors.</param>
        /// <param name="__bytesTransferred_native">
        ///     Pointer to a variable that receives the number of bytes received.
        /// </param>
        /// <param name="__socketFlags_native">Pointer to the socket flags; can be <see langword="null" />.</param>
        /// <param name="__overlapped_native">
        ///     Pointer to an overlapped structure (can be <see langword="null" />).
        /// </param>
        /// <param name="__completionRoutine_native">A completion routine (can be <see langword="null" />).</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        [DllImport(DLL_NAME_WS2_32, EntryPoint = "WSARecv", CallingConvention = CALLING_CONVENTION)]
        public static extern SocketError _WSARecv(nint __socketHandle_native, WSABuffer* __buffer_native, int __bufferCount_native, int* __bytesTransferred_native, SocketFlags* __socketFlags_native, NativeOverlapped* __overlapped_native, nint __completionRoutine_native);

        /// <summary>
        ///     Receives data using Winsock scatter/gather (WSARecv).
        /// </summary>
        /// <param name="__socketHandle_native">The native socket handle.</param>
        /// <param name="__buffer_native">Pointer to an array of <see cref="WSABuffer" />.</param>
        /// <param name="__bufferCount_native">The number of buffer descriptors.</param>
        /// <param name="__bytesTransferred_native">
        ///     Pointer to a variable that receives the number of bytes received.
        /// </param>
        /// <param name="socketFlags">Pointer to the socket flags; can be <see langword="null" />.</param>
        /// <param name="__overlapped_native">
        ///     Pointer to an overlapped structure (can be <see langword="null" />).
        /// </param>
        /// <param name="__completionRoutine_native">A completion routine (can be <see langword="null" />).</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        public static SocketError __WSARecv(nint __socketHandle_native, WSABuffer* __buffer_native, int __bufferCount_native, int* __bytesTransferred_native, SocketFlags* socketFlags, NativeOverlapped* __overlapped_native, nint __completionRoutine_native)
        {
            if (socketFlags != null)
                Unsafe.AsRef<SocketFlags>(socketFlags) = ToNativeReceiveSocketFlags(Unsafe.AsRef<SocketFlags>(socketFlags));

            var result = _WSARecv(__socketHandle_native, __buffer_native, __bufferCount_native, __bytesTransferred_native, socketFlags, __overlapped_native, __completionRoutine_native);

            if (socketFlags != null)
                Unsafe.AsRef<SocketFlags>(socketFlags) = FromNativeReceiveSocketFlags(Unsafe.AsRef<SocketFlags>(socketFlags));

            return result;
        }

        /// <summary>
        ///     Receives data and captures the sender's socket address using Winsock scatter/gather (WSARecvFrom).
        /// </summary>
        /// <param name="__socketHandle_native">The native socket handle.</param>
        /// <param name="__buffers_native">Pointer to an array of <see cref="WSABuffer" />.</param>
        /// <param name="__bufferCount_native">The number of buffer descriptors.</param>
        /// <param name="__bytesTransferred_native">
        ///     Pointer to a variable that receives the number of bytes received.
        /// </param>
        /// <param name="__socketFlags_native">Pointer to the socket flags; can be <see langword="null" />.</param>
        /// <param name="__socketAddressPointer_native">Pointer to a buffer that receives the sender's socket address on success.</param>
        /// <param name="__socketAddressSizePointer_native">
        ///     Pointer to the buffer size in bytes. On success, receives the socket address size.
        /// </param>
        /// <param name="__overlapped_native">
        ///     Pointer to an overlapped structure (can be <see langword="null" />).
        /// </param>
        /// <param name="__completionRoutine_native">A completion routine (can be <see langword="null" />).</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        [DllImport(DLL_NAME_WS2_32, EntryPoint = "WSARecvFrom", CallingConvention = CALLING_CONVENTION)]
        public static extern SocketError _WSARecvFrom(nint __socketHandle_native, WSABuffer* __buffers_native, int __bufferCount_native, int* __bytesTransferred_native, SocketFlags* __socketFlags_native, void* __socketAddressPointer_native, void* __socketAddressSizePointer_native, NativeOverlapped* __overlapped_native, nint __completionRoutine_native);

        /// <summary>
        ///     Receives data and captures the sender's socket address using Winsock scatter/gather (WSARecvFrom).
        /// </summary>
        /// <param name="__socketHandle_native">The native socket handle.</param>
        /// <param name="__buffers_native">Pointer to an array of <see cref="WSABuffer" />.</param>
        /// <param name="__bufferCount_native">The number of buffer descriptors.</param>
        /// <param name="__bytesTransferred_native">
        ///     Pointer to a variable that receives the number of bytes received.
        /// </param>
        /// <param name="socketFlags">Pointer to the socket flags; can be <see langword="null" />.</param>
        /// <param name="__socketAddressPointer_native">Pointer to a buffer that receives the sender's socket address on success.</param>
        /// <param name="__socketAddressSizePointer_native">
        ///     Pointer to the buffer size in bytes. On success, receives the socket address size.
        /// </param>
        /// <param name="__overlapped_native">
        ///     Pointer to an overlapped structure (can be <see langword="null" />).
        /// </param>
        /// <param name="__completionRoutine_native">A completion routine (can be <see langword="null" />).</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        public static SocketError __WSARecvFrom(nint __socketHandle_native, WSABuffer* __buffers_native, int __bufferCount_native, int* __bytesTransferred_native, SocketFlags* socketFlags, void* __socketAddressPointer_native, void* __socketAddressSizePointer_native, NativeOverlapped* __overlapped_native, nint __completionRoutine_native)
        {
            if (socketFlags != null)
                Unsafe.AsRef<SocketFlags>(socketFlags) = ToNativeReceiveSocketFlags(Unsafe.AsRef<SocketFlags>(socketFlags));

            var result = _WSARecvFrom(__socketHandle_native, __buffers_native, __bufferCount_native, __bytesTransferred_native, socketFlags, __socketAddressPointer_native, __socketAddressSizePointer_native, __overlapped_native, __completionRoutine_native);

            if (socketFlags != null)
                Unsafe.AsRef<SocketFlags>(socketFlags) = FromNativeReceiveSocketFlags(Unsafe.AsRef<SocketFlags>(socketFlags));

            return result;
        }

        /// <summary>
        ///     Converts a time duration in microseconds to a <see cref="WindowsTimeValue" /> structure.
        /// </summary>
        /// <param name="microseconds">The duration in microseconds.</param>
        /// <param name="socketTime">The <see cref="WindowsTimeValue" /> structure to fill.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void MicrosecondsToTimeValue(long microseconds, ref WindowsTimeValue socketTime)
        {
            const long microcnv = 1000000L;
            var quotient = microseconds / microcnv;
            var remainder = microseconds.WrappingSub(quotient.WrappingMul(microcnv));
            socketTime.Seconds = I32.FromI64Unchecked(quotient);
            socketTime.Microseconds = I32.FromI64Unchecked(remainder);
        }

        /// <summary>
        ///     Checks whether a socket is present in the file descriptor set.
        /// </summary>
        /// <param name="socket">The socket handle to check for.</param>
        /// <param name="fileDescriptorSet">
        ///     A pointer to a file descriptor set in the format used by Winsock's <c>select</c> function. The
        ///     first element is the count of sockets in the set, and subsequent elements are the socket handles.
        /// </param>
        /// <returns>
        ///     <see langword="true" /> if <paramref name="socket" />
        ///     is in the set; otherwise, <see langword="false" />.
        /// </returns>
        /// <remarks>
        ///     This method mimics the behavior of the Winsock <c>FD_ISSET</c> macro, which is used
        ///     after a call to <c>select</c> to determine which sockets have pending events. In Winsock,
        ///     <c>fd_set</c> is implemented as an array of sockets with a count, rather than a bitmask.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool FD_ISSET(nint socket, nint* fileDescriptorSet) => I32.FromIsizeUnchecked(Unsafe.AsRef<nint>(fileDescriptorSet)) != 0 && Unsafe.Add(ref Unsafe.AsRef<nint>(fileDescriptorSet), Isize.FromI32Unchecked(1)) == socket;

        /// <summary>
        ///     Builds a <see cref="NativeScopedArray{WSABuffer}" /> from an array of <see cref="NativeIoSlice" />.
        /// </summary>
        /// <param name="buffer">A span that can be used for temporary storage (e.g., stackalloc).</param>
        /// <param name="buffers">Pointer to an array of <see cref="NativeIoSlice" />.</param>
        /// <param name="bufferCount">The number of buffer descriptors.</param>
        /// <returns>A <see cref="NativeScopedArray{WSABuffer}" /> that wraps the converted buffers.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NativeScopedArray<WSABuffer> Build([MustBePinned] Span<WSABuffer> buffer, NativeIoSlice* buffers, int bufferCount)
        {
            var __buffers_native = NativeScopedArray<WSABuffer>.CreateOrFrom(buffer, bufferCount);
            var span = __buffers_native.AsSpan();
            for (var i = 0; i < bufferCount; i = i.WrappingAdd(1))
                span[i] = WSABuffer.From(Usize.FromI32Unchecked(Unsafe.Add(ref Unsafe.AsRef<NativeIoSlice>(buffers), Isize.FromI32Unchecked(i)).Length), Unsafe.Add(ref Unsafe.AsRef<NativeIoSlice>(buffers), Isize.FromI32Unchecked(i)).Buffer);

            return __buffers_native;
        }
    }
}