using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.HyperHeuristics;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.HyperHeuristics.FuzzyAdaptiveLateAcceptanceHyperHeuristic;

/// <summary>Implements Fuzzy Adaptive Late-Acceptance Hyper-Heuristic for the platform.</summary>
/// <remarks>Catalog applicability: Reusable cross-domain heuristic selection and adaptive operator control</remarks>
public sealed class FuzzyAdaptiveLateAcceptanceHyperHeuristicOptimizer :
    IHyperHeuristicOptimizer<FuzzyAdaptiveLateAcceptanceHyperHeuristicParameters>
{ // Keep the implementation and owned state for FuzzyAdaptiveLateAcceptanceHyperHeuristicOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        {
            Id = MetaheuristicAlgorithmIds.FuzzyAdaptiveLateAcceptanceHyperHeuristic,
            Name = "Fuzzy Adaptive Late-Acceptance Hyper-Heuristic",
            Acronym = "FALA-HH",
            SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
            Families =
                MetaheuristicFamily.Other |
                MetaheuristicFamily.Hybrid,
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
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
            References = // Associate the descriptor with its existing scientific reference records.
                new[]
                {
                    FuzzyAdaptiveLateAcceptanceHyperHeuristicOptimizerReferences.Primary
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
        FuzzyAdaptiveLateAcceptanceHyperHeuristicParameters parameters, // Algorithm-specific settings for this run.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Enter the optimization pipeline for the supplied problem and controls.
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
        double[] history = Enumerable.Repeat(HyperHeuristicToolkit.Key(current.Objective, domain.Sense), parameters.MaximumHistoryLength).ToArray();
        int activeHistoryLength = parameters.MinimumHistoryLength;
        double[] scores = new double[count];
        int[] lastUsed = Enumerable.Repeat(-1, count).ToArray();

        for (int iteration = 0; iteration < parameters.MaximumIterations; iteration++)
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            int selected = HyperHeuristicToolkit.RandomHeuristic(domain, random);

            HyperHeuristicCandidate candidate =
                HyperHeuristicToolkit.CloneAndApply(
                    domain, current, selected, random, ref evaluations);

            double reward = HyperHeuristicToolkit.Improvement(current.Objective, candidate.Objective, domain.Sense);
            int slot = iteration % activeHistoryLength;
            double candidateKey = HyperHeuristicToolkit.Key(candidate.Objective, domain.Sense);
            double currentKey = HyperHeuristicToolkit.Key(current.Objective, domain.Sense);
            if (LateAcceptance(candidateKey, currentKey, history[slot])) current = candidate;
            history[slot] = HyperHeuristicToolkit.Key(current.Objective, domain.Sense);
            activeHistoryLength = AdaptHistoryLength(activeHistoryLength, reward, parameters.MinimumHistoryLength, parameters.MaximumHistoryLength);

            if (HyperHeuristicToolkit.Better(
                    current.Objective,
                    best.Objective,
                    domain.Sense))
                best =
                    new HyperHeuristicCandidate(
                        current.Solution.Clone(),
                        current.Objective);

            trace.Add(domain.Heuristics[selected].Id);
        } // Finish the current indexed update before advancing iteration.

        return HyperHeuristicToolkit.Result(
            best, trace, evaluations, parameters.MaximumIterations, seed);
    } // End the run after its result or stopping path has been resolved.

    private static bool LateAcceptance(double candidate, double current, double historical)
    {
        return candidate <= current || candidate <= historical;
    }
    private static int AdaptHistoryLength(int current, double reward, int minimum, int maximum)
    {
        if (reward > 0.0) return Math.Max(minimum, current - 1);
        return Math.Min(maximum, current + 1);
    }
} // End the scope of the members that make up FuzzyAdaptiveLateAcceptanceHyperHeuristicOptimizer.
