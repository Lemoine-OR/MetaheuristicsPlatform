using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.CMAES; // Keep the following types in the MetaheuristicsPlatform.Algorithms.CMAES namespace.

/// <summary>
/// BIPOP-CMA-ES of Hansen (2009): interlaces the IPOP large-population
/// regime with randomized small-population restarts and balances the two
/// regimes by their cumulative objective-evaluation budgets.
/// </summary>
public sealed class BipopCmaEsOptimizer : // Keep the state and operations for BipopCmaEsOptimizer together.
    IMetaheuristic<double[], RestartCmaEsParameters> // Provide the IMetaheuristic<double[], RestartCmaEsParameters> contract through this implementation.
{ // Keep the implementation and owned state for BipopCmaEsOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.BipopCmaEs, // Set the id for later work on this path.
            Name = "BIPOP-CMA-ES", // Set the constructed object's name before using it.
            Acronym = "BIPOP-CMA-ES", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Evolutionary, // Classify the algorithm by its use of evolutionary search mechanisms.
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.EvolutionaryOperators | // Compute the next mechanisms from the following expression.
                MetaheuristicMechanism.Adaptive | // Advertise the algorithm's adaptive update mechanism.
                MetaheuristicMechanism.MemoryBased, // Include this flag alongside the other capabilities described by the mask.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
            [ // Provide the following sequence in the order expected by its consumer.
                CmaEsReferences.Hansen2009Bipop, // Include this entry in the order expected by the collection's consumer.
                CmaEsReferences.AugerHansen2005, // Include this entry in the order expected by the collection's consumer.
                CmaEsReferences.HansenOstermeier2001 // Include this entry in the order expected by the collection's consumer.
            ] // Complete the sequence before passing its elements to the next operation.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public RestartCmaEsParameters CreateDefaultParameters() => // Expose the default configuration separately from the active run.
        new(); // Start with a freshly constructed value using its default configuration.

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
        RestartCmaEsParameters parameters, // Algorithm-specific configuration for this run.
        ISolutionCloner<double[]> solutionCloner, // Cloner used to capture independent solution snapshots.
        IStoppingCriterion stoppingCriterion, // Receive the policy that decides when to stop at a checkpoint.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        IOptimizationCallback<double[]>? callback = null, // Optional observer of the optimization lifecycle.
        CancellationToken cancellationToken = default) => // Token the run can observe when cancellation is requested.
        RestartCmaEsKernel.Optimize( // Run the configured optimizer against the supplied problem.
            Descriptor, // Supply Descriptor as input 1 to Optimize.
            RestartCmaEsStrategy.Bipop, // Use RestartCmaEsStrategy's bipop as an input to Optimize.
            problem, // Supply the objective, search space, and optimization sense for this run.
            parameters, // Apply the method-specific configuration selected by the caller.
            solutionCloner, // Use the selected cloning policy when a solution snapshot must be retained.
            stoppingCriterion, // Evaluate this caller-supplied policy at the optimizer's stopping checkpoints.
            options, // Forward the run-wide controls without rechoosing the seed.
            callback, // Forward the observer for the optimization lifecycle.
            cancellationToken); // Pass the caller's cancellation signal to Optimize.
} // End the scope of the members that make up BipopCmaEsOptimizer.
