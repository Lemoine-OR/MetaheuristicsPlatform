namespace MetaheuristicsPlatform.Algorithms.Firefly; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Firefly namespace.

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
public readonly record struct FireflyState( // Keep the supplied values together in the FireflyState record.
    int Iteration, // Receive the iteration through the int contract.
    FireflyPhase Phase, // Receive the phase through the FireflyPhase contract.
    int PopulationSize, // Use the caller's population size to scope this operation.
    int TotalMoves, // Receive the total moves through the int contract.
    int IterationMoves, // Receive the iteration moves through the int contract.
    double BaseAttractiveness, // Receive the base attractiveness through the double contract.
    double LightAbsorptionCoefficient, // Receive the light absorption coefficient through the double contract.
    double RandomizationAmplitude, // Receive the randomization amplitude through the double contract.
    double? IterationBestFitness); // Receive the iteration best fitness through the double? contract.
