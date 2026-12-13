using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Matheuristics; // Bring the MetaheuristicsPlatform.Matheuristics contracts into scope for this file.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.KernelSearch; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Matheuristics.KernelSearch namespace.

/// <summary>Implements Kernel Search for the platform.</summary>
/// <remarks>Catalog applicability: Binary-selection MILPs where relaxation values/reduced costs can rank promising active variables.</remarks>
public sealed class KernelSearchMatheuristicOptimizer : // Keep the state and operations for KernelSearchMatheuristicOptimizer together.
    IExactRepairMatheuristicOptimizer<KernelSearchMatheuristicParameters> // Provide the IExactRepairMatheuristicOptimizer<KernelSearchMatheuristicParameters> contract through this implementation.
{ // Keep the implementation and owned state for KernelSearchMatheuristicOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.KernelSearchMatheuristic, // Set the id for later work on this path.
            Name = "Kernel Search", // Set the constructed object's name before using it.
            Acronym = "KS", // Set the constructed object's acronym before using it.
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
                    KernelSearchMatheuristicOptimizerReferences.Primary // Set entry 0 in the ordered data supplied by this initializer.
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
        KernelSearchMatheuristicParameters parameters, // Algorithm-specific settings for this run.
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
        List<string> trace = new(); // Keep the trace local to the operation that uses it below.

        MatheuristicSolveResult relaxationResult = // Keep the relaxation result local to the operation that uses it below.
            ExactRepairToolkit.SolveRelaxation( // Compute relaxation result from the inputs supplied in the following call.
                domain, // Supply domain as input 1 to SolveRelaxation.
                new ExactRepairRequest(), // Construct the value consumed as input 2 to SolveRelaxation.
                cancellationToken, // Pass the caller's cancellation signal to SolveRelaxation.
                ref relaxationSolves); // Allow SolveRelaxation to update relaxationSolves in the caller's storage.

        if (!relaxationResult.HasSolution) // Handle the case rejected by the predicate.
            return ExactRepairToolkit.Result( // Return the result of the operation configured by the following arguments.
                best, trace, exactSolves, relaxationSolves, 0, seed); // Pass the best solution retained so far to Result.

        MatheuristicPoint relaxation = // Keep the relaxation local to the operation that uses it below.
            relaxationResult.Point ?? // Provide the initial value for the relaxation.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Kernel Search relaxation returned no point."); // Supply this fixed value at argument 1 of InvalidOperationException.

        List<int[]> buckets = // Keep the buckets local to the operation that uses it below.
            BuildKernelBuckets( // Compute buckets from the inputs supplied in the following call.
                domain, // Supply domain as input 1 to BuildKernelBuckets.
                relaxation, // Supply relaxation as input 2 to BuildKernelBuckets.
                parameters.KernelSize, // Use the configured kernel size for this operation.
                parameters.BucketSize, // Use the configured bucket size for this operation.
                out HashSet<int> kernel); // Receive the kernel produced by BuildKernelBuckets in this scope.

        int iteration = 0; // Initialize the current iteration index before accumulating contributions.

        foreach (int[] bucket in buckets) // Process each bucket from the supplied sequence.
        { // Handle the current bucket from the input sequence.
            HashSet<int> allowed = // Keep the allowed local to the operation that uses it below.
                new(kernel); // Construct the value used for allowed before invoking its consumers.

            allowed.UnionWith(bucket); // Perform the union with operation before continuing with this path.

            MatheuristicSolveResult exactResult = // Keep the exact result local to the operation that uses it below.
                ExactRepairToolkit.SolveExact( // Compute exact result from the inputs supplied in the following call.
                    domain, // Supply domain as input 1 to SolveExact.
                    new ExactRepairRequest // Construct the value consumed as input 2 to SolveExact.
                    { // Supply the configuration values before the constructed object is used.
                        AllowedActiveIndices = allowed.ToArray(), // Set the constructed object's allowed active indices before using it.
                        NodeLimit = parameters.NodeLimit // Set the constructed object's node limit before using it.
                    }, // Finish this initialized value before supplying the next item or argument.
                    cancellationToken, // Pass the caller's cancellation signal to SolveExact.
                    ref exactSolves); // Allow SolveExact to update exactSolves in the caller's storage.

            trace.Add("kernel-search-bucket"); // Retain the supplied entry in the destination collection.
            iteration++; // Advance the current iteration index after accounting for the current item.

            if (!exactResult.HasSolution) // Handle the case rejected by the predicate.
                continue; // Leave this entry out of the remaining work for the current pass.

            MatheuristicPoint candidate = // Keep the candidate local to the operation that uses it below.
                exactResult.Point ?? // Provide the initial value for the candidate.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Kernel Search exact solve returned no point."); // Supply this fixed value at argument 1 of InvalidOperationException.

            if (ExactRepairToolkit.Better(candidate, best, domain.Sense)) // Use the predicate's outcome to decide whether to enter the guarded work.
                best = candidate; // Update the best solution retained so far for the current search step.

            foreach (int active in // Process each active from the supplied sequence.
                ExactRepairToolkit.ActiveBinaryIndices( // Supply the final input to ActiveBinaryIndices before using its outcome.
                    domain, // Supply domain as input 1 to ActiveBinaryIndices.
                    candidate)) // Pass the candidate solution to ActiveBinaryIndices.
                if (allowed.Contains(active)) // Use the predicate's outcome to decide whether to enter the guarded work.
                    kernel.Add(active); // Retain the supplied entry in the destination collection.
        } // Finish the current bucket before advancing the sequence.

        return ExactRepairToolkit.Result( // Return the result of the operation configured by the following arguments.
            best, // Pass the best solution retained so far to Result.
            trace, // Supply trace as input 2 to Result.
            exactSolves, // Supply exactSolves as input 3 to Result.
            relaxationSolves, // Supply relaxationSolves as input 4 to Result.
            iteration, // Pass the current iteration index to Result.
            seed); // Pass the seed controlling the stochastic sequence to Result.
    } // End the run after its result or stopping path has been resolved.

    private static List<int[]> BuildKernelBuckets( // Expose the result of build kernel buckets through the List<int[]> contract.
        IExactRepairMatheuristicDomain domain, // Receive the domain through the IExactRepairMatheuristicDomain contract.
        MatheuristicPoint relaxation, // Receive the relaxation through the MatheuristicPoint contract.
        int kernelSize, // Use the caller's kernel size to scope this operation.
        int bucketSize, // Use the caller's bucket size to scope this operation.
        out HashSet<int> kernel) // Return the kernel through this output parameter.
    { // Prepare the local state needed to produce the result of BuildKernelBuckets.
        int[] binary = // Keep the binary local to the operation that uses it below.
            ExactRepairToolkit.BinaryIndices(domain); // Use the result of BinaryIndices as the binary for subsequent work.

        int[] ranked = // Keep the ranked local to the operation that uses it below.
            binary.OrderByDescending( // Compute ranked from the inputs supplied in the following call.
                    index => // Supply a callback that the enclosing operation invokes with its current input.
                        relaxation.Values[index]) // Finish passing the inputs required by this operation.
                .ThenBy( // Apply the stated ordering key to the sequence.
                    index => // Supply a callback that the enclosing operation invokes with its current input.
                        relaxation.ReducedCosts.Count == // Evaluate the comparison used by this decision.
                            domain.VariableKinds.Count // Compare the preceding value against this reference.
                            ? Math.Abs( // Use this value when the preceding condition holds.
                                relaxation.ReducedCosts[index]) // Pass the selected entry from relaxation.ReducedCosts to Abs.
                            : 0.0) // Use this alternative when the preceding condition fails.
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        kernel = // Set the kernel for later work on this path.
            new HashSet<int>( // Use this value for the kernel update.
                ranked.Take( // Use the value computed by Take as an input to HashSet<int>.
                    Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                        kernelSize, // Use this as the first value in the min comparison.
                        ranked.Length))); // Compare against this second value before choosing the min.

        List<int[]> buckets = new(); // Keep the buckets local to the operation that uses it below.

        int offset = kernel.Count; // Keep the offset local to the operation that uses it below.

        while (offset < ranked.Length) // Recheck the continuation condition before performing another pass.
        { // Perform one pass while the loop condition still permits progress.
            int[] bucket = // Keep the bucket local to the operation that uses it below.
                ranked.Skip(offset) // Use the result of ToArray as the bucket for subsequent work.
                    .Take(bucketSize) // Restrict the sequence to the requested number of leading entries.
                    .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

            buckets.Add(bucket); // Retain the supplied entry in the destination collection.
            offset += bucket.Length; // Accumulate this contribution in the offset.
        } // Return to the condition before attempting another pass.

        if (buckets.Count == 0) // Apply the case that requires these values to match.
            buckets.Add(Array.Empty<int>()); // Retain the supplied entry in the destination collection.

        return buckets; // Pass the resulting buckets back to the caller.
    } // End BuildKernelBuckets after resolving its result or failure path.
} // End the scope of the members that make up KernelSearchMatheuristicOptimizer.
