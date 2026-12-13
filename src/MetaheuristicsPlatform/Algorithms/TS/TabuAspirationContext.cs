namespace MetaheuristicsPlatform.Algorithms.TS;

/// <summary>
/// Candidate information supplied to a tabu aspiration criterion.
/// </summary>
public readonly struct TabuAspirationContext
{
    public TabuAspirationContext(
        long iteration,
        long evaluationIndex,
        double currentObjective,
        double bestObjective,
        double candidateObjective)
    {
        Iteration = iteration;
        EvaluationIndex = evaluationIndex;
        CurrentObjective = currentObjective;
        BestObjective = bestObjective;
        CandidateObjective = candidateObjective;
    }

    /// <summary>Iteration index recorded at the checkpoint.</summary>
    public long Iteration { get; }
    public long EvaluationIndex { get; }
    /// <summary>Objective of the current search state.</summary>
    public double CurrentObjective { get; }
    /// <summary>Best objective observed by the run at this checkpoint.</summary>
    public double BestObjective { get; }
    /// <summary>Objective of the proposed candidate.</summary>
    public double CandidateObjective { get; }
}
