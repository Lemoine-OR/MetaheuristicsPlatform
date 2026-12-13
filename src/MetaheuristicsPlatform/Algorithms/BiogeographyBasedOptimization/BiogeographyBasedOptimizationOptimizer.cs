using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.BiogeographyBasedOptimization;

/// <summary>Implements Biogeography-Based Optimization for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous derivative-free optimization using rank-based immigration, emigration, mutation and elitism</remarks>
public sealed class BiogeographyBasedOptimizationOptimizer :
    IMetaheuristic<double[], BiogeographyBasedOptimizationParameters>
{ // Keep the implementation and owned state for BiogeographyBasedOptimizationOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.BiogeographyBasedOptimization,
            Name = "Biogeography-Based Optimization",
            Acronym = "BBO",
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Evolutionary, // Classify the algorithm by its use of evolutionary search mechanisms.
            Mechanisms = MetaheuristicMechanism.EvolutionaryOperators,
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = [BiogeographyBasedOptimizationReferences.Simon2008]
        };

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
            throw new NotSupportedException("BBO requires ISpanContinuousOptimizationProblem.");

        IBoundedContinuousSearchSpace searchSpace = continuousProblem.SearchSpace;
        int dimension = searchSpace.Dimension;
        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
            throw new InvalidOperationException("BBO requires a positive dimension.");

        int n = parameters.PopulationSize;
        double[][] population = new double[n][]; // Allocate storage for the parent population before filling its entries.
        double[] objectives = new double[n]; // Allocate storage for the objective coordinates before filling its entries.
        for (int i = 0; i < n; i++) // Process all n indexed items in order.
            population[i] = new double[dimension]; // Write the indexed entry from the parent population into its indexed slot.

        var context = new OptimizationContext<double[]>(
            Descriptor, problem, solutionCloner, stoppingCriterion,
            options, callback, cancellationToken); // Pass the configured execution controls to OptimizationContext<double[]>.

        var state = new BiogeographyBasedOptimizationState(
            0, BiogeographyBasedOptimizationPhase.Initialization,
            n, 0, 0, null);

        context.Start(state); // Publish the initial state before advancing the search.

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            searchSpace.Sample(context.Random, population[i]);
            objectives[i] = context.Evaluate(population[i], state); // Write the indexed entry from the objective coordinates into its indexed slot.
            RequireFinite(objectives[i]);

            StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
        } // Finish the current indexed update before advancing i.

        double[] speciesProbabilities =
            BuildEquilibriumSpeciesProbabilities(
                n,
                parameters.MaximumImmigrationRate, // Use the configured maximum immigration rate for this operation.
                parameters.MaximumEmigrationRate); // Use the configured maximum emigration rate for this operation.

        int migrationEvents = 0;
        int mutationEvents = 0;
        double[] mutationScratch = new double[dimension];

        for (int iteration = 1; // Index this pass using the configured iteration limit as its boundary.
             iteration <= parameters.MaximumIterations;
             iteration++) // Advance the current iteration index after accounting for the current item.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            int[] order = Rank(objectives, problem.Sense);
            int[] speciesByHabitat = new int[n];

            for (int rank = 0; rank < n; rank++)
                speciesByHabitat[order[rank]] = n - 1 - rank;

            double[][] sourcePopulation = ClonePopulation(population);
            double[] emigrationWeights = new double[n];

            for (int i = 0; i < n; i++) // Process all n indexed items in order.
            { // Process the current item selected by the i index.
                int species = speciesByHabitat[i];
                emigrationWeights[i] =
                    parameters.MaximumEmigrationRate *
                    species /
                    (n - 1.0);
            } // Finish the current indexed update before advancing i.

            double pMax = speciesProbabilities.Max();

            state = new BiogeographyBasedOptimizationState( // Update the current algorithm state for the current search step.
                iteration - 1,
                BiogeographyBasedOptimizationPhase.Search,
                n,
                migrationEvents,
                mutationEvents,
                BestObjective(objectives, problem.Sense));

            for (int i = 0; i < n; i++) // Process all n indexed items in order.
            { // Process the current item selected by the i index.
                bool elite = false;

                for (int rank = 0;
                     rank < parameters.EliteCount;
                     rank++)
                { // Process the current item selected by the rank index.
                    if (order[rank] == i)
                    {
                        elite = true;
                        break;
                    }
                } // Finish the current indexed update before advancing rank.

                if (elite)
                    continue;

                int species = speciesByHabitat[i];

                double immigrationRate =
                    parameters.MaximumImmigrationRate *
                    (1.0 - species / (n - 1.0));

                for (int d = 0; d < dimension; d++) // Visit each decision coordinate in representation order.
                { // Process the current item selected by the d index.
                    if (context.Random.NextDouble() < immigrationRate)
                    {
                        int source =
                            Roulette(
                                emigrationWeights,
                                context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                                i);

                        population[i][d] = // Load the indexed entry from the indexed entry from the parent population from the selected buffer position.
                            sourcePopulation[source][d];

                        migrationEvents++;
                    }

                    double mutationRate =
                        parameters.MaximumMutationRate *
                        (1.0 - speciesProbabilities[species] / pMax);

                    if (context.Random.NextDouble() < mutationRate)
                    {
                        searchSpace.Sample(
                            context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                            mutationScratch);

                        population[i][d] = // Load the indexed entry from the indexed entry from the parent population from the selected buffer position.
                            mutationScratch[d];

                        mutationEvents++;
                    }
                } // Finish the current indexed update before advancing d.

                searchSpace.Clamp(population[i].AsSpan());

                objectives[i] = // Write the indexed entry from the objective coordinates into its indexed slot.
                    context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                        population[i], // Supply the indexed entry from the parent population to the evaluation operation.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.

                RequireFinite(objectives[i]);

                state = state with // Update the current algorithm state for the current search step.
                {
                    MigrationEvents = migrationEvents,
                    MutationEvents = mutationEvents
                };

                StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
                    context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
            } // Finish the current indexed update before advancing i.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                new BiogeographyBasedOptimizationState(
                    iteration, // Capture the current iteration index in the state snapshot.
                    BiogeographyBasedOptimizationPhase.CompletedIteration,
                    n,
                    migrationEvents,
                    mutationEvents,
                    BestObjective(objectives, problem.Sense));

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                state.IterationBestFitness,
                state); // Publish the algorithm-specific state after completing this iteration.

            StoppingDecision iterationStop =
                context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

            if (iterationStop.ShouldStop)
                return context.Complete(iterationStop, state); // Finalize optimization through the shared context so its accounting is retained.
        } // Finish the current indexed update before advancing iteration.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop(
                "MaximumBboIterations",
                "The configured BBO iteration limit was reached."),
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static int[] Rank(
        ReadOnlySpan<double> values,
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of Rank.
        int[] order =
            Enumerable.Range(0, values.Length).ToArray();

        double[] snapshot =
            values.ToArray();

        Array.Sort(
            order,
            (left, right) =>
            { // Keep the callback's work scoped to the current invocation.
                if (snapshot[left] == snapshot[right])
                    return left.CompareTo(right);

                return sense.IsBetter(
                    snapshot[left],
                    snapshot[right])
                    ? -1
                    : 1;
            });

        return order;
    } // End Rank after resolving its result or failure path.

    private static double[][] ClonePopulation(
        double[][] population)
    { // Prepare the local state needed to produce the result of ClonePopulation.
        var clone =
            new double[population.Length][];

        for (int i = 0; i < population.Length; i++) // Visit each element of population in index order.
            clone[i] = (double[])population[i].Clone();

        return clone;
    } // End ClonePopulation after resolving its result or failure path.

    private static int Roulette(
        ReadOnlySpan<double> weights,
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        int excludedIndex)
    { // Prepare the local state needed to produce the result of Roulette.
        double total = 0.0; // Initialize the running sum before accumulating contributions.

        for (int i = 0; i < weights.Length; i++) // Visit each element of weights in index order.
        { // Process the current item selected by the i index.
            if (i != excludedIndex)
                total += weights[i]; // Accumulate this contribution in the running sum.
        } // Finish the current indexed update before advancing i.

        if (!(total > 0.0) || !double.IsFinite(total))
        { // Handle the relevant numerical validity case before proceeding.
            int fallback;

            do
            { // Attempt the work before checking whether another pass is needed.
                fallback =
                    random.NextInt32(weights.Length);
            } // Evaluate the continuation rule after completing this attempt.
            while (fallback == excludedIndex);

            return fallback;
        } // Finish handling numerical validity before rejoining the common path.

        double threshold =
            random.NextDouble() * total; // Compute the decision threshold using the operation and inputs below.

        double cumulative = 0.0;

        for (int i = 0; i < weights.Length; i++) // Visit each element of weights in index order.
        { // Process the current item selected by the i index.
            if (i == excludedIndex)
                continue;

            cumulative += weights[i];

            if (threshold <= cumulative)
                return i;
        } // Finish the current indexed update before advancing i.

        for (int i = weights.Length - 1; i >= 0; i--)
        { // Process the current item selected by the i index.
            if (i != excludedIndex)
                return i;
        } // Finish the current indexed update before advancing i.

        throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
            "BBO source selection failed.");
    } // End Roulette after resolving its result or failure path.

    private static double[] BuildEquilibriumSpeciesProbabilities(
        int populationSize, // Use the number of active candidates rather than the allocated population capacity.
        double maximumImmigration,
        double maximumEmigration)
    { // Prepare the local state needed to produce the result of BuildEquilibriumSpeciesProbabilities.
        int maximumSpecies =
            populationSize - 1;

        double[] probabilities =
            new double[populationSize];

        probabilities[0] = 1.0;

        for (int species = 1;
             species <= maximumSpecies;
             species++)
        { // Process the current item selected by the species index.
            double lambdaPrevious =
                maximumImmigration *
                (1.0 - (species - 1.0) / maximumSpecies);

            double muCurrent =
                maximumEmigration *
                species /
                maximumSpecies;

            probabilities[species] =
                probabilities[species - 1] *
                lambdaPrevious /
                muCurrent;
        } // Finish the current indexed update before advancing species.

        double sum = // Compute the running sum once for the operations that follow.
            probabilities.Sum(); // Compute the running sum using the operation and inputs below.

        if (!(sum > 0.0) || !double.IsFinite(sum))
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "BBO species-probability normalization failed.");
        } // Keep the validation failure inside the guard condition.

        for (int species = 0;
             species < probabilities.Length;
             species++)
        { // Process the current item selected by the species index.
            probabilities[species] /= sum;
        } // Finish the current indexed update before advancing species.

        return probabilities;
    } // End BuildEquilibriumSpeciesProbabilities after resolving its result or failure path.

    private static double BestObjective(
        ReadOnlySpan<double> values,
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of BestObjective.
        double best = values[0]; // Read the best solution retained so far from the relevant indexed position.

        for (int i = 1; i < values.Length; i++)
        { // Process the current item selected by the i index.
            if (sense.IsBetter(values[i], best))
                best = values[i]; // Load the best solution retained so far from the selected buffer position.
        } // Finish the current indexed update before advancing i.

        return best; // Return the best solution retained so far to the caller.
    } // End BestObjective after resolving its result or failure path.

    private static void RequireFinite(double value)
    { // Limit intermediate state for RequireFinite to the current operation.
        if (!double.IsFinite(value)) // Guard against NaN or infinite values before subsequent numerical work.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "BBO requires finite objective values.");
        } // Keep the validation failure inside the guard condition.
    } // Return control to the caller after RequireFinite completes.
} // End the scope of the members that make up BiogeographyBasedOptimizationOptimizer.
