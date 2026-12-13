using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Matheuristics;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.GeneralFeasibilityPump;

/// <summary>Implements General-MIP Feasibility Pump for the platform.</summary>
/// <remarks>Catalog applicability: Mixed binary/general-integer feasibility search with exact or relaxation repair callbacks.</remarks>
public sealed class GeneralMipFeasibilityPumpOptimizer :
    IExactRepairMatheuristicOptimizer<GeneralMipFeasibilityPumpParameters>
{
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        {
            Id = MetaheuristicAlgorithmIds.GeneralMipFeasibilityPump,
            Name = "General-MIP Feasibility Pump",
            Acronym = "GFP",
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
                    GeneralMipFeasibilityPumpOptimizerReferences.Primary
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
        GeneralMipFeasibilityPumpParameters parameters, // Algorithm-specific settings for this run.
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
        List<string> trace = new(parameters.MaximumIterations + 1);

        MatheuristicSolveResult relaxationResult =
            ExactRepairToolkit.SolveRelaxation(
                domain,
                new ExactRepairRequest(),
                cancellationToken,
                ref relaxationSolves);

        MatheuristicPoint? relaxation =
            relaxationResult.HasSolution
                ? relaxationResult.Point
                : null;

        double[]? lastTarget = null;
        int iteration = 0;

        while (relaxation is not null &&
               iteration < parameters.MaximumIterations)
        {
            MatheuristicPoint rounded =
                ExactRepairToolkit.RoundRelaxation(
                    domain,
                    relaxation);

            if (rounded.IsIntegerFeasible)
            {
                if (ExactRepairToolkit.Better(
                        rounded,
                        best,
                        domain.Sense))
                    best = rounded;

                trace.Add("general-feasibility-pump-feasible");
                iteration++;
                break;
            }

            double[] target =
                rounded.Values.ToArray();

            if (lastTarget is not null &&
                EqualTargets(lastTarget, target))
                PerturbTarget(
                    domain,
                    target,
                    parameters.PerturbationFraction,
                    random);

            relaxationResult =
                ExactRepairToolkit.SolveRelaxation(
                    domain,
                    new ExactRepairRequest
                    {
                        Mode = MatheuristicSolveMode.DistanceToTarget,
                        TargetValues = target,
                        NodeLimit = parameters.NodeLimit
                    },
                    cancellationToken,
                    ref relaxationSolves);

            trace.Add("general-feasibility-pump-projection");
            lastTarget = target;
            relaxation =
                relaxationResult.HasSolution
                    ? relaxationResult.Point
                    : null;
            iteration++;
        }

        if ((relaxation is null ||
             !ExactRepairToolkit.RoundRelaxation(
                 domain,
                 relaxation).IsIntegerFeasible) &&
            lastTarget is not null)
        {
            MatheuristicSolveResult exactResult =
                ExactRepairToolkit.SolveExact(
                    domain,
                    new ExactRepairRequest
                    {
                        Mode = MatheuristicSolveMode.DistanceToTarget,
                        TargetValues = lastTarget,
                        NodeLimit = parameters.NodeLimit
                    },
                    cancellationToken,
                    ref exactSolves);

            trace.Add("general-feasibility-pump-exact-finish");

            if (exactResult.HasSolution)
            {
                MatheuristicPoint candidate =
                    exactResult.Point ??
                    throw new InvalidOperationException(
                        "General Feasibility Pump exact finish returned no point.");

                if (ExactRepairToolkit.Better(candidate, best, domain.Sense))
                    best = candidate;
            }
        }

        return ExactRepairToolkit.Result(
            best,
            trace,
            exactSolves,
            relaxationSolves,
            iteration,
            seed);
    }

    private static void PerturbTarget(
        IExactRepairMatheuristicDomain domain,
        double[] target,
        double fraction,
        IRandomSource random)
    {
        int[] integerIndices =
            Enumerable.Range(0, domain.VariableKinds.Count)
                .Where(
                    index =>
                        domain.VariableKinds[index] !=
                        MatheuristicVariableKind.Continuous)
                .ToArray();

        if (integerIndices.Length == 0)
            return;

        int changes =
            Math.Max(
                1,
                (int)Math.Ceiling(
                    fraction *
                    integerIndices.Length));

        for (int change = 0; change < changes; change++)
        {
            int index =
                integerIndices[
                    random.NextInt32(
                        integerIndices.Length)];

            if (domain.VariableKinds[index] ==
                MatheuristicVariableKind.Binary)
                target[index] =
                    target[index] >= 0.5
                        ? 0.0
                        : 1.0;
            else
                target[index] +=
                    random.NextDouble() < 0.5
                        ? -1.0
                        : 1.0;
        }
    }

    private static bool EqualTargets(
        IReadOnlyList<double> left,
        IReadOnlyList<double> right) =>
        left.Count == right.Count &&
        !left.Where(
            (value, index) =>
                value != right[index]).Any();
}
