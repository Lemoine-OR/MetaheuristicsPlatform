using MetaheuristicsPlatform.Algorithms.Multiobjective.Advanced; // Bring the MetaheuristicsPlatform.Algorithms.Multiobjective.Advanced contracts into scope for this file.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Hype; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multiobjective.Hype namespace.

/// <summary>Implements HypE for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous native multiobjective Pareto optimization</remarks>
public sealed class HypeOptimizer : // Keep the state and operations for HypeOptimizer together.
    IMultiobjectiveOptimizer<HypeParameters> // Provide the IMultiobjectiveOptimizer<HypeParameters> contract through this implementation.
{ // Keep the implementation and owned state for HypeOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.Hype, // Set the id for later work on this path.
            Name = "Hypervolume Estimation Algorithm", // Set the constructed object's name before using it.
            Acronym = "HypE", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Evolutionary, // Classify the algorithm by its use of evolutionary search mechanisms.
            Mechanisms = MetaheuristicMechanism.Adaptive, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = new[] { HypeReferences.BaderZitzler2011 } // Set the constructed object's references before using it.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
    /// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
    /// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
    /// <returns>The recorded optimization outcome.</returns>
    public MultiobjectiveOptimizationResult Optimize( // Runs this optimizer for the supplied problem and algorithm configuration.
        IContinuousMultiobjectiveOptimizationProblem problem, // Problem that supplies the objective and any domain-specific constraints.
        HypeParameters parameters, // Algorithm-specific configuration for this run.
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

            AssignEstimatedHypervolumeFitness( // Perform the assign estimated hypervolume fitness operation before continuing with this path.
                population, // Supply the parent population to the evaluation operation.
                parameters.HypervolumeSamples, // Use the configured hypervolume samples for this operation.
                problem.ObjectiveSenses, // Use problem's objective senses as an input to AssignEstimatedHypervolumeFitness.
                random); // Supply the caller's random stream to the evaluation operation.

            List<MoCandidate> offspring = // Keep the offspring local to the operation that uses it below.
                new(parameters.PopulationSize); // Construct the value used for offspring before invoking its consumers.

            while (offspring.Count < // Recheck the continuation condition before performing another pass.
                   parameters.PopulationSize) // Use the configured population size on the right side of the range comparison.
            { // Perform one pass while the loop condition still permits progress.
                MoCandidate first = // Keep the first local to the operation that uses it below.
                    population[ // Provide the initial value for the first.
                        MultiobjectiveAdvancedToolkit.TournamentByFitness( // Use the value computed by TournamentByFitness as argument 1.
                            population, // Supply the parent population to the evaluation operation.
                            random, // Supply the caller's random stream to the evaluation operation.
                            smallerIsBetter: false)]; // Set the smaller is better input explicitly for TournamentByFitness.

                MoCandidate second = // Keep the second local to the operation that uses it below.
                    population[ // Provide the initial value for the second.
                        MultiobjectiveAdvancedToolkit.TournamentByFitness( // Use the value computed by TournamentByFitness as argument 1.
                            population, // Supply the parent population to the evaluation operation.
                            random, // Supply the caller's random stream to the evaluation operation.
                            smallerIsBetter: false)]; // Set the smaller is better input explicitly for TournamentByFitness.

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
                    parameters.HypervolumeSamples, // Use the configured hypervolume samples for this operation.
                    problem.ObjectiveSenses, // Use problem's objective senses as an input to EnvironmentalSelection.
                    random); // Continue sampling from the stream supplied by the caller.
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
        IReadOnlyList<MoCandidate> union, // Receive the union through the IReadOnlyList<MoCandidate> contract.
        int size, // Receive the size through the int contract.
        int samples, // Receive the samples through the int contract.
        IReadOnlyList<OptimizationSense> senses, // Carry one optimization direction per objective coordinate.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Prepare the local state needed to produce the result of EnvironmentalSelection.
        List<MoCandidate> working = // Keep the working local to the operation that uses it below.
            union // Use the result of ToList as the working for subsequent work.
                .Select(MultiobjectiveToolkit.Clone) // Project each input entry to the form consumed by the next stage.
                .ToList(); // Materialize the sequence for stable indexed access or local changes.

        while (working.Count > size) // Recheck the continuation condition before performing another pass.
        { // Perform one pass while the loop condition still permits progress.
            List<List<MoCandidate>> fronts = // Keep the fronts local to the operation that uses it below.
                MultiobjectiveToolkit.SortFronts( // Compute fronts from the inputs supplied in the following call.
                    working, // Supply working as input 1 to SortFronts.
                    senses); // Pass the directions for the objective coordinates to SortFronts.

            List<MoCandidate> last = // Keep the last local to the operation that uses it below.
                fronts[^1]; // Provide the initial value for the last.

            if (last.Count == 1) // Apply the case that requires these values to match.
            { // Apply the case selected by the size of the inputs or current state.
                working.Remove(last[0]); // Exclude the selected entry from the collection before later consumers inspect it.
                continue; // Leave this entry out of the remaining work for the current pass.
            } // Finish processing the size-dependent case.

            AssignEstimatedHypervolumeFitness( // Perform the assign estimated hypervolume fitness operation before continuing with this path.
                last, // Supply last as input 1 to AssignEstimatedHypervolumeFitness.
                samples, // Supply samples as input 2 to AssignEstimatedHypervolumeFitness.
                senses, // Supply the directions for the objective coordinates to the evaluation operation.
                random); // Supply the caller's random stream to the evaluation operation.

            MoCandidate remove = // Keep the remove local to the operation that uses it below.
                last.OrderBy( // Compute remove from the inputs supplied in the following call.
                        candidate => // Use the candidate solution supplied by the caller.
                            candidate.Fitness) // Finish passing the inputs required by this operation.
                    .First(); // Read or invoke the first member on the value produced above.

            working.Remove(remove); // Exclude the selected entry from the collection before later consumers inspect it.
        } // Return to the condition before attempting another pass.

        return working; // Pass the resulting working back to the caller.
    } // End EnvironmentalSelection after resolving its result or failure path.

    private static void AssignEstimatedHypervolumeFitness( // Perform assign estimated hypervolume fitness using the supplied inputs.
        IReadOnlyList<MoCandidate> candidates, // Receive the candidates through the IReadOnlyList<MoCandidate> contract.
        int samples, // Receive the samples through the int contract.
        IReadOnlyList<OptimizationSense> senses, // Carry one optimization direction per objective coordinate.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Limit intermediate state for AssignEstimatedHypervolumeFitness to the current operation.
        if (candidates.Count == 0) // Apply the case that requires these values to match.
            return; // Leave the operation without executing the remaining statements.

        int objectives = senses.Count; // Keep the objectives local to the operation that uses it below.
        double[] lower = // Compute the lower bound once for the operations that follow.
            Enumerable.Repeat( // Compute the lower bound using the operation and inputs below.
                double.PositiveInfinity, // Read the positive infinity value for Repeat.
                objectives) // Pass the objective coordinates to Repeat.
            .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        double[] upper = // Compute the upper bound once for the operations that follow.
            Enumerable.Repeat( // Compute the upper bound using the operation and inputs below.
                double.NegativeInfinity, // Read the negative infinity value for Repeat.
                objectives) // Pass the objective coordinates to Repeat.
            .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        double[][] points = // Keep the points local to the operation that uses it below.
            new double[candidates.Count][]; // Reserve the ordered storage for points before its entries are used.

        for (int i = 0; i < candidates.Count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            points[i] = // Store this step's value in the selected entry of points.
                new double[objectives]; // Store the updated value for later work in this operation.

            for (int objective = 0; // Index this pass using the objective coordinates as its boundary.
                 objective < objectives; // Keep this pass within the range ending at objectives.
                 objective++) // Advance the objective value after accounting for the current item.
            { // Process the current item selected by the objective index.
                double value = // Keep the value local to the operation that uses it below.
                    MultiobjectiveToolkit.Normalize( // Compute value from the inputs supplied in the following call.
                        candidates[i].Objectives[objective], // Pass the selected entry from candidates[i].Objectives to Normalize.
                        senses[objective]); // Pass the selected entry from senses to Normalize.

                points[i][objective] = value; // Store this step's value in the selected entry of points[i].
                lower[objective] = // Write the indexed entry from the lower bound into its indexed slot.
                    Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                        lower[objective], // Use this as the first value in the min comparison.
                        value); // Compare against this second value before choosing the min.

                upper[objective] = // Write the indexed entry from the upper bound into its indexed slot.
                    Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                        upper[objective], // Use this as the first value in the max comparison.
                        value); // Compare against this second value before choosing the max.
            } // Finish the current indexed update before advancing objective.
        } // Finish the current indexed update before advancing i.

        for (int objective = 0; // Index this pass using the objective coordinates as its boundary.
             objective < objectives; // Keep this pass within the range ending at objectives.
             objective++) // Advance the objective value after accounting for the current item.
        { // Process the current item selected by the objective index.
            double span = // Keep the span local to the operation that uses it below.
                upper[objective] - // Use the indexed entry from the upper bound as the starting value of the difference.
                lower[objective]; // Use the indexed entry from the lower bound as the reference being subtracted.

            upper[objective] += // Accumulate this contribution in the indexed entry from the upper bound.
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    1e-9, // Use this as the first value in the max comparison.
                    0.1 * // Compare against this second value before choosing the max.
                    Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                        span, // Use this as the first value in the max comparison.
                        1e-9)); // Compare against this second value before choosing the max.
        } // Finish the current indexed update before advancing objective.

        double[] contribution = // Keep the contribution local to the operation that uses it below.
            new double[candidates.Count]; // Reserve the ordered storage for contribution before its entries are used.

        double[] sample = // Keep the sample local to the operation that uses it below.
            new double[objectives]; // Reserve the ordered storage for sample before its entries are used.

        int[] dominators = new int[points.Length]; // Keep the dominators local to the operation that uses it below.

        for (int draw = 0; draw < samples; draw++) // Process the indexed range using draw to select the current entry.
        { // Process the current item selected by the draw index.
            for (int objective = 0; // Index this pass using the objective coordinates as its boundary.
                 objective < objectives; // Keep this pass within the range ending at objectives.
                 objective++) // Advance the objective value after accounting for the current item.
                sample[objective] = // Store this step's value in the selected entry of sample.
                    lower[objective] + // Include the indexed entry from the lower bound as an additive contribution.
                    ( // Use this value as a factor in the product.
                        upper[objective] - // Use the indexed entry from the upper bound as the starting value of the difference.
                        lower[objective]) * // Use the indexed entry from the lower bound as the reference being subtracted.
                    random.NextDouble(); // Draw the stochastic input from the current random source.

            int dominatorCount = 0; // Track the dominator count separately from the candidate data.

            for (int i = 0; i < points.Length; i++) // Visit each element of points in index order.
            { // Process the current item selected by the i index.
                bool dominates = true; // Keep the dominates local to the operation that uses it below.

                for (int objective = 0; // Index this pass using the objective coordinates as its boundary.
                     objective < objectives; // Keep this pass within the range ending at objectives.
                     objective++) // Advance the objective value after accounting for the current item.
                    if (points[i][objective] > // Enter this case when the value reaches the upper side of the comparison boundary.
                        sample[objective]) // Use this value on the right side of the range comparison.
                    { // Keep the work that depends on this condition within the guarded path.
                        dominates = false; // Set the dominates for later work on this path.
                        break; // End the current traversal once this branch establishes its outcome.
                    } // Rejoin the enclosing operation after handling this condition.

                if (dominates) // Use the dominates flag to select this path.
                    dominators[dominatorCount++] = i; // Store this step's value in the selected entry of dominators.
            } // Finish the current indexed update before advancing i.

            if (dominatorCount == 0) // Apply the case that requires these values to match.
                continue; // Leave this entry out of the remaining work for the current pass.

            double credit = // Keep the credit local to the operation that uses it below.
                1.0 / // Use this value as the numerator.
                dominatorCount; // Use this denominator to scale the numerator.

            for (int i = 0; i < dominatorCount; i++) // Process the indexed range using i to select the current entry.
                contribution[dominators[i]] += credit; // Accumulate the contribution in the selected entry of contribution.
        } // Finish the current indexed update before advancing draw.

        for (int i = 0; i < candidates.Count; i++) // Process the indexed range using i to select the current entry.
            candidates[i].Fitness = // Update the fitness on the existing instance.
                contribution[i] / // Use this value as the numerator.
                samples; // Use this denominator to scale the numerator.
    } // Return control to the caller after AssignEstimatedHypervolumeFitness completes.
} // End the scope of the members that make up HypeOptimizer.
