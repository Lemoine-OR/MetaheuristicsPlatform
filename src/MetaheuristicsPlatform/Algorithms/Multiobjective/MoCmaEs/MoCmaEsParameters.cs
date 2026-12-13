using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.MoCmaEs; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multiobjective.MoCmaEs namespace.
/// <summary>Defines the settings passed to the Mo Cma Es implementation.</summary>
public sealed class MoCmaEsParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through MoCmaEsParameters.
{ // Keep the implementation and owned state for MoCmaEsParameters within this type.
    /// <summary>Gets the configured population size for the search.</summary>
    public int PopulationSize { get; init; } = 40; // Pass the configured population budget to the algorithm.
    /// <summary>Gets the configured generation limit.</summary>
    public int MaximumGenerations { get; init; } = 200; // Expose the generation budget independently of the stopping criterion.
    /// <summary>Gets the configured initial step size fraction for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.2</c>.</remarks>
    public double InitialStepSizeFraction { get; init; } = 0.2; // Gets the configured initial step size fraction for the search.
    /// <summary>Gets the configured covariance learning rate for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.2</c>.</remarks>
    public double CovarianceLearningRate { get; init; } = 0.2; // Gets the configured covariance learning rate for the search.
    /// <summary>Gets the configured success target for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.2</c>.</remarks>
    public double SuccessTarget { get; init; } = 0.2; // Gets the configured success target for the search.
    /// <summary>Gets the configured step size damping for the search.</summary>
    /// <remarks>The property initializer supplies <c>1.0</c>.</remarks>
    public double StepSizeDamping { get; init; } = 1.0; // Gets the configured step size damping for the search.
    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (PopulationSize < 4) throw new ArgumentOutOfRangeException(nameof(PopulationSize)); // Reject the invalid input or state before the remaining operation can use it.
        if (MaximumGenerations <= 0) throw new ArgumentOutOfRangeException(nameof(MaximumGenerations)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(InitialStepSizeFraction) || InitialStepSizeFraction <= 0) throw new ArgumentOutOfRangeException(nameof(InitialStepSizeFraction)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(CovarianceLearningRate) || CovarianceLearningRate <= 0 || CovarianceLearningRate >= 1) throw new ArgumentOutOfRangeException(nameof(CovarianceLearningRate)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(SuccessTarget) || SuccessTarget <= 0 || SuccessTarget >= 1) throw new ArgumentOutOfRangeException(nameof(SuccessTarget)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(StepSizeDamping) || StepSizeDamping <= 0) throw new ArgumentOutOfRangeException(nameof(StepSizeDamping)); // Reject the invalid input or state before the remaining operation can use it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up MoCmaEsParameters.
