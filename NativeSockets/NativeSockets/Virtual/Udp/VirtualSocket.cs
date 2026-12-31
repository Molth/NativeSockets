using System;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Represents a virtual socket that is backed by either a
    ///     <see cref="NativeSocket" /> or a <see cref="Socket" />.
    /// </summary>
    /// <remarks>
    ///     <list type="bullet">
    ///         <item>
    ///             <description>
    ///                 No manual <see cref="NativeSocketPal.Startup" /> or
    ///                 <see cref="NativeSocketPal.Cleanup" /> of the underlying socket subsystem is required;
    ///             </description>
    ///         </item>
    ///         <item>
    ///             <description>
    ///                 When <see cref="NativeSocketPal.IsSupported" /> is
    ///                 <see langword="false" />, the managed <see cref="Socket" /> backend is selected.
    ///                 Failed operations do not switch backends.
    ///             </description>
    ///         </item>
    ///     </list>
    /// </remarks>
    [StructLayout(LayoutKind.Sequential)]
    public readonly struct VirtualSocket : IIsCreated, IDisposable, IEquatable<VirtualSocket>, IComparable<VirtualSocket>
    {
        /// <summary>
        ///     The handle of the underlying socket.
        /// </summary>
        private readonly nint _handle;

        /// <summary>
        ///     The address family of the socket.
        /// </summary>
        private readonly AddressFamily _addressFamily;

        /// <summary>
        ///     Initializes a new instance from an already prepared handle and address family.
        /// </summary>
        /// <param name="handle">The socket handle.</param>
        /// <param name="addressFamily">The address family of the socket.</param>
        private VirtualSocket(nint handle, AddressFamily addressFamily)
        {
            _handle = handle;
            _addressFamily = addressFamily;
        }

        /// <summary>
        ///     Creates a virtual socket wrapper for an existing handle.
        /// </summary>
        /// <param name="handle">The socket handle.</param>
        /// <param name="addressFamily">The address family of the socket.</param>
        /// <returns>A virtual socket wrapping <paramref name="handle" />.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static VirtualSocket From(nint handle, AddressFamily addressFamily) => new(handle, addressFamily);

        /// <summary>
        ///     Creates a virtual socket wrapper for the native handle of an existing managed socket, for use by the
        ///     native socket backend.
        /// </summary>
        /// <param name="socket">The managed socket.</param>
        /// <returns>A virtual socket wrapping the native handle of <paramref name="socket" />.</returns>
        /// <exception cref="NullReferenceException">Thrown if <paramref name="socket" /> is null.</exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static VirtualSocket From(Socket socket) => new(socket.Handle, socket.AddressFamily);

        /// <summary>
        ///     Gets a value that indicates whether this has been allocated or initialized.
        /// </summary>
        public bool IsCreated => (IsIpv4 || IsIpv6) && VirtualSocketPal.IsCreated(this);

        /// <summary>
        ///     Gets the socket handle.
        /// </summary>
        internal nint Handle => _handle;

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
        ///     Creates a virtual socket for the specified address family (Ipv4 or Ipv6).
        /// </summary>
        /// <param name="ipv6"><see langword="true" /> to create an Ipv6 socket; <see langword="false" /> for Ipv4.</param>
        /// <param name="socket">When this method returns successfully, contains the created virtual socket.</param>
        /// <returns><see cref="SocketError.Success" /> on success; otherwise an error code.</returns>
        /// <remarks>
        ///     When <see cref="NativeSocketPal.IsSupported" /> is <see langword="false" />, exceptions from creating
        ///     the managed socket or its handle are caught and reported as the <see cref="SocketError" /> instead of
        ///     being thrown.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError Create(bool ipv6, out VirtualSocket socket) => VirtualSocketPal.Create(ipv6, out socket);

        /// <summary>
        ///     Closes a virtual socket.
        /// </summary>
        /// <param name="socket">The virtual socket.</param>
        /// <returns>
        ///     <see cref="SocketError.Success" /> on success; otherwise an error code. When the native socket backend
        ///     is selected, a successful handle close is followed by socket subsystem cleanup, whose result is
        ///     returned.
        /// </returns>
        /// <remarks>
        ///     When <see cref="NativeSocketPal.IsSupported" /> is <see langword="false" />,
        ///     exceptions are caught and reported as the <see cref="SocketError" /> instead of being
        ///     thrown.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [return: MustBeUsed]
        public static SocketError Close(VirtualSocket socket) => VirtualSocketPal.Close(socket);

        /// <summary>
        ///     Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Dispose() => Close(this);

        /// <summary>
        ///     Converts this virtual socket to a native socket.
        /// </summary>
        /// <returns>The native socket wrapping the same handle and address family.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal NativeSocket AsNativeSocket() => NativeSocket.From(_handle, _addressFamily);

        /// <summary>
        ///     Tries to get the managed <see cref="Socket" /> backing this virtual socket.
        /// </summary>
        /// <param name="socket">
        ///     When this method returns, contains the managed socket, or null if it could not be retrieved.
        /// </param>
        /// <returns>
        ///     <see cref="SocketError.Success" /> if the managed socket was retrieved; otherwise an error code.
        /// </returns>
        [return: MustBeUsed]
        internal SocketError TryGetSocket(out Socket? socket)
        {
            if (_handle == Isize.FromI32Unchecked(0))
            {
                socket = default;
                return SocketError.NotSocket;
            }

            try
            {
                var gcHandle = GCHandle.FromIntPtr(_handle);
                socket = gcHandle.Target as Socket;
                return socket != null ? SocketError.Success : SocketError.NotSocket;
            }
            catch
            {
                socket = default;
                return SocketError.NotSocket;
            }
        }

        /// <summary>
        ///     Indicates whether the current object is equal to another object.
        /// </summary>
        /// <param name="other">The value to compare with this instance.</param>
        /// <returns>
        ///     <see langword="true" /> if this instance is equal to
        ///     the other object; otherwise, <see langword="false" />.
        /// </returns>
        public bool Equals(VirtualSocket other) => NativeBitwise.Equals(ref Unsafe.AsRef(in this), ref other);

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
        ///                 This instance occurs in the same position in
        ///                 the sort order as <paramref name="other" />.
        ///             </description>
        ///         </item>
        ///         <item>
        ///             <term> Greater than zero</term>
        ///             <description> This instance follows <paramref name="other" /> in the sort order.</description>
        ///         </item>
        ///     </list>
        /// </returns>
        public int CompareTo(VirtualSocket other) => NativeBitwise.Compare(ref Unsafe.AsRef(in this), ref other);

        /// <summary>
        ///     Indicates whether the current object is equal to another object.
        /// </summary>
        /// <param name="obj">The object to compare with this instance.</param>
        /// <returns>
        ///     <see langword="true" /> if this instance is equal to
        ///     the other object; otherwise, <see langword="false" />.
        /// </returns>
        public override bool Equals(object? obj) => obj is VirtualSocket other && other.Equals(this);

        /// <summary>
        ///     Returns the hash code for this instance.
        /// </summary>
        /// <returns>The hash code for this instance.</returns>
        public override int GetHashCode() => NativeHashCode.GetHashCode(this);

        /// <summary>
        ///     Returns the string representation of this instance.
        /// </summary>
        /// <returns>The string representation of this instance.</returns>
        public override string ToString() => "VirtualSocket";

        /// <summary>
        ///     Indicates whether the instances are equal.
        /// </summary>
        /// <param name="left">The first value to compare.</param>
        /// <param name="right">The second value to compare.</param>
        /// <returns>
        ///     <see langword="true" /> if the instances are equal;
        ///     otherwise, <see langword="false" />.
        /// </returns>
        public static bool operator ==(VirtualSocket left, VirtualSocket right) => left.Equals(right);

        /// <summary>
        ///     Indicates whether the instances are not equal.
        /// </summary>
        /// <param name="left">The first value to compare.</param>
        /// <param name="right">The second value to compare.</param>
        /// <returns>
        ///     <see langword="true" /> if the instances are not equal;
        ///     otherwise, <see langword="false" />.
        /// </returns>
        public static bool operator !=(VirtualSocket left, VirtualSocket right) => !left.Equals(right);
    }
}