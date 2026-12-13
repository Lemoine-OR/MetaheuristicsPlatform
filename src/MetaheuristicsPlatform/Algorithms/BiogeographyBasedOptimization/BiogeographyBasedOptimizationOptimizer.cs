using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.BiogeographyBasedOptimization; // Keep the following types in the MetaheuristicsPlatform.Algorithms.BiogeographyBasedOptimization namespace.

/// <summary>Implements Biogeography-Based Optimization for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous derivative-free optimization using rank-based immigration, emigration, mutation and elitism</remarks>
public sealed class BiogeographyBasedOptimizationOptimizer : // Keep the state and operations for BiogeographyBasedOptimizationOptimizer together.
    IMetaheuristic<double[], BiogeographyBasedOptimizationParameters> // Provide the IMetaheuristic<double[], BiogeographyBasedOptimizationParameters> contract through this implementation.
{ // Keep the implementation and owned state for BiogeographyBasedOptimizationOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.BiogeographyBasedOptimization, // Set the id for later work on this path.
            Name = "Biogeography-Based Optimization", // Set the constructed object's name before using it.
            Acronym = "BBO", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Evolutionary, // Classify the algorithm by its use of evolutionary search mechanisms.
            Mechanisms = MetaheuristicMechanism.EvolutionaryOperators, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = [BiogeographyBasedOptimizationReferences.Simon2008] // Set the constructed object's references before using it.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public BiogeographyBasedOptimizationParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

    /// <summary>Runs this optimizer against the supplied problem using the configured search and stopping policies.</summary>
    /// <param name="problem">Problem that supplies the objective and its optimization direction.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="solutionCloner">Cloner used to capture independent solution snapshots.</param>
    /// <param name="stoppingCriterion">Criterion evaluated at the checkpoints defined by the implementation.</param>
    /// <param name="options">Optional run-wide settings such as the random seed.</param>
    /// <param name="callback">Optional observer of the optimization lifecycle.</param>
    /// <param name="cancellationToken">Token the run can observe when cancellation is requested.</param>
    /// <returns>The optimization result, including the best solution tracked by the run.</returns>
    public OptimizationResult<double[]> Optimize( // Start the platform lifecycle with the problem and policies chosen by the caller.
        IOptimizationProblem<double[]> problem, // Problem that supplies the objective and its optimization direction.
        BiogeographyBasedOptimizationParameters parameters, // Algorithm-specific configuration for this run.
        ISolutionCloner<double[]> solutionCloner, // Cloner used to capture independent solution snapshots.
        IStoppingCriterion stoppingCriterion, // Receive the policy that decides when to stop at a checkpoint.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        IOptimizationCallback<double[]>? callback = null, // Optional observer of the optimization lifecycle.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.
        ArgumentNullException.ThrowIfNull(stoppingCriterion); // Require the policy that controls termination at search checkpoints.
        parameters.Validate(); // Reject inconsistent search settings before using them.

        if (problem is not ISpanContinuousOptimizationProblem continuousProblem) // Require the bounded continuous span contract before using its representation-specific path.
            throw new NotSupportedException("BBO requires ISpanContinuousOptimizationProblem."); // Stop this path and report the exception instead of returning a partial result.

        IBoundedContinuousSearchSpace searchSpace = continuousProblem.SearchSpace; // Use the checked continuous problem's search space for coordinate operations.
        int dimension = searchSpace.Dimension; // Use the representation's dimension to keep candidate storage aligned with the bounds.
        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
            throw new InvalidOperationException("BBO requires a positive dimension."); // Stop this path and report the exception instead of returning a partial result.

        int n = parameters.PopulationSize; // Keep the n local to the operation that uses it below.
        double[][] population = new double[n][]; // Allocate storage for the parent population before filling its entries.
        double[] objectives = new double[n]; // Allocate storage for the objective coordinates before filling its entries.
        for (int i = 0; i < n; i++) // Process all n indexed items in order.
            population[i] = new double[dimension]; // Write the indexed entry from the parent population into its indexed slot.

        var context = new OptimizationContext<double[]>( // Keep the context local to the operation that uses it below.
            Descriptor, problem, solutionCloner, stoppingCriterion, // Supply Descriptor as input 1 to OptimizationContext<double[]>.
            options, callback, cancellationToken); // Pass the configured execution controls to OptimizationContext<double[]>.

        var state = new BiogeographyBasedOptimizationState( // Keep the state local to the operation that uses it below.
            0, BiogeographyBasedOptimizationPhase.Initialization, // Supply this fixed value at argument 1 of BiogeographyBasedOptimizationState.
            n, 0, 0, null); // Carry the computed n into BiogeographyBasedOptimizationState.

        context.Start(state); // Publish the initial state before advancing the search.

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            searchSpace.Sample(context.Random, population[i]); // Perform the sample operation before continuing with this path.
            objectives[i] = context.Evaluate(population[i], state); // Write the indexed entry from the objective coordinates into its indexed slot.
            RequireFinite(objectives[i]); // Validate the current objective before it can affect ranking or selection.

            StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
        } // Finish the current indexed update before advancing i.

        double[] speciesProbabilities = // Keep the species probabilities local to the operation that uses it below.
            BuildEquilibriumSpeciesProbabilities( // Compute species probabilities from the inputs supplied in the following call.
                n, // Supply n as input 1 to BuildEquilibriumSpeciesProbabilities.
                parameters.MaximumImmigrationRate, // Use the configured maximum immigration rate for this operation.
                parameters.MaximumEmigrationRate); // Use the configured maximum emigration rate for this operation.

        int migrationEvents = 0; // Keep the migration events local to the operation that uses it below.
        int mutationEvents = 0; // Keep the mutation events local to the operation that uses it below.
        double[] mutationScratch = new double[dimension]; // Keep the mutation scratch local to the operation that uses it below.

        for (int iteration = 1; // Index this pass using the configured iteration limit as its boundary.
             iteration <= parameters.MaximumIterations; // Keep this pass within the range ending at parameters.MaximumIterations.
             iteration++) // Advance the current iteration index after accounting for the current item.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            int[] order = Rank(objectives, problem.Sense); // Keep the order local to the operation that uses it below.
            int[] speciesByHabitat = new int[n]; // Keep the species by habitat local to the operation that uses it below.

            for (int rank = 0; rank < n; rank++) // Process the indexed range using rank to select the current entry.
                speciesByHabitat[order[rank]] = n - 1 - rank; // Store this step's value in the selected entry of speciesByHabitat.

            double[][] sourcePopulation = ClonePopulation(population); // Keep the source population local to the operation that uses it below.
            double[] emigrationWeights = new double[n]; // Keep the emigration weights local to the operation that uses it below.

            for (int i = 0; i < n; i++) // Process all n indexed items in order.
            { // Process the current item selected by the i index.
                int species = speciesByHabitat[i]; // Keep the species local to the operation that uses it below.
                emigrationWeights[i] = // Store this step's value in the selected entry of emigrationWeights.
                    parameters.MaximumEmigrationRate * // Use this value as a factor in the product.
                    species / // Use the species as a factor in the product.
                    (n - 1.0); // Use this denominator to scale the numerator.
            } // Finish the current indexed update before advancing i.

            double pMax = speciesProbabilities.Max(); // Keep the p max local to the operation that uses it below.

            state = new BiogeographyBasedOptimizationState( // Update the current algorithm state for the current search step.
                iteration - 1, // Pass the difference of these values to BiogeographyBasedOptimizationState.
                BiogeographyBasedOptimizationPhase.Search, // Read the search value for BiogeographyBasedOptimizationState.
                n, // Carry the computed n into BiogeographyBasedOptimizationState.
                migrationEvents, // Carry the computed migration events into BiogeographyBasedOptimizationState.
                mutationEvents, // Carry the computed mutation events into BiogeographyBasedOptimizationState.
                BestObjective(objectives, problem.Sense)); // Use the value computed by BestObjective as an input to BiogeographyBasedOptimizationState.

            for (int i = 0; i < n; i++) // Process all n indexed items in order.
            { // Process the current item selected by the i index.
                bool elite = false; // Keep the elite local to the operation that uses it below.

                for (int rank = 0; // Process the indexed range using rank to select the current entry.
                     rank < parameters.EliteCount; // Keep this pass within the range ending at parameters.EliteCount.
                     rank++) // Advance the traversal index only after processing the current entry.
                { // Process the current item selected by the rank index.
                    if (order[rank] == i) // Apply the case that requires these values to match.
                    { // Keep the work that depends on this condition within the guarded path.
                        elite = true; // Set the elite for later work on this path.
                        break; // End the current traversal once this branch establishes its outcome.
                    } // Rejoin the enclosing operation after handling this condition.
                } // Finish the current indexed update before advancing rank.

                if (elite) // Use the elite flag to select this path.
                    continue; // Leave this entry out of the remaining work for the current pass.

                int species = speciesByHabitat[i]; // Keep the species local to the operation that uses it below.

                double immigrationRate = // Keep the immigration rate local to the operation that uses it below.
                    parameters.MaximumImmigrationRate * // Use this value as a factor in the product.
                    (1.0 - species / (n - 1.0)); // Use this value as a factor in the product.

                for (int d = 0; d < dimension; d++) // Visit each decision coordinate in representation order.
                { // Process the current item selected by the d index.
                    if (context.Random.NextDouble() < immigrationRate) // Enter this case when the value reaches the lower side of the comparison boundary.
                    { // Keep the work that depends on this condition within the guarded path.
                        int source = // Keep the source local to the operation that uses it below.
                            Roulette( // Compute source from the inputs supplied in the following call.
                                emigrationWeights, // Supply emigrationWeights as input 1 to Roulette.
                                context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                                i); // Supply i as input 3 to Roulette.

                        population[i][d] = // Load the indexed entry from the indexed entry from the parent population from the selected buffer position.
                            sourcePopulation[source][d]; // Read the selected indexed value into the selected buffer entry.

                        migrationEvents++; // Advance the migration events after processing the current value.
                    } // Rejoin the enclosing operation after handling this condition.

                    double mutationRate = // Keep the mutation rate local to the operation that uses it below.
                        parameters.MaximumMutationRate * // Use this value as a factor in the product.
                        (1.0 - speciesProbabilities[species] / pMax); // Use this value as a factor in the product.

                    if (context.Random.NextDouble() < mutationRate) // Enter this case when the value reaches the lower side of the comparison boundary.
                    { // Keep the work that depends on this condition within the guarded path.
                        searchSpace.Sample( // Sample an initial candidate using the configured representation and bounds.
                            context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                            mutationScratch); // Supply mutationScratch as input 2 to Sample.

                        population[i][d] = // Load the indexed entry from the indexed entry from the parent population from the selected buffer position.
                            mutationScratch[d]; // Read the selected indexed value into the selected buffer entry.

                        mutationEvents++; // Advance the mutation events after processing the current value.
                    } // Rejoin the enclosing operation after handling this condition.
                } // Finish the current indexed update before advancing d.

                searchSpace.Clamp(population[i].AsSpan()); // Perform the clamp operation before continuing with this path.

                objectives[i] = // Write the indexed entry from the objective coordinates into its indexed slot.
                    context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                        population[i], // Supply the indexed entry from the parent population to the evaluation operation.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.

                RequireFinite(objectives[i]); // Validate the current objective before it can affect ranking or selection.

                state = state with // Update the current algorithm state for the current search step.
                { // Select the fields overridden in the next snapshot.
                    MigrationEvents = migrationEvents, // Set the constructed object's migration events before using it.
                    MutationEvents = mutationEvents // Set the constructed object's mutation events before using it.
                }; // Complete the initialized value before exposing it to subsequent work.

                StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
                    context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
            } // Finish the current indexed update before advancing i.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                new BiogeographyBasedOptimizationState( // Use this value for the state update.
                    iteration, // Capture the current iteration index in the state snapshot.
                    BiogeographyBasedOptimizationPhase.CompletedIteration, // Read the completed iteration value for BiogeographyBasedOptimizationState.
                    n, // Carry the computed n into BiogeographyBasedOptimizationState.
                    migrationEvents, // Carry the computed migration events into BiogeographyBasedOptimizationState.
                    mutationEvents, // Carry the computed mutation events into BiogeographyBasedOptimizationState.
                    BestObjective(objectives, problem.Sense)); // Use the value computed by BestObjective as an input to BiogeographyBasedOptimizationState.

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                state.IterationBestFitness, // Use state's iteration best fitness as an input to CompleteIteration.
                state); // Publish the algorithm-specific state after completing this iteration.

            StoppingDecision iterationStop = // Keep the iteration stop local to the operation that uses it below.
                context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

            if (iterationStop.ShouldStop) // Honor the stopping decision before starting another iteration.
                return context.Complete(iterationStop, state); // Finalize optimization through the shared context so its accounting is retained.
        } // Finish the current indexed update before advancing iteration.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                "MaximumBboIterations", // Supply the literal text used by Stop on this path.
                "The configured BBO iteration limit was reached."), // Supply the literal text used by Stop on this path.
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static int[] Rank( // Expose the result of rank through the int[] contract.
        ReadOnlySpan<double> values, // Use the coordinate values supplied by the caller.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of Rank.
        int[] order = // Keep the order local to the operation that uses it below.
            Enumerable.Range(0, values.Length).ToArray(); // Use the result of ToArray as the order for subsequent work.

        double[] snapshot = // Keep the snapshot local to the operation that uses it below.
            values.ToArray(); // Materialize the current sequence as an array for subsequent use.

        Array.Sort( // Order the supplied entries before the next selection or lookup.
            order, // Supply order as input 1 to Sort.
            (left, right) => // Supply a callback that the enclosing operation invokes with its current input.
            { // Keep the callback's work scoped to the current invocation.
                if (snapshot[left] == snapshot[right]) // Apply the case that requires these values to match.
                    return left.CompareTo(right); // Return the result produced by CompareTo directly to the caller.

                return sense.IsBetter( // Choose the caller-visible result according to the condition below.
                    snapshot[left], // Pass the selected entry from snapshot to IsBetter.
                    snapshot[right]) // Pass the selected entry from snapshot to IsBetter.
                    ? -1 // Use this value when the preceding condition holds.
                    : 1; // Use this alternative when the preceding condition fails.
            }); // Finish supplying the callback before returning from the enclosing call.

        return order; // Pass the resulting order back to the caller.
    } // End Rank after resolving its result or failure path.

    private static double[][] ClonePopulation( // Expose the result of clone population through the double[][] contract.
        double[][] population) // Use the parent population supplied by the caller.
    { // Prepare the local state needed to produce the result of ClonePopulation.
        var clone = // Keep the clone local to the operation that uses it below.
            new double[population.Length][]; // Reserve the ordered storage for clone before its entries are used.

        for (int i = 0; i < population.Length; i++) // Visit each element of population in index order.
            clone[i] = (double[])population[i].Clone(); // Store this step's value in the selected entry of clone.

        return clone; // Pass the resulting clone back to the caller.
    } // End ClonePopulation after resolving its result or failure path.

    private static int Roulette( // Expose the result of roulette through the int contract.
        ReadOnlySpan<double> weights, // Use the configured weight data supplied by the caller.
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        int excludedIndex) // Use the caller's excluded index to scope this operation.
    { // Prepare the local state needed to produce the result of Roulette.
        double total = 0.0; // Initialize the running sum before accumulating contributions.

        for (int i = 0; i < weights.Length; i++) // Visit each element of weights in index order.
        { // Process the current item selected by the i index.
            if (i != excludedIndex) // Handle the case where the compared values differ.
                total += weights[i]; // Accumulate this contribution in the running sum.
        } // Finish the current indexed update before advancing i.

        if (!(total > 0.0) || !double.IsFinite(total)) // Take this branch when any of the stated alternatives holds.
        { // Handle the relevant numerical validity case before proceeding.
            int fallback; // Reserve the local fallback for the value established below.

            do // Run the search or sampling step once before checking whether it must repeat.
            { // Attempt the work before checking whether another pass is needed.
                fallback = // Replace the fallback with the value returned by NextInt32.
                    random.NextInt32(weights.Length); // Draw an integer from the current random source.
            } // Evaluate the continuation rule after completing this attempt.
            while (fallback == excludedIndex); // Use the condition to decide whether to repeat after the completed pass.

            return fallback; // Pass the resulting fallback back to the caller.
        } // Finish handling numerical validity before rejoining the common path.

        double threshold = // Keep the threshold local to the operation that uses it below.
            random.NextDouble() * total; // Compute the decision threshold using the operation and inputs below.

        double cumulative = 0.0; // Keep the cumulative local to the operation that uses it below.

        for (int i = 0; i < weights.Length; i++) // Visit each element of weights in index order.
        { // Process the current item selected by the i index.
            if (i == excludedIndex) // Apply the case that requires these values to match.
                continue; // Leave this entry out of the remaining work for the current pass.

            cumulative += weights[i]; // Accumulate this contribution in the cumulative.

            if (threshold <= cumulative) // Enter this case when the value reaches the lower side of the comparison boundary.
                return i; // Return the i established by this path.
        } // Finish the current indexed update before advancing i.

        for (int i = weights.Length - 1; i >= 0; i--) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            if (i != excludedIndex) // Handle the case where the compared values differ.
                return i; // Return the i established by this path.
        } // Finish the current indexed update before advancing i.

        throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
            "BBO source selection failed."); // Supply this fixed value at argument 1 of InvalidOperationException.
    } // End Roulette after resolving its result or failure path.

    private static double[] BuildEquilibriumSpeciesProbabilities( // Expose the result of build equilibrium species probabilities through the double[] contract.
        int populationSize, // Use the number of active candidates rather than the allocated population capacity.
        double maximumImmigration, // Receive the maximum immigration through the double contract.
        double maximumEmigration) // Receive the maximum emigration through the double contract.
    { // Prepare the local state needed to produce the result of BuildEquilibriumSpeciesProbabilities.
        int maximumSpecies = // Keep the maximum species local to the operation that uses it below.
            populationSize - 1; // Provide the initial value for the maximum species.

        double[] probabilities = // Keep the probabilities local to the operation that uses it below.
            new double[populationSize]; // Reserve the ordered storage for probabilities before its entries are used.

        probabilities[0] = 1.0; // Store this step's value in the selected entry of probabilities.

        for (int species = 1; // Process the indexed range using species to select the current entry.
             species <= maximumSpecies; // Keep this pass within the range ending at maximumSpecies.
             species++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the species index.
            double lambdaPrevious = // Keep the lambda previous local to the operation that uses it below.
                maximumImmigration * // Use the maximum immigration as a factor in the product.
                (1.0 - (species - 1.0) / maximumSpecies); // Use this value as a factor in the product.

            double muCurrent = // Keep the mu current local to the operation that uses it below.
                maximumEmigration * // Use the maximum emigration as a factor in the product.
                species / // Use the species as a factor in the product.
                maximumSpecies; // Use this denominator to scale the numerator.

            probabilities[species] = // Store this step's value in the selected entry of probabilities.
                probabilities[species - 1] * // Use this value as a factor in the product.
                lambdaPrevious / // Use the lambda previous as a factor in the product.
                muCurrent; // Use this denominator to scale the numerator.
        } // Finish the current indexed update before advancing species.

        double sum = // Compute the running sum once for the operations that follow.
            probabilities.Sum(); // Compute the running sum using the operation and inputs below.

        if (!(sum > 0.0) || !double.IsFinite(sum)) // Reject the invalid input or state before the remaining operation can use it.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "BBO species-probability normalization failed."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Keep the validation failure inside the guard condition.

        for (int species = 0; // Process the indexed range using species to select the current entry.
             species < probabilities.Length; // Keep this pass within the range ending at probabilities.Length.
             species++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the species index.
            probabilities[species] /= sum; // Normalize the selected buffer entry by this divisor.
        } // Finish the current indexed update before advancing species.

        return probabilities; // Pass the resulting probabilities back to the caller.
    } // End BuildEquilibriumSpeciesProbabilities after resolving its result or failure path.

    private static double BestObjective( // Expose the result of best objective through the double contract.
        ReadOnlySpan<double> values, // Use the coordinate values supplied by the caller.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of BestObjective.
        double best = values[0]; // Read the best solution retained so far from the relevant indexed position.

        for (int i = 1; i < values.Length; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            if (sense.IsBetter(values[i], best)) // Use the predicate's outcome to decide whether to enter the guarded work.
                best = values[i]; // Load the best solution retained so far from the selected buffer position.
        } // Finish the current indexed update before advancing i.

        return best; // Return the best solution retained so far to the caller.
    } // End BestObjective after resolving its result or failure path.

    private static void RequireFinite(double value) // Guard this numerical path against NaN and infinite input.
    { // Limit intermediate state for RequireFinite to the current operation.
        if (!double.IsFinite(value)) // Guard against NaN or infinite values before subsequent numerical work.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "BBO requires finite objective values."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Keep the validation failure inside the guard condition.
    } // Return control to the caller after RequireFinite completes.
} // End the scope of the members that make up BiogeographyBasedOptimizationOptimizer.
