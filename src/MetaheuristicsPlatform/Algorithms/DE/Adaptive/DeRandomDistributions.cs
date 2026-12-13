using System.Runtime.CompilerServices;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive;

/// <summary>
/// Allocation-free random-distribution helpers for adaptive DE.
/// </summary>
public static class DeRandomDistributions
{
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
    {
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (!double.IsFinite(mean))
        {
            throw new ArgumentOutOfRangeException(
                nameof(mean));
        }

        if (!double.IsFinite(standardDeviation) ||
            standardDeviation <= 0.0)
        {
            throw new ArgumentOutOfRangeException(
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
    }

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
    {
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (!double.IsFinite(location))
        {
            throw new ArgumentOutOfRangeException(
                nameof(location));
        }

        if (!double.IsFinite(scale) ||
            scale <= 0.0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(scale));
        }

        double u =
            random.NextDouble();

        return
            location +
            scale *
            Math.Tan(
                Math.PI * (u - 0.5));
    }
}