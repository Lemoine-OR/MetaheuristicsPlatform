using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Matheuristics;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.RENS;

/// <summary>Implements Relaxation Enforced Neighborhood Search for the platform.</summary>
/// <remarks>Catalog applicability: MIP/MINLP-style domains exposing a relaxation and exact restricted solve.</remarks>
public sealed class RensMatheuristicOptimizer :
    IExactRepairMatheuristicOptimizer<RensMatheuristicParameters>
{
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        {
            Id = MetaheuristicAlgorithmIds.RensMatheuristic,
            Name = "Relaxation Enforced Neighborhood Search",
            Acronym = "RENS",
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
                    RensMatheuristicOptimizerReferences.Primary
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
        RensMatheuristicParameters parameters, // Algorithm-specific settings for this run.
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
        List<string> trace = new(1);

        MatheuristicSolveResult relaxationResult =
            ExactRepairToolkit.SolveRelaxation(
                domain,
                new ExactRepairRequest(),
                cancellationToken,
                ref relaxationSolves);

        if (relaxationResult.HasSolution)
        {
            MatheuristicPoint relaxation =
                relaxationResult.Point ??
                throw new InvalidOperationException(
                    "RENS relaxation returned no point.");

            ExactRepairRequest request =
                BuildRensBounds(
                    domain,
                    relaxation,
                    parameters.IntegralityTolerance,
                    parameters.NodeLimit);

            MatheuristicSolveResult exactResult =
                ExactRepairToolkit.SolveExact(
                    domain,
                    request,
                    cancellationToken,
                    ref exactSolves);

            trace.Add("rens-optimal-rounding");

            if (exactResult.HasSolution)
            {
                MatheuristicPoint candidate =
                    exactResult.Point ??
                    throw new InvalidOperationException(
                        "RENS exact rounding returned no point.");

                if (ExactRepairToolkit.Better(candidate, best, domain.Sense))
                    best = candidate;
            }
        }

        return ExactRepairToolkit.Result(
            best,
            trace,
            exactSolves,
            relaxationSolves,
            1,
            seed);
    }

    private static ExactRepairRequest BuildRensBounds(
        IExactRepairMatheuristicDomain domain,
        MatheuristicPoint relaxation,
        double tolerance,
        int nodeLimit)
    {
        Dictionary<int, double> fixings = new();
        Dictionary<int, MatheuristicVariableBound> bounds = new();

        for (int index = 0; index < domain.VariableKinds.Count; index++)
        {
            if (domain.VariableKinds[index] ==
                    MatheuristicVariableKind.Continuous)
                continue;

            double value =
                relaxation.Values[index];

            double rounded =
                Math.Round(
                    value,
                    MidpointRounding.AwayFromZero);

            if (Math.Abs(value - rounded) <= tolerance)
                fixings[index] = rounded;
            else
                bounds[index] =
                    new MatheuristicVariableBound(
                        Math.Floor(value),
                        Math.Ceiling(value));
        }

        return new ExactRepairRequest
        {
            FixedValues = fixings,
            Bounds = bounds,
            NodeLimit = nodeLimit
        };
    }
}
