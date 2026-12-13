using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Constraints; // Use the constraint evaluation contracts shared by optimization methods.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Constraints.InfeasibilityDrivenEa; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Constraints.InfeasibilityDrivenEa namespace.

/// <summary>Implements Infeasibility Driven Evolutionary Algorithm for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous constrained optimization</remarks>
public sealed class InfeasibilityDrivenEaOptimizer : IConstrainedOptimizer<InfeasibilityDrivenEaParameters> // Provide the IConstrainedOptimizer<InfeasibilityDrivenEaParameters> contract through InfeasibilityDrivenEaOptimizer.
{ // Keep the implementation and owned state for InfeasibilityDrivenEaOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id = MetaheuristicAlgorithmIds.InfeasibilityDrivenEa, Name = "Infeasibility Driven Evolutionary Algorithm", Acronym = "IDEA", // Set the id for later work on this path.
        SolutionModel = MetaheuristicSolutionModel.Population, Families = MetaheuristicFamily.Evolutionary, // Set the constructed object's solution model before using it.
        Mechanisms = MetaheuristicMechanism.EvolutionaryOperators | MetaheuristicMechanism.Adaptive, SearchSpaces = SearchSpaceKind.Continuous, IsStochastic = true, // Set the constructed object's mechanisms before using it.
        References = new[] { InfeasibilityDrivenEaOptimizerReferences.Primary } // Set the constructed object's references before using it.
    }; // Complete the initialized value before exposing it to subsequent work.
/// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
/// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
/// <param name="parameters">Algorithm-specific configuration for this run.</param>
/// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
/// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
/// <returns>The recorded optimization outcome.</returns>
public ConstrainedOptimizationResult Optimize(IContinuousConstrainedOptimizationProblem problem,InfeasibilityDrivenEaParameters parameters,OptimizationOptions? options=null,CancellationToken cancellationToken=default){ArgumentNullException.ThrowIfNull(problem);ArgumentNullException.ThrowIfNull(parameters);parameters.Validate();IRandomSource random=ConstraintToolkit.CreateRandom(options,out ulong seed);int evaluations=0;List<ConstrainedCandidate> population=ConstraintToolkit.Initialize(problem,parameters.PopulationSize,random,ref evaluations);for(int generation=0;generation<parameters.MaximumGenerations;generation++){cancellationToken.ThrowIfCancellationRequested();List<ConstrainedCandidate> offspring=new(parameters.PopulationSize);for(int i=0;i<parameters.PopulationSize;i++){double[] trial=ConstraintToolkit.DifferentialTrial(population,i,problem.SearchSpace,random,parameters.DifferentialWeight,parameters.CrossoverProbability);offspring.Add(ConstraintToolkit.Evaluate(problem,trial,ref evaluations));}population=SelectIdeaPopulation(population.Concat(offspring),parameters.PopulationSize,parameters.InfeasibleFraction,problem.Sense);}var best=ConstraintToolkit.BestByDeb(population,problem.Sense);return new ConstrainedOptimizationResult(ConstraintToolkit.ToPoint(best),evaluations,parameters.MaximumGenerations,seed);} // Runs this optimizer for the supplied problem and algorithm configuration.
    private static List<ConstrainedCandidate> SelectIdeaPopulation(IEnumerable<ConstrainedCandidate> candidates,int populationSize,double infeasibleFraction,OptimizationSense sense){var feasible=candidates.Where(x=>x.Constraints.IsFeasible).OrderBy(x=>ConstraintToolkit.ObjectiveKey(x.Objective,sense)).ToList();var infeasible=candidates.Where(x=>!x.Constraints.IsFeasible).OrderBy(x=>x.Constraints.TotalViolation).ThenBy(x=>ConstraintToolkit.ObjectiveKey(x.Objective,sense)).ToList();int infeasibleSlots=Math.Min(infeasible.Count,(int)Math.Floor(populationSize*infeasibleFraction));int feasibleSlots=Math.Min(feasible.Count,populationSize-infeasibleSlots);List<ConstrainedCandidate> selected=feasible.Take(feasibleSlots).Concat(infeasible.Take(infeasibleSlots)).ToList();if(selected.Count<populationSize)selected.AddRange(feasible.Skip(feasibleSlots).Take(populationSize-selected.Count));if(selected.Count<populationSize)selected.AddRange(infeasible.Skip(infeasibleSlots).Take(populationSize-selected.Count));return selected;} // Keep this compact implementation of SelectIdeaPopulation within its method scope.
} // End the scope of the members that make up InfeasibilityDrivenEaOptimizer.
