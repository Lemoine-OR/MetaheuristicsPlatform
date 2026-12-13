namespace MetaheuristicsPlatform.Execution; // Keep the following types in the MetaheuristicsPlatform.Execution namespace.

/// <summary>Processes a half-open candidate range [startInclusive,endExclusive).</summary>
public delegate void CandidateRangeAction( // Declare the input and result contract for CandidateRangeAction callbacks.
    int startInclusive, // Receive the start inclusive through the int contract.
    int endExclusive); // Receive the end exclusive through the int contract.