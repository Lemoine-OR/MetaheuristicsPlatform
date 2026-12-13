namespace MetaheuristicsPlatform.Algorithms.HarrisHawks; // Keep the following types in the MetaheuristicsPlatform.Algorithms.HarrisHawks namespace.
/// <summary>Identifies the algorithm phase reported by a search checkpoint.</summary>
public enum HarrisHawksOptimizerPhase { // Identifies the algorithm phase reported by a search checkpoint.
    /// <summary>Initializes the search state before the main search loop.</summary>
    Initialization = 0, // Initializes the search state before the main search loop.
        /// <summary>Identifies a checkpoint during the main search phase.</summary>
        Search = 1, // Identifies a checkpoint during the main search phase.
    /// <summary>Publishes the state after the current iteration has completed.</summary>
    CompletedIteration = 2 } // Publishes the state after the current iteration has completed.
/// <summary>Captures observables reported at an algorithm checkpoint.</summary>
/// <param name="Iteration">Iteration index recorded at the checkpoint.</param>
/// <param name="Phase">Algorithm phase represented by the checkpoint.</param>
/// <param name="PopulationSize">Number of candidates recorded in the population.</param>
/// <param name="E1">Current energy scaling coefficient reported by the hawk search.</param>
/// <param name="RapidDiveEvaluations">Number of objective evaluations attributed to rapid dives.</param>
/// <param name="RabbitFitness">Fitness of the rabbit guide, when available.</param>
public readonly record struct HarrisHawksOptimizerState(int Iteration, HarrisHawksOptimizerPhase Phase, int PopulationSize, double E1, int RapidDiveEvaluations, double? RabbitFitness); // Captures observables reported at an algorithm checkpoint.
