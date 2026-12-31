using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using static NativeSockets.UnixNativeLibName;

#pragma warning disable SYSLIB1054 // Use 'LibraryImportAttribute' instead of 'DllImportAttribute' to generate P/Invoke marshalling code at compile time.

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Provides Unix-specific helpers for resolving network interface names to interface indices.
    /// </summary>
    internal static unsafe class UnixInterfaceInfoPal
    {
        /// <summary>
        ///     Returns the interface index of the network interface whose name is given by
        ///     <paramref name="__utf8_interfaceName_native" /> (see <c>if_nametoindex(3)</c>).
        ///     The interface index is commonly used as the Ipv6 scope id for link‑local addresses.
        /// </summary>
        /// <param name="__utf8_interfaceName_native">Pointer to a null-terminated UTF‑8 interface name string.</param>
        /// <returns>The interface index on success; 0 on failure, with the error code available via errno.</returns>
        [DllImport(DLL_NAME_LIBC, EntryPoint = "if_nametoindex", CallingConvention = CALLING_CONVENTION, SetLastError = true)]
        private static extern uint _if_nametoindex(void* __utf8_interfaceName_native);

        /// <summary>
        ///     Resolves a network interface name to its interface index, which is
        ///     used as the Ipv6 scope id for link‑local and site‑local addresses.
        /// </summary>
        /// <param name="interfaceName">The name of the network interface.</param>
        /// <returns>The interface index on success; otherwise 0.</returns>
        /// <exception cref="OverflowException">
        ///     Thrown when the UTF-8 byte count of <paramref name="interfaceName" /> is <see cref="int.MaxValue" />
        ///     and the terminating byte cannot be included.
        /// </exception>
        /// <exception cref="OverflowException">
        ///     Thrown when the required allocation size exceeds the supported native allocation size on a 32-bit
        ///     process in the .NET Standard 2.1 or .NET 5 builds.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when the UTF-8 byte count of <paramref name="interfaceName" /> is at least 512,
        ///     the count including the terminating byte fits in an <see cref="int" />, and memory allocation fails.
        /// </exception>
        /// <exception cref="ArgumentException">
        ///     Thrown when the UTF-8 byte count of <paramref name="interfaceName" /> exceeds <see cref="int.MaxValue" />.
        /// </exception>
        [SkipLocalsInit]
        public static uint InterfaceNameToIndex(ReadOnlySpan<char> interfaceName)
        {
            var byteCount = Encoding.UTF8.GetByteCount(interfaceName) + 1;

            uint __interfaceIndex_native;

            using (var __buffers_native = byteCount <= 512 ? NativeScratchBuffer<byte>.From(stackalloc byte[byteCount]) : NativeScratchBuffer<byte>.Create(byteCount))
            {
                var buffer = __buffers_native.AsSpan();
                Encoding.UTF8.GetBytes(interfaceName, buffer);
                buffer[^1] = U8.FromCharUnchecked('\0');

                __interfaceIndex_native = _if_nametoindex(__buffers_native.Buffer);
            }

            return __interfaceIndex_native;
        }
    }
}