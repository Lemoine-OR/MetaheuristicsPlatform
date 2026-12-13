using MetaheuristicsPlatform.Algorithms.GeneticAlgorithm; // Bring the MetaheuristicsPlatform.Algorithms.GeneticAlgorithm contracts into scope for this file.
using MetaheuristicsPlatform.Algorithms.Neighborhood; // Bring the MetaheuristicsPlatform.Algorithms.Neighborhood contracts into scope for this file.
using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.Memetic; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Memetic namespace.

/// <summary>
/// Canonical GA-backed memetic algorithm: shared generational evolutionary search plus
/// configurable local improvement and Lamarckian/Baldwinian learning.
/// </summary>
public sealed class MemeticAlgorithmOptimizer<TSolution> : // Keep the state and operations for MemeticAlgorithmOptimizer together.
    IMetaheuristic<TSolution,MemeticAlgorithmParameters> // Provide the IMetaheuristic<TSolution,MemeticAlgorithmParameters> contract through this implementation.
{ // Keep the implementation and owned state for MemeticAlgorithmOptimizer within this type.
    private readonly MemeticGeneticExecutionExtension<TSolution> _memeticExtension; // Keep the memetic extension as state owned by this type.
    private readonly GenerationalGeneticAlgorithmOptimizer<TSolution> _engine; // Keep the engine as state owned by this type.

    /// <summary>Creates the optimizer with the components it will use to execute a run.</summary>
    /// <param name="initializer">Component or callback that supplies the initial population.</param>
    /// <param name="crossover">Component or callback that combines parent solutions.</param>
    /// <param name="mutation">Component or callback that generates a variation of a solution.</param>
    /// <param name="localSearch">Local improvement procedure used by the search.</param>
    /// <param name="localSearchPolicy">Policy that determines when to apply local search.</param>
    /// <param name="learningPolicy">Policy that controls how local improvements are written back.</param>
    /// <param name="tournamentSize">Number of candidates compared in a selection tournament.</param>
    public MemeticAlgorithmOptimizer( // Creates the optimizer with the components it will use to execute a run.
        IGeneticPopulationInitializer<TSolution> initializer, // Component or callback that supplies the initial population.
        IGeneticCrossoverMethod<TSolution> crossover, // Component or callback that combines parent solutions.
        IGeneticMutationMethod<TSolution> mutation, // Component or callback that generates a variation of a solution.
        ILocalSearchProcedure<TSolution> localSearch, // Local improvement procedure used by the search.
        IMemeticLocalSearchPolicy? localSearchPolicy = null, // Policy that determines when to apply local search.
        IMemeticLearningPolicy? learningPolicy = null, // Policy that controls how local improvements are written back.
        int tournamentSize = 2) // Number of candidates compared in a selection tournament.
        : this( // Delegate initialization to the overload that takes the arguments below.
            initializer, // Provide initializer at input 1 to the delegated constructor.
            new TournamentGeneticParentSelectionMethod<TSolution>( // Construct the value consumed as argument 2.
                tournamentSize), // Use the current tournament size for TournamentGeneticParentSelectionMethod<TSolution>.
            crossover, // Provide crossover at input 3 to the delegated constructor.
            mutation, // Provide mutation at input 4 to the delegated constructor.
            localSearch, // Provide localSearch at input 5 to the delegated constructor.
            localSearchPolicy, // Provide localSearchPolicy at input 6 to the delegated constructor.
            learningPolicy) // Provide learningPolicy at input 7 to the delegated constructor.
    { // Establish the initial state of MemeticAlgorithmOptimizer.
    } // Complete MemeticAlgorithmOptimizer construction after its initialization steps.

    /// <summary>Creates the optimizer with the components it will use to execute a run.</summary>
    /// <param name="initializer">Component or callback that supplies the initial population.</param>
    /// <param name="parentSelection">Strategy that selects parents from the current population.</param>
    /// <param name="crossover">Component or callback that combines parent solutions.</param>
    /// <param name="mutation">Component or callback that generates a variation of a solution.</param>
    /// <param name="localSearch">Local improvement procedure used by the search.</param>
    /// <param name="localSearchPolicy">Policy that determines when to apply local search.</param>
    /// <param name="learningPolicy">Policy that controls how local improvements are written back.</param>
    public MemeticAlgorithmOptimizer( // Creates the optimizer with the components it will use to execute a run.
        IGeneticPopulationInitializer<TSolution> initializer, // Component or callback that supplies the initial population.
        IGeneticParentSelectionMethod<TSolution> parentSelection, // Strategy that selects parents from the current population.
        IGeneticCrossoverMethod<TSolution> crossover, // Component or callback that combines parent solutions.
        IGeneticMutationMethod<TSolution> mutation, // Component or callback that generates a variation of a solution.
        ILocalSearchProcedure<TSolution> localSearch, // Local improvement procedure used by the search.
        IMemeticLocalSearchPolicy? localSearchPolicy = null, // Policy that determines when to apply local search.
        IMemeticLearningPolicy? learningPolicy = null) // Policy that controls how local improvements are written back.
    { // Establish the initial state of MemeticAlgorithmOptimizer.
        _memeticExtension = // Set the memetic extension for later work on this path.
            new MemeticGeneticExecutionExtension<TSolution>( // Use this value for the memetic extension update.
                localSearch, // Supply localSearch as input 1 to MemeticGeneticExecutionExtension<TSolution>.
                localSearchPolicy ?? // Use the fallback when the preferred value is absent.
                    new EveryOffspringMemeticLocalSearchPolicy(), // Supply the fallback when the preferred value is unavailable.
                learningPolicy ?? // Use the fallback when the preferred value is absent.
                    new LamarckianMemeticLearningPolicy()); // Supply the fallback when the preferred value is unavailable.

        _engine = // Set the engine for later work on this path.
            new GenerationalGeneticAlgorithmOptimizer<TSolution>( // Use this value for the engine update.
                initializer, // Supply initializer as input 1 to GenerationalGeneticAlgorithmOptimizer<TSolution>.
                parentSelection, // Supply parentSelection as input 2 to GenerationalGeneticAlgorithmOptimizer<TSolution>.
                crossover, // Supply crossover as input 3 to GenerationalGeneticAlgorithmOptimizer<TSolution>.
                mutation, // Supply mutation as input 4 to GenerationalGeneticAlgorithmOptimizer<TSolution>.
                Descriptor, // Supply Descriptor as input 5 to GenerationalGeneticAlgorithmOptimizer<TSolution>.
                _memeticExtension); // Supply _memeticExtension as input 6 to GenerationalGeneticAlgorithmOptimizer<TSolution>.
    } // Complete MemeticAlgorithmOptimizer construction after its initialization steps.

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id = MetaheuristicAlgorithmIds.MemeticAlgorithm, // Set the id for later work on this path.
        Name = "Memetic Algorithm - Moscato", // Set the constructed object's name before using it.
        Acronym = "MA", // Set the constructed object's acronym before using it.
        SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
        Families = // Group the implementation under the scientific families listed below.
            MetaheuristicFamily.Evolutionary | // Compute the next families from the following expression.
            MetaheuristicFamily.LocalSearch | // Include this flag alongside the other capabilities described by the mask.
            MetaheuristicFamily.Hybrid, // Include hybrid search in the descriptor's family classification.
        Mechanisms = // Record the operational mechanisms exposed in the descriptor.
            MetaheuristicMechanism.EvolutionaryOperators | // Compute the next mechanisms from the following expression.
            MetaheuristicMechanism.Hybrid | // Include this flag alongside the other capabilities described by the mask.
            MetaheuristicMechanism.Adaptive, // Include this flag alongside the other capabilities described by the mask.
        SearchSpaces = // Declare the search-space representations supported by this catalog descriptor.
            SearchSpaceKind.Continuous | // Include this representation in the descriptor's supported-space mask.
            SearchSpaceKind.Binary | // Include this representation in the descriptor's supported-space mask.
            SearchSpaceKind.Integer | // Include this representation in the descriptor's supported-space mask.
            SearchSpaceKind.Permutation | // Include this representation in the descriptor's supported-space mask.
            SearchSpaceKind.Combinatorial | // Include this representation in the descriptor's supported-space mask.
            SearchSpaceKind.Mixed, // Include mixed variable representations in the supported-space mask.
        IsStochastic = true, // Indicate that the algorithm consumes a random stream.
        References = // Associate the descriptor with its existing scientific reference records.
        [ // Provide the following sequence in the order expected by its consumer.
            MemeticAlgorithmReferences.Moscato1989, // Include this entry in the order expected by the collection's consumer.
            MemeticAlgorithmReferences.KrasnogorSmith2005 // Include this entry in the order expected by the collection's consumer.
        ] // Complete the sequence before passing its elements to the next operation.
    }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public MemeticAlgorithmParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

    /// <summary>Runs this optimizer against the supplied problem using the configured search and stopping policies.</summary>
    /// <param name="problem">Problem that supplies the objective and its optimization direction.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="solutionCloner">Cloner used to capture independent solution snapshots.</param>
    /// <param name="stoppingCriterion">Criterion evaluated at the checkpoints defined by the implementation.</param>
    /// <param name="options">Optional run-wide settings such as the random seed.</param>
    /// <param name="callback">Optional observer of the optimization lifecycle.</param>
    /// <param name="cancellationToken">Token the run can observe when cancellation is requested.</param>
    /// <returns>The optimization result, including the best solution tracked by the run.</returns>
    public OptimizationResult<TSolution> Optimize( // Start the platform lifecycle with the problem and policies chosen by the caller.
        IOptimizationProblem<TSolution> problem, // Problem that supplies the objective and its optimization direction.
        MemeticAlgorithmParameters parameters, // Algorithm-specific configuration for this run.
        ISolutionCloner<TSolution> solutionCloner, // Cloner used to capture independent solution snapshots.
        IStoppingCriterion stoppingCriterion, // Receive the policy that decides when to stop at a checkpoint.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        IOptimizationCallback<TSolution>? callback = null, // Optional observer of the optimization lifecycle.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        parameters.Validate(); // Reject inconsistent search settings before using them.

        _memeticExtension.Reset(); // Prepare state through Reset before consuming it.

        return _engine.Optimize( // Return the result of the operation configured by the following arguments.
            problem, // Supply the objective, search space, and optimization sense for this run.
            parameters.GeneticAlgorithm, // Use the configured genetic algorithm for this operation.
            solutionCloner, // Use the selected cloning policy when a solution snapshot must be retained.
            stoppingCriterion, // Evaluate this caller-supplied policy at the optimizer's stopping checkpoints.
            options, // Forward the run-wide controls without rechoosing the seed.
            callback, // Forward the observer for the optimization lifecycle.
            cancellationToken); // Pass the caller's cancellation signal to Optimize.
    } // End the run after its result or stopping path has been resolved.
} // End the scope of the members that make up MemeticAlgorithmOptimizer.
