using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Matheuristics; // Bring the MetaheuristicsPlatform.Matheuristics contracts into scope for this file.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.CMSA; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Matheuristics.CMSA namespace.

/// <summary>Implements Construct, Merge, Solve &amp; Adapt for the platform.</summary>
/// <remarks>Catalog applicability: Component-based combinatorial optimization where candidate solutions identify active binary components and a reduced instance can be solved exactly.</remarks>
public sealed class CmsaMatheuristicOptimizer : // Keep the state and operations for CmsaMatheuristicOptimizer together.
    IExactRepairMatheuristicOptimizer<CmsaMatheuristicParameters> // Provide the IExactRepairMatheuristicOptimizer<CmsaMatheuristicParameters> contract through this implementation.
{ // Keep the implementation and owned state for CmsaMatheuristicOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.CmsaMatheuristic, // Set the id for later work on this path.
            Name = "Construct, Merge, Solve & Adapt", // Set the constructed object's name before using it.
            Acronym = "CMSA", // Set the constructed object's acronym before using it.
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
                    CmsaMatheuristicOptimizerReferences.Primary // Set entry 0 in the ordered data supplied by this initializer.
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
        CmsaMatheuristicParameters parameters, // Algorithm-specific settings for this run.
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
        Dictionary<int, int> ages = new(); // Keep the ages local to the operation that uses it below.

        int iteration; // Reserve the local iteration for the value established below.
        for (iteration = 0; iteration < parameters.MaximumIterations; iteration++) // Index this pass using the configured iteration limit as its boundary.
        { // Enter the local work for Optimize.
            HashSet<int> components = new(); // Keep the components local to the operation that uses it below.

            foreach (int existing in ages.Keys) // Process each existing from the supplied sequence.
                components.Add(existing); // Retain the supplied entry in the destination collection.

            for (int construction = 0; // Process the indexed range using construction to select the current entry.
                 construction < parameters.ConstructionsPerIteration; // Keep this pass within the range ending at parameters.ConstructionsPerIteration.
                 construction++) // Advance the traversal index only after processing the current entry.
            { // Process the current item selected by the construction index.
                MatheuristicPoint sample = // Keep the sample local to the operation that uses it below.
                    ExactRepairToolkit.Initialize( // Compute sample from the inputs supplied in the following call.
                        domain, // Supply domain as input 1 to Initialize.
                        random); // Use the caller's random stream when building the requested state or component.

                foreach (int active in // Process each active from the supplied sequence.
                    ExactRepairToolkit.ActiveBinaryIndices( // Supply the final input to ActiveBinaryIndices before using its outcome.
                        domain, // Supply domain as input 1 to ActiveBinaryIndices.
                        sample)) // Supply sample as input 2 to ActiveBinaryIndices.
                    components.Add(active); // Retain the supplied entry in the destination collection.
            } // Finish the current indexed update before advancing construction.

            MatheuristicSolveResult exactResult = // Keep the exact result local to the operation that uses it below.
                ExactRepairToolkit.SolveExact( // Compute exact result from the inputs supplied in the following call.
                    domain, // Supply domain as input 1 to SolveExact.
                    new ExactRepairRequest // Construct the value consumed as input 2 to SolveExact.
                    { // Supply the configuration values before the constructed object is used.
                        AllowedActiveIndices = components.ToArray(), // Set the constructed object's allowed active indices before using it.
                        NodeLimit = parameters.NodeLimit // Set the constructed object's node limit before using it.
                    }, // Finish this initialized value before supplying the next item or argument.
                    cancellationToken, // Pass the caller's cancellation signal to SolveExact.
                    ref exactSolves); // Allow SolveExact to update exactSolves in the caller's storage.

            trace.Add("cmsa-solve"); // Retain the supplied entry in the destination collection.

            HashSet<int> used = new(); // Keep the used local to the operation that uses it below.

            if (exactResult.HasSolution) // Use the completed condition to select whether this branch may proceed.
            { // Keep the work that depends on this condition within the guarded path.
                MatheuristicPoint candidate = // Keep the candidate local to the operation that uses it below.
                    exactResult.Point ?? // Provide the initial value for the candidate.
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "CMSA exact solve returned no point."); // Supply this fixed value at argument 1 of InvalidOperationException.

                foreach (int active in // Process each active from the supplied sequence.
                    ExactRepairToolkit.ActiveBinaryIndices( // Supply the final input to ActiveBinaryIndices before using its outcome.
                        domain, // Supply domain as input 1 to ActiveBinaryIndices.
                        candidate)) // Pass the candidate solution to ActiveBinaryIndices.
                    used.Add(active); // Retain the supplied entry in the destination collection.

                if (ExactRepairToolkit.Better(candidate, best, domain.Sense)) // Use the predicate's outcome to decide whether to enter the guarded work.
                    best = candidate; // Update the best solution retained so far for the current search step.
            } // Rejoin the enclosing operation after handling this condition.

            UpdateComponentAges( // Apply the change through UpdateComponentAges before the following search work.
                components, // Carry the computed components into UpdateComponentAges.
                used, // Carry the computed used into UpdateComponentAges.
                ages, // Carry the computed ages into UpdateComponentAges.
                parameters.MaximumAge); // Use the configured maximum age for this operation.
        } // Finish the local work before continuing Optimize.

        return ExactRepairToolkit.Result( // Return the result of the operation configured by the following arguments.
            best, // Pass the best solution retained so far to Result.
            trace, // Supply trace as input 2 to Result.
            exactSolves, // Supply exactSolves as input 3 to Result.
            relaxationSolves, // Supply relaxationSolves as input 4 to Result.
            iteration, // Pass the current iteration index to Result.
            seed); // Pass the seed controlling the stochastic sequence to Result.
    } // End the run after its result or stopping path has been resolved.

    private static void UpdateComponentAges( // Apply the next component ages update within this operation.
        IEnumerable<int> components, // Receive the components through the IEnumerable<int> contract.
        IReadOnlySet<int> used, // Receive the used through the IReadOnlySet<int> contract.
        Dictionary<int, int> ages, // Receive the ages through the Dictionary<int, int> contract.
        int maximumAge) // Receive the maximum age through the int contract.
    { // Keep the intermediate state for UpdateComponentAges local to this update.
        foreach (int component in components) // Process each component from the supplied sequence.
        { // Handle the current component from the input sequence.
            if (used.Contains(component)) // Use the predicate's outcome to decide whether to enter the guarded work.
                ages[component] = 0; // Store this step's value in the selected entry of ages.
            else // Select the alternative path when the preceding guard does not hold.
                ages[component] = // Store this step's value in the selected entry of ages.
                    ages.TryGetValue( // Look up the requested key and use the success flag before reading its value.
                        component, // Supply component as input 1 to TryGetValue.
                        out int age) // Receive the age produced by TryGetValue in this scope.
                        ? age + 1 // Use this value when the preceding condition holds.
                        : 1; // Use this alternative when the preceding condition fails.
        } // Finish the current component before advancing the sequence.

        int[] expired = // Keep the expired local to the operation that uses it below.
            ages.Where( // Compute expired from the inputs supplied in the following call.
                    pair => // Supply a callback that the enclosing operation invokes with its current input.
                        pair.Value > maximumAge) // Finish passing the inputs required by this operation.
                .Select( // Project each input entry to the form consumed by the next stage.
                    pair => // Supply a callback that the enclosing operation invokes with its current input.
                        pair.Key) // Finish passing the inputs required by this operation.
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        foreach (int component in expired) // Process each component from the supplied sequence.
            ages.Remove(component); // Exclude the selected entry from the collection before later consumers inspect it.
    } // Finish the update before the next search step observes the resulting state.
} // End the scope of the members that make up CmsaMatheuristicOptimizer.
