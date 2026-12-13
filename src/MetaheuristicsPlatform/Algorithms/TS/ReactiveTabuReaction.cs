namespace MetaheuristicsPlatform.Algorithms.TS; // Keeps reactive decisions with the tabu search family.

/// <summary>
/// One feedback reaction produced by the reactive tenure controller.
/// </summary>
public readonly struct ReactiveTabuReaction // Represents the response to a single tenure-policy observation.
{ // Groups the tenure update and diversification request.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="tabuTenure">Current tenure used for tabu restrictions.</param>
    /// <param name="tenureChanged">Whether the current observation changed the tenure.</param>
    /// <param name="diversificationRequested">Whether the policy requests a diversification phase.</param>
    /// <param name="diversificationMoves">Number of diversification moves requested or recorded in the associated state.</param>
    public ReactiveTabuReaction( // Copies the computed decision into a value returned to search.
        int tabuTenure, // Supplies the resulting tenure.
        bool tenureChanged, // Indicates whether the tenure changed during this update.
        bool diversificationRequested, // Indicates whether diversification should be entered.
        int diversificationMoves) // Supplies the number of moves budgeted for diversification.
    { // Begins storing the policy's decision.
        TabuTenure = tabuTenure; // Preserves the tenure for subsequent tabu registrations.
        TenureChanged = tenureChanged; // Preserves the change flag for observers.
        DiversificationRequested = diversificationRequested; // Preserves whether the search should switch to diversification.
        DiversificationMoves = diversificationMoves; // Preserves the move budget for the requested phase.
    } // Completes the decision without mutating search state.

    /// <summary>The tenure selected for subsequent tabu registrations.</summary>
    public int TabuTenure { get; } // Exposes the tenure selected by the policy.
    /// <summary>Whether the current observation changed the tabu tenure.</summary>
    public bool TenureChanged { get; } // Exposes whether the current policy step adjusted tenure.
    /// <summary>Whether the reactive policy asks the search to diversify.</summary>
    public bool DiversificationRequested { get; } // Exposes the signal that requests diversification.
    /// <summary>Number of moves associated with a diversification phase.</summary>
    public int DiversificationMoves { get; } // Exposes the move budget associated with the signal.
} // Ends the policy response contract.
