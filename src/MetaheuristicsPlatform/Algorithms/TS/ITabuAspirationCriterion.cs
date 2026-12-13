using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.

namespace MetaheuristicsPlatform.Algorithms.TS; // Keep tabu search policies and trajectory implementations in the same family.

/// <summary>
/// Decides whether a tabu candidate is allowed to override its tabu status.
/// </summary>
public interface ITabuAspirationCriterion // Define the contract that implementations of ITabuAspirationCriterion must supply.
{ // Keep the implementation and owned state for ITabuAspirationCriterion within this type.
    /// <summary>
    /// Gets whether a tabu candidate objective must be evaluated before the criterion
    /// can reject it. False enables a zero-evaluation fast rejection path.
    /// </summary>
    bool RequiresCandidateObjective { get; } // Expose the requires candidate objective through this member.

    /// <summary>Determines whether this candidate may override its tabu status.</summary>
    /// <param name="context">Candidate and trajectory state available to the aspiration rule.</param>
    /// <param name="sense">Optimization direction used for objective comparisons.</param>
    /// <returns>True when the candidate meets the aspiration rule.</returns>
    bool IsAspirational( // Determines whether this candidate may override its tabu status.
        in TabuAspirationContext context, // Candidate and trajectory state available to the aspiration rule.
        OptimizationSense sense); // Optimization direction used for objective comparisons.
} // End the scope of the members that make up ITabuAspirationCriterion.
