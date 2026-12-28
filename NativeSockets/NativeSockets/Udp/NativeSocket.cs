using System;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Represents a native socket handle with its associated address family.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public readonly struct NativeSocket : IDisposable, IEquatable<NativeSocket>, IComparable<NativeSocket>
    {
        /// <summary>
        ///     The native socket handle.
        /// </summary>
        private readonly nint _handle;

        /// <summary>
        ///     The address family of the socket.
        /// </summary>
        private readonly AddressFamily _addressFamily;

        /// <summary>
        ///     Initializes a new instance from an already prepared handle and address family.
        /// </summary>
        /// <param name="handle">The native socket handle.</param>
        /// <param name="addressFamily">The address family of the socket.</param>
        private NativeSocket(nint handle, AddressFamily addressFamily)
        {
            _handle = handle;
            _addressFamily = addressFamily;
        }

        /// <summary>
        ///     Creates a native socket wrapper for an existing handle.
        /// </summary>
        /// <param name="handle">The native socket handle.</param>
        /// <param name="addressFamily">The address family of the socket.</param>
        /// <returns>A native socket wrapping <paramref name="handle" />.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NativeSocket From(nint handle, AddressFamily addressFamily) => new(handle, addressFamily);

        /// <summary>
        ///     Creates a native socket wrapper for an existing managed socket.
        /// </summary>
        /// <param name="socket">The managed socket.</param>
        /// <returns>A native socket wrapping <paramref name="socket" />.</returns>
        /// <exception cref="NullReferenceException">Thrown if <paramref name="socket" /> is null.</exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NativeSocket From(Socket socket) => new(socket.Handle, socket.AddressFamily);

        /// <summary>
        ///     Creates a native socket handle.
        /// </summary>
        /// <param name="ipv6">
        ///     <see langword="true" /> to create an Ipv6 socket; <see langword="false" /> for Ipv4.
        /// </param>
        /// <param name="result">
        ///     When this method returns, contains the created native
        ///     socket, or an invalid socket with handle -1 on error.
        /// </param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when <see cref="NativeSocketPal.IsSupported" /> is <see langword="false" />.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError Create(bool ipv6, out NativeSocket result)
        {
            var error = SocketPal.Create(ipv6, out var handle);
            result = From(handle, ipv6 ? AddressFamily.InterNetworkV6 : AddressFamily.InterNetwork);
            return error;
        }

        /// <summary>
        ///     Gets the native socket handle.
        /// </summary>
        public nint Handle => _handle;

        /// <summary>
        ///     Gets the address family of the socket.
        /// </summary>
        public AddressFamily Family => _addressFamily;

        /// <summary>
        ///     Gets a value indicating whether the socket uses Ipv4.
        /// </summary>
        public bool IsIpv4 => Family == AddressFamily.InterNetwork;

        /// <summary>
        ///     Gets a value indicating whether the socket uses Ipv6.
        /// </summary>
        public bool IsIpv6 => Family == AddressFamily.InterNetworkV6;

        /// <summary>
        ///     Closes a native socket handle.
        /// </summary>
        /// <param name="socket">The native socket handle to close.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when <see cref="NativeSocketPal.IsSupported" /> is <see langword="false" />.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError Close(NativeSocket socket) => SocketPal.Close(socket.Handle);

        /// <summary>
        ///     Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        /// <exception cref="PlatformNotSupportedException">
        ///     Thrown when <see cref="NativeSocketPal.IsSupported" /> is <see langword="false" />.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Dispose() => Close(this);

        /// <summary>
        ///     Indicates whether the current object is equal to another object.
        /// </summary>
        /// <param name="other">The value to compare with this instance.</param>
        /// <returns>
        ///     <see langword="true" /> if this instance is equal to
        ///     the other object; otherwise, <see langword="false" />.
        /// </returns>
        public bool Equals(NativeSocket other) => NativeBitwise.Equals(ref Unsafe.AsRef(in this), ref other);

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
        public int CompareTo(NativeSocket other) => NativeBitwise.Compare(ref Unsafe.AsRef(in this), ref other);

        /// <summary>
        ///     Indicates whether the current object is equal to another object.
        /// </summary>
        /// <param name="obj">The object to compare with this instance.</param>
        /// <returns>
        ///     <see langword="true" /> if this instance is equal to
        ///     the other object; otherwise, <see langword="false" />.
        /// </returns>
        public override bool Equals(object? obj) => obj is NativeSocket other && other.Equals(this);

        /// <summary>
        ///     Returns the hash code for this instance.
        /// </summary>
        /// <returns>The hash code for this instance.</returns>
        public override int GetHashCode() => NativeHashCode.GetHashCode(this);

        /// <summary>
        ///     Returns the string representation of this instance.
        /// </summary>
        /// <returns>The string representation of this instance.</returns>
        public override string ToString() => "NativeSocket";

        /// <summary>
        ///     Indicates whether the current object is equal to another object.
        /// </summary>
        /// <param name="left">The first value to compare.</param>
        /// <param name="right">The second value to compare.</param>
        /// <returns>
        ///     <see langword="true" /> if this instance is equal to
        ///     the other object; otherwise, <see langword="false" />.
        /// </returns>
        public static bool operator ==(NativeSocket left, NativeSocket right) => left.Equals(right);

        /// <summary>
        ///     Indicates whether the current object is not equal to another object.
        /// </summary>
        /// <param name="left">The first value to compare.</param>
        /// <param name="right">The second value to compare.</param>
        /// <returns>
        ///     <see langword="true" /> if this instance is not equal to
        ///     the other object; otherwise, <see langword="false" />.
        /// </returns>
        public static bool operator !=(NativeSocket left, NativeSocket right) => !left.Equals(right);
    }
}