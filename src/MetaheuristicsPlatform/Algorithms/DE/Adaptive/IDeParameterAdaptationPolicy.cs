using MetaheuristicsPlatform.Algorithms.DE.Random;

namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive;

/// <summary>
/// Bulk generation-level parameter adaptation contract.
///
/// The contract is intentionally coarse-grained: policies prepare all target
/// parameters and consume all selection feedback once per generation. This avoids
/// forcing an interface dispatch into every dimension of the DE hot loop.
/// </summary>
public interface IDeParameterAdaptationPolicy
{
    /// <summary>Gets the stable identifier of the adaptation policy.</summary>
    string Id { get; }

    /// <summary>Gets the adaptation strategy category.</summary>
    DeParameterAdaptationKind Kind { get; }

    /// <summary>Initializes adaptation for a new run.</summary>
    /// <param name="buffers">Workspace for target-specific control parameters.</param>
    /// <param name="activePopulationSize">Number of active targets when the run starts.</param>
    void Initialize(
        DeParameterBuffers buffers,
        int activePopulationSize);

    /// <summary>Prepares control parameters for the active targets of the upcoming generation.</summary>
    /// <param name="context">Generation state used by the adaptation policy.</param>
    /// <param name="buffers">Workspace receiving the control parameters.</param>
    /// <param name="randomStreams">Target-owned random streams available to the policy.</param>
    void PrepareGeneration(
        in DeGenerationAdaptationContext context,
        DeParameterBuffers buffers,
        DeTargetRandomStreams randomStreams);

    /// <summary>Consumes selection feedback after a generation finishes.</summary>
    /// <param name="context">State of the completed generation.</param>
    /// <param name="buffers">Control-parameter workspace associated with this run.</param>
    /// <param name="feedback">Selection feedback for the processed targets.</param>
    void CompleteGeneration(
        in DeGenerationAdaptationContext context,
        DeParameterBuffers buffers,
        ReadOnlySpan<DeSelectionFeedback> feedback);
}