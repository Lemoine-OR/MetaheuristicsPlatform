using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Constraints; // Use the constraint evaluation contracts shared by optimization methods.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Constraints.HomaifarPenaltyGa; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Constraints.HomaifarPenaltyGa namespace.

/// <summary>Implements Homaifar-Qi-Lai Penalty Genetic Algorithm for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous constrained optimization</remarks>
public sealed class HomaifarPenaltyGaOptimizer : IConstrainedOptimizer<HomaifarPenaltyGaParameters>
{ // Keep the implementation and owned state for HomaifarPenaltyGaOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id = MetaheuristicAlgorithmIds.HomaifarPenaltyGa, Name = "Homaifar-Qi-Lai Penalty Genetic Algorithm", Acronym = "HQL-GA", // Set the id for later work on this path.
        SolutionModel = MetaheuristicSolutionModel.Population, Families = MetaheuristicFamily.Evolutionary, // Set the constructed object's solution model before using it.
        Mechanisms = MetaheuristicMechanism.EvolutionaryOperators | MetaheuristicMechanism.Adaptive, SearchSpaces = SearchSpaceKind.Continuous, IsStochastic = true, // Set the constructed object's mechanisms before using it.
        References = new[] { HomaifarPenaltyGaOptimizerReferences.Primary } // Set the constructed object's references before using it.
    }; // Complete the initialized value before exposing it to subsequent work.
/// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
/// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
/// <param name="parameters">Algorithm-specific configuration for this run.</param>
/// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
/// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
/// <returns>The recorded optimization outcome.</returns>
public ConstrainedOptimizationResult Optimize(IContinuousConstrainedOptimizationProblem problem, HomaifarPenaltyGaParameters parameters, OptimizationOptions? options=null, CancellationToken cancellationToken=default) // Runs this optimizer for the supplied problem and algorithm configuration.
{ ArgumentNullException.ThrowIfNull(problem);ArgumentNullException.ThrowIfNull(parameters);parameters.Validate();IRandomSource random=ConstraintToolkit.CreateRandom(options,out ulong seed);int evaluations=0;List<ConstrainedCandidate> population=ConstraintToolkit.Initialize(problem,parameters.PopulationSize,random,ref evaluations);double mutationProbability=parameters.MutationProbability<0.0?1.0/problem.SearchSpace.Dimension:parameters.MutationProbability;
  for(int generation=0;generation<parameters.MaximumGenerations;generation++){cancellationToken.ThrowIfCancellationRequested();AssignScores(population,problem,parameters,generation);List<ConstrainedCandidate> offspring=new(parameters.PopulationSize);while(offspring.Count<parameters.PopulationSize){var first=ConstraintToolkit.Tournament(population,random,static(left,right)=>left.Score.CompareTo(right.Score));var second=ConstraintToolkit.Tournament(population,random,static(left,right)=>left.Score.CompareTo(right.Score));double[] child=ConstraintToolkit.SbxChild(first.Position,second.Position,problem.SearchSpace,random,parameters.CrossoverProbability,parameters.DistributionIndex);ConstraintToolkit.PolynomialMutate(child,problem.SearchSpace,random,mutationProbability,parameters.DistributionIndex);offspring.Add(ConstraintToolkit.Evaluate(problem,child,ref evaluations));}List<ConstrainedCandidate> union=new(population.Count+offspring.Count);union.AddRange(population);union.AddRange(offspring);AssignScores(union,problem,parameters,generation);population=ConstraintToolkit.Select(union,parameters.PopulationSize,static(left,right)=>left.Score.CompareTo(right.Score));} // Index this pass using the configured generation limit as its boundary.
  var best=ConstraintToolkit.BestByDeb(population,problem.Sense);return new ConstrainedOptimizationResult(ConstraintToolkit.ToPoint(best),evaluations,parameters.MaximumGenerations,seed); } // Compute the best solution retained so far once for the operations that follow.
    private static void AssignScores(IReadOnlyList<ConstrainedCandidate> population,IContinuousConstrainedOptimizationProblem problem,HomaifarPenaltyGaParameters parameters,int generation){foreach(var candidate in population)candidate.Score=HomaifarPenalty(candidate,problem,parameters);}    private static double HomaifarPenalty(ConstrainedCandidate candidate,IContinuousConstrainedOptimizationProblem problem,HomaifarPenaltyGaParameters parameters){double[] violations=candidate.Constraints.ViolationVector();if(parameters.ViolationLevelUpperBounds.Count!=violations.Length)throw new ArgumentException("Homaifar level vectors must match the constrained-component count.");double penalty=0.0;for(int j=0;j<violations.Length;j++){double violation=violations[j];if(violation<=0.0)continue;int level=FindViolationLevel(violation,parameters.ViolationLevelUpperBounds[j]);penalty+=parameters.PenaltyCoefficients[j][level]*violation*violation;}return ConstraintToolkit.ObjectiveKey(candidate.Objective,problem.Sense)+penalty;}
    private static int FindViolationLevel(double violation,IReadOnlyList<double> upperBounds){for(int i=0;i<upperBounds.Count;i++)if(violation<=upperBounds[i])return i;return upperBounds.Count-1;}}
