using System.Buffers.Binary; // Bring the System.Buffers.Binary contracts into scope for this file.
using System.Numerics; // Bring the System.Numerics contracts into scope for this file.

namespace MetaheuristicsPlatform.Random; // Keep the following types in the MetaheuristicsPlatform.Random namespace.

/// <summary>
/// Xoshiro256** pseudo-random number generator by David Blackman and Sebastiano Vigna.
/// The 256-bit state is initialized using SplitMix64 from a 64-bit user seed.
/// </summary>
/// <remarks>
/// This generator is intended for high-performance non-cryptographic workloads.
/// </remarks>
public sealed class Xoshiro256StarStarRandomSource : IRandomSource // Provide the IRandomSource contract through Xoshiro256StarStarRandomSource.
{ // Keep the implementation and owned state for Xoshiro256StarStarRandomSource within this type.
    private const double DoubleUnit = 1.0 / 9007199254740992.0; // 2^53

    private ulong _s0; // Keep the s0 as state owned by this type.
    private ulong _s1; // Keep the s1 as state owned by this type.
    private ulong _s2; // Keep the s2 as state owned by this type.
    private ulong _s3; // Keep the s3 as state owned by this type.

    /// <summary>Initializes the generator from a deterministic 64-bit seed.</summary>
    public Xoshiro256StarStarRandomSource(ulong seed) // Initializes the generator from a deterministic 64-bit seed.
    { // Establish the initial state of Xoshiro256StarStarRandomSource.
        Seed = seed; // Set the seed for later work on this path.

        ulong splitMixState = seed; // Keep the split mix state local to the operation that uses it below.
        _s0 = NextSplitMix64(ref splitMixState); // Replace the s0 with the value returned by NextSplitMix64.
        _s1 = NextSplitMix64(ref splitMixState); // Replace the s1 with the value returned by NextSplitMix64.
        _s2 = NextSplitMix64(ref splitMixState); // Replace the s2 with the value returned by NextSplitMix64.
        _s3 = NextSplitMix64(ref splitMixState); // Replace the s3 with the value returned by NextSplitMix64.

        // Xoshiro's all-zero state is forbidden. SplitMix64 should not generate
        // four zero outputs here in practice, but keep the invariant explicit.
        if ((_s0 | _s1 | _s2 | _s3) == 0) // Apply the case that requires these values to match.
        { // Keep the work that depends on this condition within the guarded path.
            _s0 = 0x9E3779B97F4A7C15UL; // Set the s0 for later work on this path.
        } // Rejoin the enclosing operation after handling this condition.
    } // Complete Xoshiro256StarStarRandomSource construction after its initialization steps.

    /// <inheritdoc />
    public ulong Seed { get; } // Expose the seed through this member.

    /// <inheritdoc />
    public ulong NextUInt64() // Expose the result of next uint64 through the ulong contract.
    { // Prepare the local state needed to produce the result of NextUInt64.
        ulong result = BitOperations.RotateLeft(_s1 * 5UL, 7) * 9UL; // Keep the result local to the operation that uses it below.
        ulong t = _s1 << 17; // Keep the t local to the operation that uses it below.

        _s2 ^= _s0; // Store the updated value for later work in this operation.
        _s3 ^= _s1; // Store the updated value for later work in this operation.
        _s1 ^= _s2; // Store the updated value for later work in this operation.
        _s0 ^= _s3; // Store the updated value for later work in this operation.

        _s2 ^= t; // Store the updated value for later work in this operation.
        _s3 = BitOperations.RotateLeft(_s3, 45); // Replace the s3 with the value returned by RotateLeft.

        return result; // Pass the resulting result back to the caller.
    } // End NextUInt64 after resolving its result or failure path.

    /// <inheritdoc />
    public double NextDouble() => // Expose the result of next double through the double contract.
        (NextUInt64() >> 11) * DoubleUnit; // Produce the result of NextDouble from this expression.

    /// <inheritdoc />
    public int NextInt32(int exclusiveMax) // Expose the result of next int32 through the int contract.
    { // Prepare the local state needed to produce the result of NextInt32.
        if (exclusiveMax <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(exclusiveMax)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        return (int)NextUInt64Bounded((ulong)exclusiveMax); // Return the result of this expression to the caller.
    } // End NextInt32 after resolving its result or failure path.

    /// <inheritdoc />
    public int NextInt32(int inclusiveMin, int exclusiveMax) // Expose the result of next int32 through the int contract.
    { // Prepare the local state needed to produce the result of NextInt32.
        if (inclusiveMin >= exclusiveMax) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(exclusiveMax), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                "exclusiveMax must be strictly greater than inclusiveMin."); // Supply this fixed value at argument 2 of ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        ulong range = (ulong)((long)exclusiveMax - inclusiveMin); // Keep the range local to the operation that uses it below.
        long offset = (long)NextUInt64Bounded(range); // Keep the offset local to the operation that uses it below.
        return checked((int)(inclusiveMin + offset)); // Return the result of this expression to the caller.
    } // End NextInt32 after resolving its result or failure path.

    /// <inheritdoc />
    public void Fill(Span<byte> buffer) // Perform fill using the supplied inputs.
    { // Limit intermediate state for Fill to the current operation.
        int offset = 0; // Keep the offset local to the operation that uses it below.

        while (buffer.Length - offset >= sizeof(ulong)) // Recheck the continuation condition before performing another pass.
        { // Perform one pass while the loop condition still permits progress.
            BinaryPrimitives.WriteUInt64LittleEndian( // Perform the write uint64 little endian operation before continuing with this path.
                buffer.Slice(offset, sizeof(ulong)), // Use the value computed by Slice as an input to WriteUInt64LittleEndian.
                NextUInt64()); // Use the value computed by NextUInt64 as an input to WriteUInt64LittleEndian.
            offset += sizeof(ulong); // Accumulate this contribution in the offset.
        } // Return to the condition before attempting another pass.

        int remaining = buffer.Length - offset; // Keep the remaining local to the operation that uses it below.
        if (remaining == 0) // Apply the case that requires these values to match.
        { // Resolve this case immediately instead of running the rest of the operation.
            return; // Exit this path before performing the remaining work of the operation.
        } // Continue into the remaining work only when this early-return condition does not hold.

        Span<byte> tail = stackalloc byte[sizeof(ulong)]; // Keep the tail local to the operation that uses it below.
        BinaryPrimitives.WriteUInt64LittleEndian(tail, NextUInt64()); // Perform the write uint64 little endian operation before continuing with this path.
        tail[..remaining].CopyTo(buffer[offset..]); // Transfer the values in source order into the selected destination.
    } // Return control to the caller after Fill completes.

    private ulong NextUInt64Bounded(ulong exclusiveUpperBound) // Expose the result of next uint64 bounded through the ulong contract.
    { // Prepare the local state needed to produce the result of NextUInt64Bounded.
        // Rejection threshold removes modulo bias while preserving the full
        // 64-bit source range. `0 - bound` intentionally wraps in unsigned arithmetic.
        ulong threshold = unchecked(0UL - exclusiveUpperBound) % exclusiveUpperBound; // Keep the threshold local to the operation that uses it below.

        while (true) // Use the exit checks inside the loop to determine when the work is finished.
        { // Perform one pass while the loop condition still permits progress.
            ulong value = NextUInt64(); // Keep the value local to the operation that uses it below.
            if (value >= threshold) // Enter this case when the value reaches the upper side of the comparison boundary.
            { // Resolve this case immediately instead of running the rest of the operation.
                return value % exclusiveUpperBound; // Return the result of this expression to the caller.
            } // Continue into the remaining work only when this early-return condition does not hold.
        } // Return to the condition before attempting another pass.
    } // End NextUInt64Bounded after resolving its result or failure path.

    private static ulong NextSplitMix64(ref ulong state) // Expose the result of next split mix64 through the ulong contract.
    { // Prepare the local state needed to produce the result of NextSplitMix64.
        state += 0x9E3779B97F4A7C15UL; // Accumulate this contribution in the current algorithm state.
        ulong z = state; // Keep the z local to the operation that uses it below.
        z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL; // Set the z for later work on this path.
        z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL; // Set the z for later work on this path.
        return z ^ (z >> 31); // Return the result of this expression to the caller.
    } // End NextSplitMix64 after resolving its result or failure path.
} // End the scope of the members that make up Xoshiro256StarStarRandomSource.