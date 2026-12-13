using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.PSO.Social; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Social namespace.

/// <summary>
/// Generic weighted fully-informed attraction.
/// </summary>
/// <remarks>
/// This reusable mechanism is intentionally not named SFIPSO.
/// Exact SFIPSO requires additional population-state and topology-construction
/// mechanisms from Zhang &amp; Yi (2011).
/// </remarks>
public sealed class WeightedFullyInformedInfluencePolicy : IPsoInfluencePolicy // Provide the IPsoInfluencePolicy contract through WeightedFullyInformedInfluencePolicy.
{ // Keep the implementation and owned state for WeightedFullyInformedInfluencePolicy within this type.
    private readonly IInformerWeightProvider _weightProvider; // Keep the weight provider as state owned by this type.

    /// <summary>Creates the policy with the supplied configuration.</summary>
    /// <param name="totalAccelerationCoefficient">Total acceleration assigned across informers.</param>
    /// <param name="weightProvider">Component that supplies individual informer weights.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public WeightedFullyInformedInfluencePolicy( // Creates the policy with the supplied configuration.
        double totalAccelerationCoefficient, // Total acceleration assigned across informers.
        IInformerWeightProvider weightProvider) // Component that supplies individual informer weights.
    { // Establish the initial state of WeightedFullyInformedInfluencePolicy.
        if (!double.IsFinite(totalAccelerationCoefficient) || // Reject the invalid input or state before the remaining operation can use it.
            totalAccelerationCoefficient < 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(totalAccelerationCoefficient)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        TotalAccelerationCoefficient = // Set the total acceleration coefficient for later work on this path.
            totalAccelerationCoefficient; // Use this value for the total acceleration coefficient update.

        _weightProvider = weightProvider ?? // Set the weight provider for later work on this path.
            throw new ArgumentNullException( // Report the missing input before using it in this operation.
                nameof(weightProvider)); // Use the value computed by nameof as an input to ArgumentNullException.
    } // Complete WeightedFullyInformedInfluencePolicy construction after its initialization steps.

    /// <summary>Total acceleration distributed across informers.</summary>
    public double TotalAccelerationCoefficient { get; } // Total acceleration distributed across informers.

    /// <summary>Metadata used to identify and classify the implementation.</summary>
    public PsoInfluenceDescriptor Descriptor { get; } = new() // Expose the descriptor through this member.
    { // Supply the configuration values before the constructed object is used.
        Id = "weighted-fully-informed-generic", // Set the id for later work on this path.
        Name = "Weighted Fully Informed (Generic)", // Set the constructed object's name before using it.
        UsesOwnPersonalBest = false, // Set the constructed object's uses own personal best before using it.
        UsesSingleNeighborhoodGuide = false, // Set the constructed object's uses single neighborhood guide before using it.
        UsesAllInformers = true, // Set the constructed object's uses all informers before using it.
        IsPublishedExactStructure = false, // Set the constructed object's is published exact structure before using it.
        Notes = "Reusable weighted informer mechanism. Not the exact SFIPSO algorithm.", // Set the constructed object's notes before using it.
        References = new[] // Set the constructed object's references before using it.
        { // List the values in the order expected by the receiving operation.
            PsoSocialReferences.MendesKennedyNeves2004, // Set entry 0 in the ordered data supplied by this initializer.
            PsoSocialReferences.ZhangYi2011 // Set entry 1 in the ordered data supplied by this initializer.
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

        Span<double> weights = // Keep the weights local to the operation that uses it below.
            informers.Length <= 128 // Resolve the configured weight data using the condition that selects the appropriate value.
                ? stackalloc double[informers.Length] // Use this value when the preceding condition holds.
                : new double[informers.Length]; // Use this alternative when the preceding condition fails.

        _weightProvider.GetWeights( // Perform the get weights operation before continuing with this path.
            particle, // Pass the index of the particle being processed to GetWeights.
            context, // Pass the context carrying run state and services to GetWeights.
            informers, // Supply informers as input 3 to GetWeights.
            weights); // Pass the configured weight data to GetWeights.

        double totalWeight = 0.0; // Keep the total weight local to the operation that uses it below.

        for (int i = 0; i < weights.Length; i++) // Visit each element of weights in index order.
        { // Process the current item selected by the i index.
            double weight = weights[i]; // Read the configured weight data from the relevant indexed position.

            if (!double.IsFinite(weight) || // Reject the invalid input or state before the remaining operation can use it.
                weight < 0.0) // Allow this final alternative to satisfy the branch condition.
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Informer weights must be finite and non-negative."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Keep the validation failure inside the guard condition.

            totalWeight += weight; // Accumulate this contribution in the total weight.
        } // Finish the current indexed update before advancing i.

        if (!(totalWeight > 0.0) || // Reject the invalid input or state before the remaining operation can use it.
            !double.IsFinite(totalWeight)) // Allow this alternative condition to satisfy the check.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "At least one strictly positive finite informer weight is required."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Keep the validation failure inside the guard condition.

        destination.Clear(); // Discard the previous contents before this storage is reused.

        ReadOnlySpan<double> current = // Compute the incumbent solution once for the operations that follow.
            context.GetPosition(particle); // Compute the incumbent solution using the operation and inputs below.

        for (int informerIndex = 0; // Process the indexed range using informerIndex to select the current entry.
             informerIndex < informers.Length; // Keep this pass within the range ending at informers.Length.
             informerIndex++) // Advance the informer index before processing the next candidate.
        { // Process the current item selected by the informerIndex index.
            double normalizedCoefficient = // Keep the normalized coefficient local to the operation that uses it below.
                TotalAccelerationCoefficient * // Use the total acceleration coefficient as a factor in the product.
                (weights[informerIndex] / totalWeight); // Use this value as a factor in the product.

            if (normalizedCoefficient == 0.0) // Apply the case that requires these values to match.
            { // Exclude the current entry from the rest of this iteration.
                continue; // Leave this entry out of the remaining work for the current pass.
            } // Process only entries that survive this filter.

            ReadOnlySpan<double> informerBest = // Keep the informer best local to the operation that uses it below.
                context.GetPersonalBestPosition( // Compute informer best from the inputs supplied in the following call.
                    informers[informerIndex]); // Pass the selected entry from informers to GetPersonalBestPosition.

            for (int d = 0; // Process the indexed range using d to select the current entry.
                 d < destination.Length; // Keep this pass within the range ending at destination.Length.
                 d++) // Advance the traversal index only after processing the current entry.
            { // Process the current item selected by the d index.
                destination[d] += // Accumulate the contribution in the selected entry of destination.
                    normalizedCoefficient * // Use the normalized coefficient as a factor in the product.
                    random.NextDouble() * // Draw the stochastic input from the current random source.
                    (informerBest[d] - current[d]); // Use this value as a factor in the product.
            } // Finish the current indexed update before advancing d.
        } // Finish the current indexed update before advancing informerIndex.
    } // Complete the calculation before returning to the surrounding algorithm.
} // End the scope of the members that make up WeightedFullyInformedInfluencePolicy.