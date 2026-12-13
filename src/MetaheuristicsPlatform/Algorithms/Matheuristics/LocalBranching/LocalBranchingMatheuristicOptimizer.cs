using MetaheuristicsPlatform.Catalog;
using MetaheuristicsPlatform.Classification;
using MetaheuristicsPlatform.Core;
using MetaheuristicsPlatform.Matheuristics;
using MetaheuristicsPlatform.Random;

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.LocalBranching;

/// <summary>Implements Local Branching for the platform.</summary>
/// <remarks>Catalog applicability: Generic binary or mixed-integer improvement when an incumbent and exact restricted solve are available.</remarks>
public sealed class LocalBranchingMatheuristicOptimizer :
    IExactRepairMatheuristicOptimizer<LocalBranchingMatheuristicParameters>
{
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        {
            Id = MetaheuristicAlgorithmIds.LocalBranchingMatheuristic,
            Name = "Local Branching",
            Acronym = "LB",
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
            IsStochastic = true,
            References =
                new[]
                {
                    LocalBranchingMatheuristicOptimizerReferences.Primary
                }
        };

    /// <summary>Runs the optimizer for the supplied problem or domain.</summary>
    /// <param name="domain">Domain that supplies problem data and the exact repair backend.</param>
    /// <param name="parameters">Algorithm-specific settings for this run.</param>
    /// <param name="options">Optional common run settings, including the seed where applicable.</param>
    /// <param name="cancellationToken">Token used to observe cancellation during the run.</param>
    /// <returns>The result, including the outcome recorded by the implementation.</returns>
    public MatheuristicOptimizationResult Optimize(
        IExactRepairMatheuristicDomain domain,
        LocalBranchingMatheuristicParameters parameters,
        OptimizationOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(domain);
        ArgumentNullException.ThrowIfNull(parameters);
        parameters.Validate();
        ExactRepairToolkit.ValidateDomain(domain);

        IRandomSource random =
            ExactRepairToolkit.CreateRandom(options, out ulong seed);

        MatheuristicPoint best =
            ExactRepairToolkit.Initialize(domain, random);

        int exactSolves = 0;
        int relaxationSolves = 0;
        List<string> trace = new(parameters.MaximumIterations);

        int iteration;
        for (iteration = 0; iteration < parameters.MaximumIterations; iteration++)
        {
            ExactRepairRequest request =
                BuildLocalBranchingRequest(
                    best,
                    parameters.HammingRadius,
                    parameters.NodeLimit);

            MatheuristicSolveResult result =
                ExactRepairToolkit.SolveExact(
                    domain,
                    request,
                    cancellationToken,
                    ref exactSolves);

            trace.Add("local-branching");

            if (!result.HasSolution)
                break;

            MatheuristicPoint candidate =
                result.Point ??
                throw new InvalidOperationException(
                    "Local Branching exact solve returned no point.");

            if (!ExactRepairToolkit.Better(
                    candidate,
                    best,
                    domain.Sense))
                break;

            best = candidate;
        }

        return ExactRepairToolkit.Result(
            best,
            trace,
            exactSolves,
            relaxationSolves,
            iteration,
            seed);
    }

    private static ExactRepairRequest BuildLocalBranchingRequest(
        MatheuristicPoint incumbent,
        int hammingRadius,
        int nodeLimit) =>
        new()
        {
            Mode = MatheuristicSolveMode.OriginalObjective,
            ReferenceValues = incumbent.Values,
            HammingRadius = hammingRadius,
            NodeLimit = nodeLimit
        };
}
