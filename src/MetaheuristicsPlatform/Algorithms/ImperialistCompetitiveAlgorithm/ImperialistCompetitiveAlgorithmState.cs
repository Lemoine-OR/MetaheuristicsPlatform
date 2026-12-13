namespace MetaheuristicsPlatform.Algorithms.ImperialistCompetitiveAlgorithm; // Keep the following types in the MetaheuristicsPlatform.Algorithms.ImperialistCompetitiveAlgorithm namespace.
/// <summary>Identifies the algorithm phase reported by a search checkpoint.</summary>
public enum ImperialistCompetitiveAlgorithmPhase { // Identifies the algorithm phase reported by a search checkpoint.
    /// <summary>Initializes the search state before the main search loop.</summary>
    Initialization=0, // Initializes the search state before the main search loop.
        /// <summary>Moves colonies toward the imperialist.</summary>
        Assimilation=1, // Moves colonies toward the imperialist.
        /// <summary>Applies the revolution operator to colonies.</summary>
        Revolution=2, // Applies the revolution operator to colonies.
        /// <summary>Redistributes colonies through imperialist competition.</summary>
        Competition=3, // Redistributes colonies through imperialist competition.
    /// <summary>Publishes the state after the current iteration has completed.</summary>
    CompletedIteration=4 } // Publishes the state after the current iteration has completed.
/// <summary>Captures observables reported at an algorithm checkpoint.</summary>
/// <param name="Iteration">Iteration index recorded at the checkpoint.</param>
/// <param name="Phase">Algorithm phase represented by the checkpoint.</param>
/// <param name="EmpireCount">Number of empires remaining at the checkpoint.</param>
/// <param name="BestFitness">Best fitness recorded at the checkpoint.</param>
public readonly record struct ImperialistCompetitiveAlgorithmState(int Iteration, ImperialistCompetitiveAlgorithmPhase Phase, int EmpireCount, double? BestFitness); // Captures observables reported at an algorithm checkpoint.
