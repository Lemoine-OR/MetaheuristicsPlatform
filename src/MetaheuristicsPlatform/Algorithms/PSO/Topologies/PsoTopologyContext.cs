using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.

namespace MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Topologies namespace.

/// <summary>
/// Read-only state exposed to topology construction and rebuild logic.
/// Arrays are borrowed for the duration of the topology operation and are not copied.
/// </summary>
public sealed class PsoTopologyContext // Keep the state and operations for PsoTopologyContext together.
{ // Keep the implementation and owned state for PsoTopologyContext within this type.
    private readonly double[] _currentFitness; // Keep the current fitness as state owned by this type.
    private readonly double[] _personalBestFitness; // Keep the personal best fitness as state owned by this type.
    private readonly IReadOnlyList<double[]>? _positions; // Keep the positions as state owned by this type.

    /// <summary>Initializes a topology context.</summary>
    public PsoTopologyContext( // Initializes a topology context.
        int swarmSize, // Use the number of particles in the swarm supplied by the caller.
        long iteration, // Use the current iteration index supplied by the caller.
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        double[]? currentFitness = null, // Use the current fitness supplied by the caller.
        double[]? personalBestFitness = null, // Receive the personal best fitness through the double[]? contract.
        IReadOnlyList<double[]>? positions = null) // Use the particle coordinates supplied by the caller.
    { // Establish the initial state of PsoTopologyContext.
        if (swarmSize <= 0) // Handle the case where the number of particles in the swarm has no positive value.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(swarmSize)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        SwarmSize = swarmSize; // Set the swarm size for later work on this path.
        Iteration = iteration; // Set the iteration for later work on this path.
        Sense = sense; // Set the sense for later work on this path.
        _currentFitness = currentFitness ?? Array.Empty<double>(); // Update the current fitness for the current search step.
        _personalBestFitness = personalBestFitness ?? Array.Empty<double>(); // Set the personal best fitness for later work on this path.
        _positions = positions; // Update the particle coordinates for the current search step.

        if (_currentFitness.Length != 0 && // Reject the invalid input or state before the remaining operation can use it.
            _currentFitness.Length != swarmSize) // Require this additional predicate before entering the guarded branch.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Current-fitness length must equal swarm size.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(currentFitness)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        if (_personalBestFitness.Length != 0 && // Reject the invalid input or state before the remaining operation can use it.
            _personalBestFitness.Length != swarmSize) // Require this additional predicate before entering the guarded branch.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Personal-best-fitness length must equal swarm size.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(personalBestFitness)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        if (_positions is not null && _positions.Count != swarmSize) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Position count must equal swarm size.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(positions)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.
    } // Complete PsoTopologyContext construction after its initialization steps.

    /// <summary>Number of particles represented by the swarm.</summary>
    public int SwarmSize { get; } // Number of particles represented by the swarm.
    /// <summary>Iteration index recorded at the checkpoint.</summary>
    public long Iteration { get; } // Iteration index recorded at the checkpoint.
    /// <summary>Direction used to compare objective values.</summary>
    public OptimizationSense Sense { get; } // Direction used to compare objective values.

    /// <summary>Whether the context carries one current fitness per particle.</summary>
    public bool HasCurrentFitness => _currentFitness.Length == SwarmSize; // Whether the context carries one current fitness per particle.
    /// <summary>Whether the context carries one historical best fitness per particle.</summary>
    public bool HasPersonalBestFitness => _personalBestFitness.Length == SwarmSize; // Whether the context carries one historical best fitness per particle.
    /// <summary>Whether particle coordinates are available to the topology.</summary>
    public bool HasPositions => _positions is not null; // Whether particle coordinates are available to the topology.

    /// <summary>Reads the objective at the current position of a particle.</summary>
    /// <param name="particle">The zero-based index of the particle.</param>
    /// <returns>The current fitness for the requested index.</returns>
    public double GetCurrentFitness(int particle) // Reads the objective at the current position of a particle.
    { // Resolve the requested value from the available inputs and state.
        ValidateParticle(particle); // Check the preconditions enforced by ValidateParticle before continuing.
        if (!HasCurrentFitness) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Current fitness is required but was not supplied."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Continue into the operation only when the guard permits it.

        return _currentFitness[particle]; // Return the indexed entry from the current fitness to the caller.
    } // End the lookup after resolving the requested value or its failure path.

    /// <summary>Obtains the personal-best fitness recorded for a particle.</summary>
    /// <param name="particle">Index of the particle being processed.</param>
    /// <returns>Fitness of the particle&apos;s best-known position.</returns>
    public double GetPersonalBestFitness(int particle) // Obtains the personal-best fitness recorded for a particle.
    { // Resolve the requested value from the available inputs and state.
        ValidateParticle(particle); // Check the preconditions enforced by ValidateParticle before continuing.
        if (!HasPersonalBestFitness) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Personal-best fitness is required but was not supplied."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Continue into the operation only when the guard permits it.

        return _personalBestFitness[particle]; // Return the result of this expression to the caller.
    } // End the lookup after resolving the requested value or its failure path.

    /// <summary>Obtains the current position of a particle.</summary>
    /// <param name="particle">Index of the particle being processed.</param>
    /// <returns>The coordinates of the particle&apos;s current position.</returns>
    public ReadOnlySpan<double> GetPosition(int particle) // Obtains the current position of a particle.
    { // Resolve the requested value from the available inputs and state.
        ValidateParticle(particle); // Check the preconditions enforced by ValidateParticle before continuing.
        if (_positions is null) // Handle missing the particle coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Particle positions are required but were not supplied."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Continue into the operation only when the guard permits it.

        return _positions[particle]; // Return the indexed entry from the particle coordinates to the caller.
    } // End the lookup after resolving the requested value or its failure path.

    private void ValidateParticle(int particle) // Check the supplied state or options before letting downstream operations use them.
    { // Check the preconditions handled by ValidateParticle.
        if ((uint)particle >= (uint)SwarmSize) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(particle)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up PsoTopologyContext.