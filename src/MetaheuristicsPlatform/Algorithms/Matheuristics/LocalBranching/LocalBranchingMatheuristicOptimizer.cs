using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Matheuristics;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.LocalBranching;

/// <summary>Implements Local Branching for the platform.</summary>
/// <remarks>Catalog applicability: Generic binary or mixed-integer improvement when an incumbent and exact restricted solve are available.</remarks>
public sealed class LocalBranchingMatheuristicOptimizer :
    IExactRepairMatheuristicOptimizer<LocalBranchingMatheuristicParameters>
{ // Keep the implementation and owned state for LocalBranchingMatheuristicOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        {
            Id = MetaheuristicAlgorithmIds.LocalBranchingMatheuristic,
            Name = "Local Branching",
            Acronym = "LB",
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
                    LocalBranchingMatheuristicOptimizerReferences.Primary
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
        LocalBranchingMatheuristicParameters parameters, // Algorithm-specific settings for this run.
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
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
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
    } // End the run after its result or stopping path has been resolved.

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
} // End the scope of the members that make up LocalBranchingMatheuristicOptimizer.
