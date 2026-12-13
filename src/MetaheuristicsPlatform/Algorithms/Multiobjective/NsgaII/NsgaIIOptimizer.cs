using MetaheuristicsPlatform.Catalog;
using MetaheuristicsPlatform.Classification;
using MetaheuristicsPlatform.Core;
using MetaheuristicsPlatform.Multiobjective;
using MetaheuristicsPlatform.Random;

namespace MetaheuristicsPlatform.Algorithms.Multiobjective.NsgaII;

/// <summary>Implements NSGA-II for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous native multiobjective Pareto optimization</remarks>
public sealed class NsgaIIOptimizer :
    IMultiobjectiveOptimizer<NsgaIIParameters>
{
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        {
            Id = MetaheuristicAlgorithmIds.NsgaII,
            Name = "NSGA-II",
            Acronym = "NSGA-II",
            SolutionModel = MetaheuristicSolutionModel.Population,
            Families = MetaheuristicFamily.Evolutionary,
            Mechanisms = MetaheuristicMechanism.Adaptive,
            SearchSpaces = SearchSpaceKind.Continuous,
            IsStochastic = true,
            References =
                new[]
                {
                    NsgaIIReferences.DebPratapAgarwalMeyarivan2002
                }
        };

    /// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
    /// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
    /// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
    /// <returns>The recorded optimization outcome.</returns>
    public MultiobjectiveOptimizationResult Optimize(
        IContinuousMultiobjectiveOptimizationProblem problem,
        NsgaIIParameters parameters,
        OptimizationOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(problem);
        ArgumentNullException.ThrowIfNull(parameters);
        parameters.Validate();

        IRandomSource random =
            MultiobjectiveToolkit.CreateRandom(
                options,
                out ulong seed);

        int evaluations = 0;

        List<MoCandidate> population =
            MultiobjectiveToolkit.Initialize(
                problem,
                parameters.PopulationSize,
                random,
                ref evaluations);

        MultiobjectiveToolkit.SortFronts(
            population,
            problem.ObjectiveSenses);

        double mutationProbability =
            parameters.MutationProbability < 0.0
                ? 1.0 / problem.SearchSpace.Dimension
                : parameters.MutationProbability;

        for (int generation = 0;
             generation < parameters.MaximumGenerations;
             generation++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            List<MoCandidate> offspring =
                new(parameters.PopulationSize);

            while (offspring.Count <
                   parameters.PopulationSize)
            {
                MoCandidate firstParent =
                    MultiobjectiveToolkit.Tournament(
                        population,
                        random);

                MoCandidate secondParent =
                    MultiobjectiveToolkit.Tournament(
                        population,
                        random);

                double[] child =
                    MultiobjectiveToolkit.SbxChild(
                        firstParent.Position,
                        secondParent.Position,
                        problem.SearchSpace,
                        random,
                        parameters.CrossoverProbability,
                        parameters.CrossoverDistributionIndex);

                MultiobjectiveToolkit.PolynomialMutate(
                    child,
                    problem.SearchSpace,
                    random,
                    mutationProbability,
                    parameters.MutationDistributionIndex);

                problem.SearchSpace.Clamp(child);

                offspring.Add(
                    MultiobjectiveToolkit.Evaluate(
                        problem,
                        child,
                        ref evaluations));
            }

            List<MoCandidate> combined =
                new(
                    population.Count +
                    offspring.Count);

            combined.AddRange(population);
            combined.AddRange(offspring);

            population =
                MultiobjectiveToolkit.NsgaEnvironmentalSelection(
                    combined,
                    parameters.PopulationSize,
                    problem.ObjectiveSenses);
        }

        return new MultiobjectiveOptimizationResult(
            MultiobjectiveToolkit.ResultFront(
                population,
                problem.ObjectiveSenses),
            evaluations,
            parameters.MaximumGenerations,
            seed);
    }
}
