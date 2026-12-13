using MetaheuristicsPlatform.Callbacks;
using MetaheuristicsPlatform.Catalog;
using MetaheuristicsPlatform.Classification;
using MetaheuristicsPlatform.Core;
using MetaheuristicsPlatform.Stopping;

namespace MetaheuristicsPlatform.Algorithms.AntColony;

/// <summary>
/// Generic MAX-MIN Ant System of Stutzle and Hoos (2000).
/// </summary>
public sealed class MaxMinAntSystemOptimizer<
    TSolution,
    TComponent,
    TPheromoneKey,
    TEnumerator> :
    IMetaheuristic<TSolution, MaxMinAntSystemParameters>
    where TPheromoneKey : notnull
    where TEnumerator : struct, IAntColonyCandidateEnumerator<TComponent>
{
    private readonly AntSystemConstructionEngine<
        TSolution,TComponent,TPheromoneKey,TEnumerator> _construction;
    private readonly IAntSystemDepositPolicy<TSolution> _depositPolicy;
    private readonly IEqualityComparer<TPheromoneKey>? _pheromoneKeyComparer;

    /// <summary>Creates the optimizer with the components it will use to execute a run.</summary>
    /// <param name="constructionModel">Problem-specific model used to construct candidate solutions.</param>
    /// <param name="depositPolicy">Policy that computes pheromone deposits.</param>
    /// <param name="pheromoneKeyComparer">Optional equality comparer for pheromone keys.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public MaxMinAntSystemOptimizer(
        IAntColonyConstructionModel<
            TSolution,TComponent,TPheromoneKey,TEnumerator> constructionModel,
        IAntSystemDepositPolicy<TSolution> depositPolicy,
        IEqualityComparer<TPheromoneKey>? pheromoneKeyComparer = null)
    {
        _construction =
            new AntSystemConstructionEngine<
                TSolution,TComponent,TPheromoneKey,TEnumerator>(
                constructionModel ??
                throw new ArgumentNullException(nameof(constructionModel)));

        _depositPolicy =
            depositPolicy ??
            throw new ArgumentNullException(nameof(depositPolicy));

        _pheromoneKeyComparer = pheromoneKeyComparer;
    }

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    {
        Id = MetaheuristicAlgorithmIds.MaxMinAntSystem,
        Name = "MAX-MIN Ant System - Stutzle-Hoos",
        Acronym = "MMAS",
        SolutionModel = MetaheuristicSolutionModel.Population,
        Families =
            MetaheuristicFamily.SwarmIntelligence |
            MetaheuristicFamily.Constructive,
        Mechanisms =
            MetaheuristicMechanism.Swarm |
            MetaheuristicMechanism.Constructive |
            MetaheuristicMechanism.MemoryBased |
            MetaheuristicMechanism.Adaptive,
        SearchSpaces =
            SearchSpaceKind.Binary |
            SearchSpaceKind.Integer |
            SearchSpaceKind.Permutation |
            SearchSpaceKind.Combinatorial |
            SearchSpaceKind.Mixed,
        IsStochastic = true,
        References = [ AntSystemReferences.StutzleHoos2000 ]
    };

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public MaxMinAntSystemParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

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
        MaxMinAntSystemParameters parameters,
        ISolutionCloner<TSolution> solutionCloner,
        IStoppingCriterion stoppingCriterion,
        OptimizationOptions? options = null,
        IOptimizationCallback<TSolution>? callback = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(problem);
        ArgumentNullException.ThrowIfNull(parameters);
        ArgumentNullException.ThrowIfNull(solutionCloner);
        ArgumentNullException.ThrowIfNull(stoppingCriterion);

        parameters.Validate();

        var context =
            new OptimizationContext<TSolution>(
                Descriptor,
                problem,
                solutionCloner,
                stoppingCriterion,
                options,
                callback,
                cancellationToken);

        var pheromones =
            new AntSystemPheromoneMemory<TPheromoneKey>(
                parameters.InitialPheromone,
                parameters.EvaporationRate,
                _pheromoneKeyComparer,
                parameters.MinimumPheromone,
                parameters.MaximumPheromone);

        AdvancedAntColonyState state = default;
        context.Start(state);

        TSolution? globalBestSolution = default;
        IReadOnlyList<TPheromoneKey>? globalBestPath = null;
        double globalBestObjective = problem.Sense.WorstValue();
        bool hasGlobalBest = false;

        long antsConstructed = 0;
        long constructionSteps = 0;
        long transitionEvaluations = 0;
        long globalUpdates = 0;
        int restarts = 0;
        int nonImproving = 0;

        for (int iteration = 1;
             iteration <= parameters.MaximumIterations;
             iteration++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            TSolution? iterationBestSolution = default;
            IReadOnlyList<TPheromoneKey>? iterationBestPath = null;
            double iterationBestObjective = problem.Sense.WorstValue();
            bool hasIterationBest = false;
            bool improvedThisIteration = false;

            for (int ant = 0; ant < parameters.AntCount; ant++)
            {
                AntColonyConstructionResult<TSolution,TPheromoneKey> construction =
                    _construction.Construct(
                        problem,
                        context.Random,
                        pheromones,
                        parameters.Alpha,
                        parameters.Beta,
                        parameters.MaximumConstructionSteps,
                        cancellationToken);

                antsConstructed++;
                constructionSteps += construction.ConstructionSteps;
                transitionEvaluations += construction.TransitionEvaluations;

                state = new AdvancedAntColonyState(
                    iteration - 1,
                    antsConstructed,
                    constructionSteps,
                    transitionEvaluations,
                    pheromones.Count,
                    globalUpdates,
                    0,
                    restarts,
                    nonImproving,
                    hasIterationBest ? iterationBestObjective : null);

                double objective =
                    context.Evaluate(construction.Solution, state);

                if (!hasIterationBest ||
                    problem.Sense.IsBetter(objective, iterationBestObjective))
                {
                    iterationBestObjective = objective;
                    iterationBestSolution = solutionCloner.Clone(construction.Solution);
                    iterationBestPath = construction.PheromoneKeys.ToArray();
                    hasIterationBest = true;
                }

                if (!hasGlobalBest ||
                    problem.Sense.IsBetter(objective, globalBestObjective))
                {
                    globalBestObjective = objective;
                    globalBestSolution = solutionCloner.Clone(construction.Solution);
                    globalBestPath = construction.PheromoneKeys.ToArray();
                    hasGlobalBest = true;
                    improvedThisIteration = true;
                }

                StoppingDecision stop =
                    context.EvaluateStopping(state);

                if (stop.ShouldStop)
                {
                    return context.Complete(stop, state);
                }
            }

            if (!hasIterationBest ||
                iterationBestSolution is null ||
                iterationBestPath is null ||
                !hasGlobalBest ||
                globalBestSolution is null ||
                globalBestPath is null)
            {
                throw new InvalidOperationException(
                    "MMAS completed a colony without a valid best solution.");
            }

            pheromones.Evaporate();

            TSolution reinforcementSolution;
            IReadOnlyList<TPheromoneKey> reinforcementPath;
            double reinforcementObjective;

            if (parameters.BestSource ==
                MaxMinAntSystemBestSource.IterationBest)
            {
                reinforcementSolution = iterationBestSolution;
                reinforcementPath = iterationBestPath;
                reinforcementObjective = iterationBestObjective;
            }
            else
            {
                reinforcementSolution = globalBestSolution;
                reinforcementPath = globalBestPath;
                reinforcementObjective = globalBestObjective;
            }

            double deposit =
                _depositPolicy.GetDeposit(
                    in reinforcementSolution,
                    reinforcementObjective,
                    0,
                    1,
                    problem);

            if (!double.IsFinite(deposit) || deposit < 0.0)
            {
                throw new InvalidOperationException(
                    "MMAS deposit policy returned an invalid deposit.");
            }

            foreach (TPheromoneKey key in reinforcementPath)
            {
                pheromones.Deposit(key, deposit);
                globalUpdates++;
            }

            nonImproving =
                improvedThisIteration
                    ? 0
                    : nonImproving + 1;

            if (parameters.RestartAfterNonImprovingIterations > 0 &&
                nonImproving >= parameters.RestartAfterNonImprovingIterations)
            {
                pheromones.Reset();
                restarts++;
                nonImproving = 0;
            }

            state = new AdvancedAntColonyState(
                iteration,
                antsConstructed,
                constructionSteps,
                transitionEvaluations,
                pheromones.Count,
                globalUpdates,
                0,
                restarts,
                nonImproving,
                iterationBestObjective);

            context.CompleteIteration(
                iterationBestObjective,
                state);

            StoppingDecision iterationStop =
                context.EvaluateStopping(state);

            if (iterationStop.ShouldStop)
            {
                return context.Complete(iterationStop, state);
            }
        }

        return context.Complete(
            StoppingDecision.Stop(
                "MaximumMaxMinAntSystemIterations",
                "The configured MAX-MIN Ant System iteration limit was reached."),
            state);
    }
}
