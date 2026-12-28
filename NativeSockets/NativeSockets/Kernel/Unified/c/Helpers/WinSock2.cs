using System;
using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Provides helper methods.
    /// </summary>
    internal static class WinSock2
    {
        /// <summary>
        ///     Gets the maximum number of vectored buffers that can be stack-allocated for vectored socket operations.
        /// </summary>
        public const int MAX_STACKALLOC_VECTORED_BUFFERS = 32;

        /// <summary>
        ///     Gets a pre‑computed Ipv4‑mapped Ipv6 ip prefix.
        /// </summary>
        private static ReadOnlySpan<byte> AF_INET_4_MAPPED_AF_INET_6_PREFIX => new byte[12] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0xFF, 0xFF };

        /// <summary>
        ///     Converts a 16‑bit unsigned integer from host byte order to network byte order (big‑endian).
        /// </summary>
        /// <param name="host">The value in host byte order.</param>
        /// <returns>The value in network byte order.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ushort HOST_TO_NET_16(ushort host) => BitConverter.IsLittleEndian ? BinaryPrimitives.ReverseEndianness(host) : host;

        /// <summary>
        ///     Converts a 16‑bit unsigned integer from network byte order (big‑endian) to host byte order.
        /// </summary>
        /// <param name="network">The value in network byte order.</param>
        /// <returns>The value in host byte order.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ushort NET_TO_HOST_16(ushort network) => BitConverter.IsLittleEndian ? BinaryPrimitives.ReverseEndianness(network) : network;

        /// <summary>
        ///     Converts a 32‑bit unsigned integer from host byte order to network byte order (big‑endian).
        /// </summary>
        /// <param name="host">The value in host byte order.</param>
        /// <returns>The value in network byte order.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint HOST_TO_NET_32(uint host) => BitConverter.IsLittleEndian ? BinaryPrimitives.ReverseEndianness(host) : host;

        /// <summary>
        ///     Converts a 32‑bit unsigned integer from network byte order (big‑endian) to host byte order.
        /// </summary>
        /// <param name="network">The value in network byte order.</param>
        /// <returns>The value in host byte order.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static uint NET_TO_HOST_32(uint network) => BitConverter.IsLittleEndian ? BinaryPrimitives.ReverseEndianness(network) : network;

        /// <summary>
        ///     Determines whether the ip has the Ipv4-mapped Ipv6 prefix.
        /// </summary>
        /// <param name="ipv6Addr">A reference to the first byte of the 12-byte prefix to check.</param>
        /// <returns>
        ///     <see langword="true" /> if the prefix matches; otherwise, <see langword="false" />.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsIpv4MappedToIpv6(ref byte ipv6Addr) => MemoryMarshal.CreateReadOnlySpan(ref ipv6Addr, 12).SequenceEqual(AF_INET_4_MAPPED_AF_INET_6_PREFIX);

        /// <summary>
        ///     Maps the Ipv4 ip to an Ipv4‑mapped Ipv6 ip.
        /// </summary>
        /// <param name="ipv6Addr">The 16-byte destination for the Ipv4-mapped Ipv6 ip.</param>
        /// <param name="ipv4Addr">The 4-byte source containing the Ipv4 ip.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void MapIpv4ToIpv6(Span<byte> ipv6Addr, [MustNotSelfAlias] ReadOnlySpan<byte> ipv4Addr)
        {
            AF_INET_4_MAPPED_AF_INET_6_PREFIX.CopyTo(ipv6Addr);
            ipv4Addr.CopyTo(ipv6Addr.Slice(12));
        }

        /// <summary>
        ///     Maps the Ipv4‑mapped Ipv6 ip to an Ipv4 ip.
        /// </summary>
        /// <param name="ipv4Addr">The 4-byte destination for the Ipv4 ip.</param>
        /// <param name="ipv6Addr">The 16-byte source containing the Ipv4-mapped Ipv6 ip.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void MapIpv4MappedIpv6ToIpv4(Span<byte> ipv4Addr, ReadOnlySpan<byte> ipv6Addr) => ipv6Addr.Slice(12).CopyTo(ipv4Addr);
    }
}