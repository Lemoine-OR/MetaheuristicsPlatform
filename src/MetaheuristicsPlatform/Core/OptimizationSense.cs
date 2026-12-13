namespace MetaheuristicsPlatform.Core; // Keep the following types in the MetaheuristicsPlatform.Core namespace.

/// <summary>
/// Specifies whether an optimization problem is minimized or maximized.
/// </summary>
public enum OptimizationSense // Define the supported values carried by OptimizationSense.
{ // Group the supported values of OptimizationSense.
    /// <summary>Lower objective values are better.</summary>
    Minimize = 0, // Lower objective values are better.

    /// <summary>Higher objective values are better.</summary>
    Maximize = 1 // Higher objective values are better.
} // Close the set of named values used by this enumeration.