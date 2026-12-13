using System.Runtime.CompilerServices; // Bring the System.Runtime.CompilerServices contracts into scope for this file.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Graphs; // Bring the MetaheuristicsPlatform.Graphs contracts into scope for this file.

namespace MetaheuristicsPlatform.Algorithms.PSO.Social; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Social namespace.

/// <summary>
/// Borrowed read-only PSO state required by guide selection and influence policies.
/// Production execution uses flat particle-major buffers.
/// </summary>
public sealed class PsoSocialContext // Keep the state and operations for PsoSocialContext together.
{ // Keep the implementation and owned state for PsoSocialContext within this type.
    private readonly double[] _positions; // Keep the positions as state owned by this type.
    private readonly double[] _personalBestPositions; // Keep the personal best positions as state owned by this type.
    private readonly double[] _personalBestFitness; // Keep the personal best fitness as state owned by this type.

    /// <summary>
    /// Initializes a no-copy social view over flat particle-major buffers.
    /// </summary>
    public PsoSocialContext( // Initializes a no-copy social view over flat particle-major buffers.
        double[] positions, // Use the particle coordinates supplied by the caller.
        double[] personalBestPositions, // Receive the personal best positions through the double[] contract.
        double[] personalBestFitness, // Receive the personal best fitness through the double[] contract.
        int swarmSize, // Use the number of particles in the swarm supplied by the caller.
        int dimension, // Use the coordinate count of the representation processed by this operation.
        NeighborhoodGraph graph, // Receive the graph through the NeighborhoodGraph contract.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Establish the initial state of PsoSocialContext.
        _positions = positions ?? // Update the particle coordinates for the current search step.
            throw new ArgumentNullException(nameof(positions)); // Supply the fallback when the preferred value is unavailable.

        _personalBestPositions = // Set the personal best positions for later work on this path.
            personalBestPositions ?? // Compute the next personal best positions from the following expression.
            throw new ArgumentNullException( // Report the missing input before using it in this operation.
                nameof(personalBestPositions)); // Use the value computed by nameof as an input to ArgumentNullException.

        _personalBestFitness = // Set the personal best fitness for later work on this path.
            personalBestFitness ?? // Compute the next personal best fitness from the following expression.
            throw new ArgumentNullException( // Report the missing input before using it in this operation.
                nameof(personalBestFitness)); // Use the value computed by nameof as an input to ArgumentNullException.

        _graph = graph ?? // Set the graph for later work on this path.
            throw new ArgumentNullException(nameof(graph)); // Supply the fallback when the preferred value is unavailable.

        if (swarmSize <= 0) // Handle the case where the number of particles in the swarm has no positive value.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(swarmSize)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(dimension)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        int expectedVectorLength = // Keep the expected vector length local to the operation that uses it below.
            checked(swarmSize * dimension); // Provide the initial value for the expected vector length.

        if (_positions.Length != expectedVectorLength || // Reject the invalid input or state before the remaining operation can use it.
            _personalBestPositions.Length != // Evaluate the comparison used by this decision.
                expectedVectorLength || // Compare the preceding value against this reference.
            _personalBestFitness.Length != swarmSize || // Allow this condition as an alternative to the preceding predicate.
            graph.NodeCount != swarmSize) // Allow this final alternative to satisfy the branch condition.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Flat particle buffers, fitness buffer and graph dimensions must agree."); // Supply this fixed value at argument 1 of ArgumentException.
        } // Continue into the operation only when the guard permits it.

        SwarmSize = swarmSize; // Set the swarm size for later work on this path.
        Dimension = dimension; // Set the dimension for later work on this path.
        Sense = sense; // Set the sense for later work on this path.
    } // Complete PsoSocialContext construction after its initialization steps.

    /// <summary>
    /// Initializes a no-copy social view whose informer structure is implicit in
    /// a specialized fast path and therefore does not require a materialized graph.
    /// </summary>
    public PsoSocialContext( // Initialize a PsoSocialContext with the state supplied by its caller.
        double[] positions, // Use the particle coordinates supplied by the caller.
        double[] personalBestPositions, // Receive the personal best positions through the double[] contract.
        double[] personalBestFitness, // Receive the personal best fitness through the double[] contract.
        int swarmSize, // Use the number of particles in the swarm supplied by the caller.
        int dimension, // Use the coordinate count of the representation processed by this operation.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Establish the initial state of PsoSocialContext.
        _positions = positions ?? // Update the particle coordinates for the current search step.
            throw new ArgumentNullException(nameof(positions)); // Supply the fallback when the preferred value is unavailable.

        _personalBestPositions = // Set the personal best positions for later work on this path.
            personalBestPositions ?? // Compute the next personal best positions from the following expression.
            throw new ArgumentNullException( // Report the missing input before using it in this operation.
                nameof(personalBestPositions)); // Use the value computed by nameof as an input to ArgumentNullException.

        _personalBestFitness = // Set the personal best fitness for later work on this path.
            personalBestFitness ?? // Compute the next personal best fitness from the following expression.
            throw new ArgumentNullException( // Report the missing input before using it in this operation.
                nameof(personalBestFitness)); // Use the value computed by nameof as an input to ArgumentNullException.

        if (swarmSize <= 0) // Handle the case where the number of particles in the swarm has no positive value.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(swarmSize)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(dimension)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        int expectedVectorLength = // Keep the expected vector length local to the operation that uses it below.
            checked(swarmSize * dimension); // Provide the initial value for the expected vector length.

        if (_positions.Length != expectedVectorLength || // Reject the invalid input or state before the remaining operation can use it.
            _personalBestPositions.Length != expectedVectorLength || // Allow this condition as an alternative to the preceding predicate.
            _personalBestFitness.Length != swarmSize) // Allow this final alternative to satisfy the branch condition.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Flat particle buffers and fitness buffer dimensions must agree."); // Supply this fixed value at argument 1 of ArgumentException.
        } // Continue into the operation only when the guard permits it.

        SwarmSize = swarmSize; // Set the swarm size for later work on this path.
        Dimension = dimension; // Set the dimension for later work on this path.
        Sense = sense; // Set the sense for later work on this path.
        _graph = null; // Set the graph for later work on this path.
    } // Complete PsoSocialContext construction after its initialization steps.
    /// <summary>
    /// Compatibility constructor for tests and callers using jagged arrays.
    /// Arrays are flattened once. Production PSO execution should use the flat constructor.
    /// </summary>
    public PsoSocialContext( // Initialize a PsoSocialContext with the state supplied by its caller.
        IReadOnlyList<double[]> positions, // Use the particle coordinates supplied by the caller.
        IReadOnlyList<double[]> personalBestPositions, // Receive the personal best positions through the IReadOnlyList<double[]> contract.
        double[] personalBestFitness, // Receive the personal best fitness through the double[] contract.
        NeighborhoodGraph graph, // Receive the graph through the NeighborhoodGraph contract.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Establish the initial state of PsoSocialContext.
        ArgumentNullException.ThrowIfNull(positions); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull( // Apply the ThrowIfNull guard before using the current inputs.
            personalBestPositions); // Supply personalBestPositions as input 1 to ThrowIfNull.
        ArgumentNullException.ThrowIfNull( // Apply the ThrowIfNull guard before using the current inputs.
            personalBestFitness); // Supply personalBestFitness as input 1 to ThrowIfNull.
        ArgumentNullException.ThrowIfNull(graph); // Apply the ThrowIfNull guard before using the current inputs.

        if (positions.Count == 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "At least one particle is required.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(positions)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        if (positions.Count != // Reject the invalid input or state before the remaining operation can use it.
                personalBestPositions.Count || // Compare the preceding value against this reference.
            positions.Count != // Evaluate the comparison used by this decision.
                personalBestFitness.Length || // Compare the preceding value against this reference.
            positions.Count != graph.NodeCount) // Allow this final alternative to satisfy the branch condition.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Particle state lengths and graph node count must agree."); // Supply this fixed value at argument 1 of ArgumentException.
        } // Continue into the operation only when the guard permits it.

        double[] first = // Keep the first local to the operation that uses it below.
            positions[0] ?? // Provide the initial value for the first.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Position arrays cannot contain null.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(positions)); // Use the value computed by nameof as an input to ArgumentException.

        int dimension = first.Length; // Keep the dimension local to the operation that uses it below.

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Particle dimension must be strictly positive.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(positions)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        SwarmSize = positions.Count; // Set the swarm size for later work on this path.
        Dimension = dimension; // Set the dimension for later work on this path.
        Sense = sense; // Set the sense for later work on this path.
        _graph = graph; // Set the graph for later work on this path.

        int vectorLength = // Keep the vector length local to the operation that uses it below.
            checked(SwarmSize * Dimension); // Provide the initial value for the vector length.

        _positions = // Update the particle coordinates for the current search step.
            GC.AllocateUninitializedArray<double>( // Use the result of AllocateUninitializedArray to refresh the positions.
                vectorLength); // Supply vectorLength as input 1 to AllocateUninitializedArray.

        _personalBestPositions = // Replace the personal best positions with the value returned by AllocateUninitializedArray.
            GC.AllocateUninitializedArray<double>( // Use the result of AllocateUninitializedArray to refresh the personal best positions.
                vectorLength); // Supply vectorLength as input 1 to AllocateUninitializedArray.

        _personalBestFitness = // Set the personal best fitness for later work on this path.
            (double[])personalBestFitness.Clone(); // Use this value for the personal best fitness update.

        for (int particle = 0; // Process the particle at the current swarm index.
             particle < SwarmSize; // Keep this pass within the range ending at SwarmSize.
             particle++) // Advance the index of the particle being processed after accounting for the current item.
        { // Process the current item selected by the particle index.
            double[] position = // Keep the position local to the operation that uses it below.
                positions[particle] ?? // Provide the initial value for the position.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "Position arrays cannot contain null.", // Supply this fixed value at argument 1 of ArgumentException.
                    nameof(positions)); // Use the value computed by nameof as an input to ArgumentException.

            double[] personalBest = // Keep the personal best local to the operation that uses it below.
                personalBestPositions[particle] ?? // Provide the initial value for the personal best.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "Personal-best arrays cannot contain null.", // Supply this fixed value at argument 1 of ArgumentException.
                    nameof(personalBestPositions)); // Compute the particle's historical best state using the operation and inputs below.

            if (position.Length != Dimension || // Reject the invalid input or state before the remaining operation can use it.
                personalBest.Length != Dimension) // Allow this final alternative to satisfy the branch condition.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "All current and personal-best positions must share one dimension."); // Supply this fixed value at argument 1 of ArgumentException.
            } // Continue into the operation only when the guard permits it.

            position.CopyTo( // Transfer the values in source order into the selected destination.
                _positions, // Pass the particle coordinates to CopyTo.
                particle * Dimension); // Use the scaled result as input 2 to CopyTo.

            personalBest.CopyTo( // Transfer the values in source order into the selected destination.
                _personalBestPositions, // Write the copied values into this destination while preserving source order.
                particle * Dimension); // Use the scaled result as input 2 to CopyTo.
        } // Finish the current indexed update before advancing particle.
    } // Complete PsoSocialContext construction after its initialization steps.

    /// <summary>Number of particles represented by the swarm.</summary>
    public int SwarmSize { get; } // Number of particles represented by the swarm.
    /// <summary>Number of coordinates in the candidate representation.</summary>
    public int Dimension { get; } // Number of coordinates in the candidate representation.
    private NeighborhoodGraph? _graph; // Keep the graph as state owned by this type.

    /// <summary>
    /// Gets whether an explicit materialized neighborhood graph is available.
    /// </summary>
    public bool HasGraph => _graph is not null; // Expose the has graph through this member.

    /// <summary>
    /// Gets the explicit neighborhood graph.
    /// Fast paths with an implicit informer structure may intentionally omit it.
    /// </summary>
    public NeighborhoodGraph Graph => // Expose the graph through this member.
        _graph ?? // Resolve the value returned as the graph.
        throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
            "This PSO social context uses an implicit informer structure and has no materialized graph."); // Supply this fixed value at argument 1 of InvalidOperationException.

    /// <summary>Direction used to compare objective values.</summary>
    public OptimizationSense Sense { get; } // Direction used to compare objective values.

    /// <summary>Obtains the current position of a particle.</summary>
    /// <param name="particle">Index of the particle being processed.</param>
    /// <returns>The coordinates of the particle&apos;s current position.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Obtains the current position of a particle.
    public ReadOnlySpan<double> GetPosition( // Expose the result of get position through the ReadOnlySpan<double> contract.
        int particle) => // Index of the particle being processed.
        _positions.AsSpan( // Produce the result of GetPosition from this expression.
            Offset(particle), // Use the value computed by Offset as an input to AsSpan.
            Dimension); // Supply Dimension as input 2 to AsSpan.

    /// <summary>Obtains the personal-best position recorded for a particle.</summary>
    /// <param name="particle">Index of the particle being processed.</param>
    /// <returns>Coordinates of the particle&apos;s best-known position.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Obtains the personal-best position recorded for a particle.
    public ReadOnlySpan<double> // Complete the type arguments selected for ReadOnlySpan.
        GetPersonalBestPosition( // Expose the result of get personal best position through the ReadOnlySpan<double> contract.
            int particle) => // Index of the particle being processed.
        _personalBestPositions.AsSpan( // Produce the result of GetPersonalBestPosition from this expression.
            Offset(particle), // Use the value computed by Offset as an input to AsSpan.
            Dimension); // Supply Dimension as input 2 to AsSpan.

    /// <summary>Obtains the personal-best fitness recorded for a particle.</summary>
    /// <param name="particle">Index of the particle being processed.</param>
    /// <returns>Fitness of the particle&apos;s best-known position.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Obtains the personal-best fitness recorded for a particle.
    public double GetPersonalBestFitness( // Expose the result of get personal best fitness through the double contract.
        int particle) // Index of the particle being processed.
    { // Resolve the requested value from the available inputs and state.
        ValidateParticle(particle); // Check the preconditions enforced by ValidateParticle before continuing.
        return _personalBestFitness[particle]; // Return the result of this expression to the caller.
    } // End the lookup after resolving the requested value or its failure path.

    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Specify the runtime implementation policy for this operation.
    private int Offset(int particle) // Expose the result of offset through the int contract.
    { // Prepare the local state needed to produce the result of Offset.
        ValidateParticle(particle); // Check the preconditions enforced by ValidateParticle before continuing.
        return particle * Dimension; // Return the computed value without retaining local intermediate state.
    } // End Offset after resolving its result or failure path.

    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Specify the runtime implementation policy for this operation.
    private void ValidateParticle(int particle) // Perform validate particle using the supplied inputs.
    { // Check the preconditions handled by ValidateParticle.
        if ((uint)particle >= (uint)SwarmSize) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(particle)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up PsoSocialContext.