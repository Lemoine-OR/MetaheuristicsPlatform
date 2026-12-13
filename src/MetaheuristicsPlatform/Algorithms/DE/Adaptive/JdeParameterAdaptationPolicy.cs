using MetaheuristicsPlatform.Algorithms.DE.Random;

namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep adaptive differential evolution variants with their parameter policies.

/// <summary>
/// Brest et al. self-adaptive control-parameter policy (jDE).
/// </summary>
/// <remarks>
/// Each individual carries its own F and CR values.
///
/// Before mutation:
/// F_trial = F_lower + rand1 * F_range when rand2 &lt; tau1,
/// otherwise F_parent.
///
/// CR_trial = rand3 when rand4 &lt; tau2,
/// otherwise CR_parent.
///
/// Trial F/CR are inherited only when the corresponding trial solution is accepted.
///
/// Reference:
/// J. Brest, S. Greiner, B. Boskovic, M. Mernik, V. Zumer,
/// IEEE Transactions on Evolutionary Computation 10(6), 646-657, 2006.
/// DOI: 10.1109/TEVC.2006.872133.
/// </remarks>
public sealed class JdeParameterAdaptationPolicy :
    IDeParameterAdaptationPolicy
{ // Keep the implementation and owned state for JdeParameterAdaptationPolicy within this type.
    private readonly DeControlParameters _initialParameters;

    /// <summary>Creates the policy with the supplied configuration.</summary>
    /// <param name="initialDifferentialWeight">Initial differential weight stored for the targets.</param>
    /// <param name="initialCrossoverProbability">Initial crossover probability stored for the targets.</param>
    /// <param name="differentialWeightLowerBound">Lower endpoint used when resampling the differential weight.</param>
    /// <param name="differentialWeightRange">Width of the interval used when resampling the differential weight.</param>
    /// <param name="differentialWeightAdaptationProbability">Probability of updating a target&apos;s differential weight.</param>
    /// <param name="crossoverAdaptationProbability">Probability of updating a target&apos;s crossover setting.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public JdeParameterAdaptationPolicy( // Creates the policy with the supplied configuration.
        double initialDifferentialWeight = 0.5, // Initial differential weight stored for the targets.
        double initialCrossoverProbability = 0.9, // Initial crossover probability stored for the targets.
        double differentialWeightLowerBound = 0.1, // Lower endpoint used when resampling the differential weight.
        double differentialWeightRange = 0.9, // Width of the interval used when resampling the differential weight.
        double differentialWeightAdaptationProbability = 0.1, // Probability of updating a target's differential weight.
        double crossoverAdaptationProbability = 0.1) // Probability of updating a target's crossover setting.
    { // Establish the initial state of JdeParameterAdaptationPolicy.
        _initialParameters =
            new DeControlParameters(
                initialDifferentialWeight,
                initialCrossoverProbability);

        _initialParameters.Validate();

        if (!double.IsFinite(
                differentialWeightLowerBound) ||
            differentialWeightLowerBound <= 0.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(differentialWeightLowerBound));
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(
                differentialWeightRange) ||
            differentialWeightRange <= 0.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(differentialWeightRange));
        } // Keep the validation failure inside the guard condition.

        double maximumDifferentialWeight =
            differentialWeightLowerBound +
            differentialWeightRange;

        if (maximumDifferentialWeight > 2.0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(differentialWeightRange),
                "The maximum generated differential weight must not exceed 2.");
        } // Continue into the operation only when the guard permits it.

        ValidateProbability(
            differentialWeightAdaptationProbability,
            nameof(differentialWeightAdaptationProbability));

        ValidateProbability(
            crossoverAdaptationProbability,
            nameof(crossoverAdaptationProbability));

        DifferentialWeightLowerBound =
            differentialWeightLowerBound;

        DifferentialWeightRange =
            differentialWeightRange;

        DifferentialWeightAdaptationProbability =
            differentialWeightAdaptationProbability;

        CrossoverAdaptationProbability =
            crossoverAdaptationProbability;
    } // Complete JdeParameterAdaptationPolicy construction after its initialization steps.

    /// <summary>Gets the stable identifier of the adaptation policy.</summary>
    public string Id =>
        "jde-brest-2006";

    /// <summary>Gets the adaptation strategy category.</summary>
    public DeParameterAdaptationKind Kind =>
        DeParameterAdaptationKind.SelfAdaptive;

    /// <summary>The lower endpoint used when resampling the differential weight.</summary>
    public double DifferentialWeightLowerBound { get; } // The lower endpoint used when resampling the differential weight.

    /// <summary>The width of the interval used to resample the differential weight.</summary>
    public double DifferentialWeightRange { get; } // The width of the interval used to resample the differential weight.

    /// <summary>The probability of resampling a target&apos;s differential weight.</summary>
    public double DifferentialWeightAdaptationProbability { get; } // The probability of resampling a target's differential weight.

    /// <summary>The probability of resampling a target&apos;s crossover probability.</summary>
    public double CrossoverAdaptationProbability { get; } // The probability of resampling a target's crossover probability.

    /// <summary>The differential weight and crossover probability used before per-target adaptation.</summary>
    public DeControlParameters InitialParameters =>
        _initialParameters;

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

        for (int target = 0; // Process one target candidate per pass of this generation loop.
             target < activePopulationSize; // Keep this pass within the range ending at activePopulationSize.
             target++) // Advance the target candidate index after accounting for the current item.
        { // Process the current item selected by the target index.
            buffers.SetParent(
                target, // Pass the target candidate index to SetParent.
                in _initialParameters); // Pass _initialParameters by read-only reference to SetParent.

            buffers.SetTrial(
                target, // Pass the target candidate index to SetTrial.
                in _initialParameters); // Pass _initialParameters by read-only reference to SetTrial.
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
            DeControlParameters parent =
                buffers.GetParent( // Compute parent from the inputs supplied in the following call.
                    target); // Pass the target candidate index to GetParent.

            var random = // Compute the caller's random stream once for the operations that follow.
                randomStreams.Get( // Compute the caller's random stream using the operation and inputs below.
                    target); // Pass the target candidate index to Get.

            // Consume the four paper variables in stable order.
            double rand1 =
                random.NextDouble();

            double rand2 =
                random.NextDouble();

            double rand3 =
                random.NextDouble();

            double rand4 =
                random.NextDouble();

            double trialF =
                rand2 < // Resolve trial f using the condition that selects the appropriate value.
                    DifferentialWeightAdaptationProbability
                    ? DifferentialWeightLowerBound +
                        rand1 *
                        DifferentialWeightRange
                    : parent.DifferentialWeight;

            double trialCr =
                rand4 < // Resolve trial cr using the condition that selects the appropriate value.
                    CrossoverAdaptationProbability
                    ? rand3
                    : parent.CrossoverProbability;

            var trial =
                new DeControlParameters( // Construct the value used for the proposed trial representation before invoking its consumers.
                    trialF,
                    trialCr);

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

            if (item.Accepted)
            {
                buffers.AcceptTrial(
                    target); // Pass the target candidate index to AcceptTrial.
            }
        } // Finish the current indexed update before advancing target.
    } // Finish publication of this operation's outcome.

    private static void ValidateProbability(
        double value,
        string parameterName)
    { // Check the preconditions handled by ValidateProbability.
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
} // End the scope of the members that make up JdeParameterAdaptationPolicy.