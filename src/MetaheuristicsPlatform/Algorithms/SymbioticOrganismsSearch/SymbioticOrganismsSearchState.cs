namespace MetaheuristicsPlatform.Algorithms.SymbioticOrganismsSearch;
/// <summary>Identifies the algorithm phase reported by a search checkpoint.</summary>
public enum SymbioticOrganismsSearchPhase {
    /// <summary>Initializes the search state before the main search loop.</summary>
    Initialization=0, Mutualism=1, Commensalism=2, Parasitism=3,
    /// <summary>Publishes the state after the current iteration has completed.</summary>
    CompletedIteration=4 }
public readonly record struct SymbioticOrganismsSearchState(int Iteration, SymbioticOrganismsSearchPhase Phase, int OrganismIndex, double? BestFitness);
