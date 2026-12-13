using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Constraints; // Use the constraint evaluation contracts shared by optimization methods.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Constraints.DebConstraintGa; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Constraints.DebConstraintGa namespace.

/// <summary>Implements Deb Feasibility Rules Genetic Algorithm for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous constrained optimization</remarks>
public sealed class DebConstraintGaOptimizer : IConstrainedOptimizer<DebConstraintGaParameters> // Provide the IConstrainedOptimizer<DebConstraintGaParameters> contract through DebConstraintGaOptimizer.
{ // Keep the implementation and owned state for DebConstraintGaOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id = MetaheuristicAlgorithmIds.DebConstraintGa, Name = "Deb Feasibility Rules Genetic Algorithm", Acronym = "Deb-FR-GA", // Set the id for later work on this path.
        SolutionModel = MetaheuristicSolutionModel.Population, Families = MetaheuristicFamily.Evolutionary, // Set the constructed object's solution model before using it.
        Mechanisms = MetaheuristicMechanism.EvolutionaryOperators | MetaheuristicMechanism.Adaptive, SearchSpaces = SearchSpaceKind.Continuous, IsStochastic = true, // Set the constructed object's mechanisms before using it.
        References = new[] { DebConstraintGaOptimizerReferences.Primary } // Set the constructed object's references before using it.
    }; // Complete the initialized value before exposing it to subsequent work.
/// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
/// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
/// <param name="parameters">Algorithm-specific configuration for this run.</param>
/// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
/// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
/// <returns>The recorded optimization outcome.</returns>
public ConstrainedOptimizationResult Optimize(IContinuousConstrainedOptimizationProblem problem, DebConstraintGaParameters parameters, OptimizationOptions? options=null, CancellationToken cancellationToken=default) // Runs this optimizer for the supplied problem and algorithm configuration.
{ // Enter the optimization pipeline for the supplied problem and controls.
    ArgumentNullException.ThrowIfNull(problem);ArgumentNullException.ThrowIfNull(parameters);parameters.Validate(); // Apply the ThrowIfNull guard before using the current inputs.
    IRandomSource random=ConstraintToolkit.CreateRandom(options,out ulong seed);int evaluations=0; // Compute the caller's random stream once for the operations that follow.
    List<ConstrainedCandidate> population=ConstraintToolkit.Initialize(problem,parameters.PopulationSize,random,ref evaluations); // Compute the parent population once for the operations that follow.
    double mutationProbability=parameters.MutationProbability<0.0?1.0/problem.SearchSpace.Dimension:parameters.MutationProbability; // Keep the mutation probability local to the operation that uses it below.
    for(int generation=0;generation<parameters.MaximumGenerations;generation++){cancellationToken.ThrowIfCancellationRequested();List<ConstrainedCandidate> offspring=new(parameters.PopulationSize);while(offspring.Count<parameters.PopulationSize){ // Index this pass using the configured generation limit as its boundary.
        ConstrainedCandidate first=ConstraintToolkit.Tournament(population,random,(left,right)=>ConstraintToolkit.DebCompare(left,right,problem.Sense));ConstrainedCandidate second=ConstraintToolkit.Tournament(population,random,(left,right)=>ConstraintToolkit.DebCompare(left,right,problem.Sense)); // Keep the first local to the operation that uses it below.
        double[] child=ConstraintToolkit.SbxChild(first.Position,second.Position,problem.SearchSpace,random,parameters.CrossoverProbability,parameters.DistributionIndex);ConstraintToolkit.PolynomialMutate(child,problem.SearchSpace,random,mutationProbability,parameters.DistributionIndex);offspring.Add(ConstraintToolkit.Evaluate(problem,child,ref evaluations));} // Keep the child local to the operation that uses it below.
        population=ConstraintToolkit.Select(population.Concat(offspring),parameters.PopulationSize,(left,right)=>{int order=ConstraintToolkit.DebCompare(left,right,problem.Sense);return order!=0?order:ConstraintToolkit.DebCompare(left,right,problem.Sense);});} // Update the parent population for the current search step.
    ConstrainedCandidate best=ConstraintToolkit.BestByDeb(population,problem.Sense);return new ConstrainedOptimizationResult(ConstraintToolkit.ToPoint(best),evaluations,parameters.MaximumGenerations,seed); // Compute the best solution retained so far once for the operations that follow.
} // End the run after its result or stopping path has been resolved.
} // End the scope of the members that make up DebConstraintGaOptimizer.
