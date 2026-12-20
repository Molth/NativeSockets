// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Contains constant string resources used for exception messages and formatting.
    /// </summary>
    internal static class SR
    {
        /// <summary>
        ///     The resource key for an error indicating that an alignment is not a power of two.
        /// </summary>
        public const string Argument_AlignmentMustBePow2 = "AlignmentMustBePow2";

        /// <summary>
        ///     The resource key for an error indicating that an argument must not be null.
        /// </summary>
        public const string ArgumentNull_MustBeNotNull = "MustBeNotNull";

        /// <summary>
        ///     The resource key for an error indicating that a value must be less than another value.
        /// </summary>
        public const string ArgumentOutOfRange_MustBeLess = "MustBeLess";

        /// <summary>
        ///     The resource key for an error indicating that a value must not be negative.
        /// </summary>
        public const string ArgumentOutOfRange_MustBeNonNegative = "MustBeNonNegative";
    }
}