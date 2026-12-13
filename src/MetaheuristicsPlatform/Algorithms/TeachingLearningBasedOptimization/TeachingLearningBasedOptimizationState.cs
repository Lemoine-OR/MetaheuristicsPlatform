namespace MetaheuristicsPlatform.Algorithms.TeachingLearningBasedOptimization;

/// <summary>Identifies the algorithm phase reported by a search checkpoint.</summary>
public enum TeachingLearningBasedOptimizationPhase {
    /// <summary>Initializes the search state before the main search loop.</summary>
    Initialization = 0, Teacher = 1, Learner = 2,
    /// <summary>Publishes the state after the current iteration has completed.</summary>
    CompletedIteration = 3 }

/// <summary>Snapshot of the associated algorithm at a search checkpoint.</summary>
/// <param name="Iteration">Iteration index recorded at this checkpoint.</param>
/// <param name="Phase">Algorithm phase represented by this checkpoint.</param>
/// <param name="PopulationSize">Number of candidates recorded in the population at this checkpoint.</param>
/// <param name="BestFitness">Best fitness recorded at this checkpoint.</param>
public readonly record struct TeachingLearningBasedOptimizationState(int Iteration, TeachingLearningBasedOptimizationPhase Phase, int PopulationSize, double? BestFitness);
