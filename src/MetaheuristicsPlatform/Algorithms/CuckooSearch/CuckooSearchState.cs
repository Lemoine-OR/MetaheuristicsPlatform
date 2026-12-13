namespace MetaheuristicsPlatform.Algorithms.CuckooSearch;

/// <summary>Identifies the algorithm phase reported by a search checkpoint.</summary>
public enum CuckooSearchPhase
{
    /// <summary>Initializes the search state before the main search loop.</summary>
    Initialization = 0,
    /// <summary>Identifies a checkpoint during the main search phase.</summary>
    Search = 1,
    /// <summary>Publishes the state after the current iteration has completed.</summary>
    CompletedIteration = 2
}

public readonly record struct CuckooSearchState(
    int Iteration, CuckooSearchPhase Phase, int NestCount, int LevyFlights, int AbandonedNests, double? IterationBestFitness);
