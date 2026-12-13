using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Constraints; // Use the constraint evaluation contracts shared by optimization methods.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Constraints.TessemaYenPenaltyGa; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Constraints.TessemaYenPenaltyGa namespace.

/// <summary>Implements Tessema-Yen Adaptive Penalty Genetic Algorithm for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous constrained optimization</remarks>
public sealed class TessemaYenPenaltyGaOptimizer : IConstrainedOptimizer<TessemaYenPenaltyGaParameters>
{ // Keep the implementation and owned state for TessemaYenPenaltyGaOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id = MetaheuristicAlgorithmIds.TessemaYenPenaltyGa, Name = "Tessema-Yen Adaptive Penalty Genetic Algorithm", Acronym = "TY-APF", // Set the id for later work on this path.
        SolutionModel = MetaheuristicSolutionModel.Population, Families = MetaheuristicFamily.Evolutionary, // Set the constructed object's solution model before using it.
        Mechanisms = MetaheuristicMechanism.EvolutionaryOperators | MetaheuristicMechanism.Adaptive, SearchSpaces = SearchSpaceKind.Continuous, IsStochastic = true, // Set the constructed object's mechanisms before using it.
        References = new[] { TessemaYenPenaltyGaOptimizerReferences.Primary } // Set the constructed object's references before using it.
    }; // Complete the initialized value before exposing it to subsequent work.
/// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
/// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
/// <param name="parameters">Algorithm-specific configuration for this run.</param>
/// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
/// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
/// <returns>The recorded optimization outcome.</returns>
public ConstrainedOptimizationResult Optimize(IContinuousConstrainedOptimizationProblem problem, TessemaYenPenaltyGaParameters parameters, OptimizationOptions? options=null, CancellationToken cancellationToken=default) // Runs this optimizer for the supplied problem and algorithm configuration.
{ ArgumentNullException.ThrowIfNull(problem);ArgumentNullException.ThrowIfNull(parameters);parameters.Validate();IRandomSource random=ConstraintToolkit.CreateRandom(options,out ulong seed);int evaluations=0;List<ConstrainedCandidate> population=ConstraintToolkit.Initialize(problem,parameters.PopulationSize,random,ref evaluations);double mutationProbability=parameters.MutationProbability<0.0?1.0/problem.SearchSpace.Dimension:parameters.MutationProbability;
  for(int generation=0;generation<parameters.MaximumGenerations;generation++){cancellationToken.ThrowIfCancellationRequested();AssignScores(population,problem,parameters,generation);List<ConstrainedCandidate> offspring=new(parameters.PopulationSize);while(offspring.Count<parameters.PopulationSize){var first=ConstraintToolkit.Tournament(population,random,static(left,right)=>left.Score.CompareTo(right.Score));var second=ConstraintToolkit.Tournament(population,random,static(left,right)=>left.Score.CompareTo(right.Score));double[] child=ConstraintToolkit.SbxChild(first.Position,second.Position,problem.SearchSpace,random,parameters.CrossoverProbability,parameters.DistributionIndex);ConstraintToolkit.PolynomialMutate(child,problem.SearchSpace,random,mutationProbability,parameters.DistributionIndex);offspring.Add(ConstraintToolkit.Evaluate(problem,child,ref evaluations));}List<ConstrainedCandidate> union=new(population.Count+offspring.Count);union.AddRange(population);union.AddRange(offspring);AssignScores(union,problem,parameters,generation);population=ConstraintToolkit.Select(union,parameters.PopulationSize,static(left,right)=>left.Score.CompareTo(right.Score));} // Index this pass using the configured generation limit as its boundary.
  var best=ConstraintToolkit.BestByDeb(population,problem.Sense);return new ConstrainedOptimizationResult(ConstraintToolkit.ToPoint(best),evaluations,parameters.MaximumGenerations,seed); } // Compute the best solution retained so far once for the operations that follow.
    private static void AssignScores(IReadOnlyList<ConstrainedCandidate> population,IContinuousConstrainedOptimizationProblem problem,TessemaYenPenaltyGaParameters parameters,int generation){double feasibleRatio=population.Count(x=>x.Constraints.IsFeasible)/(double)population.Count;double minF=population.Min(x=>ConstraintToolkit.ObjectiveKey(x.Objective,problem.Sense));double maxF=population.Max(x=>ConstraintToolkit.ObjectiveKey(x.Objective,problem.Sense));double maxV=Math.Max(population.Max(x=>x.Constraints.TotalViolation),1e-30);foreach(var x in population)x.Score=AdaptivePenaltyScore(x,problem,feasibleRatio,minF,maxF,maxV);}    private static double AdaptivePenaltyScore(ConstrainedCandidate x,IContinuousConstrainedOptimizationProblem problem,double feasibleRatio,double minF,double maxF,double maxV){double f=ConstraintToolkit.ObjectiveKey(x.Objective,problem.Sense);double nf=(f-minF)/Math.Max(maxF-minF,1e-30);double nv=x.Constraints.TotalViolation/maxV;if(x.Constraints.IsFeasible)return nf;if(feasibleRatio<=0.0)return nv;double d=Math.Sqrt(nf*nf+nv*nv);return d+(1.0-feasibleRatio)*nv+feasibleRatio*nf;}}
