namespace MetaheuristicsPlatform.Algorithms.TS; // Keep tabu search policies and trajectory implementations in the same family.

/// <summary>
/// Reactive Tabu Search counters exposed through OptimizationContext.
/// </summary>
public readonly struct ReactiveTabuSearchState // Carry the values associated with ReactiveTabuSearchState in a value type.
{ // Keep the implementation and owned state for ReactiveTabuSearchState within this type.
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
    public ReactiveTabuSearchState( // Initializes the component with the supplied settings.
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
        int activeTabuAttributes, // Number of attributes currently restricted by tabu memory.
        int currentTabuTenure, // Tenure currently used to register moves as tabu.
        int trackedConfigurations, // Number of configurations tracked by the repetition memory.
        long repeatedConfigurations, // Number of repeated configurations observed.
        long lastCycleLength, // Most recent length reported for a repetition cycle.
        double movingAverageCycleLength, // Moving estimate of the length of repetition cycles.
        long tenureChanges, // Number of changes recorded for tabu tenure.
        int frequencyTrackedAttributes, // Number of attributes retained by frequency memory.
        long intensificationRestarts, // Number of restarts attributed to intensification.
        long diversificationPhases, // Number of diversification phases recorded.
        long diversificationMoves, // Number of diversification moves requested or recorded in the associated state.
        int diversificationMovesRemaining, // Number of diversification moves still scheduled.
        long iterationsSinceBestImprovement) // Number of steps elapsed since the last best-so-far improvement.
    { // Establish the initial state of ReactiveTabuSearchState.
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
        ActiveTabuAttributes = activeTabuAttributes; // Set the active tabu attributes for later work on this path.
        CurrentTabuTenure = currentTabuTenure; // Set the current tabu tenure for later work on this path.
        TrackedConfigurations = trackedConfigurations; // Set the tracked configurations for later work on this path.
        RepeatedConfigurations = repeatedConfigurations; // Set the repeated configurations for later work on this path.
        LastCycleLength = lastCycleLength; // Set the last cycle length for later work on this path.
        MovingAverageCycleLength = movingAverageCycleLength; // Set the moving average cycle length for later work on this path.
        TenureChanges = tenureChanges; // Set the tenure changes for later work on this path.
        FrequencyTrackedAttributes = frequencyTrackedAttributes; // Set the frequency tracked attributes for later work on this path.
        IntensificationRestarts = intensificationRestarts; // Set the intensification restarts for later work on this path.
        DiversificationPhases = diversificationPhases; // Set the diversification phases for later work on this path.
        DiversificationMoves = diversificationMoves; // Set the diversification moves for later work on this path.
        DiversificationMovesRemaining = diversificationMovesRemaining; // Set the diversification moves remaining for later work on this path.
        IterationsSinceBestImprovement = iterationsSinceBestImprovement; // Set the iterations since best improvement for later work on this path.
    } // Complete ReactiveTabuSearchState construction after its initialization steps.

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
    /// <summary>Number of attributes currently restricted by tabu memory.</summary>
    public int ActiveTabuAttributes { get; } // Number of attributes currently restricted by tabu memory.
    /// <summary>The tenure currently used by the reactive search.</summary>
    public int CurrentTabuTenure { get; } // The tenure currently used by the reactive search.
    /// <summary>Number of configurations tracked by the repetition memory.</summary>
    public int TrackedConfigurations { get; } // Number of configurations tracked by the repetition memory.
    /// <summary>Number of repeated configurations observed.</summary>
    public long RepeatedConfigurations { get; } // Number of repeated configurations observed.
    /// <summary>The length of the most recently detected repeated cycle.</summary>
    public long LastCycleLength { get; } // The length of the most recently detected repeated cycle.
    /// <summary>Moving estimate of the length of repetition cycles.</summary>
    public double MovingAverageCycleLength { get; } // Moving estimate of the length of repetition cycles.
    /// <summary>Number of changes recorded for the tabu tenure.</summary>
    public long TenureChanges { get; } // Number of changes recorded for the tabu tenure.
    /// <summary>The number of attributes retained by frequency memory.</summary>
    public int FrequencyTrackedAttributes { get; } // The number of attributes retained by frequency memory.
    /// <summary>The number of restarts used to intensify the search.</summary>
    public long IntensificationRestarts { get; } // The number of restarts used to intensify the search.
    /// <summary>The number of diversification phases entered.</summary>
    public long DiversificationPhases { get; } // The number of diversification phases entered.
    /// <summary>Number of moves associated with a diversification phase.</summary>
    public long DiversificationMoves { get; } // Number of moves associated with a diversification phase.
    /// <summary>The remaining move budget of the current diversification phase.</summary>
    public int DiversificationMovesRemaining { get; } // The remaining move budget of the current diversification phase.
    /// <summary>The iterations elapsed since the best objective last improved.</summary>
    public long IterationsSinceBestImprovement { get; } // The iterations elapsed since the best objective last improved.
} // End the scope of the members that make up ReactiveTabuSearchState.
