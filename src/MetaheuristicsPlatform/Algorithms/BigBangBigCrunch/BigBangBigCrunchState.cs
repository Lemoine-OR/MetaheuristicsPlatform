namespace MetaheuristicsPlatform.Algorithms.BigBangBigCrunch; // Keep the following types in the MetaheuristicsPlatform.Algorithms.BigBangBigCrunch namespace.

/// <summary>Identifies the algorithm phase reported by a search checkpoint.</summary>
public enum BigBangBigCrunchPhase { // Identifies the algorithm phase reported by a search checkpoint.
    /// <summary>Initializes the search state before the main search loop.</summary>
    Initialization = 0, // Initializes the search state before the main search loop.
        /// <summary>Generates a new set of candidates around the representative point.</summary>
        BigBang = 1, // Generates a new set of candidates around the representative point.
    /// <summary>Publishes the state after the current iteration has completed.</summary>
    CompletedIteration = 2 } // Publishes the state after the current iteration has completed.

/// <summary>Captures observables reported at an algorithm checkpoint.</summary>
/// <param name="Iteration">Iteration index recorded at the checkpoint.</param>
/// <param name="Phase">Algorithm phase represented by the checkpoint.</param>
/// <param name="PopulationSize">Number of candidates recorded in the population.</param>
/// <param name="RadiusFactor">Current factor used to scale the search radius.</param>
/// <param name="RepresentativeFitness">Fitness of the representative point, when available.</param>
public readonly record struct BigBangBigCrunchState(int Iteration, BigBangBigCrunchPhase Phase, int PopulationSize, double RadiusFactor, double? RepresentativeFitness); // Captures observables reported at an algorithm checkpoint.
