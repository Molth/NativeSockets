using System;
using System.Runtime.CompilerServices;

#if NET7_0_OR_GREATER
using System.Numerics;
#endif

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Ipv4/Ipv6 ip parsing and formatting.
    /// </summary>
    /// <remarks>https://github.com/dotnet/runtime/blob/main/src/libraries/System.Net.Primitives/src/System/Net/IPAddressParser.cs</remarks>
    internal static class IpAddressParser
    {
        /// <summary>
        ///     Parses an Ipv4 ip string into 4 bytes in network byte order.
        /// </summary>
        /// <param name="ipv4AddrText">
        ///     The ip text to parse. Must contain only the ip, with no trailing whitespace or port.
        /// </param>
        /// <param name="destination">
        ///     On success, receives the 4 ip bytes in network byte order. Must be at least 4 bytes long.
        /// </param>
        /// <typeparam name="TChar">
        ///     The character type: <see cref="char" /> for UTF-16 code units or <see cref="byte" /> for ASCII bytes.
        /// </typeparam>
        /// <returns>
        ///     <see langword="true" /> if parsing succeeded; otherwise <see langword="false" />.
        /// </returns>
        /// <remarks>
        ///     Accepts the canonical dotted-quad form (e.g. <c>192.168.1.1</c>) as
        ///     well as the non-canonical forms historically accepted by inet_aton:
        ///     <list type="bullet">
        ///         <item>
        ///             <description>
        ///                 When there are fewer than four dot-separated fields, the last field
        ///                 supplies the remaining bytes (e.g. <c>127.1</c> → 127.0.0.1, <c>1.2.3</c> → 1.2.0.3).
        ///             </description>
        ///         </item>
        ///         <item>
        ///             <description>Hexadecimal fields prefixed with <c>0x</c> (e.g. <c>0x7f000001</c>).</description>
        ///         </item>
        ///         <item>
        ///             <description>Octal fields prefixed with a leading zero (e.g. <c>0177.0.0.1</c>).</description>
        ///         </item>
        ///     </list>
        /// </remarks>
        [SkipLocalsInit]
        public static bool TryParseIpv4<TChar>(ReadOnlySpan<TChar> ipv4AddrText, Span<byte> destination) where TChar : unmanaged
#if NET7_0_OR_GREATER
            , IBinaryInteger<TChar>
#endif
        {
            if (typeof(TChar) != typeof(char) && typeof(TChar) != typeof(byte))
                return false;

            if (destination.Length < 4)
                return false;

            var ipv4Addr = ParseIpv4NonCanonical(ipv4AddrText, out var end);
            if (ipv4Addr == I64.FromI32Unchecked(-1) || end != ipv4AddrText.Length)
                return false;

            BinaryPrimitivesHelpers.WriteU32Be(destination, U32.FromI64Unchecked(ipv4Addr));
            return true;
        }

        /// <summary>
        ///     Parses an Ipv6 ip string into 16 bytes in network byte order.
        /// </summary>
        /// <param name="ipv6AddrText">
        ///     The ip text to parse. Must contain only the ip, with no surrounding brackets, no scope id, and no port.
        /// </param>
        /// <param name="destination">
        ///     On success, receives the 16 ip bytes in
        ///     network byte order. Must be at least 16 bytes long.
        /// </param>
        /// <typeparam name="TChar">
        ///     The character type: <see cref="char" /> for UTF-16 code units or <see cref="byte" /> for ASCII bytes.
        /// </typeparam>
        /// <returns>
        ///     <see langword="true" /> if parsing succeeded; otherwise <see langword="false" />.
        /// </returns>
        /// <remarks>
        ///     <list type="bullet">
        ///         <item>
        ///             <description>
        ///                 The ip text must not contain brackets.
        ///             </description>
        ///         </item>
        ///         <item>
        ///             <description>
        ///                 Accepts the standard colon-separated hexadecimal form
        ///                 with optional <c>::</c> compression.
        ///             </description>
        ///         </item>
        ///         <item>
        ///             <description>
        ///                 Supports embedded Ipv4 ips in the final two 16-bit groups (e.g. <c>::ffff:192.168.1.1</c>).
        ///             </description>
        ///         </item>
        ///         <item>
        ///             <description>
        ///                 Does not accept scope ids (<c>%eth0</c>) or trailing CIDR prefixes (<c>/64</c>).
        ///             </description>
        ///         </item>
        ///         <item>
        ///             <para>
        ///                 Does not accept a standalone Ipv4 ip.
        ///             </para>
        ///         </item>
        ///     </list>
        /// </remarks>
        [SkipLocalsInit]
        public static bool TryParseIpv6<TChar>(ReadOnlySpan<TChar> ipv6AddrText, Span<byte> destination) where TChar : unmanaged
#if NET7_0_OR_GREATER
            , IBinaryInteger<TChar>
#endif
        {
            if (typeof(TChar) != typeof(char) && typeof(TChar) != typeof(byte))
                return false;

            if (destination.Length < 16 || !IsValidIpv6(ipv6AddrText))
                return false;

            Span<ushort> numbers = stackalloc ushort[8];
            numbers.Clear();
            ParseIpv6(ipv6AddrText, numbers);

            for (var i = 0; i < 8; i = i.WrappingAdd(1))
                BinaryPrimitivesHelpers.WriteU16Be(destination.Slice(i.WrappingMul(2)), numbers[i]);

            return true;
        }

        /// <summary>
        ///     Tries to format 4 bytes of a network-order Ipv4 ip into the destination span.
        /// </summary>
        /// <param name="ipv4Addr">The 4 ip bytes in network byte order.</param>
        /// <param name="destination">
        ///     The character span to receive the formatted dotted-quad string; resized to the actual length on success.
        /// </param>
        /// <returns>
        ///     <see langword="true" /> on success; <see langword="false" /> if
        ///     the ip is shorter than 4 bytes or the destination is too small.
        /// </returns>
        [SkipLocalsInit]
        public static bool TryFormatIpv4(ReadOnlySpan<byte> ipv4Addr, ref Span<char> destination)
        {
            if (ipv4Addr.Length < 4)
                return false;

            Span<char> chars = stackalloc char[16];
            var length = FormatIpv4(ipv4Addr, chars);
            chars = chars.Slice(0, length);
            if (chars.TryCopyTo(destination))
            {
                destination = destination.Slice(0, chars.Length);
                return true;
            }

            return false;
        }

        /// <summary>
        ///     Tries to format 16 bytes of a network-order Ipv6 ip into the destination span.
        /// </summary>
        /// <param name="ipv6Addr">The 16 ip bytes in network byte order.</param>
        /// <param name="destination">
        ///     The character span to receive the formatted Ipv6 string; resized to the actual length on success.
        /// </param>
        /// <returns>
        ///     <see langword="true" /> on success; <see langword="false" /> if
        ///     the ip is shorter than 16 bytes or the destination is too small.
        /// </returns>
        /// <remarks>
        ///     The longest run of at least two zero groups is compressed as <c>::</c>. Some
        ///     Ipv6 ips with an embedded Ipv4 ip use a dotted-quad suffix. No scope id is appended.
        /// </remarks>
        [SkipLocalsInit]
        public static bool TryFormatIpv6(ReadOnlySpan<byte> ipv6Addr, ref Span<char> destination)
        {
            if (ipv6Addr.Length < 16)
                return false;

            Span<char> chars = stackalloc char[64];
            var length = FormatIpv6(ipv6Addr, chars);
            chars = chars.Slice(0, length);
            if (chars.TryCopyTo(destination))
            {
                destination = destination.Slice(0, chars.Length);
                return true;
            }

            return false;
        }

        /// <summary>
        ///     Formats a 4-byte Ipv4 ip in dotted-decimal notation (e.g. <c>"192.168.0.1"</c>).
        /// </summary>
        /// <param name="ipv4Addr">The 4-byte ip in network byte order.</param>
        /// <param name="destination">
        ///     The buffer to write into. Must be at least 15 characters long (the worst case
        ///     is <c>"255.255.255.255"</c>). Each octet is written without leading zeroes.
        /// </param>
        /// <returns>The number of characters written to <paramref name="destination" />.</returns>
        private static int FormatIpv4([MustNotSelfAlias] ReadOnlySpan<byte> ipv4Addr, Span<char> destination)
        {
            var length = 0;

            length = FormatByte(ipv4Addr[0], destination, length);
            destination[length] = '.';
            length = length.WrappingAdd(1);
            length = FormatByte(ipv4Addr[1], destination, length);
            destination[length] = '.';
            length = length.WrappingAdd(1);
            length = FormatByte(ipv4Addr[2], destination, length);
            destination[length] = '.';
            length = length.WrappingAdd(1);
            length = FormatByte(ipv4Addr[3], destination, length);

            return length;
        }

        /// <summary>
        ///     Formats a 16-byte Ipv6 ip in canonical compressed form (RFC 5952).
        /// </summary>
        /// <param name="ipv6Addr">The 16-byte ip in network byte order.</param>
        /// <param name="destination">
        ///     The buffer to write into. Must be large enough to hold the longest possible output (up
        ///     to ~64 characters, including a dotted-quad suffix for embedded Ipv4 forms). Each 16-bit
        ///     group is written as lowercase hexadecimal without leading zeroes, and the longest run of
        ///     at least two zero groups is compressed as <c>::</c>. Some Ipv6 ips with an embedded Ipv4 ip
        ///     use a dotted-quad suffix. No scope id is appended.
        /// </param>
        /// <returns>The number of characters written to <paramref name="destination" />.</returns>
        [SkipLocalsInit]
        private static int FormatIpv6([MustNotSelfAlias] ReadOnlySpan<byte> ipv6Addr, Span<char> destination)
        {
            Span<ushort> numbers = stackalloc ushort[8];
            for (var i = 0; i < 8; i = i.WrappingAdd(1))
                numbers[i] = BinaryPrimitivesHelpers.ReadU16Be(ipv6Addr.Slice(i.WrappingMul(2)));

            var length = 0;
            if (ShouldHaveIpv4Embedded(numbers))
            {
                AppendSections(numbers.Slice(0, 6), destination, ref length);
                if (I32.FromCharUnchecked(destination[length.WrappingSub(1)]) != I32.FromCharUnchecked(':'))
                {
                    destination[length] = ':';
                    length = length.WrappingAdd(1);
                }

                length = length.WrappingAdd(FormatIpv4(ipv6Addr.Slice(12, 4), destination.Slice(length)));
            }
            else
            {
                AppendSections(numbers, destination, ref length);
            }

            return length;
        }

        /// <summary>
        ///     Parses an Ipv4 ip with non-canonical forms (octal/hex prefixes, shortened field counts).
        /// </summary>
        /// <param name="ipv4AddrText">The input span.</param>
        /// <param name="end">
        ///     Receives the index just past the last consumed ip character. A terminator such
        ///     as '/', '\\', ':', '?', or '#' is treated as ending the ip without being consumed.
        /// </param>
        /// <typeparam name="TChar">The character type.</typeparam>
        /// <returns>The parsed ip as an unsigned 32-bit value in host byte order, or <c>-1</c> on failure.</returns>
        [SkipLocalsInit]
        private static long ParseIpv4NonCanonical<TChar>(ReadOnlySpan<TChar> ipv4AddrText, out int end) where TChar : unmanaged
        {
            end = 0;
            var ch = 0;
            Span<long> parts = stackalloc long[3];
            var currentValue = 0L;
            var atLeastOneChar = false;
            var dotCount = 0;
            var current = 0;

            for (; current < ipv4AddrText.Length; current = current.WrappingAdd(1))
            {
                ch = CharValue(ipv4AddrText[current]);
                currentValue = 0L;
                var numberBase = 10;

                if (ch == I32.FromCharUnchecked('0'))
                {
                    current = current.WrappingAdd(1);
                    atLeastOneChar = true;
                    if (current < ipv4AddrText.Length)
                    {
                        ch = CharValue(ipv4AddrText[current]);
                        if (ch == I32.FromCharUnchecked('x') || ch == I32.FromCharUnchecked('X'))
                        {
                            numberBase = 16;
                            current = current.WrappingAdd(1);
                            atLeastOneChar = false;
                        }
                        else
                        {
                            numberBase = 8;
                        }
                    }
                }

                for (; current < ipv4AddrText.Length; current = current.WrappingAdd(1))
                {
                    ch = CharValue(ipv4AddrText[current]);
                    var digitValue = HexConverter.FromChar(ch);
                    if (digitValue >= numberBase)
                        break;

                    currentValue = currentValue.WrappingMul(I64.FromI32Unchecked(numberBase)).WrappingAdd(I64.FromI32Unchecked(digitValue));
                    if (currentValue > 0xFFFFFFFFL)
                        return -1L;

                    atLeastOneChar = true;
                }

                if (current < ipv4AddrText.Length && ch == I32.FromCharUnchecked('.'))
                {
                    if (dotCount >= 3 || !atLeastOneChar || currentValue > 0xFFL)
                        return -1L;

                    parts[dotCount] = currentValue;
                    dotCount = dotCount.WrappingAdd(1);
                    atLeastOneChar = false;
                    continue;
                }

                break;
            }

            if (!atLeastOneChar)
                return -1L;

            if (current >= ipv4AddrText.Length)
                end = ipv4AddrText.Length;
            else if (ch == I32.FromCharUnchecked('/') || ch == I32.FromCharUnchecked('\\') || ch == I32.FromCharUnchecked(':') || ch == I32.FromCharUnchecked('?') || ch == I32.FromCharUnchecked('#'))
                end = current;
            else
                return -1L;

            return dotCount switch
            {
                0 => currentValue,
                1 => currentValue > 0xffffffL ? -1L : (parts[0] << 24) | currentValue,
                2 => currentValue > 0xffffL ? -1L : (parts[0] << 24) | (parts[1] << 16) | currentValue,
                3 => currentValue > 0xffL ? -1L : (parts[0] << 24) | (parts[1] << 16) | (parts[2] << 8) | currentValue,
                _ => -1L
            };
        }

        /// <summary>
        ///     Finds the longest run of consecutive zero 16-bit groups for <c>::</c> compression.
        /// </summary>
        /// <param name="numbers">The Ipv6 groups to search, in host byte order.</param>
        /// <param name="start">
        ///     Receives the inclusive start of the longest zero run; or -1 if no run of length &gt; 1 exists.
        /// </param>
        /// <param name="end">
        ///     Receives the exclusive end of the longest zero run; or 0 if no run of length &gt; 1 exists.
        /// </param>
        private static void FindCompressionRange(ReadOnlySpan<ushort> numbers, out int start, out int end)
        {
            int longestLength = 0, longestStart = -1, currentLength = 0;
            for (var i = 0; i < numbers.Length; i = i.WrappingAdd(1))
            {
                if (I32.FromU16Unchecked(numbers[i]) == 0)
                {
                    currentLength = currentLength.WrappingAdd(1);
                    if (currentLength > longestLength)
                    {
                        longestLength = currentLength;
                        longestStart = i.WrappingSub(currentLength).WrappingAdd(1);
                    }
                }
                else
                {
                    currentLength = 0;
                }
            }

            if (longestLength > 1)
            {
                start = longestStart;
                end = longestStart.WrappingAdd(longestLength);
            }
            else
            {
                start = -1;
                end = 0;
            }
        }

        /// <summary>
        ///     Determines whether the ip should be emitted with an embedded dotted-quad Ipv4 suffix.
        /// </summary>
        /// <param name="numbers">The 8 parsed Ipv6 groups in host byte order.</param>
        /// <returns>
        ///     <see langword="true" /> if the last four bytes are to be formatted as a dotted-quad suffix;
        ///     otherwise, <see langword="false" />.
        /// </returns>
        private static bool ShouldHaveIpv4Embedded(ReadOnlySpan<ushort> numbers)
        {
            if (I32.FromU16Unchecked(numbers[0]) == 0 && I32.FromU16Unchecked(numbers[1]) == 0 && I32.FromU16Unchecked(numbers[2]) == 0 && I32.FromU16Unchecked(numbers[3]) == 0 && I32.FromU16Unchecked(numbers[6]) != 0)
            {
                if (I32.FromU16Unchecked(numbers[4]) == 0 && (I32.FromU16Unchecked(numbers[5]) == 0 || I32.FromU16Unchecked(numbers[5]) == 0xFFFF))
                    return true;

                if (I32.FromU16Unchecked(numbers[4]) == 0xFFFF && I32.FromU16Unchecked(numbers[5]) == 0)
                    return true;
            }

            return I32.FromU16Unchecked(numbers[4]) == 0 && I32.FromU16Unchecked(numbers[5]) == 0x5EFE;
        }

        /// <summary>
        ///     Appends colon-separated hexadecimal groups to the
        ///     destination, compressing the longest run of at least two zero groups as <c>::</c>.
        /// </summary>
        /// <param name="numbers">The groups to emit (in host byte order).</param>
        /// <param name="destination">The output span.</param>
        /// <param name="length">The current write offset; advanced by the number of characters written.</param>
        private static void AppendSections([MustNotSelfAlias] ReadOnlySpan<ushort> numbers, Span<char> destination, ref int length)
        {
            FindCompressionRange(numbers, out var zeroStart, out var zeroEnd);
            var needsColon = false;

            if (zeroStart >= 0)
            {
                for (var i = 0; i < zeroStart; i = i.WrappingAdd(1))
                {
                    if (needsColon)
                    {
                        destination[length] = ':';
                        length = length.WrappingAdd(1);
                    }

                    needsColon = true;
                    AppendHex(numbers[i], destination, ref length);
                }

                destination[length] = ':';
                length = length.WrappingAdd(1);
                destination[length] = ':';
                length = length.WrappingAdd(1);
                needsColon = false;
            }

            for (var i = zeroEnd; i < numbers.Length; i = i.WrappingAdd(1))
            {
                if (needsColon)
                {
                    destination[length] = ':';
                    length = length.WrappingAdd(1);
                }

                needsColon = true;
                AppendHex(numbers[i], destination, ref length);
            }
        }

        /// <summary>
        ///     Appends a single 16-bit Ipv6 group as lowercase hexadecimal without leading zeros.
        /// </summary>
        /// <param name="value">The group in host byte order.</param>
        /// <param name="destination">The output span.</param>
        /// <param name="length">The current write offset; advanced by the number of hex digits written (1-4).</param>
        private static void AppendHex(ushort value, Span<char> destination, ref int length)
        {
            var value32 = I32.FromU16Unchecked(value);
            if ((value32 & 0xFFF0) != 0)
            {
                if ((value32 & 0xFF00) != 0)
                {
                    if ((value32 & 0xF000) != 0)
                    {
                        destination[length] = HexConverter.ToCharLower((value32 >> 12) & 0xF);
                        length = length.WrappingAdd(1);
                    }

                    destination[length] = HexConverter.ToCharLower((value32 >> 8) & 0xF);
                    length = length.WrappingAdd(1);
                }

                destination[length] = HexConverter.ToCharLower((value32 >> 4) & 0xF);
                length = length.WrappingAdd(1);
            }

            destination[length] = HexConverter.ToCharLower(value32 & 0xF);
            length = length.WrappingAdd(1);
        }

        /// <summary>
        ///     Performs a structural validation pass over an Ipv6 ip string.
        /// </summary>
        /// <param name="ipv6AddrText">The input span.</param>
        /// <typeparam name="TChar">
        ///     The character type: <see cref="char" /> for UTF-16 code units or <see cref="byte" /> for ASCII bytes.
        /// </typeparam>
        /// <returns>
        ///     <see langword="true" /> if the string has a syntactically
        ///     valid Ipv6 shape; otherwise <see langword="false" />.
        /// </returns>
        /// <remarks>
        ///     Validates group count, single <c>::</c> compression, embedded
        ///     Ipv4 forms, and rejects brackets, scope ids, and CIDR prefixes.
        /// </remarks>
        private static bool IsValidIpv6<TChar>(ReadOnlySpan<TChar> ipv6AddrText) where TChar : unmanaged
        {
            var sequenceCount = 0;
            var sequenceLength = 0;
            var haveCompressor = false;
            var haveIpv4Address = false;
            var expectingNumber = true;
            var lastSequence = 1;
            var end = ipv6AddrText.Length;

            if (end == 0)
                return false;

            if (CharValue(ipv6AddrText[0]) == I32.FromCharUnchecked(':') && (end < 2 || CharValue(ipv6AddrText[1]) != I32.FromCharUnchecked(':')))
                return false;

            for (var i = 0; i < end; i = i.WrappingAdd(1))
            {
                var currentCh = CharValue(ipv6AddrText[i]);
                if (HexConverter.IsHexChar(currentCh))
                {
                    sequenceLength = sequenceLength.WrappingAdd(1);
                    expectingNumber = false;
                    continue;
                }

                if (sequenceLength > 4)
                    return false;

                if (sequenceLength != 0)
                {
                    sequenceCount = sequenceCount.WrappingAdd(1);
                    lastSequence = i.WrappingSub(sequenceLength);
                    sequenceLength = 0;
                }

                if (currentCh == I32.FromCharUnchecked(':'))
                {
                    if (i > 0 && CharValue(ipv6AddrText[i.WrappingSub(1)]) == I32.FromCharUnchecked(':'))
                    {
                        if (haveCompressor)
                            return false;

                        haveCompressor = true;
                        expectingNumber = false;
                    }
                    else
                    {
                        expectingNumber = true;
                    }
                }
                else if (currentCh == I32.FromCharUnchecked('.'))
                {
                    if (haveIpv4Address)
                        return false;

                    if (!IsValidIpv4Embedded(ipv6AddrText.Slice(lastSequence, end.WrappingSub(lastSequence))))
                        return false;

                    i = lastSequence;
                    while (i < end && CharValue(ipv6AddrText[i]) != I32.FromCharUnchecked('/'))
                        i = i.WrappingAdd(1);

                    i = i.WrappingSub(1);
                    sequenceCount = sequenceCount.WrappingAdd(1);
                    haveIpv4Address = true;
                }
                else
                {
                    return false;
                }
            }

            if (sequenceLength != 0)
            {
                if (sequenceLength > 4)
                    return false;

                sequenceCount = sequenceCount.WrappingAdd(1);
            }

            return !expectingNumber && (haveCompressor ? sequenceCount < 8 : sequenceCount == 8);
        }

        /// <summary>
        ///     Validates the dotted-quad suffix of an embedded Ipv4 ip inside an Ipv6 literal.
        /// </summary>
        /// <param name="ipv6AddrText">The span starting at the first digit of the Ipv4 suffix.</param>
        /// <typeparam name="TChar">The character type.</typeparam>
        /// <returns>
        ///     <see langword="true" /> if the suffix is a valid dotted-quad with three
        ///     dots and no octal leading zeros; otherwise <see langword="false" />.
        /// </returns>
        private static bool IsValidIpv4Embedded<TChar>(ReadOnlySpan<TChar> ipv6AddrText) where TChar : unmanaged
        {
            var dots = 0;
            var number = 0L;
            var haveNumber = false;

            for (var start = 0; start < ipv6AddrText.Length; start = start.WrappingAdd(1))
            {
                var ch = CharValue(ipv6AddrText[start]);
                if (ch == I32.FromCharUnchecked('/'))
                    break;

                var digit = U32.FromI32Unchecked(ch.WrappingSub(I32.FromCharUnchecked('0')));
                if (digit < 10U)
                {
                    if (!haveNumber && digit == 0U && U32.FromI32Unchecked(start.WrappingAdd(1)) < U32.FromI32Unchecked(ipv6AddrText.Length) && IsAsciiDigit(CharValue(ipv6AddrText[start.WrappingAdd(1)])))
                        return false;

                    haveNumber = true;
                    number = number.WrappingMul(10L).WrappingAdd(I64.FromU32Unchecked(digit));

                    if (number > I64.FromU8Unchecked(byte.MaxValue))
                        return false;
                }
                else if (ch == I32.FromCharUnchecked('.'))
                {
                    if (!haveNumber)
                        return false;

                    dots = dots.WrappingAdd(1);
                    haveNumber = false;
                    number = 0L;
                }
                else
                {
                    return false;
                }
            }

            return dots == 3 && haveNumber;
        }

        /// <summary>
        ///     Populates the 8 Ipv6 groups from a validated ip string.
        /// </summary>
        /// <param name="ipv6AddrText">The input span (already accepted by <see cref="IsValidIpv6{TChar}" />).</param>
        /// <param name="numbers">
        ///     Receives the 8 groups in host byte order. The longest zero run is
        ///     filled with zeros according to the <c>::</c> compressor position.
        /// </param>
        /// <typeparam name="TChar">The character type.</typeparam>
        private static void ParseIpv6<TChar>([MustNotSelfAlias] ReadOnlySpan<TChar> ipv6AddrText, Span<ushort> numbers) where TChar : unmanaged
        {
            var number = 0;
            var index = 0;
            var compressorIndex = -1;
            var numberIsValid = true;

            for (var i = 0; i < ipv6AddrText.Length;)
            {
                var ch = CharValue(ipv6AddrText[i]);
                if (ch == I32.FromCharUnchecked(':'))
                {
                    numbers[index] = U16.FromI32Unchecked(number);
                    index = index.WrappingAdd(1);
                    number = 0;
                    i = i.WrappingAdd(1);
                    var skipIpv4Suffix = false;
                    if (CharValue(ipv6AddrText[i]) == I32.FromCharUnchecked(':'))
                    {
                        compressorIndex = index;
                        i = i.WrappingAdd(1);
                    }
                    else if (compressorIndex < 0 && index < 6)
                    {
                        skipIpv4Suffix = true;
                    }

                    if (!skipIpv4Suffix)
                    {
                        for (var j = i; j < ipv6AddrText.Length && CharValue(ipv6AddrText[j]) != I32.FromCharUnchecked(':') && j < i.WrappingAdd(4); j = j.WrappingAdd(1))
                        {
                            if (CharValue(ipv6AddrText[j]) == I32.FromCharUnchecked('.'))
                            {
                                while (j < ipv6AddrText.Length && CharValue(ipv6AddrText[j]) != I32.FromCharUnchecked('/'))
                                    j = j.WrappingAdd(1);

                                var ipv4 = ParseIpv4HostNumber(ipv6AddrText, i, j);
                                numbers[index] = U16.FromI32Unchecked(ipv4 >> 16);
                                index = index.WrappingAdd(1);
                                numbers[index] = U16.FromI32Unchecked(ipv4 & 0xFFFF);
                                index = index.WrappingAdd(1);
                                i = j;
                                number = 0;
                                numberIsValid = false;
                                break;
                            }
                        }
                    }
                }
                else if (ch == I32.FromCharUnchecked('/'))
                {
                    if (numberIsValid)
                    {
                        numbers[index] = U16.FromI32Unchecked(number);
                        index = index.WrappingAdd(1);
                        numberIsValid = false;
                    }

                    i = ipv6AddrText.Length;
                }
                else
                {
                    number = number.WrappingMul(16).WrappingAdd(HexConverter.FromChar(ch));
                    i = i.WrappingAdd(1);
                }
            }

            if (numberIsValid)
            {
                numbers[index] = U16.FromI32Unchecked(number);
                index = index.WrappingAdd(1);
            }

            if (compressorIndex > 0)
            {
                var toIndex = 7;
                var fromIndex = index.WrappingSub(1);
                if (fromIndex != toIndex)
                {
                    for (var i = index.WrappingSub(compressorIndex); i > 0; i = i.WrappingSub(1))
                    {
                        numbers[toIndex] = numbers[fromIndex];
                        numbers[fromIndex] = U16.FromI32Unchecked(0);
                        toIndex = toIndex.WrappingSub(1);
                        fromIndex = fromIndex.WrappingSub(1);
                    }
                }
            }
        }

        /// <summary>
        ///     Parses a dotted-quad Ipv4 suffix into a 32-bit integer in host byte order.
        /// </summary>
        /// <param name="ipv6AddrText">The full input span.</param>
        /// <param name="start">Index of the first digit of the suffix.</param>
        /// <param name="end">Index one past the last character of the suffix.</param>
        /// <typeparam name="TChar">The character type.</typeparam>
        /// <returns>The 32-bit value with the first octet in the most significant byte.</returns>
        [SkipLocalsInit]
        private static int ParseIpv4HostNumber<TChar>(ReadOnlySpan<TChar> ipv6AddrText, int start, int end) where TChar : unmanaged
        {
            Span<byte> numbers = stackalloc byte[4];
            var ni = 0;
            for (var i = start; i < end && ni < 4; i = i.WrappingAdd(1))
            {
                var b = 0;
                int ch;
                while (i < end && (ch = CharValue(ipv6AddrText[i])) != I32.FromCharUnchecked('.') && ch != I32.FromCharUnchecked(':'))
                {
                    b = b.WrappingMul(10).WrappingAdd(ch).WrappingSub(I32.FromCharUnchecked('0'));
                    i = i.WrappingAdd(1);
                }

                numbers[ni] = U8.FromI32Unchecked(b);
                ni = ni.WrappingAdd(1);
            }

            return BinaryPrimitivesHelpers.ReadI32Be(numbers);
        }

        /// <summary>
        ///     Formats a byte as a decimal number into the destination buffer, without leading zeros.
        /// </summary>
        /// <param name="value">The byte to format (0-255).</param>
        /// <param name="destination">The buffer to write into.</param>
        /// <param name="offset">The starting offset within <paramref name="destination" />.</param>
        /// <returns>The offset after the last written character.</returns>
        private static int FormatByte(byte value, Span<char> destination, int offset)
        {
            if (I32.FromU8Unchecked(value) >= 100)
            {
                var hundreds = Math.DivRem(I32.FromU8Unchecked(value), 100, out var tensAndOnes);
                var tens = Math.DivRem(tensAndOnes, 10, out var ones);

                destination[offset] = Char.FromI32Unchecked(I32.FromCharUnchecked('0').WrappingAdd(hundreds));
                destination[offset.WrappingAdd(1)] = Char.FromI32Unchecked(I32.FromCharUnchecked('0').WrappingAdd(tens));
                destination[offset.WrappingAdd(2)] = Char.FromI32Unchecked(I32.FromCharUnchecked('0').WrappingAdd(ones));
                return offset.WrappingAdd(3);
            }

            if (I32.FromU8Unchecked(value) >= 10)
            {
                var tens = Math.DivRem(I32.FromU8Unchecked(value), 10, out var ones);

                destination[offset] = Char.FromI32Unchecked(I32.FromCharUnchecked('0').WrappingAdd(tens));
                destination[offset.WrappingAdd(1)] = Char.FromI32Unchecked(I32.FromCharUnchecked('0').WrappingAdd(ones));
                return offset.WrappingAdd(2);
            }

            destination[offset] = Char.FromI32Unchecked(I32.FromCharUnchecked('0').WrappingAdd(I32.FromU8Unchecked(value)));
            return offset.WrappingAdd(1);
        }

        /// <summary>
        ///     Returns whether the given numeric character value represents an ASCII digit (0-9).
        /// </summary>
        /// <param name="value">The numeric character value to test.</param>
        /// <returns>
        ///     <see langword="true" /> if <paramref name="value" />
        ///     is an ASCII digit; otherwise, <see langword="false" />.
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static bool IsAsciiDigit(int value) => U32.FromI32Unchecked(value.WrappingSub(I32.FromCharUnchecked('0'))) <= 9U;

        /// <summary>
        ///     Reads the numeric value of a UTF-16 code unit or byte.
        /// </summary>
        /// <param name="value">The code unit or byte to read.</param>
        /// <typeparam name="TChar">
        ///     Must be <see cref="char" /> or <see cref="byte" />; any other type yields <see cref="int.MaxValue" />.
        /// </typeparam>
        /// <returns>The UTF-16 code unit or byte value as an integer.</returns>
        /// <remarks>
        ///     This method intentionally avoids <c>(T)(object)value</c>-style boxing/unboxing casts. JIT
        ///     behavior for box-to-unbox sequences can be inconsistent across platforms and may not be
        ///     optimized away. <see cref="Unsafe.As{TFrom, TTo}(ref TFrom)" /> is used instead to reinterpret the value without
        ///     boxing.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static int CharValue<TChar>(TChar value) where TChar : unmanaged
        {
            if (typeof(TChar) == typeof(char))
                return I32.FromCharUnchecked(Unsafe.As<TChar, char>(ref value));

            if (typeof(TChar) == typeof(byte))
                return I32.FromU8Unchecked(Unsafe.As<TChar, byte>(ref value));

            return int.MaxValue;
        }
    }
}