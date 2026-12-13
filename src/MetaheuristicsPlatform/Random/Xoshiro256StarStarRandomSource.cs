using System.Buffers.Binary;
using System.Numerics;

namespace MetaheuristicsPlatform.Random;

/// <summary>
/// Xoshiro256** pseudo-random number generator by David Blackman and Sebastiano Vigna.
/// The 256-bit state is initialized using SplitMix64 from a 64-bit user seed.
/// </summary>
/// <remarks>
/// This generator is intended for high-performance non-cryptographic workloads.
/// </remarks>
public sealed class Xoshiro256StarStarRandomSource : IRandomSource
{ // Keep the implementation and owned state for Xoshiro256StarStarRandomSource within this type.
    private const double DoubleUnit = 1.0 / 9007199254740992.0; // 2^53

    private ulong _s0;
    private ulong _s1;
    private ulong _s2;
    private ulong _s3;

    /// <summary>Initializes the generator from a deterministic 64-bit seed.</summary>
    public Xoshiro256StarStarRandomSource(ulong seed) // Initializes the generator from a deterministic 64-bit seed.
    { // Establish the initial state of Xoshiro256StarStarRandomSource.
        Seed = seed;

        ulong splitMixState = seed;
        _s0 = NextSplitMix64(ref splitMixState);
        _s1 = NextSplitMix64(ref splitMixState);
        _s2 = NextSplitMix64(ref splitMixState);
        _s3 = NextSplitMix64(ref splitMixState);

        // Xoshiro's all-zero state is forbidden. SplitMix64 should not generate
        // four zero outputs here in practice, but keep the invariant explicit.
        if ((_s0 | _s1 | _s2 | _s3) == 0)
        {
            _s0 = 0x9E3779B97F4A7C15UL;
        }
    } // Complete Xoshiro256StarStarRandomSource construction after its initialization steps.

    /// <inheritdoc />
    public ulong Seed { get; }

    /// <inheritdoc />
    public ulong NextUInt64()
    { // Prepare the local state needed to produce the result of NextUInt64.
        ulong result = BitOperations.RotateLeft(_s1 * 5UL, 7) * 9UL;
        ulong t = _s1 << 17;

        _s2 ^= _s0;
        _s3 ^= _s1;
        _s1 ^= _s2;
        _s0 ^= _s3;

        _s2 ^= t;
        _s3 = BitOperations.RotateLeft(_s3, 45);

        return result; // Pass the resulting result back to the caller.
    } // End NextUInt64 after resolving its result or failure path.

    /// <inheritdoc />
    public double NextDouble() =>
        (NextUInt64() >> 11) * DoubleUnit;

    /// <inheritdoc />
    public int NextInt32(int exclusiveMax)
    { // Prepare the local state needed to produce the result of NextInt32.
        if (exclusiveMax <= 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(exclusiveMax));
        } // Continue into the operation only when the guard permits it.

        return (int)NextUInt64Bounded((ulong)exclusiveMax);
    } // End NextInt32 after resolving its result or failure path.

    /// <inheritdoc />
    public int NextInt32(int inclusiveMin, int exclusiveMax)
    { // Prepare the local state needed to produce the result of NextInt32.
        if (inclusiveMin >= exclusiveMax)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(exclusiveMax),
                "exclusiveMax must be strictly greater than inclusiveMin.");
        } // Continue into the operation only when the guard permits it.

        ulong range = (ulong)((long)exclusiveMax - inclusiveMin);
        long offset = (long)NextUInt64Bounded(range);
        return checked((int)(inclusiveMin + offset));
    } // End NextInt32 after resolving its result or failure path.

    /// <inheritdoc />
    public void Fill(Span<byte> buffer)
    { // Limit intermediate state for Fill to the current operation.
        int offset = 0;

        while (buffer.Length - offset >= sizeof(ulong))
        { // Perform one pass while the loop condition still permits progress.
            BinaryPrimitives.WriteUInt64LittleEndian(
                buffer.Slice(offset, sizeof(ulong)),
                NextUInt64());
            offset += sizeof(ulong);
        } // Return to the condition before attempting another pass.

        int remaining = buffer.Length - offset;
        if (remaining == 0)
        {
            return; // Exit this path before performing the remaining work of the operation.
        }

        Span<byte> tail = stackalloc byte[sizeof(ulong)];
        BinaryPrimitives.WriteUInt64LittleEndian(tail, NextUInt64());
        tail[..remaining].CopyTo(buffer[offset..]);
    } // Return control to the caller after Fill completes.

    private ulong NextUInt64Bounded(ulong exclusiveUpperBound)
    { // Prepare the local state needed to produce the result of NextUInt64Bounded.
        // Rejection threshold removes modulo bias while preserving the full
        // 64-bit source range. `0 - bound` intentionally wraps in unsigned arithmetic.
        ulong threshold = unchecked(0UL - exclusiveUpperBound) % exclusiveUpperBound;

        while (true)
        { // Perform one pass while the loop condition still permits progress.
            ulong value = NextUInt64();
            if (value >= threshold)
            {
                return value % exclusiveUpperBound;
            }
        } // Return to the condition before attempting another pass.
    } // End NextUInt64Bounded after resolving its result or failure path.

    private static ulong NextSplitMix64(ref ulong state)
    { // Prepare the local state needed to produce the result of NextSplitMix64.
        state += 0x9E3779B97F4A7C15UL; // Accumulate this contribution in the current algorithm state.
        ulong z = state;
        z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
        z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
        return z ^ (z >> 31);
    } // End NextSplitMix64 after resolving its result or failure path.
} // End the scope of the members that make up Xoshiro256StarStarRandomSource.