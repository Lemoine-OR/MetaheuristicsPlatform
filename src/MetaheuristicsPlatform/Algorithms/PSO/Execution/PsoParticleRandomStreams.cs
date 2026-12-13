using System.Runtime.CompilerServices; // Bring the System.Runtime.CompilerServices contracts into scope for this file.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.PSO.Execution; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Execution namespace.

/// <summary>
/// Deterministic particle-owned random streams.
/// Stream identity is independent of thread identity and scheduling.
/// </summary>
public sealed class PsoParticleRandomStreams // Keep the state and operations for PsoParticleRandomStreams together.
{ // Keep the implementation and owned state for PsoParticleRandomStreams within this type.
    private readonly IRandomSource[] _streams; // Keep the streams as state owned by this type.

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
        if (swarmSize <= 0) // Handle the case where the number of particles in the swarm has no positive value.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(swarmSize)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        ArgumentNullException.ThrowIfNull(factory); // Apply the ThrowIfNull guard before using the current inputs.

        RootSeed = rootSeed; // Set the root seed for later work on this path.
        FactoryId = factory.Id; // Set the factory id for later work on this path.

        _streams = // Set the streams for later work on this path.
            new IRandomSource[swarmSize]; // Use this value for the streams update.

        for (int particle = 0; // Index this pass using the number of particles in the swarm as its boundary.
             particle < swarmSize; // Keep this pass within the range ending at swarmSize.
             particle++) // Advance the index of the particle being processed after accounting for the current item.
        { // Process the current item selected by the particle index.
            ulong streamSeed = // Keep the stream seed local to the operation that uses it below.
                RandomStreamSeed.Derive( // Compute stream seed from the inputs supplied in the following call.
                    rootSeed, // Supply rootSeed as input 1 to Derive.
                    (ulong)particle); // Pass the value using the ulong representation expected at this point.

            _streams[particle] = // Store this step's value in the selected entry of _streams.
                factory.Create(streamSeed) ?? // Compute the next selected buffer entry from the following expression.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Random-source factory returned null."); // Supply this fixed value at argument 1 of InvalidOperationException.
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
    public IRandomSource Get(int particle) // Expose the result of get through the IRandomSource contract.
    { // Resolve the requested value from the available inputs and state.
        if ((uint)particle >= // Reject the invalid input or state before the remaining operation can use it.
            (uint)_streams.Length) // Use this value on the right side of the range comparison.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(particle)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        return _streams[particle]; // Return the result of this expression to the caller.
    } // End the lookup after resolving the requested value or its failure path.
} // End the scope of the members that make up PsoParticleRandomStreams.