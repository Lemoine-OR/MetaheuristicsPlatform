namespace MetaheuristicsPlatform.Trajectory; // Keep objective comparison labels with the shared trajectory contracts.

/// <summary>Classifies the proposed objective against the current objective using the configured optimization sense.</summary>
public enum TrajectoryTransitionQuality // Use one classification for acceptance policies and diagnostics.
{ // Classify the proposal independently of the final acceptance decision.
    /// <summary>The proposed objective is better than the current objective.</summary>
    Improving = 0, // Mark a move favored by the active optimization sense.
    /// <summary>The proposed objective equals the current objective.</summary>
    Equal = 1, // Mark a move with no objective difference.
    /// <summary>The transition classifier treats the proposal as worsening.</summary>
    Worsening = 2 // Mark a move that the classifier treats as an objective loss.
} // The enum carries the quality label independently of evaluation or rollback.
