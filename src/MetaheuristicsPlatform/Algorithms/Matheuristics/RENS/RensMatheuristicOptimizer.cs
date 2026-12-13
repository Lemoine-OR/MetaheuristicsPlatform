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
{ // Keep the implementation and owned state for RensMatheuristicOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.RensMatheuristic,
            Name = "Relaxation Enforced Neighborhood Search",
            Acronym = "RENS",
            SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
            Families = // Group the implementation under the scientific families listed below.
                MetaheuristicFamily.Other |
                MetaheuristicFamily.Hybrid, // Include hybrid search in the descriptor's family classification.
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.Hybrid |
                MetaheuristicMechanism.Adaptive | // Advertise the algorithm's adaptive update mechanism.
                MetaheuristicMechanism.Decomposition,
            SearchSpaces = // Declare the search-space representations supported by this catalog descriptor.
                SearchSpaceKind.Continuous | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Binary | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Integer | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Combinatorial | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Mixed, // Include mixed variable representations in the supported-space mask.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
                new[] // Build the sequence from the typed elements supplied below.
                { // List the values in the order expected by the receiving operation.
                    RensMatheuristicOptimizerReferences.Primary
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
        RensMatheuristicParameters parameters, // Algorithm-specific settings for this run.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(domain); // Require a domain before obtaining its objective, operators, or representation.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        parameters.Validate(); // Reject inconsistent search settings before using them.
        ExactRepairToolkit.ValidateDomain(domain);

        IRandomSource random = // Resolve the random source used by the operations that follow.
            ExactRepairToolkit.CreateRandom(options, out ulong seed); // Compute the caller's random stream using the operation and inputs below.

        MatheuristicPoint best = // Compute the best solution retained so far once for the operations that follow.
            ExactRepairToolkit.Initialize(domain, random); // Compute the best solution retained so far using the operation and inputs below.

        int exactSolves = 0;
        int relaxationSolves = 0;
        List<string> trace = new(1);

        MatheuristicSolveResult relaxationResult =
            ExactRepairToolkit.SolveRelaxation(
                domain,
                new ExactRepairRequest(),
                cancellationToken, // Pass the caller's cancellation signal to SolveRelaxation.
                ref relaxationSolves);

        if (relaxationResult.HasSolution)
        {
            MatheuristicPoint relaxation =
                relaxationResult.Point ??
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "RENS relaxation returned no point.");

            ExactRepairRequest request =
                BuildRensBounds(
                    domain,
                    relaxation,
                    parameters.IntegralityTolerance, // Use the configured integrality tolerance for this operation.
                    parameters.NodeLimit); // Use the configured node limit for this operation.

            MatheuristicSolveResult exactResult =
                ExactRepairToolkit.SolveExact(
                    domain,
                    request,
                    cancellationToken, // Pass the caller's cancellation signal to SolveExact.
                    ref exactSolves);

            trace.Add("rens-optimal-rounding");

            if (exactResult.HasSolution)
            {
                MatheuristicPoint candidate =
                    exactResult.Point ??
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "RENS exact rounding returned no point.");

                if (ExactRepairToolkit.Better(candidate, best, domain.Sense))
                    best = candidate; // Update the best solution retained so far for the current search step.
            }
        }

        return ExactRepairToolkit.Result(
            best, // Pass the best solution retained so far to Result.
            trace,
            exactSolves,
            relaxationSolves,
            1,
            seed); // Pass the seed controlling the stochastic sequence to Result.
    } // End the run after its result or stopping path has been resolved.

    private static ExactRepairRequest BuildRensBounds(
        IExactRepairMatheuristicDomain domain,
        MatheuristicPoint relaxation,
        double tolerance,
        int nodeLimit)
    { // Prepare the local state needed to produce the result of BuildRensBounds.
        Dictionary<int, double> fixings = new();
        Dictionary<int, MatheuristicVariableBound> bounds = new();

        for (int index = 0; index < domain.VariableKinds.Count; index++)
        { // Process the current item selected by the index index.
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
                bounds[index] = // Write the indexed entry from the applicable variable bounds into its indexed slot.
                    new MatheuristicVariableBound(
                        Math.Floor(value),
                        Math.Ceiling(value));
        } // Finish the current indexed update before advancing index.

        return new ExactRepairRequest // Package this path's result using ExactRepairRequest.
        { // Supply the configuration values before the constructed object is used.
            FixedValues = fixings,
            Bounds = bounds,
            NodeLimit = nodeLimit
        };
    } // End BuildRensBounds after resolving its result or failure path.
} // End the scope of the members that make up RensMatheuristicOptimizer.
