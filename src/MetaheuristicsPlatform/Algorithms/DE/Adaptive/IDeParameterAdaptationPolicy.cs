using MetaheuristicsPlatform.Algorithms.DE.Random; // Bring the MetaheuristicsPlatform.Algorithms.DE.Random contracts into scope for this file.

namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep adaptive differential evolution variants with their parameter policies.

/// <summary>
/// Bulk generation-level parameter adaptation contract.
///
/// The contract is intentionally coarse-grained: policies prepare all target
/// parameters and consume all selection feedback once per generation. This avoids
/// forcing an interface dispatch into every dimension of the DE hot loop.
/// </summary>
public interface IDeParameterAdaptationPolicy // Define the contract that implementations of IDeParameterAdaptationPolicy must supply.
{ // Keep the implementation and owned state for IDeParameterAdaptationPolicy within this type.
    /// <summary>Gets the stable identifier of the adaptation policy.</summary>
    string Id { get; } // Gets the stable identifier of the adaptation policy.

    /// <summary>Gets the adaptation strategy category.</summary>
    DeParameterAdaptationKind Kind { get; } // Gets the adaptation strategy category.

    /// <summary>Initializes adaptation for a new run.</summary>
    /// <param name="buffers">Workspace for target-specific control parameters.</param>
    /// <param name="activePopulationSize">Number of active targets when the run starts.</param>
    void Initialize( // Initializes adaptation for a new run.
        DeParameterBuffers buffers, // Workspace for target-specific control parameters.
        int activePopulationSize); // Number of active targets when the run starts.

    /// <summary>Prepares control parameters for the active targets of the upcoming generation.</summary>
    /// <param name="context">Generation state used by the adaptation policy.</param>
    /// <param name="buffers">Workspace receiving the control parameters.</param>
    /// <param name="randomStreams">Target-owned random streams available to the policy.</param>
    void PrepareGeneration( // Prepares control parameters for the active targets of the upcoming generation.
        in DeGenerationAdaptationContext context, // Generation state used by the adaptation policy.
        DeParameterBuffers buffers, // Workspace receiving the control parameters.
        DeTargetRandomStreams randomStreams); // Target-owned random streams available to the policy.

    /// <summary>Consumes selection feedback after a generation finishes.</summary>
    /// <param name="context">State of the completed generation.</param>
    /// <param name="buffers">Control-parameter workspace associated with this run.</param>
    /// <param name="feedback">Selection feedback for the processed targets.</param>
    void CompleteGeneration( // Consumes selection feedback after a generation finishes.
        in DeGenerationAdaptationContext context, // State of the completed generation.
        DeParameterBuffers buffers, // Control-parameter workspace associated with this run.
        ReadOnlySpan<DeSelectionFeedback> feedback); // Selection feedback for the processed targets.
} // End the scope of the members that make up IDeParameterAdaptationPolicy.