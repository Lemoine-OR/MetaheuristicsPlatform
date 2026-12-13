namespace MetaheuristicsPlatform.Algorithms.TS;

/// <summary>
/// Feedback supplied to a reactive tabu-tenure controller after a visited configuration
/// has been recorded.
/// </summary>
public readonly struct ReactiveTabuTenureContext
{
    public ReactiveTabuTenureContext(
        long iteration,
        in TabuSearchRepetitionObservation repetition,
        double currentObjective,
        double bestObjective)
    {
        Iteration = iteration;
        Repetition = repetition;
        CurrentObjective = currentObjective;
        BestObjective = bestObjective;
    }

    /// <summary>Iteration index recorded at the checkpoint.</summary>
    public long Iteration { get; }
    public TabuSearchRepetitionObservation Repetition { get; }
    /// <summary>Objective of the current search state.</summary>
    public double CurrentObjective { get; }
    /// <summary>Best objective observed by the run at this checkpoint.</summary>
    public double BestObjective { get; }
}
