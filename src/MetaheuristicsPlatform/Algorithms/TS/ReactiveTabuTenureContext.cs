namespace MetaheuristicsPlatform.Algorithms.TS; // Keep tabu search policies and trajectory implementations in the same family.

/// <summary>
/// Feedback supplied to a reactive tabu-tenure controller after a visited configuration
/// has been recorded.
/// </summary>
public readonly struct ReactiveTabuTenureContext // Carry the values associated with ReactiveTabuTenureContext in a value type.
{ // Keep the implementation and owned state for ReactiveTabuTenureContext within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="iteration">Search iteration associated with the observation.</param>
    /// <param name="repetition">Repetition information available for the current configuration.</param>
    /// <param name="currentObjective">Objective of the solution occupied at the checkpoint.</param>
    /// <param name="bestObjective">Best objective observed by the run at this checkpoint.</param>
    public ReactiveTabuTenureContext( // Initializes the component with the supplied settings.
        long iteration, // Search iteration associated with the observation.
        in TabuSearchRepetitionObservation repetition, // Repetition information available for the current configuration.
        double currentObjective, // Objective of the solution occupied at the checkpoint.
        double bestObjective) // Best objective observed by the run at this checkpoint.
    { // Establish the initial state of ReactiveTabuTenureContext.
        Iteration = iteration; // Set the iteration for later work on this path.
        Repetition = repetition; // Set the repetition for later work on this path.
        CurrentObjective = currentObjective; // Set the current objective for later work on this path.
        BestObjective = bestObjective; // Set the best objective for later work on this path.
    } // Complete ReactiveTabuTenureContext construction after its initialization steps.

    /// <summary>Iteration index recorded at the checkpoint.</summary>
    public long Iteration { get; } // Iteration index recorded at the checkpoint.
    /// <summary>The configuration repetition observed at this update.</summary>
    public TabuSearchRepetitionObservation Repetition { get; } // The configuration repetition observed at this update.
    /// <summary>Objective of the current search state.</summary>
    public double CurrentObjective { get; } // Objective of the current search state.
    /// <summary>Best objective observed by the run at this checkpoint.</summary>
    public double BestObjective { get; } // Best objective observed by the run at this checkpoint.
} // End the scope of the members that make up ReactiveTabuTenureContext.
