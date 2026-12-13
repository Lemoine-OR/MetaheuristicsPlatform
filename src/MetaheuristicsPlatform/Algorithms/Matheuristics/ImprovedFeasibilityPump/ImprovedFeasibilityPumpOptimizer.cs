using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Matheuristics; // Bring the MetaheuristicsPlatform.Matheuristics contracts into scope for this file.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.ImprovedFeasibilityPump; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Matheuristics.ImprovedFeasibilityPump namespace.

/// <summary>Implements Improved Feasibility Pump for the platform.</summary>
/// <remarks>Catalog applicability: MIP feasibility search where objective quality matters in addition to attaining integrality.</remarks>
public sealed class ImprovedFeasibilityPumpOptimizer : // Keep the state and operations for ImprovedFeasibilityPumpOptimizer together.
    IExactRepairMatheuristicOptimizer<ImprovedFeasibilityPumpParameters> // Provide the IExactRepairMatheuristicOptimizer<ImprovedFeasibilityPumpParameters> contract through this implementation.
{ // Keep the implementation and owned state for ImprovedFeasibilityPumpOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.ImprovedFeasibilityPump, // Set the id for later work on this path.
            Name = "Improved Feasibility Pump", // Set the constructed object's name before using it.
            Acronym = "IFP", // Set the constructed object's acronym before using it.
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
                    ImprovedFeasibilityPumpOptimizerReferences.Primary // Set entry 0 in the ordered data supplied by this initializer.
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
        ImprovedFeasibilityPumpParameters parameters, // Algorithm-specific settings for this run.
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
        List<string> trace = new(parameters.MaximumIterations + 1); // Keep the trace local to the operation that uses it below.

        MatheuristicSolveResult relaxationResult = // Keep the relaxation result local to the operation that uses it below.
            ExactRepairToolkit.SolveRelaxation( // Compute relaxation result from the inputs supplied in the following call.
                domain, // Supply domain as input 1 to SolveRelaxation.
                new ExactRepairRequest(), // Construct the value consumed as input 2 to SolveRelaxation.
                cancellationToken, // Pass the caller's cancellation signal to SolveRelaxation.
                ref relaxationSolves); // Allow SolveRelaxation to update relaxationSolves in the caller's storage.

        MatheuristicPoint? relaxation = // Keep the relaxation local to the operation that uses it below.
            relaxationResult.HasSolution // Resolve relaxation using the condition that selects the appropriate value.
                ? relaxationResult.Point // Use this value when the preceding condition holds.
                : null; // Use this alternative when the preceding condition fails.

        int iteration = 0; // Initialize the current iteration index before accumulating contributions.

        while (relaxation is not null && // Recheck the continuation condition before performing another pass.
               iteration < parameters.MaximumIterations) // Finish the continuation test before attempting the next pass.
        { // Perform one pass while the loop condition still permits progress.
            MatheuristicPoint rounded = // Keep the rounded local to the operation that uses it below.
                ExactRepairToolkit.RoundRelaxation( // Compute rounded from the inputs supplied in the following call.
                    domain, // Supply domain as input 1 to RoundRelaxation.
                    relaxation); // Supply relaxation as input 2 to RoundRelaxation.

            if (rounded.IsIntegerFeasible) // Use the completed condition to select whether this branch may proceed.
            { // Keep the work that depends on this condition within the guarded path.
                if (ExactRepairToolkit.Better( // Use the predicate's outcome to decide whether to enter the guarded work.
                        rounded, // Supply rounded as input 1 to Better.
                        best, // Pass the best solution retained so far to Better.
                        domain.Sense)) // Pass the configured optimization direction to Better.
                    best = rounded; // Update the best solution retained so far for the current search step.

                trace.Add("improved-feasibility-pump-feasible"); // Retain the supplied entry in the destination collection.
                iteration++; // Advance the current iteration index after accounting for the current item.
                break; // End the current traversal once this branch establishes its outcome.
            } // Rejoin the enclosing operation after handling this condition.

            ExactRepairRequest request = // Keep the request local to the operation that uses it below.
                WeightedPumpStep( // Compute request from the inputs supplied in the following call.
                    rounded.Values, // Use rounded's values as an input to WeightedPumpStep.
                    parameters.ObjectiveWeight, // Use the configured objective weight for this operation.
                    parameters.NodeLimit); // Use the configured node limit for this operation.

            relaxationResult = // Replace the relaxation result with the value returned by SolveRelaxation.
                ExactRepairToolkit.SolveRelaxation( // Use the result of SolveRelaxation to refresh the relaxation result.
                    domain, // Supply domain as input 1 to SolveRelaxation.
                    request, // Supply request as input 2 to SolveRelaxation.
                    cancellationToken, // Pass the caller's cancellation signal to SolveRelaxation.
                    ref relaxationSolves); // Allow SolveRelaxation to update relaxationSolves in the caller's storage.

            trace.Add("improved-feasibility-pump-weighted-projection"); // Retain the supplied entry in the destination collection.

            relaxation = // Set the relaxation for later work on this path.
                relaxationResult.HasSolution // Select the next relaxation through the condition below.
                    ? relaxationResult.Point // Use this value when the preceding condition holds.
                    : null; // Use this alternative when the preceding condition fails.

            iteration++; // Advance the current iteration index after accounting for the current item.
        } // Return to the condition before attempting another pass.

        return ExactRepairToolkit.Result( // Return the result of the operation configured by the following arguments.
            best, // Pass the best solution retained so far to Result.
            trace, // Supply trace as input 2 to Result.
            exactSolves, // Supply exactSolves as input 3 to Result.
            relaxationSolves, // Supply relaxationSolves as input 4 to Result.
            iteration, // Pass the current iteration index to Result.
            seed); // Pass the seed controlling the stochastic sequence to Result.
    } // End the run after its result or stopping path has been resolved.

    private static ExactRepairRequest WeightedPumpStep( // Expose the result of weighted pump step through the ExactRepairRequest contract.
        IReadOnlyList<double> target, // Use the target candidate index supplied by the caller.
        double objectiveWeight, // Receive the objective weight through the double contract.
        int nodeLimit) => // Use the caller's node limit to scope this operation.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Mode = MatheuristicSolveMode.WeightedDistanceAndObjective, // Set the constructed object's mode before using it.
            TargetValues = target, // Set the constructed object's target values before using it.
            OriginalObjectiveWeight = objectiveWeight, // Set the constructed object's original objective weight before using it.
            NodeLimit = nodeLimit // Set the constructed object's node limit before using it.
        }; // Complete the initialized value before exposing it to subsequent work.
} // End the scope of the members that make up ImprovedFeasibilityPumpOptimizer.
