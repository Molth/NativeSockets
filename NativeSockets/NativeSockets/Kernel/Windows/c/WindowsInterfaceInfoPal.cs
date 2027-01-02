using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using static NativeSockets.WindowsNativeLibName;

#pragma warning disable SYSLIB1054 // Use 'LibraryImportAttribute' instead of 'DllImportAttribute' to generate P/Invoke marshalling code at compile time.

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Provides Windows-specific helpers for resolving network interface names to interface indices.
    /// </summary>
    internal static unsafe class WindowsInterfaceInfoPal
    {
        /// <summary>
        ///     Converts a network interface name (such as "Ethernet" or "Wi-Fi") into its locally unique id (LUID).
        /// </summary>
        /// <param name="__utf16_interfaceName_native">
        ///     Pointer to a null-terminated UTF-16 interface name string.
        /// </param>
        /// <param name="__interfaceLuid_native">Pointer to a buffer that receives the interface LUID.</param>
        /// <returns>0 on success; a non-zero Windows error code on failure.</returns>
        [DllImport(DLL_NAME_IPHLPAPI, EntryPoint = "ConvertInterfaceNameToLuidW", CallingConvention = CALLING_CONVENTION)]
        private static extern uint _ConvertInterfaceNameToLuidW(char* __utf16_interfaceName_native, ulong* __interfaceLuid_native);

        /// <summary>
        ///     Converts a network interface alias (such as "Ethernet" or "Wi-Fi") into its locally unique id (LUID).
        /// </summary>
        /// <param name="__utf16_interfaceAlias_native">
        ///     Pointer to a null-terminated UTF-16 interface alias string.
        /// </param>
        /// <param name="__interfaceLuid_native">Pointer to a buffer that receives the interface LUID.</param>
        /// <returns>0 on success; a non-zero Windows error code on failure.</returns>
        [DllImport(DLL_NAME_IPHLPAPI, EntryPoint = "ConvertInterfaceAliasToLuid", CallingConvention = CALLING_CONVENTION)]
        private static extern uint _ConvertInterfaceAliasToLuid(char* __utf16_interfaceAlias_native, ulong* __interfaceLuid_native);

        /// <summary>
        ///     Converts a network interface LUID into its interface index.
        /// </summary>
        /// <param name="__interfaceLuid_native">Pointer to the interface LUID.</param>
        /// <param name="__ifIndex_native">Pointer to a buffer that receives the interface index.</param>
        /// <returns>0 on success; a non-zero Windows error code on failure.</returns>
        [DllImport(DLL_NAME_IPHLPAPI, EntryPoint = "ConvertInterfaceLuidToIndex", CallingConvention = CALLING_CONVENTION)]
        private static extern uint _ConvertInterfaceLuidToIndex(ulong* __interfaceLuid_native, uint* __ifIndex_native);

        /// <summary>
        ///     Resolves a network interface name to its interface index, which is
        ///     used as the Ipv6 scope id for link‑local and site‑local addresses.
        /// </summary>
        /// <param name="interfaceName">The name of the network interface.</param>
        /// <returns>The interface index on success; otherwise 0.</returns>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when the length of <paramref name="interfaceName" /> is at least 256 UTF-16 code units,
        ///     the count including the terminating character fits in an <see cref="int" />, and memory allocation fails.
        /// </exception>
        /// <exception cref="OverflowException">
        ///     Thrown when the required interface-name allocation size exceeds the maximum native-sized signed integer
        ///     on a 32-bit process in the .NET Standard 2.1 or .NET 5 builds.
        /// </exception>
        [SkipLocalsInit]
        public static uint InterfaceNameToIndex(ReadOnlySpan<char> interfaceName)
        {
            var charCount = interfaceName.Length + 1;

            var __interfaceLuid_native = 0UL;

            using (var __buffers_native = charCount <= 256 ? NativeScratchBuffer<char>.From(stackalloc char[charCount]) : NativeScratchBuffer<char>.Create(charCount))
            {
                var buffer = __buffers_native.AsSpan();
                interfaceName.CopyTo(buffer);
                buffer[^1] = '\0';

                if (_ConvertInterfaceAliasToLuid(__buffers_native.Buffer, &__interfaceLuid_native) != 0U && _ConvertInterfaceNameToLuidW(__buffers_native.Buffer, &__interfaceLuid_native) != 0U)
                    return 0U;
            }

            var __interfaceIndex_native = 0U;

            return _ConvertInterfaceLuidToIndex(&__interfaceLuid_native, &__interfaceIndex_native) == 0U ? __interfaceIndex_native : 0U;
        }
    }
}