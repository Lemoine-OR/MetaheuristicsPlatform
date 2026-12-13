using MetaheuristicsPlatform.Algorithms.PSO.Dynamics; // Bring the MetaheuristicsPlatform.Algorithms.PSO.Dynamics contracts into scope for this file.
using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.PSO.Scientific; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Scientific namespace.

/// <summary>Implements Inertia Weight Particle Swarm Optimization for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous derivative-free optimization using the 1998 constant inertia-weight PSO mechanism</remarks>
public sealed class InertiaWeightParticleSwarmOptimizer : // Keep the state and operations for InertiaWeightParticleSwarmOptimizer together.
    IMetaheuristic<double[], InertiaWeightPsoParameters> // Provide the IMetaheuristic<double[], InertiaWeightPsoParameters> contract through this implementation.
{ // Keep the implementation and owned state for InertiaWeightParticleSwarmOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.InertiaWeightParticleSwarm, // Set the id for later work on this path.
            Name = "Inertia Weight Particle Swarm Optimization", // Set the constructed object's name before using it.
            Acronym = "IWPSO", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.SwarmIntelligence, // Classify the implementation as a swarm intelligence method.
            Mechanisms = MetaheuristicMechanism.Swarm, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = [InertiaWeightPsoReferences.ShiEberhart1998] // Set the constructed object's references before using it.
        }; // Complete the initialized value before exposing it to subsequent work.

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
        IOptimizationProblem<double[]> problem, // Problem that supplies the objective and its optimization direction.
        InertiaWeightPsoParameters parameters, // Algorithm-specific configuration for this run.
        ISolutionCloner<double[]> solutionCloner, // Cloner used to capture independent solution snapshots.
        IStoppingCriterion stoppingCriterion, // Receive the policy that decides when to stop at a checkpoint.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        IOptimizationCallback<double[]>? callback = null, // Optional observer of the optimization lifecycle.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        parameters.Validate(); // Reject inconsistent search settings before using them.

        return ScientificCanonicalPsoRunner.Optimize( // Return the result of the operation configured by the following arguments.
            Descriptor, // Supply Descriptor as input 1 to Optimize.
            "Shi-Eberhart-1998-constant-inertia", // Supply the literal text used by Optimize on this path.
            problem, // Supply the objective, search space, and optimization sense for this run.
            parameters.SwarmSize, // Use the configured swarm size for this operation.
            parameters.MaximumIterations, // Pass the configured iteration limit to Optimize.
            parameters.CognitiveCoefficient, // Use the configured cognitive coefficient for this operation.
            parameters.SocialCoefficient, // Use the configured social coefficient for this operation.
            parameters.InitialVelocityRangeFraction, // Use the configured initial velocity range fraction for this operation.
            new ConstantInertiaDynamics(parameters.InertiaWeight), // Construct the value consumed as input 9 to Optimize.
            solutionCloner, // Use the selected cloning policy when a solution snapshot must be retained.
            stoppingCriterion, // Evaluate this caller-supplied policy at the optimizer's stopping checkpoints.
            options, // Forward the run-wide controls without rechoosing the seed.
            callback, // Forward the observer for the optimization lifecycle.
            cancellationToken); // Pass the caller's cancellation signal to Optimize.
    } // End the run after its result or stopping path has been resolved.
} // End the scope of the members that make up InertiaWeightParticleSwarmOptimizer.
