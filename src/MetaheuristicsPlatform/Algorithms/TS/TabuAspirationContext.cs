namespace MetaheuristicsPlatform.Algorithms.TS;

/// <summary>
/// Candidate information supplied to a tabu aspiration criterion.
/// </summary>
public readonly struct TabuAspirationContext
{
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="iteration">Search iteration associated with the observation.</param>
    /// <param name="evaluationIndex">Evaluation counter associated with this decision.</param>
    /// <param name="currentObjective">Objective of the solution occupied at the checkpoint.</param>
    /// <param name="bestObjective">Best objective observed by the run at this checkpoint.</param>
    /// <param name="candidateObjective">Objective of the proposal evaluated by the decision.</param>
    public TabuAspirationContext(
        long iteration,
        long evaluationIndex,
        double currentObjective,
        double bestObjective,
        double candidateObjective)
    { // Establish the initial state of TabuAspirationContext.
        Iteration = iteration;
        EvaluationIndex = evaluationIndex;
        CurrentObjective = currentObjective;
        BestObjective = bestObjective;
        CandidateObjective = candidateObjective;
    } // Complete TabuAspirationContext construction after its initialization steps.

    /// <summary>Iteration index recorded at the checkpoint.</summary>
    public long Iteration { get; }
    /// <summary>The evaluation counter associated with the candidate move.</summary>
    public long EvaluationIndex { get; }
    /// <summary>Objective of the current search state.</summary>
    public double CurrentObjective { get; }
    /// <summary>Best objective observed by the run at this checkpoint.</summary>
    public double BestObjective { get; }
    /// <summary>Objective of the proposed candidate.</summary>
    public double CandidateObjective { get; }
}
