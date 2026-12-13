namespace MetaheuristicsPlatform.Classification; // Keep this catalog contract with its consumers.

/// <summary>
/// Describes how many candidate solutions are actively manipulated by a metaheuristic.
/// </summary>
public enum MetaheuristicSolutionModel // Classify how the implementation maintains active candidate solutions.
{ // Keep the serialized values explicit for callers.
    /// <summary>The method operates on one active candidate at a time.</summary>
    SingleSolution = 0, // Use this value for a method that manipulates one current point.
    /// <summary>The method maintains a population of active candidates.</summary>
    Population = 1, // Group methods whose state includes several active candidates.
    /// <summary>The number of active candidates may change during the run.</summary>
    VariablePopulation = 2, // Allow active candidate count to change during a run.
    /// <summary>The method combines more than one candidate-management model.</summary>
    Hybrid = 3 // Use this value when one candidate model would not describe the implementation.
} // The values above describe the supported choices.
