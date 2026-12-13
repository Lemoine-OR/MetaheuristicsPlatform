namespace MetaheuristicsPlatform.Algorithms.Firefly;

/// <summary>Lifecycle phase of the Firefly Algorithm.</summary>
public enum FireflyPhase
{
    /// <summary>Initializes the search state before the main search loop.</summary>
    Initialization = 0,
    /// <summary>Processes moves driven by attraction between fireflies.</summary>
    AttractionMoves = 1,
    /// <summary>Publishes the state after the current iteration has completed.</summary>
    CompletedIteration = 2
}

/// <summary>Observable state of the Firefly Algorithm.</summary>
public readonly record struct FireflyState(
    int Iteration,
    FireflyPhase Phase,
    int PopulationSize,
    int TotalMoves,
    int IterationMoves,
    double BaseAttractiveness,
    double LightAbsorptionCoefficient,
    double RandomizationAmplitude,
    double? IterationBestFitness);
