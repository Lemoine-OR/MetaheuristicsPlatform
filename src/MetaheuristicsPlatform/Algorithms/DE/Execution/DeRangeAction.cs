namespace MetaheuristicsPlatform.Algorithms.DE.Execution;

/// <summary>Executes work for a contiguous half-open range of differential-evolution targets.</summary>
/// <param name="startInclusive">First index included in the half-open range.</param>
/// <param name="endExclusive">First index outside the half-open range.</param>
public delegate void DeRangeAction(
    int startInclusive, // First index included in the half-open range.
    int endExclusive); // First index outside the half-open range.