using MetaheuristicsPlatform.Algorithms.DE.Random; // Bring the MetaheuristicsPlatform.Algorithms.DE.Random contracts into scope for this file.

namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep adaptive differential evolution variants with their parameter policies.

/// <summary>
/// SHADE 1.1 success-history parameter adaptation used by L-SHADE.
/// </summary>
/// <remarks>
/// Both successful CR and F values use improvement-weighted Lehmer means.
/// M_CR also supports the terminal value described in SHADE 1.1.
///
/// DOI: 10.1109/CEC.2014.6900380.
/// </remarks>
public sealed class LShadeParameterAdaptationPolicy : // Keep the state and operations for LShadeParameterAdaptationPolicy together.
    IDeParameterAdaptationPolicy // Provide the IDeParameterAdaptationPolicy contract through this implementation.
{ // Keep the implementation and owned state for LShadeParameterAdaptationPolicy within this type.
    private readonly LShadeSuccessHistoryMemory _memory; // Keep the memory as state owned by this type.

    /// <summary>Creates the policy with the supplied configuration.</summary>
    /// <param name="memorySize">Number of entries in the adaptation memory.</param>
    /// <param name="initialMemoryValue">Value assigned to the adaptation memory before any feedback.</param>
    /// <param name="distributionScale">Scale of the sampling distribution used by the policy.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public LShadeParameterAdaptationPolicy( // Creates the policy with the supplied configuration.
        int memorySize = 6, // Number of entries in the adaptation memory.
        double initialMemoryValue = 0.5, // Value assigned to the adaptation memory before any feedback.
        double distributionScale = 0.1) // Scale of the sampling distribution used by the policy.
    { // Establish the initial state of LShadeParameterAdaptationPolicy.
        if (!double.IsFinite(distributionScale) || // Reject the invalid input or state before the remaining operation can use it.
            distributionScale <= 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(distributionScale)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        _memory = // Set the memory for later work on this path.
            new LShadeSuccessHistoryMemory( // Use this value for the memory update.
                memorySize, // Use the current memory size for LShadeSuccessHistoryMemory.
                initialMemoryValue); // Supply initialMemoryValue as input 2 to LShadeSuccessHistoryMemory.

        DistributionScale = // Set the distribution scale for later work on this path.
            distributionScale; // Use this value for the distribution scale update.
    } // Complete LShadeParameterAdaptationPolicy construction after its initialization steps.

    /// <summary>Gets the stable identifier of the adaptation policy.</summary>
    public string Id => // Expose the id through this member.
        "lshade-success-history-2014"; // Resolve the value returned as the id.

    /// <summary>Gets the adaptation strategy category.</summary>
    public DeParameterAdaptationKind Kind => // Expose the kind through this member.
        DeParameterAdaptationKind.SuccessHistory; // Resolve the value returned as the kind.

    /// <summary>Number of entries in the adaptation memory.</summary>
    public int MemorySize => // Expose the memory size through this member.
        _memory.Capacity; // Resolve the value returned as the memory size.

    /// <summary>Current index in the adaptation memory.</summary>
    public int MemoryPosition => // Expose the memory position through this member.
        _memory.Position; // Resolve the value returned as the memory position.

    /// <summary>Scale of the configured sampling distribution.</summary>
    public double DistributionScale { get; } // Scale of the configured sampling distribution.

    /// <summary>The success-history memory used to sample control parameters.</summary>
    public LShadeSuccessHistoryMemory Memory => // Expose the memory through this member.
        _memory; // Resolve the value returned as the memory.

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
                _memory.GetDifferentialWeight(0), // Use the value computed by GetDifferentialWeight as an input to DeControlParameters.
                _memory.GetCrossoverProbability(0)); // Use the value computed by GetCrossoverProbability as an input to DeControlParameters.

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

            int memoryIndex = // Record the memory index for later lookup or update.
                random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                    _memory.Capacity); // Set the exclusive upper endpoint of the integer draw.

            double cr; // Reserve the local cr for the value established below.

            if (_memory.IsCrossoverTerminal( // Use the predicate's outcome to decide whether to enter the guarded work.
                    memoryIndex)) // Use the current memory index for IsCrossoverTerminal.
            { // Keep the work that requires this condition separate from its alternative.
                cr = 0.0; // Set the cr for later work on this path.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                cr = // Replace the cr with the value returned by Clamp.
                    Math.Clamp( // Project the value into the lower and upper limits supplied below.
                        DeRandomDistributions.SampleNormal( // Project this proposed value into the permitted interval.
                            random, // Continue sampling from the stream supplied by the caller.
                            _memory.GetCrossoverProbability( // Use the value computed by GetCrossoverProbability as an input to SampleNormal.
                                memoryIndex), // Use the current memory index for GetCrossoverProbability.
                            DistributionScale), // Supply DistributionScale as input 3 to SampleNormal.
                        0.0, // Supply the smallest value admitted by the projection.
                        1.0); // Supply the largest value admitted by the projection.
            } // Finish the alternative path before continuing.

            double f; // Reserve the local f for the value established below.

            do // Run the search or sampling step once before checking whether it must repeat.
            { // Attempt the work before checking whether another pass is needed.
                f = // Replace the f with the value returned by SampleCauchy.
                    DeRandomDistributions.SampleCauchy( // Use the result of SampleCauchy to refresh the f.
                        random, // Continue sampling from the stream supplied by the caller.
                        _memory.GetDifferentialWeight( // Use the value computed by GetDifferentialWeight as an input to SampleCauchy.
                            memoryIndex), // Use the current memory index for GetDifferentialWeight.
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

        if (feedback.Length < // Reject the invalid input or state before the remaining operation can use it.
            context.ActivePopulationSize) // Use this value on the right side of the range comparison.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Feedback must cover the active population.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(feedback)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        int successCount = 0; // Track the success count separately from the candidate data.
        double totalImprovement = 0.0; // Keep the total improvement local to the operation that uses it below.
        double maximumSuccessfulCr = 0.0; // Keep the maximum successful cr local to the operation that uses it below.

        for (int target = 0; // Process one target candidate per pass of this generation loop.
             target < context.ActivePopulationSize; // Keep this pass within the range ending at context.ActivePopulationSize.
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

            if (!double.IsFinite(item.Improvement) || // Reject the invalid input or state before the remaining operation can use it.
                item.Improvement <= 0.0) // Allow this final alternative to satisfy the branch condition.
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "Strict successful trials require positive finite improvement.", // Supply this fixed value at argument 1 of ArgumentException.
                    nameof(feedback)); // Use the value computed by nameof as an input to ArgumentException.
            } // Keep the validation failure inside the guard condition.

            DeControlParameters successful = // Keep the successful local to the operation that uses it below.
                buffers.GetTrial( // Compute successful from the inputs supplied in the following call.
                    target); // Pass the target candidate index to GetTrial.

            totalImprovement += // Accumulate this contribution in the total improvement.
                item.Improvement; // Use this value for the total improvement update.

            maximumSuccessfulCr = // Replace the maximum successful cr with the value returned by Max.
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    maximumSuccessfulCr, // Use this as the first value in the max comparison.
                    successful.CrossoverProbability); // Compare against this second value before choosing the max.

            successCount++; // Advance the success count before processing the next candidate.
        } // Finish the current indexed update before advancing target.

        if (successCount == 0) // Apply the case that requires these values to match.
        { // Apply the case selected by the size of the inputs or current state.
            return; // Exit this path before performing the remaining work of the operation.
        } // Finish processing the size-dependent case.

        if (_memory.IsCrossoverTerminal( // Take this branch when any of the stated alternatives holds.
                _memory.Position) || // Use _memory's position as an input to IsCrossoverTerminal.
            maximumSuccessfulCr == 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Keep the work that depends on this condition within the guarded path.
            _memory.UpdateTerminalCrossover(); // Apply the change through UpdateTerminalCrossover before the following search work.
            return; // Exit this path before performing the remaining work of the operation.
        } // Rejoin the enclosing operation after handling this condition.

        double weightedCrSquared = 0.0; // Keep the weighted cr squared local to the operation that uses it below.
        double weightedCr = 0.0; // Keep the weighted cr local to the operation that uses it below.
        double weightedFSquared = 0.0; // Keep the weighted fsquared local to the operation that uses it below.
        double weightedF = 0.0; // Keep the weighted f local to the operation that uses it below.

        for (int target = 0; // Process one target candidate per pass of this generation loop.
             target < context.ActivePopulationSize; // Keep this pass within the range ending at context.ActivePopulationSize.
             target++) // Advance the target candidate index after accounting for the current item.
        { // Process the current item selected by the target index.
            ref readonly DeSelectionFeedback item = // Keep the item local to the operation that uses it below.
                ref feedback[target]; // Provide the initial value for the item.

            if (!item.Accepted) // Handle the case rejected by the predicate.
            { // Exclude the current entry from the rest of this iteration.
                continue; // Leave this entry out of the remaining work for the current pass.
            } // Process only entries that survive this filter.

            double weight = // Keep the weight local to the operation that uses it below.
                item.Improvement / // Use this value as the numerator.
                totalImprovement; // Use this denominator to scale the numerator.

            DeControlParameters successful = // Keep the successful local to the operation that uses it below.
                buffers.GetTrial( // Compute successful from the inputs supplied in the following call.
                    target); // Pass the target candidate index to GetTrial.

            double cr = // Keep the cr local to the operation that uses it below.
                successful.CrossoverProbability; // Read the current crossover probability into the local cr.

            double f = // Keep the f local to the operation that uses it below.
                successful.DifferentialWeight; // Read the current differential weight into the local f.

            weightedCrSquared += // Accumulate this contribution in the weighted cr squared.
                weight * cr * cr; // Use the configured weight data in the multiplicative term.

            weightedCr += // Accumulate this contribution in the weighted cr.
                weight * cr; // Use the configured weight data in the multiplicative term.

            weightedFSquared += // Accumulate this contribution in the weighted fsquared.
                weight * f * f; // Use the configured weight data in the multiplicative term.

            weightedF += // Accumulate this contribution in the weighted f.
                weight * f; // Use the configured weight data in the multiplicative term.
        } // Finish the current indexed update before advancing target.

        double weightedLehmerCr = // Keep the weighted lehmer cr local to the operation that uses it below.
            weightedCrSquared / // Use the weighted cr squared as the numerator.
            weightedCr; // Use this denominator to scale the numerator.

        double weightedLehmerF = // Keep the weighted lehmer f local to the operation that uses it below.
            weightedFSquared / // Use the weighted fsquared as the numerator.
            weightedF; // Use this denominator to scale the numerator.

        _memory.Update( // Apply the change through Update before the following search work.
            Math.Clamp( // Project the value into the lower and upper limits supplied below.
                weightedLehmerCr, // Project this proposed value into the permitted interval.
                double.Epsilon, // Supply the smallest value admitted by the projection.
                1.0), // Supply the largest value admitted by the projection.
            Math.Clamp( // Project the value into the lower and upper limits supplied below.
                weightedLehmerF, // Project this proposed value into the permitted interval.
                double.Epsilon, // Supply the smallest value admitted by the projection.
                1.0)); // Supply the largest value admitted by the projection.
    } // Finish publication of this operation's outcome.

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
} // End the scope of the members that make up LShadeParameterAdaptationPolicy.