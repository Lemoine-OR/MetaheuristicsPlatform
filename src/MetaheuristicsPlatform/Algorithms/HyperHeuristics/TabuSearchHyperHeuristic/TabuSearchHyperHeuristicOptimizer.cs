using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.HyperHeuristics;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.HyperHeuristics.TabuSearchHyperHeuristic;

/// <summary>Implements Tabu-Search Hyper-Heuristic for the platform.</summary>
/// <remarks>Catalog applicability: Reusable cross-domain heuristic selection and adaptive operator control</remarks>
public sealed class TabuSearchHyperHeuristicOptimizer :
    IHyperHeuristicOptimizer<TabuSearchHyperHeuristicParameters>
{
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        {
            Id = MetaheuristicAlgorithmIds.TabuSearchHyperHeuristic,
            Name = "Tabu-Search Hyper-Heuristic",
            Acronym = "TS-HH",
            SolutionModel = MetaheuristicSolutionModel.SingleSolution,
            Families =
                MetaheuristicFamily.Other |
                MetaheuristicFamily.Hybrid,
            Mechanisms =
                MetaheuristicMechanism.MemoryBased |
                MetaheuristicMechanism.Adaptive |
                MetaheuristicMechanism.Hybrid,
            SearchSpaces =
                SearchSpaceKind.Continuous |
                SearchSpaceKind.Binary |
                SearchSpaceKind.Integer |
                SearchSpaceKind.Permutation |
                SearchSpaceKind.Combinatorial |
                SearchSpaceKind.Mixed,
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References =
                new[]
                {
                    TabuSearchHyperHeuristicOptimizerReferences.Primary
                }
        };

/// <summary>Runs the optimizer for the supplied problem or domain.</summary>
/// <param name="domain">Domain that supplies objective evaluation and low-level heuristics.</param>
/// <param name="parameters">Algorithm-specific settings for this run.</param>
/// <param name="options">Optional common run settings, including the seed where applicable.</param>
/// <param name="cancellationToken">Token used to observe cancellation during the run.</param>
/// <returns>The result, including the outcome recorded by the implementation.</returns>
public HyperHeuristicOptimizationResult Optimize( // Runs the optimizer for the supplied problem or domain.
        IHyperHeuristicDomain domain, // Domain that supplies objective evaluation and low-level heuristics.
        TabuSearchHyperHeuristicParameters parameters, // Algorithm-specific settings for this run.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    {
        ArgumentNullException.ThrowIfNull(domain);
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        parameters.Validate(); // Reject inconsistent search settings before using them.
        HyperHeuristicToolkit.ValidateDomain(domain);

        IRandomSource random =
            HyperHeuristicToolkit.CreateRandom(options, out ulong seed);

        int evaluations = 0;
        HyperHeuristicCandidate current =
            HyperHeuristicToolkit.Initialize(domain, random, ref evaluations);
        HyperHeuristicCandidate best =
            new(current.Solution.Clone(), current.Objective);
        List<string> trace = new(parameters.MaximumIterations);
        int count = domain.Heuristics.Count;
        double[] scores = new double[count];
        int[] tabuUntil = new int[count];

        for (int iteration = 0; iteration < parameters.MaximumIterations; iteration++)
        {
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            int selected = SelectNonTabuHeuristic(scores, tabuUntil, iteration, parameters.Exploration, random);

            HyperHeuristicCandidate candidate =
                HyperHeuristicToolkit.CloneAndApply(
                    domain, current, selected, random, ref evaluations);

            double signed = HyperHeuristicToolkit.SignedImprovement(current.Objective, candidate.Objective, domain.Sense);
            scores[selected] = (1.0 - parameters.LearningRate) * scores[selected] + parameters.LearningRate * Math.Max(0.0, signed);
            if (signed > 0.0) current = candidate;
            else tabuUntil[selected] = iteration + parameters.TabuTenure;

            if (HyperHeuristicToolkit.Better(
                    current.Objective,
                    best.Objective,
                    domain.Sense))
                best =
                    new HyperHeuristicCandidate(
                        current.Solution.Clone(),
                        current.Objective);

            trace.Add(domain.Heuristics[selected].Id);
        }

        return HyperHeuristicToolkit.Result(
            best, trace, evaluations, parameters.MaximumIterations, seed);
    }

    private static int SelectNonTabuHeuristic(IReadOnlyList<double> scores, IReadOnlyList<int> tabuUntil, int iteration, double exploration, IRandomSource random)
    {
        int best = -1; double bestValue = double.NegativeInfinity;
        for (int i = 0; i < scores.Count; i++)
        {
            if (tabuUntil[i] > iteration)
                continue;
            double value = scores[i] + exploration * 1e-9 * random.NextDouble();
            if (value > bestValue) { bestValue = value; best = i; }
        }
        return best >= 0 ? best : random.NextInt32(scores.Count);
    }
}
