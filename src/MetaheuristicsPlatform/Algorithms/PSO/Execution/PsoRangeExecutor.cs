using System.Runtime.CompilerServices; // Bring the System.Runtime.CompilerServices contracts into scope for this file.

namespace MetaheuristicsPlatform.Algorithms.PSO.Execution; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Execution namespace.

/// <summary>
/// Executes independent particle work sequentially or in coarse contiguous ranges.
/// </summary>
public static class PsoRangeExecutor // Keep the state and operations for PsoRangeExecutor together.
{ // Keep the implementation and owned state for PsoRangeExecutor within this type.
    /// <summary>Runs the iteration operation for each particle using the selected execution policy.</summary>
    /// <param name="particleCount">The number of particles in the swarm.</param>
    /// <param name="dimension">The number of coordinates in each candidate.</param>
    /// <param name="options">The execution options that govern range dispatch.</param>
    /// <param name="action">The operation to invoke for each index in the range.</param>
    /// <param name="cancellationToken">Token the operation may observe for cancellation.</param>
    public static void ForParticles( // Runs the iteration operation for each particle using the selected execution policy.
        int particleCount, // The number of particles in the swarm.
        int dimension, // The number of coordinates in each candidate.
        PsoExecutionOptions options, // The execution options that govern range dispatch.
        PsoParticleRangeAction action, // The operation to invoke for each index in the range.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Limit intermediate state for ForParticles to the current operation.
        if (particleCount <= 0) // Handle the case where the number of particles in the swarm has no positive value.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(particleCount)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(dimension)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        ArgumentNullException.ThrowIfNull(options); // Require explicit execution settings for this operation.
        ArgumentNullException.ThrowIfNull(action); // Apply the ThrowIfNull guard before using the current inputs.

        if (!options.ShouldParallelize( // Handle the case rejected by the predicate.
                particleCount, // Pass the number of particles in the swarm to ShouldParallelize.
                dimension)) // Pass the number of decision coordinates to ShouldParallelize.
        { // Apply the case selected by the size of the inputs or current state.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.
            action(0, particleCount); // Perform the action operation before continuing with this path.
            return; // Exit this path before performing the remaining work of the operation.
        } // Finish processing the size-dependent case.

        ForParticlesParallel(particleCount, options, action, cancellationToken); // Perform the for particles parallel operation before continuing with this path.
    } // Return control to the caller after ForParticles completes.

    // Create the range closure only after the caller has selected parallel execution.
    private static void ForParticlesParallel( // Perform for particles parallel using the supplied inputs.
        int particleCount, // Use the number of particles in the swarm supplied by the caller.
        PsoExecutionOptions options, // Use the configured execution controls supplied by the caller.
        PsoParticleRangeAction action, // Receive the action through the PsoParticleRangeAction contract.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Limit intermediate state for ForParticlesParallel to the current operation.
        int maxWorkers = // Keep the max workers local to the operation that uses it below.
            options.MaxDegreeOfParallelism > 0 // Resolve max workers using the condition that selects the appropriate value.
                ? Math.Min( // Use this value when the preceding condition holds.
                    options.MaxDegreeOfParallelism, // Use this as the first value in the min comparison.
                    particleCount) // Pass the number of particles in the swarm to Min.
                : Math.Min( // Use this alternative when the preceding condition fails.
                    Environment.ProcessorCount, // Use this as the first value in the min comparison.
                    particleCount); // Pass the number of particles in the swarm to Min.

        int requestedRangeCount = // Track the requested range count separately from the candidate data.
            Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                particleCount, // Pass the number of particles in the swarm to Min.
                checked( // Compare against this second value before choosing the min.
                    maxWorkers * // Use the max workers as a factor in the product.
                    options.RangesPerWorker)); // Use this value as a factor in the product.

        int rangeSize = // Keep the range size local to the operation that uses it below.
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                1, // Use this as the first value in the max comparison.
                (particleCount + // Compare against this second value before choosing the max.
                    requestedRangeCount - 1) / // Include the requested range count in the accumulated sum.
                requestedRangeCount); // Use this denominator to scale the numerator.

        int actualRangeCount = // Track the actual range count separately from the candidate data.
            (particleCount + // Use this value as the numerator.
                rangeSize - 1) / // Include the range size in the accumulated sum.
            rangeSize; // Use this denominator to scale the numerator.

        var parallelOptions = // Keep the parallel options local to the operation that uses it below.
            new ParallelOptions // Construct the value used for parallel options before invoking its consumers.
            { // Supply the configuration values before the constructed object is used.
                CancellationToken = // Set the constructed object's cancellation token before using it.
                    cancellationToken, // Use this value for the cancellation token update.
                MaxDegreeOfParallelism = // Set the constructed object's max degree of parallelism before using it.
                    options.MaxDegreeOfParallelism // Use this value for the max degree of parallelism update.
            }; // Complete the initialized value before exposing it to subsequent work.

        // Integer range IDs avoid Partitioner<Tuple<int,int>> and per-range Tuple objects.
        Parallel.For( // Perform the for operation before continuing with this path.
            0, // Use this fixed numeric input at argument 1 of For.
            actualRangeCount, // Use the current actual range count for For.
            parallelOptions, // Supply parallelOptions as input 3 to For.
            rangeIndex => // Use the caller's range index to scope this operation.
            { // Keep the callback's work scoped to the current invocation.
                int start = // Keep the start local to the operation that uses it below.
                    rangeIndex * // Use the range index as a factor in the product.
                    rangeSize; // Use the range size as a factor in the product.

                int end = // Keep the end local to the operation that uses it below.
                    Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                        particleCount, // Pass the number of particles in the swarm to Min.
                        start + rangeSize); // Compare against this second value before choosing the min.

                action(start, end); // Perform the action operation before continuing with this path.
            }); // Finish supplying the callback before returning from the enclosing call.
    } // Return control to the caller after ForParticlesParallel completes.

    /// <summary>
    /// Tight sequential range helper used by kernels and benchmarks.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Tight sequential range helper used by kernels and benchmarks.
    public static void Sequential( // Perform sequential using the supplied inputs.
        int startInclusive, // Receive the start inclusive through the int contract.
        int endExclusive, // Receive the end exclusive through the int contract.
        Action<int> particleAction) // Receive the particle action through the Action<int> contract.
    { // Limit intermediate state for Sequential to the current operation.
        for (int particle = startInclusive; // Process the particle at the current swarm index.
             particle < endExclusive; // Keep this pass within the range ending at endExclusive.
             particle++) // Advance the index of the particle being processed after accounting for the current item.
        { // Process the current item selected by the particle index.
            particleAction(particle); // Perform the particle action operation before continuing with this path.
        } // Finish the current indexed update before advancing particle.
    } // Return control to the caller after Sequential completes.
} // End the scope of the members that make up PsoRangeExecutor.