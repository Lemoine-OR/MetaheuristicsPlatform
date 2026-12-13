using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.Constraints.HomaifarPenaltyGa; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Constraints.HomaifarPenaltyGa namespace.

/// <summary>Defines the settings passed to the Homaifar Penalty Ga implementation.</summary>
public sealed class HomaifarPenaltyGaParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through HomaifarPenaltyGaParameters.
{ // Keep the implementation and owned state for HomaifarPenaltyGaParameters within this type.
    /// <summary>Gets the configured population size for the search.</summary>
    public int PopulationSize { get; init; } = 60; // Pass the configured population budget to the algorithm.
    /// <summary>Gets the configured generation limit.</summary>
    public int MaximumGenerations { get; init; } = 150; // Expose the generation budget independently of the stopping criterion.
    /// <summary>Gets the configured probability of attempting crossover.</summary>
    public double CrossoverProbability { get; init; } = 0.9; // Supply the probability used by the recombination decision.
    /// <summary>Gets the configured probability of attempting mutation.</summary>
    public double MutationProbability { get; init; } = -1.0; // Supply the probability used by the mutation decision.
    /// <summary>Distribution index controlling the spread of simulated-binary or polynomial variation.</summary>
    public double DistributionIndex { get; init; } = 20.0; // Distribution index controlling the spread of simulated-binary or polynomial variation.
    /// <summary>Upper bounds separating the configured violation levels.</summary>
    public IReadOnlyList<IReadOnlyList<double>> ViolationLevelUpperBounds { get; init; } = Array.Empty<IReadOnlyList<double>>(); // Upper bounds separating the configured violation levels.
    /// <summary>Coefficients used to scale constraint penalties.</summary>
    public IReadOnlyList<IReadOnlyList<double>> PenaltyCoefficients { get; init; } = Array.Empty<IReadOnlyList<double>>(); // Coefficients used to scale constraint penalties.
    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (PopulationSize < 4) throw new ArgumentOutOfRangeException(nameof(PopulationSize)); // Reject the invalid input or state before the remaining operation can use it.
        if (MaximumGenerations <= 0) throw new ArgumentOutOfRangeException(nameof(MaximumGenerations)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(CrossoverProbability) || CrossoverProbability < 0.0 || CrossoverProbability > 1.0) throw new ArgumentOutOfRangeException(nameof(CrossoverProbability)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(MutationProbability) || MutationProbability > 1.0) throw new ArgumentOutOfRangeException(nameof(MutationProbability)); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(DistributionIndex) || DistributionIndex <= 0.0) throw new ArgumentOutOfRangeException(nameof(DistributionIndex)); // Reject the invalid input or state before the remaining operation can use it.
        if (ViolationLevelUpperBounds.Count == 0 || PenaltyCoefficients.Count != ViolationLevelUpperBounds.Count) throw new ArgumentException("One level/coefficient vector is required per constrained component."); // Reject the invalid input or state before the remaining operation can use it.
        for(int j=0;j<ViolationLevelUpperBounds.Count;j++){var bounds=ViolationLevelUpperBounds[j];var coefficients=PenaltyCoefficients[j];if(bounds.Count==0||coefficients.Count!=bounds.Count)throw new ArgumentException("Each constrained component requires aligned level and coefficient vectors.");double previous=0.0;for(int i=0;i<bounds.Count;i++){if(!double.IsFinite(bounds[i])||bounds[i]<=previous)throw new ArgumentException("Violation level bounds must be finite and strictly increasing.");if(!double.IsFinite(coefficients[i])||coefficients[i]<0.0)throw new ArgumentException("Penalty coefficients must be finite and nonnegative.");previous=bounds[i];}} // Process the indexed range using j to select the current entry.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up HomaifarPenaltyGaParameters.
