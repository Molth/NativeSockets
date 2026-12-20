using System.Net.Sockets;
using static NativeSockets.UnixSocketLib;
using static NativeSockets.FreeBsdSocketOption;

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Provides Unix-specific socket operations using libc functions.
    /// </summary>
    internal static unsafe class FreeBsdSocketLib
    {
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
    }
}