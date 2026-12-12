namespace MetaheuristicsPlatform.Core; // Keep the shared problem contract in the platform core.

/// <summary>
/// Defines the problem-facing contract shared by all metaheuristics.
/// </summary>
/// <typeparam name="TSolution">Solution representation evaluated by the problem.</typeparam>
public interface IOptimizationProblem<in TSolution> // Allow consumers to evaluate problem-specific candidates through the common API.
{ // Separate objective definition from the search engine's state.
    /// <summary>Gets the optimization sense.</summary>
    OptimizationSense Sense { get; } // Expose the problem's direction for comparison and stopping decisions.

    /// <summary>Evaluates one candidate solution.</summary>
    /// <param name="solution">Candidate represented in the problem's solution type.</param>
    /// <returns>The objective value in the direction specified by <see cref="Sense"/>.</returns>
    double Evaluate(TSolution solution); // Define the objective callback used to evaluate a candidate.
} // The problem supplies objective values while optimizers control the search lifecycle.
