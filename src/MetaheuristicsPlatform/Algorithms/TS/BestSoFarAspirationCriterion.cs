using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.

namespace MetaheuristicsPlatform.Algorithms.TS; // Keep tabu search policies and trajectory implementations in the same family.

/// <summary>
/// Overrides tabu status when a candidate strictly improves the global best objective.
/// </summary>
public sealed class BestSoFarAspirationCriterion : ITabuAspirationCriterion // Provide the ITabuAspirationCriterion contract through BestSoFarAspirationCriterion.
{ // Keep the implementation and owned state for BestSoFarAspirationCriterion within this type.
    /// <summary>Gets whether a tabu candidate objective must be evaluated before the criterion can reject it. False enables a zero-evaluation fast rejection path.</summary>
    public bool RequiresCandidateObjective => true; // Gets whether a tabu candidate objective must be evaluated before the criterion can reject it. False enables a zero-evaluation fast rejection path.

    /// <summary>Determines whether this candidate may override its tabu status.</summary>
    /// <param name="context">Candidate and trajectory state available to the aspiration rule.</param>
    /// <param name="sense">Optimization direction used for objective comparisons.</param>
    /// <returns>True when the candidate meets the aspiration rule.</returns>
    public bool IsAspirational( // Determines whether this candidate may override its tabu status.
        in TabuAspirationContext context, // Candidate and trajectory state available to the aspiration rule.
        OptimizationSense sense) => // Optimization direction used for objective comparisons.
        sense.IsBetter( // Produce the result of IsAspirational from this expression.
            context.CandidateObjective, // Use context's candidate objective as an input to IsBetter.
            context.BestObjective); // Pass the best recorded objective to IsBetter.
} // End the scope of the members that make up BestSoFarAspirationCriterion.
