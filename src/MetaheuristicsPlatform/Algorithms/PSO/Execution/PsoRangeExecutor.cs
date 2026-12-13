using System.Runtime.CompilerServices;

namespace MetaheuristicsPlatform.Algorithms.PSO.Execution;

/// <summary>
/// Executes independent particle work sequentially or in coarse contiguous ranges.
/// </summary>
public static class PsoRangeExecutor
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
                nameof(particleCount));
        } // Continue into the operation only when the guard permits it.

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(dimension));
        } // Continue into the operation only when the guard permits it.

        ArgumentNullException.ThrowIfNull(options); // Require explicit execution settings for this operation.
        ArgumentNullException.ThrowIfNull(action);

        if (!options.ShouldParallelize(
                particleCount, // Pass the number of particles in the swarm to ShouldParallelize.
                dimension)) // Pass the number of decision coordinates to ShouldParallelize.
        { // Apply the case selected by the size of the inputs or current state.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.
            action(0, particleCount);
            return; // Exit this path before performing the remaining work of the operation.
        } // Finish processing the size-dependent case.

        ForParticlesParallel(particleCount, options, action, cancellationToken);
    } // Return control to the caller after ForParticles completes.

    // Create the range closure only after the caller has selected parallel execution.
    private static void ForParticlesParallel(
        int particleCount, // Use the number of particles in the swarm supplied by the caller.
        PsoExecutionOptions options, // Use the configured execution controls supplied by the caller.
        PsoParticleRangeAction action,
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Limit intermediate state for ForParticlesParallel to the current operation.
        int maxWorkers =
            options.MaxDegreeOfParallelism > 0 // Resolve max workers using the condition that selects the appropriate value.
                ? Math.Min(
                    options.MaxDegreeOfParallelism, // Use this as the first value in the min comparison.
                    particleCount) // Pass the number of particles in the swarm to Min.
                : Math.Min(
                    Environment.ProcessorCount, // Use this as the first value in the min comparison.
                    particleCount); // Pass the number of particles in the swarm to Min.

        int requestedRangeCount = // Track the requested range count separately from the candidate data.
            Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                particleCount, // Pass the number of particles in the swarm to Min.
                checked( // Compare against this second value before choosing the min.
                    maxWorkers *
                    options.RangesPerWorker));

        int rangeSize =
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                1, // Use this as the first value in the max comparison.
                (particleCount + // Compare against this second value before choosing the max.
                    requestedRangeCount - 1) /
                requestedRangeCount);

        int actualRangeCount = // Track the actual range count separately from the candidate data.
            (particleCount +
                rangeSize - 1) /
            rangeSize;

        var parallelOptions =
            new ParallelOptions // Construct the value used for parallel options before invoking its consumers.
            { // Supply the configuration values before the constructed object is used.
                CancellationToken = // Set the constructed object's cancellation token before using it.
                    cancellationToken,
                MaxDegreeOfParallelism = // Set the constructed object's max degree of parallelism before using it.
                    options.MaxDegreeOfParallelism
            }; // Complete the initialized value before exposing it to subsequent work.

        // Integer range IDs avoid Partitioner<Tuple<int,int>> and per-range Tuple objects.
        Parallel.For(
            0,
            actualRangeCount, // Use the current actual range count for For.
            parallelOptions,
            rangeIndex => // Use the caller's range index to scope this operation.
            { // Keep the callback's work scoped to the current invocation.
                int start =
                    rangeIndex *
                    rangeSize;

                int end =
                    Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                        particleCount, // Pass the number of particles in the swarm to Min.
                        start + rangeSize); // Compare against this second value before choosing the min.

                action(start, end);
            });
    } // Return control to the caller after ForParticlesParallel completes.

    /// <summary>
    /// Tight sequential range helper used by kernels and benchmarks.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Tight sequential range helper used by kernels and benchmarks.
    public static void Sequential(
        int startInclusive,
        int endExclusive,
        Action<int> particleAction)
    { // Limit intermediate state for Sequential to the current operation.
        for (int particle = startInclusive; // Process the particle at the current swarm index.
             particle < endExclusive; // Keep this pass within the range ending at endExclusive.
             particle++) // Advance the index of the particle being processed after accounting for the current item.
        { // Process the current item selected by the particle index.
            particleAction(particle);
        } // Finish the current indexed update before advancing particle.
    } // Return control to the caller after Sequential completes.
} // End the scope of the members that make up PsoRangeExecutor.