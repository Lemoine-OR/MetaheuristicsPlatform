using MetaheuristicsPlatform.Algorithms.DE.Random; // Bring the MetaheuristicsPlatform.Algorithms.DE.Random contracts into scope for this file.

namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep adaptive differential evolution variants with their parameter policies.

/// <summary>
/// JADE parameter adaptation of Zhang and Sanderson (2009).
/// </summary>
/// <remarks>
/// For each target:
/// CR_i ~ Normal(mu_CR, sigma), clipped to [0,1].
/// F_i  ~ Cauchy(mu_F, sigma), resampled while &lt;= 0 and capped at 1.
///
/// After selection:
/// mu_CR = (1-c) mu_CR + c mean_A(S_CR)
/// mu_F  = (1-c) mu_F  + c mean_L(S_F)
///
/// DOI: 10.1109/TEVC.2009.2014613.
/// </remarks>
public sealed class JadeParameterAdaptationPolicy : // Keep the state and operations for JadeParameterAdaptationPolicy together.
    IDeParameterAdaptationPolicy // Provide the IDeParameterAdaptationPolicy contract through this implementation.
{ // Keep the implementation and owned state for JadeParameterAdaptationPolicy within this type.
    /// <summary>Creates the policy with the supplied configuration.</summary>
    /// <param name="initialMeanDifferentialWeight">Starting mean of the adaptive differential-weight distribution.</param>
    /// <param name="initialMeanCrossoverProbability">Starting mean of the adaptive crossover distribution.</param>
    /// <param name="adaptationRate">Weight given to observed feedback in the adaptation update.</param>
    /// <param name="distributionScale">Scale of the sampling distribution used by the policy.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public JadeParameterAdaptationPolicy( // Creates the policy with the supplied configuration.
        double initialMeanDifferentialWeight = 0.5, // Starting mean of the adaptive differential-weight distribution.
        double initialMeanCrossoverProbability = 0.5, // Starting mean of the adaptive crossover distribution.
        double adaptationRate = 0.1, // Weight given to observed feedback in the adaptation update.
        double distributionScale = 0.1) // Scale of the sampling distribution used by the policy.
    { // Establish the initial state of JadeParameterAdaptationPolicy.
        ValidateUnitInterval( // Check the preconditions enforced by ValidateUnitInterval before continuing.
            initialMeanDifferentialWeight, // Supply initialMeanDifferentialWeight as input 1 to ValidateUnitInterval.
            nameof(initialMeanDifferentialWeight)); // Use the value computed by nameof as an input to ValidateUnitInterval.

        ValidateUnitInterval( // Check the preconditions enforced by ValidateUnitInterval before continuing.
            initialMeanCrossoverProbability, // Supply initialMeanCrossoverProbability as input 1 to ValidateUnitInterval.
            nameof(initialMeanCrossoverProbability)); // Use the value computed by nameof as an input to ValidateUnitInterval.

        if (initialMeanDifferentialWeight <= 0.0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(initialMeanDifferentialWeight)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(adaptationRate) || // Reject the invalid input or state before the remaining operation can use it.
            adaptationRate <= 0.0 || // Allow this condition as an alternative to the preceding predicate.
            adaptationRate > 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(adaptationRate)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(distributionScale) || // Reject the invalid input or state before the remaining operation can use it.
            distributionScale <= 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(distributionScale)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        MeanDifferentialWeight = // Set the mean differential weight for later work on this path.
            initialMeanDifferentialWeight; // Use this value for the mean differential weight update.

        MeanCrossoverProbability = // Set the mean crossover probability for later work on this path.
            initialMeanCrossoverProbability; // Use this value for the mean crossover probability update.

        AdaptationRate = // Set the adaptation rate for later work on this path.
            adaptationRate; // Use this value for the adaptation rate update.

        DistributionScale = // Set the distribution scale for later work on this path.
            distributionScale; // Use this value for the distribution scale update.
    } // Complete JadeParameterAdaptationPolicy construction after its initialization steps.

    /// <summary>Gets the stable identifier of the adaptation policy.</summary>
    public string Id => // Expose the id through this member.
        "jade-zhang-sanderson-2009"; // Resolve the value returned as the id.

    /// <summary>Gets the adaptation strategy category.</summary>
    public DeParameterAdaptationKind Kind => // Expose the kind through this member.
        DeParameterAdaptationKind.CurrentSuccessMean; // Resolve the value returned as the kind.

    /// <summary>Mean differential weight recorded for the current population or memory.</summary>
    public double MeanDifferentialWeight { get; private set; } // Mean differential weight recorded for the current population or memory.

    /// <summary>Mean crossover probability recorded for the current population or memory.</summary>
    public double MeanCrossoverProbability { get; private set; } // Mean crossover probability recorded for the current population or memory.

    /// <summary>The fraction of the learned value incorporated at each adaptation.</summary>
    public double AdaptationRate { get; } // The fraction of the learned value incorporated at each adaptation.

    /// <summary>Scale of the configured sampling distribution.</summary>
    public double DistributionScale { get; } // Scale of the configured sampling distribution.

    /// <summary>Initializes adaptation for a new run.</summary>
    /// <param name="buffers">Workspace for target-specific control parameters.</param>
    /// <param name="activePopulationSize">Number of active targets when the run starts.</param>
    public void Initialize( // Initializes adaptation for a new run.
        DeParameterBuffers buffers, // Workspace for target-specific control parameters.
        int activePopulationSize) // Number of active targets when the run starts.
    { // Prepare the state consumed by the first search update.
        ArgumentNullException.ThrowIfNull(buffers); // Apply the ThrowIfNull guard before using the current inputs.

        ValidateActivePopulation( // Check that the current generation has enough active candidates for its operators.
            buffers, // Pass the search workspace to ValidateActivePopulation.
            activePopulationSize); // Use the current active population size for ValidateActivePopulation.

        var initial = // Keep the initial local to the operation that uses it below.
            new DeControlParameters( // Construct the value used for initial before invoking its consumers.
                MeanDifferentialWeight, // Supply MeanDifferentialWeight as input 1 to DeControlParameters.
                MeanCrossoverProbability); // Supply MeanCrossoverProbability as input 2 to DeControlParameters.

        for (int target = 0; // Process one target candidate per pass of this generation loop.
             target < activePopulationSize; // Keep this pass within the range ending at activePopulationSize.
             target++) // Advance the target candidate index after accounting for the current item.
        { // Process the current item selected by the target index.
            buffers.SetParent( // Perform the set parent operation before continuing with this path.
                target, // Pass the target candidate index to SetParent.
                in initial); // Pass initial by read-only reference to SetParent.

            buffers.SetTrial( // Write the proposed candidate into trial storage before comparing it with its parent.
                target, // Pass the target candidate index to SetTrial.
                in initial); // Pass initial by read-only reference to SetTrial.
        } // Finish the current indexed update before advancing target.
    } // End initialization after setting up the initial search state.

    /// <summary>Prepares control parameters for the active targets of the upcoming generation.</summary>
    /// <param name="context">Generation state used by the adaptation policy.</param>
    /// <param name="buffers">Workspace receiving the control parameters.</param>
    /// <param name="randomStreams">Target-owned random streams available to the policy.</param>
    public void PrepareGeneration( // Prepares control parameters for the active targets of the upcoming generation.
        in DeGenerationAdaptationContext context, // Generation state used by the adaptation policy.
        DeParameterBuffers buffers, // Workspace receiving the control parameters.
        DeTargetRandomStreams randomStreams) // Target-owned random streams available to the policy.
    { // Limit intermediate state for PrepareGeneration to the current operation.
        ArgumentNullException.ThrowIfNull(buffers); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(randomStreams); // Apply the ThrowIfNull guard before using the current inputs.

        ValidateActivePopulation( // Check that the current generation has enough active candidates for its operators.
            buffers, // Pass the search workspace to ValidateActivePopulation.
            context.ActivePopulationSize); // Use context's active population size as an input to ValidateActivePopulation.

        for (int target = 0; // Process one target candidate per pass of this generation loop.
             target < context.ActivePopulationSize; // Keep this pass within the range ending at context.ActivePopulationSize.
             target++) // Advance the target candidate index after accounting for the current item.
        { // Process the current item selected by the target index.
            var random = // Compute the caller's random stream once for the operations that follow.
                randomStreams.Get(target); // Compute the caller's random stream using the operation and inputs below.

            double cr = // Keep the cr local to the operation that uses it below.
                Math.Clamp( // Project the value into the lower and upper limits supplied below.
                    DeRandomDistributions.SampleNormal( // Project this proposed value into the permitted interval.
                        random, // Continue sampling from the stream supplied by the caller.
                        MeanCrossoverProbability, // Supply MeanCrossoverProbability as input 2 to SampleNormal.
                        DistributionScale), // Supply DistributionScale as input 3 to SampleNormal.
                    0.0, // Supply the smallest value admitted by the projection.
                    1.0); // Supply the largest value admitted by the projection.

            double f; // Reserve the local f for the value established below.

            do // Run the search or sampling step once before checking whether it must repeat.
            { // Attempt the work before checking whether another pass is needed.
                f = // Replace the f with the value returned by SampleCauchy.
                    DeRandomDistributions.SampleCauchy( // Use the result of SampleCauchy to refresh the f.
                        random, // Continue sampling from the stream supplied by the caller.
                        MeanDifferentialWeight, // Supply MeanDifferentialWeight as input 2 to SampleCauchy.
                        DistributionScale); // Supply DistributionScale as input 3 to SampleCauchy.
            } // Evaluate the continuation rule after completing this attempt.
            while (f <= 0.0 || // Use the condition to decide whether to repeat after the completed pass.
                   double.IsNaN(f)); // Allow this alternative condition to satisfy the check.

            if (f > 1.0 || // Take this branch when any of the stated alternatives holds.
                double.IsPositiveInfinity(f)) // Allow this alternative condition to satisfy the check.
            { // Keep the work that depends on this condition within the guarded path.
                f = 1.0; // Set the f for later work on this path.
            } // Rejoin the enclosing operation after handling this condition.

            var trial = // Keep the trial local to the operation that uses it below.
                new DeControlParameters( // Construct the value used for the proposed trial representation before invoking its consumers.
                    f, // Supply f as input 1 to DeControlParameters.
                    cr); // Supply cr as input 2 to DeControlParameters.

            buffers.SetTrial( // Write the proposed candidate into trial storage before comparing it with its parent.
                target, // Pass the target candidate index to SetTrial.
                in trial); // Pass the proposed trial representation to SetTrial.
        } // Finish the current indexed update before advancing target.
    } // Return control to the caller after PrepareGeneration completes.

    /// <summary>Consumes selection feedback after a generation finishes.</summary>
    /// <param name="context">State of the completed generation.</param>
    /// <param name="buffers">Control-parameter workspace associated with this run.</param>
    /// <param name="feedback">Selection feedback for the processed targets.</param>
    public void CompleteGeneration( // Consumes selection feedback after a generation finishes.
        in DeGenerationAdaptationContext context, // State of the completed generation.
        DeParameterBuffers buffers, // Control-parameter workspace associated with this run.
        ReadOnlySpan<DeSelectionFeedback> feedback) // Selection feedback for the processed targets.
    { // Resolve the final state and accounting for this operation.
        ArgumentNullException.ThrowIfNull(buffers); // Apply the ThrowIfNull guard before using the current inputs.

        ValidateActivePopulation( // Check that the current generation has enough active candidates for its operators.
            buffers, // Pass the search workspace to ValidateActivePopulation.
            context.ActivePopulationSize); // Use context's active population size as an input to ValidateActivePopulation.

        if (feedback.Length != // Reject the invalid input or state before the remaining operation can use it.
            context.ActivePopulationSize) // Compare the preceding value against this reference.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Feedback length must match the active population size.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(feedback)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        int successes = 0; // Keep the successes local to the operation that uses it below.
        double sumCr = 0.0; // Keep the sum cr local to the operation that uses it below.
        double sumF = 0.0; // Keep the sum f local to the operation that uses it below.
        double sumFSquared = 0.0; // Keep the sum fsquared local to the operation that uses it below.

        for (int target = 0; // Process one target candidate per pass of this generation loop.
             target < feedback.Length; // Keep this pass within the range ending at feedback.Length.
             target++) // Advance the target candidate index after accounting for the current item.
        { // Process the current item selected by the target index.
            ref readonly DeSelectionFeedback item = // Keep the item local to the operation that uses it below.
                ref feedback[target]; // Provide the initial value for the item.

            if (item.TargetIndex != target) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "Selection feedback must be ordered by target index.", // Supply this fixed value at argument 1 of ArgumentException.
                    nameof(feedback)); // Use the value computed by nameof as an input to ArgumentException.
            } // Continue into the operation only when the guard permits it.

            if (!item.Accepted) // Handle the case rejected by the predicate.
            { // Exclude the current entry from the rest of this iteration.
                continue; // Leave this entry out of the remaining work for the current pass.
            } // Process only entries that survive this filter.

            DeControlParameters successful = // Keep the successful local to the operation that uses it below.
                buffers.GetTrial( // Compute successful from the inputs supplied in the following call.
                    target); // Pass the target candidate index to GetTrial.

            successes++; // Advance the successes after processing the current value.

            sumCr += // Accumulate this contribution in the sum cr.
                successful.CrossoverProbability; // Use this value for the sum cr update.

            sumF += // Accumulate this contribution in the sum f.
                successful.DifferentialWeight; // Use this value for the sum f update.

            sumFSquared += // Accumulate this contribution in the sum fsquared.
                successful.DifferentialWeight * // Use this value as a factor in the product.
                successful.DifferentialWeight; // Use this value as a factor in the product.
        } // Finish the current indexed update before advancing target.

        if (successes == 0) // Apply the case that requires these values to match.
        { // Resolve this case immediately instead of running the rest of the operation.
            return; // Exit this path before performing the remaining work of the operation.
        } // Continue into the remaining work only when this early-return condition does not hold.

        double arithmeticMeanCr = // Keep the arithmetic mean cr local to the operation that uses it below.
            sumCr / successes; // Provide the initial value for the arithmetic mean cr.

        double lehmerMeanF = // Keep the lehmer mean f local to the operation that uses it below.
            sumFSquared / sumF; // Provide the initial value for the lehmer mean f.

        MeanCrossoverProbability = // Set the mean crossover probability for later work on this path.
            (1.0 - AdaptationRate) * // Use this value as a factor in the product.
                MeanCrossoverProbability + // Use the mean crossover probability as a factor in the product.
            AdaptationRate * // Use the adaptation rate as a factor in the product.
                arithmeticMeanCr; // Use the arithmetic mean cr as a factor in the product.

        MeanDifferentialWeight = // Set the mean differential weight for later work on this path.
            (1.0 - AdaptationRate) * // Use this value as a factor in the product.
                MeanDifferentialWeight + // Use the mean differential weight as a factor in the product.
            AdaptationRate * // Use the adaptation rate as a factor in the product.
                lehmerMeanF; // Use the lehmer mean f as a factor in the product.
    } // Finish publication of this operation's outcome.

    private static void ValidateUnitInterval( // Check the supplied state or options before letting downstream operations use them.
        double value, // Receive the value through the double contract.
        string parameterName) // Receive the parameter name through the string contract.
    { // Check the preconditions handled by ValidateUnitInterval.
        if (!double.IsFinite(value) || // Reject the invalid input or state before the remaining operation can use it.
            value < 0.0 || // Allow this condition as an alternative to the preceding predicate.
            value > 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                parameterName); // Supply parameterName as input 1 to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.
    } // Return normally once the applicable validation checks have passed.

    private static void ValidateActivePopulation( // Check the supplied state or options before letting downstream operations use them.
        DeParameterBuffers buffers, // Use the search workspace supplied by the caller.
        int activePopulationSize) // Use the caller's active population size to scope this operation.
    { // Check the preconditions handled by ValidateActivePopulation.
        if (activePopulationSize <= 0 || // Reject the invalid input or state before the remaining operation can use it.
            activePopulationSize > buffers.Capacity) // Allow this final alternative to satisfy the branch condition.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(activePopulationSize)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up JadeParameterAdaptationPolicy.