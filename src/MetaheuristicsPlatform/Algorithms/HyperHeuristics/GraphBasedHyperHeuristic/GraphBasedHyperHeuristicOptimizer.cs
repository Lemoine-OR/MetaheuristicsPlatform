using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.HyperHeuristics; // Use the common domain and low-level heuristic abstractions.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.HyperHeuristics.GraphBasedHyperHeuristic; // Keep the following types in the MetaheuristicsPlatform.Algorithms.HyperHeuristics.GraphBasedHyperHeuristic namespace.

/// <summary>Implements Graph-Based Hyper-Heuristic for the platform.</summary>
/// <remarks>Catalog applicability: Reusable cross-domain heuristic selection and adaptive operator control</remarks>
public sealed class GraphBasedHyperHeuristicOptimizer : // Keep the state and operations for GraphBasedHyperHeuristicOptimizer together.
    IHyperHeuristicOptimizer<GraphBasedHyperHeuristicParameters> // Provide the IHyperHeuristicOptimizer<GraphBasedHyperHeuristicParameters> contract through this implementation.
{ // Keep the implementation and owned state for GraphBasedHyperHeuristicOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.GraphBasedHyperHeuristic, // Set the id for later work on this path.
            Name = "Graph-Based Hyper-Heuristic", // Set the constructed object's name before using it.
            Acronym = "GB-HH", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
            Families = // Group the implementation under the scientific families listed below.
                MetaheuristicFamily.Other | // Compute the next families from the following expression.
                MetaheuristicFamily.Hybrid, // Include hybrid search in the descriptor's family classification.
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.MemoryBased | // Advertise the algorithm's use of retained search history.
                MetaheuristicMechanism.Adaptive | // Advertise the algorithm's adaptive update mechanism.
                MetaheuristicMechanism.Hybrid, // Include this flag alongside the other capabilities described by the mask.
            SearchSpaces = // Declare the search-space representations supported by this catalog descriptor.
                SearchSpaceKind.Continuous | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Binary | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Integer | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Permutation | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Combinatorial | // Include this representation in the descriptor's supported-space mask.
                SearchSpaceKind.Mixed, // Include mixed variable representations in the supported-space mask.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
                new[] // Build the sequence from the typed elements supplied below.
                { // List the values in the order expected by the receiving operation.
                    GraphBasedHyperHeuristicOptimizerReferences.Primary // Set entry 0 in the ordered data supplied by this initializer.
                } // Keep the array entries together as one ordered input.
        }; // Complete the initialized value before exposing it to subsequent work.

/// <summary>Runs the optimizer for the supplied problem or domain.</summary>
/// <param name="domain">Domain that supplies objective evaluation and low-level heuristics.</param>
/// <param name="parameters">Algorithm-specific settings for this run.</param>
/// <param name="options">Optional common run settings, including the seed where applicable.</param>
/// <param name="cancellationToken">Token used to observe cancellation during the run.</param>
/// <returns>The result, including the outcome recorded by the implementation.</returns>
public HyperHeuristicOptimizationResult Optimize( // Runs the optimizer for the supplied problem or domain.
        IHyperHeuristicDomain domain, // Domain that supplies objective evaluation and low-level heuristics.
        GraphBasedHyperHeuristicParameters parameters, // Algorithm-specific settings for this run.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(domain); // Require a domain before obtaining its objective, operators, or representation.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        parameters.Validate(); // Reject inconsistent search settings before using them.
        HyperHeuristicToolkit.ValidateDomain(domain); // Check that the supplied domain can support low-level operator selection.

        IRandomSource random = // Resolve the random source used by the operations that follow.
            HyperHeuristicToolkit.CreateRandom(options, out ulong seed); // Compute the caller's random stream using the operation and inputs below.

        int evaluations = 0; // Start local evaluation accounting before this operation makes any objective calls.
        int count = domain.Heuristics.Count; // Keep the count local to the operation that uses it below.
        int[] permutation = Enumerable.Range(0, count).ToArray(); // Keep the permutation local to the operation that uses it below.
        Shuffle(permutation, random); // Perform the shuffle operation before continuing with this path.
        SequenceEvaluation best = // Compute the best solution retained so far once for the operations that follow.
            EvaluateHeuristicPermutation(domain, permutation, random, ref evaluations); // Compute the best solution retained so far using the operation and inputs below.
        SequenceEvaluation current = best; // Keep the current local to the operation that uses it below.
        Dictionary<string,int> tabuUntil = new(StringComparer.Ordinal); // Keep the tabu until local to the operation that uses it below.
        List<string> trace = new(); // Keep the trace local to the operation that uses it below.

        for (int iteration=0; iteration<parameters.MaximumIterations; iteration++) // Index this pass using the configured iteration limit as its boundary.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.
            SequenceEvaluation? chosen = null; // Keep the chosen local to the operation that uses it below.
            string? chosenMove = null; // Keep the chosen move local to the operation that uses it below.

            for (int trial=0; trial<Math.Max(4,count); trial++) // Process the indexed range using trial to select the current entry.
            { // Process the current item selected by the trial index.
                int i=random.NextInt32(count); // Keep the i local to the operation that uses it below.
                int j; // Reserve the local j for the value established below.
                do { j=random.NextInt32(count); } while(j==i); // Finish the current pass before deciding whether it must repeat.
                int[] candidatePermutation=(int[])permutation.Clone(); // Keep the candidate permutation local to the operation that uses it below.
                (candidatePermutation[i],candidatePermutation[j])=(candidatePermutation[j],candidatePermutation[i]); // Store the updated value for later work in this operation.
                string move=MoveKey(candidatePermutation[i],candidatePermutation[j]); // Keep the move local to the operation that uses it below.
                SequenceEvaluation candidate=EvaluateHeuristicPermutation(domain,candidatePermutation,random,ref evaluations); // Compute the candidate solution once for the operations that follow.
                bool tabu=tabuUntil.TryGetValue(move,out int until) && until>iteration; // Keep the tabu local to the operation that uses it below.
                bool aspiration=HyperHeuristicToolkit.Better(candidate.Objective,best.Objective,domain.Sense); // Keep the aspiration local to the operation that uses it below.
                if(tabu && !aspiration) continue; // Require all the stated predicates before taking this branch.
                if(chosen is null || HyperHeuristicToolkit.Better(candidate.Objective,chosen.Objective,domain.Sense)) // Take this branch when any of the stated alternatives holds.
                { chosen=candidate; chosenMove=move; } // Keep the selected candidate and the move that produced it together.
            } // Finish the current indexed update before advancing trial.

            if(chosen is null || chosenMove is null) continue; // Take this branch when any of the stated alternatives holds.
            current=chosen; // Update the incumbent solution for the current search step.
            permutation=(int[])chosen.Permutation.Clone(); // Set the permutation for later work on this path.
            tabuUntil[chosenMove]=iteration+parameters.TabuTenure; // Store this step's value in the selected entry of tabuUntil.
            if(HyperHeuristicToolkit.Better(current.Objective,best.Objective,domain.Sense)) best=current; // Use the predicate's outcome to decide whether to enter the guarded work.
            foreach(int index in permutation) trace.Add(domain.Heuristics[index].Id); // Process each index from the supplied sequence.
        } // Finish the current indexed update before advancing iteration.

        return new HyperHeuristicOptimizationResult( // Package this path's result using HyperHeuristicOptimizationResult.
            best.Solution,best.Objective,trace,evaluations,parameters.MaximumIterations,seed); // Read the solution value for HyperHeuristicOptimizationResult.
    } // End the run after its result or stopping path has been resolved.

    private static SequenceEvaluation EvaluateHeuristicPermutation( // Expose the result of evaluate heuristic permutation through the SequenceEvaluation contract.
        IHyperHeuristicDomain domain, // Receive the domain through the IHyperHeuristicDomain contract.
        IReadOnlyList<int> permutation, // Receive the permutation through the IReadOnlyList<int> contract.
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        ref int evaluations) // Allow this operation to update the objective-evaluation count in the caller.
    { // Keep the evaluation state and temporary results scoped to this call.
        IHyperHeuristicSolution solution=domain.CreateInitial(random); // Compute the solution representation once for the operations that follow.
        foreach(int index in permutation) domain.Heuristics[index].Apply(solution,random); // Process each index from the supplied sequence.
        double objective=domain.Evaluate(solution); // Compute the objective value once for the operations that follow.
        if(!double.IsFinite(objective)) throw new InvalidOperationException("Graph-based hyper-heuristic evaluation must be finite."); // Reject the invalid input or state before the remaining operation can use it.
        evaluations++; // Advance the objective-evaluation count after accounting for the current item.
        return new SequenceEvaluation(permutation.ToArray(),solution,objective); // Package this path's result using SequenceEvaluation.
    } // Finish this evaluation path before returning control to the caller.

    private static void Shuffle(Span<int> values, IRandomSource random) // Perform shuffle using the supplied inputs.
    { // Limit intermediate state for Shuffle to the current operation.
        for(int i=values.Length-1;i>0;i--) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            int j=random.NextInt32(i+1); // Keep the j local to the operation that uses it below.
            (values[i],values[j])=(values[j],values[i]); // Store the updated value for later work in this operation.
        } // Finish the current indexed update before advancing i.
    } // Return control to the caller after Shuffle completes.

    private static string MoveKey(int first,int second) // Expose the result of move key through the string contract.
    { // Prepare the local state needed to produce the result of MoveKey.
        int low=Math.Min(first,second); // Keep the low local to the operation that uses it below.
        int high=Math.Max(first,second); // Keep the high local to the operation that uses it below.
        return low.ToString(System.Globalization.CultureInfo.InvariantCulture)+":"+high.ToString(System.Globalization.CultureInfo.InvariantCulture); // Return the computed value without retaining local intermediate state.
    } // End MoveKey after resolving its result or failure path.

    private sealed class SequenceEvaluation // Keep the state and operations for SequenceEvaluation together.
    { // Keep the implementation and owned state for SequenceEvaluation within this type.
        public SequenceEvaluation(int[] permutation,IHyperHeuristicSolution solution,double objective) // Initialize a SequenceEvaluation with the state supplied by its caller.
        { // Establish the initial state of SequenceEvaluation.
            Permutation=permutation; Solution=solution.Clone(); Objective=objective; // Set the permutation for later work on this path.
        } // Complete SequenceEvaluation construction after its initialization steps.
        public int[] Permutation { get; } // Expose the permutation through this member.
        public IHyperHeuristicSolution Solution { get; } // Expose the solution through this member.
        public double Objective { get; } // Expose the objective through this member.
    } // End the scope of the members that make up SequenceEvaluation.
} // End the scope of the members that make up GraphBasedHyperHeuristicOptimizer.
