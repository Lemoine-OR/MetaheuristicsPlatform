using MetaheuristicsPlatform.Algorithms.DE.Random;

namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep adaptive differential evolution variants with their parameter policies.

/// <summary>
/// Success-history based F/CR adaptation of Tanabe and Fukunaga (2013).
/// </summary>
/// <remarks>
/// A historical-memory index is sampled uniformly for each target.
///
/// CR is sampled from Normal(M_CR[r], sigma) and clipped to [0,1].
/// F is sampled from Cauchy(M_F[r], sigma), resampled while non-positive,
/// and capped at one.
///
/// Strictly successful trials update one circular memory entry:
/// - M_CR uses the improvement-weighted arithmetic mean;
/// - M_F uses the improvement-weighted Lehmer mean.
///
/// DOI: 10.1109/CEC.2013.6557555.
/// </remarks>
public sealed class ShadeParameterAdaptationPolicy :
    IDeParameterAdaptationPolicy
{ // Keep the implementation and owned state for ShadeParameterAdaptationPolicy within this type.
    private readonly ShadeSuccessHistoryMemory _memory;

    /// <summary>Creates the policy with the supplied configuration.</summary>
    /// <param name="memorySize">Number of entries in the adaptation memory.</param>
    /// <param name="initialMemoryValue">Value assigned to the adaptation memory before any feedback.</param>
    /// <param name="distributionScale">Scale of the sampling distribution used by the policy.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public ShadeParameterAdaptationPolicy( // Creates the policy with the supplied configuration.
        int memorySize = 100, // Number of entries in the adaptation memory.
        double initialMemoryValue = 0.5, // Value assigned to the adaptation memory before any feedback.
        double distributionScale = 0.1) // Scale of the sampling distribution used by the policy.
    { // Establish the initial state of ShadeParameterAdaptationPolicy.
        if (!double.IsFinite(distributionScale) ||
            distributionScale <= 0.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(distributionScale));
        } // Keep the validation failure inside the guard condition.

        _memory =
            new ShadeSuccessHistoryMemory(
                memorySize,
                initialMemoryValue);

        DistributionScale =
            distributionScale;
    } // Complete ShadeParameterAdaptationPolicy construction after its initialization steps.

    /// <summary>Gets the stable identifier of the adaptation policy.</summary>
    public string Id =>
        "shade-tanabe-fukunaga-2013";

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
    public ShadeSuccessHistoryMemory Memory =>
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
            activePopulationSize);

        var initial =
            new DeControlParameters(
                _memory.GetDifferentialWeight(0),
                _memory.GetCrossoverProbability(0));

        for (int target = 0; // Process one target candidate per pass of this generation loop.
             target < activePopulationSize;
             target++) // Advance the target candidate index after accounting for the current item.
        { // Process the current item selected by the target index.
            buffers.SetParent(
                target, // Pass the target candidate index to SetParent.
                in initial);

            buffers.SetTrial(
                target, // Pass the target candidate index to SetTrial.
                in initial);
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
             target < context.ActivePopulationSize;
             target++) // Advance the target candidate index after accounting for the current item.
        { // Process the current item selected by the target index.
            var random = // Compute the caller's random stream once for the operations that follow.
                randomStreams.Get(target); // Compute the caller's random stream using the operation and inputs below.

            int memoryIndex = // Record the memory index for later lookup or update.
                random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                    _memory.Capacity);

            double memoryCr =
                _memory.GetCrossoverProbability(
                    memoryIndex);

            double memoryF =
                _memory.GetDifferentialWeight(
                    memoryIndex);

            double cr =
                Math.Clamp( // Project the value into the lower and upper limits supplied below.
                    DeRandomDistributions.SampleNormal(
                        random, // Continue sampling from the stream supplied by the caller.
                        memoryCr,
                        DistributionScale),
                    0.0,
                    1.0);

            double f;

            do
            { // Attempt the work before checking whether another pass is needed.
                f =
                    DeRandomDistributions.SampleCauchy(
                        random, // Continue sampling from the stream supplied by the caller.
                        memoryF,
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
                new DeControlParameters(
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

        if (feedback.Length !=
            context.ActivePopulationSize)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Feedback length must match the active population size.",
                nameof(feedback));
        } // Continue into the operation only when the guard permits it.

        double totalImprovement = 0.0;
        int successCount = 0; // Track the success count separately from the candidate data.

        for (int target = 0; // Process one target candidate per pass of this generation loop.
             target < feedback.Length;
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
                continue;
            }

            if (!double.IsFinite(item.Improvement) ||
                item.Improvement <= 0.0)
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "A strict successful SHADE trial must have a positive finite improvement.",
                    nameof(feedback));
            } // Keep the validation failure inside the guard condition.

            totalImprovement +=
                item.Improvement;

            successCount++; // Advance the success count before processing the next candidate.
        } // Finish the current indexed update before advancing target.

        if (successCount == 0)
        { // Apply the case selected by the size of the inputs or current state.
            return;
        } // Finish processing the size-dependent case.

        if (!double.IsFinite(totalImprovement) ||
            totalImprovement <= 0.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "SHADE success weights require positive finite total improvement.");
        } // Keep the validation failure inside the guard condition.

        double weightedCr = 0.0;
        double weightedFSquared = 0.0;
        double weightedF = 0.0;

        for (int target = 0; // Process one target candidate per pass of this generation loop.
             target < feedback.Length;
             target++) // Advance the target candidate index after accounting for the current item.
        { // Process the current item selected by the target index.
            ref readonly DeSelectionFeedback item =
                ref feedback[target];

            if (!item.Accepted)
            {
                continue;
            }

            double weight =
                item.Improvement /
                totalImprovement;

            DeControlParameters successful =
                buffers.GetTrial(
                    target); // Pass the target candidate index to GetTrial.

            double f =
                successful.DifferentialWeight;

            double cr =
                successful.CrossoverProbability;

            weightedCr +=
                weight * cr; // Use the configured weight data in the multiplicative term.

            weightedFSquared +=
                weight * f * f; // Use the configured weight data in the multiplicative term.

            weightedF +=
                weight * f; // Use the configured weight data in the multiplicative term.
        } // Finish the current indexed update before advancing target.

        double weightedLehmerF =
            weightedFSquared /
            weightedF;

        _memory.Update(
            Math.Clamp( // Project the value into the lower and upper limits supplied below.
                weightedCr,
                0.0,
                1.0),
            Math.Clamp( // Project the value into the lower and upper limits supplied below.
                weightedLehmerF,
                double.Epsilon,
                1.0));
    } // Finish publication of this operation's outcome.

    private static void ValidateActivePopulation(
        DeParameterBuffers buffers,
        int activePopulationSize)
    { // Check the preconditions handled by ValidateActivePopulation.
        if (activePopulationSize <= 0 ||
            activePopulationSize > buffers.Capacity)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(activePopulationSize));
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up ShadeParameterAdaptationPolicy.