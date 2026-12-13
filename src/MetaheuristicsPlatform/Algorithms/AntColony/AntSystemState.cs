namespace MetaheuristicsPlatform.Algorithms.AntColony; // Keep the following types in the MetaheuristicsPlatform.Algorithms.AntColony namespace.

/// <summary>Observable Ant System state for callbacks and custom stopping criteria.</summary>
public readonly record struct AntSystemState( // Keep the supplied values together in the AntSystemState record.
    int IterationsCompleted, // Receive the iterations completed through the int contract.
    long AntsConstructed, // Receive the ants constructed through the long contract.
    long ConstructionSteps, // Receive the construction steps through the long contract.
    long TransitionEvaluations, // Receive the transition evaluations through the long contract.
    int PheromoneEntries, // Receive the pheromone entries through the int contract.
    int EvaporationRounds, // Receive the evaporation rounds through the int contract.
    long PheromoneDepositApplications, // Receive the pheromone deposit applications through the long contract.
    double? LastIterationBestObjective); // Receive the last iteration best objective through the double? contract.
