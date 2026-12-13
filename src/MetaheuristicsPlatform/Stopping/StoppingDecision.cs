namespace MetaheuristicsPlatform.Stopping; // Group stopping outcomes with the criteria that produce them.

/// <summary>
/// Result of evaluating a stopping criterion.
/// </summary>
/// <param name="ShouldStop">Whether the run should terminate at the current checkpoint.</param>
/// <param name="Criterion">Name identifying the criterion that produced the decision.</param>
/// <param name="Message">Optional explanation attached to the decision.</param>
public readonly record struct StoppingDecision( // Use a value snapshot to carry the outcome and its attribution together.
    bool ShouldStop, // Carry the termination request separately from its explanation.
    string Criterion, // Preserve the originating criterion for reporting.
    string? Message = null) // Allow callers to omit explanatory text.
{ // Offer factories for the two common outcomes.
    /// <summary>Creates a continue decision.</summary>
    /// <param name="criterion">Name identifying the criterion that allows the run to continue.</param>
    /// <returns>A decision that allows another iteration.</returns>
    public static StoppingDecision Continue(string criterion) => new(false, criterion); // Keep the criterion visible when it permits another checkpoint.

    /// <summary>Creates a stop decision.</summary>
    /// <param name="criterion">Name identifying the criterion that requests termination.</param>
    /// <param name="message">Optional detail for reporting why the run should stop.</param>
    /// <returns>A decision requesting termination at this checkpoint.</returns>
    public static StoppingDecision Stop(string criterion, string? message = null) => // Support a termination decision with optional context.
        new(true, criterion, message); // Request termination and carry through the supplied name and explanation.
} // The decision is returned to the run coordinator for interpretation.
