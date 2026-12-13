using MetaheuristicsPlatform.Algorithms.PSO.Dynamics;
using MetaheuristicsPlatform.Callbacks;
using MetaheuristicsPlatform.Catalog;
using MetaheuristicsPlatform.Classification;
using MetaheuristicsPlatform.Core;
using MetaheuristicsPlatform.Stopping;

namespace MetaheuristicsPlatform.Algorithms.PSO.Scientific;

/// <summary>Implements Clerc-Kennedy Constriction Particle Swarm for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous optimization using the Clerc-Kennedy constriction analysis with phi &gt; 4</remarks>
public sealed class ConstrictionParticleSwarmOptimizer :
    IMetaheuristic<double[], ConstrictionPsoParameters>
{
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        {
            Id = MetaheuristicAlgorithmIds.ConstrictionParticleSwarm,
            Name = "Clerc-Kennedy Constriction Particle Swarm",
            Acronym = "CKPSO",
            SolutionModel = MetaheuristicSolutionModel.Population,
            Families = MetaheuristicFamily.SwarmIntelligence,
            Mechanisms = MetaheuristicMechanism.Swarm,
            SearchSpaces = SearchSpaceKind.Continuous,
            IsStochastic = true,
            References = [ConstrictionPsoReferences.ClercKennedy2002]
        };

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public ConstrictionPsoParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

    /// <summary>Runs this optimizer against the supplied problem using the configured search and stopping policies.</summary>
    /// <param name="problem">Problem that supplies the objective and its optimization direction.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="solutionCloner">Cloner used to capture independent solution snapshots.</param>
    /// <param name="stoppingCriterion">Criterion evaluated at the checkpoints defined by the implementation.</param>
    /// <param name="options">Optional run-wide settings such as the random seed.</param>
    /// <param name="callback">Optional observer of the optimization lifecycle.</param>
    /// <param name="cancellationToken">Token the run can observe when cancellation is requested.</param>
    /// <returns>The optimization result, including the best solution tracked by the run.</returns>
    public OptimizationResult<double[]> Optimize( // Start the platform lifecycle with the problem and policies chosen by the caller.
        IOptimizationProblem<double[]> problem,
        ConstrictionPsoParameters parameters,
        ISolutionCloner<double[]> solutionCloner,
        IStoppingCriterion stoppingCriterion,
        OptimizationOptions? options = null,
        IOptimizationCallback<double[]>? callback = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(parameters);
        parameters.Validate();

        return ScientificCanonicalPsoRunner.Optimize(
            Descriptor,
            "Clerc-Kennedy-2002-constriction",
            problem,
            parameters.SwarmSize,
            parameters.MaximumIterations,
            parameters.CognitiveCoefficient,
            parameters.SocialCoefficient,
            parameters.InitialVelocityRangeFraction,
            new ClercKennedyConstrictionDynamics(parameters.Phi, parameters.Kappa),
            solutionCloner,
            stoppingCriterion,
            options,
            callback,
            cancellationToken);
    }
}
