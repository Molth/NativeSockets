using System.Net.Sockets;

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Provides <see cref="SocketOptionName" /> values for TCP extensions across target frameworks.
    /// </summary>
    internal static class StdSocketOptionName
    {
        /// <summary>
        ///     The idle time (in seconds) before the first keep-alive probe is sent.
        /// </summary>
        public const SocketOptionName SO_TCP_KEEPALIVE_TIME =
#if NET5_0_OR_GREATER
            SocketOptionName.TcpKeepAliveTime;
#else
            (SocketOptionName)3;
#endif
    }
}