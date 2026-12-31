using System;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Provides methods for <see cref="NativeSocketAddress" />.
    /// </summary>
    internal static class NativeSocketAddressPal
    {
        /// <summary>
        ///     Size of the stack-allocated character buffer used when formatting a
        ///     socket address as a socket address string. The longest possible output
        ///     (an expanded Ipv6 ip with a scope id and port) is well under this size.
        /// </summary>
        public const int MAX_STACKALLOC_FORMAT_CHARS = 256;

        /// <summary>
        ///     Tries to parse an <see cref="IPEndPoint" /> string into a <see cref="NativeSocketAddress" />.
        /// </summary>
        /// <param name="destination">When this method returns successfully, contains the parsed socket address.</param>
        /// <param name="ipEndPointText">The <see cref="IPEndPoint" /> string to parse.</param>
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
        [return: MustBeUsed]
        public static SocketError TryParseIpEndPoint(ref NativeSocketAddress destination, ReadOnlySpan<char> ipEndPointText)
        {
            if (ipEndPointText.Length < 3)
                return SocketError.InvalidArgument;

            if (I32.FromCharUnchecked(ipEndPointText[0]) == I32.FromCharUnchecked('['))
            {
                var closeBracket = ipEndPointText.IndexOf(']');
                if (closeBracket <= 2 || closeBracket >= ipEndPointText.Length.WrappingSub(2) || I32.FromCharUnchecked(ipEndPointText[closeBracket.WrappingAdd(1)]) != I32.FromCharUnchecked(':') || !ushort.TryParse(ipEndPointText.Slice(closeBracket.WrappingAdd(2)), NumberStyles.None, CultureInfo.InvariantCulture, out var port))
                    return SocketError.InvalidArgument;

                return TryParseIpAddress(ref destination, ipEndPointText.Slice(0, closeBracket.WrappingAdd(1)), port);
            }
            else
            {
                var lastColon = ipEndPointText.LastIndexOf(':');
                if (U32.FromI32Unchecked(lastColon.WrappingSub(1)) >= U32.FromI32Unchecked(ipEndPointText.Length.WrappingSub(2)) || ipEndPointText.Slice(0, lastColon).IndexOf(':') >= 0 || !ushort.TryParse(ipEndPointText.Slice(lastColon.WrappingAdd(1)), NumberStyles.None, CultureInfo.InvariantCulture, out var port))
                    return SocketError.InvalidArgument;

                return TryParseIpAddress(ref destination, ipEndPointText.Slice(0, lastColon), port);
            }
        }

        /// <summary>
        ///     Tries to parse an <see cref="IPAddress" /> string into a
        ///     <see cref="NativeSocketAddress" />, using the specified port.
        /// </summary>
        /// <param name="destination">When this method returns successfully, contains the parsed socket address.</param>
        /// <param name="ipAddressText">The <see cref="IPAddress" /> string to parse.</param>
        /// <param name="port">The port number.</param>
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
        [return: MustBeUsed]
        public static SocketError TryParseIpAddress(ref NativeSocketAddress destination, ReadOnlySpan<char> ipAddressText, ushort port)
        {
            if (ipAddressText.IndexOf(':') >= 0)
            {
                var scopeId = 0U;
                var percent = ipAddressText.IndexOf('%');
                if (percent >= 0)
                {
                    var scopeIdText = ipAddressText.Slice(percent.WrappingAdd(1));
                    if (scopeIdText.Length > 0 && I32.FromCharUnchecked(scopeIdText[^1]) == I32.FromCharUnchecked(']'))
                        scopeIdText = scopeIdText.Slice(0, scopeIdText.Length.WrappingSub(1));

                    if (!InterfaceInfoPal.TryParseScopeId(scopeIdText, out scopeId))
                        return SocketError.InvalidArgument;

                    ipAddressText = ipAddressText.Slice(0, percent);
                    if (ipAddressText.Length > 0 && I32.FromCharUnchecked(ipAddressText[0]) == I32.FromCharUnchecked('['))
                        ipAddressText = ipAddressText.Slice(1);
                }

                return SetFromIpIpv6(ref destination, ipAddressText, port, scopeId);
            }

            return SetFromIpIpv4(ref destination, ipAddressText, port);
        }

        /// <summary>
        ///     Serializes a <see cref="NativeSocketAddress" /> into the specified byte span.
        /// </summary>
        /// <param name="destination">
        ///     The byte span to receive the serialized socket address. On
        ///     success, it is sliced to the number of bytes actually written.
        /// </param>
        /// <param name="source">The <see cref="NativeSocketAddress" /> to serialize.</param>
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
        public static SocketError Serialize([MustNotSelfAlias] ref Span<byte> destination, in NativeSocketAddress source)
        {
            if (!source.IsIpv4 && !source.IsIpv6)
                return SocketError.AddressFamilyNotSupported;

            var buffer = source.AsReadOnlySpan().Slice(0, source.IsIpv4 ? 8 : 28);
            if (!buffer.TryCopyTo(destination))
                return SocketError.NoBufferSpaceAvailable;

            if (source.IsIpv6)
                Unsafe.WriteUnaligned(ref Unsafe.AddByteOffset(ref MemoryMarshal.GetReference(destination), Isize.FromI32Unchecked(24)), WinSock2.HOST_TO_NET_32(source.ScopeId));

            Unsafe.WriteUnaligned(ref MemoryMarshal.GetReference(destination), WinSock2.HOST_TO_NET_16(U16.FromI32Unchecked((int)source.Family)));

            destination = destination.Slice(0, buffer.Length);
            return SocketError.Success;
        }

        /// <summary>
        ///     Deserializes a <see cref="NativeSocketAddress" /> from the specified byte span.
        /// </summary>
        /// <param name="destination">When this method returns successfully, contains the deserialized socket address.</param>
        /// <param name="source">The byte span containing the serialized socket address.</param>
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
        [return: MustBeUsed]
        public static SocketError Deserialize(ref NativeSocketAddress destination, [MustNotSelfAlias] ReadOnlySpan<byte> source)
        {
            if (source.Length < 8)
                return SocketError.NoBufferSpaceAvailable;

            var family = (AddressFamily)WinSock2.NET_TO_HOST_16(Unsafe.ReadUnaligned<ushort>(ref MemoryMarshal.GetReference(source)));

            if (family != AddressFamily.InterNetwork && family != AddressFamily.InterNetworkV6)
                return SocketError.AddressFamilyNotSupported;

            if (family == AddressFamily.InterNetworkV6 && source.Length < 28)
                return SocketError.NoBufferSpaceAvailable;

            if (family == AddressFamily.InterNetwork)
            {
                UnsafeUtilities.Copy(ref Unsafe.As<NativeSocketAddress, byte>(ref destination), ref MemoryMarshal.GetReference(source), Usize.FromI32Unchecked(8));
                UnsafeUtilities.Set(ref Unsafe.AddByteOffset(ref Unsafe.As<NativeSocketAddress, byte>(ref destination), Isize.FromI32Unchecked(8)), U8.FromI32Unchecked(0), Usize.FromI32Unchecked(20));
            }
            else
            {
                UnsafeUtilities.Copy(ref Unsafe.As<NativeSocketAddress, byte>(ref destination), ref MemoryMarshal.GetReference(source), Usize.FromI32Unchecked(28));
                destination.ScopeId = WinSock2.NET_TO_HOST_32(destination.ScopeId);
            }

            destination.Family = family;
            return SocketError.Success;
        }

        /// <summary>
        ///     Formats the <see cref="NativeSocketAddress" /> into the specified character
        ///     buffer, as a debug-friendly representation of the raw socket address bytes.
        /// </summary>
        /// <param name="destination">
        ///     A caller-provided character buffer that receives the formatted output. The buffer is assumed
        ///     to be large enough. On return, this reference is reassigned to the slice of the buffer
        ///     that contains the formatted characters, i.e. it is trimmed to the exact written length.
        /// </param>
        /// <param name="source">A reference to the <see cref="NativeSocketAddress" /> to format.</param>
        public static void FormatDebugView(ref Span<char> destination, in NativeSocketAddress source)
        {
            var family = source.Family.ToString().AsSpan();

            family.CopyTo(destination);
            var length = family.Length;

            destination[length] = ':';
            length = length.WrappingAdd(1);

            source.Size.TryFormat(destination.Slice(length), out var charsWritten, default, CultureInfo.InvariantCulture);

            length = length.WrappingAdd(charsWritten);

            destination[length] = ':';
            length = length.WrappingAdd(1);
            destination[length] = '{';
            length = length.WrappingAdd(1);

            var buffer = source.AsReadOnlySpan().Slice(0, source.Size);
            for (var i = 2; i < buffer.Length; i = i.WrappingAdd(1))
            {
                if (i > 2)
                {
                    destination[length] = ',';
                    length = length.WrappingAdd(1);
                }

                buffer[i].TryFormat(destination.Slice(length), out charsWritten, default, CultureInfo.InvariantCulture);

                length = length.WrappingAdd(charsWritten);
            }

            destination[length] = '}';
            length = length.WrappingAdd(1);

            destination = destination.Slice(0, length);
        }

        /// <summary>
        ///     Formats the <see cref="NativeSocketAddress" /> into the specified
        ///     character buffer, as an <see cref="IPEndPoint" /> string.
        /// </summary>
        /// <param name="destination">
        ///     The buffer must be large enough to hold the formatted string. On success, it is sliced to the
        ///     number of characters written.
        /// </param>
        /// <param name="source">A reference to the <see cref="NativeSocketAddress" /> to format.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        [return: MustBeUsed]
        public static SocketError FormatAsIpEndPoint(ref Span<char> destination, in NativeSocketAddress source)
        {
            var length = 0;

            if (source.IsIpv6)
            {
                destination[length] = '[';
                length = length.WrappingAdd(1);
            }

            var ip = destination.Slice(length);
            var error = source.GetIp(ref ip);
            if (error != SocketError.Success)
                return error;

            length = length.WrappingAdd(ip.Length);

            int charsWritten;

            if (source.IsIpv6)
            {
                if (source.ScopeId != 0U)
                {
                    destination[length] = '%';
                    length = length.WrappingAdd(1);
                    source.ScopeId.TryFormat(destination.Slice(length), out charsWritten, default, CultureInfo.InvariantCulture);
                    length = length.WrappingAdd(charsWritten);
                }

                destination[length] = ']';
                length = length.WrappingAdd(1);
            }

            destination[length] = ':';
            length = length.WrappingAdd(1);
            source.Port.TryFormat(destination.Slice(length), out charsWritten, default, CultureInfo.InvariantCulture);
            length = length.WrappingAdd(charsWritten);

            destination = destination.Slice(0, length);
            return SocketError.Success;
        }

        /// <summary>
        ///     Populates a <see cref="NativeSocketAddress" /> from the specified <see cref="IPEndPoint" />.
        /// </summary>
        /// <param name="destination">The destination <see cref="NativeSocketAddress" /> to fill.</param>
        /// <param name="ipEndPoint">The <see cref="IPEndPoint" /> containing the ip and port.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="NullReferenceException">Thrown if <paramref name="ipEndPoint" /> is null.</exception>
        [return: MustBeUsed]
        public static SocketError SetFromIpEndPoint(ref NativeSocketAddress destination, IPEndPoint ipEndPoint) => SetFromIpAddress(ref destination, ipEndPoint.Address, U16.FromI32Unchecked(ipEndPoint.Port));

        /// <summary>
        ///     Populates a <see cref="NativeSocketAddress" /> from the specified <see cref="IPAddress" /> and port.
        /// </summary>
        /// <param name="destination">The destination <see cref="NativeSocketAddress" /> to fill.</param>
        /// <param name="ipAddress">The <see cref="IPAddress" /> to copy from.</param>
        /// <param name="port">The port number.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="NullReferenceException">Thrown if <paramref name="ipAddress" /> is null.</exception>
        [return: MustBeUsed]
        public static SocketError SetFromIpAddress(ref NativeSocketAddress destination, IPAddress ipAddress, ushort port)
        {
            if (ipAddress.AddressFamily == AddressFamily.InterNetwork || ipAddress.AddressFamily == AddressFamily.InterNetworkV6)
            {
                destination = default;
                destination.Family = ipAddress.AddressFamily;
                destination.Port = port;
                ipAddress.TryWriteBytes(destination.Ip, out _);

                if (ipAddress.AddressFamily == AddressFamily.InterNetworkV6)
                    destination.ScopeId = U32.FromI64Unchecked(ipAddress.ScopeId);

                return SocketError.Success;
            }

            return SocketError.AddressFamilyNotSupported;
        }

        /// <summary>
        ///     Populates a <see cref="NativeSocketAddress" /> from the specified <see cref="SocketAddress" />.
        /// </summary>
        /// <param name="destination">The destination <see cref="NativeSocketAddress" /> to fill.</param>
        /// <param name="socketAddress">The source <see cref="SocketAddress" /> to copy from.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="NullReferenceException">Thrown if <paramref name="socketAddress" /> is null.</exception>
        [return: MustBeUsed]
        public static SocketError SetFromSocketAddress(ref NativeSocketAddress destination, SocketAddress socketAddress)
        {
            if (socketAddress.Family == AddressFamily.InterNetwork || socketAddress.Family == AddressFamily.InterNetworkV6)
            {
                if ((socketAddress.Family == AddressFamily.InterNetwork && socketAddress.Size >= 16) || (socketAddress.Family == AddressFamily.InterNetworkV6 && socketAddress.Size >= 28))
                {
                    destination.Family = socketAddress.Family;

                    if (socketAddress.Family == AddressFamily.InterNetwork)
                    {
                        SocketAddressPal.CopyToBytesWithoutFamily(destination.AsSpan(), socketAddress, 8);
                        UnsafeUtilities.Set(ref Unsafe.AddByteOffset(ref Unsafe.As<NativeSocketAddress, byte>(ref destination), Isize.FromI32Unchecked(8)), U8.FromI32Unchecked(0), Usize.FromI32Unchecked(20));
                    }
                    else
                    {
                        SocketAddressPal.CopyToBytesWithoutFamily(destination.AsSpan(), socketAddress, 28);
                    }

                    return SocketError.Success;
                }

                return SocketError.NoBufferSpaceAvailable;
            }

            return SocketError.AddressFamilyNotSupported;
        }

        /// <summary>
        ///     Sets the specified Ipv4 ip and port on a <see cref="NativeSocketAddress" />.
        /// </summary>
        /// <param name="destination">The destination <see cref="NativeSocketAddress" /> to fill.</param>
        /// <param name="ip">The ip as a span of characters.</param>
        /// <param name="port">The port number.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        [return: MustBeUsed]
        public static SocketError SetFromIpIpv4(ref NativeSocketAddress destination, ReadOnlySpan<char> ip, ushort port)
        {
            Unsafe.SkipInit(out sockaddr_in4 __socketAddress_native);
            if (!IpAddressParser.TryParseIpv4(ip, MemoryMarshalHelpers.AsBytes(ref __socketAddress_native).Slice(4, 4)))
                return SocketError.InvalidArgument;

            SetFromSocketAddressIpv4(ref destination, ref __socketAddress_native, port);
            return SocketError.Success;
        }

        /// <summary>
        ///     Sets the specified Ipv6 ip, port, and scope id on a <see cref="NativeSocketAddress" />.
        /// </summary>
        /// <param name="destination">The destination <see cref="NativeSocketAddress" /> to fill.</param>
        /// <param name="ip">The Ipv6 ip as text, without a scope id.</param>
        /// <param name="port">The port number.</param>
        /// <param name="scopeId">The Ipv6 scope id.</param>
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
        public static SocketError SetFromIpIpv6(ref NativeSocketAddress destination, ReadOnlySpan<char> ip, ushort port, uint scopeId)
        {
            if (ip.Length >= 2 && I32.FromCharUnchecked(ip[0]) == I32.FromCharUnchecked('[') && I32.FromCharUnchecked(ip[^1]) == I32.FromCharUnchecked(']'))
                ip = ip.Slice(1, ip.Length.WrappingSub(2));

            Unsafe.SkipInit(out sockaddr_in6 __socketAddress_native);
            if (!IpAddressParser.TryParseIpv6(ip, MemoryMarshalHelpers.AsBytes(ref __socketAddress_native).Slice(8, 16)))
                return SocketError.InvalidArgument;

            SetFromSocketAddressIpv6(ref destination, ref __socketAddress_native, port, scopeId);
            return SocketError.Success;
        }

        /// <summary>
        ///     Copies an Ipv4 socket address into a <see cref="NativeSocketAddress" />,
        ///     converting the port to network byte order and zeroing the padding.
        /// </summary>
        /// <param name="destination">The destination <see cref="NativeSocketAddress" /> to fill.</param>
        /// <param name="__socketAddress_native">The source Ipv4 socket address.</param>
        /// <param name="port">The port number in host byte order.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void SetFromSocketAddressIpv4(ref NativeSocketAddress destination, [MustNotSelfAlias] ref sockaddr_in4 __socketAddress_native, ushort port)
        {
            __socketAddress_native.sin4_family = SocketPal.ADDRESS_FAMILY_INTER_NETWORK_V4;
            __socketAddress_native.sin4_port = WinSock2.HOST_TO_NET_16(port);
            UnsafeUtilities.Copy(ref Unsafe.As<NativeSocketAddress, byte>(ref destination), ref Unsafe.As<sockaddr_in4, byte>(ref __socketAddress_native), Usize.FromI32Unchecked(8));
            UnsafeUtilities.Set(ref Unsafe.AddByteOffset(ref Unsafe.As<NativeSocketAddress, byte>(ref destination), Isize.FromI32Unchecked(8)), U8.FromI32Unchecked(0), Usize.FromI32Unchecked(20));
        }

        /// <summary>
        ///     Copies an Ipv6 socket address into a <see cref="NativeSocketAddress" />,
        ///     converting the port to network byte order and setting the flow info and scope id.
        /// </summary>
        /// <param name="destination">The destination <see cref="NativeSocketAddress" /> to fill.</param>
        /// <param name="__socketAddress_native">The source Ipv6 socket address.</param>
        /// <param name="port">The port number in host byte order.</param>
        /// <param name="scopeId">The Ipv6 scope id.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void SetFromSocketAddressIpv6(ref NativeSocketAddress destination, [MustNotSelfAlias] ref sockaddr_in6 __socketAddress_native, ushort port, uint scopeId)
        {
            __socketAddress_native.sin6_family = SocketPal.ADDRESS_FAMILY_INTER_NETWORK_V6;
            __socketAddress_native.sin6_port = WinSock2.HOST_TO_NET_16(port);
            __socketAddress_native.sin6_flowinfo = 0U;
            __socketAddress_native.sin6_scope_id = scopeId;
            UnsafeUtilities.Copy(ref Unsafe.As<NativeSocketAddress, byte>(ref destination), ref Unsafe.As<sockaddr_in6, byte>(ref __socketAddress_native), Usize.FromI32Unchecked(28));
        }
    }
}