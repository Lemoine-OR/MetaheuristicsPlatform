namespace MetaheuristicsPlatform.Execution; // Keep the following types in the MetaheuristicsPlatform.Execution namespace.

/// <summary>
/// Implemented by optimization problems that can describe evaluation scheduling characteristics.
/// </summary>
public interface IEvaluationCharacteristicsProvider // Define the contract that implementations of IEvaluationCharacteristicsProvider must supply.
{ // Keep the implementation and owned state for IEvaluationCharacteristicsProvider within this type.
    /// <summary>Gets the concurrency capability, expected cost, and timing variability of candidate evaluation.</summary>
    /// <remarks>Declare parallel support only when concurrent evaluations against this problem instance are safe.</remarks>
    EvaluationCharacteristics EvaluationCharacteristics { get; } // Gets the concurrency capability, expected cost, and timing variability of candidate evaluation.
} // End the scope of the members that make up IEvaluationCharacteristicsProvider.