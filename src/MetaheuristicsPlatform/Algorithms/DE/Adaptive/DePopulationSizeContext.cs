namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep adaptive differential evolution variants with their parameter policies.

/// <summary>Supplies the population and evaluation counts used by a differential-evolution size schedule.</summary>
/// <param name="InitialPopulationSize">Population size at initialization.</param>
/// <param name="CurrentPopulationSize">Population size at the current schedule checkpoint.</param>
/// <param name="MinimumPopulationSize">Lower population-size bound used by the schedule.</param>
/// <param name="FunctionEvaluations">Number of objective evaluations recorded so far.</param>
/// <param name="MaximumFunctionEvaluations">Objective-evaluation budget supplied to the schedule.</param>
public readonly record struct DePopulationSizeContext( // Keep the supplied values together in the DePopulationSizeContext record.
    int InitialPopulationSize, // Population size at initialization.
    int CurrentPopulationSize, // Population size at the current schedule checkpoint.
    int MinimumPopulationSize, // Lower population-size bound used by the schedule.
    long FunctionEvaluations, // Number of objective evaluations recorded so far.
    long MaximumFunctionEvaluations); // Objective-evaluation budget supplied to the schedule.