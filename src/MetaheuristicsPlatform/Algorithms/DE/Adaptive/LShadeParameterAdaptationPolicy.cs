using MetaheuristicsPlatform.Algorithms.DE.Random;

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
public sealed class LShadeParameterAdaptationPolicy :
    IDeParameterAdaptationPolicy
{ // Keep the implementation and owned state for LShadeParameterAdaptationPolicy within this type.
    private readonly LShadeSuccessHistoryMemory _memory;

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
        if (!double.IsFinite(distributionScale) ||
            distributionScale <= 0.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(distributionScale));
        } // Keep the validation failure inside the guard condition.

        _memory =
            new LShadeSuccessHistoryMemory(
                memorySize, // Use the current memory size for LShadeSuccessHistoryMemory.
                initialMemoryValue);

        DistributionScale =
            distributionScale;
    } // Complete LShadeParameterAdaptationPolicy construction after its initialization steps.

    /// <summary>Gets the stable identifier of the adaptation policy.</summary>
    public string Id =>
        "lshade-success-history-2014";

    /// <summary>Gets the adaptation strategy category.</summary>
    public DeParameterAdaptationKind Kind =>
        DeParameterAdaptationKind.SuccessHistory;

    /// <summary>Number of entries in the adaptation memory.</summary>
    public int MemorySize =>
        _memory.Capacity;

    /// <summary>Current index in the adaptation memory.</summary>
    public int MemoryPosition =>
        _memory.Position;

    /// <summary>Scale of the configured sampling distribution.</summary>
    public double DistributionScale { get; } // Scale of the configured sampling distribution.

    /// <summary>The success-history memory used to sample control parameters.</summary>
    public LShadeSuccessHistoryMemory Memory =>
        _memory;

    /// <summary>Initializes adaptation for a new run.</summary>
    /// <param name="buffers">Workspace for target-specific control parameters.</param>
    /// <param name="activePopulationSize">Number of active targets when the run starts.</param>
    public void Initialize( // Initializes adaptation for a new run.
        DeParameterBuffers buffers, // Workspace for target-specific control parameters.
        int activePopulationSize) // Number of active targets when the run starts.
    { // Prepare the state consumed by the first search update.
        ArgumentNullException.ThrowIfNull(buffers);

        ValidateActivePopulation(
            buffers, // Pass the search workspace to ValidateActivePopulation.
            activePopulationSize); // Use the current active population size for ValidateActivePopulation.

        var initial =
            new DeControlParameters( // Construct the value used for initial before invoking its consumers.
                _memory.GetDifferentialWeight(0),
                _memory.GetCrossoverProbability(0));

        for (int target = 0; // Process one target candidate per pass of this generation loop.
             target < activePopulationSize; // Keep this pass within the range ending at activePopulationSize.
             target++) // Advance the target candidate index after accounting for the current item.
        { // Process the current item selected by the target index.
            buffers.SetParent(
                target, // Pass the target candidate index to SetParent.
                in initial); // Pass initial by read-only reference to SetParent.

            buffers.SetTrial(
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
        ArgumentNullException.ThrowIfNull(buffers);
        ArgumentNullException.ThrowIfNull(randomStreams);

        ValidateActivePopulation(
            buffers, // Pass the search workspace to ValidateActivePopulation.
            context.ActivePopulationSize);

        for (int target = 0; // Process one target candidate per pass of this generation loop.
             target < context.ActivePopulationSize; // Keep this pass within the range ending at context.ActivePopulationSize.
             target++) // Advance the target candidate index after accounting for the current item.
        { // Process the current item selected by the target index.
            var random = // Compute the caller's random stream once for the operations that follow.
                randomStreams.Get(target); // Compute the caller's random stream using the operation and inputs below.

            int memoryIndex = // Record the memory index for later lookup or update.
                random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                    _memory.Capacity); // Set the exclusive upper endpoint of the integer draw.

            double cr;

            if (_memory.IsCrossoverTerminal(
                    memoryIndex)) // Use the current memory index for IsCrossoverTerminal.
            { // Keep the work that requires this condition separate from its alternative.
                cr = 0.0;
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                cr =
                    Math.Clamp( // Project the value into the lower and upper limits supplied below.
                        DeRandomDistributions.SampleNormal( // Project this proposed value into the permitted interval.
                            random, // Continue sampling from the stream supplied by the caller.
                            _memory.GetCrossoverProbability(
                                memoryIndex), // Use the current memory index for GetCrossoverProbability.
                            DistributionScale),
                        0.0, // Supply the smallest value admitted by the projection.
                        1.0); // Supply the largest value admitted by the projection.
            } // Finish the alternative path before continuing.

            double f;

            do
            { // Attempt the work before checking whether another pass is needed.
                f =
                    DeRandomDistributions.SampleCauchy(
                        random, // Continue sampling from the stream supplied by the caller.
                        _memory.GetDifferentialWeight(
                            memoryIndex), // Use the current memory index for GetDifferentialWeight.
                        DistributionScale);
            } // Evaluate the continuation rule after completing this attempt.
            while (f <= 0.0 ||
                   double.IsNaN(f));

            if (f > 1.0 ||
                double.IsPositiveInfinity(f))
            {
                f = 1.0;
            }

            var trial =
                new DeControlParameters( // Construct the value used for the proposed trial representation before invoking its consumers.
                    f,
                    cr);

            buffers.SetTrial(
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
        ArgumentNullException.ThrowIfNull(buffers);

        ValidateActivePopulation(
            buffers, // Pass the search workspace to ValidateActivePopulation.
            context.ActivePopulationSize);

        if (feedback.Length <
            context.ActivePopulationSize)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Feedback must cover the active population.",
                nameof(feedback));
        } // Continue into the operation only when the guard permits it.

        int successCount = 0; // Track the success count separately from the candidate data.
        double totalImprovement = 0.0;
        double maximumSuccessfulCr = 0.0;

        for (int target = 0; // Process one target candidate per pass of this generation loop.
             target < context.ActivePopulationSize; // Keep this pass within the range ending at context.ActivePopulationSize.
             target++) // Advance the target candidate index after accounting for the current item.
        { // Process the current item selected by the target index.
            ref readonly DeSelectionFeedback item =
                ref feedback[target];

            if (item.TargetIndex != target)
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "Selection feedback must be ordered by target index.",
                    nameof(feedback));
            } // Continue into the operation only when the guard permits it.

            if (!item.Accepted)
            {
                continue; // Leave this entry out of the remaining work for the current pass.
            }

            if (!double.IsFinite(item.Improvement) ||
                item.Improvement <= 0.0)
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "Strict successful trials require positive finite improvement.",
                    nameof(feedback));
            } // Keep the validation failure inside the guard condition.

            DeControlParameters successful =
                buffers.GetTrial( // Compute successful from the inputs supplied in the following call.
                    target); // Pass the target candidate index to GetTrial.

            totalImprovement +=
                item.Improvement;

            maximumSuccessfulCr =
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    maximumSuccessfulCr, // Use this as the first value in the max comparison.
                    successful.CrossoverProbability); // Compare against this second value before choosing the max.

            successCount++; // Advance the success count before processing the next candidate.
        } // Finish the current indexed update before advancing target.

        if (successCount == 0)
        { // Apply the case selected by the size of the inputs or current state.
            return; // Exit this path before performing the remaining work of the operation.
        } // Finish processing the size-dependent case.

        if (_memory.IsCrossoverTerminal(
                _memory.Position) ||
            maximumSuccessfulCr == 0.0)
        {
            _memory.UpdateTerminalCrossover();
            return; // Exit this path before performing the remaining work of the operation.
        }

        double weightedCrSquared = 0.0;
        double weightedCr = 0.0;
        double weightedFSquared = 0.0;
        double weightedF = 0.0;

        for (int target = 0; // Process one target candidate per pass of this generation loop.
             target < context.ActivePopulationSize; // Keep this pass within the range ending at context.ActivePopulationSize.
             target++) // Advance the target candidate index after accounting for the current item.
        { // Process the current item selected by the target index.
            ref readonly DeSelectionFeedback item =
                ref feedback[target];

            if (!item.Accepted)
            {
                continue; // Leave this entry out of the remaining work for the current pass.
            }

            double weight =
                item.Improvement /
                totalImprovement;

            DeControlParameters successful =
                buffers.GetTrial( // Compute successful from the inputs supplied in the following call.
                    target); // Pass the target candidate index to GetTrial.

            double cr =
                successful.CrossoverProbability;

            double f =
                successful.DifferentialWeight;

            weightedCrSquared +=
                weight * cr * cr; // Use the configured weight data in the multiplicative term.

            weightedCr +=
                weight * cr; // Use the configured weight data in the multiplicative term.

            weightedFSquared +=
                weight * f * f; // Use the configured weight data in the multiplicative term.

            weightedF +=
                weight * f; // Use the configured weight data in the multiplicative term.
        } // Finish the current indexed update before advancing target.

        double weightedLehmerCr =
            weightedCrSquared /
            weightedCr;

        double weightedLehmerF =
            weightedFSquared /
            weightedF;

        _memory.Update(
            Math.Clamp( // Project the value into the lower and upper limits supplied below.
                weightedLehmerCr, // Project this proposed value into the permitted interval.
                double.Epsilon, // Supply the smallest value admitted by the projection.
                1.0), // Supply the largest value admitted by the projection.
            Math.Clamp( // Project the value into the lower and upper limits supplied below.
                weightedLehmerF, // Project this proposed value into the permitted interval.
                double.Epsilon, // Supply the smallest value admitted by the projection.
                1.0)); // Supply the largest value admitted by the projection.
    } // Finish publication of this operation's outcome.

    private static void ValidateActivePopulation(
        DeParameterBuffers buffers, // Use the search workspace supplied by the caller.
        int activePopulationSize) // Use the caller's active population size to scope this operation.
    { // Check the preconditions handled by ValidateActivePopulation.
        if (activePopulationSize <= 0 ||
            activePopulationSize > buffers.Capacity)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(activePopulationSize));
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up LShadeParameterAdaptationPolicy.