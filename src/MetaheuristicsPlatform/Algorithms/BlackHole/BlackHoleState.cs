namespace MetaheuristicsPlatform.Algorithms.BlackHole; // Keep the following types in the MetaheuristicsPlatform.Algorithms.BlackHole namespace.
/// <summary>Identifies the algorithm phase reported by a search checkpoint.</summary>
public enum BlackHolePhase { // Identifies the algorithm phase reported by a search checkpoint.
    /// <summary>Initializes the search state before the main search loop.</summary>
    Initialization=0, // Initializes the search state before the main search loop.
        /// <summary>Moves candidates toward the black hole.</summary>
        Attraction=1, // Moves candidates toward the black hole.
        /// <summary>Replaces stars that enter the event horizon.</summary>
        EventHorizon=2, // Replaces stars that enter the event horizon.
    /// <summary>Publishes the state after the current iteration has completed.</summary>
    CompletedIteration=3 } // Publishes the state after the current iteration has completed.
/// <summary>Snapshot of the associated algorithm at a search checkpoint.</summary>
/// <param name="Iteration">Iteration index recorded at this checkpoint.</param>
/// <param name="Phase">Algorithm phase represented by this checkpoint.</param>
/// <param name="PopulationSize">Number of candidates recorded in the population at this checkpoint.</param>
/// <param name="BlackHoleFitness">Fitness of the candidate currently serving as the black hole.</param>
/// <param name="EventHorizonRadius">Radius used to decide whether a star is replaced.</param>
public readonly record struct BlackHoleState(int Iteration, BlackHolePhase Phase, int PopulationSize, double? BlackHoleFitness, double? EventHorizonRadius); // Snapshot of the associated algorithm at a search checkpoint.
