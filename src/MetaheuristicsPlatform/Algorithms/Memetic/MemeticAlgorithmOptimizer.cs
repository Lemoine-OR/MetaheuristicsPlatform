using MetaheuristicsPlatform.Algorithms.GeneticAlgorithm;
using MetaheuristicsPlatform.Algorithms.Neighborhood;
using MetaheuristicsPlatform.Callbacks;
using MetaheuristicsPlatform.Catalog;
using MetaheuristicsPlatform.Classification;
using MetaheuristicsPlatform.Core;
using MetaheuristicsPlatform.Stopping;

namespace MetaheuristicsPlatform.Algorithms.Memetic;

/// <summary>
/// Canonical GA-backed memetic algorithm: shared generational evolutionary search plus
/// configurable local improvement and Lamarckian/Baldwinian learning.
/// </summary>
public sealed class MemeticAlgorithmOptimizer<TSolution> :
    IMetaheuristic<TSolution,MemeticAlgorithmParameters>
{
    private readonly MemeticGeneticExecutionExtension<TSolution> _memeticExtension;
    private readonly GenerationalGeneticAlgorithmOptimizer<TSolution> _engine;

    /// <summary>Creates the optimizer with the components it will use to execute a run.</summary>
    /// <param name="initializer">Component or callback that supplies the initial population.</param>
    /// <param name="crossover">Component or callback that combines parent solutions.</param>
    /// <param name="mutation">Component or callback that generates a variation of a solution.</param>
    /// <param name="localSearch">Local improvement procedure used by the search.</param>
    /// <param name="localSearchPolicy">Policy that determines when to apply local search.</param>
    /// <param name="learningPolicy">Policy that controls how local improvements are written back.</param>
    /// <param name="tournamentSize">Number of candidates compared in a selection tournament.</param>
    public MemeticAlgorithmOptimizer(
        IGeneticPopulationInitializer<TSolution> initializer,
        IGeneticCrossoverMethod<TSolution> crossover,
        IGeneticMutationMethod<TSolution> mutation,
        ILocalSearchProcedure<TSolution> localSearch,
        IMemeticLocalSearchPolicy? localSearchPolicy = null,
        IMemeticLearningPolicy? learningPolicy = null,
        int tournamentSize = 2)
        : this(
            initializer,
            new TournamentGeneticParentSelectionMethod<TSolution>(
                tournamentSize),
            crossover,
            mutation,
            localSearch,
            localSearchPolicy,
            learningPolicy)
    {
    }

    /// <summary>Creates the optimizer with the components it will use to execute a run.</summary>
    /// <param name="initializer">Component or callback that supplies the initial population.</param>
    /// <param name="parentSelection">Strategy that selects parents from the current population.</param>
    /// <param name="crossover">Component or callback that combines parent solutions.</param>
    /// <param name="mutation">Component or callback that generates a variation of a solution.</param>
    /// <param name="localSearch">Local improvement procedure used by the search.</param>
    /// <param name="localSearchPolicy">Policy that determines when to apply local search.</param>
    /// <param name="learningPolicy">Policy that controls how local improvements are written back.</param>
    public MemeticAlgorithmOptimizer(
        IGeneticPopulationInitializer<TSolution> initializer,
        IGeneticParentSelectionMethod<TSolution> parentSelection,
        IGeneticCrossoverMethod<TSolution> crossover,
        IGeneticMutationMethod<TSolution> mutation,
        ILocalSearchProcedure<TSolution> localSearch,
        IMemeticLocalSearchPolicy? localSearchPolicy = null,
        IMemeticLearningPolicy? learningPolicy = null)
    {
        _memeticExtension =
            new MemeticGeneticExecutionExtension<TSolution>(
                localSearch,
                localSearchPolicy ??
                    new EveryOffspringMemeticLocalSearchPolicy(),
                learningPolicy ??
                    new LamarckianMemeticLearningPolicy());

        _engine =
            new GenerationalGeneticAlgorithmOptimizer<TSolution>(
                initializer,
                parentSelection,
                crossover,
                mutation,
                Descriptor,
                _memeticExtension);
    }

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    {
        Id = MetaheuristicAlgorithmIds.MemeticAlgorithm,
        Name = "Memetic Algorithm - Moscato",
        Acronym = "MA",
        SolutionModel = MetaheuristicSolutionModel.Population,
        Families =
            MetaheuristicFamily.Evolutionary |
            MetaheuristicFamily.LocalSearch |
            MetaheuristicFamily.Hybrid,
        Mechanisms =
            MetaheuristicMechanism.EvolutionaryOperators |
            MetaheuristicMechanism.Hybrid |
            MetaheuristicMechanism.Adaptive,
        SearchSpaces =
            SearchSpaceKind.Continuous |
            SearchSpaceKind.Binary |
            SearchSpaceKind.Integer |
            SearchSpaceKind.Permutation |
            SearchSpaceKind.Combinatorial |
            SearchSpaceKind.Mixed,
        IsStochastic = true,
        References =
        [
            MemeticAlgorithmReferences.Moscato1989,
            MemeticAlgorithmReferences.KrasnogorSmith2005
        ]
    };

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
        IOptimizationProblem<TSolution> problem,
        MemeticAlgorithmParameters parameters,
        ISolutionCloner<TSolution> solutionCloner,
        IStoppingCriterion stoppingCriterion,
        OptimizationOptions? options = null,
        IOptimizationCallback<TSolution>? callback = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(parameters);
        parameters.Validate();

        _memeticExtension.Reset();

        return _engine.Optimize(
            problem,
            parameters.GeneticAlgorithm,
            solutionCloner,
            stoppingCriterion,
            options,
            callback,
            cancellationToken);
    }
}
