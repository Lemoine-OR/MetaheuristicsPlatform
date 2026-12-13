using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Matheuristics;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.DINS;

/// <summary>Implements Distance Induced Neighborhood Search for the platform.</summary>
/// <remarks>Catalog applicability: Generic MIP incumbent improvement using a relaxation-guided distance neighborhood.</remarks>
public sealed class DinsMatheuristicOptimizer :
    IExactRepairMatheuristicOptimizer<DinsMatheuristicParameters>
{ // Keep the implementation and owned state for DinsMatheuristicOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.DinsMatheuristic,
            Name = "Distance Induced Neighborhood Search",
            Acronym = "DINS",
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
                    DinsMatheuristicOptimizerReferences.Primary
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
        DinsMatheuristicParameters parameters, // Algorithm-specific settings for this run.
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
        List<string> trace = new(parameters.MaximumIterations);

        int iteration;
        for (iteration = 0; iteration < parameters.MaximumIterations; iteration++)
        {
            MatheuristicSolveResult relaxationResult =
                ExactRepairToolkit.SolveRelaxation(
                    domain,
                    new ExactRepairRequest(),
                    cancellationToken,
                    ref relaxationSolves);

            if (!relaxationResult.HasSolution)
                break;

            MatheuristicPoint relaxation =
                relaxationResult.Point ??
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "DINS relaxation returned no point.");

            ExactRepairRequest request =
                BuildDistanceInducedRequest(
                    domain,
                    best,
                    relaxation,
                    parameters.AgreementTolerance,
                    parameters.NodeLimit);

            MatheuristicSolveResult exactResult =
                ExactRepairToolkit.SolveExact(
                    domain,
                    request,
                    cancellationToken,
                    ref exactSolves);

            trace.Add("dins");

            if (!exactResult.HasSolution)
                break;

            MatheuristicPoint candidate =
                exactResult.Point ??
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "DINS exact solve returned no point.");

            if (!ExactRepairToolkit.Better(candidate, best, domain.Sense))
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
    } // End the run after its result or stopping path has been resolved.

    private static ExactRepairRequest BuildDistanceInducedRequest(
        IExactRepairMatheuristicDomain domain,
        MatheuristicPoint incumbent,
        MatheuristicPoint relaxation,
        double tolerance,
        int nodeLimit)
    {
        Dictionary<int, double> fixings = new();

        for (int index = 0; index < domain.VariableKinds.Count; index++)
        { // Process the current item selected by the index index.
            if (domain.VariableKinds[index] ==
                    MatheuristicVariableKind.Continuous)
                continue;

            if (Math.Abs(
                    incumbent.Values[index] -
                    relaxation.Values[index]) <= tolerance)
                fixings[index] =
                    incumbent.Values[index];
        } // Finish the current indexed update before advancing index.

        return new ExactRepairRequest
        { // Supply the configuration values before the constructed object is used.
            FixedValues = fixings,
            ReferenceValues = relaxation.Values,
            DistanceLimit =
                ExactRepairToolkit.AbsoluteDistance(
                    incumbent.Values,
                    relaxation.Values),
            NodeLimit = nodeLimit
        };
    }
} // End the scope of the members that make up DinsMatheuristicOptimizer.
