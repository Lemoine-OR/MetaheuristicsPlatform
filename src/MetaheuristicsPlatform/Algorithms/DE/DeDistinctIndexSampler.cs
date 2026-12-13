using System.Runtime.CompilerServices;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.DE;

/// <summary>
/// Allocation-free distinct DE donor-index sampling.
/// </summary>
public static class DeDistinctIndexSampler
{ // Keep the implementation and owned state for DeDistinctIndexSampler within this type.
    /// <summary>Draws three distinct donor indices other than the excluded target.</summary>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <param name="populationSize">The number of candidates in the population.</param>
    /// <param name="excluded">The target index that must be excluded from donor selection.</param>
    /// <param name="r1">Receives the first donor index.</param>
    /// <param name="r2">Receives the second donor index.</param>
    /// <param name="r3">Receives the third donor index.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Draws three distinct donor indices other than the excluded target.
    public static void Sample3(
        IRandomSource random, // Run-owned random source available to the operation.
        int populationSize, // The number of candidates in the population.
        int excluded, // The target index that must be excluded from donor selection.
        out int r1, // Receives the first donor index.
        out int r2, // Receives the second donor index.
        out int r3) // Receives the third donor index.
    { // Draw the values required by the sampling operation.
        r1 = // Replace the r1 with the value returned by NextDifferent.
            NextDifferent(
                random, // Pass the caller's random stream to NextDifferent.
                populationSize, // Pass the active population size to NextDifferent.
                excluded);

        do
        { // Attempt the work before checking whether another pass is needed.
            r2 = // Replace the r2 with the value returned by NextDifferent.
                NextDifferent(
                    random, // Pass the caller's random stream to NextDifferent.
                    populationSize, // Pass the active population size to NextDifferent.
                    excluded);
        } // Evaluate the continuation rule after completing this attempt.
        while (r2 == r1);

        do
        { // Attempt the work before checking whether another pass is needed.
            r3 = // Replace the r3 with the value returned by NextDifferent.
                NextDifferent(
                    random, // Pass the caller's random stream to NextDifferent.
                    populationSize, // Pass the active population size to NextDifferent.
                    excluded);
        } // Evaluate the continuation rule after completing this attempt.
        while (r3 == r1 ||
               r3 == r2);
    } // End the sampling operation with the resulting value or output slots.

    /// <summary>Draws five distinct donor indices other than the excluded target.</summary>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <param name="populationSize">The number of candidates in the population.</param>
    /// <param name="excluded">The target index that must be excluded from donor selection.</param>
    /// <param name="r1">Receives the first donor index.</param>
    /// <param name="r2">Receives the second donor index.</param>
    /// <param name="r3">Receives the third donor index.</param>
    /// <param name="r4">Receives the fourth donor index.</param>
    /// <param name="r5">Receives the fifth donor index.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Draws five distinct donor indices other than the excluded target.
    public static void Sample5(
        IRandomSource random, // Run-owned random source available to the operation.
        int populationSize, // The number of candidates in the population.
        int excluded, // The target index that must be excluded from donor selection.
        out int r1, // Receives the first donor index.
        out int r2, // Receives the second donor index.
        out int r3, // Receives the third donor index.
        out int r4, // Receives the fourth donor index.
        out int r5) // Receives the fifth donor index.
    { // Draw the values required by the sampling operation.
        Sample3(
            random, // Continue sampling from the stream supplied by the caller.
            populationSize, // Use the active population size when determining the next selection.
            excluded,
            out r1,
            out r2,
            out r3);

        do
        { // Attempt the work before checking whether another pass is needed.
            r4 = // Replace the r4 with the value returned by NextDifferent.
                NextDifferent(
                    random, // Pass the caller's random stream to NextDifferent.
                    populationSize, // Pass the active population size to NextDifferent.
                    excluded);
        } // Evaluate the continuation rule after completing this attempt.
        while (r4 == r1 ||
               r4 == r2 ||
               r4 == r3);

        do
        { // Attempt the work before checking whether another pass is needed.
            r5 = // Replace the r5 with the value returned by NextDifferent.
                NextDifferent(
                    random, // Pass the caller's random stream to NextDifferent.
                    populationSize, // Pass the active population size to NextDifferent.
                    excluded);
        } // Evaluate the continuation rule after completing this attempt.
        while (r5 == r1 ||
               r5 == r2 ||
               r5 == r3 ||
               r5 == r4);
    } // End the sampling operation with the resulting value or output slots.

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int NextDifferent(
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        int populationSize, // Use the number of active candidates rather than the allocated population capacity.
        int excluded) // Receive the excluded through the int contract.
    { // Prepare the local state needed to produce the result of NextDifferent.
        int candidate;

        do
        { // Attempt the work before checking whether another pass is needed.
            candidate = // Update the candidate solution for the current search step.
                random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                    populationSize); // Pass the active population size to NextInt32.
        } // Evaluate the continuation rule after completing this attempt.
        while (candidate == excluded);

        return candidate; // Return the candidate solution to the caller.
    } // End NextDifferent after resolving its result or failure path.
} // End the scope of the members that make up DeDistinctIndexSampler.