namespace MetaheuristicsPlatform.Algorithms.TS;

/// <summary>
/// Reactive Tabu Search counters exposed through OptimizationContext.
/// </summary>
public readonly struct ReactiveTabuSearchState
{
    public ReactiveTabuSearchState(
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
        int activeTabuAttributes,
        int currentTabuTenure,
        int trackedConfigurations,
        long repeatedConfigurations,
        long lastCycleLength,
        double movingAverageCycleLength,
        long tenureChanges,
        int frequencyTrackedAttributes,
        long intensificationRestarts,
        long diversificationPhases,
        long diversificationMoves,
        int diversificationMovesRemaining,
        long iterationsSinceBestImprovement)
    {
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
        ActiveTabuAttributes = activeTabuAttributes;
        CurrentTabuTenure = currentTabuTenure;
        TrackedConfigurations = trackedConfigurations;
        RepeatedConfigurations = repeatedConfigurations;
        LastCycleLength = lastCycleLength;
        MovingAverageCycleLength = movingAverageCycleLength;
        TenureChanges = tenureChanges;
        FrequencyTrackedAttributes = frequencyTrackedAttributes;
        IntensificationRestarts = intensificationRestarts;
        DiversificationPhases = diversificationPhases;
        DiversificationMoves = diversificationMoves;
        DiversificationMovesRemaining = diversificationMovesRemaining;
        IterationsSinceBestImprovement = iterationsSinceBestImprovement;
    }

    /// <summary>Objective of the current search state.</summary>
    public double CurrentObjective { get; }
    /// <summary>Best objective recorded at this checkpoint.</summary>
    public double BestObjective { get; }
    /// <summary>Number of neighborhood moves examined.</summary>
    public long MovesExamined { get; }
    /// <summary>Number of examined moves that were applicable.</summary>
    public long ApplicableMoves { get; }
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
    /// <summary>Number of attributes currently restricted by tabu memory.</summary>
    public int ActiveTabuAttributes { get; }
    public int CurrentTabuTenure { get; }
    public int TrackedConfigurations { get; }
    public long RepeatedConfigurations { get; }
    public long LastCycleLength { get; }
    public double MovingAverageCycleLength { get; }
    public long TenureChanges { get; }
    public int FrequencyTrackedAttributes { get; }
    public long IntensificationRestarts { get; }
    public long DiversificationPhases { get; }
    public long DiversificationMoves { get; }
    public int DiversificationMovesRemaining { get; }
    public long IterationsSinceBestImprovement { get; }
}
