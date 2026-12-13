namespace MetaheuristicsPlatform.Algorithms.TeachingLearningBasedOptimization; // Groups teaching–learning state with its optimizer.

/// <summary>Identifies the algorithm phase reported by a search checkpoint.</summary>
public enum TeachingLearningBasedOptimizationPhase { // Identifies phases exposed to observers.
    /// <summary>Initializes the search state before the main search loop.</summary>
    Initialization = 0, // Distinguishes population initialization from an iteration phase.
    /// <summary>Updates candidates using the teacher phase of teaching–learning-based optimization.</summary>
    Teacher = 1, // Identifies updates using the teacher.
    /// <summary>Updates candidates through pairwise learner interactions.</summary>
    Learner = 2, // Identifies updates using another learner.
    /// <summary>Publishes the state after the current iteration has completed.</summary>
    CompletedIteration = 3 } // Marks the iteration boundary after both phases.

/// <summary>Snapshot of the associated algorithm at a search checkpoint.</summary>
/// <param name="Iteration">Iteration index recorded at this checkpoint.</param>
/// <param name="Phase">Algorithm phase represented by this checkpoint.</param>
/// <param name="PopulationSize">Number of candidates recorded in the population at this checkpoint.</param>
/// <param name="BestFitness">Best fitness recorded at this checkpoint.</param>
public readonly record struct TeachingLearningBasedOptimizationState(int Iteration, TeachingLearningBasedOptimizationPhase Phase, int PopulationSize, double? BestFitness); // Captures the iteration, phase, population size and optional best fitness in one snapshot.
