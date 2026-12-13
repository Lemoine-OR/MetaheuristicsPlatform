using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.
namespace MetaheuristicsPlatform.Algorithms.Constraints.StochasticRankingEs; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Constraints.StochasticRankingEs namespace.
/// <summary>Defines the settings passed to the Stochastic Ranking Es implementation.</summary>
public sealed class StochasticRankingEsParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through StochasticRankingEsParameters.
{ // Keep the implementation and owned state for StochasticRankingEsParameters within this type.
 /// <summary>Gets the configured mu for the search.</summary>
 /// <remarks>The property initializer supplies <c>20</c>.</remarks>
 public int Mu { get; init; }=20; // Gets the configured mu for the search.
     /// <summary>Gets the configured lambda for the search.</summary>
     /// <remarks>The property initializer supplies <c>100</c>.</remarks>
     public int Lambda { get; init; }=100; // Gets the configured lambda for the search.
     /// <summary>Configured generation limit.</summary>
     public int MaximumGenerations { get; init; }=150; // Configured generation limit.
         /// <summary>Gets the configured probability objective for the search.</summary>
         /// <remarks>The property initializer supplies <c>0.45</c>.</remarks>
         public double ProbabilityObjective { get; init; }=0.45; // Gets the configured probability objective for the search.
         /// <summary>Starting scale of the Gaussian mutation distribution.</summary>
         public double InitialSigma { get; init; }=0.2; // Starting scale of the Gaussian mutation distribution.
         /// <summary>Factor applied when reducing the mutation scale.</summary>
         public double SigmaDecay { get; init; }=0.99; // Factor applied when reducing the mutation scale.
         /// <summary>Lower bound used by mutation-scale adaptation.</summary>
         public double MinimumSigma { get; init; }=1e-5; // Lower bound used by mutation-scale adaptation.
 /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
 public void Validate(){if(Mu<2)throw new ArgumentOutOfRangeException(nameof(Mu));if(Lambda<Mu)throw new ArgumentOutOfRangeException(nameof(Lambda));if(MaximumGenerations<=0)throw new ArgumentOutOfRangeException(nameof(MaximumGenerations));if(!double.IsFinite(ProbabilityObjective)||ProbabilityObjective<0.0||ProbabilityObjective>1.0)throw new ArgumentOutOfRangeException(nameof(ProbabilityObjective));if(!double.IsFinite(InitialSigma)||InitialSigma<=0.0)throw new ArgumentOutOfRangeException(nameof(InitialSigma));if(!double.IsFinite(SigmaDecay)||SigmaDecay<=0.0||SigmaDecay>1.0)throw new ArgumentOutOfRangeException(nameof(SigmaDecay));if(!double.IsFinite(MinimumSigma)||MinimumSigma<=0.0)throw new ArgumentOutOfRangeException(nameof(MinimumSigma));} // Keep parameter checks at the configuration boundary.
} // End the scope of the members that make up StochasticRankingEsParameters.
