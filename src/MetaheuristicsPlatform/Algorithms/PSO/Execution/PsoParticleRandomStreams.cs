using System.Runtime.CompilerServices;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.PSO.Execution;

/// <summary>
/// Deterministic particle-owned random streams.
/// Stream identity is independent of thread identity and scheduling.
/// </summary>
public sealed class PsoParticleRandomStreams
{ // Keep the implementation and owned state for PsoParticleRandomStreams within this type.
    private readonly IRandomSource[] _streams;

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="swarmSize">Number of particles for which the component is configured.</param>
    /// <param name="rootSeed">Seed from which independent streams are derived.</param>
    /// <param name="factory">Callback or factory used to create the requested run component.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public PsoParticleRandomStreams( // Initializes the component with the supplied settings.
        int swarmSize, // Number of particles for which the component is configured.
        ulong rootSeed, // Seed from which independent streams are derived.
        IRandomSourceFactory factory) // Callback or factory used to create the requested run component.
    { // Establish the initial state of PsoParticleRandomStreams.
        if (swarmSize <= 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(swarmSize));
        } // Continue into the operation only when the guard permits it.

        ArgumentNullException.ThrowIfNull(factory);

        RootSeed = rootSeed;
        FactoryId = factory.Id;

        _streams =
            new IRandomSource[swarmSize];

        for (int particle = 0;
             particle < swarmSize;
             particle++)
        { // Process the current item selected by the particle index.
            ulong streamSeed =
                RandomStreamSeed.Derive(
                    rootSeed,
                    (ulong)particle);

            _streams[particle] =
                factory.Create(streamSeed) ??
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Random-source factory returned null.");
        } // Finish the current indexed update before advancing particle.
    } // Complete PsoParticleRandomStreams construction after its initialization steps.

    /// <summary>Seed from which independent streams are derived.</summary>
    public ulong RootSeed { get; } // Seed from which independent streams are derived.
    /// <summary>The identifier of the factory used to create particle random streams.</summary>
    public string FactoryId { get; } // The identifier of the factory used to create particle random streams.
    /// <summary>Number of entries currently represented by the component.</summary>
    public int Count => _streams.Length; // Number of entries currently represented by the component.

    /// <summary>Retrieves the random stream reserved for a particle.</summary>
    /// <param name="particle">The zero-based index of the particle.</param>
    /// <returns>The particle&apos;s random source.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Retrieves the random stream reserved for a particle.
    public IRandomSource Get(int particle)
    {
        if ((uint)particle >=
            (uint)_streams.Length)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(particle));
        } // Continue into the operation only when the guard permits it.

        return _streams[particle];
    }
} // End the scope of the members that make up PsoParticleRandomStreams.