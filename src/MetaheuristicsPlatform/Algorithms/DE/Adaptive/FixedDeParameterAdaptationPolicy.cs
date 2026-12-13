using MetaheuristicsPlatform.Algorithms.DE.Random; // Bring the MetaheuristicsPlatform.Algorithms.DE.Random contracts into scope for this file.

namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep adaptive differential evolution variants with their parameter policies.

/// <summary>
/// Fixed F/CR policy representing classical Differential Evolution.
/// </summary>
public sealed class FixedDeParameterAdaptationPolicy : // Keep the state and operations for FixedDeParameterAdaptationPolicy together.
    IDeParameterAdaptationPolicy // Provide the IDeParameterAdaptationPolicy contract through this implementation.
{ // Keep the implementation and owned state for FixedDeParameterAdaptationPolicy within this type.
    private readonly DeControlParameters _parameters; // Keep the parameters as state owned by this type.

    /// <summary>Creates the policy with the supplied configuration.</summary>
    /// <param name="differentialWeight">Scale applied to the difference vector during mutation.</param>
    /// <param name="crossoverProbability">Probability used by the crossover decision.</param>
    public FixedDeParameterAdaptationPolicy( // Creates the policy with the supplied configuration.
        double differentialWeight, // Scale applied to the difference vector during mutation.
        double crossoverProbability) // Probability used by the crossover decision.
    { // Establish the initial state of FixedDeParameterAdaptationPolicy.
        _parameters = // Update the method-specific settings for the current search step.
            new DeControlParameters( // Use this value for the parameters update.
                differentialWeight, // Supply differentialWeight as input 1 to DeControlParameters.
                crossoverProbability); // Supply crossoverProbability as input 2 to DeControlParameters.

        _parameters.Validate(); // Check the preconditions enforced by Validate before continuing.
    } // Complete FixedDeParameterAdaptationPolicy construction after its initialization steps.

    /// <summary>Gets the stable identifier of the adaptation policy.</summary>
    public string Id => // Expose the id through this member.
        "fixed"; // Resolve the value returned as the id.

    /// <summary>Gets the adaptation strategy category.</summary>
    public DeParameterAdaptationKind Kind => // Expose the kind through this member.
        DeParameterAdaptationKind.Fixed; // Resolve the value returned as the kind.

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
                in _parameters); // Pass the method-specific settings to SetParent.

            buffers.SetTrial( // Write the proposed candidate into trial storage before comparing it with its parent.
                target, // Pass the target candidate index to SetTrial.
                in _parameters); // Pass the method-specific settings to SetTrial.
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
            buffers.SetTrial( // Write the proposed candidate into trial storage before comparing it with its parent.
                target, // Pass the target candidate index to SetTrial.
                in _parameters); // Pass the method-specific settings to SetTrial.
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

        // Classical fixed DE has no adaptive state to update.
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
} // End the scope of the members that make up FixedDeParameterAdaptationPolicy.