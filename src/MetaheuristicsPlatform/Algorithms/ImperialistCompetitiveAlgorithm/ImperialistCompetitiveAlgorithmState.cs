namespace MetaheuristicsPlatform.Algorithms.ImperialistCompetitiveAlgorithm;
/// <summary>Identifies the algorithm phase reported by a search checkpoint.</summary>
public enum ImperialistCompetitiveAlgorithmPhase {
    /// <summary>Initializes the search state before the main search loop.</summary>
    Initialization=0, Assimilation=1, Revolution=2, Competition=3,
    /// <summary>Publishes the state after the current iteration has completed.</summary>
    CompletedIteration=4 }
public readonly record struct ImperialistCompetitiveAlgorithmState(int Iteration, ImperialistCompetitiveAlgorithmPhase Phase, int EmpireCount, double? BestFitness);
