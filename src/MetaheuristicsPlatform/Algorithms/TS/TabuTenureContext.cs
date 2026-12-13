namespace MetaheuristicsPlatform.Algorithms.TS;

/// <summary>
/// Runtime information supplied to a tabu-tenure policy after a move is selected.
/// </summary>
public readonly struct TabuTenureContext
{
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="iteration">Search iteration associated with the observation.</param>
    /// <param name="previousObjective">Objective before selecting and applying the move.</param>
    /// <param name="selectedObjective">Objective of the selected candidate.</param>
    /// <param name="bestObjective">Best objective observed by the run at this checkpoint.</param>
    /// <param name="movesExamined">Number of neighborhood proposals examined.</param>
    /// <param name="tabuRejections">Number of proposals rejected by tabu memory.</param>
    /// <param name="aspirationOverrides">Number of tabu restrictions overridden by aspiration.</param>
    public TabuTenureContext(
        long iteration,
        double previousObjective,
        double selectedObjective,
        double bestObjective,
        long movesExamined,
        long tabuRejections,
        long aspirationOverrides)
    { // Establish the initial state of TabuTenureContext.
        Iteration = iteration;
        PreviousObjective = previousObjective;
        SelectedObjective = selectedObjective;
        BestObjective = bestObjective;
        MovesExamined = movesExamined;
        TabuRejections = tabuRejections;
        AspirationOverrides = aspirationOverrides;
    } // Complete TabuTenureContext construction after its initialization steps.

    /// <summary>Iteration index recorded at the checkpoint.</summary>
    public long Iteration { get; }
    /// <summary>Objective value before the recorded transition.</summary>
    public double PreviousObjective { get; }
    /// <summary>Objective of the selected candidate.</summary>
    public double SelectedObjective { get; }
    /// <summary>Best objective observed by the run at this checkpoint.</summary>
    public double BestObjective { get; }
    /// <summary>Number of proposed moves examined during the search.</summary>
    public long MovesExamined { get; }
    /// <summary>The number of candidate moves rejected under tabu restrictions.</summary>
    public long TabuRejections { get; }
    /// <summary>The number of tabu restrictions overridden by aspiration.</summary>
    public long AspirationOverrides { get; }
}
