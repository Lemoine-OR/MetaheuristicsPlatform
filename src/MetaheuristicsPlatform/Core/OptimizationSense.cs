namespace MetaheuristicsPlatform.Core;

/// <summary>
/// Specifies whether an optimization problem is minimized or maximized.
/// </summary>
public enum OptimizationSense
{
    /// <summary>Lower objective values are better.</summary>
    Minimize = 0, // Lower objective values are better.

    /// <summary>Higher objective values are better.</summary>
    Maximize = 1 // Higher objective values are better.
}