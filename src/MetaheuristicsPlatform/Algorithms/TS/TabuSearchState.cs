namespace MetaheuristicsPlatform.Algorithms.TS;

/// <summary>
/// Algorithm-specific counters exposed through the common OptimizationContext state.
/// </summary>
public readonly struct TabuSearchState
{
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
    public TabuSearchState(
        double currentObjective,
        double bestObjective,
        long movesExamined,
        long applicableMoves,
        long candidateEvaluations,
        long deltaEvaluations,
        long fullEvaluations,
        long tabuRejections,
        long aspirationOverrides,
        long selectedMoves,
        long improvingMoves,
        long equalMoves,
        long worseningMoves,
        int activeTabuAttributes,
        int lastTabuTenure)
    { // Establish the initial state of TabuSearchState.
        CurrentObjective = currentObjective;
        BestObjective = bestObjective;
        MovesExamined = movesExamined;
        ApplicableMoves = applicableMoves;
        CandidateEvaluations = candidateEvaluations;
        DeltaEvaluations = deltaEvaluations;
        FullEvaluations = fullEvaluations;
        TabuRejections = tabuRejections;
        AspirationOverrides = aspirationOverrides;
        SelectedMoves = selectedMoves;
        ImprovingMoves = improvingMoves;
        EqualMoves = equalMoves;
        WorseningMoves = worseningMoves;
        ActiveTabuAttributes = activeTabuAttributes;
        LastTabuTenure = lastTabuTenure;
    } // Complete TabuSearchState construction after its initialization steps.

    /// <summary>Objective of the current search state.</summary>
    public double CurrentObjective { get; }
    /// <summary>Best objective recorded at this checkpoint.</summary>
    public double BestObjective { get; }
    /// <summary>Number of neighborhood moves examined.</summary>
    public long MovesExamined { get; }
    /// <summary>Number of examined moves that were applicable.</summary>
    public long ApplicableMoves { get; }
    /// <summary>Number of evaluations attributed to candidate proposals.</summary>
    public long CandidateEvaluations { get; }
    /// <summary>Number of evaluations attributed to the delta path.</summary>
    public long DeltaEvaluations { get; }
    /// <summary>Number of evaluations attributed to the full evaluation path.</summary>
    public long FullEvaluations { get; }
    /// <summary>Number of proposals rejected by the tabu rule.</summary>
    public long TabuRejections { get; }
    /// <summary>Number of tabu restrictions overridden by aspiration.</summary>
    public long AspirationOverrides { get; }
    /// <summary>Number of moves selected to advance the search.</summary>
    public long SelectedMoves { get; }
    /// <summary>The number of accepted moves that improved the incumbent objective.</summary>
    public long ImprovingMoves { get; }
    /// <summary>The number of accepted moves at the same objective as the incumbent.</summary>
    public long EqualMoves { get; }
    /// <summary>The number of accepted moves that worsened the incumbent objective.</summary>
    public long WorseningMoves { get; }
    /// <summary>Number of attributes currently restricted by tabu memory.</summary>
    public int ActiveTabuAttributes { get; }
    /// <summary>The tenure recorded for the most recent tabu registration.</summary>
    public int LastTabuTenure { get; }
}
