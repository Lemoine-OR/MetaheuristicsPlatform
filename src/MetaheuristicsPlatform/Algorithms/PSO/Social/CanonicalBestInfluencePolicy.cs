using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.PSO.Social; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Social namespace.

/// <summary>
/// Classical stochastic cognitive + best-neighborhood attraction.
/// </summary>
public sealed class CanonicalBestInfluencePolicy : IPsoInfluencePolicy // Provide the IPsoInfluencePolicy contract through CanonicalBestInfluencePolicy.
{ // Keep the implementation and owned state for CanonicalBestInfluencePolicy within this type.
    /// <summary>Creates the policy with the supplied configuration.</summary>
    /// <param name="cognitiveCoefficient">Acceleration coefficient toward the particle&apos;s personal best.</param>
    /// <param name="socialCoefficient">Acceleration coefficient toward the social guide.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public CanonicalBestInfluencePolicy( // Creates the policy with the supplied configuration.
        double cognitiveCoefficient, // Acceleration coefficient toward the particle's personal best.
        double socialCoefficient) // Acceleration coefficient toward the social guide.
    { // Establish the initial state of CanonicalBestInfluencePolicy.
        if (!double.IsFinite(cognitiveCoefficient) || // Reject the invalid input or state before the remaining operation can use it.
            cognitiveCoefficient < 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(cognitiveCoefficient)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(socialCoefficient) || // Reject the invalid input or state before the remaining operation can use it.
            socialCoefficient < 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(socialCoefficient)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        CognitiveCoefficient = cognitiveCoefficient; // Set the cognitive coefficient for later work on this path.
        SocialCoefficient = socialCoefficient; // Set the social coefficient for later work on this path.
    } // Complete CanonicalBestInfluencePolicy construction after its initialization steps.

    /// <summary>The weight of a particle&apos;s attraction to its own best position.</summary>
    public double CognitiveCoefficient { get; } // The weight of a particle's attraction to its own best position.
    /// <summary>Weight applied to the social contribution in a particle&apos;s update.</summary>
    public double SocialCoefficient { get; } // Weight applied to the social contribution in a particle's update.

    /// <summary>Metadata used to identify and classify the implementation.</summary>
    public PsoInfluenceDescriptor Descriptor { get; } = new() // Expose the descriptor through this member.
    { // Supply the configuration values before the constructed object is used.
        Id = "canonical-best-neighborhood", // Set the id for later work on this path.
        Name = "Canonical Cognitive + Best-Neighborhood Influence", // Set the constructed object's name before using it.
        UsesOwnPersonalBest = true, // Set the constructed object's uses own personal best before using it.
        UsesSingleNeighborhoodGuide = true, // Set the constructed object's uses single neighborhood guide before using it.
        UsesAllInformers = false, // Set the constructed object's uses all informers before using it.
        IsPublishedExactStructure = true, // Set the constructed object's is published exact structure before using it.
        References = new[] // Set the constructed object's references before using it.
        { // List the values in the order expected by the receiving operation.
            PsoSocialReferences.KennedyEberhart1995, // Set entry 0 in the ordered data supplied by this initializer.
            PsoSocialReferences.ClercKennedy2002 // Set entry 1 in the ordered data supplied by this initializer.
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

        ReadOnlySpan<double> current = // Compute the incumbent solution once for the operations that follow.
            context.GetPosition(particle); // Compute the incumbent solution using the operation and inputs below.

        ReadOnlySpan<double> personalBest = // Compute the particle's historical best state once for the operations that follow.
            context.GetPersonalBestPosition(particle); // Compute the particle's historical best state using the operation and inputs below.

        int guide = // Keep the guide local to the operation that uses it below.
            BestNeighborhoodGuideSelector.Select( // Compute guide from the inputs supplied in the following call.
                particle, // Use the index of the particle being processed when determining the next selection.
                context); // Use the context carrying run state and services when determining the next selection.

        ReadOnlySpan<double> guideBest = // Keep the guide best local to the operation that uses it below.
            context.GetPersonalBestPosition(guide); // Use the result of GetPersonalBestPosition as the guide best for subsequent work.

        for (int d = 0; d < destination.Length; d++) // Visit each element of destination in index order.
        { // Process the current item selected by the d index.
            double cognitive = // Keep the cognitive local to the operation that uses it below.
                CognitiveCoefficient * // Use the cognitive coefficient as a factor in the product.
                random.NextDouble() * // Draw the stochastic input from the current random source.
                (personalBest[d] - current[d]); // Use this value as a factor in the product.

            double social = // Keep the social local to the operation that uses it below.
                SocialCoefficient * // Use the social coefficient as a factor in the product.
                random.NextDouble() * // Draw the stochastic input from the current random source.
                (guideBest[d] - current[d]); // Use this value as a factor in the product.

            destination[d] = cognitive + social; // Store this step's value in the selected entry of destination.
        } // Finish the current indexed update before advancing d.
    } // Complete the calculation before returning to the surrounding algorithm.
} // End the scope of the members that make up CanonicalBestInfluencePolicy.