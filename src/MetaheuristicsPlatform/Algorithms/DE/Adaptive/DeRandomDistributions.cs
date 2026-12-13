using System.Runtime.CompilerServices; // Bring the System.Runtime.CompilerServices contracts into scope for this file.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep adaptive differential evolution variants with their parameter policies.

/// <summary>
/// Allocation-free random-distribution helpers for adaptive DE.
/// </summary>
public static class DeRandomDistributions // Keep the state and operations for DeRandomDistributions together.
{ // Keep the implementation and owned state for DeRandomDistributions within this type.
    /// <summary>Samples the normal distribution with the given mean and spread.</summary>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <param name="mean">The center of the normal distribution.</param>
    /// <param name="standardDeviation">The spread parameter of the normal distribution.</param>
    /// <returns>The sampled scalar.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Samples the normal distribution with the given mean and spread.
    public static double SampleNormal( // Expose the result of sample normal through the double contract.
        IRandomSource random, // Run-owned random source available to the operation.
        double mean, // The center of the normal distribution.
        double standardDeviation) // The spread parameter of the normal distribution.
    { // Draw the values required by the sampling operation.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (!double.IsFinite(mean)) // Reject the invalid input or state before the remaining operation can use it.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(mean)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(standardDeviation) || // Reject the invalid input or state before the remaining operation can use it.
            standardDeviation <= 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(standardDeviation)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        double u1; // Reserve the local u1 for the value established below.

        do // Run the search or sampling step once before checking whether it must repeat.
        { // Attempt the work before checking whether another pass is needed.
            u1 = random.NextDouble(); // Replace the u1 with the value returned by NextDouble.
        } // Evaluate the continuation rule after completing this attempt.
        while (u1 <= double.Epsilon); // Use the condition to decide whether to repeat after the completed pass.

        double u2 = // Keep the u2 local to the operation that uses it below.
            random.NextDouble(); // Draw the stochastic input from the current random source.

        double radius = // Keep the radius local to the operation that uses it below.
            Math.Sqrt( // Take the square root of the expression assembled below.
                -2.0 * Math.Log(u1)); // Use the scaled result as input 1 to Sqrt.

        double z = // Keep the z local to the operation that uses it below.
            radius * // Use the radius as a factor in the product.
            Math.Cos( // Use this value as a factor in the product.
                2.0 * Math.PI * u2); // Use the scaled result as input 1 to Cos.

        return // Return the computed value without retaining local intermediate state.
            mean + // Include the current mean as an additive contribution.
            standardDeviation * z; // Add this contribution to the preceding terms.
    } // End the sampling operation with the resulting value or output slots.

    /// <summary>Samples the Cauchy distribution with the given location and scale.</summary>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <param name="location">The center parameter of the Cauchy distribution.</param>
    /// <param name="scale">The scale parameter of the Cauchy distribution.</param>
    /// <returns>The sampled scalar.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Samples the Cauchy distribution with the given location and scale.
    public static double SampleCauchy( // Expose the result of sample cauchy through the double contract.
        IRandomSource random, // Run-owned random source available to the operation.
        double location, // The center parameter of the Cauchy distribution.
        double scale) // The scale parameter of the Cauchy distribution.
    { // Draw the values required by the sampling operation.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (!double.IsFinite(location)) // Reject the invalid input or state before the remaining operation can use it.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(location)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(scale) || // Reject the invalid input or state before the remaining operation can use it.
            scale <= 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(scale)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        double u = // Keep the u local to the operation that uses it below.
            random.NextDouble(); // Draw the stochastic input from the current random source.

        return // Return the computed value without retaining local intermediate state.
            location + // Include the location in the accumulated sum.
            scale * // Use the scale as a factor in the product.
            Math.Tan( // Use this value as a factor in the product.
                Math.PI * (u - 0.5)); // Use the scaled result as input 1 to Tan.
    } // End the sampling operation with the resulting value or output slots.
} // End the scope of the members that make up DeRandomDistributions.