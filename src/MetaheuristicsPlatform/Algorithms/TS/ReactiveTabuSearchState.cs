namespace MetaheuristicsPlatform.Algorithms.TS;

/// <summary>
/// Reactive Tabu Search counters exposed through OptimizationContext.
/// </summary>
public readonly struct ReactiveTabuSearchState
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
    /// <param name="activeTabuAttributes">Number of attributes currently restricted by tabu memory.</param>
    /// <param name="currentTabuTenure">Tenure currently used to register moves as tabu.</param>
    /// <param name="trackedConfigurations">Number of configurations tracked by the repetition memory.</param>
    /// <param name="repeatedConfigurations">Number of repeated configurations observed.</param>
    /// <param name="lastCycleLength">Most recent length reported for a repetition cycle.</param>
    /// <param name="movingAverageCycleLength">Moving estimate of the length of repetition cycles.</param>
    /// <param name="tenureChanges">Number of changes recorded for tabu tenure.</param>
    /// <param name="frequencyTrackedAttributes">Number of attributes retained by frequency memory.</param>
    /// <param name="intensificationRestarts">Number of restarts attributed to intensification.</param>
    /// <param name="diversificationPhases">Number of diversification phases recorded.</param>
    /// <param name="diversificationMoves">Number of diversification moves requested or recorded in the associated state.</param>
    /// <param name="diversificationMovesRemaining">Number of diversification moves still scheduled.</param>
    /// <param name="iterationsSinceBestImprovement">Number of steps elapsed since the last best-so-far improvement.</param>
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
    { // Establish the initial state of ReactiveTabuSearchState.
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
    } // Complete ReactiveTabuSearchState construction after its initialization steps.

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
    /// <summary>Number of attributes currently restricted by tabu memory.</summary>
    public int ActiveTabuAttributes { get; }
    /// <summary>The tenure currently used by the reactive search.</summary>
    public int CurrentTabuTenure { get; }
    /// <summary>Number of configurations tracked by the repetition memory.</summary>
    public int TrackedConfigurations { get; }
    /// <summary>Number of repeated configurations observed.</summary>
    public long RepeatedConfigurations { get; }
    /// <summary>The length of the most recently detected repeated cycle.</summary>
    public long LastCycleLength { get; }
    /// <summary>Moving estimate of the length of repetition cycles.</summary>
    public double MovingAverageCycleLength { get; }
    /// <summary>Number of changes recorded for the tabu tenure.</summary>
    public long TenureChanges { get; }
    /// <summary>The number of attributes retained by frequency memory.</summary>
    public int FrequencyTrackedAttributes { get; }
    /// <summary>The number of restarts used to intensify the search.</summary>
    public long IntensificationRestarts { get; }
    /// <summary>The number of diversification phases entered.</summary>
    public long DiversificationPhases { get; }
    /// <summary>Number of moves associated with a diversification phase.</summary>
    public long DiversificationMoves { get; }
    /// <summary>The remaining move budget of the current diversification phase.</summary>
    public int DiversificationMovesRemaining { get; }
    /// <summary>The iterations elapsed since the best objective last improved.</summary>
    public long IterationsSinceBestImprovement { get; }
}
