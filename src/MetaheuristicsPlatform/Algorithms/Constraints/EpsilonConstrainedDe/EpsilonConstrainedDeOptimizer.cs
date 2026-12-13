using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Constraints; // Use the constraint evaluation contracts shared by optimization methods.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Constraints.EpsilonConstrainedDe; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Constraints.EpsilonConstrainedDe namespace.

/// <summary>Implements Epsilon-Constrained Differential Evolution for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous constrained optimization</remarks>
public sealed class EpsilonConstrainedDeOptimizer : IConstrainedOptimizer<EpsilonConstrainedDeParameters> // Provide the IConstrainedOptimizer<EpsilonConstrainedDeParameters> contract through EpsilonConstrainedDeOptimizer.
{ // Keep the implementation and owned state for EpsilonConstrainedDeOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id = MetaheuristicAlgorithmIds.EpsilonConstrainedDe, Name = "Epsilon-Constrained Differential Evolution", Acronym = "epsilonDE", // Set the id for later work on this path.
        SolutionModel = MetaheuristicSolutionModel.Population, Families = MetaheuristicFamily.Evolutionary, // Set the constructed object's solution model before using it.
        Mechanisms = MetaheuristicMechanism.EvolutionaryOperators | MetaheuristicMechanism.Adaptive, SearchSpaces = SearchSpaceKind.Continuous, IsStochastic = true, // Set the constructed object's mechanisms before using it.
        References = new[] { EpsilonConstrainedDeOptimizerReferences.Primary } // Set the constructed object's references before using it.
    }; // Complete the initialized value before exposing it to subsequent work.
/// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
/// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
/// <param name="parameters">Algorithm-specific configuration for this run.</param>
/// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
/// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
/// <returns>The recorded optimization outcome.</returns>
public ConstrainedOptimizationResult Optimize(IContinuousConstrainedOptimizationProblem problem,EpsilonConstrainedDeParameters parameters,OptimizationOptions? options=null,CancellationToken cancellationToken=default){ArgumentNullException.ThrowIfNull(problem);ArgumentNullException.ThrowIfNull(parameters);parameters.Validate();IRandomSource random=ConstraintToolkit.CreateRandom(options,out ulong seed);int evaluations=0;List<ConstrainedCandidate> population=ConstraintToolkit.Initialize(problem,parameters.PopulationSize,random,ref evaluations);double epsilon0=population.Select(x=>x.Constraints.TotalViolation).OrderBy(v=>v).ElementAt(Math.Min(population.Count-1,(int)Math.Floor(parameters.InitialEpsilonQuantile*population.Count)));for(int generation=0;generation<parameters.MaximumGenerations;generation++){cancellationToken.ThrowIfCancellationRequested();double epsilon=EpsilonAt(epsilon0,generation,parameters.EpsilonControlGenerations,parameters.EpsilonExponent);List<ConstrainedCandidate> next=new(population.Count);for(int i=0;i<population.Count;i++){double[] trialPosition=ConstraintToolkit.DifferentialTrial(population,i,problem.SearchSpace,random,parameters.DifferentialWeight,parameters.CrossoverProbability);var trial=ConstraintToolkit.Evaluate(problem,trialPosition,ref evaluations);var target=population[i];next.Add(EpsilonCompare(trial,target,problem.Sense,epsilon)<=0?trial:target);}population=next;}var best=ConstraintToolkit.BestByDeb(population,problem.Sense);return new ConstrainedOptimizationResult(ConstraintToolkit.ToPoint(best),evaluations,parameters.MaximumGenerations,seed);} // Runs this optimizer for the supplied problem and algorithm configuration.
    private static double EpsilonAt(double epsilon0,int generation,int controlGenerations,double exponent){if(generation>=controlGenerations)return 0.0;double ratio=1.0-generation/(double)controlGenerations;return epsilon0*Math.Pow(ratio,exponent);} // Keep this compact implementation of EpsilonAt within its method scope.
    private static int EpsilonCompare(ConstrainedCandidate left,ConstrainedCandidate right,OptimizationSense sense,double epsilon){bool l=left.Constraints.TotalViolation<=epsilon,r=right.Constraints.TotalViolation<=epsilon;if(l&&r)return ConstraintToolkit.ObjectiveKey(left.Objective,sense).CompareTo(ConstraintToolkit.ObjectiveKey(right.Objective,sense));if(l)return -1;if(r)return 1;int v=left.Constraints.TotalViolation.CompareTo(right.Constraints.TotalViolation);return v!=0?v:ConstraintToolkit.ObjectiveKey(left.Objective,sense).CompareTo(ConstraintToolkit.ObjectiveKey(right.Objective,sense));} // Keep this compact implementation of EpsilonCompare within its method scope.
} // End the scope of the members that make up EpsilonConstrainedDeOptimizer.
