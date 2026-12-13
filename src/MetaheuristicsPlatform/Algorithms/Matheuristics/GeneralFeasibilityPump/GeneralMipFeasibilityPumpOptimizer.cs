using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Matheuristics; // Bring the MetaheuristicsPlatform.Matheuristics contracts into scope for this file.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.GeneralFeasibilityPump; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Matheuristics.GeneralFeasibilityPump namespace.

/// <summary>Implements General-MIP Feasibility Pump for the platform.</summary>
/// <remarks>Catalog applicability: Mixed binary/general-integer feasibility search with exact or relaxation repair callbacks.</remarks>
public sealed class GeneralMipFeasibilityPumpOptimizer : // Keep the state and operations for GeneralMipFeasibilityPumpOptimizer together.
    IExactRepairMatheuristicOptimizer<GeneralMipFeasibilityPumpParameters> // Provide the IExactRepairMatheuristicOptimizer<GeneralMipFeasibilityPumpParameters> contract through this implementation.
{ // Keep the implementation and owned state for GeneralMipFeasibilityPumpOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.GeneralMipFeasibilityPump, // Set the id for later work on this path.
            Name = "General-MIP Feasibility Pump", // Set the constructed object's name before using it.
            Acronym = "GFP", // Set the constructed object's acronym before using it.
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
                    GeneralMipFeasibilityPumpOptimizerReferences.Primary // Set entry 0 in the ordered data supplied by this initializer.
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
        GeneralMipFeasibilityPumpParameters parameters, // Algorithm-specific settings for this run.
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

        double[]? lastTarget = null; // Keep the last target local to the operation that uses it below.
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

                trace.Add("general-feasibility-pump-feasible"); // Retain the supplied entry in the destination collection.
                iteration++; // Advance the current iteration index after accounting for the current item.
                break; // End the current traversal once this branch establishes its outcome.
            } // Rejoin the enclosing operation after handling this condition.

            double[] target = // Compute the target candidate index once for the operations that follow.
                rounded.Values.ToArray(); // Compute the target candidate index using the operation and inputs below.

            if (lastTarget is not null && // Require all the stated predicates before taking this branch.
                EqualTargets(lastTarget, target)) // Require this additional condition before taking the guarded path.
                PerturbTarget( // Perform the perturb target operation before continuing with this path.
                    domain, // Supply domain as input 1 to PerturbTarget.
                    target, // Pass the target candidate index to PerturbTarget.
                    parameters.PerturbationFraction, // Use the configured perturbation fraction for this operation.
                    random); // Pass the caller's random stream to PerturbTarget.

            relaxationResult = // Replace the relaxation result with the value returned by SolveRelaxation.
                ExactRepairToolkit.SolveRelaxation( // Use the result of SolveRelaxation to refresh the relaxation result.
                    domain, // Supply domain as input 1 to SolveRelaxation.
                    new ExactRepairRequest // Construct the value consumed as input 2 to SolveRelaxation.
                    { // Supply the configuration values before the constructed object is used.
                        Mode = MatheuristicSolveMode.DistanceToTarget, // Set the constructed object's mode before using it.
                        TargetValues = target, // Set the constructed object's target values before using it.
                        NodeLimit = parameters.NodeLimit // Set the constructed object's node limit before using it.
                    }, // Finish this initialized value before supplying the next item or argument.
                    cancellationToken, // Pass the caller's cancellation signal to SolveRelaxation.
                    ref relaxationSolves); // Allow SolveRelaxation to update relaxationSolves in the caller's storage.

            trace.Add("general-feasibility-pump-projection"); // Retain the supplied entry in the destination collection.
            lastTarget = target; // Set the last target for later work on this path.
            relaxation = // Set the relaxation for later work on this path.
                relaxationResult.HasSolution // Select the next relaxation through the condition below.
                    ? relaxationResult.Point // Use this value when the preceding condition holds.
                    : null; // Use this alternative when the preceding condition fails.
            iteration++; // Advance the current iteration index after accounting for the current item.
        } // Return to the condition before attempting another pass.

        if ((relaxation is null || // Require all the stated predicates before taking this branch.
             !ExactRepairToolkit.RoundRelaxation( // Allow this alternative condition to satisfy the check.
                 domain, // Supply domain as input 1 to RoundRelaxation.
                 relaxation).IsIntegerFeasible) && // Supply relaxation as input 2 to RoundRelaxation.
            lastTarget is not null) // Require this additional condition before taking the guarded path.
        { // Use the optional input only after verifying that it was supplied.
            MatheuristicSolveResult exactResult = // Keep the exact result local to the operation that uses it below.
                ExactRepairToolkit.SolveExact( // Compute exact result from the inputs supplied in the following call.
                    domain, // Supply domain as input 1 to SolveExact.
                    new ExactRepairRequest // Construct the value consumed as input 2 to SolveExact.
                    { // Supply the configuration values before the constructed object is used.
                        Mode = MatheuristicSolveMode.DistanceToTarget, // Set the constructed object's mode before using it.
                        TargetValues = lastTarget, // Set the constructed object's target values before using it.
                        NodeLimit = parameters.NodeLimit // Set the constructed object's node limit before using it.
                    }, // Finish this initialized value before supplying the next item or argument.
                    cancellationToken, // Pass the caller's cancellation signal to SolveExact.
                    ref exactSolves); // Allow SolveExact to update exactSolves in the caller's storage.

            trace.Add("general-feasibility-pump-exact-finish"); // Retain the supplied entry in the destination collection.

            if (exactResult.HasSolution) // Use the completed condition to select whether this branch may proceed.
            { // Keep the work that depends on this condition within the guarded path.
                MatheuristicPoint candidate = // Keep the candidate local to the operation that uses it below.
                    exactResult.Point ?? // Provide the initial value for the candidate.
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "General Feasibility Pump exact finish returned no point."); // Supply this fixed value at argument 1 of InvalidOperationException.

                if (ExactRepairToolkit.Better(candidate, best, domain.Sense)) // Use the predicate's outcome to decide whether to enter the guarded work.
                    best = candidate; // Update the best solution retained so far for the current search step.
            } // Rejoin the enclosing operation after handling this condition.
        } // Rejoin the common path after processing the available optional input.

        return ExactRepairToolkit.Result( // Return the result of the operation configured by the following arguments.
            best, // Pass the best solution retained so far to Result.
            trace, // Supply trace as input 2 to Result.
            exactSolves, // Supply exactSolves as input 3 to Result.
            relaxationSolves, // Supply relaxationSolves as input 4 to Result.
            iteration, // Pass the current iteration index to Result.
            seed); // Pass the seed controlling the stochastic sequence to Result.
    } // End the run after its result or stopping path has been resolved.

    private static void PerturbTarget( // Perform perturb target using the supplied inputs.
        IExactRepairMatheuristicDomain domain, // Receive the domain through the IExactRepairMatheuristicDomain contract.
        double[] target, // Use the target candidate index supplied by the caller.
        double fraction, // Receive the fraction through the double contract.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Limit intermediate state for PerturbTarget to the current operation.
        int[] integerIndices = // Keep the integer indices local to the operation that uses it below.
            Enumerable.Range(0, domain.VariableKinds.Count) // Use the result of ToArray as the integer indices for subsequent work.
                .Where( // Keep only entries that satisfy the specified predicate.
                    index => // Supply a callback that the enclosing operation invokes with its current input.
                        domain.VariableKinds[index] != // Evaluate the comparison used by this decision.
                        MatheuristicVariableKind.Continuous) // Compare the preceding value against this reference.
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        if (integerIndices.Length == 0) // Apply the case that requires these values to match.
            return; // Leave the operation without executing the remaining statements.

        int changes = // Keep the changes local to the operation that uses it below.
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                1, // Use this as the first value in the max comparison.
                (int)Math.Ceiling( // Compare against this second value before choosing the max.
                    fraction * // Use the fraction as a factor in the product.
                    integerIndices.Length)); // Use this value as a factor in the product.

        for (int change = 0; change < changes; change++) // Process the indexed range using change to select the current entry.
        { // Process the current item selected by the change index.
            int index = // Keep the index local to the operation that uses it below.
                integerIndices[ // Provide the initial value for the index.
                    random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                        integerIndices.Length)]; // Set the exclusive upper endpoint of the integer draw.

            if (domain.VariableKinds[index] == // Apply the case that requires these values to match.
                MatheuristicVariableKind.Binary) // Compare the preceding value against this reference.
                target[index] = // Write the indexed entry from the target candidate index into its indexed slot.
                    target[index] >= 0.5 // Select the next selected buffer entry through the condition below.
                        ? 0.0 // Use this value when the preceding condition holds.
                        : 1.0; // Use this alternative when the preceding condition fails.
            else // Select the alternative path when the preceding guard does not hold.
                target[index] += // Accumulate this contribution in the indexed entry from the target candidate index.
                    random.NextDouble() < 0.5 // Draw the stochastic input from the current random source.
                        ? -1.0 // Use this value when the preceding condition holds.
                        : 1.0; // Use this alternative when the preceding condition fails.
        } // Finish the current indexed update before advancing change.
    } // Return control to the caller after PerturbTarget completes.

    private static bool EqualTargets( // Expose the result of equal targets through the bool contract.
        IReadOnlyList<double> left, // Receive the left through the IReadOnlyList<double> contract.
        IReadOnlyList<double> right) => // Receive the right through the IReadOnlyList<double> contract.
        left.Count == right.Count && // Produce the result of EqualTargets from this expression.
        !left.Where( // Require this additional condition before taking the guarded path.
            (value, index) => // Supply a callback that the enclosing operation invokes with its current input.
                value != right[index]).Any(); // Expose the result of equal targets through the bool contract.
} // End the scope of the members that make up GeneralMipFeasibilityPumpOptimizer.
