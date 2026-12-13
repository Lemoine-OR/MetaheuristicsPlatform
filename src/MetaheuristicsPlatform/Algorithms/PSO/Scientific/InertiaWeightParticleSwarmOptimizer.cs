using MetaheuristicsPlatform.Algorithms.PSO.Dynamics;
using MetaheuristicsPlatform.Callbacks;
using MetaheuristicsPlatform.Catalog;
using MetaheuristicsPlatform.Classification;
using MetaheuristicsPlatform.Core;
using MetaheuristicsPlatform.Stopping;

namespace MetaheuristicsPlatform.Algorithms.PSO.Scientific;

/// <summary>Implements Inertia Weight Particle Swarm Optimization for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous derivative-free optimization using the 1998 constant inertia-weight PSO mechanism</remarks>
public sealed class InertiaWeightParticleSwarmOptimizer :
    IMetaheuristic<double[], InertiaWeightPsoParameters>
{
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        {
            Id = MetaheuristicAlgorithmIds.InertiaWeightParticleSwarm,
            Name = "Inertia Weight Particle Swarm Optimization",
            Acronym = "IWPSO",
            SolutionModel = MetaheuristicSolutionModel.Population,
            Families = MetaheuristicFamily.SwarmIntelligence,
            Mechanisms = MetaheuristicMechanism.Swarm,
            SearchSpaces = SearchSpaceKind.Continuous,
            IsStochastic = true,
            References = [InertiaWeightPsoReferences.ShiEberhart1998]
        };

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public InertiaWeightPsoParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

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
        InertiaWeightPsoParameters parameters,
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
            "Shi-Eberhart-1998-constant-inertia",
            problem,
            parameters.SwarmSize,
            parameters.MaximumIterations,
            parameters.CognitiveCoefficient,
            parameters.SocialCoefficient,
            parameters.InitialVelocityRangeFraction,
            new ConstantInertiaDynamics(parameters.InertiaWeight),
            solutionCloner,
            stoppingCriterion,
            options,
            callback,
            cancellationToken);
    }
}
