using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.
namespace MetaheuristicsPlatform.Algorithms.ImperialistCompetitiveAlgorithm; // Keep the following types in the MetaheuristicsPlatform.Algorithms.ImperialistCompetitiveAlgorithm namespace.
/// <summary>Defines the settings passed to the Imperialist Competitive Algorithm implementation.</summary>
public sealed class ImperialistCompetitiveAlgorithmParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through ImperialistCompetitiveAlgorithmParameters.
{ // Keep the implementation and owned state for ImperialistCompetitiveAlgorithmParameters within this type.
 /// <summary>Gets the configured population size for the search.</summary>
 public int PopulationSize { get; init; }=40; // Gets the configured population size for the search.
     /// <summary>Number of imperialists selected when empires are initialized.</summary>
     public int InitialImperialistCount { get; init; }=5; // Number of imperialists selected when empires are initialized.
     /// <summary>Configured limit on search iterations.</summary>
     public int MaximumIterations { get; init; }=200; // Configured limit on search iterations.
         /// <summary>Gets the configured assimilation coefficient for the search.</summary>
         /// <remarks>The property initializer supplies <c>2.0</c>.</remarks>
         public double AssimilationCoefficient { get; init; }=2.0; // Gets the configured assimilation coefficient for the search.
         /// <summary>Gets the configured assimilation angle coefficient for the search.</summary>
         /// <remarks>The property initializer supplies <c>0.5</c>.</remarks>
         public double AssimilationAngleCoefficient { get; init; }=0.5; // Gets the configured assimilation angle coefficient for the search.
         /// <summary>Gets the configured revolution rate for the search.</summary>
         /// <remarks>The property initializer supplies <c>0.1</c>.</remarks>
         public double RevolutionRate { get; init; }=0.1; // Gets the configured revolution rate for the search.
         /// <summary>Gets the configured colony cost weight for the search.</summary>
         /// <remarks>The property initializer supplies <c>0.02</c>.</remarks>
         public double ColonyCostWeight { get; init; }=0.02; // Pass the configured population budget to the algorithm.
 /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
 public void Validate(){if(PopulationSize<3)throw new ArgumentOutOfRangeException(nameof(PopulationSize));if(InitialImperialistCount<2||InitialImperialistCount>=PopulationSize)throw new ArgumentOutOfRangeException(nameof(InitialImperialistCount));if(MaximumIterations<=0)throw new ArgumentOutOfRangeException(nameof(MaximumIterations));if(!double.IsFinite(AssimilationCoefficient)||AssimilationCoefficient<=1.0)throw new ArgumentOutOfRangeException(nameof(AssimilationCoefficient));if(!double.IsFinite(AssimilationAngleCoefficient)||AssimilationAngleCoefficient<0.0||AssimilationAngleCoefficient>Math.PI)throw new ArgumentOutOfRangeException(nameof(AssimilationAngleCoefficient));if(!double.IsFinite(RevolutionRate)||RevolutionRate<0.0||RevolutionRate>1.0)throw new ArgumentOutOfRangeException(nameof(RevolutionRate));if(!double.IsFinite(ColonyCostWeight)||ColonyCostWeight<0.0)throw new ArgumentOutOfRangeException(nameof(ColonyCostWeight));} // Keep parameter checks at the configuration boundary.
} // End the scope of the members that make up ImperialistCompetitiveAlgorithmParameters.
