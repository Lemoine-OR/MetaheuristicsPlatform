using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Matheuristics;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.FeasibilityPump;

/// <summary>Implements Feasibility Pump for the platform.</summary>
/// <remarks>Catalog applicability: Generic MIP feasibility search when the domain can solve relaxation projections and test integer feasibility.</remarks>
public sealed class FeasibilityPumpMatheuristicOptimizer :
    IExactRepairMatheuristicOptimizer<FeasibilityPumpMatheuristicParameters>
{ // Keep the implementation and owned state for FeasibilityPumpMatheuristicOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.FeasibilityPumpMatheuristic,
            Name = "Feasibility Pump",
            Acronym = "FP",
            SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
            Families = // Group the implementation under the scientific families listed below.
                MetaheuristicFamily.Other |
                MetaheuristicFamily.Hybrid,
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.Hybrid |
                MetaheuristicMechanism.Adaptive |
                MetaheuristicMechanism.Decomposition,
            SearchSpaces = // Declare the search-space representations supported by this catalog descriptor.
                SearchSpaceKind.Continuous | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Binary | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Integer | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Combinatorial | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Mixed,
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
                new[]
                { // List the values in the order expected by the receiving operation.
                    FeasibilityPumpMatheuristicOptimizerReferences.Primary
                } // Keep the array entries together as one ordered input.
        };

    /// <summary>Runs the optimizer for the supplied problem or domain.</summary>
    /// <param name="domain">Domain that supplies problem data and the exact repair backend.</param>
    /// <param name="parameters">Algorithm-specific settings for this run.</param>
    /// <param name="options">Optional common run settings, including the seed where applicable.</param>
    /// <param name="cancellationToken">Token used to observe cancellation during the run.</param>
    /// <returns>The result, including the outcome recorded by the implementation.</returns>
    public MatheuristicOptimizationResult Optimize( // Runs the optimizer for the supplied problem or domain.
        IExactRepairMatheuristicDomain domain, // Domain that supplies problem data and the exact repair backend.
        FeasibilityPumpMatheuristicParameters parameters, // Algorithm-specific settings for this run.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(domain);
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        parameters.Validate(); // Reject inconsistent search settings before using them.
        ExactRepairToolkit.ValidateDomain(domain);

        IRandomSource random = // Resolve the random source used by the operations that follow.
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

        if (!relaxationResult.HasSolution)
            return ExactRepairToolkit.Result(
                best, trace, exactSolves, relaxationSolves, 0, seed);

        MatheuristicPoint relaxation =
            relaxationResult.Point ??
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Feasibility Pump relaxation returned no point.");

        double[]? previousTarget = null;

        int iteration;
        for (iteration = 0; iteration < parameters.MaximumIterations; iteration++)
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

                trace.Add("feasibility-pump-feasible");
                iteration++;
                break;
            }

            double[] target =
                rounded.Values.ToArray();

            if (previousTarget is not null &&
                SameVector(previousTarget, target))
                PerturbBinaryTarget(
                    domain,
                    target,
                    random);

            ExactRepairRequest request =
                PumpStep(
                    target,
                    parameters.NodeLimit);

            relaxationResult =
                ExactRepairToolkit.SolveRelaxation(
                    domain,
                    request,
                    cancellationToken,
                    ref relaxationSolves);

            trace.Add("feasibility-pump-projection");

            if (!relaxationResult.HasSolution)
                break;

            relaxation =
                relaxationResult.Point ??
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Feasibility Pump projection returned no point.");

            previousTarget = target;
        }

        return ExactRepairToolkit.Result(
            best,
            trace,
            exactSolves,
            relaxationSolves,
            iteration,
            seed);
    } // End the run after its result or stopping path has been resolved.

    private static ExactRepairRequest PumpStep(
        IReadOnlyList<double> target,
        int nodeLimit) =>
        new()
        { // Supply the configuration values before the constructed object is used.
            Mode = MatheuristicSolveMode.DistanceToTarget,
            TargetValues = target,
            NodeLimit = nodeLimit
        };

    private static bool SameVector(
        IReadOnlyList<double> left,
        IReadOnlyList<double> right)
    {
        if (left.Count != right.Count)
            return false;

        for (int index = 0; index < left.Count; index++)
            if (left[index] != right[index])
                return false;

        return true;
    }

    private static void PerturbBinaryTarget(
        IExactRepairMatheuristicDomain domain,
        double[] target,
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    {
        int[] binary =
            ExactRepairToolkit.BinaryIndices(domain);

        if (binary.Length == 0)
            return;

        int index =
            binary[random.NextInt32(binary.Length)];

        target[index] =
            target[index] >= 0.5
                ? 0.0
                : 1.0;
    }
} // End the scope of the members that make up FeasibilityPumpMatheuristicOptimizer.
