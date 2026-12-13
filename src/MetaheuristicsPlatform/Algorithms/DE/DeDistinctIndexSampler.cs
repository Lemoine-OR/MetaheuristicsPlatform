using System.Runtime.CompilerServices; // Bring the System.Runtime.CompilerServices contracts into scope for this file.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.DE; // Keep the following types in the MetaheuristicsPlatform.Algorithms.DE namespace.

/// <summary>
/// Allocation-free distinct DE donor-index sampling.
/// </summary>
public static class DeDistinctIndexSampler // Keep the state and operations for DeDistinctIndexSampler together.
{ // Keep the implementation and owned state for DeDistinctIndexSampler within this type.
    /// <summary>Draws three distinct donor indices other than the excluded target.</summary>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <param name="populationSize">The number of candidates in the population.</param>
    /// <param name="excluded">The target index that must be excluded from donor selection.</param>
    /// <param name="r1">Receives the first donor index.</param>
    /// <param name="r2">Receives the second donor index.</param>
    /// <param name="r3">Receives the third donor index.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Draws three distinct donor indices other than the excluded target.
    public static void Sample3( // Perform sample3 using the supplied inputs.
        IRandomSource random, // Run-owned random source available to the operation.
        int populationSize, // The number of candidates in the population.
        int excluded, // The target index that must be excluded from donor selection.
        out int r1, // Receives the first donor index.
        out int r2, // Receives the second donor index.
        out int r3) // Receives the third donor index.
    { // Draw the values required by the sampling operation.
        r1 = // Replace the r1 with the value returned by NextDifferent.
            NextDifferent( // Use the result of NextDifferent to refresh the r1.
                random, // Pass the caller's random stream to NextDifferent.
                populationSize, // Pass the active population size to NextDifferent.
                excluded); // Supply excluded as input 3 to NextDifferent.

        do // Run the search or sampling step once before checking whether it must repeat.
        { // Attempt the work before checking whether another pass is needed.
            r2 = // Replace the r2 with the value returned by NextDifferent.
                NextDifferent( // Use the result of NextDifferent to refresh the r2.
                    random, // Pass the caller's random stream to NextDifferent.
                    populationSize, // Pass the active population size to NextDifferent.
                    excluded); // Supply excluded as input 3 to NextDifferent.
        } // Evaluate the continuation rule after completing this attempt.
        while (r2 == r1); // Use the condition to decide whether to repeat after the completed pass.

        do // Run the search or sampling step once before checking whether it must repeat.
        { // Attempt the work before checking whether another pass is needed.
            r3 = // Replace the r3 with the value returned by NextDifferent.
                NextDifferent( // Use the result of NextDifferent to refresh the r3.
                    random, // Pass the caller's random stream to NextDifferent.
                    populationSize, // Pass the active population size to NextDifferent.
                    excluded); // Supply excluded as input 3 to NextDifferent.
        } // Evaluate the continuation rule after completing this attempt.
        while (r3 == r1 || // Use the condition to decide whether to repeat after the completed pass.
               r3 == r2); // Finish the current pass before deciding whether it must repeat.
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
    public static void Sample5( // Perform sample5 using the supplied inputs.
        IRandomSource random, // Run-owned random source available to the operation.
        int populationSize, // The number of candidates in the population.
        int excluded, // The target index that must be excluded from donor selection.
        out int r1, // Receives the first donor index.
        out int r2, // Receives the second donor index.
        out int r3, // Receives the third donor index.
        out int r4, // Receives the fourth donor index.
        out int r5) // Receives the fifth donor index.
    { // Draw the values required by the sampling operation.
        Sample3( // Perform the sample3 operation before continuing with this path.
            random, // Continue sampling from the stream supplied by the caller.
            populationSize, // Use the active population size when determining the next selection.
            excluded, // Supply excluded as input 3 to Sample3.
            out r1, // Supply r1 as input 4 to Sample3.
            out r2, // Supply r2 as input 5 to Sample3.
            out r3); // Supply r3 as input 6 to Sample3.

        do // Run the search or sampling step once before checking whether it must repeat.
        { // Attempt the work before checking whether another pass is needed.
            r4 = // Replace the r4 with the value returned by NextDifferent.
                NextDifferent( // Use the result of NextDifferent to refresh the r4.
                    random, // Pass the caller's random stream to NextDifferent.
                    populationSize, // Pass the active population size to NextDifferent.
                    excluded); // Supply excluded as input 3 to NextDifferent.
        } // Evaluate the continuation rule after completing this attempt.
        while (r4 == r1 || // Use the condition to decide whether to repeat after the completed pass.
               r4 == r2 || // Allow this condition as an alternative to the preceding predicate.
               r4 == r3); // Finish the current pass before deciding whether it must repeat.

        do // Run the search or sampling step once before checking whether it must repeat.
        { // Attempt the work before checking whether another pass is needed.
            r5 = // Replace the r5 with the value returned by NextDifferent.
                NextDifferent( // Use the result of NextDifferent to refresh the r5.
                    random, // Pass the caller's random stream to NextDifferent.
                    populationSize, // Pass the active population size to NextDifferent.
                    excluded); // Supply excluded as input 3 to NextDifferent.
        } // Evaluate the continuation rule after completing this attempt.
        while (r5 == r1 || // Use the condition to decide whether to repeat after the completed pass.
               r5 == r2 || // Allow this condition as an alternative to the preceding predicate.
               r5 == r3 || // Allow this condition as an alternative to the preceding predicate.
               r5 == r4); // Finish the current pass before deciding whether it must repeat.
    } // End the sampling operation with the resulting value or output slots.

    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Specify the runtime implementation policy for this operation.
    private static int NextDifferent( // Expose the result of next different through the int contract.
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        int populationSize, // Use the number of active candidates rather than the allocated population capacity.
        int excluded) // Receive the excluded through the int contract.
    { // Prepare the local state needed to produce the result of NextDifferent.
        int candidate; // Reserve the local candidate for the value established below.

        do // Run the search or sampling step once before checking whether it must repeat.
        { // Attempt the work before checking whether another pass is needed.
            candidate = // Update the candidate solution for the current search step.
                random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                    populationSize); // Pass the active population size to NextInt32.
        } // Evaluate the continuation rule after completing this attempt.
        while (candidate == excluded); // Use the condition to decide whether to repeat after the completed pass.

        return candidate; // Return the candidate solution to the caller.
    } // End NextDifferent after resolving its result or failure path.
} // End the scope of the members that make up DeDistinctIndexSampler.