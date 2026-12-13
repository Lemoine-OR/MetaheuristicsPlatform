using System.Runtime.CompilerServices; // Bring the System.Runtime.CompilerServices contracts into scope for this file.

namespace MetaheuristicsPlatform.Random; // Keep the following types in the MetaheuristicsPlatform.Random namespace.

/// <summary>
/// Stable deterministic derivation of independent stream seeds from one run seed.
/// </summary>
public static class RandomStreamSeed // Keep the state and operations for RandomStreamSeed together.
{ // Keep the implementation and owned state for RandomStreamSeed within this type.
    /// <summary>
    /// Derives a deterministic 64-bit stream seed from a root seed and stream identifier.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Derives a deterministic 64-bit stream seed from a root seed and stream identifier.
    public static ulong Derive(ulong rootSeed, ulong streamId) // Expose the result of derive through the ulong contract.
    { // Prepare the local state needed to produce the result of Derive.
        ulong value = // Keep the value local to the operation that uses it below.
            rootSeed + // Include the root seed in the accumulated sum.
            0x9E3779B97F4A7C15UL * // Use this value as a factor in the product.
            unchecked(streamId + 1UL); // Use this value as a factor in the product.

        value = // Set the value for later work on this path.
            (value ^ (value >> 30)) * // Use this value as a factor in the product.
            0xBF58476D1CE4E5B9UL; // Use this value as a factor in the product.

        value = // Set the value for later work on this path.
            (value ^ (value >> 27)) * // Use this value as a factor in the product.
            0x94D049BB133111EBUL; // Use this value as a factor in the product.

        return value ^ (value >> 31); // Return the result of this expression to the caller.
    } // End Derive after resolving its result or failure path.
} // End the scope of the members that make up RandomStreamSeed.