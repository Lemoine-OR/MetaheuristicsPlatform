using System.Runtime.CompilerServices;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive;

/// <summary>
/// Allocation-free random-distribution helpers for adaptive DE.
/// </summary>
public static class DeRandomDistributions
{ // Keep the implementation and owned state for DeRandomDistributions within this type.
    /// <summary>Samples the normal distribution with the given mean and spread.</summary>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <param name="mean">The center of the normal distribution.</param>
    /// <param name="standardDeviation">The spread parameter of the normal distribution.</param>
    /// <returns>The sampled scalar.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Samples the normal distribution with the given mean and spread.
    public static double SampleNormal(
        IRandomSource random, // Run-owned random source available to the operation.
        double mean, // The center of the normal distribution.
        double standardDeviation) // The spread parameter of the normal distribution.
    { // Draw the values required by the sampling operation.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (!double.IsFinite(mean))
        {
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(mean));
        }

        if (!double.IsFinite(standardDeviation) ||
            standardDeviation <= 0.0)
        {
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(standardDeviation));
        }

        double u1;

        do
        {
            u1 = random.NextDouble();
        }
        while (u1 <= double.Epsilon);

        double u2 =
            random.NextDouble();

        double radius =
            Math.Sqrt(
                -2.0 * Math.Log(u1));

        double z =
            radius *
            Math.Cos(
                2.0 * Math.PI * u2);

        return
            mean +
            standardDeviation * z;
    } // End the sampling operation with the resulting value or output slots.

    /// <summary>Samples the Cauchy distribution with the given location and scale.</summary>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <param name="location">The center parameter of the Cauchy distribution.</param>
    /// <param name="scale">The scale parameter of the Cauchy distribution.</param>
    /// <returns>The sampled scalar.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Samples the Cauchy distribution with the given location and scale.
    public static double SampleCauchy(
        IRandomSource random, // Run-owned random source available to the operation.
        double location, // The center parameter of the Cauchy distribution.
        double scale) // The scale parameter of the Cauchy distribution.
    { // Draw the values required by the sampling operation.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (!double.IsFinite(location))
        {
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(location));
        }

        if (!double.IsFinite(scale) ||
            scale <= 0.0)
        {
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(scale));
        }

        double u =
            random.NextDouble();

        return
            location +
            scale *
            Math.Tan(
                Math.PI * (u - 0.5));
    } // End the sampling operation with the resulting value or output slots.
} // End the scope of the members that make up DeRandomDistributions.