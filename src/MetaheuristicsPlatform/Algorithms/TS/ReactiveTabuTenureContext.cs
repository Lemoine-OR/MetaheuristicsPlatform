namespace MetaheuristicsPlatform.Algorithms.TS;

/// <summary>
/// Feedback supplied to a reactive tabu-tenure controller after a visited configuration
/// has been recorded.
/// </summary>
public readonly struct ReactiveTabuTenureContext
{
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="iteration">Search iteration associated with the observation.</param>
    /// <param name="repetition">Repetition information available for the current configuration.</param>
    /// <param name="currentObjective">Objective of the solution occupied at the checkpoint.</param>
    /// <param name="bestObjective">Best objective observed by the run at this checkpoint.</param>
    public ReactiveTabuTenureContext(
        long iteration,
        in TabuSearchRepetitionObservation repetition,
        double currentObjective,
        double bestObjective)
    { // Establish the initial state of ReactiveTabuTenureContext.
        Iteration = iteration;
        Repetition = repetition;
        CurrentObjective = currentObjective;
        BestObjective = bestObjective;
    } // Complete ReactiveTabuTenureContext construction after its initialization steps.

    /// <summary>Iteration index recorded at the checkpoint.</summary>
    public long Iteration { get; }
    /// <summary>The configuration repetition observed at this update.</summary>
    public TabuSearchRepetitionObservation Repetition { get; }
    /// <summary>Objective of the current search state.</summary>
    public double CurrentObjective { get; }
    /// <summary>Best objective observed by the run at this checkpoint.</summary>
    public double BestObjective { get; }
}
