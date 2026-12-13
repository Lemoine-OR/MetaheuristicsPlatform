namespace MetaheuristicsPlatform.Algorithms.Firefly;

/// <summary>Lifecycle phase of the Firefly Algorithm.</summary>
public enum FireflyPhase // Lifecycle phase of the Firefly Algorithm.
{ // Group the supported values of FireflyPhase.
    /// <summary>Initializes the search state before the main search loop.</summary>
    Initialization = 0, // Initializes the search state before the main search loop.
    /// <summary>Processes moves driven by attraction between fireflies.</summary>
    AttractionMoves = 1, // Processes moves driven by attraction between fireflies.
    /// <summary>Publishes the state after the current iteration has completed.</summary>
    CompletedIteration = 2 // Publishes the state after the current iteration has completed.
} // Close the set of named values used by this enumeration.

/// <summary>Observable state of the Firefly Algorithm.</summary>
public readonly record struct FireflyState(
    int Iteration,
    FireflyPhase Phase,
    int PopulationSize, // Use the caller's population size to scope this operation.
    int TotalMoves,
    int IterationMoves,
    double BaseAttractiveness,
    double LightAbsorptionCoefficient,
    double RandomizationAmplitude,
    double? IterationBestFitness);
