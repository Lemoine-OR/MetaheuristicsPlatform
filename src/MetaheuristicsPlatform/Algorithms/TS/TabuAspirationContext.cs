namespace MetaheuristicsPlatform.Algorithms.TS; // Keep tabu search policies and trajectory implementations in the same family.

/// <summary>
/// Candidate information supplied to a tabu aspiration criterion.
/// </summary>
public readonly struct TabuAspirationContext // Carry the values associated with TabuAspirationContext in a value type.
{ // Keep the implementation and owned state for TabuAspirationContext within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="iteration">Search iteration associated with the observation.</param>
    /// <param name="evaluationIndex">Evaluation counter associated with this decision.</param>
    /// <param name="currentObjective">Objective of the solution occupied at the checkpoint.</param>
    /// <param name="bestObjective">Best objective observed by the run at this checkpoint.</param>
    /// <param name="candidateObjective">Objective of the proposal evaluated by the decision.</param>
    public TabuAspirationContext( // Initializes the component with the supplied settings.
        long iteration, // Search iteration associated with the observation.
        long evaluationIndex, // Evaluation counter associated with this decision.
        double currentObjective, // Objective of the solution occupied at the checkpoint.
        double bestObjective, // Best objective observed by the run at this checkpoint.
        double candidateObjective) // Objective of the proposal evaluated by the decision.
    { // Establish the initial state of TabuAspirationContext.
        Iteration = iteration; // Set the iteration for later work on this path.
        EvaluationIndex = evaluationIndex; // Set the evaluation index for later work on this path.
        CurrentObjective = currentObjective; // Set the current objective for later work on this path.
        BestObjective = bestObjective; // Set the best objective for later work on this path.
        CandidateObjective = candidateObjective; // Set the candidate objective for later work on this path.
    } // Complete TabuAspirationContext construction after its initialization steps.

    /// <summary>Iteration index recorded at the checkpoint.</summary>
    public long Iteration { get; } // Iteration index recorded at the checkpoint.
    /// <summary>The evaluation counter associated with the candidate move.</summary>
    public long EvaluationIndex { get; } // The evaluation counter associated with the candidate move.
    /// <summary>Objective of the current search state.</summary>
    public double CurrentObjective { get; } // Objective of the current search state.
    /// <summary>Best objective observed by the run at this checkpoint.</summary>
    public double BestObjective { get; } // Best objective observed by the run at this checkpoint.
    /// <summary>Objective of the proposed candidate.</summary>
    public double CandidateObjective { get; } // Objective of the proposed candidate.
} // End the scope of the members that make up TabuAspirationContext.
