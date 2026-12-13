using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.HarmonySearch; // Group the methods built around harmony-memory improvisation.

/// <summary>Implements Adaptive Harmony Search with Differential Evolution for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous derivative-free minimization.</remarks>
public sealed class AdaptiveHarmonySearchDifferentialEvolutionOptimizer : // Keep the state and operations for AdaptiveHarmonySearchDifferentialEvolutionOptimizer together.
    IMetaheuristic<double[], AdaptiveHarmonySearchDifferentialEvolutionParameters> // Provide the IMetaheuristic<double[], AdaptiveHarmonySearchDifferentialEvolutionParameters> contract through this implementation.
{ // Keep the implementation and owned state for AdaptiveHarmonySearchDifferentialEvolutionOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.AdaptiveHarmonySearchDifferentialEvolution, // Set the id for later work on this path.
            Name = "Adaptive Harmony Search with Differential Evolution", // Set the constructed object's name before using it.
            Acronym = "aHSDE", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Other, // Set the constructed object's families before using it.
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.MemoryBased | // Advertise the algorithm's use of retained search history.
                MetaheuristicMechanism.Adaptive | // Advertise the algorithm's adaptive update mechanism.
                MetaheuristicMechanism.Hybrid, // Include this flag alongside the other capabilities described by the mask.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = [ HarmonySearchReferences.ZhaoLiHaoLiuYuan2020 ] // Set the constructed object's references before using it.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the recommended default algorithm-specific parameters.</summary>
    public AdaptiveHarmonySearchDifferentialEvolutionParameters // Creates the recommended default algorithm-specific parameters.
        CreateDefaultParameters() => new(); // Expose the result of create default parameters through the AdaptiveHarmonySearchDifferentialEvolutionParameters contract.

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
        AdaptiveHarmonySearchDifferentialEvolutionParameters parameters, // Algorithm-specific configuration for this run.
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

        if (problem.Sense != OptimizationSense.Minimize) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new NotSupportedException( // Reject an operation outside the contract supported by this implementation.
                "Published aHSDE learning/improvement equations are implemented for minimization."); // Supply this fixed value at argument 1 of NotSupportedException.
        } // Continue into the operation only when the guard permits it.

        if (problem is not ISpanContinuousOptimizationProblem continuousProblem) // Require the bounded continuous span contract before using its representation-specific path.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new NotSupportedException( // Reject an operation outside the contract supported by this implementation.
                "aHSDE requires ISpanContinuousOptimizationProblem."); // Supply this fixed value at argument 1 of NotSupportedException.
        } // Continue into the operation only when the guard permits it.

        IBoundedContinuousSearchSpace searchSpace = continuousProblem.SearchSpace; // Use the checked continuous problem's search space for coordinate operations.
        int dimension = searchSpace.Dimension; // Use the representation's dimension to keep candidate storage aligned with the bounds.
        int maximumHms = // Keep the maximum hms local to the operation that uses it below.
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                parameters.MinimumHarmonyMemorySize, // Use the configured minimum harmony memory size for this operation.
                parameters.MaximumHarmonyMemorySizePerDimension * dimension); // Compare against this second value before choosing the max.

        int initialHms = Math.Max(parameters.HarmonyMemorySize, maximumHms); // Keep the initial hms local to the operation that uses it below.
        double[][] memory = new double[initialHms][]; // Keep the memory local to the operation that uses it below.
        double[] fitness = new double[initialHms]; // Allocate storage for the fitness data before filling its entries.
        for (int i = 0; i < initialHms; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            memory[i] = new double[dimension]; // Store this step's value in the selected entry of memory.
        } // Finish the current indexed update before advancing i.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new OptimizationContext<double[]>( // Create shared evaluation, stopping, and progress accounting for continuous vectors.
                Descriptor, // Supply Descriptor as input 1 to OptimizationContext<double[]>.
                problem, // Pass the problem definition to OptimizationContext<double[]>.
                solutionCloner, // Pass the solution snapshot policy to OptimizationContext<double[]>.
                stoppingCriterion, // Pass the configured stopping policy to OptimizationContext<double[]>.
                options, // Pass the configured execution controls to OptimizationContext<double[]>.
                callback, // Pass the progress observer to OptimizationContext<double[]>.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        HarmonySearchState state = // Keep the state local to the operation that uses it below.
            new( // Construct the value that holds the current algorithm state.
                Iteration: 0, // Supply the iteration value explicitly at this interface boundary.
                Phase: HarmonySearchPhase.Initialization, // Set the phase input explicitly for the target-typed constructor.
                HarmonyMemorySize: initialHms, // Set the harmony memory size input explicitly for the target-typed constructor.
                TotalImprovisations: 0, // Set the total improvisations input explicitly for the target-typed constructor.
                ReplacedWorstHarmony: false, // Set the replaced worst harmony input explicitly for the target-typed constructor.
                HarmonyMemoryConsiderationRate: parameters.HarmonyMemoryConsiderationRate, // Use the configured harmony memory consideration rate for this operation.
                PitchAdjustmentRate: parameters.InitialPitchAdjustmentRateMean, // Use the configured initial pitch adjustment rate mean for this operation.
                PitchAdjustmentBandwidth: parameters.PitchAdjustmentBandwidth, // Use the configured pitch adjustment bandwidth for this operation.
                MemoryBestFitness: null, // Set the memory best fitness input explicitly for the target-typed constructor.
                MemoryWorstFitness: null); // Set the memory worst fitness input explicitly for the target-typed constructor.
        context.Start(state); // Publish the initial state before advancing the search.

        int nfe = 0; // Keep the nfe local to the operation that uses it below.
        for (int i = 0; i < initialHms; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            searchSpace.Sample(context.Random, memory[i]); // Perform the sample operation before continuing with this path.
            fitness[i] = context.Evaluate(memory[i], state); // Write the indexed entry from the fitness data into its indexed slot.
            RequireFiniteObjective(fitness[i]); // Enforce the constraint checked by RequireFiniteObjective before using the value below.
            nfe++; // Advance the nfe after processing the current value.

            StoppingDecision initStop = context.EvaluateStopping(state); // Keep the init stop local to the operation that uses it below.
            if (initStop.ShouldStop) // Use the configured stopping decision before performing more search work.
            { // Honor the current stop decision before attempting more search work.
                return context.Complete(initStop, state); // Finalize optimization through the shared context so its accounting is retained.
            } // Keep the termination handling within the positive stop branch.
        } // Finish the current indexed update before advancing i.

        int activeHms = initialHms; // Keep the active hms local to the operation that uses it below.
        int maxNfe = // Keep the max nfe local to the operation that uses it below.
            parameters.MaximumFunctionEvaluationsPerDimension * dimension; // Provide the initial value for the max nfe.
        double parMean = parameters.InitialPitchAdjustmentRateMean; // Keep the par mean local to the operation that uses it below.
        double fMean = parameters.InitialScaleFactorMean; // Keep the f mean local to the operation that uses it below.

        var successfulPar = new List<double>(); // Keep the successful par local to the operation that uses it below.
        var successfulF = new List<double>(); // Keep the successful f local to the operation that uses it below.
        var successfulDelta = new List<double>(); // Keep the successful delta local to the operation that uses it below.
        double[] candidate = new double[dimension]; // Allocate storage for the candidate solution before filling its entries.

        for (int improvisation = 1; // Process the indexed range using improvisation to select the current entry.
             improvisation <= parameters.MaximumImprovisations && // Keep this pass within the range ending at nfe < maxNfe.
             nfe < maxNfe; // Permit another pass only while the evaluation budget allows it.
             improvisation++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the improvisation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            double par = ClampAdaptiveSample( // Keep the par local to the operation that uses it below.
                NextGaussian(context.Random, parMean, 0.1)); // Use the value computed by NextGaussian as an input to ClampAdaptiveSample.
            double scale = ClampAdaptiveSample( // Keep the scale local to the operation that uses it below.
                NextGaussian(context.Random, fMean, 0.1)); // Use the value computed by NextGaussian as an input to ClampAdaptiveSample.

            int best = FindBestIndex(fitness, activeHms); // Compute the best solution retained so far once for the operations that follow.
            int worst = FindWorstIndex(fitness, activeHms); // Keep the worst local to the operation that uses it below.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                new HarmonySearchState( // Capture the state of the harmony memory and search progress for this checkpoint.
                    Iteration: improvisation - 1, // Supply the iteration value explicitly at this interface boundary.
                    Phase: HarmonySearchPhase.Improvisation, // Set the phase input explicitly for HarmonySearchState.
                    HarmonyMemorySize: activeHms, // Set the harmony memory size input explicitly for HarmonySearchState.
                    TotalImprovisations: improvisation - 1, // Set the total improvisations input explicitly for HarmonySearchState.
                    ReplacedWorstHarmony: false, // Set the replaced worst harmony input explicitly for HarmonySearchState.
                    HarmonyMemoryConsiderationRate: parameters.HarmonyMemoryConsiderationRate, // Use the configured harmony memory consideration rate for this operation.
                    PitchAdjustmentRate: par, // Set the pitch adjustment rate input explicitly for HarmonySearchState.
                    PitchAdjustmentBandwidth: parameters.PitchAdjustmentBandwidth, // Use the configured pitch adjustment bandwidth for this operation.
                    MemoryBestFitness: fitness[best], // Capture the indexed entry from the fitness data in the state snapshot.
                    MemoryWorstFitness: fitness[worst]); // Capture the indexed entry from the fitness data in the state snapshot.

            Improvise( // Perform the improvise operation before continuing with this path.
                memory, // Supply memory as input 1 to Improvise.
                activeHms, // Supply activeHms as input 2 to Improvise.
                candidate, // Pass the candidate solution to Improvise.
                best, // Pass the best solution retained so far to Improvise.
                parameters.HarmonyMemoryConsiderationRate, // Use the configured harmony memory consideration rate for this operation.
                par, // Supply par as input 6 to Improvise.
                scale, // Supply scale as input 7 to Improvise.
                parameters.PitchAdjustmentBandwidth, // Use the configured pitch adjustment bandwidth for this operation.
                searchSpace, // Pass the search-space representation and bounds to Improvise.
                context.Random); // Use the run-owned random stream instead of drawing from unrelated state.

            double candidateFitness = context.Evaluate(candidate, state); // Compute the proposed fitness once for the operations that follow.
            RequireFiniteObjective(candidateFitness); // Enforce the constraint checked by RequireFiniteObjective before using the value below.
            nfe++; // Advance the nfe after processing the current value.

            worst = FindWorstIndex(fitness, activeHms); // Replace the worst with the value returned by FindWorstIndex.
            double oldWorst = fitness[worst]; // Keep the old worst local to the operation that uses it below.
            bool replaced = candidateFitness < oldWorst; // Keep the replaced local to the operation that uses it below.
            if (replaced) // Use the replaced flag to select this path.
            { // Keep the work that depends on this condition within the guarded path.
                candidate.AsSpan().CopyTo(memory[worst]); // Apply CopyTo at this point before continuing.
                fitness[worst] = candidateFitness; // Write the indexed entry from the fitness data into its indexed slot.
                successfulPar.Add(par); // Retain the supplied entry in the destination collection.
                successfulF.Add(scale); // Retain the supplied entry in the destination collection.
                successfulDelta.Add(oldWorst - candidateFitness); // Retain the supplied entry in the destination collection.
            } // Rejoin the enclosing operation after handling this condition.

            if (improvisation % parameters.LearningPeriod == 0 && // Require all the stated predicates before taking this branch.
                successfulDelta.Count > 0) // Require this additional predicate before entering the guarded branch.
            { // Apply the case selected by the size of the inputs or current state.
                parMean = WeightedLehmerMean(successfulPar, successfulDelta); // Replace the par mean with the value returned by WeightedLehmerMean.
                fMean = WeightedLehmerMean(successfulF, successfulDelta); // Replace the f mean with the value returned by WeightedLehmerMean.
                successfulPar.Clear(); // Discard the previous contents before this storage is reused.
                successfulF.Clear(); // Discard the previous contents before this storage is reused.
                successfulDelta.Clear(); // Discard the previous contents before this storage is reused.
            } // Finish processing the size-dependent case.

            int targetHms = // Keep the target hms local to the operation that uses it below.
                (int)Math.Round( // Provide the initial value for the target hms.
                    maximumHms - // Use the maximum hms as the starting value of the difference.
                    ((maximumHms - parameters.MinimumHarmonyMemorySize) * // Subtract this value from the first term.
                     ((double)nfe / maxNfe)), // Use this value as a factor in the product.
                    MidpointRounding.AwayFromZero); // Use MidpointRounding's away from zero as an input to Round.

            targetHms = // Replace the target hms with the value returned by Clamp.
                Math.Clamp( // Project the value into the lower and upper limits supplied below.
                    targetHms, // Project this proposed value into the permitted interval.
                    parameters.MinimumHarmonyMemorySize, // Use the configured minimum harmony memory size for this operation.
                    maximumHms); // Supply the largest value admitted by the projection.

            while (activeHms > targetHms) // Recheck the continuation condition before performing another pass.
            { // Perform one pass while the loop condition still permits progress.
                int remove = FindWorstIndex(fitness, activeHms); // Keep the remove local to the operation that uses it below.
                int last = activeHms - 1; // Keep the last local to the operation that uses it below.
                if (remove != last) // Handle the case where the compared values differ.
                { // Keep the work that depends on this condition within the guarded path.
                    memory[remove] = memory[last]; // Store this step's value in the selected entry of memory.
                    fitness[remove] = fitness[last]; // Load the indexed entry from the fitness data from the selected buffer position.
                } // Rejoin the enclosing operation after handling this condition.
                activeHms--; // Reduce the active hms after the current step.
            } // Return to the condition before attempting another pass.

            best = FindBestIndex(fitness, activeHms); // Update the best solution retained so far for the current search step.
            worst = FindWorstIndex(fitness, activeHms); // Replace the worst with the value returned by FindWorstIndex.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                new HarmonySearchState( // Capture the state of the harmony memory and search progress for this checkpoint.
                    Iteration: improvisation, // Supply the iteration value explicitly at this interface boundary.
                    Phase: HarmonySearchPhase.CompletedImprovisation, // Set the phase input explicitly for HarmonySearchState.
                    HarmonyMemorySize: activeHms, // Set the harmony memory size input explicitly for HarmonySearchState.
                    TotalImprovisations: improvisation, // Set the total improvisations input explicitly for HarmonySearchState.
                    ReplacedWorstHarmony: replaced, // Set the replaced worst harmony input explicitly for HarmonySearchState.
                    HarmonyMemoryConsiderationRate: parameters.HarmonyMemoryConsiderationRate, // Use the configured harmony memory consideration rate for this operation.
                    PitchAdjustmentRate: par, // Set the pitch adjustment rate input explicitly for HarmonySearchState.
                    PitchAdjustmentBandwidth: parameters.PitchAdjustmentBandwidth, // Use the configured pitch adjustment bandwidth for this operation.
                    MemoryBestFitness: fitness[best], // Capture the indexed entry from the fitness data in the state snapshot.
                    MemoryWorstFitness: fitness[worst]); // Capture the indexed entry from the fitness data in the state snapshot.

            context.CompleteIteration(fitness[best], state); // Perform the complete iteration operation before continuing with this path.
            StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
            } // Keep the early return scoped to a positive stop decision.
        } // Finish the current indexed update before advancing improvisation.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                "MaximumAdaptiveHarmonySearchDifferentialEvolutionBudget", // Supply the literal text used by Stop on this path.
                "The configured aHSDE scientific NFE/improvisation budget was reached."), // Supply the literal text used by Stop on this path.
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static void Improvise( // Perform improvise using the supplied inputs.
        double[][] memory, // Receive the memory through the double[][] contract.
        int activeHms, // Receive the active hms through the int contract.
        Span<double> candidate, // Use the candidate solution supplied by the caller.
        int bestIndex, // Use the caller's best index to scope this operation.
        double hmcr, // Receive the hmcr through the double contract.
        double par, // Receive the par through the double contract.
        double scale, // Receive the scale through the double contract.
        double bandwidth, // Receive the bandwidth through the double contract.
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Limit intermediate state for Improvise to the current operation.
        ReadOnlySpan<double> lower = searchSpace.LowerBounds; // Keep the lower local to the operation that uses it below.
        ReadOnlySpan<double> upper = searchSpace.UpperBounds; // Keep the upper local to the operation that uses it below.

        int[] r = SelectFourDistinct(activeHms, random); // Keep the r local to the operation that uses it below.

        for (int i = 0; i < candidate.Length; i++) // Visit each element of candidate in index order.
        { // Process the current item selected by the i index.
            if (random.NextDouble() < hmcr) // Enter this case when the value reaches the lower side of the comparison boundary.
            { // Keep the work that requires this condition separate from its alternative.
                candidate[i] = // Load the indexed entry from the candidate solution from the selected buffer position.
                    memory[random.NextInt32(activeHms)][i]; // Read the selected indexed value into the selected buffer entry.

                if (random.NextDouble() < par) // Enter this case when the value reaches the lower side of the comparison boundary.
                { // Keep the work that depends on this condition within the guarded path.
                    // Zhao et al. (2020), DE/best/2-based pitch adjustment.
                    candidate[i] = // Write the indexed entry from the candidate solution into its indexed slot.
                        memory[bestIndex][i] + // Include this value in the accumulated sum.
                        scale * // Use the scale as a factor in the product.
                        ((memory[r[0]][i] - memory[r[1]][i]) + // Use this value as a factor in the product.
                         (memory[r[2]][i] - memory[r[3]][i])) + // Include this value in the accumulated sum.
                        (((2.0 * random.NextDouble()) - 1.0) * bandwidth); // Include this value in the accumulated sum.
                } // Rejoin the enclosing operation after handling this condition.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                candidate[i] = // Write the indexed entry from the candidate solution into its indexed slot.
                    lower[i] + // Include the indexed entry from the lower bound as an additive contribution.
                    random.NextDouble() * (upper[i] - lower[i]); // Draw the stochastic input from the current random source.
            } // Finish the alternative path before continuing.
        } // Finish the current indexed update before advancing i.

        searchSpace.Clamp(candidate); // Project the proposed coordinates into the search space before using them.
    } // Return control to the caller after Improvise completes.

    private static int[] SelectFourDistinct( // Expose the result of select four distinct through the int[] contract.
        int count, // Receive the count through the int contract.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        if (count < 5) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "aHSDE requires at least five active harmonies."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Continue into the operation only when the guard permits it.

        int[] result = new int[4]; // Keep the result local to the operation that uses it below.
        for (int i = 0; i < result.Length; i++) // Visit each element of result in index order.
        { // Process the current item selected by the i index.
            int value; // Reserve the local value for the value established below.
            bool duplicate; // Reserve the local duplicate for the value established below.
            do // Run the search or sampling step once before checking whether it must repeat.
            { // Attempt the work before checking whether another pass is needed.
                value = random.NextInt32(count); // Replace the value with the value returned by NextInt32.
                duplicate = false; // Set the duplicate for later work on this path.
                for (int j = 0; j < i; j++) // Process the indexed range using j to select the current entry.
                { // Process the current item selected by the j index.
                    if (result[j] == value) // Apply the case that requires these values to match.
                    { // Keep the work that depends on this condition within the guarded path.
                        duplicate = true; // Set the duplicate for later work on this path.
                        break; // End the current traversal once this branch establishes its outcome.
                    } // Rejoin the enclosing operation after handling this condition.
                } // Finish the current indexed update before advancing j.
            } // Evaluate the continuation rule after completing this attempt.
            while (duplicate); // Use the condition to decide whether to repeat after the completed pass.
            result[i] = value; // Store this step's value in the selected entry of result.
        } // Finish the current indexed update before advancing i.
        return result; // Pass the resulting result back to the caller.
    } // Return the selected item or outcome before the caller applies the next update.

    private static double NextGaussian( // Expose the result of next gaussian through the double contract.
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        double mean, // Use the current mean supplied by the caller.
        double standardDeviation) // Receive the standard deviation through the double contract.
    { // Prepare the local state needed to produce the result of NextGaussian.
        double u1 = Math.Max(random.NextDouble(), double.Epsilon); // Keep the u1 local to the operation that uses it below.
        double u2 = random.NextDouble(); // Keep the u2 local to the operation that uses it below.
        double z = // Keep the z local to the operation that uses it below.
            Math.Sqrt(-2.0 * Math.Log(u1)) * // Take the square root after computing the supplied expression.
            Math.Cos(2.0 * Math.PI * u2); // Use this value as a factor in the product.
        return mean + (standardDeviation * z); // Return the computed value without retaining local intermediate state.
    } // End NextGaussian after resolving its result or failure path.

    private static double ClampAdaptiveSample(double value) // Expose the result of clamp adaptive sample through the double contract.
    { // Prepare the local state needed to produce the result of ClampAdaptiveSample.
        if (value > 1.0) // Enter this case when the value reaches the upper side of the comparison boundary.
        { // Resolve this case immediately instead of running the rest of the operation.
            return 1.0; // Report the fixed numeric outcome for this case.
        } // Continue into the remaining work only when this early-return condition does not hold.
        if (value <= 0.0) // Enter this case when the value reaches the lower side of the comparison boundary.
        { // Resolve this case immediately instead of running the rest of the operation.
            return 0.001; // Report the fixed numeric outcome for this case.
        } // Continue into the remaining work only when this early-return condition does not hold.
        return value; // Pass the resulting value back to the caller.
    } // End ClampAdaptiveSample after resolving its result or failure path.

    private static double WeightedLehmerMean( // Expose the result of weighted lehmer mean through the double contract.
        IReadOnlyList<double> samples, // Receive the samples through the IReadOnlyList<double> contract.
        IReadOnlyList<double> improvements) // Receive the improvements through the IReadOnlyList<double> contract.
    { // Prepare the local state needed to produce the result of WeightedLehmerMean.
        double improvementTotal = improvements.Sum(); // Keep the improvement total local to the operation that uses it below.
        if (!(improvementTotal > 0.0)) // Handle the case rejected by the predicate.
        { // Resolve this case immediately instead of running the rest of the operation.
            return samples.Average(); // Return the result produced by Average directly to the caller.
        } // Continue into the remaining work only when this early-return condition does not hold.

        double numerator = 0.0; // Keep the numerator local to the operation that uses it below.
        double denominator = 0.0; // Keep the denominator local to the operation that uses it below.
        for (int i = 0; i < samples.Count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            double weight = improvements[i] / improvementTotal; // Keep the weight local to the operation that uses it below.
            numerator += weight * samples[i] * samples[i]; // Accumulate this contribution in the numerator.
            denominator += weight * samples[i]; // Accumulate this contribution in the denominator.
        } // Finish the current indexed update before advancing i.

        return denominator > 0.0 // Choose the caller-visible result according to the condition below.
            ? numerator / denominator // Use this value when the preceding condition holds.
            : samples.Average(); // Use this alternative when the preceding condition fails.
    } // End WeightedLehmerMean after resolving its result or failure path.

    private static int FindBestIndex(double[] values, int count) // Locate the candidate with the best score under the requested objective direction.
    { // Prepare the local state needed to produce the result of FindBestIndex.
        int index = 0; // Keep the index local to the operation that uses it below.
        for (int i = 1; i < count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            if (values[i] < values[index]) // Take the update path when the indexed entry from the coordinate values is below the indexed entry from the coordinate values.
            { // Take the update path when the indexed entry from the coordinate values is below the indexed entry from the coordinate values.
                index = i; // Set the index for later work on this path.
            } // Finish this branch before rejoining the enclosing control flow.
        } // Finish the current indexed update before advancing i.
        return index; // Pass the resulting index back to the caller.
    } // End FindBestIndex after resolving its result or failure path.

    private static int FindWorstIndex(double[] values, int count) // Locate the candidate with the worst score under the requested objective direction.
    { // Prepare the local state needed to produce the result of FindWorstIndex.
        int index = 0; // Keep the index local to the operation that uses it below.
        for (int i = 1; i < count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            if (values[i] > values[index]) // Take the update path when the indexed entry from the coordinate values exceeds the indexed entry from the coordinate values.
            { // Take the update path when the indexed entry from the coordinate values exceeds the indexed entry from the coordinate values.
                index = i; // Set the index for later work on this path.
            } // Finish this branch before rejoining the enclosing control flow.
        } // Finish the current indexed update before advancing i.
        return index; // Pass the resulting index back to the caller.
    } // End FindWorstIndex after resolving its result or failure path.

    private static void RequireFiniteObjective(double value) // Perform require finite objective using the supplied inputs.
    { // Limit intermediate state for RequireFiniteObjective to the current operation.
        if (!double.IsFinite(value)) // Guard against NaN or infinite values before subsequent numerical work.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "aHSDE requires finite objective values."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Keep the validation failure inside the guard condition.
    } // Return control to the caller after RequireFiniteObjective completes.
} // End the scope of the members that make up AdaptiveHarmonySearchDifferentialEvolutionOptimizer.
