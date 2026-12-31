using System;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Provides extension methods for <see cref="NativeSocketAddress" />.
    /// </summary>
    public static unsafe class NativeSocketAddressExtensions
    {
        /// <summary>
        ///     Maps this socket address to an Ipv6 socket address.
        /// </summary>
        /// <param name="socketAddress">The <see cref="NativeSocketAddress" /> to map.</param>
        /// <param name="scopeId">The Ipv6 scope id.</param>
        /// <param name="result">When this method returns successfully, contains the mapped <see cref="NativeSocketAddress" />.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     <list type="bullet">
        ///         <item>
        ///             <para>
        ///                 If the family is already Ipv6, the socket address is returned as-is.
        ///             </para>
        ///         </item>
        ///         <item>
        ///             <para>
        ///                 If the family is Ipv4, the ip is mapped to <c>::ffff:a.b.c.d</c>, and
        ///                 the resulting Ipv6 socket address uses <paramref name="scopeId" />.
        ///             </para>
        ///         </item>
        ///         <item>
        ///             <para>
        ///                 If the family is neither Ipv4 nor Ipv6, returns
        ///                 <see cref="SocketError.AddressFamilyNotSupported" />.
        ///             </para>
        ///         </item>
        ///     </list>
        /// </remarks>
        [SkipLocalsInit]
        [return: MustBeUsed]
        public static SocketError MapToIpv6(this NativeSocketAddress socketAddress, uint scopeId, out NativeSocketAddress result)
        {
            if (socketAddress.IsIpv6)
            {
                result = socketAddress;
                return SocketError.Success;
            }

            if (!socketAddress.IsIpv4)
            {
                Unsafe.SkipInit(out result);
                return SocketError.AddressFamilyNotSupported;
            }

            result = default;
            result.Family = AddressFamily.InterNetworkV6;
            result.Port = socketAddress.Port;

            WinSock2.MapIpv4ToIpv6(result.Ip, socketAddress.Ip);
            result.ScopeId = scopeId;

            return SocketError.Success;
        }

        /// <summary>
        ///     Maps this socket address to an Ipv4 socket address.
        /// </summary>
        /// <param name="socketAddress">The <see cref="NativeSocketAddress" /> to map.</param>
        /// <param name="result">When this method returns successfully, contains the mapped <see cref="NativeSocketAddress" />.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     <list type="bullet">
        ///         <item>
        ///             <para>
        ///                 If the family is already Ipv4, the socket address is returned as-is.
        ///             </para>
        ///         </item>
        ///         <item>
        ///             <para>
        ///                 If the family is Ipv6 and the ip is Ipv4-mapped, the embedded Ipv4 ip is
        ///                 extracted. <br /> The Ipv6-specific fields (scope id, flow info) are discarded.
        ///             </para>
        ///         </item>
        ///         <item>
        ///             <para>
        ///                 If the family is Ipv6 but the ip is not Ipv4-mapped, returns
        ///                 <see cref="SocketError.InvalidArgument" />.
        ///             </para>
        ///         </item>
        ///         <item>
        ///             <para>
        ///                 If the family is neither Ipv4 nor Ipv6, returns
        ///                 <see cref="SocketError.AddressFamilyNotSupported" />.
        ///             </para>
        ///         </item>
        ///     </list>
        /// </remarks>
        [SkipLocalsInit]
        [return: MustBeUsed]
        public static SocketError MapToIpv4(this NativeSocketAddress socketAddress, out NativeSocketAddress result)
        {
            if (socketAddress.IsIpv4)
            {
                result = socketAddress;
                return SocketError.Success;
            }

            if (!socketAddress.IsIpv4MappedToIpv6)
            {
                Unsafe.SkipInit(out result);
                return socketAddress.IsIpv6 ? SocketError.InvalidArgument : SocketError.AddressFamilyNotSupported;
            }

            result = default;
            result.Family = AddressFamily.InterNetwork;
            result.Port = socketAddress.Port;

            WinSock2.MapIpv4MappedIpv6ToIpv4(result.Ip, socketAddress.Ip);

            return SocketError.Success;
        }

        /// <summary>
        ///     Serializes a <see cref="NativeSocketAddress" /> into the specified byte span.
        /// </summary>
        /// <param name="socketAddress">The <see cref="NativeSocketAddress" /> to serialize.</param>
        /// <param name="destination">
        ///     The byte span to receive the serialized socket address. On
        ///     success, it is sliced to the number of bytes actually written.
        /// </param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     <list type="bullet">
        ///         <item>
        ///             <description>
        ///                 An Ipv4 socket address is serialized as <c>8</c> bytes.
        ///             </description>
        ///         </item>
        ///         <item>
        ///             <description>
        ///                 An Ipv6 socket address is serialized as <c>28</c> bytes.
        ///             </description>
        ///         </item>
        ///     </list>
        ///     The first two bytes contain the managed <see cref="AddressFamily" /> value in network byte order.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError Serialize(in this NativeSocketAddress socketAddress, [MustNotSelfAlias] ref Span<byte> destination) => NativeSocketAddressPal.Serialize(ref destination, socketAddress);

        /// <summary>
        ///     Tries to format a <see cref="NativeSocketAddress" /> as an
        ///     <see cref="IPEndPoint" /> string into the provided span of characters.
        /// </summary>
        /// <param name="socketAddress">The <see cref="NativeSocketAddress" /> to format.</param>
        /// <param name="destination">
        ///     The character span to receive the <see cref="IPEndPoint" />
        ///     string; resized to the actual length on success.
        /// </param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        [SkipLocalsInit]
        [return: MustBeUsed]
        public static SocketError TryFormat(in this NativeSocketAddress socketAddress, ref Span<char> destination)
        {
            Span<char> chars = stackalloc char[NativeSocketAddressPal.MAX_STACKALLOC_FORMAT_CHARS];
            var error = NativeSocketAddressPal.FormatAsIpEndPoint(ref chars, socketAddress);
            if (error != SocketError.Success)
                return error;

            if (chars.TryCopyTo(destination))
            {
                destination = destination.Slice(0, chars.Length);
                return SocketError.Success;
            }

            return SocketError.NoBufferSpaceAvailable;
        }

        /// <summary>
        ///     Retrieves the ip from a <see cref="NativeSocketAddress" /> as text.
        /// </summary>
        /// <param name="socketAddress">The <see cref="NativeSocketAddress" /> to read the ip from.</param>
        /// <param name="destination">
        ///     The character span to receive the ip; resized to the actual length on success.
        /// </param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError GetIp(this NativeSocketAddress socketAddress, ref Span<char> destination)
        {
            if (!socketAddress.IsIpv4 && !socketAddress.IsIpv6)
                return SocketError.AddressFamilyNotSupported;

            var result = socketAddress.IsIpv4 ? IpAddressParser.TryFormatIpv4(socketAddress.Ip, ref destination) : IpAddressParser.TryFormatIpv6(socketAddress.Ip, ref destination);
            return result ? SocketError.Success : SocketError.NoBufferSpaceAvailable;
        }

        /// <summary>
        ///     Converts a <see cref="NativeSocketAddress" /> into an <see cref="IPEndPoint" />.
        /// </summary>
        /// <param name="socketAddress">The <see cref="NativeSocketAddress" /> to convert.</param>
        /// <param name="result">
        ///     When this method returns, contains the converted
        ///     <see cref="IPEndPoint" />, or null if the address family is not supported.
        /// </param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when this instance is an Ipv4 or Ipv6 socket address and memory allocation fails while creating the
        ///     <see cref="IPAddress" />.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when this instance is an Ipv4 or Ipv6 socket address and memory allocation fails while creating the
        ///     <see cref="IPEndPoint" />.
        /// </exception>
        [return: MustBeUsed]
        public static SocketError ToIpEndPoint(this NativeSocketAddress socketAddress, out IPEndPoint? result)
        {
            var error = socketAddress.ToIpAddress(out var ipAddress);
            if (error != SocketError.Success)
            {
                result = default;
                return error;
            }

            result = new IPEndPoint(ipAddress!, I32.FromU16Unchecked(socketAddress.Port));
            return SocketError.Success;
        }

        /// <summary>
        ///     Converts a <see cref="NativeSocketAddress" /> into an <see cref="IPAddress" />.
        /// </summary>
        /// <param name="socketAddress">The <see cref="NativeSocketAddress" /> to convert.</param>
        /// <param name="result">
        ///     When this method returns, contains the converted
        ///     <see cref="IPAddress" />, or null if the address family is not supported.
        /// </param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when this instance is an Ipv4 or Ipv6 socket address and memory allocation fails while creating the
        ///     <see cref="IPAddress" />.
        /// </exception>
        [return: MustBeUsed]
        public static SocketError ToIpAddress(this NativeSocketAddress socketAddress, out IPAddress? result)
        {
            if (!socketAddress.IsIpv4 && !socketAddress.IsIpv6)
            {
                result = default;
                return SocketError.AddressFamilyNotSupported;
            }

            result = socketAddress.IsIpv6 ? new IPAddress(socketAddress.Ip, I64.FromU32Unchecked(socketAddress.ScopeId)) : new IPAddress(socketAddress.Ip);
            return SocketError.Success;
        }

        /// <summary>
        ///     Converts a <see cref="NativeSocketAddress" /> into a <see cref="SocketAddress" />.
        /// </summary>
        /// <param name="socketAddress">The <see cref="NativeSocketAddress" /> to convert.</param>
        /// <param name="result">
        ///     When this method returns, contains the converted
        ///     <see cref="SocketAddress" />, or null if the address family is not supported.
        /// </param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown when this instance is an Ipv4 or Ipv6 socket address and memory allocation fails while creating the
        ///     <see cref="SocketAddress" />.
        /// </exception>
        [return: MustBeUsed]
        public static SocketError ToSocketAddress(this NativeSocketAddress socketAddress, out SocketAddress? result)
        {
            if (!socketAddress.IsIpv4 && !socketAddress.IsIpv6)
            {
                result = default;
                return SocketError.AddressFamilyNotSupported;
            }

            result = new SocketAddress(socketAddress.Family);
            SocketAddressPal.CopyToSocketAddressWithoutFamily(result, socketAddress.AsReadOnlySpan(), socketAddress.IsIpv4 ? 8 : 28);
            return SocketError.Success;
        }
    }
}