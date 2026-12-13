using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.HyperHeuristics;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.HyperHeuristics.ReinforcementLearningGreatDelugeHyperHeuristic;

/// <summary>Implements Reinforcement Learning Great-Deluge Hyper-Heuristic for the platform.</summary>
/// <remarks>Catalog applicability: Reusable cross-domain heuristic selection and adaptive operator control</remarks>
public sealed class ReinforcementLearningGreatDelugeHyperHeuristicOptimizer :
    IHyperHeuristicOptimizer<ReinforcementLearningGreatDelugeHyperHeuristicParameters>
{ // Keep the implementation and owned state for ReinforcementLearningGreatDelugeHyperHeuristicOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        {
            Id = MetaheuristicAlgorithmIds.ReinforcementLearningGreatDelugeHyperHeuristic,
            Name = "Reinforcement Learning Great-Deluge Hyper-Heuristic",
            Acronym = "RL-GD-HH",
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
                    ReinforcementLearningGreatDelugeHyperHeuristicOptimizerReferences.Primary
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
        ReinforcementLearningGreatDelugeHyperHeuristicParameters parameters, // Algorithm-specific settings for this run.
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
        double[] utility = new double[count];
        double waterLevel = HyperHeuristicToolkit.Key(current.Objective, domain.Sense);
        double rain = parameters.RainSpeed * Math.Max(1.0, Math.Abs(waterLevel));

        for (int iteration = 0; iteration < parameters.MaximumIterations; iteration++)
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            int selected = SelectReinforcementHeuristic(utility, parameters.Exploration, random);

            HyperHeuristicCandidate candidate =
                HyperHeuristicToolkit.CloneAndApply(
                    domain, current, selected, random, ref evaluations);

            double signed = HyperHeuristicToolkit.SignedImprovement(current.Objective, candidate.Objective, domain.Sense);
            utility[selected] = (1.0 - parameters.LearningRate) * utility[selected] + parameters.LearningRate * signed;
            double candidateKey = HyperHeuristicToolkit.Key(candidate.Objective, domain.Sense);
            double currentKey = HyperHeuristicToolkit.Key(current.Objective, domain.Sense);
            if (GreatDelugeAccept(candidateKey, currentKey, waterLevel)) current = candidate;
            waterLevel -= rain;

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

    private static int SelectReinforcementHeuristic(IReadOnlyList<double> utility, double exploration, IRandomSource random)
    {
        if (random.NextDouble() < Math.Min(1.0, exploration)) return random.NextInt32(utility.Count);
        return HyperHeuristicToolkit.BestScoreIndex(utility, random);
    }

    private static bool GreatDelugeAccept(double candidate, double current, double level)
    {
        return candidate <= current || candidate <= level;
    }
} // End the scope of the members that make up ReinforcementLearningGreatDelugeHyperHeuristicOptimizer.
