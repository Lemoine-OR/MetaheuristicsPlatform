namespace MetaheuristicsPlatform.Algorithms.TS;

/// <summary>
/// Result of observing one configuration signature in repetition memory.
/// </summary>
public readonly struct TabuSearchRepetitionObservation
{
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="isRepetition">Whether the observed configuration has appeared previously.</param>
    /// <param name="previousIteration">Most recent earlier iteration for the observed configuration.</param>
    /// <param name="cycleLength">Number of iterations between the two recorded visits.</param>
    /// <param name="visitCount">Number of visits recorded for the configuration.</param>
    public TabuSearchRepetitionObservation(
        bool isRepetition,
        long previousIteration,
        long cycleLength,
        long visitCount)
    {
        IsRepetition = isRepetition;
        PreviousIteration = previousIteration;
        CycleLength = cycleLength;
        VisitCount = visitCount;
    }

    public bool IsRepetition { get; }
    /// <summary>Earlier iteration associated with the observed visit.</summary>
    public long PreviousIteration { get; }
    public long CycleLength { get; }
    /// <summary>Number of visits recorded for the configuration.</summary>
    public long VisitCount { get; }
}
