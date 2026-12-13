using MetaheuristicsPlatform.Parameters;
namespace MetaheuristicsPlatform.Algorithms.SymbioticOrganismsSearch;
public sealed class SymbioticOrganismsSearchParameters : IMetaheuristicParameters {
    /// <summary>Configured population size for the search.</summary>
    public int PopulationSize { get; init; }=30;
    /// <summary>Configured limit on search iterations.</summary>
    public int MaximumIterations { get; init; }=200; public void Validate(){if(PopulationSize<2)throw new ArgumentOutOfRangeException(nameof(PopulationSize));if(MaximumIterations<=0)throw new ArgumentOutOfRangeException(nameof(MaximumIterations));} }
