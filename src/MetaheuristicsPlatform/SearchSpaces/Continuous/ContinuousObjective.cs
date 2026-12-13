namespace MetaheuristicsPlatform.SearchSpaces.Continuous; // Keep the following types in the MetaheuristicsPlatform.SearchSpaces.Continuous namespace.

/// <summary>
/// Allocation-free objective delegate for continuous vector optimization.
/// </summary>
/// <param name="position">Read-only decision vector.</param>
/// <returns>Objective value.</returns>
public delegate double ContinuousObjective(ReadOnlySpan<double> position); // Define the caller-supplied operation represented by ContinuousObjective.