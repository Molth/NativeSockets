using System.Runtime.InteropServices;

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Represents a native Ipv6 socket address structure (<c>sockaddr_in6</c>).
    /// </summary>
    /// <remarks>
    ///     This structure is used for Ipv6 socket operations and matches the native layout of <c>sockaddr_in6</c>.
    ///     It includes the address family, port, flow information, the 128‑bit Ipv6 ip, and a scope id.
    /// </remarks>
    [StructLayout(LayoutKind.Explicit, Size = 28)]
    internal unsafe struct sockaddr_in6
    {
        /// <summary>
        ///     The address family (must be <see cref="SocketPal.ADDRESS_FAMILY_INTER_NETWORK_V6" />).
        /// </summary>
        [FieldOffset(0)]
        public ushort sin6_family;

        /// <summary>
        ///     The port number in network byte order.
        /// </summary>
        [FieldOffset(2)]
        public ushort sin6_port;

        /// <summary>
        ///     The flow information (usually 0).
        /// </summary>
        [FieldOffset(4)]
        public uint sin6_flowinfo;

        /// <summary>
        ///     The 128‑bit Ipv6 ip as a 16‑byte array.
        /// </summary>
        [FieldOffset(8)]
        public fixed byte sin6_addr[16];

        /// <summary>
        ///     The Ipv4 ip stored in the last 4 bytes of an Ipv4-mapped Ipv6 ip.
        /// </summary>
        [FieldOffset(20)]
        public uint sin4_addr;

        /// <summary>
        ///     The scope id for link‑local or site‑local addresses.
        /// </summary>
        [FieldOffset(24)]
        public uint sin6_scope_id;
    }
}