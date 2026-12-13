using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Matheuristics; // Bring the MetaheuristicsPlatform.Matheuristics contracts into scope for this file.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.RENS; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Matheuristics.RENS namespace.

/// <summary>Implements Relaxation Enforced Neighborhood Search for the platform.</summary>
/// <remarks>Catalog applicability: MIP/MINLP-style domains exposing a relaxation and exact restricted solve.</remarks>
public sealed class RensMatheuristicOptimizer : // Keep the state and operations for RensMatheuristicOptimizer together.
    IExactRepairMatheuristicOptimizer<RensMatheuristicParameters> // Provide the IExactRepairMatheuristicOptimizer<RensMatheuristicParameters> contract through this implementation.
{ // Keep the implementation and owned state for RensMatheuristicOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.RensMatheuristic, // Set the id for later work on this path.
            Name = "Relaxation Enforced Neighborhood Search", // Set the constructed object's name before using it.
            Acronym = "RENS", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
            Families = // Group the implementation under the scientific families listed below.
                MetaheuristicFamily.Other | // Compute the next families from the following expression.
                MetaheuristicFamily.Hybrid, // Include hybrid search in the descriptor's family classification.
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.Hybrid | // Compute the next mechanisms from the following expression.
                MetaheuristicMechanism.Adaptive | // Advertise the algorithm's adaptive update mechanism.
                MetaheuristicMechanism.Decomposition, // Include this flag alongside the other capabilities described by the mask.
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
                    RensMatheuristicOptimizerReferences.Primary // Set entry 0 in the ordered data supplied by this initializer.
                } // Keep the array entries together as one ordered input.
        }; // Complete the initialized value before exposing it to subsequent work.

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
        ExactRepairToolkit.ValidateDomain(domain); // Check the domain before requesting any exact repair operations.

        IRandomSource random = // Resolve the random source used by the operations that follow.
            ExactRepairToolkit.CreateRandom(options, out ulong seed); // Compute the caller's random stream using the operation and inputs below.

        MatheuristicPoint best = // Compute the best solution retained so far once for the operations that follow.
            ExactRepairToolkit.Initialize(domain, random); // Compute the best solution retained so far using the operation and inputs below.

        int exactSolves = 0; // Keep the exact solves local to the operation that uses it below.
        int relaxationSolves = 0; // Keep the relaxation solves local to the operation that uses it below.
        List<string> trace = new(1); // Keep the trace local to the operation that uses it below.

        MatheuristicSolveResult relaxationResult = // Keep the relaxation result local to the operation that uses it below.
            ExactRepairToolkit.SolveRelaxation( // Compute relaxation result from the inputs supplied in the following call.
                domain, // Supply domain as input 1 to SolveRelaxation.
                new ExactRepairRequest(), // Construct the value consumed as input 2 to SolveRelaxation.
                cancellationToken, // Pass the caller's cancellation signal to SolveRelaxation.
                ref relaxationSolves); // Allow SolveRelaxation to update relaxationSolves in the caller's storage.

        if (relaxationResult.HasSolution) // Use the completed condition to select whether this branch may proceed.
        { // Keep the work that depends on this condition within the guarded path.
            MatheuristicPoint relaxation = // Keep the relaxation local to the operation that uses it below.
                relaxationResult.Point ?? // Provide the initial value for the relaxation.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "RENS relaxation returned no point."); // Supply this fixed value at argument 1 of InvalidOperationException.

            ExactRepairRequest request = // Keep the request local to the operation that uses it below.
                BuildRensBounds( // Compute request from the inputs supplied in the following call.
                    domain, // Supply domain as input 1 to BuildRensBounds.
                    relaxation, // Supply relaxation as input 2 to BuildRensBounds.
                    parameters.IntegralityTolerance, // Use the configured integrality tolerance for this operation.
                    parameters.NodeLimit); // Use the configured node limit for this operation.

            MatheuristicSolveResult exactResult = // Keep the exact result local to the operation that uses it below.
                ExactRepairToolkit.SolveExact( // Compute exact result from the inputs supplied in the following call.
                    domain, // Supply domain as input 1 to SolveExact.
                    request, // Supply request as input 2 to SolveExact.
                    cancellationToken, // Pass the caller's cancellation signal to SolveExact.
                    ref exactSolves); // Allow SolveExact to update exactSolves in the caller's storage.

            trace.Add("rens-optimal-rounding"); // Retain the supplied entry in the destination collection.

            if (exactResult.HasSolution) // Use the completed condition to select whether this branch may proceed.
            { // Keep the work that depends on this condition within the guarded path.
                MatheuristicPoint candidate = // Keep the candidate local to the operation that uses it below.
                    exactResult.Point ?? // Provide the initial value for the candidate.
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "RENS exact rounding returned no point."); // Supply this fixed value at argument 1 of InvalidOperationException.

                if (ExactRepairToolkit.Better(candidate, best, domain.Sense)) // Use the predicate's outcome to decide whether to enter the guarded work.
                    best = candidate; // Update the best solution retained so far for the current search step.
            } // Rejoin the enclosing operation after handling this condition.
        } // Rejoin the enclosing operation after handling this condition.

        return ExactRepairToolkit.Result( // Return the result of the operation configured by the following arguments.
            best, // Pass the best solution retained so far to Result.
            trace, // Supply trace as input 2 to Result.
            exactSolves, // Supply exactSolves as input 3 to Result.
            relaxationSolves, // Supply relaxationSolves as input 4 to Result.
            1, // Use this fixed numeric input at argument 5 of Result.
            seed); // Pass the seed controlling the stochastic sequence to Result.
    } // End the run after its result or stopping path has been resolved.

    private static ExactRepairRequest BuildRensBounds( // Expose the result of build rens bounds through the ExactRepairRequest contract.
        IExactRepairMatheuristicDomain domain, // Receive the domain through the IExactRepairMatheuristicDomain contract.
        MatheuristicPoint relaxation, // Receive the relaxation through the MatheuristicPoint contract.
        double tolerance, // Receive the tolerance through the double contract.
        int nodeLimit) // Use the caller's node limit to scope this operation.
    { // Prepare the local state needed to produce the result of BuildRensBounds.
        Dictionary<int, double> fixings = new(); // Keep the fixings local to the operation that uses it below.
        Dictionary<int, MatheuristicVariableBound> bounds = new(); // Keep the bounds local to the operation that uses it below.

        for (int index = 0; index < domain.VariableKinds.Count; index++) // Process the indexed range using index to select the current entry.
        { // Process the current item selected by the index index.
            if (domain.VariableKinds[index] == // Apply the case that requires these values to match.
                    MatheuristicVariableKind.Continuous) // Compare the preceding value against this reference.
                continue; // Leave this entry out of the remaining work for the current pass.

            double value = // Keep the value local to the operation that uses it below.
                relaxation.Values[index]; // Provide the initial value for the value.

            double rounded = // Keep the rounded local to the operation that uses it below.
                Math.Round( // Compute rounded from the inputs supplied in the following call.
                    value, // Supply value as input 1 to Round.
                    MidpointRounding.AwayFromZero); // Use MidpointRounding's away from zero as an input to Round.

            if (Math.Abs(value - rounded) <= tolerance) // Enter this case when the value reaches the lower side of the comparison boundary.
                fixings[index] = rounded; // Store this step's value in the selected entry of fixings.
            else // Select the alternative path when the preceding guard does not hold.
                bounds[index] = // Write the indexed entry from the applicable variable bounds into its indexed slot.
                    new MatheuristicVariableBound( // Construct the MatheuristicVariableBound value consumed at this point.
                        Math.Floor(value), // Use the value computed by Floor as an input to MatheuristicVariableBound.
                        Math.Ceiling(value)); // Use the value computed by Ceiling as an input to MatheuristicVariableBound.
        } // Finish the current indexed update before advancing index.

        return new ExactRepairRequest // Package this path's result using ExactRepairRequest.
        { // Supply the configuration values before the constructed object is used.
            FixedValues = fixings, // Set the constructed object's fixed values before using it.
            Bounds = bounds, // Set the constructed object's bounds before using it.
            NodeLimit = nodeLimit // Set the constructed object's node limit before using it.
        }; // Complete the initialized value before exposing it to subsequent work.
    } // End BuildRensBounds after resolving its result or failure path.
} // End the scope of the members that make up RensMatheuristicOptimizer.
