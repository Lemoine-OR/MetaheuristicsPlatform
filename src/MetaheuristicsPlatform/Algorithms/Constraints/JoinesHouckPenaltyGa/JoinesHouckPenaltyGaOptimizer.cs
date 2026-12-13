using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Constraints; // Use the constraint evaluation contracts shared by optimization methods.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Constraints.JoinesHouckPenaltyGa; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Constraints.JoinesHouckPenaltyGa namespace.

/// <summary>Implements Joines-Houck Nonstationary Penalty Genetic Algorithm for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous constrained optimization</remarks>
public sealed class JoinesHouckPenaltyGaOptimizer : IConstrainedOptimizer<JoinesHouckPenaltyGaParameters> // Provide the IConstrainedOptimizer<JoinesHouckPenaltyGaParameters> contract through JoinesHouckPenaltyGaOptimizer.
{ // Keep the implementation and owned state for JoinesHouckPenaltyGaOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id = MetaheuristicAlgorithmIds.JoinesHouckPenaltyGa, Name = "Joines-Houck Nonstationary Penalty Genetic Algorithm", Acronym = "JH-NPGA", // Set the id for later work on this path.
        SolutionModel = MetaheuristicSolutionModel.Population, Families = MetaheuristicFamily.Evolutionary, // Set the constructed object's solution model before using it.
        Mechanisms = MetaheuristicMechanism.EvolutionaryOperators | MetaheuristicMechanism.Adaptive, SearchSpaces = SearchSpaceKind.Continuous, IsStochastic = true, // Set the constructed object's mechanisms before using it.
        References = new[] { JoinesHouckPenaltyGaOptimizerReferences.Primary } // Set the constructed object's references before using it.
    }; // Complete the initialized value before exposing it to subsequent work.
/// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
/// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
/// <param name="parameters">Algorithm-specific configuration for this run.</param>
/// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
/// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
/// <returns>The recorded optimization outcome.</returns>
public ConstrainedOptimizationResult Optimize(IContinuousConstrainedOptimizationProblem problem, JoinesHouckPenaltyGaParameters parameters, OptimizationOptions? options=null, CancellationToken cancellationToken=default) // Runs this optimizer for the supplied problem and algorithm configuration.
{ ArgumentNullException.ThrowIfNull(problem);ArgumentNullException.ThrowIfNull(parameters);parameters.Validate();IRandomSource random=ConstraintToolkit.CreateRandom(options,out ulong seed);int evaluations=0;List<ConstrainedCandidate> population=ConstraintToolkit.Initialize(problem,parameters.PopulationSize,random,ref evaluations);double mutationProbability=parameters.MutationProbability<0.0?1.0/problem.SearchSpace.Dimension:parameters.MutationProbability; // Finish establishing the local mutation probability before using it below.
  for(int generation=0;generation<parameters.MaximumGenerations;generation++){cancellationToken.ThrowIfCancellationRequested();AssignScores(population,problem,parameters,generation);List<ConstrainedCandidate> offspring=new(parameters.PopulationSize);while(offspring.Count<parameters.PopulationSize){var first=ConstraintToolkit.Tournament(population,random,static(left,right)=>left.Score.CompareTo(right.Score));var second=ConstraintToolkit.Tournament(population,random,static(left,right)=>left.Score.CompareTo(right.Score));double[] child=ConstraintToolkit.SbxChild(first.Position,second.Position,problem.SearchSpace,random,parameters.CrossoverProbability,parameters.DistributionIndex);ConstraintToolkit.PolynomialMutate(child,problem.SearchSpace,random,mutationProbability,parameters.DistributionIndex);offspring.Add(ConstraintToolkit.Evaluate(problem,child,ref evaluations));}List<ConstrainedCandidate> union=new(population.Count+offspring.Count);union.AddRange(population);union.AddRange(offspring);AssignScores(union,problem,parameters,generation);population=ConstraintToolkit.Select(union,parameters.PopulationSize,static(left,right)=>left.Score.CompareTo(right.Score));} // Index this pass using the configured generation limit as its boundary.
  var best=ConstraintToolkit.BestByDeb(population,problem.Sense);return new ConstrainedOptimizationResult(ConstraintToolkit.ToPoint(best),evaluations,parameters.MaximumGenerations,seed); } // Compute the best solution retained so far once for the operations that follow.
    private static void AssignScores(IReadOnlyList<ConstrainedCandidate> population,IContinuousConstrainedOptimizationProblem problem,JoinesHouckPenaltyGaParameters parameters,int generation){double scale=Math.Pow(parameters.PenaltyConstant*(generation+1),parameters.Alpha);foreach(var candidate in population)candidate.Score=NonstationaryPenalty(candidate,problem,scale,parameters.Beta);}    private static double NonstationaryPenalty(ConstrainedCandidate candidate,IContinuousConstrainedOptimizationProblem problem,double scale,double beta)=>ConstraintToolkit.ObjectiveKey(candidate.Objective,problem.Sense)+scale*ConstraintToolkit.ViolationPower(candidate,beta);} // Scale the violation penalty by generation and add it to the direction-normalized objective.
