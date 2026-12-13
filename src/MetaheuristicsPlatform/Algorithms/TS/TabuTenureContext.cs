namespace MetaheuristicsPlatform.Algorithms.TS; // Keep tabu search policies and trajectory implementations in the same family.

/// <summary>
/// Runtime information supplied to a tabu-tenure policy after a move is selected.
/// </summary>
public readonly struct TabuTenureContext // Carry the values associated with TabuTenureContext in a value type.
{ // Keep the implementation and owned state for TabuTenureContext within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="iteration">Search iteration associated with the observation.</param>
    /// <param name="previousObjective">Objective before selecting and applying the move.</param>
    /// <param name="selectedObjective">Objective of the selected candidate.</param>
    /// <param name="bestObjective">Best objective observed by the run at this checkpoint.</param>
    /// <param name="movesExamined">Number of neighborhood proposals examined.</param>
    /// <param name="tabuRejections">Number of proposals rejected by tabu memory.</param>
    /// <param name="aspirationOverrides">Number of tabu restrictions overridden by aspiration.</param>
    public TabuTenureContext( // Initializes the component with the supplied settings.
        long iteration, // Search iteration associated with the observation.
        double previousObjective, // Objective before selecting and applying the move.
        double selectedObjective, // Objective of the selected candidate.
        double bestObjective, // Best objective observed by the run at this checkpoint.
        long movesExamined, // Number of neighborhood proposals examined.
        long tabuRejections, // Number of proposals rejected by tabu memory.
        long aspirationOverrides) // Number of tabu restrictions overridden by aspiration.
    { // Establish the initial state of TabuTenureContext.
        Iteration = iteration; // Set the iteration for later work on this path.
        PreviousObjective = previousObjective; // Set the previous objective for later work on this path.
        SelectedObjective = selectedObjective; // Set the selected objective for later work on this path.
        BestObjective = bestObjective; // Set the best objective for later work on this path.
        MovesExamined = movesExamined; // Set the moves examined for later work on this path.
        TabuRejections = tabuRejections; // Set the tabu rejections for later work on this path.
        AspirationOverrides = aspirationOverrides; // Set the aspiration overrides for later work on this path.
    } // Complete TabuTenureContext construction after its initialization steps.

    /// <summary>Iteration index recorded at the checkpoint.</summary>
    public long Iteration { get; } // Iteration index recorded at the checkpoint.
    /// <summary>Objective value before the recorded transition.</summary>
    public double PreviousObjective { get; } // Objective value before the recorded transition.
    /// <summary>Objective of the selected candidate.</summary>
    public double SelectedObjective { get; } // Objective of the selected candidate.
    /// <summary>Best objective observed by the run at this checkpoint.</summary>
    public double BestObjective { get; } // Best objective observed by the run at this checkpoint.
    /// <summary>Number of proposed moves examined during the search.</summary>
    public long MovesExamined { get; } // Number of proposed moves examined during the search.
    /// <summary>The number of candidate moves rejected under tabu restrictions.</summary>
    public long TabuRejections { get; } // The number of candidate moves rejected under tabu restrictions.
    /// <summary>The number of tabu restrictions overridden by aspiration.</summary>
    public long AspirationOverrides { get; } // The number of tabu restrictions overridden by aspiration.
} // End the scope of the members that make up TabuTenureContext.
