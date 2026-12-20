// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Represents parameter names used in exception messages for argument validation failures.
    /// </summary>
    internal enum ExceptionArgument
    {
        /// <summary>
        ///     The name of the <c>alignment</c> argument.
        /// </summary>
        alignment,

        /// <summary>
        ///     The name of the <c>length</c> argument.
        /// </summary>
        length,

        /// <summary>
        ///     The name of the <c>index</c> argument.
        /// </summary>
        index,

        /// <summary>
        ///     The name of the <c>socket</c> argument.
        /// </summary>
        socket,

        /// <summary>
        ///     A placeholder used when an exception has no associated argument.
        /// </summary>
        _dummy
    }
}