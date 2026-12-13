namespace MetaheuristicsPlatform.Algorithms.TS; // Keep tabu search policies and trajectory implementations in the same family.

/// <summary>
/// Algorithm-specific counters exposed through the common OptimizationContext state.
/// </summary>
public readonly struct TabuSearchState // Carry the values associated with TabuSearchState in a value type.
{ // Keep the implementation and owned state for TabuSearchState within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="currentObjective">Objective of the solution occupied at the checkpoint.</param>
    /// <param name="bestObjective">Best objective observed by the run at this checkpoint.</param>
    /// <param name="movesExamined">Number of neighborhood proposals examined.</param>
    /// <param name="applicableMoves">Number of proposals that were applicable.</param>
    /// <param name="candidateEvaluations">Number of evaluations attributed to candidate proposals.</param>
    /// <param name="deltaEvaluations">Number of candidate evaluations attributed to the delta path.</param>
    /// <param name="fullEvaluations">Number of candidate evaluations attributed to the full evaluation path.</param>
    /// <param name="tabuRejections">Number of proposals rejected by tabu memory.</param>
    /// <param name="aspirationOverrides">Number of tabu restrictions overridden by aspiration.</param>
    /// <param name="selectedMoves">Number of moves selected to advance the trajectory.</param>
    /// <param name="improvingMoves">Number of selected moves classified as improving.</param>
    /// <param name="equalMoves">Number of selected moves with equal objective.</param>
    /// <param name="worseningMoves">Number of selected moves classified as worsening.</param>
    /// <param name="activeTabuAttributes">Number of attributes currently restricted by tabu memory.</param>
    /// <param name="lastTabuTenure">Most recent tenure used to register a tabu restriction.</param>
    public TabuSearchState( // Initializes the component with the supplied settings.
        double currentObjective, // Objective of the solution occupied at the checkpoint.
        double bestObjective, // Best objective observed by the run at this checkpoint.
        long movesExamined, // Number of neighborhood proposals examined.
        long applicableMoves, // Number of proposals that were applicable.
        long candidateEvaluations, // Number of evaluations attributed to candidate proposals.
        long deltaEvaluations, // Number of candidate evaluations attributed to the delta path.
        long fullEvaluations, // Number of candidate evaluations attributed to the full evaluation path.
        long tabuRejections, // Number of proposals rejected by tabu memory.
        long aspirationOverrides, // Number of tabu restrictions overridden by aspiration.
        long selectedMoves, // Number of moves selected to advance the trajectory.
        long improvingMoves, // Number of selected moves classified as improving.
        long equalMoves, // Number of selected moves with equal objective.
        long worseningMoves, // Number of selected moves classified as worsening.
        int activeTabuAttributes, // Number of attributes currently restricted by tabu memory.
        int lastTabuTenure) // Most recent tenure used to register a tabu restriction.
    { // Establish the initial state of TabuSearchState.
        CurrentObjective = currentObjective; // Set the current objective for later work on this path.
        BestObjective = bestObjective; // Set the best objective for later work on this path.
        MovesExamined = movesExamined; // Set the moves examined for later work on this path.
        ApplicableMoves = applicableMoves; // Set the applicable moves for later work on this path.
        CandidateEvaluations = candidateEvaluations; // Set the candidate evaluations for later work on this path.
        DeltaEvaluations = deltaEvaluations; // Set the delta evaluations for later work on this path.
        FullEvaluations = fullEvaluations; // Set the full evaluations for later work on this path.
        TabuRejections = tabuRejections; // Set the tabu rejections for later work on this path.
        AspirationOverrides = aspirationOverrides; // Set the aspiration overrides for later work on this path.
        SelectedMoves = selectedMoves; // Set the selected moves for later work on this path.
        ImprovingMoves = improvingMoves; // Set the improving moves for later work on this path.
        EqualMoves = equalMoves; // Set the equal moves for later work on this path.
        WorseningMoves = worseningMoves; // Set the worsening moves for later work on this path.
        ActiveTabuAttributes = activeTabuAttributes; // Set the active tabu attributes for later work on this path.
        LastTabuTenure = lastTabuTenure; // Set the last tabu tenure for later work on this path.
    } // Complete TabuSearchState construction after its initialization steps.

    /// <summary>Objective of the current search state.</summary>
    public double CurrentObjective { get; } // Objective of the current search state.
    /// <summary>Best objective recorded at this checkpoint.</summary>
    public double BestObjective { get; } // Best objective recorded at this checkpoint.
    /// <summary>Number of neighborhood moves examined.</summary>
    public long MovesExamined { get; } // Number of neighborhood moves examined.
    /// <summary>Number of examined moves that were applicable.</summary>
    public long ApplicableMoves { get; } // Number of examined moves that were applicable.
    /// <summary>Number of evaluations attributed to candidate proposals.</summary>
    public long CandidateEvaluations { get; } // Number of evaluations attributed to candidate proposals.
    /// <summary>Number of evaluations attributed to the delta path.</summary>
    public long DeltaEvaluations { get; } // Number of evaluations attributed to the delta path.
    /// <summary>Number of evaluations attributed to the full evaluation path.</summary>
    public long FullEvaluations { get; } // Number of evaluations attributed to the full evaluation path.
    /// <summary>Number of proposals rejected by the tabu rule.</summary>
    public long TabuRejections { get; } // Number of proposals rejected by the tabu rule.
    /// <summary>Number of tabu restrictions overridden by aspiration.</summary>
    public long AspirationOverrides { get; } // Number of tabu restrictions overridden by aspiration.
    /// <summary>Number of moves selected to advance the search.</summary>
    public long SelectedMoves { get; } // Number of moves selected to advance the search.
    /// <summary>The number of accepted moves that improved the incumbent objective.</summary>
    public long ImprovingMoves { get; } // The number of accepted moves that improved the incumbent objective.
    /// <summary>The number of accepted moves at the same objective as the incumbent.</summary>
    public long EqualMoves { get; } // The number of accepted moves at the same objective as the incumbent.
    /// <summary>The number of accepted moves that worsened the incumbent objective.</summary>
    public long WorseningMoves { get; } // The number of accepted moves that worsened the incumbent objective.
    /// <summary>Number of attributes currently restricted by tabu memory.</summary>
    public int ActiveTabuAttributes { get; } // Number of attributes currently restricted by tabu memory.
    /// <summary>The tenure recorded for the most recent tabu registration.</summary>
    public int LastTabuTenure { get; } // The tenure recorded for the most recent tabu registration.
} // End the scope of the members that make up TabuSearchState.
