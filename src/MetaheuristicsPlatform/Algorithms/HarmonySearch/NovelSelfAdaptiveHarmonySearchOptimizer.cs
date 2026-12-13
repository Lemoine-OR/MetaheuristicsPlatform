using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.HarmonySearch; // Group the methods built around harmony-memory improvisation.

/// <summary>Implements Novel Self-Adaptive Harmony Search for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous derivative-free minimization.</remarks>
public sealed class NovelSelfAdaptiveHarmonySearchOptimizer : // Keep the state and operations for NovelSelfAdaptiveHarmonySearchOptimizer together.
    IMetaheuristic<double[], NovelSelfAdaptiveHarmonySearchParameters> // Provide the IMetaheuristic<double[], NovelSelfAdaptiveHarmonySearchParameters> contract through this implementation.
{ // Keep the implementation and owned state for NovelSelfAdaptiveHarmonySearchOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.NovelSelfAdaptiveHarmonySearch, // Set the id for later work on this path.
            Name = "Novel Self-Adaptive Harmony Search", // Set the constructed object's name before using it.
            Acronym = "NSHS", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Other, // Set the constructed object's families before using it.
            Mechanisms = MetaheuristicMechanism.MemoryBased | MetaheuristicMechanism.Adaptive, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = [ HarmonySearchReferences.Luo2013NovelSelfAdaptive ] // Set the constructed object's references before using it.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public NovelSelfAdaptiveHarmonySearchParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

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
        NovelSelfAdaptiveHarmonySearchParameters parameters, // Algorithm-specific configuration for this run.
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
                "This published Harmony Search variant is implemented for minimization only."); // Supply this fixed value at argument 1 of NotSupportedException.
        } // Continue into the operation only when the guard permits it.

        if (problem is not ISpanContinuousOptimizationProblem continuousProblem) // Require the bounded continuous span contract before using its representation-specific path.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new NotSupportedException( // Reject an operation outside the contract supported by this implementation.
                "Novel Self-Adaptive Harmony Search requires ISpanContinuousOptimizationProblem."); // Supply this fixed value at argument 1 of NotSupportedException.
        } // Continue into the operation only when the guard permits it.

        IBoundedContinuousSearchSpace searchSpace = continuousProblem.SearchSpace; // Use the checked continuous problem's search space for coordinate operations.
        int dimension = searchSpace.Dimension; // Use the representation's dimension to keep candidate storage aligned with the bounds.
        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException("Positive dimension required."); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        int harmonyMemorySize = parameters.HarmonyMemorySize; // Keep the harmony memory size local to the operation that uses it below.
        double[][] harmonyMemory = new double[harmonyMemorySize][]; // Keep the harmony memory local to the operation that uses it below.
        double[] objectiveValues = new double[harmonyMemorySize]; // Allocate storage for the objective coordinates before filling its entries.
        for (int i = 0; i < harmonyMemorySize; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            harmonyMemory[i] = new double[dimension]; // Store this step's value in the selected entry of harmonyMemory.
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
                HarmonyMemorySize: harmonyMemorySize, // Set the harmony memory size input explicitly for the target-typed constructor.
                TotalImprovisations: 0, // Set the total improvisations input explicitly for the target-typed constructor.
                ReplacedWorstHarmony: false, // Set the replaced worst harmony input explicitly for the target-typed constructor.
                HarmonyMemoryConsiderationRate: parameters.HarmonyMemoryConsiderationRate, // Use the configured harmony memory consideration rate for this operation.
                PitchAdjustmentRate: parameters.ReportedPitchAdjustmentRate, // Use the configured reported pitch adjustment rate for this operation.
                PitchAdjustmentBandwidth: parameters.ReportedPitchAdjustmentBandwidth, // Use the configured reported pitch adjustment bandwidth for this operation.
                MemoryBestFitness: null, // Set the memory best fitness input explicitly for the target-typed constructor.
                MemoryWorstFitness: null); // Set the memory worst fitness input explicitly for the target-typed constructor.

        context.Start(state); // Publish the initial state before advancing the search.

        for (int i = 0; i < harmonyMemorySize; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            searchSpace.Sample(context.Random, harmonyMemory[i]); // Perform the sample operation before continuing with this path.
            objectiveValues[i] = context.Evaluate(harmonyMemory[i], state); // Write the indexed entry from the objective coordinates into its indexed slot.
            RequireFiniteObjective(objectiveValues[i]); // Enforce the constraint checked by RequireFiniteObjective before using the value below.

            StoppingDecision initializationStop = context.EvaluateStopping(state); // Keep the initialization stop local to the operation that uses it below.
            if (initializationStop.ShouldStop) // Honor the stopping decision from initialization before attempting a search update.
            { // Honor the current stop decision before attempting more search work.
                return context.Complete(initializationStop, state); // Finalize optimization through the shared context so its accounting is retained.
            } // Keep the termination handling within the positive stop branch.
        } // Finish the current indexed update before advancing i.

        double[] candidate = new double[dimension]; // Allocate storage for the candidate solution before filling its entries.

        for (int improvisation = 1; // Process the indexed range using improvisation to select the current entry.
             improvisation <= parameters.MaximumImprovisations; // Keep this pass within the range ending at parameters.MaximumImprovisations.
             improvisation++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the improvisation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            int worstIndex = FindWorstIndex(objectiveValues, problem.Sense); // Record the worst index for later lookup or update.
            int bestIndex = FindBestIndex(objectiveValues, problem.Sense); // Keep the best index available while comparing subsequent candidates.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                new HarmonySearchState( // Capture the state of the harmony memory and search progress for this checkpoint.
                    Iteration: improvisation - 1, // Supply the iteration value explicitly at this interface boundary.
                    Phase: HarmonySearchPhase.Improvisation, // Set the phase input explicitly for HarmonySearchState.
                    HarmonyMemorySize: harmonyMemory.Length, // Set the harmony memory size input explicitly for HarmonySearchState.
                    TotalImprovisations: improvisation - 1, // Set the total improvisations input explicitly for HarmonySearchState.
                    ReplacedWorstHarmony: false, // Set the replaced worst harmony input explicitly for HarmonySearchState.
                    HarmonyMemoryConsiderationRate: parameters.HarmonyMemoryConsiderationRate, // Use the configured harmony memory consideration rate for this operation.
                    PitchAdjustmentRate: parameters.ReportedPitchAdjustmentRate, // Use the configured reported pitch adjustment rate for this operation.
                    PitchAdjustmentBandwidth: parameters.ReportedPitchAdjustmentBandwidth, // Use the configured reported pitch adjustment bandwidth for this operation.
                    MemoryBestFitness: objectiveValues[bestIndex], // Capture the indexed entry from the objective coordinates in the state snapshot.
                    MemoryWorstFitness: objectiveValues[worstIndex]); // Capture the indexed entry from the objective coordinates in the state snapshot.

            ImproviseHarmony( // Construct a new harmony from the configured memory and variation rules.
                harmonyMemory, // Supply harmonyMemory as input 1 to ImproviseHarmony.
                objectiveValues, // Pass the objective coordinates to ImproviseHarmony.
                candidate, // Pass the candidate solution to ImproviseHarmony.
                parameters, // Pass the method-specific settings to ImproviseHarmony.
                searchSpace, // Pass the search-space representation and bounds to ImproviseHarmony.
                context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                improvisation); // Supply improvisation as input 7 to ImproviseHarmony.

            double candidateObjective = context.Evaluate(candidate, state); // Compute the proposed candidate objective once for the operations that follow.
            RequireFiniteObjective(candidateObjective); // Enforce the constraint checked by RequireFiniteObjective before using the value below.

            worstIndex = FindWorstIndex(objectiveValues, problem.Sense); // Refresh the worst index before downstream comparisons or updates.
            double replacedObjective = objectiveValues[worstIndex]; // Keep the replaced objective local to the operation that uses it below.
            bool replacedWorst = // Keep the replaced worst local to the operation that uses it below.
                problem.Sense.IsBetter(candidateObjective, replacedObjective); // Use the result of IsBetter as the replaced worst for subsequent work.

            if (replacedWorst) // Use the replaced worst flag to select this path.
            { // Keep the work that depends on this condition within the guarded path.
                candidate.AsSpan().CopyTo(harmonyMemory[worstIndex]); // Apply CopyTo at this point before continuing.
                objectiveValues[worstIndex] = candidateObjective; // Write the indexed entry from the objective coordinates into its indexed slot.
            } // Rejoin the enclosing operation after handling this condition.

            bestIndex = FindBestIndex(objectiveValues, problem.Sense); // Refresh the best index before downstream comparisons or updates.
            worstIndex = FindWorstIndex(objectiveValues, problem.Sense); // Refresh the worst index before downstream comparisons or updates.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                new HarmonySearchState( // Capture the state of the harmony memory and search progress for this checkpoint.
                    Iteration: improvisation, // Supply the iteration value explicitly at this interface boundary.
                    Phase: HarmonySearchPhase.CompletedImprovisation, // Set the phase input explicitly for HarmonySearchState.
                    HarmonyMemorySize: harmonyMemory.Length, // Set the harmony memory size input explicitly for HarmonySearchState.
                    TotalImprovisations: improvisation, // Set the total improvisations input explicitly for HarmonySearchState.
                    ReplacedWorstHarmony: replacedWorst, // Set the replaced worst harmony input explicitly for HarmonySearchState.
                    HarmonyMemoryConsiderationRate: parameters.HarmonyMemoryConsiderationRate, // Use the configured harmony memory consideration rate for this operation.
                    PitchAdjustmentRate: parameters.ReportedPitchAdjustmentRate, // Use the configured reported pitch adjustment rate for this operation.
                    PitchAdjustmentBandwidth: parameters.ReportedPitchAdjustmentBandwidth, // Use the configured reported pitch adjustment bandwidth for this operation.
                    MemoryBestFitness: objectiveValues[bestIndex], // Capture the indexed entry from the objective coordinates in the state snapshot.
                    MemoryWorstFitness: objectiveValues[worstIndex]); // Capture the indexed entry from the objective coordinates in the state snapshot.

            context.CompleteIteration(objectiveValues[bestIndex], state); // Perform the complete iteration operation before continuing with this path.

            StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
            } // Keep the early return scoped to a positive stop decision.
        } // Finish the current indexed update before advancing improvisation.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                "MaximumNovelSelfAdaptiveHarmonySearchImprovisations", // Supply the literal text used by Stop on this path.
                "The configured scientific Harmony Search improvisation limit was reached."), // Supply the literal text used by Stop on this path.
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.


    private static void ImproviseHarmony( // Construct a new harmony using the current memory and candidate-generation rules.
        double[][] harmonyMemory, // Receive the harmony memory through the double[][] contract.
        double[] objectiveValues, // Use the objective coordinates supplied by the caller.
        Span<double> destination, // Receive the destination through the Span<double> contract.
        NovelSelfAdaptiveHarmonySearchParameters parameters, // Use the method-specific settings supplied by the caller.
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        int improvisation) // Receive the improvisation through the int contract.
    { // Limit intermediate state for ImproviseHarmony to the current operation.
        ReadOnlySpan<double> lower = searchSpace.LowerBounds; // Keep the lower local to the operation that uses it below.
        ReadOnlySpan<double> upper = searchSpace.UpperBounds; // Keep the upper local to the operation that uses it below.

        int bestIndex = FindBestIndex( // Keep the best index available while comparing subsequent candidates.
            objectiveValues, // Pass the objective coordinates to FindBestIndex.
            OptimizationSense.Minimize); // Use OptimizationSense's minimize as an input to FindBestIndex.
        int worstIndex = FindWorstIndex( // Record the worst index for later lookup or update.
            objectiveValues, // Pass the objective coordinates to FindWorstIndex.
            OptimizationSense.Minimize); // Use OptimizationSense's minimize as an input to FindWorstIndex.

        double mean = 0.0; // Initialize the current mean before accumulating contributions.
        for (int i = 0; i < objectiveValues.Length; i++) // Visit each element of objectiveValues in index order.
        { // Process the current item selected by the i index.
            mean += objectiveValues[i]; // Accumulate this contribution in the current mean.
        } // Finish the current indexed update before advancing i.
        mean /= objectiveValues.Length; // Normalize the current mean by the supplied divisor.

        double variance = 0.0; // Keep the variance local to the operation that uses it below.
        for (int i = 0; i < objectiveValues.Length; i++) // Visit each element of objectiveValues in index order.
        { // Process the current item selected by the i index.
            double delta = objectiveValues[i] - mean; // Keep the delta local to the operation that uses it below.
            variance += delta * delta; // Accumulate this contribution in the variance.
        } // Finish the current indexed update before advancing i.
        variance /= objectiveValues.Length; // Normalize the variance by this divisor.
        double fstd = Math.Sqrt(variance); // Keep the fstd local to the operation that uses it below.

        double hmcr = // Keep the hmcr local to the operation that uses it below.
            NovelSelfAdaptiveHarmonySearchParameters // Use the result of GetHarmonyMemoryConsiderationRate as the hmcr for subsequent work.
                .GetHarmonyMemoryConsiderationRate(destination.Length); // Read or invoke the get harmony memory consideration rate member on the value produced above.

        for (int coordinate = 0; coordinate < destination.Length; coordinate++) // Visit each element of destination in index order.
        { // Process the current item selected by the coordinate index.
            if (random.NextDouble() < hmcr) // Enter this case when the value reaches the lower side of the comparison boundary.
            { // Keep the work that requires this condition separate from its alternative.
                destination[coordinate] = // Store this step's value in the selected entry of destination.
                    harmonyMemory[random.NextInt32(harmonyMemory.Length)][coordinate]; // Read the selected indexed value into the selected buffer entry.
            } // Finish the selected case before the common continuation.
            else if (fstd > parameters.FitnessStandardDeviationThreshold) // Complete the comparison against the applicable boundary before choosing the branch.
            { // Keep the work that requires this condition separate from its alternative.
                destination[coordinate] = // Store this step's value in the selected entry of destination.
                    lower[coordinate] + // Include the indexed entry from the lower bound as an additive contribution.
                    random.NextDouble() * // Draw the stochastic input from the current random source.
                    (upper[coordinate] - lower[coordinate]); // Use this value as a factor in the product.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                double best = harmonyMemory[bestIndex][coordinate]; // Read the best solution retained so far from the relevant indexed position.
                double worst = harmonyMemory[worstIndex][coordinate]; // Keep the worst local to the operation that uses it below.
                destination[coordinate] = // Store this step's value in the selected entry of destination.
                    best + random.NextDouble() * (worst - best); // Include the best solution retained so far as an additive contribution.
            } // Finish the alternative path before continuing.

            double perturbation; // Reserve the local perturbation for the value established below.
            if (fstd > parameters.FitnessStandardDeviationThreshold) // Enter this case when the value reaches the upper side of the comparison boundary.
            { // Keep the work that requires this condition separate from its alternative.
                double schedule = // Keep the schedule local to the operation that uses it below.
                    1.0 - // Use this value as the starting value of the difference.
                    ((double)improvisation / // Subtract this value from the first term.
                     parameters.MaximumImprovisations); // Use this denominator to scale the numerator.

                perturbation = // Set the perturbation for later work on this path.
                    ((upper[coordinate] - lower[coordinate]) / 100.0) * // Use this value as a factor in the product.
                    schedule * // Use the schedule as a factor in the product.
                    ((2.0 * random.NextDouble()) - 1.0); // Use this value as a factor in the product.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                perturbation = // Set the perturbation for later work on this path.
                    parameters.FitnessStandardDeviationThreshold * // Use this value as a factor in the product.
                    ((2.0 * random.NextDouble()) - 1.0); // Use this value as a factor in the product.
            } // Finish the alternative path before continuing.

            destination[coordinate] += perturbation; // Accumulate the contribution in the selected entry of destination.
        } // Finish the current indexed update before advancing coordinate.

        searchSpace.Clamp(destination); // Perform the clamp operation before continuing with this path.
    } // Return control to the caller after ImproviseHarmony completes.


    private static int FindBestIndex( // Locate the candidate with the best score under the requested objective direction.
        ReadOnlySpan<double> values, // Use the coordinate values supplied by the caller.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of FindBestIndex.
        int index = 0; // Keep the index local to the operation that uses it below.
        for (int i = 1; i < values.Length; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            if (sense.IsBetter(values[i], values[index])) // Use the predicate's outcome to decide whether to enter the guarded work.
            { // Enter the replacement path only for a better objective under the configured sense.
                index = i; // Set the index for later work on this path.
            } // Keep the improvement update within the successful comparison branch.
        } // Finish the current indexed update before advancing i.
        return index; // Pass the resulting index back to the caller.
    } // End FindBestIndex after resolving its result or failure path.

    private static int FindWorstIndex( // Locate the candidate with the worst score under the requested objective direction.
        ReadOnlySpan<double> values, // Use the coordinate values supplied by the caller.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of FindWorstIndex.
        int index = 0; // Keep the index local to the operation that uses it below.
        for (int i = 1; i < values.Length; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            if (sense.IsBetter(values[index], values[i])) // Use the predicate's outcome to decide whether to enter the guarded work.
            { // Enter the replacement path only for a better objective under the configured sense.
                index = i; // Set the index for later work on this path.
            } // Keep the improvement update within the successful comparison branch.
        } // Finish the current indexed update before advancing i.
        return index; // Pass the resulting index back to the caller.
    } // End FindWorstIndex after resolving its result or failure path.

    private static void RequireFiniteObjective(double value) // Perform require finite objective using the supplied inputs.
    { // Limit intermediate state for RequireFiniteObjective to the current operation.
        if (!double.IsFinite(value)) // Guard against NaN or infinite values before subsequent numerical work.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Harmony Search variant requires finite objective values."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Keep the validation failure inside the guard condition.
    } // Return control to the caller after RequireFiniteObjective completes.

} // End the scope of the members that make up NovelSelfAdaptiveHarmonySearchOptimizer.
