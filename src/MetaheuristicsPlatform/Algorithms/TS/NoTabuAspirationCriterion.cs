using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.

namespace MetaheuristicsPlatform.Algorithms.TS; // Keep tabu search policies and trajectory implementations in the same family.

/// <summary>
/// Disables aspiration. Tabu candidates can therefore be rejected before objective evaluation.
/// </summary>
public sealed class NoTabuAspirationCriterion : ITabuAspirationCriterion // Provide the ITabuAspirationCriterion contract through NoTabuAspirationCriterion.
{ // Keep the implementation and owned state for NoTabuAspirationCriterion within this type.
    /// <summary>Gets whether a tabu candidate objective must be evaluated before the criterion can reject it. False enables a zero-evaluation fast rejection path.</summary>
    public bool RequiresCandidateObjective => false; // Gets whether a tabu candidate objective must be evaluated before the criterion can reject it. False enables a zero-evaluation fast rejection path.

    /// <summary>Determines whether this candidate may override its tabu status.</summary>
    /// <param name="context">Candidate and trajectory state available to the aspiration rule.</param>
    /// <param name="sense">Optimization direction used for objective comparisons.</param>
    /// <returns>True when the candidate meets the aspiration rule.</returns>
    public bool IsAspirational( // Determines whether this candidate may override its tabu status.
        in TabuAspirationContext context, // Candidate and trajectory state available to the aspiration rule.
        OptimizationSense sense) => // Optimization direction used for objective comparisons.
        false; // Produce the result of IsAspirational from this expression.
} // End the scope of the members that make up NoTabuAspirationCriterion.
