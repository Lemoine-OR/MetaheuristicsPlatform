using MetaheuristicsPlatform.Algorithms.Multiobjective.Advanced; // Bring the MetaheuristicsPlatform.Algorithms.Multiobjective.Advanced contracts into scope for this file.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Knea; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multiobjective.Knea namespace.

/// <summary>Implements Knee Point Driven Evolutionary Algorithm for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous native multiobjective Pareto optimization</remarks>
public sealed class KneaOptimizer : // Keep the state and operations for KneaOptimizer together.
    IMultiobjectiveOptimizer<KneaParameters> // Provide the IMultiobjectiveOptimizer<KneaParameters> contract through this implementation.
{ // Keep the implementation and owned state for KneaOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.Knea, // Set the id for later work on this path.
            Name = "Knee Point Driven Evolutionary Algorithm", // Set the constructed object's name before using it.
            Acronym = "KnEA", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Evolutionary, // Classify the algorithm by its use of evolutionary search mechanisms.
            Mechanisms = MetaheuristicMechanism.Adaptive, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = new[] { KneaReferences.ZhangTianJin2015 } // Set the constructed object's references before using it.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
    /// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
    /// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
    /// <returns>The recorded optimization outcome.</returns>
    public MultiobjectiveOptimizationResult Optimize( // Runs this optimizer for the supplied problem and algorithm configuration.
        IContinuousMultiobjectiveOptimizationProblem problem, // Problem that supplies the objective and any domain-specific constraints.
        KneaParameters parameters, // Algorithm-specific configuration for this run.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        parameters.Validate(); // Reject inconsistent search settings before using them.

        IRandomSource random = // Resolve the random source used by the operations that follow.
            MultiobjectiveToolkit.CreateRandom( // Compute the caller's random stream using the operation and inputs below.
                options, // Use the configured execution controls when building the requested state or component.
                out ulong seed); // Receive the seed produced by CreateRandom in this scope.

        int evaluations = 0; // Start local evaluation accounting before this operation makes any objective calls.

        List<MoCandidate> population = // Compute the parent population once for the operations that follow.
            MultiobjectiveToolkit.Initialize( // Compute the parent population using the operation and inputs below.
                problem, // Provide the objective and representation used to prepare the algorithm state.
                parameters.PopulationSize, // Use the configured population size when building the requested state or component.
                random, // Use the caller's random stream when building the requested state or component.
                ref evaluations); // Use the objective-evaluation count when building the requested state or component.

        double mutationProbability = // Resolve how often the mutation step should act on eligible candidates.
            parameters.MutationProbability < 0 // Resolve mutation probability using the condition that selects the appropriate value.
                ? 1.0 / problem.SearchSpace.Dimension // Use this value when the preceding condition holds.
                : parameters.MutationProbability; // Use this alternative when the preceding condition fails.

        for (int generation = 0; // Index this pass using the configured generation limit as its boundary.
             generation < parameters.MaximumGenerations; // Keep this pass within the range ending at parameters.MaximumGenerations.
             generation++) // Advance the current generation index after accounting for the current item.
        { // Process the current item selected by the generation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            AssignKneeFitness( // Perform the assign knee fitness operation before continuing with this path.
                population, // Supply the parent population to the evaluation operation.
                parameters.KneeNeighbors, // Use the configured knee neighbors for this operation.
                parameters.KneePreference, // Use the configured knee preference for this operation.
                problem.ObjectiveSenses); // Compare each objective in the direction specified by the problem.

            List<MoCandidate> offspring = // Keep the offspring local to the operation that uses it below.
                new(parameters.PopulationSize); // Construct the value used for offspring before invoking its consumers.

            while (offspring.Count < // Recheck the continuation condition before performing another pass.
                   parameters.PopulationSize) // Use the configured population size on the right side of the range comparison.
            { // Perform one pass while the loop condition still permits progress.
                MoCandidate first = // Keep the first local to the operation that uses it below.
                    population[ // Provide the initial value for the first.
                        MultiobjectiveAdvancedToolkit.TournamentByFitness( // Use the value computed by TournamentByFitness as argument 1.
                            population, // Supply the parent population to the evaluation operation.
                            random)]; // Supply the caller's random stream to the evaluation operation.

                MoCandidate second = // Keep the second local to the operation that uses it below.
                    population[ // Provide the initial value for the second.
                        MultiobjectiveAdvancedToolkit.TournamentByFitness( // Use the value computed by TournamentByFitness as argument 1.
                            population, // Supply the parent population to the evaluation operation.
                            random)]; // Supply the caller's random stream to the evaluation operation.

                double[] child = // Keep the child local to the operation that uses it below.
                    MultiobjectiveToolkit.SbxChild( // Compute child from the inputs supplied in the following call.
                        first.Position, // Use first's position as an input to SbxChild.
                        second.Position, // Use second's position as an input to SbxChild.
                        problem.SearchSpace, // Use the representation and bounds attached to this problem instance.
                        random, // Pass the caller's random stream to SbxChild.
                        parameters.CrossoverProbability, // Use the configured crossover probability for this operation.
                        parameters.DistributionIndex); // Use the configured distribution index for this operation.

                MultiobjectiveToolkit.PolynomialMutate( // Perturb the offspring using the bounded polynomial mutation operator.
                    child, // Supply child as input 1 to PolynomialMutate.
                    problem.SearchSpace, // Use the representation and bounds attached to this problem instance.
                    random, // Pass the caller's random stream to PolynomialMutate.
                    mutationProbability, // Supply mutationProbability as input 4 to PolynomialMutate.
                    parameters.DistributionIndex); // Use the configured distribution index for this operation.

                problem.SearchSpace.Clamp(child); // Project the offspring coordinates back into the allowed representation.

                offspring.Add( // Retain the supplied entry in the destination collection.
                    MultiobjectiveToolkit.Evaluate( // Use the value computed by Evaluate as an input to Add.
                        problem, // Supply the problem definition to the evaluation operation.
                        child, // Supply child as input 2 to Evaluate.
                        ref evaluations)); // Supply the objective-evaluation count to the evaluation operation.
            } // Return to the condition before attempting another pass.

            List<MoCandidate> union = // Keep the union local to the operation that uses it below.
                new(population.Count + offspring.Count); // Construct the value used for union before invoking its consumers.

            union.AddRange(population); // Append the supplied group of entries in one operation.
            union.AddRange(offspring); // Append the supplied group of entries in one operation.

            population = // Update the parent population for the current search step.
                EnvironmentalSelection( // Use the result of EnvironmentalSelection to refresh the population.
                    union, // Supply union as input 1 to EnvironmentalSelection.
                    parameters.PopulationSize, // Use the configured population size when determining the next selection.
                    parameters.KneeNeighbors, // Use the configured knee neighbors for this operation.
                    parameters.KneePreference, // Use the configured knee preference for this operation.
                    problem.ObjectiveSenses); // Compare each objective in the direction specified by the problem.
        } // Finish the current indexed update before advancing generation.

        return new MultiobjectiveOptimizationResult( // Package this path's result using MultiobjectiveOptimizationResult.
            MultiobjectiveToolkit.ResultFront( // Use the value computed by ResultFront as an input to MultiobjectiveOptimizationResult.
                population, // Pass the parent population to ResultFront.
                problem.ObjectiveSenses), // Use problem's objective senses as an input to ResultFront.
            evaluations, // Pass the objective-evaluation count to MultiobjectiveOptimizationResult.
            parameters.MaximumGenerations, // Pass the configured generation limit to MultiobjectiveOptimizationResult.
            seed); // Pass the seed controlling the stochastic sequence to MultiobjectiveOptimizationResult.
    } // End the run after its result or stopping path has been resolved.

    private static List<MoCandidate> EnvironmentalSelection( // Expose the result of environmental selection through the List<MoCandidate> contract.
        IReadOnlyList<MoCandidate> candidates, // Receive the candidates through the IReadOnlyList<MoCandidate> contract.
        int size, // Receive the size through the int contract.
        int neighbors, // Receive the neighbors through the int contract.
        double preference, // Receive the preference through the double contract.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Prepare the local state needed to produce the result of EnvironmentalSelection.
        List<List<MoCandidate>> fronts = // Keep the fronts local to the operation that uses it below.
            MultiobjectiveToolkit.SortFronts( // Compute fronts from the inputs supplied in the following call.
                candidates, // Supply candidates as input 1 to SortFronts.
                senses); // Pass the directions for the objective coordinates to SortFronts.

        List<MoCandidate> selected = new(size); // Keep the selected local to the operation that uses it below.

        foreach (List<MoCandidate> front in fronts) // Process each front from the supplied sequence.
        { // Handle the current front from the input sequence.
            if (selected.Count + front.Count <= size) // Enter this case when the value reaches the lower side of the comparison boundary.
            { // Apply the case selected by the size of the inputs or current state.
                selected.AddRange(front); // Append the supplied group of entries in one operation.
                continue; // Leave this entry out of the remaining work for the current pass.
            } // Finish processing the size-dependent case.

            AssignKneeFitness( // Perform the assign knee fitness operation before continuing with this path.
                front, // Supply front as input 1 to AssignKneeFitness.
                neighbors, // Supply neighbors as input 2 to AssignKneeFitness.
                preference, // Supply preference as input 3 to AssignKneeFitness.
                senses); // Supply the directions for the objective coordinates to the evaluation operation.

            selected.AddRange( // Append the supplied group of entries in one operation.
                front // Use the value computed by Take as an input to AddRange.
                    .OrderBy(candidate => candidate.Fitness) // Apply the stated ordering key to the sequence.
                    .ThenByDescending(candidate => candidate.Crowding) // Read or invoke the then by descending member on the value produced above.
                    .Take(size - selected.Count)); // Restrict the sequence to the requested number of leading entries.

            break; // Leave the current loop or selector after resolving this case.
        } // Finish the current front before advancing the sequence.

        return selected // Return the result produced by ToList directly to the caller.
            .Select(MultiobjectiveToolkit.Clone) // Project each input entry to the form consumed by the next stage.
            .ToList(); // Materialize the sequence for stable indexed access or local changes.
    } // End EnvironmentalSelection after resolving its result or failure path.

    private static void AssignKneeFitness( // Perform assign knee fitness using the supplied inputs.
        IReadOnlyList<MoCandidate> candidates, // Receive the candidates through the IReadOnlyList<MoCandidate> contract.
        int neighbors, // Receive the neighbors through the int contract.
        double preference, // Receive the preference through the double contract.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Limit intermediate state for AssignKneeFitness to the current operation.
        MultiobjectiveToolkit.SortFronts( // Perform the sort fronts operation before continuing with this path.
            candidates, // Supply candidates as input 1 to SortFronts.
            senses); // Pass the directions for the objective coordinates to SortFronts.

        double[][] normalized = // Keep the normalized local to the operation that uses it below.
            candidates // Use the result of ToArray as the normalized for subsequent work.
                .Select( // Project each input entry to the form consumed by the next stage.
                    candidate => // Use the candidate solution supplied by the caller.
                        MultiobjectiveAdvancedToolkit.NormalizeObjectives( // Supply the final input to NormalizeObjectives before using its outcome.
                            candidate, // Pass the candidate solution to NormalizeObjectives.
                            candidates, // Supply candidates as input 2 to NormalizeObjectives.
                            senses)) // Pass the directions for the objective coordinates to NormalizeObjectives.
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        for (int i = 0; i < candidates.Count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            double convergence = // Keep the convergence local to the operation that uses it below.
                normalized[i].Sum(); // Use the result of Sum as the convergence for subsequent work.

            int neighborCount = // Track the neighbor count separately from the candidate data.
                Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                    neighbors, // Use this as the first value in the min comparison.
                    Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                        candidates.Count - 1, // Use this as the first value in the max comparison.
                        0)); // Compare against this second value before choosing the max.

            int[] nearest = // Keep the nearest local to the operation that uses it below.
                Enumerable.Range(0, candidates.Count) // Use the result of ToArray as the nearest for subsequent work.
                    .Where(index => index != i) // Keep only entries that satisfy the specified predicate.
                    .OrderBy( // Apply the stated ordering key to the sequence.
                        index => // Supply a callback that the enclosing operation invokes with its current input.
                            Euclidean( // Supply the final input to Euclidean before using its outcome.
                                normalized[i], // Pass the selected entry from normalized to Euclidean.
                                normalized[index])) // Pass the selected entry from normalized to Euclidean.
                    .Take(neighborCount) // Restrict the sequence to the requested number of leading entries.
                    .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

            bool knee = // Keep the knee local to the operation that uses it below.
                nearest.Length > 0; // Provide the initial value for the knee.

            double localGain = 0.0; // Keep the local gain local to the operation that uses it below.

            foreach (int neighbor in nearest) // Process each neighbor from the supplied sequence.
            { // Handle the current neighbor from the input sequence.
                double neighborConvergence = // Keep the neighbor convergence local to the operation that uses it below.
                    normalized[neighbor].Sum(); // Use the result of Sum as the neighbor convergence for subsequent work.

                if (convergence > // Enter this case when the value reaches the upper side of the comparison boundary.
                    neighborConvergence) // Use the neighbor convergence on the right side of the range comparison.
                    knee = false; // Set the knee for later work on this path.

                localGain += // Accumulate this contribution in the local gain.
                    Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                        0.0, // Use this as the first value in the max comparison.
                        neighborConvergence - // Compare against this second value before choosing the max.
                        convergence); // Subtract the convergence from the first term.
            } // Finish the current neighbor before advancing the sequence.

            localGain /= // Normalize the local gain by this divisor.
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    nearest.Length, // Use this as the first value in the max comparison.
                    1); // Compare against this second value before choosing the max.

            double kneeBonus = // Keep the knee bonus local to the operation that uses it below.
                knee // Resolve knee bonus using the condition that selects the appropriate value.
                    ? 1.0 + localGain // Use this value when the preceding condition holds.
                    : 0.0; // Use this alternative when the preceding condition fails.

            candidates[i].Fitness = // Update the fitness on the existing instance.
                candidates[i].Rank + // Include this value in the accumulated sum.
                (1.0 - preference) * // Use this value as a factor in the product.
                convergence - // Use the convergence as a factor in the product.
                preference * // Use the preference as a factor in the product.
                kneeBonus; // Use the knee bonus as a factor in the product.
        } // Finish the current indexed update before advancing i.
    } // Return control to the caller after AssignKneeFitness completes.

    private static double Euclidean( // Expose the result of euclidean through the double contract.
        ReadOnlySpan<double> first, // Receive the first through the ReadOnlySpan<double> contract.
        ReadOnlySpan<double> second) // Receive the second through the ReadOnlySpan<double> contract.
    { // Prepare the local state needed to produce the result of Euclidean.
        double sum = 0.0; // Initialize the running sum before accumulating contributions.

        for (int i = 0; i < first.Length; i++) // Visit each element of first in index order.
        { // Process the current item selected by the i index.
            double delta = first[i] - second[i]; // Keep the delta local to the operation that uses it below.
            sum += delta * delta; // Accumulate this contribution in the running sum.
        } // Finish the current indexed update before advancing i.

        return Math.Sqrt(sum); // Return the result produced by Sqrt directly to the caller.
    } // End Euclidean after resolving its result or failure path.
} // End the scope of the members that make up KneaOptimizer.
