using System;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Represents a native socket address structure that can
    ///     hold either an <c>Ipv4</c> or <c>Ipv6</c> socket address.
    /// </summary>
    /// <remarks>
    ///     <list type="bullet">
    ///         <item>
    ///             <description>
    ///                 The structure has a fixed size of 28 bytes, which is sufficient for
    ///                 both <c>Ipv4</c> (16 bytes) and <c>Ipv6</c> (28 bytes) socket addresses.
    ///             </description>
    ///         </item>
    ///         <item>
    ///             <description>
    ///                 It is layout-explicit to allow direct interpretation as a byte
    ///                 buffer or as a properly aligned structure for native calls.
    ///             </description>
    ///         </item>
    ///         <item>
    ///             <description>
    ///                 This type is used for low-level socket operations
    ///                 that require raw address handling without allocation.
    ///             </description>
    ///         </item>
    ///     </list>
    /// </remarks>
    [StructLayout(LayoutKind.Explicit, Size = 28)]
    public unsafe struct NativeSocketAddress : IEquatable<NativeSocketAddress>, IComparable<NativeSocketAddress>
    {
        /// <summary>
        ///     The raw buffer containing the socket address bytes.
        /// </summary>
        [FieldOffset(0)]
        private fixed byte _buffer[28];

        /// <summary>
        ///     The address family.
        /// </summary>
        [FieldOffset(0)]
        private ushort _ss_family;

        /// <summary>
        ///     The port number in network byte order.
        /// </summary>
        [FieldOffset(2)]
        private ushort _ss_port;

        /// <summary>
        ///     Represents a native Ipv4 socket address structure (<c>sockaddr_in</c>).
        /// </summary>
        [FieldOffset(0)]
        private sockaddr_in4 _sin4;

        /// <summary>
        ///     Represents a native Ipv6 socket address structure (<c>sockaddr_in6</c>).
        /// </summary>
        [FieldOffset(0)]
        private sockaddr_in6 _sin6;

        /// <summary>
        ///     Gets whether the socket address is an Ipv4 socket address.
        /// </summary>
        public readonly bool IsIpv4 => I32.FromU16Unchecked(_ss_family) == I32.FromU16Unchecked(SocketPal.ADDRESS_FAMILY_INTER_NETWORK_V4);

        /// <summary>
        ///     Gets whether the socket address is an Ipv6 socket address.
        /// </summary>
        public readonly bool IsIpv6 => I32.FromU16Unchecked(_ss_family) == I32.FromU16Unchecked(SocketPal.ADDRESS_FAMILY_INTER_NETWORK_V6);

        /// <summary>
        ///     Gets whether the socket address contains an Ipv4-mapped Ipv6 ip.
        /// </summary>
        /// <value>
        ///     <see langword="true" /> if the socket address contains an
        ///     Ipv4-mapped Ipv6 ip; otherwise, <see langword="false" />.
        /// </value>
        public readonly bool IsIpv4MappedToIpv6 => IsIpv6 && WinSock2.IsIpv4MappedToIpv6(ref Unsafe.AddByteOffset(ref Unsafe.As<NativeSocketAddress, byte>(ref Unsafe.AsRef(in this)), Isize.FromI32Unchecked(8)));

        /// <summary>
        ///     Gets or sets the address family of the socket address.
        /// </summary>
        public AddressFamily Family
        {
            readonly get => SocketPal.FromNativeAddressFamily(_ss_family);
            set => _ss_family = SocketPal.ToNativeAddressFamily(value);
        }

        /// <summary>
        ///     Gets the ip of the socket address as bytes in network byte order.
        /// </summary>
        public Span<byte> Ip => IsIpv6 ? AsSpan().Slice(8, 16) : IsIpv4 ? AsSpan().Slice(4, 4) : default;

        /// <summary>
        ///     Gets or sets the port number of the socket address.
        /// </summary>
        /// <value>An unsigned integer value indicating the port number of the socket address.</value>
        public ushort Port
        {
            readonly get => WinSock2.NET_TO_HOST_16(_ss_port);
            set => _ss_port = WinSock2.HOST_TO_NET_16(value);
        }

        /// <summary>
        ///     Gets or sets the Ipv6 socket address scope id.
        /// </summary>
        /// <value>An unsigned integer that specifies the scope id of the socket address.</value>
        public uint ScopeId
        {
            readonly get => _sin6.sin6_scope_id;
            set => _sin6.sin6_scope_id = value;
        }

        /// <summary>
        ///     Gets the size of the socket address in bytes.
        /// </summary>
        /// <value>The size of the socket address in bytes, or 0 if the address family is not supported.</value>
        public readonly int Size => IsIpv6 ? 28 : IsIpv4 ? 16 : 0;

        /// <summary>
        ///     Gets or sets the specified index element in the underlying buffer.
        /// </summary>
        /// <param name="index">The array index element of the desired information.</param>
        /// <value>The value of the specified index element in the underlying buffer.</value>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="index" /> is negative.</exception>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     Thrown when <paramref name="index" /> is greater than or equal to
        ///     <see cref="Size" />.
        /// </exception>
        public byte this[int index]
        {
            readonly get
            {
                ThrowHelpers.ThrowIfGreaterThanOrEqual(U32.FromI32Unchecked(index), U32.FromI32Unchecked(Size), ExceptionArgument.index);
                return Unsafe.AddByteOffset(ref Unsafe.As<NativeSocketAddress, byte>(ref Unsafe.AsRef(in this)), Isize.FromI32Unchecked(index));
            }
            set
            {
                ThrowHelpers.ThrowIfGreaterThanOrEqual(U32.FromI32Unchecked(index), U32.FromI32Unchecked(Size), ExceptionArgument.index);
                Unsafe.AddByteOffset(ref Unsafe.As<NativeSocketAddress, byte>(ref Unsafe.AsRef(in this)), Isize.FromI32Unchecked(index)) = value;
            }
        }

        /// <summary>
        ///     Gets the underlying memory that can be passed to native OS calls.
        /// </summary>
        public Span<byte> Buffer => AsSpan().Slice(0, Size);

        /// <summary>
        ///     Returns a debug-friendly representation of the raw socket address bytes.
        /// </summary>
        public readonly string DebugView => GetDebugView();

        /// <summary>
        ///     Returns a debug-friendly representation of the raw socket address bytes.
        /// </summary>
        /// <returns>A debug-friendly representation of the raw socket address bytes.</returns>
        [SkipLocalsInit]
        private readonly string GetDebugView()
        {
            Span<char> chars = stackalloc char[NativeSocketAddressPal.MAX_STACKALLOC_FORMAT_CHARS];
            NativeSocketAddressPal.FormatDebugView(ref chars, this);
            return chars.ToString();
        }

        /// <summary>
        ///     Returns a span that represents the raw (28 bytes) buffer of the socket address.
        /// </summary>
        /// <returns>A span of bytes.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Span<byte> AsSpan() => MemoryMarshal.CreateSpan(ref Unsafe.As<NativeSocketAddress, byte>(ref Unsafe.AsRef(in this)), 28);

        /// <summary>
        ///     Returns a read-only span that represents the raw (28 bytes) buffer of the socket address.
        /// </summary>
        /// <returns>A read-only span of bytes.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly ReadOnlySpan<byte> AsReadOnlySpan() => MemoryMarshal.CreateReadOnlySpan(ref Unsafe.As<NativeSocketAddress, byte>(ref Unsafe.AsRef(in this)), 28);

        /// <summary>
        ///     Indicates whether the current object is equal to another object.
        /// </summary>
        /// <param name="other">The value to compare with this instance.</param>
        /// <returns>
        ///     <see langword="true" /> if this instance is equal to
        ///     the other object; otherwise, <see langword="false" />.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly bool Equals(NativeSocketAddress other) => NativeBitwise.Equals(ref Unsafe.AsRef(in this), ref other);

        /// <summary>
        ///     Compares the current instance with another object of the same type and
        ///     returns an integer that indicates whether the current instance precedes,
        ///     follows, or occurs in the same position in the sort order as the other object.
        /// </summary>
        /// <param name="other">An object to compare with this instance.</param>
        /// <returns>
        ///     A value that indicates the relative order of the objects
        ///     being compared. The return value has these meanings:
        ///     <list type="table">
        ///         <listheader>
        ///             <term> Value</term><description> Meaning</description>
        ///         </listheader>
        ///         <item>
        ///             <term> Less than zero</term>
        ///             <description> This instance precedes <paramref name="other" /> in the sort order.</description>
        ///         </item>
        ///         <item>
        ///             <term> Zero</term>
        ///             <description>
        ///                 This instance occurs in the same position in the sort order as <paramref name="other" />.
        ///             </description>
        ///         </item>
        ///         <item>
        ///             <term> Greater than zero</term>
        ///             <description> This instance follows <paramref name="other" /> in the sort order.</description>
        ///         </item>
        ///     </list>
        /// </returns>
        public readonly int CompareTo(NativeSocketAddress other) => NativeBitwise.Compare(ref Unsafe.AsRef(in this), ref other);

        /// <summary>
        ///     Indicates whether the current object is equal to another object.
        /// </summary>
        /// <param name="obj">The object to compare with this instance.</param>
        /// <returns>
        ///     <see langword="true" /> if this instance is equal to
        ///     the other object; otherwise, <see langword="false" />.
        /// </returns>
        public readonly override bool Equals(object? obj) => obj is NativeSocketAddress other && other.Equals(this);

        /// <summary>
        ///     Returns the hash code for this instance.
        /// </summary>
        /// <returns>The hash code for this instance.</returns>
        public readonly override int GetHashCode() => NativeHashCode.GetHashCode(this);

        /// <summary>
        ///     Indicates whether the current object is equal to another object.
        /// </summary>
        /// <param name="left">The first value to compare.</param>
        /// <param name="right">The second value to compare.</param>
        /// <returns>
        ///     <see langword="true" /> if this instance is equal to
        ///     the other object; otherwise, <see langword="false" />.
        /// </returns>
        public static bool operator ==(NativeSocketAddress left, NativeSocketAddress right) => left.Equals(right);

        /// <summary>
        ///     Indicates whether the current object is not equal to another object.
        /// </summary>
        /// <param name="left">The first value to compare.</param>
        /// <param name="right">The second value to compare.</param>
        /// <returns>
        ///     <see langword="true" /> if this instance is not equal to
        ///     the other object; otherwise, <see langword="false" />.
        /// </returns>
        public static bool operator !=(NativeSocketAddress left, NativeSocketAddress right) => !left.Equals(right);

        /// <summary>
        ///     Returns the string representation of this instance in <see cref="IPEndPoint" /> format, or
        ///     the socket error as text if formatting fails.
        /// </summary>
        /// <returns>
        ///     The formatted socket address on success; otherwise the textual representation of the
        ///     <see cref="SocketError" />.
        /// </returns>
        [SkipLocalsInit]
        public readonly override string ToString()
        {
            Span<char> chars = stackalloc char[NativeSocketAddressPal.MAX_STACKALLOC_FORMAT_CHARS];
            var error = NativeSocketAddressPal.FormatAsIpEndPoint(ref chars, this);
            return error == SocketError.Success ? chars.ToString() : error.ToString();
        }

        /// <summary>
        ///     Deserializes a <see cref="NativeSocketAddress" /> from the specified byte span.
        /// </summary>
        /// <param name="bytes">The byte span containing the serialized socket address.</param>
        /// <param name="result">
        ///     When this method returns successfully, contains the deserialized
        ///     <see cref="NativeSocketAddress" />.
        /// </param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     <list type="bullet">
        ///         <item>
        ///             <description>An Ipv4 socket address requires <c>8</c> bytes.</description>
        ///         </item>
        ///         <item>
        ///             <description>An Ipv6 socket address requires <c>28</c> bytes.</description>
        ///         </item>
        ///     </list>
        ///     The first two bytes contain the managed <see cref="AddressFamily" /> value in network byte order.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        [return: MustBeUsed]
        public static SocketError Deserialize([MustNotSelfAlias] ReadOnlySpan<byte> bytes, out NativeSocketAddress result)
        {
            Unsafe.SkipInit(out result);
            return NativeSocketAddressPal.Deserialize(ref result, bytes);
        }

        /// <summary>
        ///     Tries to parse an <see cref="IPEndPoint" /> string into a <see cref="NativeSocketAddress" />.
        /// </summary>
        /// <param name="ipEndPointText">The <see cref="IPEndPoint" /> string to parse.</param>
        /// <param name="result">When this method returns successfully, contains the parsed <see cref="NativeSocketAddress" />.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="OverflowException">
        ///     Thrown on Unix when the UTF-8 byte count of the interface name is <see cref="int.MaxValue" />
        ///     and the terminating byte cannot be included and the Ipv6 scope id after <c>%</c> is non-empty
        ///     and cannot be parsed as a <see cref="uint" /> value.
        /// </exception>
        /// <exception cref="OverflowException">
        ///     Thrown on Unix when the required interface-name allocation size exceeds the maximum native-sized signed
        ///     integer on a 32-bit process in the .NET Standard 2.1 or .NET 5 builds and the Ipv6 scope id after
        ///     <c>%</c> is non-empty and cannot be parsed as a <see cref="uint" /> value.
        /// </exception>
        /// <exception cref="ArgumentException">
        ///     Thrown on Unix when the UTF-8 byte count of the interface name exceeds <see cref="int.MaxValue" />
        ///     and the Ipv6 scope id after <c>%</c> is non-empty and cannot be parsed as a <see cref="uint" /> value.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown on Unix when the Ipv6 scope id after <c>%</c> is non-empty and cannot be parsed as a
        ///     <see cref="uint" /> value, its UTF-8 byte count is at least 512, the count including the terminating byte
        ///     fits in an <see cref="int" />, and memory allocation fails.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown on Windows when the Ipv6 scope id after <c>%</c> is non-empty and cannot be parsed as a
        ///     <see cref="uint" /> value, its length is at least 256 UTF-16 code units, and memory allocation fails.
        /// </exception>
        /// <exception cref="OverflowException">
        ///     Thrown on Windows when the required interface-name allocation size exceeds the maximum native-sized
        ///     signed integer on a 32-bit process in the .NET Standard 2.1 or .NET 5 builds and the Ipv6 scope id after
        ///     <c>%</c> is non-empty and cannot be parsed as a <see cref="uint" /> value.
        /// </exception>
        /// <remarks>
        ///     <list type="bullet">
        ///         <item>
        ///             <para>
        ///                 The format is <c>&lt;ip&gt;:&lt;port&gt;</c>. A port is always required after the ip.
        ///             </para>
        ///         </item>
        ///         <item>
        ///             <para>
        ///                 An Ipv4 socket address can use dotted-decimal text, for example <c>127.0.0.1:12345</c>.
        ///             </para>
        ///         </item>
        ///         <item>
        ///             <para>
        ///                 For Ipv6, the ip must be enclosed in brackets and followed
        ///                 by <c>:port</c> (e.g. <c>[::1]:12345</c>). <br /> An
        ///                 unbracketed Ipv6 ip such as <c>::1:12345</c> is rejected.
        ///             </para>
        ///         </item>
        ///         <item>
        ///             <para>
        ///                 Supports Ipv6 scope id parsing: the text after <c>%</c> may be either
        ///                 a numeric value or an interface name (e.g. <c>[::1%eth0]:12345</c>).
        ///                 <br /> An empty scope id after <c>%</c> is not accepted.
        ///             </para>
        ///         </item>
        ///         <item>
        ///             <para>
        ///                 Returns <see cref="SocketError.InvalidArgument" /> if the scope id is neither a
        ///                 valid number nor a resolvable interface name.
        ///             </para>
        ///         </item>
        ///     </list>
        /// </remarks>
        [SkipLocalsInit]
        [return: MustBeUsed]
        public static SocketError TryParse(ReadOnlySpan<char> ipEndPointText, out NativeSocketAddress result)
        {
            Unsafe.SkipInit(out result);
            return NativeSocketAddressPal.TryParseIpEndPoint(ref result, ipEndPointText);
        }

        /// <summary>
        ///     Tries to parse an <see cref="IPAddress" /> string into a
        ///     <see cref="NativeSocketAddress" />, using the specified port.
        /// </summary>
        /// <param name="ipAddressText">The <see cref="IPAddress" /> string to parse.</param>
        /// <param name="port">The port number.</param>
        /// <param name="result">When this method returns successfully, contains the parsed <see cref="NativeSocketAddress" />.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="OverflowException">
        ///     Thrown on Unix when the UTF-8 byte count of the interface name is <see cref="int.MaxValue" />
        ///     and the terminating byte cannot be included and the Ipv6 scope id after <c>%</c> is non-empty
        ///     and cannot be parsed as a <see cref="uint" /> value.
        /// </exception>
        /// <exception cref="OverflowException">
        ///     Thrown on Unix when the required interface-name allocation size exceeds the maximum native-sized signed
        ///     integer on a 32-bit process in the .NET Standard 2.1 or .NET 5 builds and the Ipv6 scope id after
        ///     <c>%</c> is non-empty and cannot be parsed as a <see cref="uint" /> value.
        /// </exception>
        /// <exception cref="ArgumentException">
        ///     Thrown on Unix when the UTF-8 byte count of the interface name exceeds <see cref="int.MaxValue" />
        ///     and the Ipv6 scope id after <c>%</c> is non-empty and cannot be parsed as a <see cref="uint" /> value.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown on Unix when the Ipv6 scope id after <c>%</c> is non-empty and cannot be parsed as a
        ///     <see cref="uint" /> value, its UTF-8 byte count is at least 512, the count including the terminating byte
        ///     fits in an <see cref="int" />, and memory allocation fails.
        /// </exception>
        /// <exception cref="OutOfMemoryException">
        ///     Thrown on Windows when the Ipv6 scope id after <c>%</c> is non-empty and cannot be parsed as a
        ///     <see cref="uint" /> value, its length is at least 256 UTF-16 code units, and memory allocation fails.
        /// </exception>
        /// <exception cref="OverflowException">
        ///     Thrown on Windows when the required interface-name allocation size exceeds the maximum native-sized
        ///     signed integer on a 32-bit process in the .NET Standard 2.1 or .NET 5 builds and the Ipv6 scope id after
        ///     <c>%</c> is non-empty and cannot be parsed as a <see cref="uint" /> value.
        /// </exception>
        /// <remarks>
        ///     <list type="bullet">
        ///         <item>
        ///             <para>
        ///                 For Ipv6, brackets around the ip are optional (e.g. <c>::1</c> or <c>[::1]</c>).
        ///             </para>
        ///         </item>
        ///         <item>
        ///             <para>
        ///                 Supports Ipv6 scope id parsing: the text after <c>%</c> may be either
        ///                 a numeric value or an interface name (e.g. <c>[::1%eth0]</c>).
        ///                 <br /> An empty scope id after <c>%</c> is not accepted.
        ///             </para>
        ///         </item>
        ///         <item>
        ///             <para>
        ///                 Returns <see cref="SocketError.InvalidArgument" /> if the scope id is neither a
        ///                 valid number nor a resolvable interface name.
        ///             </para>
        ///         </item>
        ///     </list>
        /// </remarks>
        [SkipLocalsInit]
        [return: MustBeUsed]
        public static SocketError TryParseIpAddress(ReadOnlySpan<char> ipAddressText, ushort port, out NativeSocketAddress result)
        {
            Unsafe.SkipInit(out result);
            return NativeSocketAddressPal.TryParseIpAddress(ref result, ipAddressText, port);
        }

        /// <summary>
        ///     Populates a <see cref="NativeSocketAddress" /> from the specified <see cref="IPEndPoint" />.
        /// </summary>
        /// <param name="ipEndPoint">The <see cref="IPEndPoint" /> to copy from.</param>
        /// <param name="result">
        ///     When this method returns successfully, contains the populated <see cref="NativeSocketAddress" />.
        /// </param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="NullReferenceException">Thrown if <paramref name="ipEndPoint" /> is null.</exception>
        [SkipLocalsInit]
        [return: MustBeUsed]
        public static SocketError FromIpEndPoint(IPEndPoint ipEndPoint, out NativeSocketAddress result)
        {
            Unsafe.SkipInit(out result);
            return NativeSocketAddressPal.SetFromIpEndPoint(ref result, ipEndPoint);
        }

        /// <summary>
        ///     Populates a <see cref="NativeSocketAddress" /> from the specified <see cref="IPAddress" /> and port.
        /// </summary>
        /// <param name="ipAddress">The <see cref="IPAddress" /> to copy from.</param>
        /// <param name="port">The port number.</param>
        /// <param name="result">
        ///     When this method returns successfully, contains the populated <see cref="NativeSocketAddress" />.
        /// </param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="NullReferenceException">Thrown if <paramref name="ipAddress" /> is null.</exception>
        [SkipLocalsInit]
        [return: MustBeUsed]
        public static SocketError FromIpAddress(IPAddress ipAddress, ushort port, out NativeSocketAddress result)
        {
            Unsafe.SkipInit(out result);
            return NativeSocketAddressPal.SetFromIpAddress(ref result, ipAddress, port);
        }

        /// <summary>
        ///     Populates a <see cref="NativeSocketAddress" /> from the specified <see cref="SocketAddress" />.
        /// </summary>
        /// <param name="socketAddress">The <see cref="SocketAddress" /> to copy from.</param>
        /// <param name="result">
        ///     When this method returns successfully, contains the populated <see cref="NativeSocketAddress" />.
        /// </param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="NullReferenceException">Thrown if <paramref name="socketAddress" /> is null.</exception>
        [SkipLocalsInit]
        [return: MustBeUsed]
        public static SocketError FromSocketAddress(SocketAddress socketAddress, out NativeSocketAddress result)
        {
            Unsafe.SkipInit(out result);
            return NativeSocketAddressPal.SetFromSocketAddress(ref result, socketAddress);
        }

        /// <summary>
        ///     Populates a <see cref="NativeSocketAddress" /> from the specified Ipv4 ip and port.
        /// </summary>
        /// <param name="ip">The ip as a span of characters.</param>
        /// <param name="port">The port number.</param>
        /// <param name="result">
        ///     When this method returns successfully, contains the populated <see cref="NativeSocketAddress" />.
        /// </param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        [return: MustBeUsed]
        public static SocketError FromIpIpv4(ReadOnlySpan<char> ip, ushort port, out NativeSocketAddress result)
        {
            Unsafe.SkipInit(out result);
            return NativeSocketAddressPal.SetFromIpIpv4(ref result, ip, port);
        }

        /// <summary>
        ///     Populates a <see cref="NativeSocketAddress" /> from the specified Ipv6 ip, port, and scope id.
        /// </summary>
        /// <param name="ip">The Ipv6 ip as text, without a scope id.</param>
        /// <param name="port">The port number.</param>
        /// <param name="scopeId">The Ipv6 scope id.</param>
        /// <param name="result">
        ///     When this method returns successfully, contains the populated <see cref="NativeSocketAddress" />.
        /// </param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     <list type="bullet">
        ///         <item>
        ///             <para>
        ///                 For Ipv6, brackets around the ip are optional (e.g. <c>::1</c> or <c>[::1]</c>).
        ///             </para>
        ///         </item>
        ///         <item>
        ///             <para>
        ///                 Accepts Ipv6 text with an embedded Ipv4 ip, but not a standalone Ipv4 ip.
        ///             </para>
        ///         </item>
        ///     </list>
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        [return: MustBeUsed]
        public static SocketError FromIpIpv6(ReadOnlySpan<char> ip, ushort port, uint scopeId, out NativeSocketAddress result)
        {
            Unsafe.SkipInit(out result);
            return NativeSocketAddressPal.SetFromIpIpv6(ref result, ip, port, scopeId);
        }
    }
}