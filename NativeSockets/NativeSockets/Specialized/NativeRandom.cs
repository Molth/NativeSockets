using System.Runtime.CompilerServices;
using System.Security.Cryptography;

// ReSharper disable ALL

namespace NativeSockets
{
    /// <summary>
    ///     Provides random values for unmanaged types.
    /// </summary>
    internal static class NativeRandom
    {
        /// <summary>
        ///     Generates a random value of an unmanaged type.
        /// </summary>
        /// <typeparam name="T">The unmanaged type.</typeparam>
        /// <returns>The randomly generated value.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        public static T Next<T>() where T : unmanaged
        {
            Unsafe.SkipInit(out T result);
            RandomNumberGenerator.Fill(MemoryMarshalHelpers.AsBytes(ref result));
            return result;
        }
    }
}