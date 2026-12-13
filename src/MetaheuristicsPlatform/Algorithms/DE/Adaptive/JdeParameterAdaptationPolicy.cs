using MetaheuristicsPlatform.Algorithms.DE.Random; // Bring the MetaheuristicsPlatform.Algorithms.DE.Random contracts into scope for this file.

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
public sealed class JdeParameterAdaptationPolicy : // Keep the state and operations for JdeParameterAdaptationPolicy together.
    IDeParameterAdaptationPolicy // Provide the IDeParameterAdaptationPolicy contract through this implementation.
{ // Keep the implementation and owned state for JdeParameterAdaptationPolicy within this type.
    private readonly DeControlParameters _initialParameters; // Keep the initial parameters as state owned by this type.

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
        _initialParameters = // Set the initial parameters for later work on this path.
            new DeControlParameters( // Use this value for the initial parameters update.
                initialDifferentialWeight, // Supply initialDifferentialWeight as input 1 to DeControlParameters.
                initialCrossoverProbability); // Supply initialCrossoverProbability as input 2 to DeControlParameters.

        _initialParameters.Validate(); // Check the preconditions enforced by Validate before continuing.

        if (!double.IsFinite( // Reject the invalid input or state before the remaining operation can use it.
                differentialWeightLowerBound) || // Supply differentialWeightLowerBound as input 1 to IsFinite.
            differentialWeightLowerBound <= 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(differentialWeightLowerBound)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite( // Reject the invalid input or state before the remaining operation can use it.
                differentialWeightRange) || // Supply differentialWeightRange as input 1 to IsFinite.
            differentialWeightRange <= 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(differentialWeightRange)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        double maximumDifferentialWeight = // Keep the maximum differential weight local to the operation that uses it below.
            differentialWeightLowerBound + // Include the differential weight lower bound in the accumulated sum.
            differentialWeightRange; // Include the differential weight range in the accumulated sum.

        if (maximumDifferentialWeight > 2.0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(differentialWeightRange), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                "The maximum generated differential weight must not exceed 2."); // Supply this fixed value at argument 2 of ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        ValidateProbability( // Check the preconditions enforced by ValidateProbability before continuing.
            differentialWeightAdaptationProbability, // Supply differentialWeightAdaptationProbability as input 1 to ValidateProbability.
            nameof(differentialWeightAdaptationProbability)); // Use the value computed by nameof as an input to ValidateProbability.

        ValidateProbability( // Check the preconditions enforced by ValidateProbability before continuing.
            crossoverAdaptationProbability, // Supply crossoverAdaptationProbability as input 1 to ValidateProbability.
            nameof(crossoverAdaptationProbability)); // Use the value computed by nameof as an input to ValidateProbability.

        DifferentialWeightLowerBound = // Set the differential weight lower bound for later work on this path.
            differentialWeightLowerBound; // Use this value for the differential weight lower bound update.

        DifferentialWeightRange = // Set the differential weight range for later work on this path.
            differentialWeightRange; // Use this value for the differential weight range update.

        DifferentialWeightAdaptationProbability = // Set the differential weight adaptation probability for later work on this path.
            differentialWeightAdaptationProbability; // Use this value for the differential weight adaptation probability update.

        CrossoverAdaptationProbability = // Set the crossover adaptation probability for later work on this path.
            crossoverAdaptationProbability; // Use this value for the crossover adaptation probability update.
    } // Complete JdeParameterAdaptationPolicy construction after its initialization steps.

    /// <summary>Gets the stable identifier of the adaptation policy.</summary>
    public string Id => // Expose the id through this member.
        "jde-brest-2006"; // Resolve the value returned as the id.

    /// <summary>Gets the adaptation strategy category.</summary>
    public DeParameterAdaptationKind Kind => // Expose the kind through this member.
        DeParameterAdaptationKind.SelfAdaptive; // Resolve the value returned as the kind.

    /// <summary>The lower endpoint used when resampling the differential weight.</summary>
    public double DifferentialWeightLowerBound { get; } // The lower endpoint used when resampling the differential weight.

    /// <summary>The width of the interval used to resample the differential weight.</summary>
    public double DifferentialWeightRange { get; } // The width of the interval used to resample the differential weight.

    /// <summary>The probability of resampling a target&apos;s differential weight.</summary>
    public double DifferentialWeightAdaptationProbability { get; } // The probability of resampling a target's differential weight.

    /// <summary>The probability of resampling a target&apos;s crossover probability.</summary>
    public double CrossoverAdaptationProbability { get; } // The probability of resampling a target's crossover probability.

    /// <summary>The differential weight and crossover probability used before per-target adaptation.</summary>
    public DeControlParameters InitialParameters => // Expose the initial parameters through this member.
        _initialParameters; // Resolve the value returned as the initial parameters.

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

        for (int target = 0; // Process one target candidate per pass of this generation loop.
             target < activePopulationSize; // Keep this pass within the range ending at activePopulationSize.
             target++) // Advance the target candidate index after accounting for the current item.
        { // Process the current item selected by the target index.
            buffers.SetParent( // Perform the set parent operation before continuing with this path.
                target, // Pass the target candidate index to SetParent.
                in _initialParameters); // Pass _initialParameters by read-only reference to SetParent.

            buffers.SetTrial( // Write the proposed candidate into trial storage before comparing it with its parent.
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
        ArgumentNullException.ThrowIfNull(buffers); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(randomStreams); // Apply the ThrowIfNull guard before using the current inputs.

        ValidateActivePopulation( // Check that the current generation has enough active candidates for its operators.
            buffers, // Pass the search workspace to ValidateActivePopulation.
            context.ActivePopulationSize); // Use context's active population size as an input to ValidateActivePopulation.

        for (int target = 0; // Process one target candidate per pass of this generation loop.
             target < context.ActivePopulationSize; // Keep this pass within the range ending at context.ActivePopulationSize.
             target++) // Advance the target candidate index after accounting for the current item.
        { // Process the current item selected by the target index.
            DeControlParameters parent = // Keep the parent local to the operation that uses it below.
                buffers.GetParent( // Compute parent from the inputs supplied in the following call.
                    target); // Pass the target candidate index to GetParent.

            var random = // Compute the caller's random stream once for the operations that follow.
                randomStreams.Get( // Compute the caller's random stream using the operation and inputs below.
                    target); // Pass the target candidate index to Get.

            // Consume the four paper variables in stable order.
            double rand1 = // Keep the rand1 local to the operation that uses it below.
                random.NextDouble(); // Draw the stochastic input from the current random source.

            double rand2 = // Keep the rand2 local to the operation that uses it below.
                random.NextDouble(); // Draw the stochastic input from the current random source.

            double rand3 = // Keep the rand3 local to the operation that uses it below.
                random.NextDouble(); // Draw the stochastic input from the current random source.

            double rand4 = // Keep the rand4 local to the operation that uses it below.
                random.NextDouble(); // Draw the stochastic input from the current random source.

            double trialF = // Keep the trial f local to the operation that uses it below.
                rand2 < // Resolve trial f using the condition that selects the appropriate value.
                    DifferentialWeightAdaptationProbability // Use the differential weight adaptation probability on the right side of the range comparison.
                    ? DifferentialWeightLowerBound + // Use this value when the preceding condition holds.
                        rand1 * // Use the rand1 as a factor in the product.
                        DifferentialWeightRange // Use the differential weight range as a factor in the product.
                    : parent.DifferentialWeight; // Use this alternative when the preceding condition fails.

            double trialCr = // Keep the trial cr local to the operation that uses it below.
                rand4 < // Resolve trial cr using the condition that selects the appropriate value.
                    CrossoverAdaptationProbability // Use the crossover adaptation probability on the right side of the range comparison.
                    ? rand3 // Use this value when the preceding condition holds.
                    : parent.CrossoverProbability; // Use this alternative when the preceding condition fails.

            var trial = // Keep the trial local to the operation that uses it below.
                new DeControlParameters( // Construct the value used for the proposed trial representation before invoking its consumers.
                    trialF, // Supply trialF as input 1 to DeControlParameters.
                    trialCr); // Supply trialCr as input 2 to DeControlParameters.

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

            if (item.Accepted) // Use the completed condition to select whether this branch may proceed.
            { // Keep the work that depends on this condition within the guarded path.
                buffers.AcceptTrial( // Perform the accept trial operation before continuing with this path.
                    target); // Pass the target candidate index to AcceptTrial.
            } // Rejoin the enclosing operation after handling this condition.
        } // Finish the current indexed update before advancing target.
    } // Finish publication of this operation's outcome.

    private static void ValidateProbability( // Check the supplied state or options before letting downstream operations use them.
        double value, // Receive the value through the double contract.
        string parameterName) // Receive the parameter name through the string contract.
    { // Check the preconditions handled by ValidateProbability.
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
} // End the scope of the members that make up JdeParameterAdaptationPolicy.