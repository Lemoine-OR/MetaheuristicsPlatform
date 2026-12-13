using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Matheuristics; // Bring the MetaheuristicsPlatform.Matheuristics contracts into scope for this file.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.ProximitySearch; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Matheuristics.ProximitySearch namespace.

/// <summary>Implements Proximity Search for the platform.</summary>
/// <remarks>Catalog applicability: 0-1 mixed-integer optimization with an incumbent and exact solver supporting objective cutoffs.</remarks>
public sealed class ProximitySearchMatheuristicOptimizer : // Keep the state and operations for ProximitySearchMatheuristicOptimizer together.
    IExactRepairMatheuristicOptimizer<ProximitySearchMatheuristicParameters> // Provide the IExactRepairMatheuristicOptimizer<ProximitySearchMatheuristicParameters> contract through this implementation.
{ // Keep the implementation and owned state for ProximitySearchMatheuristicOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.ProximitySearchMatheuristic, // Set the id for later work on this path.
            Name = "Proximity Search", // Set the constructed object's name before using it.
            Acronym = "PS", // Set the constructed object's acronym before using it.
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
                    ProximitySearchMatheuristicOptimizerReferences.Primary // Set entry 0 in the ordered data supplied by this initializer.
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
        ProximitySearchMatheuristicParameters parameters, // Algorithm-specific settings for this run.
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
        List<string> trace = new(parameters.MaximumIterations); // Reserve room for the recorded action trace using the configured iteration limit.

        int iteration; // Reserve the local iteration for the value established below.
        for (iteration = 0; iteration < parameters.MaximumIterations; iteration++) // Index this pass using the configured iteration limit as its boundary.
        { // Enter the local work for Optimize.
            ExactRepairRequest request = // Keep the request local to the operation that uses it below.
                BuildProximityRequest( // Compute request from the inputs supplied in the following call.
                    best, // Pass the best solution retained so far to BuildProximityRequest.
                    domain.Sense, // Pass the configured optimization direction to BuildProximityRequest.
                    parameters.MinimumImprovement, // Use the configured minimum improvement for this operation.
                    parameters.NodeLimit); // Use the configured node limit for this operation.

            MatheuristicSolveResult exactResult = // Keep the exact result local to the operation that uses it below.
                ExactRepairToolkit.SolveExact( // Compute exact result from the inputs supplied in the following call.
                    domain, // Supply domain as input 1 to SolveExact.
                    request, // Supply request as input 2 to SolveExact.
                    cancellationToken, // Pass the caller's cancellation signal to SolveExact.
                    ref exactSolves); // Allow SolveExact to update exactSolves in the caller's storage.

            trace.Add("proximity-search"); // Retain the supplied entry in the destination collection.

            if (!exactResult.HasSolution) // Handle the case rejected by the predicate.
                break; // End the current traversal once this branch establishes its outcome.

            MatheuristicPoint candidate = // Keep the candidate local to the operation that uses it below.
                exactResult.Point ?? // Provide the initial value for the candidate.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Proximity Search exact solve returned no point."); // Supply this fixed value at argument 1 of InvalidOperationException.

            if (!ExactRepairToolkit.Better(candidate, best, domain.Sense)) // Handle the case rejected by the predicate.
                break; // End the current traversal once this branch establishes its outcome.

            best = candidate; // Update the best solution retained so far for the current search step.
        } // Finish the local work before continuing Optimize.

        return ExactRepairToolkit.Result( // Return the result of the operation configured by the following arguments.
            best, // Pass the best solution retained so far to Result.
            trace, // Supply trace as input 2 to Result.
            exactSolves, // Supply exactSolves as input 3 to Result.
            relaxationSolves, // Supply relaxationSolves as input 4 to Result.
            iteration, // Pass the current iteration index to Result.
            seed); // Pass the seed controlling the stochastic sequence to Result.
    } // End the run after its result or stopping path has been resolved.

    private static ExactRepairRequest BuildProximityRequest( // Expose the result of build proximity request through the ExactRepairRequest contract.
        MatheuristicPoint incumbent, // Use the incumbent solution supplied by the caller.
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        double minimumImprovement, // Receive the minimum improvement through the double contract.
        int nodeLimit) => // Use the caller's node limit to scope this operation.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Mode = MatheuristicSolveMode.ProximityToReference, // Set the constructed object's mode before using it.
            ReferenceValues = incumbent.Values, // Set the constructed object's reference values before using it.
            ObjectiveCutoff = // Set the constructed object's objective cutoff before using it.
                ExactRepairToolkit.ImprovementCutoff( // Use the result of ImprovementCutoff to refresh the objective cutoff.
                    incumbent, // Pass the incumbent solution to ImprovementCutoff.
                    sense, // Pass the objective direction to ImprovementCutoff.
                    minimumImprovement), // Supply minimumImprovement as input 3 to ImprovementCutoff.
            NodeLimit = nodeLimit // Set the constructed object's node limit before using it.
        }; // Complete the initialized value before exposing it to subsequent work.
} // End the scope of the members that make up ProximitySearchMatheuristicOptimizer.
