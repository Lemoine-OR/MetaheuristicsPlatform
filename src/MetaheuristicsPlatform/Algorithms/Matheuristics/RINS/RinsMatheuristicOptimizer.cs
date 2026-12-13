using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Matheuristics; // Bring the MetaheuristicsPlatform.Matheuristics contracts into scope for this file.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.RINS; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Matheuristics.RINS namespace.

/// <summary>Implements Relaxation Induced Neighborhood Search for the platform.</summary>
/// <remarks>Catalog applicability: Generic MIP improvement with an incumbent, a relaxation solution and an exact subsolver.</remarks>
public sealed class RinsMatheuristicOptimizer : // Keep the state and operations for RinsMatheuristicOptimizer together.
    IExactRepairMatheuristicOptimizer<RinsMatheuristicParameters> // Provide the IExactRepairMatheuristicOptimizer<RinsMatheuristicParameters> contract through this implementation.
{ // Keep the implementation and owned state for RinsMatheuristicOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.RinsMatheuristic, // Set the id for later work on this path.
            Name = "Relaxation Induced Neighborhood Search", // Set the constructed object's name before using it.
            Acronym = "RINS", // Set the constructed object's acronym before using it.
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
                    RinsMatheuristicOptimizerReferences.Primary // Set entry 0 in the ordered data supplied by this initializer.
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
        RinsMatheuristicParameters parameters, // Algorithm-specific settings for this run.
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
            MatheuristicSolveResult relaxationResult = // Keep the relaxation result local to the operation that uses it below.
                ExactRepairToolkit.SolveRelaxation( // Compute relaxation result from the inputs supplied in the following call.
                    domain, // Supply domain as input 1 to SolveRelaxation.
                    new ExactRepairRequest(), // Construct the value consumed as input 2 to SolveRelaxation.
                    cancellationToken, // Pass the caller's cancellation signal to SolveRelaxation.
                    ref relaxationSolves); // Allow SolveRelaxation to update relaxationSolves in the caller's storage.

            if (!relaxationResult.HasSolution) // Handle the case rejected by the predicate.
                break; // End the current traversal once this branch establishes its outcome.

            MatheuristicPoint relaxation = // Keep the relaxation local to the operation that uses it below.
                relaxationResult.Point ?? // Provide the initial value for the relaxation.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "RINS relaxation returned no point."); // Supply this fixed value at argument 1 of InvalidOperationException.

            IReadOnlyDictionary<int, double> fixings = // Keep the fixings local to the operation that uses it below.
                BuildRinsFixings( // Compute fixings from the inputs supplied in the following call.
                    domain, // Supply domain as input 1 to BuildRinsFixings.
                    best, // Pass the best solution retained so far to BuildRinsFixings.
                    relaxation, // Supply relaxation as input 3 to BuildRinsFixings.
                    parameters.AgreementTolerance); // Use the configured agreement tolerance for this operation.

            MatheuristicSolveResult exactResult = // Keep the exact result local to the operation that uses it below.
                ExactRepairToolkit.SolveExact( // Compute exact result from the inputs supplied in the following call.
                    domain, // Supply domain as input 1 to SolveExact.
                    new ExactRepairRequest // Construct the value consumed as input 2 to SolveExact.
                    { // Supply the configuration values before the constructed object is used.
                        FixedValues = fixings, // Set the constructed object's fixed values before using it.
                        NodeLimit = parameters.NodeLimit // Set the constructed object's node limit before using it.
                    }, // Finish this initialized value before supplying the next item or argument.
                    cancellationToken, // Pass the caller's cancellation signal to SolveExact.
                    ref exactSolves); // Allow SolveExact to update exactSolves in the caller's storage.

            trace.Add("rins"); // Retain the supplied entry in the destination collection.

            if (!exactResult.HasSolution) // Handle the case rejected by the predicate.
                break; // End the current traversal once this branch establishes its outcome.

            MatheuristicPoint candidate = // Keep the candidate local to the operation that uses it below.
                exactResult.Point ?? // Provide the initial value for the candidate.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "RINS exact solve returned no point."); // Supply this fixed value at argument 1 of InvalidOperationException.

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

    private static IReadOnlyDictionary<int, double> BuildRinsFixings( // Expose the result of build rins fixings through the IReadOnlyDictionary<int, double> contract.
        IExactRepairMatheuristicDomain domain, // Receive the domain through the IExactRepairMatheuristicDomain contract.
        MatheuristicPoint incumbent, // Use the incumbent solution supplied by the caller.
        MatheuristicPoint relaxation, // Receive the relaxation through the MatheuristicPoint contract.
        double tolerance) // Receive the tolerance through the double contract.
    { // Prepare the local state needed to produce the result of BuildRinsFixings.
        Dictionary<int, double> fixings = new(); // Keep the fixings local to the operation that uses it below.

        for (int index = 0; index < domain.VariableKinds.Count; index++) // Process the indexed range using index to select the current entry.
        { // Process the current item selected by the index index.
            if (domain.VariableKinds[index] == // Apply the case that requires these values to match.
                    MatheuristicVariableKind.Continuous) // Compare the preceding value against this reference.
                continue; // Leave this entry out of the remaining work for the current pass.

            if (Math.Abs( // Enter this case when the value reaches the lower side of the comparison boundary.
                    incumbent.Values[index] - // Use this value as the starting value of the difference.
                    relaxation.Values[index]) <= tolerance) // Subtract this value from the first term.
                fixings[index] = incumbent.Values[index]; // Store this step's value in the selected entry of fixings.
        } // Finish the current indexed update before advancing index.

        return fixings; // Pass the resulting fixings back to the caller.
    } // End BuildRinsFixings after resolving its result or failure path.
} // End the scope of the members that make up RinsMatheuristicOptimizer.
