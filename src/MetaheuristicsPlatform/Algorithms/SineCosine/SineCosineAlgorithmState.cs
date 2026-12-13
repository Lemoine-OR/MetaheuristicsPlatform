namespace MetaheuristicsPlatform.Algorithms.SineCosine;
/// <summary>Identifies the algorithm phase reported by a search checkpoint.</summary>
public enum SineCosineAlgorithmPhase {
    /// <summary>Initializes the search state before the main search loop.</summary>
    Initialization = 0,
        /// <summary>Identifies a checkpoint during the main search phase.</summary>
        Search = 1,
    /// <summary>Publishes the state after the current iteration has completed.</summary>
    CompletedIteration = 2 }
/// <summary>Captures observables reported at an algorithm checkpoint.</summary>
/// <param name="Iteration">Iteration index recorded at the checkpoint.</param>
/// <param name="Phase">Algorithm phase represented by the checkpoint.</param>
/// <param name="PopulationSize">Number of candidates recorded in the population.</param>
/// <param name="R1">Current movement-amplitude coefficient in the sine-cosine update.</param>
/// <param name="BestFitness">Best fitness recorded at the checkpoint.</param>
public readonly record struct SineCosineAlgorithmState(int Iteration, SineCosineAlgorithmPhase Phase, int PopulationSize, double R1, double? BestFitness);
