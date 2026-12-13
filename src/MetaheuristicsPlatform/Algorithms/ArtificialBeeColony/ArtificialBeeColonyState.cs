namespace MetaheuristicsPlatform.Algorithms.ArtificialBeeColony; // Keep the following types in the MetaheuristicsPlatform.Algorithms.ArtificialBeeColony namespace.

/// <summary>Canonical ABC lifecycle phase.</summary>
public enum ArtificialBeeColonyPhase // Canonical ABC lifecycle phase.
{ // Group the supported values of ArtificialBeeColonyPhase.
    /// <summary>Initializes the search state before the main search loop.</summary>
    Initialization = 0, // Initializes the search state before the main search loop.
    /// <summary>Explores neighbors of the food sources assigned to employed bees.</summary>
    EmployedBees = 1, // Explores neighbors of the food sources assigned to employed bees.
    /// <summary>Allocates trials to food sources chosen by onlookers.</summary>
    OnlookerBees = 2, // Allocates trials to food sources chosen by onlookers.
    /// <summary>Replaces abandoned food sources during the scout phase.</summary>
    Scout = 3, // Replaces abandoned food sources during the scout phase.
    /// <summary>Reports the state after the colony cycle finishes.</summary>
    CompletedCycle = 4 // Reports the state after the colony cycle finishes.
} // Close the set of named values used by this enumeration.

/// <summary>Observable state of the Artificial Bee Colony optimizer.</summary>
public sealed record ArtificialBeeColonyState( // Keep the supplied values together in the ArtificialBeeColonyState record.
    int Cycle, // Receive the cycle through the int contract.
    ArtificialBeeColonyPhase Phase, // Receive the phase through the ArtificialBeeColonyPhase contract.
    int FoodSourceCount, // Use the caller's food source count to scope this operation.
    int AbandonmentLimit, // Use the caller's abandonment limit to scope this operation.
    int ScoutReinitializations, // Receive the scout reinitializations through the int contract.
    double? CycleBestFitness); // Receive the cycle best fitness through the double? contract.
