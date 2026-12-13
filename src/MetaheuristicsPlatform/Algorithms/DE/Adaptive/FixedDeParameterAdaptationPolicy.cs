using MetaheuristicsPlatform.Algorithms.DE.Random;

namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive;

/// <summary>
/// Fixed F/CR policy representing classical Differential Evolution.
/// </summary>
public sealed class FixedDeParameterAdaptationPolicy :
    IDeParameterAdaptationPolicy
{
    private readonly DeControlParameters _parameters;

    /// <summary>Creates the policy with the supplied configuration.</summary>
    /// <param name="differentialWeight">Scale applied to the difference vector during mutation.</param>
    /// <param name="crossoverProbability">Probability used by the crossover decision.</param>
    public FixedDeParameterAdaptationPolicy( // Creates the policy with the supplied configuration.
        double differentialWeight, // Scale applied to the difference vector during mutation.
        double crossoverProbability) // Probability used by the crossover decision.
    { // Establish the initial state of FixedDeParameterAdaptationPolicy.
        _parameters =
            new DeControlParameters(
                differentialWeight,
                crossoverProbability);

        _parameters.Validate();
    } // Complete FixedDeParameterAdaptationPolicy construction after its initialization steps.

    /// <summary>Gets the stable identifier of the adaptation policy.</summary>
    public string Id =>
        "fixed";

    /// <summary>Gets the adaptation strategy category.</summary>
    public DeParameterAdaptationKind Kind =>
        DeParameterAdaptationKind.Fixed;

    /// <summary>Initializes adaptation for a new run.</summary>
    /// <param name="buffers">Workspace for target-specific control parameters.</param>
    /// <param name="activePopulationSize">Number of active targets when the run starts.</param>
    public void Initialize( // Initializes adaptation for a new run.
        DeParameterBuffers buffers, // Workspace for target-specific control parameters.
        int activePopulationSize) // Number of active targets when the run starts.
    {
        ArgumentNullException.ThrowIfNull(buffers);

        ValidateActivePopulation(
            buffers,
            activePopulationSize);

        for (int target = 0;
             target < activePopulationSize;
             target++)
        {
            buffers.SetParent(
                target,
                in _parameters);

            buffers.SetTrial(
                target,
                in _parameters);
        }
    }

    /// <summary>Prepares control parameters for the active targets of the upcoming generation.</summary>
    /// <param name="context">Generation state used by the adaptation policy.</param>
    /// <param name="buffers">Workspace receiving the control parameters.</param>
    /// <param name="randomStreams">Target-owned random streams available to the policy.</param>
    public void PrepareGeneration( // Prepares control parameters for the active targets of the upcoming generation.
        in DeGenerationAdaptationContext context, // Generation state used by the adaptation policy.
        DeParameterBuffers buffers, // Workspace receiving the control parameters.
        DeTargetRandomStreams randomStreams) // Target-owned random streams available to the policy.
    {
        ArgumentNullException.ThrowIfNull(buffers);
        ArgumentNullException.ThrowIfNull(randomStreams);

        ValidateActivePopulation(
            buffers,
            context.ActivePopulationSize);

        for (int target = 0;
             target < context.ActivePopulationSize;
             target++)
        {
            buffers.SetTrial(
                target,
                in _parameters);
        }
    }

    /// <summary>Consumes selection feedback after a generation finishes.</summary>
    /// <param name="context">State of the completed generation.</param>
    /// <param name="buffers">Control-parameter workspace associated with this run.</param>
    /// <param name="feedback">Selection feedback for the processed targets.</param>
    public void CompleteGeneration( // Consumes selection feedback after a generation finishes.
        in DeGenerationAdaptationContext context, // State of the completed generation.
        DeParameterBuffers buffers, // Control-parameter workspace associated with this run.
        ReadOnlySpan<DeSelectionFeedback> feedback) // Selection feedback for the processed targets.
    {
        ArgumentNullException.ThrowIfNull(buffers);

        ValidateActivePopulation(
            buffers,
            context.ActivePopulationSize);

        if (feedback.Length !=
            context.ActivePopulationSize)
        {
            throw new ArgumentException(
                "Feedback length must match the active population size.",
                nameof(feedback));
        }

        // Classical fixed DE has no adaptive state to update.
    }

    private static void ValidateActivePopulation(
        DeParameterBuffers buffers,
        int activePopulationSize)
    { // Check the preconditions handled by ValidateActivePopulation.
        if (activePopulationSize <= 0 ||
            activePopulationSize > buffers.Capacity)
        {
            throw new ArgumentOutOfRangeException(
                nameof(activePopulationSize));
        }
    } // Return normally once the applicable validation checks have passed.
}