using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Matheuristics; // Bring the MetaheuristicsPlatform.Matheuristics contracts into scope for this file.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.LocalBranching; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Matheuristics.LocalBranching namespace.

/// <summary>Implements Local Branching for the platform.</summary>
/// <remarks>Catalog applicability: Generic binary or mixed-integer improvement when an incumbent and exact restricted solve are available.</remarks>
public sealed class LocalBranchingMatheuristicOptimizer : // Keep the state and operations for LocalBranchingMatheuristicOptimizer together.
    IExactRepairMatheuristicOptimizer<LocalBranchingMatheuristicParameters> // Provide the IExactRepairMatheuristicOptimizer<LocalBranchingMatheuristicParameters> contract through this implementation.
{ // Keep the implementation and owned state for LocalBranchingMatheuristicOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.LocalBranchingMatheuristic, // Set the id for later work on this path.
            Name = "Local Branching", // Set the constructed object's name before using it.
            Acronym = "LB", // Set the constructed object's acronym before using it.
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
                    LocalBranchingMatheuristicOptimizerReferences.Primary // Set entry 0 in the ordered data supplied by this initializer.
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
        LocalBranchingMatheuristicParameters parameters, // Algorithm-specific settings for this run.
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
                BuildLocalBranchingRequest( // Compute request from the inputs supplied in the following call.
                    best, // Pass the best solution retained so far to BuildLocalBranchingRequest.
                    parameters.HammingRadius, // Use the configured hamming radius for this operation.
                    parameters.NodeLimit); // Use the configured node limit for this operation.

            MatheuristicSolveResult result = // Keep the result local to the operation that uses it below.
                ExactRepairToolkit.SolveExact( // Compute result from the inputs supplied in the following call.
                    domain, // Supply domain as input 1 to SolveExact.
                    request, // Supply request as input 2 to SolveExact.
                    cancellationToken, // Pass the caller's cancellation signal to SolveExact.
                    ref exactSolves); // Allow SolveExact to update exactSolves in the caller's storage.

            trace.Add("local-branching"); // Retain the supplied entry in the destination collection.

            if (!result.HasSolution) // Handle the case rejected by the predicate.
                break; // End the current traversal once this branch establishes its outcome.

            MatheuristicPoint candidate = // Keep the candidate local to the operation that uses it below.
                result.Point ?? // Provide the initial value for the candidate.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Local Branching exact solve returned no point."); // Supply this fixed value at argument 1 of InvalidOperationException.

            if (!ExactRepairToolkit.Better( // Handle the case rejected by the predicate.
                    candidate, // Pass the candidate solution to Better.
                    best, // Pass the best solution retained so far to Better.
                    domain.Sense)) // Pass the configured optimization direction to Better.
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

    private static ExactRepairRequest BuildLocalBranchingRequest( // Expose the result of build local branching request through the ExactRepairRequest contract.
        MatheuristicPoint incumbent, // Use the incumbent solution supplied by the caller.
        int hammingRadius, // Receive the hamming radius through the int contract.
        int nodeLimit) => // Use the caller's node limit to scope this operation.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Mode = MatheuristicSolveMode.OriginalObjective, // Set the constructed object's mode before using it.
            ReferenceValues = incumbent.Values, // Set the constructed object's reference values before using it.
            HammingRadius = hammingRadius, // Set the constructed object's hamming radius before using it.
            NodeLimit = nodeLimit // Set the constructed object's node limit before using it.
        }; // Complete the initialized value before exposing it to subsequent work.
} // End the scope of the members that make up LocalBranchingMatheuristicOptimizer.
