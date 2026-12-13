using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.HyperHeuristics; // Use the common domain and low-level heuristic abstractions.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.HyperHeuristics.LateAcceptanceCrossDomainHyperHeuristic; // Keep the following types in the MetaheuristicsPlatform.Algorithms.HyperHeuristics.LateAcceptanceCrossDomainHyperHeuristic namespace.

/// <summary>Implements Late-Acceptance Cross-Domain Selection Hyper-Heuristic for the platform.</summary>
/// <remarks>Catalog applicability: Reusable cross-domain heuristic selection and adaptive operator control</remarks>
public sealed class LateAcceptanceCrossDomainHyperHeuristicOptimizer : // Keep the state and operations for LateAcceptanceCrossDomainHyperHeuristicOptimizer together.
    IHyperHeuristicOptimizer<LateAcceptanceCrossDomainHyperHeuristicParameters> // Provide the IHyperHeuristicOptimizer<LateAcceptanceCrossDomainHyperHeuristicParameters> contract through this implementation.
{ // Keep the implementation and owned state for LateAcceptanceCrossDomainHyperHeuristicOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.LateAcceptanceCrossDomainHyperHeuristic, // Set the id for later work on this path.
            Name = "Late-Acceptance Cross-Domain Selection Hyper-Heuristic", // Set the constructed object's name before using it.
            Acronym = "LA-CDHH", // Set the constructed object's acronym before using it.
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
                    LateAcceptanceCrossDomainHyperHeuristicOptimizerReferences.Primary // Set entry 0 in the ordered data supplied by this initializer.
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
        LateAcceptanceCrossDomainHyperHeuristicParameters parameters, // Algorithm-specific settings for this run.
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
        HyperHeuristicCandidate current = // Compute the incumbent solution once for the operations that follow.
            HyperHeuristicToolkit.Initialize(domain, random, ref evaluations); // Compute the incumbent solution using the operation and inputs below.
        HyperHeuristicCandidate best = // Keep the best available while comparing subsequent candidates.
            new(current.Solution.Clone(), current.Objective); // Construct the value used for the best solution retained so far before invoking its consumers.
        List<string> trace = new(parameters.MaximumIterations); // Reserve room for the recorded action trace using the configured iteration limit.
        int count = domain.Heuristics.Count; // Keep the count local to the operation that uses it below.
        double[] history = Enumerable.Repeat(HyperHeuristicToolkit.Key(current.Objective, domain.Sense), parameters.HistoryLength).ToArray(); // Keep the history local to the operation that uses it below.
        int activeHistoryLength = history.Length; // Keep the active history length local to the operation that uses it below.
        double[] scores = new double[count]; // Keep the scores local to the operation that uses it below.
        int[] lastUsed = Enumerable.Repeat(-1, count).ToArray(); // Keep the last used local to the operation that uses it below.

        for (int iteration = 0; iteration < parameters.MaximumIterations; iteration++) // Index this pass using the configured iteration limit as its boundary.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            int selected = ChoiceFunctionSelect(scores, lastUsed, iteration, parameters.ChoiceRecencyWeight, random); // Keep the selected local to the operation that uses it below.

            HyperHeuristicCandidate candidate = // Compute the candidate solution once for the operations that follow.
                HyperHeuristicToolkit.CloneAndApply( // Compute the candidate solution using the operation and inputs below.
                    domain, current, selected, random, ref evaluations); // Supply domain as input 1 to CloneAndApply.

            double reward = HyperHeuristicToolkit.Improvement(current.Objective, candidate.Objective, domain.Sense); // Keep the reward local to the operation that uses it below.
            int slot = iteration % activeHistoryLength; // Keep the slot local to the operation that uses it below.
            double candidateKey = HyperHeuristicToolkit.Key(candidate.Objective, domain.Sense); // Keep the candidate key local to the operation that uses it below.
            double currentKey = HyperHeuristicToolkit.Key(current.Objective, domain.Sense); // Keep the current key local to the operation that uses it below.
            if (LateAcceptance(candidateKey, currentKey, history[slot])) current = candidate; // Use the predicate's outcome to decide whether to enter the guarded work.
            history[slot] = HyperHeuristicToolkit.Key(current.Objective, domain.Sense); // Store this step's value in the selected entry of history.
            scores[selected] = (1.0 - parameters.LearningRate) * scores[selected] + parameters.LearningRate * reward; // Store this step's value in the selected entry of scores.
            lastUsed[selected] = iteration; // Store this step's value in the selected entry of lastUsed.

            if (HyperHeuristicToolkit.Better( // Use the predicate's outcome to decide whether to enter the guarded work.
                    current.Objective, // Use current's objective as an input to Better.
                    best.Objective, // Use best's objective as an input to Better.
                    domain.Sense)) // Pass the configured optimization direction to Better.
                best = // Update the best solution retained so far for the current search step.
                    new HyperHeuristicCandidate( // Package candidate state and its evaluation for the hyper-heuristic.
                        current.Solution.Clone(), // Capture a copy for use independently of subsequent updates.
                        current.Objective); // Read the objective value for HyperHeuristicCandidate.

            trace.Add(domain.Heuristics[selected].Id); // Retain the supplied entry in the destination collection.
        } // Finish the current indexed update before advancing iteration.

        return HyperHeuristicToolkit.Result( // Return the result of the operation configured by the following arguments.
            best, trace, evaluations, parameters.MaximumIterations, seed); // Pass the best solution retained so far to Result.
    } // End the run after its result or stopping path has been resolved.

    private static bool LateAcceptance(double candidate, double current, double historical) // Expose the result of late acceptance through the bool contract.
    { // Prepare the local state needed to produce the result of LateAcceptance.
        return candidate <= current || candidate <= historical; // Return the result of this expression to the caller.
    } // End LateAcceptance after resolving its result or failure path.
    private static int ChoiceFunctionSelect(IReadOnlyList<double> scores, IReadOnlyList<int> lastUsed, int iteration, double recency, IRandomSource random) // Expose the result of choice function select through the int contract.
    { // Prepare the local state needed to produce the result of ChoiceFunctionSelect.
        double[] values = new double[scores.Count]; // Allocate storage for the coordinate values before filling its entries.
        for (int i = 0; i < values.Length; i++) // Visit each element of values in index order.
        { // Process the current item selected by the i index.
            int age = lastUsed[i] < 0 ? iteration + 1 : iteration - lastUsed[i]; // Keep the age local to the operation that uses it below.
            values[i] = scores[i] + recency * age; // Write the indexed entry from the coordinate values into its indexed slot.
        } // Finish the current indexed update before advancing i.
        return HyperHeuristicToolkit.BestScoreIndex(values, random); // Return the result produced by BestScoreIndex directly to the caller.
    } // End ChoiceFunctionSelect after resolving its result or failure path.
} // End the scope of the members that make up LateAcceptanceCrossDomainHyperHeuristicOptimizer.
