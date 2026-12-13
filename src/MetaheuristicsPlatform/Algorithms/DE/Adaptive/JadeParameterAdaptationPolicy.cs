using MetaheuristicsPlatform.Algorithms.DE.Random;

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
public sealed class JadeParameterAdaptationPolicy :
    IDeParameterAdaptationPolicy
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
        ValidateUnitInterval(
            initialMeanDifferentialWeight,
            nameof(initialMeanDifferentialWeight));

        ValidateUnitInterval(
            initialMeanCrossoverProbability,
            nameof(initialMeanCrossoverProbability));

        if (initialMeanDifferentialWeight <= 0.0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(initialMeanDifferentialWeight));
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(adaptationRate) ||
            adaptationRate <= 0.0 ||
            adaptationRate > 1.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(adaptationRate));
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(distributionScale) ||
            distributionScale <= 0.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(distributionScale));
        } // Keep the validation failure inside the guard condition.

        MeanDifferentialWeight =
            initialMeanDifferentialWeight;

        MeanCrossoverProbability =
            initialMeanCrossoverProbability;

        AdaptationRate =
            adaptationRate;

        DistributionScale =
            distributionScale;
    } // Complete JadeParameterAdaptationPolicy construction after its initialization steps.

    /// <summary>Gets the stable identifier of the adaptation policy.</summary>
    public string Id =>
        "jade-zhang-sanderson-2009";

    /// <summary>Gets the adaptation strategy category.</summary>
    public DeParameterAdaptationKind Kind =>
        DeParameterAdaptationKind.CurrentSuccessMean;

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
        ArgumentNullException.ThrowIfNull(buffers);

        ValidateActivePopulation(
            buffers, // Pass the search workspace to ValidateActivePopulation.
            activePopulationSize); // Use the current active population size for ValidateActivePopulation.

        var initial =
            new DeControlParameters( // Construct the value used for initial before invoking its consumers.
                MeanDifferentialWeight,
                MeanCrossoverProbability);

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

            double cr =
                Math.Clamp( // Project the value into the lower and upper limits supplied below.
                    DeRandomDistributions.SampleNormal( // Project this proposed value into the permitted interval.
                        random, // Continue sampling from the stream supplied by the caller.
                        MeanCrossoverProbability,
                        DistributionScale),
                    0.0, // Supply the smallest value admitted by the projection.
                    1.0); // Supply the largest value admitted by the projection.

            double f;

            do
            { // Attempt the work before checking whether another pass is needed.
                f =
                    DeRandomDistributions.SampleCauchy(
                        random, // Continue sampling from the stream supplied by the caller.
                        MeanDifferentialWeight,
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

        if (feedback.Length !=
            context.ActivePopulationSize)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Feedback length must match the active population size.",
                nameof(feedback));
        } // Continue into the operation only when the guard permits it.

        int successes = 0;
        double sumCr = 0.0;
        double sumF = 0.0;
        double sumFSquared = 0.0;

        for (int target = 0; // Process one target candidate per pass of this generation loop.
             target < feedback.Length; // Keep this pass within the range ending at feedback.Length.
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

            DeControlParameters successful =
                buffers.GetTrial( // Compute successful from the inputs supplied in the following call.
                    target); // Pass the target candidate index to GetTrial.

            successes++;

            sumCr +=
                successful.CrossoverProbability;

            sumF +=
                successful.DifferentialWeight;

            sumFSquared +=
                successful.DifferentialWeight *
                successful.DifferentialWeight;
        } // Finish the current indexed update before advancing target.

        if (successes == 0)
        {
            return; // Exit this path before performing the remaining work of the operation.
        }

        double arithmeticMeanCr =
            sumCr / successes;

        double lehmerMeanF =
            sumFSquared / sumF;

        MeanCrossoverProbability =
            (1.0 - AdaptationRate) *
                MeanCrossoverProbability +
            AdaptationRate *
                arithmeticMeanCr;

        MeanDifferentialWeight =
            (1.0 - AdaptationRate) *
                MeanDifferentialWeight +
            AdaptationRate *
                lehmerMeanF;
    } // Finish publication of this operation's outcome.

    private static void ValidateUnitInterval(
        double value,
        string parameterName)
    { // Check the preconditions handled by ValidateUnitInterval.
        if (!double.IsFinite(value) ||
            value < 0.0 ||
            value > 1.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                parameterName);
        } // Keep the validation failure inside the guard condition.
    } // Return normally once the applicable validation checks have passed.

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
} // End the scope of the members that make up JadeParameterAdaptationPolicy.