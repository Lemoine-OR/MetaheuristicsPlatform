using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Matheuristics;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.CMSA;

/// <summary>Implements Construct, Merge, Solve &amp; Adapt for the platform.</summary>
/// <remarks>Catalog applicability: Component-based combinatorial optimization where candidate solutions identify active binary components and a reduced instance can be solved exactly.</remarks>
public sealed class CmsaMatheuristicOptimizer :
    IExactRepairMatheuristicOptimizer<CmsaMatheuristicParameters>
{
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        {
            Id = MetaheuristicAlgorithmIds.CmsaMatheuristic,
            Name = "Construct, Merge, Solve & Adapt",
            Acronym = "CMSA",
            SolutionModel = MetaheuristicSolutionModel.SingleSolution,
            Families =
                MetaheuristicFamily.Other |
                MetaheuristicFamily.Hybrid,
            Mechanisms =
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
            References =
                new[]
                {
                    CmsaMatheuristicOptimizerReferences.Primary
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
        CmsaMatheuristicParameters parameters, // Algorithm-specific settings for this run.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    {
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
        Dictionary<int, int> ages = new();

        int iteration;
        for (iteration = 0; iteration < parameters.MaximumIterations; iteration++)
        {
            HashSet<int> components = new();

            foreach (int existing in ages.Keys)
                components.Add(existing);

            for (int construction = 0;
                 construction < parameters.ConstructionsPerIteration;
                 construction++)
            {
                MatheuristicPoint sample =
                    ExactRepairToolkit.Initialize(
                        domain,
                        random);

                foreach (int active in
                    ExactRepairToolkit.ActiveBinaryIndices(
                        domain,
                        sample))
                    components.Add(active);
            }

            MatheuristicSolveResult exactResult =
                ExactRepairToolkit.SolveExact(
                    domain,
                    new ExactRepairRequest
                    {
                        AllowedActiveIndices = components.ToArray(),
                        NodeLimit = parameters.NodeLimit
                    },
                    cancellationToken,
                    ref exactSolves);

            trace.Add("cmsa-solve");

            HashSet<int> used = new();

            if (exactResult.HasSolution)
            {
                MatheuristicPoint candidate =
                    exactResult.Point ??
                    throw new InvalidOperationException(
                        "CMSA exact solve returned no point.");

                foreach (int active in
                    ExactRepairToolkit.ActiveBinaryIndices(
                        domain,
                        candidate))
                    used.Add(active);

                if (ExactRepairToolkit.Better(candidate, best, domain.Sense))
                    best = candidate;
            }

            UpdateComponentAges(
                components,
                used,
                ages,
                parameters.MaximumAge);
        }

        return ExactRepairToolkit.Result(
            best,
            trace,
            exactSolves,
            relaxationSolves,
            iteration,
            seed);
    }

    private static void UpdateComponentAges(
        IEnumerable<int> components,
        IReadOnlySet<int> used,
        Dictionary<int, int> ages,
        int maximumAge)
    {
        foreach (int component in components)
        { // Handle the current component from the input sequence.
            if (used.Contains(component))
                ages[component] = 0;
            else
                ages[component] =
                    ages.TryGetValue(
                        component,
                        out int age)
                        ? age + 1
                        : 1;
        } // Finish the current component before advancing the sequence.

        int[] expired =
            ages.Where(
                    pair =>
                        pair.Value > maximumAge)
                .Select(
                    pair =>
                        pair.Key)
                .ToArray();

        foreach (int component in expired)
            ages.Remove(component);
    }
}
