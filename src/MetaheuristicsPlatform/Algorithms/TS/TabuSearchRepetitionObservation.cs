namespace MetaheuristicsPlatform.Algorithms.TS; // Keeps cycle observations alongside reactive tabu search.

/// <summary>
/// Result of observing one configuration signature in repetition memory.
/// </summary>
public readonly struct TabuSearchRepetitionObservation // Carries repetition data as a read-only value.
{ // Groups detection status and visit information.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="isRepetition">Whether the observed configuration has appeared previously.</param>
    /// <param name="previousIteration">Most recent earlier iteration for the observed configuration.</param>
    /// <param name="cycleLength">Number of iterations between the two recorded visits.</param>
    /// <param name="visitCount">Number of visits recorded for the configuration.</param>
    public TabuSearchRepetitionObservation( // Packages the result of a signature lookup.
        bool isRepetition, // Distinguishes a first visit from a repeated signature.
        long previousIteration, // Provides the iteration of the earlier matching visit.
        long cycleLength, // Provides the distance between matching visits.
        long visitCount) // Provides the count recorded for the configuration.
    { // Copies the recorded values into the observation.
        IsRepetition = isRepetition; // Preserves the distinction between first and repeat visits.
        PreviousIteration = previousIteration; // Retains the earlier index for diagnostics.
        CycleLength = cycleLength; // Makes the observed period available to the reactive policy.
        VisitCount = visitCount; // Retains frequency independently of cycle length.
    } // Completes the immutable snapshot.

    /// <summary>Whether the signature has been observed before.</summary>
    public bool IsRepetition { get; } // Lets the tenure policy test whether a cycle was detected.
    /// <summary>Earlier iteration associated with the observed visit.</summary>
    public long PreviousIteration { get; } // Exposes the earlier visit iteration.
    /// <summary>The number of iterations separating the current and previous matching observations.</summary>
    public long CycleLength { get; } // Exposes the iteration distance used as a cycle length.
    /// <summary>Number of visits recorded for the configuration.</summary>
    public long VisitCount { get; } // Exposes the visit count for the signature.
} // Ends the repetition payload passed from memory to policy.
