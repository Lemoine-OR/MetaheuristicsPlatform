namespace MetaheuristicsPlatform.Algorithms.SymbioticOrganismsSearch;
/// <summary>Identifies the algorithm phase reported by a search checkpoint.</summary>
public enum SymbioticOrganismsSearchPhase {
    /// <summary>Initializes the search state before the main search loop.</summary>
    Initialization=0,
        /// <summary>Updates a pair of organisms through the mutualism operator.</summary>
        Mutualism=1,
        /// <summary>Updates one organism using another as part of the commensalism operator.</summary>
        Commensalism=2,
        /// <summary>Tests a parasite candidate against a host organism.</summary>
        Parasitism=3,
    /// <summary>Publishes the state after the current iteration has completed.</summary>
    CompletedIteration=4 }
/// <summary>Captures observables reported at an algorithm checkpoint.</summary>
/// <param name="Iteration">Iteration index recorded at the checkpoint.</param>
/// <param name="Phase">Algorithm phase represented by the checkpoint.</param>
/// <param name="OrganismIndex">Index of the organism involved at the checkpoint.</param>
/// <param name="BestFitness">Best fitness recorded at the checkpoint.</param>
public readonly record struct SymbioticOrganismsSearchState(int Iteration, SymbioticOrganismsSearchPhase Phase, int OrganismIndex, double? BestFitness);
