using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Matheuristics;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.MipAdaptiveLns;

/// <summary>Implements MIP-based Adaptive Large Neighborhood Search for the platform.</summary>
/// <remarks>Catalog applicability: Combinatorial/MIP problems where exact reoptimization is an effective repair mechanism for large destroyed neighborhoods.</remarks>
public sealed class MipAdaptiveLargeNeighborhoodSearchOptimizer :
    IExactRepairMatheuristicOptimizer<MipAdaptiveLargeNeighborhoodSearchParameters>
{ // Keep the implementation and owned state for MipAdaptiveLargeNeighborhoodSearchOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        {
            Id = MetaheuristicAlgorithmIds.MipAdaptiveLargeNeighborhoodSearch,
            Name = "MIP-based Adaptive Large Neighborhood Search",
            Acronym = "MIP-ALNS",
            SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
            Families =
                MetaheuristicFamily.Other |
                MetaheuristicFamily.Hybrid,
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.Hybrid |
                MetaheuristicMechanism.Adaptive |
                MetaheuristicMechanism.Decomposition,
            SearchSpaces =
                SearchSpaceKind.Continuous |
                SearchSpaceKind.Binary |
                SearchSpaceKind.Integer |
                SearchSpaceKind.Combinatorial |
                SearchSpaceKind.Mixed,
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
                new[]
                {
                    MipAdaptiveLargeNeighborhoodSearchOptimizerReferences.Primary
                }
        };

    /// <summary>Runs the optimizer for the supplied problem or domain.</summary>
    /// <param name="domain">Domain that supplies problem data and the exact repair backend.</param>
    /// <param name="parameters">Algorithm-specific settings for this run.</param>
    /// <param name="options">Optional common run settings, including the seed where applicable.</param>
    /// <param name="cancellationToken">Token used to observe cancellation during the run.</param>
    /// <returns>The result, including the outcome recorded by the implementation.</returns>
    public MatheuristicOptimizationResult Optimize( // Runs the optimizer for the supplied problem or domain.
        IExactRepairMatheuristicDomain domain, // Domain that supplies problem data and the exact repair backend.
        MipAdaptiveLargeNeighborhoodSearchParameters parameters, // Algorithm-specific settings for this run.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(domain);
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        parameters.Validate(); // Reject inconsistent search settings before using them.
        ExactRepairToolkit.ValidateDomain(domain);

        IRandomSource random =
            ExactRepairToolkit.CreateRandom(options, out ulong seed);

        MatheuristicPoint best =
            ExactRepairToolkit.Initialize(domain, random);

        int exactSolves = 0;
        int relaxationSolves = 0;
        List<string> trace = new(parameters.MaximumIterations);
        double destroyFraction = parameters.DestroyFraction;

        int iteration;
        for (iteration = 0; iteration < parameters.MaximumIterations; iteration++)
        {
            HashSet<int> destroy =
                SelectDestroySet(
                    domain.VariableKinds.Count,
                    destroyFraction,
                    random);

            Dictionary<int, double> fixings = new();

            for (int index = 0; index < domain.VariableKinds.Count; index++)
                if (!destroy.Contains(index))
                    fixings[index] = best.Values[index];

            MatheuristicSolveResult exactResult =
                ExactRepairToolkit.SolveExact(
                    domain,
                    new ExactRepairRequest
                    {
                        FixedValues = fixings,
                        NodeLimit = parameters.NodeLimit
                    },
                    cancellationToken,
                    ref exactSolves);

            trace.Add("mip-alns-exact-repair");

            if (exactResult.HasSolution)
            {
                MatheuristicPoint candidate =
                    exactResult.Point ??
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "MIP-ALNS exact repair returned no point.");

                if (ExactRepairToolkit.Better(candidate, best, domain.Sense))
                {
                    best = candidate;
                    destroyFraction =
                        Math.Max(
                            0.1,
                            destroyFraction * 0.9);
                    continue;
                }
            }

            destroyFraction =
                Math.Min(
                    1.0,
                    destroyFraction * 1.1);
        }

        return ExactRepairToolkit.Result(
            best,
            trace,
            exactSolves,
            relaxationSolves,
            iteration,
            seed);
    } // End the run after its result or stopping path has been resolved.

    private static HashSet<int> SelectDestroySet(
        int variableCount,
        double fraction,
        IRandomSource random)
    {
        int target =
            Math.Max(
                1,
                (int)Math.Ceiling(
                    fraction *
                    variableCount));

        HashSet<int> selected = new();

        while (selected.Count < target)
            selected.Add(
                random.NextInt32(
                    variableCount));

        return selected;
    }
} // End the scope of the members that make up MipAdaptiveLargeNeighborhoodSearchOptimizer.
