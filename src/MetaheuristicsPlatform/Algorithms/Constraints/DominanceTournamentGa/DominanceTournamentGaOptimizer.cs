using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Constraints; // Use the constraint evaluation contracts shared by optimization methods.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Constraints.DominanceTournamentGa; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Constraints.DominanceTournamentGa namespace.

/// <summary>Implements Dominance-Based Tournament Genetic Algorithm for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous constrained optimization</remarks>
public sealed class DominanceTournamentGaOptimizer : IConstrainedOptimizer<DominanceTournamentGaParameters> // Provide the IConstrainedOptimizer<DominanceTournamentGaParameters> contract through DominanceTournamentGaOptimizer.
{ // Keep the implementation and owned state for DominanceTournamentGaOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id = MetaheuristicAlgorithmIds.DominanceTournamentGa, Name = "Dominance-Based Tournament Genetic Algorithm", Acronym = "DBT-GA", // Set the id for later work on this path.
        SolutionModel = MetaheuristicSolutionModel.Population, Families = MetaheuristicFamily.Evolutionary, // Set the constructed object's solution model before using it.
        Mechanisms = MetaheuristicMechanism.EvolutionaryOperators | MetaheuristicMechanism.Adaptive, SearchSpaces = SearchSpaceKind.Continuous, IsStochastic = true, // Set the constructed object's mechanisms before using it.
        References = new[] { DominanceTournamentGaOptimizerReferences.Primary } // Set the constructed object's references before using it.
    }; // Complete the initialized value before exposing it to subsequent work.
/// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
/// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
/// <param name="parameters">Algorithm-specific configuration for this run.</param>
/// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
/// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
/// <returns>The recorded optimization outcome.</returns>
public ConstrainedOptimizationResult Optimize(IContinuousConstrainedOptimizationProblem problem, DominanceTournamentGaParameters parameters, OptimizationOptions? options=null, CancellationToken cancellationToken=default) // Runs this optimizer for the supplied problem and algorithm configuration.
{ // Enter the optimization pipeline for the supplied problem and controls.
    ArgumentNullException.ThrowIfNull(problem);ArgumentNullException.ThrowIfNull(parameters);parameters.Validate(); // Apply the ThrowIfNull guard before using the current inputs.
    IRandomSource random=ConstraintToolkit.CreateRandom(options,out ulong seed);int evaluations=0; // Compute the caller's random stream once for the operations that follow.
    List<ConstrainedCandidate> population=ConstraintToolkit.Initialize(problem,parameters.PopulationSize,random,ref evaluations); // Compute the parent population once for the operations that follow.
    double mutationProbability=parameters.MutationProbability<0.0?1.0/problem.SearchSpace.Dimension:parameters.MutationProbability; // Keep the mutation probability local to the operation that uses it below.
    for(int generation=0;generation<parameters.MaximumGenerations;generation++){cancellationToken.ThrowIfCancellationRequested();List<ConstrainedCandidate> offspring=new(parameters.PopulationSize);while(offspring.Count<parameters.PopulationSize){ // Index this pass using the configured generation limit as its boundary.
        ConstrainedCandidate first=ConstraintToolkit.Tournament(population,random,(left,right)=>DominanceCompare(left,right,problem.Sense));ConstrainedCandidate second=ConstraintToolkit.Tournament(population,random,(left,right)=>DominanceCompare(left,right,problem.Sense)); // Keep the first local to the operation that uses it below.
        double[] child=ConstraintToolkit.SbxChild(first.Position,second.Position,problem.SearchSpace,random,parameters.CrossoverProbability,parameters.DistributionIndex);ConstraintToolkit.PolynomialMutate(child,problem.SearchSpace,random,mutationProbability,parameters.DistributionIndex);offspring.Add(ConstraintToolkit.Evaluate(problem,child,ref evaluations));} // Keep the child local to the operation that uses it below.
        population=ConstraintToolkit.Select(population.Concat(offspring),parameters.PopulationSize,(left,right)=>{int order=DominanceCompare(left,right,problem.Sense);return order!=0?order:ConstraintToolkit.DebCompare(left,right,problem.Sense);});} // Update the parent population for the current search step.
    ConstrainedCandidate best=ConstraintToolkit.BestByDeb(population,problem.Sense);return new ConstrainedOptimizationResult(ConstraintToolkit.ToPoint(best),evaluations,parameters.MaximumGenerations,seed); // Compute the best solution retained so far once for the operations that follow.
} // End the run after its result or stopping path has been resolved.
private static int DominanceCompare(ConstrainedCandidate left, ConstrainedCandidate right, OptimizationSense sense) // Expose the result of dominance compare through the int contract.
{ // Prepare the local state needed to produce the result of DominanceCompare.
    double lf=ConstraintToolkit.ObjectiveKey(left.Objective,sense), rf=ConstraintToolkit.ObjectiveKey(right.Objective,sense); double lv=left.Constraints.TotalViolation, rv=right.Constraints.TotalViolation; // Finish establishing the local lv before using it below.
    bool l=lf<=rf&&lv<=rv, r=rf<=lf&&rv<=lv; if(l&&!r)return -1;if(r&&!l)return 1;return 0; // Return the result of this expression to the caller.
} // End DominanceCompare after resolving its result or failure path.
} // End the scope of the members that make up DominanceTournamentGaOptimizer.
