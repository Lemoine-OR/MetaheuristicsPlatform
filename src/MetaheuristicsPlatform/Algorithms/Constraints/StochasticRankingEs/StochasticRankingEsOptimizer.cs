using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Constraints; // Use the constraint evaluation contracts shared by optimization methods.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Constraints.StochasticRankingEs; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Constraints.StochasticRankingEs namespace.

/// <summary>Implements Stochastic Ranking Evolution Strategy for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous constrained optimization</remarks>
public sealed class StochasticRankingEsOptimizer : IConstrainedOptimizer<StochasticRankingEsParameters> // Provide the IConstrainedOptimizer<StochasticRankingEsParameters> contract through StochasticRankingEsOptimizer.
{ // Keep the implementation and owned state for StochasticRankingEsOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id = MetaheuristicAlgorithmIds.StochasticRankingEs, Name = "Stochastic Ranking Evolution Strategy", Acronym = "SRES", // Set the id for later work on this path.
        SolutionModel = MetaheuristicSolutionModel.Population, Families = MetaheuristicFamily.Evolutionary, // Set the constructed object's solution model before using it.
        Mechanisms = MetaheuristicMechanism.EvolutionaryOperators | MetaheuristicMechanism.Adaptive, SearchSpaces = SearchSpaceKind.Continuous, IsStochastic = true, // Set the constructed object's mechanisms before using it.
        References = new[] { StochasticRankingEsOptimizerReferences.Primary } // Set the constructed object's references before using it.
    }; // Complete the initialized value before exposing it to subsequent work.
/// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
/// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
/// <param name="parameters">Algorithm-specific configuration for this run.</param>
/// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
/// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
/// <returns>The recorded optimization outcome.</returns>
public ConstrainedOptimizationResult Optimize(IContinuousConstrainedOptimizationProblem problem,StochasticRankingEsParameters parameters,OptimizationOptions? options=null,CancellationToken cancellationToken=default) // Runs this optimizer for the supplied problem and algorithm configuration.
    {ArgumentNullException.ThrowIfNull(problem);ArgumentNullException.ThrowIfNull(parameters);parameters.Validate();IRandomSource random=ConstraintToolkit.CreateRandom(options,out ulong seed);int evaluations=0;List<ConstrainedCandidate> population=ConstraintToolkit.Initialize(problem,parameters.Lambda,random,ref evaluations);double sigma=parameters.InitialSigma;for(int generation=0;generation<parameters.MaximumGenerations;generation++){cancellationToken.ThrowIfCancellationRequested();StochasticRank(population,problem.Sense,parameters.ProbabilityObjective,random);List<ConstrainedCandidate> parents=population.Take(parameters.Mu).ToList();List<ConstrainedCandidate> offspring=new(parameters.Lambda);while(offspring.Count<parameters.Lambda){var parent=parents[random.NextInt32(parents.Count)];double[] child=ConstraintToolkit.GaussianChild(parent.Position,problem.SearchSpace,random,sigma);offspring.Add(ConstraintToolkit.Evaluate(problem,child,ref evaluations));}population=offspring;sigma=Math.Max(parameters.MinimumSigma,sigma*parameters.SigmaDecay);}var best=ConstraintToolkit.BestByDeb(population,problem.Sense);return new ConstrainedOptimizationResult(ConstraintToolkit.ToPoint(best),evaluations,parameters.MaximumGenerations,seed);} // Keep this compact implementation of Optimize within its method scope.
    private static void StochasticRank(IList<ConstrainedCandidate> population,OptimizationSense sense,double probabilityObjective,IRandomSource random){for(int pass=0;pass<population.Count;pass++){bool swapped=false;for(int i=0;i<population.Count-1;i++){var left=population[i];var right=population[i+1];bool byObjective=(left.Constraints.IsFeasible&&right.Constraints.IsFeasible)||random.NextDouble()<probabilityObjective;int order=byObjective?ConstraintToolkit.ObjectiveKey(left.Objective,sense).CompareTo(ConstraintToolkit.ObjectiveKey(right.Objective,sense)):left.Constraints.TotalViolation.CompareTo(right.Constraints.TotalViolation);if(order>0){population[i]=right;population[i+1]=left;swapped=true;}}if(!swapped)break;}} // Keep this compact implementation of StochasticRank within its method scope.
} // End the scope of the members that make up StochasticRankingEsOptimizer.
