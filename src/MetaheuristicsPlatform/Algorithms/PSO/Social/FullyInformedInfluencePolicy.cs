using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.PSO.Social; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Social namespace.

/// <summary>
/// Fully Informed Particle Swarm (FIPS) attraction structure.
/// Every topology-defined informer contributes its personal-best position.
/// </summary>
/// <remarks>
/// Reference:
/// R. Mendes, J. Kennedy, J. Neves,
/// "The Fully Informed Particle Swarm: Simpler, Maybe Better",
/// IEEE Transactions on Evolutionary Computation 8(3), 204-210, 2004.
/// DOI: 10.1109/TEVC.2004.826074.
///
/// The total acceleration coefficient is distributed uniformly among the
/// particle's informers. Independent random multipliers are sampled per
/// informer and dimension.
/// </remarks>
public sealed class FullyInformedInfluencePolicy : IPsoInfluencePolicy // Provide the IPsoInfluencePolicy contract through FullyInformedInfluencePolicy.
{ // Keep the implementation and owned state for FullyInformedInfluencePolicy within this type.
    /// <summary>Creates the policy with the supplied configuration.</summary>
    /// <param name="totalAccelerationCoefficient">Total acceleration assigned across informers.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public FullyInformedInfluencePolicy( // Creates the policy with the supplied configuration.
        double totalAccelerationCoefficient) // Total acceleration assigned across informers.
    { // Establish the initial state of FullyInformedInfluencePolicy.
        if (!double.IsFinite(totalAccelerationCoefficient) || // Reject the invalid input or state before the remaining operation can use it.
            totalAccelerationCoefficient < 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(totalAccelerationCoefficient)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        TotalAccelerationCoefficient = // Set the total acceleration coefficient for later work on this path.
            totalAccelerationCoefficient; // Use this value for the total acceleration coefficient update.
    } // Complete FullyInformedInfluencePolicy construction after its initialization steps.

    /// <summary>Total acceleration distributed across informers.</summary>
    public double TotalAccelerationCoefficient { get; } // Total acceleration distributed across informers.

    /// <summary>Metadata used to identify and classify the implementation.</summary>
    public PsoInfluenceDescriptor Descriptor { get; } = new() // Expose the descriptor through this member.
    { // Supply the configuration values before the constructed object is used.
        Id = "fips-equal-informer", // Set the id for later work on this path.
        Name = "Fully Informed Particle Swarm (FIPS)", // Set the constructed object's name before using it.
        UsesOwnPersonalBest = false, // Set the constructed object's uses own personal best before using it.
        UsesSingleNeighborhoodGuide = false, // Set the constructed object's uses single neighborhood guide before using it.
        UsesAllInformers = true, // Set the constructed object's uses all informers before using it.
        IsPublishedExactStructure = true, // Set the constructed object's is published exact structure before using it.
        Notes = "Equal coefficient allocation across topology-defined informers.", // Set the constructed object's notes before using it.
        References = new[] // Set the constructed object's references before using it.
        { // List the values in the order expected by the receiving operation.
            PsoSocialReferences.MendesKennedyNeves2004 // Set entry 0 in the ordered data supplied by this initializer.
        } // Keep the array entries together as one ordered input.
    }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Writes the social attraction contribution for a particle into caller-supplied storage.</summary>
    /// <param name="particle">Index of the particle being processed.</param>
    /// <param name="context">Search state used by this operation.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <param name="destination">Caller-owned buffer receiving the computed values.</param>
    public void ComputeAttraction( // Writes the social attraction contribution for a particle into caller-supplied storage.
        int particle, // Index of the particle being processed.
        PsoSocialContext context, // Search state used by this operation.
        IRandomSource random, // Run-owned random source available to the operation.
        Span<double> destination) // Caller-owned buffer receiving the computed values.
    { // Perform this calculation using local intermediate values.
        ArgumentNullException.ThrowIfNull(context); // Require the run state that accounts for evaluations and progress.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (destination.Length != context.Dimension) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                $"Expected destination dimension {context.Dimension}, " + // Include this value in the accumulated sum.
                $"received {destination.Length}.", // Include this value in the accumulated sum.
                nameof(destination)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        ReadOnlySpan<int> informers = // Keep the informers local to the operation that uses it below.
            context.Graph.GetNeighbors(particle); // Use the result of GetNeighbors as the informers for subsequent work.

        if (informers.IsEmpty) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                $"Particle {particle} has no informers."); // Report the diagnostic that identifies why this path cannot proceed.
        } // Continue into the operation only when the guard permits it.

        destination.Clear(); // Discard the previous contents before this storage is reused.

        double coefficientPerInformer = // Keep the coefficient per informer local to the operation that uses it below.
            TotalAccelerationCoefficient / informers.Length; // Provide the initial value for the coefficient per informer.

        ReadOnlySpan<double> current = // Compute the incumbent solution once for the operations that follow.
            context.GetPosition(particle); // Compute the incumbent solution using the operation and inputs below.

        foreach (int informer in informers) // Process each informer from the supplied sequence.
        { // Handle the current informer from the input sequence.
            ReadOnlySpan<double> informerBest = // Keep the informer best local to the operation that uses it below.
                context.GetPersonalBestPosition(informer); // Use the result of GetPersonalBestPosition as the informer best for subsequent work.

            for (int d = 0; d < destination.Length; d++) // Visit each element of destination in index order.
            { // Process the current item selected by the d index.
                destination[d] += // Accumulate the contribution in the selected entry of destination.
                    coefficientPerInformer * // Use the coefficient per informer as a factor in the product.
                    random.NextDouble() * // Draw the stochastic input from the current random source.
                    (informerBest[d] - current[d]); // Use this value as a factor in the product.
            } // Finish the current indexed update before advancing d.
        } // Finish the current informer before advancing the sequence.
    } // Complete the calculation before returning to the surrounding algorithm.
} // End the scope of the members that make up FullyInformedInfluencePolicy.