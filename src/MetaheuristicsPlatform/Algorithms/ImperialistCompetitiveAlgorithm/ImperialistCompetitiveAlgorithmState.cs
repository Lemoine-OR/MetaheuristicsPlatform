namespace MetaheuristicsPlatform.Algorithms.ImperialistCompetitiveAlgorithm;
/// <summary>Identifies the algorithm phase reported by a search checkpoint.</summary>
public enum ImperialistCompetitiveAlgorithmPhase {
    /// <summary>Initializes the search state before the main search loop.</summary>
    Initialization=0,
        /// <summary>Moves colonies toward the imperialist.</summary>
        Assimilation=1,
        /// <summary>Applies the revolution operator to colonies.</summary>
        Revolution=2,
        /// <summary>Redistributes colonies through imperialist competition.</summary>
        Competition=3,
    /// <summary>Publishes the state after the current iteration has completed.</summary>
    CompletedIteration=4 }
/// <summary>Captures observables reported at an algorithm checkpoint.</summary>
/// <param name="Iteration">Iteration index recorded at the checkpoint.</param>
/// <param name="Phase">Algorithm phase represented by the checkpoint.</param>
/// <param name="EmpireCount">Number of empires remaining at the checkpoint.</param>
/// <param name="BestFitness">Best fitness recorded at the checkpoint.</param>
public readonly record struct ImperialistCompetitiveAlgorithmState(int Iteration, ImperialistCompetitiveAlgorithmPhase Phase, int EmpireCount, double? BestFitness);
