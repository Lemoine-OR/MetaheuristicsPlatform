using System.Runtime.CompilerServices; // Bring the System.Runtime.CompilerServices contracts into scope for this file.

namespace MetaheuristicsPlatform.Algorithms.PSO.State; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.State namespace.

/// <summary>
/// Flat, particle-major PSO state buffers.
/// Allocation occurs once when the swarm is created; particle views are zero-allocation spans.
/// </summary>
public sealed class PsoSwarmBuffers // Keep the state and operations for PsoSwarmBuffers together.
{ // Keep the implementation and owned state for PsoSwarmBuffers within this type.
    private readonly double[] _positions; // Keep the positions as state owned by this type.
    private readonly double[] _velocities; // Keep the velocities as state owned by this type.
    private readonly double[] _personalBestPositions; // Keep the personal best positions as state owned by this type.
    private readonly double[] _currentFitness; // Keep the current fitness as state owned by this type.
    private readonly double[] _personalBestFitness; // Keep the personal best fitness as state owned by this type.

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="swarmSize">Number of particles for which the component is configured.</param>
    /// <param name="dimension">Number of coordinates per solution or archived vector.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public PsoSwarmBuffers( // Initializes the component with the supplied settings.
        int swarmSize, // Number of particles for which the component is configured.
        int dimension) // Number of coordinates per solution or archived vector.
    { // Establish the initial state of PsoSwarmBuffers.
        if (swarmSize <= 0) // Handle the case where the number of particles in the swarm has no positive value.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(swarmSize)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(dimension)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        int vectorElementCount = // Track the vector element count separately from the candidate data.
            checked(swarmSize * dimension); // Provide the initial value for the vector element count.

        SwarmSize = swarmSize; // Set the swarm size for later work on this path.
        Dimension = dimension; // Set the dimension for later work on this path.

        _positions = // Update the particle coordinates for the current search step.
            GC.AllocateUninitializedArray<double>( // Use the result of AllocateUninitializedArray to refresh the positions.
                vectorElementCount); // Use the current vector element count for AllocateUninitializedArray.

        _velocities = // Update the particle velocity data for the current search step.
            GC.AllocateUninitializedArray<double>( // Use the result of AllocateUninitializedArray to refresh the velocities.
                vectorElementCount); // Use the current vector element count for AllocateUninitializedArray.

        _personalBestPositions = // Replace the personal best positions with the value returned by AllocateUninitializedArray.
            GC.AllocateUninitializedArray<double>( // Use the result of AllocateUninitializedArray to refresh the personal best positions.
                vectorElementCount); // Use the current vector element count for AllocateUninitializedArray.

        _currentFitness = // Update the current fitness for the current search step.
            GC.AllocateUninitializedArray<double>( // Use the result of AllocateUninitializedArray to refresh the current fitness.
                swarmSize); // Pass the number of particles in the swarm to AllocateUninitializedArray.

        _personalBestFitness = // Refresh the personal best fitness before downstream comparisons or updates.
            GC.AllocateUninitializedArray<double>( // Use the result of AllocateUninitializedArray to refresh the personal best fitness.
                swarmSize); // Pass the number of particles in the swarm to AllocateUninitializedArray.

        Array.Fill( // Initialize the selected region with a uniform value.
            _currentFitness, // Pass the current fitness to Fill.
            double.NaN); // Read the na n value for Fill.

        Array.Fill( // Initialize the selected region with a uniform value.
            _personalBestFitness, // Supply _personalBestFitness as input 1 to Fill.
            double.NaN); // Read the na n value for Fill.
    } // Complete PsoSwarmBuffers construction after its initialization steps.

    /// <summary>Number of particles represented by the swarm.</summary>
    public int SwarmSize { get; } // Number of particles represented by the swarm.
    /// <summary>Number of coordinates per solution.</summary>
    public int Dimension { get; } // Number of coordinates per solution.

    /// <summary>
    /// Borrowed flat position buffer. Particle i starts at i * Dimension.
    /// </summary>
    public double[] Positions => _positions; // Expose the positions through this member.

    /// <summary>Borrowed flat velocity buffer.</summary>
    public double[] Velocities => _velocities; // Borrowed flat velocity buffer.

    /// <summary>Borrowed flat personal-best-position buffer.</summary>
    public double[] PersonalBestPositions => // Expose the personal best positions through this member.
        _personalBestPositions; // Resolve the value returned as the personal best positions.

    /// <summary>Borrowed current-fitness buffer.</summary>
    public double[] CurrentFitness => // Expose the current fitness through this member.
        _currentFitness; // Resolve the value returned as the current fitness.

    /// <summary>Borrowed personal-best-fitness buffer.</summary>
    public double[] PersonalBestFitness => // Expose the personal best fitness through this member.
        _personalBestFitness; // Resolve the value returned as the personal best fitness.

    /// <summary>Obtains the current position of a particle.</summary>
    /// <param name="particle">Index of the particle being processed.</param>
    /// <returns>The coordinates of the particle&apos;s current position.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Obtains the current position of a particle.
    public Span<double> GetPosition(int particle) => // Expose the result of get position through the Span<double> contract.
        _positions.AsSpan( // Produce the result of GetPosition from this expression.
            Offset(particle), // Use the value computed by Offset as an input to AsSpan.
            Dimension); // Supply Dimension as input 2 to AsSpan.

    /// <summary>Exposes the velocity coordinates of a particle.</summary>
    /// <param name="particle">The zero-based index of the particle.</param>
    /// <returns>A writable view into the velocity buffer.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Exposes the velocity coordinates of a particle.
    public Span<double> GetVelocity(int particle) => // Expose the result of get velocity through the Span<double> contract.
        _velocities.AsSpan( // Produce the result of GetVelocity from this expression.
            Offset(particle), // Use the value computed by Offset as an input to AsSpan.
            Dimension); // Supply Dimension as input 2 to AsSpan.

    /// <summary>Obtains the personal-best position recorded for a particle.</summary>
    /// <param name="particle">Index of the particle being processed.</param>
    /// <returns>Coordinates of the particle&apos;s best-known position.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Obtains the personal-best position recorded for a particle.
    public Span<double> GetPersonalBestPosition( // Expose the result of get personal best position through the Span<double> contract.
        int particle) => // Index of the particle being processed.
        _personalBestPositions.AsSpan( // Produce the result of GetPersonalBestPosition from this expression.
            Offset(particle), // Use the value computed by Offset as an input to AsSpan.
            Dimension); // Supply Dimension as input 2 to AsSpan.

    /// <summary>Exposes the current coordinates of a particle.</summary>
    /// <param name="particle">The zero-based index of the particle.</param>
    /// <returns>A read-only view into the position buffer.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Exposes the current coordinates of a particle.
    public ReadOnlySpan<double> GetPositionReadOnly( // Expose the result of get position read only through the ReadOnlySpan<double> contract.
        int particle) => // The zero-based index of the particle.
        _positions.AsSpan( // Produce the result of GetPositionReadOnly from this expression.
            Offset(particle), // Use the value computed by Offset as an input to AsSpan.
            Dimension); // Supply Dimension as input 2 to AsSpan.

    /// <summary>Exposes the velocity coordinates of a particle without granting writes.</summary>
    /// <param name="particle">The zero-based index of the particle.</param>
    /// <returns>A read-only view into the velocity buffer.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Exposes the velocity coordinates of a particle without granting writes.
    public ReadOnlySpan<double> GetVelocityReadOnly( // Expose the result of get velocity read only through the ReadOnlySpan<double> contract.
        int particle) => // The zero-based index of the particle.
        _velocities.AsSpan( // Produce the result of GetVelocityReadOnly from this expression.
            Offset(particle), // Use the value computed by Offset as an input to AsSpan.
            Dimension); // Supply Dimension as input 2 to AsSpan.

    /// <summary>Exposes the best historical coordinates of a particle.</summary>
    /// <param name="particle">The zero-based index of the particle.</param>
    /// <returns>A read-only view into the personal-best buffer.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Exposes the best historical coordinates of a particle.
    public ReadOnlySpan<double> // Complete the type arguments selected for ReadOnlySpan.
        GetPersonalBestPositionReadOnly( // Expose the result of get personal best position read only through the ReadOnlySpan<double> contract.
            int particle) => // The zero-based index of the particle.
        _personalBestPositions.AsSpan( // Produce the result of GetPersonalBestPositionReadOnly from this expression.
            Offset(particle), // Use the value computed by Offset as an input to AsSpan.
            Dimension); // Supply Dimension as input 2 to AsSpan.

    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Specify the runtime implementation policy for this operation.
    private int Offset(int particle) // Expose the result of offset through the int contract.
    { // Prepare the local state needed to produce the result of Offset.
        if ((uint)particle >= (uint)SwarmSize) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(particle)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        return particle * Dimension; // Return the computed value without retaining local intermediate state.
    } // End Offset after resolving its result or failure path.
} // End the scope of the members that make up PsoSwarmBuffers.