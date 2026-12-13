namespace MetaheuristicsPlatform.Algorithms.AntColony; // Keep the following types in the MetaheuristicsPlatform.Algorithms.AntColony namespace.

/// <summary>Runtime state shared by the advanced ACO algorithms.</summary>
public readonly record struct AdvancedAntColonyState( // Keep the supplied values together in the AdvancedAntColonyState record.
    int IterationsCompleted, // Receive the iterations completed through the int contract.
    long AntsConstructed, // Receive the ants constructed through the long contract.
    long ConstructionSteps, // Receive the construction steps through the long contract.
    long TransitionEvaluations, // Receive the transition evaluations through the long contract.
    int PheromoneEntries, // Receive the pheromone entries through the int contract.
    long GlobalPheromoneUpdates, // Receive the global pheromone updates through the long contract.
    long LocalPheromoneUpdates, // Receive the local pheromone updates through the long contract.
    int Restarts, // Receive the restarts through the int contract.
    int ConsecutiveNonImprovingIterations, // Receive the consecutive non improving iterations through the int contract.
    double? LastIterationBestObjective); // Receive the last iteration best objective through the double? contract.
