namespace MetaheuristicsPlatform.Execution;

/// <summary>
/// Implemented by optimization problems that can describe evaluation scheduling characteristics.
/// </summary>
public interface IEvaluationCharacteristicsProvider
{
    /// <summary>Gets the concurrency capability, expected cost, and timing variability of candidate evaluation.</summary>
    /// <remarks>Declare parallel support only when concurrent evaluations against this problem instance are safe.</remarks>
    EvaluationCharacteristics EvaluationCharacteristics { get; } // Gets the concurrency capability, expected cost, and timing variability of candidate evaluation.
}