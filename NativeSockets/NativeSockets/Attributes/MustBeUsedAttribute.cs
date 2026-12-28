using System;

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Requires callers to check or propagate the marked return value or <see langword="out" /> parameter.
    /// </summary>
    /// <remarks>
    ///     Within NativeSockets, socket disposal may discard the close result, and cleanup after a
    ///     failed create or close operation may preserve the original error over the cleanup result.
    ///     Managed receive paths may omit the address conversion check only when the received address
    ///     is guaranteed to have a supported family and sufficient size.
    /// </remarks>
    [AttributeUsage(AttributeTargets.ReturnValue | AttributeTargets.Parameter)]
    internal sealed class MustBeUsedAttribute : Attribute
    {
    }
}