using System;
using System.Globalization;

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Provides cross-platform helpers for resolving network interface names to interface indices.
    /// </summary>
    internal static unsafe class InterfaceInfoPal
    {
        /// <summary>
        ///     Resolves a network interface name to its interface index, which is
        ///     used as the Ipv6 scope id for link‑local and site‑local addresses.
        /// </summary>
        private static delegate* managed<ReadOnlySpan<char>, uint> _InterfaceNameToIndex;

        /// <summary>
        ///     Initializes the static members of this class.
        /// </summary>
        static InterfaceInfoPal() => _InterfaceNameToIndex = OsName.IsWindows() ? &WindowsInterfaceInfoPal.InterfaceNameToIndex : &UnixInterfaceInfoPal.InterfaceNameToIndex;

        /// <summary>
        ///     Attempts to parse an Ipv6 scope id from the specified text,
        ///     which may be either a numeric value or a network interface name.
        /// </summary>
        /// <param name="scopeIdText">The text to parse.</param>
        /// <param name="scopeId">
        ///     When this method returns, contains the parsed scope id on success; otherwise, 0.
        /// </param>
        /// <returns>
        ///     <see langword="true" /> if the scope id was successfully parsed; otherwise, <see langword="false" />.
        /// </returns>
        /// <exception cref="OverflowException">
        ///     Thrown on Unix when the UTF-8 byte count of the interface name is <see cref="int.MaxValue" />
        ///     and the terminating byte cannot be included and a non-empty scope id cannot be parsed as a
        ///     <see cref="uint" /> value.
        /// </exception>
        /// <exception cref="OverflowException">
        ///     Thrown on Unix when the required interface-name allocation size exceeds the maximum native-sized signed
        ///     integer on a 32-bit process in the .NET Standard 2.1 or .NET 5 builds and a non-empty scope id cannot be
        ///     parsed as a <see cref="uint" /> value.
        /// </exception>
        /// <exception cref="ArgumentException">
        ///     Thrown on Unix when the UTF-8 byte count of the interface name exceeds <see cref="int.MaxValue" />
        ///     and a non-empty scope id cannot be parsed as a <see cref="uint" /> value.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown on Unix when a non-empty scope id cannot be parsed as a <see cref="uint" /> value,
        ///     its UTF-8 byte count is at least 512, the count including the terminating byte fits in an <see cref="int" />,
        ///     and memory allocation fails.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown on Windows when a non-empty scope id cannot be parsed as a <see cref="uint" /> value,
        ///     its length is at least 256 UTF-16 code units, and memory allocation fails.
        /// </exception>
        /// <exception cref="OverflowException">
        ///     Thrown on Windows when the required interface-name allocation size exceeds the maximum native-sized
        ///     signed integer on a 32-bit process in the .NET Standard 2.1 or .NET 5 builds and a non-empty scope id
        ///     cannot be parsed as a <see cref="uint" /> value.
        /// </exception>
        public static bool TryParseScopeId(ReadOnlySpan<char> scopeIdText, out uint scopeId)
        {
            if (scopeIdText.Length == 0)
            {
                scopeId = 0U;
                return false;
            }

            if (uint.TryParse(scopeIdText, NumberStyles.None, CultureInfo.InvariantCulture, out scopeId))
                return true;

            var interfaceIndex = InterfaceNameToIndex(scopeIdText);
            if (interfaceIndex == 0U)
                return false;

            scopeId = interfaceIndex;
            return true;
        }

        /// <summary>
        ///     Resolves a network interface name to its interface index, which is
        ///     used as the Ipv6 scope id for link‑local and site‑local addresses.
        /// </summary>
        /// <param name="interfaceName">The name of the network interface.</param>
        /// <returns>The interface index on success; otherwise 0.</returns>
        /// <exception cref="OverflowException">
        ///     Thrown on Unix when the UTF-8 byte count of the interface name is <see cref="int.MaxValue" /> and the terminating
        ///     byte cannot be included.
        /// </exception>
        /// <exception cref="OverflowException">
        ///     Thrown on Unix when the required interface-name allocation size exceeds the maximum native-sized signed
        ///     integer on a 32-bit process in the .NET Standard 2.1 or .NET 5 builds.
        /// </exception>
        /// <exception cref="ArgumentException">
        ///     Thrown on Unix when the UTF-8 byte count of the interface name exceeds <see cref="int.MaxValue" />.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown on Unix when the UTF-8 byte count of <paramref name="interfaceName" /> is at least 512,
        ///     the count including the terminating byte fits in an <see cref="int" />, and memory allocation fails.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown on Windows when the length of <paramref name="interfaceName" /> is at least 256 UTF-16 code units,
        ///     the count including the terminating character fits in an <see cref="int" />, and memory allocation fails.
        /// </exception>
        /// <exception cref="OverflowException">
        ///     Thrown on Windows when the required interface-name allocation size exceeds the maximum native-sized
        ///     signed integer on a 32-bit process in the .NET Standard 2.1 or .NET 5 builds.
        /// </exception>
        private static uint InterfaceNameToIndex(ReadOnlySpan<char> interfaceName) => _InterfaceNameToIndex(interfaceName);
    }
}