using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.HyperHeuristics; // Use the common domain and low-level heuristic abstractions.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.HyperHeuristics.ReinforcementLearningGreatDelugeHyperHeuristic; // Keep the following types in the MetaheuristicsPlatform.Algorithms.HyperHeuristics.ReinforcementLearningGreatDelugeHyperHeuristic namespace.

/// <summary>Implements Reinforcement Learning Great-Deluge Hyper-Heuristic for the platform.</summary>
/// <remarks>Catalog applicability: Reusable cross-domain heuristic selection and adaptive operator control</remarks>
public sealed class ReinforcementLearningGreatDelugeHyperHeuristicOptimizer : // Keep the state and operations for ReinforcementLearningGreatDelugeHyperHeuristicOptimizer together.
    IHyperHeuristicOptimizer<ReinforcementLearningGreatDelugeHyperHeuristicParameters> // Provide the IHyperHeuristicOptimizer<ReinforcementLearningGreatDelugeHyperHeuristicParameters> contract through this implementation.
{ // Keep the implementation and owned state for ReinforcementLearningGreatDelugeHyperHeuristicOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.ReinforcementLearningGreatDelugeHyperHeuristic, // Set the id for later work on this path.
            Name = "Reinforcement Learning Great-Deluge Hyper-Heuristic", // Set the constructed object's name before using it.
            Acronym = "RL-GD-HH", // Set the constructed object's acronym before using it.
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
                    ReinforcementLearningGreatDelugeHyperHeuristicOptimizerReferences.Primary // Set entry 0 in the ordered data supplied by this initializer.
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
        ReinforcementLearningGreatDelugeHyperHeuristicParameters parameters, // Algorithm-specific settings for this run.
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
        double[] utility = new double[count]; // Keep the utility local to the operation that uses it below.
        double waterLevel = HyperHeuristicToolkit.Key(current.Objective, domain.Sense); // Keep the water level local to the operation that uses it below.
        double rain = parameters.RainSpeed * Math.Max(1.0, Math.Abs(waterLevel)); // Keep the rain local to the operation that uses it below.

        for (int iteration = 0; iteration < parameters.MaximumIterations; iteration++) // Index this pass using the configured iteration limit as its boundary.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            int selected = SelectReinforcementHeuristic(utility, parameters.Exploration, random); // Keep the selected local to the operation that uses it below.

            HyperHeuristicCandidate candidate = // Compute the candidate solution once for the operations that follow.
                HyperHeuristicToolkit.CloneAndApply( // Compute the candidate solution using the operation and inputs below.
                    domain, current, selected, random, ref evaluations); // Supply domain as input 1 to CloneAndApply.

            double signed = HyperHeuristicToolkit.SignedImprovement(current.Objective, candidate.Objective, domain.Sense); // Keep the signed local to the operation that uses it below.
            utility[selected] = (1.0 - parameters.LearningRate) * utility[selected] + parameters.LearningRate * signed; // Store this step's value in the selected entry of utility.
            double candidateKey = HyperHeuristicToolkit.Key(candidate.Objective, domain.Sense); // Keep the candidate key local to the operation that uses it below.
            double currentKey = HyperHeuristicToolkit.Key(current.Objective, domain.Sense); // Keep the current key local to the operation that uses it below.
            if (GreatDelugeAccept(candidateKey, currentKey, waterLevel)) current = candidate; // Use the predicate's outcome to decide whether to enter the guarded work.
            waterLevel -= rain; // Remove this contribution from the water level.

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

    private static int SelectReinforcementHeuristic(IReadOnlyList<double> utility, double exploration, IRandomSource random) // Expose the result of select reinforcement heuristic through the int contract.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        if (random.NextDouble() < Math.Min(1.0, exploration)) return random.NextInt32(utility.Count); // Enter this case when the value reaches the lower side of the comparison boundary.
        return HyperHeuristicToolkit.BestScoreIndex(utility, random); // Return the result produced by BestScoreIndex directly to the caller.
    } // Return the selected item or outcome before the caller applies the next update.

    private static bool GreatDelugeAccept(double candidate, double current, double level) // Expose the result of great deluge accept through the bool contract.
    { // Prepare the local state needed to produce the result of GreatDelugeAccept.
        return candidate <= current || candidate <= level; // Return the result of this expression to the caller.
    } // End GreatDelugeAccept after resolving its result or failure path.
} // End the scope of the members that make up ReinforcementLearningGreatDelugeHyperHeuristicOptimizer.
