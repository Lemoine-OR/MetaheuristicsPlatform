using System.Runtime.CompilerServices;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.DE.Random;

/// <summary>
/// Deterministic target-owned random streams.
/// Parallel scheduling therefore cannot change the random sequence of a target.
/// </summary>
public sealed class DeTargetRandomStreams
{
    private readonly IRandomSource[] _streams;

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="populationSize">Number of candidates for which the component is configured.</param>
    /// <param name="rootSeed">Seed from which independent streams are derived.</param>
    /// <param name="factory">Callback or factory used to create the requested run component.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public DeTargetRandomStreams( // Initializes the component with the supplied settings.
        int populationSize, // Number of candidates for which the component is configured.
        ulong rootSeed, // Seed from which independent streams are derived.
        IRandomSourceFactory factory) // Callback or factory used to create the requested run component.
    { // Establish the initial state of DeTargetRandomStreams.
        if (populationSize <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(populationSize));
        }

        ArgumentNullException.ThrowIfNull(factory);

        _streams =
            new IRandomSource[
                populationSize];

        for (int target = 0;
             target < populationSize;
             target++)
        {
            ulong streamSeed =
                RandomStreamSeed.Derive(
                    rootSeed,
                    0x4445000000000000UL +
                    (ulong)target);

            _streams[target] =
                factory.Create(
                    streamSeed) ??
                throw new InvalidOperationException(
                    "Random-source factory returned null.");
        }
    } // Complete DeTargetRandomStreams construction after its initialization steps.

    /// <summary>Retrieves the random stream reserved for a target.</summary>
    /// <param name="target">The zero-based target index in the population.</param>
    /// <returns>The target&apos;s random source.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Retrieves the random stream reserved for a target.
    public IRandomSource Get(int target) =>
        _streams[target];
}