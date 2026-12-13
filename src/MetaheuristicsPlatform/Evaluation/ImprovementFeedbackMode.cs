namespace MetaheuristicsPlatform.Evaluation; // Keep the following types in the MetaheuristicsPlatform.Evaluation namespace.

/// <summary>
/// Determines whether and how an improved phenotype affects the candidate representation.
/// </summary>
public enum ImprovementFeedbackMode // Define the supported values carried by ImprovementFeedbackMode.
{ // Group the supported values of ImprovementFeedbackMode.
    /// <summary>No improvement stage is executed.</summary>
    None = 0, // No improvement stage is executed.

    /// <summary>
    /// Improvement affects evaluated fitness but does not replace/update the candidate.
    /// </summary>
    Baldwinian = 1, // Improvement affects evaluated fitness but does not replace/update the candidate.

    /// <summary>
    /// Improvement affects evaluated fitness and is projected back into the candidate.
    /// </summary>
    Lamarckian = 2 // Improvement affects evaluated fitness and is projected back into the candidate.
} // Close the set of named values used by this enumeration.