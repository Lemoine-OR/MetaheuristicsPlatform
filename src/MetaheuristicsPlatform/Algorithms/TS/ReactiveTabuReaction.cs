namespace MetaheuristicsPlatform.Algorithms.TS;

/// <summary>
/// One feedback reaction produced by the reactive tenure controller.
/// </summary>
public readonly struct ReactiveTabuReaction
{
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="tabuTenure">Current tenure used for tabu restrictions.</param>
    /// <param name="tenureChanged">Whether the current observation changed the tenure.</param>
    /// <param name="diversificationRequested">Whether the policy requests a diversification phase.</param>
    /// <param name="diversificationMoves">Number of diversification moves requested or recorded in the associated state.</param>
    public ReactiveTabuReaction(
        int tabuTenure,
        bool tenureChanged,
        bool diversificationRequested,
        int diversificationMoves)
    {
        TabuTenure = tabuTenure;
        TenureChanged = tenureChanged;
        DiversificationRequested = diversificationRequested;
        DiversificationMoves = diversificationMoves;
    }

    public int TabuTenure { get; }
    /// <summary>Whether the current observation changed the tabu tenure.</summary>
    public bool TenureChanged { get; }
    public bool DiversificationRequested { get; }
    /// <summary>Number of moves associated with a diversification phase.</summary>
    public int DiversificationMoves { get; }
}
