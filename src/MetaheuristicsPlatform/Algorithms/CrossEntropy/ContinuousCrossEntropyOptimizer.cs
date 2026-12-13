using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.CrossEntropy; // Keep the following types in the MetaheuristicsPlatform.Algorithms.CrossEntropy namespace.

/// <summary>
/// Continuous Cross-Entropy Method using an independent normal sampling model,
/// elite maximum-likelihood updates and Kroese-Porotsky-Rubinstein dynamic
/// standard-deviation smoothing.
/// </summary>
public sealed class ContinuousCrossEntropyOptimizer : // Keep the state and operations for ContinuousCrossEntropyOptimizer together.
    IMetaheuristic<double[], ContinuousCrossEntropyParameters> // Provide the IMetaheuristic<double[], ContinuousCrossEntropyParameters> contract through this implementation.
{ // Keep the implementation and owned state for ContinuousCrossEntropyOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.ContinuousCrossEntropy, // Set the id for later work on this path.
            Name = "Cross-Entropy Method - Continuous Optimization", // Set the constructed object's name before using it.
            Acronym = "CE", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Evolutionary, // Classify the algorithm by its use of evolutionary search mechanisms.
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.Adaptive | // Advertise the algorithm's adaptive update mechanism.
                MetaheuristicMechanism.MemoryBased, // Include this flag alongside the other capabilities described by the mask.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
            [ // Provide the following sequence in the order expected by its consumer.
                CrossEntropyReferences.KroesePorotskyRubinstein2006, // Include this entry in the order expected by the collection's consumer.
                CrossEntropyReferences.Rubinstein1999, // Include this entry in the order expected by the collection's consumer.
                CrossEntropyReferences.DeBoerKroeseMannorRubinstein2005 // Include this entry in the order expected by the collection's consumer.
            ] // Complete the sequence before passing its elements to the next operation.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public ContinuousCrossEntropyParameters CreateDefaultParameters() => // Expose the default configuration separately from the active run.
        new(); // Start with a freshly constructed value using its default configuration.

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
        ContinuousCrossEntropyParameters parameters, // Algorithm-specific configuration for this run.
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
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new NotSupportedException( // Reject an operation outside the contract supported by this implementation.
                "Continuous Cross-Entropy requires ISpanContinuousOptimizationProblem."); // Supply this fixed value at argument 1 of NotSupportedException.
        } // Continue into the operation only when the guard permits it.

        IBoundedContinuousSearchSpace searchSpace = // Keep the search space local to the operation that uses it below.
            continuousProblem.SearchSpace; // Read the current search space into the local search space.

        int dimension = // Resolve the number of coordinates before allocating or traversing candidate storage.
            searchSpace.Dimension; // Read the current dimension into the local dimension.

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Continuous Cross-Entropy requires a positive dimension."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Continue into the operation only when the guard permits it.

        int sampleCount = // Track the sample count separately from the candidate data.
            parameters.SampleCount; // Read the current sample count into the local sample count.

        int eliteCount = // Track the elite count separately from the candidate data.
            Math.Clamp( // Project the value into the lower and upper limits supplied below.
                (int)Math.Ceiling( // Project this proposed value into the permitted interval.
                    parameters.EliteFraction * // Use this value as a factor in the product.
                    sampleCount), // Use the sample count as a factor in the product.
                1, // Supply the smallest value admitted by the projection.
                sampleCount - 1); // Supply the largest value admitted by the projection.

        double[] mean = // Compute the current mean once for the operations that follow.
            ResolveInitialMean( // Compute the current mean using the operation and inputs below.
                searchSpace, // Pass the search-space representation and bounds to ResolveInitialMean.
                parameters.InitialMean); // Use the configured initial mean for this operation.

        double[] standardDeviation = // Keep the standard deviation local to the operation that uses it below.
            ResolveInitialStandardDeviation( // Compute standard deviation from the inputs supplied in the following call.
                searchSpace, // Pass the search-space representation and bounds to ResolveInitialStandardDeviation.
                parameters.InitialStandardDeviationScale, // Use the configured initial standard deviation scale for this operation.
                parameters.MinimumStandardDeviation); // Use the configured minimum standard deviation for this operation.

        double[][] samples = // Keep the samples local to the operation that uses it below.
            new double[sampleCount][]; // Reserve the ordered storage for samples before its entries are used.

        double[] objectiveValues = // Allocate storage for the objective coordinates before filling its entries.
            new double[sampleCount]; // Allocate the array that will hold the objective coordinates.

        int[] order = // Keep the order local to the operation that uses it below.
            new int[sampleCount]; // Reserve the ordered storage for order before its entries are used.

        for (int i = 0; i < sampleCount; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            samples[i] = // Store this step's value in the selected entry of samples.
                new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

            order[i] = i; // Store this step's value in the selected entry of order.
        } // Finish the current indexed update before advancing i.

        double[] eliteMean = // Keep the elite mean local to the operation that uses it below.
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        double[] eliteStandardDeviation = // Keep the elite standard deviation local to the operation that uses it below.
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        var gaussian = // Keep the gaussian local to the operation that uses it below.
            new GaussianSampler(); // Construct the value used for gaussian before invoking its consumers.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new OptimizationContext<double[]>( // Create shared evaluation, stopping, and progress accounting for continuous vectors.
                Descriptor, // Supply Descriptor as input 1 to OptimizationContext<double[]>.
                problem, // Pass the problem definition to OptimizationContext<double[]>.
                solutionCloner, // Pass the solution snapshot policy to OptimizationContext<double[]>.
                stoppingCriterion, // Pass the configured stopping policy to OptimizationContext<double[]>.
                options, // Pass the configured execution controls to OptimizationContext<double[]>.
                callback, // Pass the progress observer to OptimizationContext<double[]>.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        (double minSigma, double maxSigma) = // Assign the returned values to their respective local slots.
            GetSigmaRange( // Supply the final input to GetSigmaRange before using its outcome.
                standardDeviation); // Supply standardDeviation as input 1 to GetSigmaRange.

        ContinuousCrossEntropyState state = // Keep the state local to the operation that uses it below.
            new( // Construct the value that holds the current algorithm state.
                Iteration: 0, // Supply the iteration value explicitly at this interface boundary.
                Phase: CrossEntropyPhase.Sampling, // Set the phase input explicitly for the target-typed constructor.
                SampleCount: sampleCount, // Set the sample count input explicitly for the target-typed constructor.
                EliteCount: eliteCount, // Set the elite count input explicitly for the target-typed constructor.
                MeanSmoothing: parameters.MeanSmoothing, // Use the configured mean smoothing for this operation.
                DynamicStandardDeviationSmoothing: // Use the configured standard deviation smoothing base for this operation.
                    parameters.StandardDeviationSmoothingBase, // Complete the nested call or constructor before passing its value to the enclosing operation.
                MinimumCoordinateStandardDeviation: minSigma, // Set the minimum coordinate standard deviation input explicitly for the target-typed constructor.
                MaximumCoordinateStandardDeviation: maxSigma, // Set the maximum coordinate standard deviation input explicitly for the target-typed constructor.
                IterationBestFitness: null); // Supply the iteration value explicitly at this interface boundary.

        context.Start(state); // Publish the initial state before advancing the search.

        for (int iteration = 1; // Index this pass using the configured iteration limit as its boundary.
             iteration <= parameters.MaximumIterations; // Keep this pass within the range ending at parameters.MaximumIterations.
             iteration++) // Advance the current iteration index after accounting for the current item.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                state with // Produce the next snapshot by overriding selected fields of the current state.
                { // Select the fields overridden in the next snapshot.
                    Iteration = iteration - 1, // Set the constructed object's iteration before using it.
                    Phase = CrossEntropyPhase.Sampling, // Set the constructed object's phase before using it.
                    IterationBestFitness = null // Set the constructed object's iteration best fitness before using it.
                }; // Complete the initialized value before exposing it to subsequent work.

            double? iterationBest = // Keep the iteration best local to the operation that uses it below.
                null; // Provide the initial value for the iteration best.

            for (int sampleIndex = 0; // Process the indexed range using sampleIndex to select the current entry.
                 sampleIndex < sampleCount; // Keep this pass within the range ending at sampleCount.
                 sampleIndex++) // Advance the sample index before processing the next candidate.
            { // Process the current item selected by the sampleIndex index.
                double[] sample = // Keep the sample local to the operation that uses it below.
                    samples[sampleIndex]; // Provide the initial value for the sample.

                for (int coordinate = 0; // Index this pass using the number of decision coordinates as its boundary.
                     coordinate < dimension; // Keep this pass within the range ending at dimension.
                     coordinate++) // Advance the traversal index only after processing the current entry.
                { // Process the current item selected by the coordinate index.
                    sample[coordinate] = // Store this step's value in the selected entry of sample.
                        mean[coordinate] + // Include the indexed entry from the current mean as an additive contribution.
                        (standardDeviation[coordinate] * // Include this value in the accumulated sum.
                         gaussian.Next(context.Random)); // Use this value as a factor in the product.
                } // Finish the current indexed update before advancing coordinate.

                searchSpace.Clamp( // Project the proposed coordinates into the search space before using them.
                    sample.AsSpan()); // Project this proposed value into the permitted interval.

                double objective = // Keep the candidate's scalar objective for the comparison or update below.
                    context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                        sample, // Supply sample as input 1 to Evaluate.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.

                RequireFinite( // Enforce the constraint checked by RequireFinite before using the value below.
                    objective); // Pass the objective value to RequireFinite.

                objectiveValues[sampleIndex] = // Write the indexed entry from the objective coordinates into its indexed slot.
                    objective; // Store the updated value for later work in this operation.

                if (!iterationBest.HasValue || // Take this branch when any of the stated alternatives holds.
                    problem.Sense.IsBetter( // Allow this alternative condition to satisfy the check.
                        objective, // Pass the objective value to IsBetter.
                        iterationBest.Value)) // Use iterationBest's value as an input to IsBetter.
                { // Enter the replacement path only for a better objective under the configured sense.
                    iterationBest = // Set the iteration best for later work on this path.
                        objective; // Use this value for the iteration best update.
                } // Keep the improvement update within the successful comparison branch.

                StoppingDecision partialStop = // Keep the partial stop local to the operation that uses it below.
                    context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.

                if (partialStop.ShouldStop) // Use the configured stopping decision before performing more search work.
                { // Honor the current stop decision before attempting more search work.
                    // Never update the sampling distribution from a partial
                    // iteration. This preserves exact CE generation semantics.
                    return context.Complete( // Finalize the run using the stop decision and state supplied below.
                        partialStop, // Supply partialStop as input 1 to Complete.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.
                } // Keep the termination handling within the positive stop branch.
            } // Finish the current indexed update before advancing sampleIndex.

            Array.Sort( // Order the supplied entries before the next selection or lookup.
                order, // Supply order as input 1 to Sort.
                (left, right) => // Supply a callback that the enclosing operation invokes with its current input.
                    CompareFitness( // Supply the final input to CompareFitness before using its outcome.
                        problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                        objectiveValues[left], // Use the indexed entry from the objective coordinates as an input to the comparison.
                        objectiveValues[right])); // Use the indexed entry from the objective coordinates as an input to the comparison.

            Array.Clear( // Discard the previous contents before this storage is reused.
                eliteMean, // Supply eliteMean as input 1 to Clear.
                0, // Use this fixed numeric input at argument 2 of Clear.
                eliteMean.Length); // Use eliteMean's length as an input to Clear.

            for (int rank = 0; // Process the indexed range using rank to select the current entry.
                 rank < eliteCount; // Keep this pass within the range ending at eliteCount.
                 rank++) // Advance the traversal index only after processing the current entry.
            { // Process the current item selected by the rank index.
                double[] elite = // Keep the elite local to the operation that uses it below.
                    samples[order[rank]]; // Provide the initial value for the elite.

                for (int coordinate = 0; // Index this pass using the number of decision coordinates as its boundary.
                     coordinate < dimension; // Keep this pass within the range ending at dimension.
                     coordinate++) // Advance the traversal index only after processing the current entry.
                { // Process the current item selected by the coordinate index.
                    eliteMean[coordinate] += // Accumulate the contribution in the selected entry of eliteMean.
                        elite[coordinate]; // Read the selected indexed value into the selected buffer entry.
                } // Finish the current indexed update before advancing coordinate.
            } // Finish the current indexed update before advancing rank.

            for (int coordinate = 0; // Index this pass using the number of decision coordinates as its boundary.
                 coordinate < dimension; // Keep this pass within the range ending at dimension.
                 coordinate++) // Advance the traversal index only after processing the current entry.
            { // Process the current item selected by the coordinate index.
                eliteMean[coordinate] /= // Normalize the selected buffer entry by this divisor.
                    eliteCount; // Store the updated value for later work in this operation.
            } // Finish the current indexed update before advancing coordinate.

            Array.Clear( // Discard the previous contents before this storage is reused.
                eliteStandardDeviation, // Supply eliteStandardDeviation as input 1 to Clear.
                0, // Use this fixed numeric input at argument 2 of Clear.
                eliteStandardDeviation.Length); // Use eliteStandardDeviation's length as an input to Clear.

            for (int rank = 0; // Process the indexed range using rank to select the current entry.
                 rank < eliteCount; // Keep this pass within the range ending at eliteCount.
                 rank++) // Advance the traversal index only after processing the current entry.
            { // Process the current item selected by the rank index.
                double[] elite = // Keep the elite local to the operation that uses it below.
                    samples[order[rank]]; // Provide the initial value for the elite.

                for (int coordinate = 0; // Index this pass using the number of decision coordinates as its boundary.
                     coordinate < dimension; // Keep this pass within the range ending at dimension.
                     coordinate++) // Advance the traversal index only after processing the current entry.
                { // Process the current item selected by the coordinate index.
                    double delta = // Keep the delta local to the operation that uses it below.
                        elite[coordinate] - // Use this value as the starting value of the difference.
                        eliteMean[coordinate]; // Subtract this value from the first term.

                    eliteStandardDeviation[coordinate] += // Accumulate the contribution in the selected entry of eliteStandardDeviation.
                        delta * // Use the delta as a factor in the product.
                        delta; // Use the delta as a factor in the product.
                } // Finish the current indexed update before advancing coordinate.
            } // Finish the current indexed update before advancing rank.

            for (int coordinate = 0; // Index this pass using the number of decision coordinates as its boundary.
                 coordinate < dimension; // Keep this pass within the range ending at dimension.
                 coordinate++) // Advance the traversal index only after processing the current entry.
            { // Process the current item selected by the coordinate index.
                eliteStandardDeviation[coordinate] = // Store this step's value in the selected entry of eliteStandardDeviation.
                    Math.Sqrt( // Take the square root of the expression assembled below.
                        eliteStandardDeviation[coordinate] / // Use this value as the numerator.
                        eliteCount); // Use this denominator to scale the numerator.
            } // Finish the current indexed update before advancing coordinate.

            double betaT = // Keep the beta t local to the operation that uses it below.
                ResolveDynamicStandardDeviationSmoothing( // Compute beta t from the inputs supplied in the following call.
                    parameters.StandardDeviationSmoothingBase, // Use the configured standard deviation smoothing base for this operation.
                    parameters.DynamicSmoothingExponent, // Use the configured dynamic smoothing exponent for this operation.
                    iteration); // Pass the current iteration index to ResolveDynamicStandardDeviationSmoothing.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                state with // Produce the next snapshot by overriding selected fields of the current state.
                { // Select the fields overridden in the next snapshot.
                    Phase = CrossEntropyPhase.DistributionUpdate, // Set the constructed object's phase before using it.
                    DynamicStandardDeviationSmoothing = betaT, // Set the constructed object's dynamic standard deviation smoothing before using it.
                    IterationBestFitness = iterationBest // Set the constructed object's iteration best fitness before using it.
                }; // Complete the initialized value before exposing it to subsequent work.

            for (int coordinate = 0; // Index this pass using the number of decision coordinates as its boundary.
                 coordinate < dimension; // Keep this pass within the range ending at dimension.
                 coordinate++) // Advance the traversal index only after processing the current entry.
            { // Process the current item selected by the coordinate index.
                mean[coordinate] = // Write the indexed entry from the current mean into its indexed slot.
                    (parameters.MeanSmoothing * // Include this value in the accumulated sum.
                     eliteMean[coordinate]) + // Use this value as a factor in the product.
                    ((1.0 - parameters.MeanSmoothing) * // Include this value in the accumulated sum.
                     mean[coordinate]); // Use the indexed entry from the current mean in the multiplicative term.

                double updatedSigma = // Keep the updated sigma local to the operation that uses it below.
                    (betaT * // Include this value in the accumulated sum.
                     eliteStandardDeviation[coordinate]) + // Use this value as a factor in the product.
                    ((1.0 - betaT) * // Include this value in the accumulated sum.
                     standardDeviation[coordinate]); // Use this value as a factor in the product.

                if (!double.IsFinite(updatedSigma) || // Reject the invalid input or state before the remaining operation can use it.
                    updatedSigma < 0.0) // Allow this final alternative to satisfy the branch condition.
                { // Reject values that fail the numeric validity check before further arithmetic.
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "Continuous Cross-Entropy produced an invalid standard deviation."); // Supply this fixed value at argument 1 of InvalidOperationException.
                } // Keep the validation failure inside the guard condition.

                standardDeviation[coordinate] = // Store this step's value in the selected entry of standardDeviation.
                    Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                        parameters.MinimumStandardDeviation, // Use the configured minimum standard deviation for this operation.
                        updatedSigma); // Compare against this second value before choosing the max.
            } // Finish the current indexed update before advancing coordinate.

            (minSigma, maxSigma) = // Assign the returned values to their respective local slots.
                GetSigmaRange( // Supply the final input to GetSigmaRange before using its outcome.
                    standardDeviation); // Supply standardDeviation as input 1 to GetSigmaRange.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                new ContinuousCrossEntropyState( // Use this value for the state update.
                    Iteration: iteration, // Capture the current iteration index in the state snapshot.
                    Phase: CrossEntropyPhase.CompletedIteration, // Set the phase input explicitly for ContinuousCrossEntropyState.
                    SampleCount: sampleCount, // Set the sample count input explicitly for ContinuousCrossEntropyState.
                    EliteCount: eliteCount, // Set the elite count input explicitly for ContinuousCrossEntropyState.
                    MeanSmoothing: parameters.MeanSmoothing, // Use the configured mean smoothing for this operation.
                    DynamicStandardDeviationSmoothing: betaT, // Set the dynamic standard deviation smoothing input explicitly for ContinuousCrossEntropyState.
                    MinimumCoordinateStandardDeviation: minSigma, // Set the minimum coordinate standard deviation input explicitly for ContinuousCrossEntropyState.
                    MaximumCoordinateStandardDeviation: maxSigma, // Set the maximum coordinate standard deviation input explicitly for ContinuousCrossEntropyState.
                    IterationBestFitness: iterationBest); // Supply the iteration value explicitly at this interface boundary.

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                iterationBest, // Supply iterationBest as input 1 to CompleteIteration.
                state); // Publish the algorithm-specific state after completing this iteration.

            StoppingDecision globalStop = // Keep the global stop local to the operation that uses it below.
                context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            if (globalStop.ShouldStop) // Use the configured stopping decision before performing more search work.
            { // Honor the current stop decision before attempting more search work.
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    globalStop, // Supply globalStop as input 1 to Complete.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            } // Keep the termination handling within the positive stop branch.

            if (maxSigma <= // Enter this case when the value reaches the lower side of the comparison boundary.
                parameters.MinimumStandardDeviation * // Use this value as a factor in the product.
                (1.0 + 1e-12)) // Use this value as a factor in the product.
            { // Resolve this case immediately instead of running the rest of the operation.
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                        "CrossEntropyDistributionConverged", // Supply the literal text used by Stop on this path.
                        "All coordinate standard deviations reached the configured numerical floor."), // Supply the literal text used by Stop on this path.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            } // Continue into the remaining work only when this early-return condition does not hold.
        } // Finish the current indexed update before advancing iteration.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                "MaximumCrossEntropyIterations", // Supply the literal text used by Stop on this path.
                "The configured continuous Cross-Entropy iteration limit was reached."), // Supply the literal text used by Stop on this path.
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static double[] ResolveInitialMean( // Expose the result of resolve initial mean through the double[] contract.
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        double[]? configured) // Receive the configured through the double[]? contract.
    { // Resolve the requested value from the available inputs and state.
        int dimension = // Resolve the number of coordinates before allocating or traversing candidate storage.
            searchSpace.Dimension; // Read the current dimension into the local dimension.

        if (configured is not null) // Use the completed condition to select whether this branch may proceed.
        { // Use the optional input only after verifying that it was supplied.
            if (configured.Length != dimension) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "InitialMean dimension does not match the search space.", // Supply this fixed value at argument 1 of ArgumentException.
                    nameof(configured)); // Use the value computed by nameof as an input to ArgumentException.
            } // Continue into the operation only when the guard permits it.

            double[] result = // Keep the result local to the operation that uses it below.
                (double[])configured.Clone(); // Provide the initial value for the result.

            if (!searchSpace.Contains(result)) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                    nameof(configured), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                    "InitialMean must belong to the bounded search space."); // Supply this fixed value at argument 2 of ArgumentOutOfRangeException.
            } // Continue into the operation only when the guard permits it.

            return result; // Pass the resulting result back to the caller.
        } // Rejoin the common path after processing the available optional input.

        double[] center = // Keep the center local to the operation that uses it below.
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        ReadOnlySpan<double> lower = // Read the lower endpoints through a non-owning view of the configured bounds.
            searchSpace.LowerBounds; // Read the current lower bounds into the local lower.

        ReadOnlySpan<double> upper = // Read the upper endpoints through a non-owning view of the configured bounds.
            searchSpace.UpperBounds; // Read the current upper bounds into the local upper.

        for (int coordinate = 0; // Index this pass using the number of decision coordinates as its boundary.
             coordinate < dimension; // Keep this pass within the range ending at dimension.
             coordinate++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the coordinate index.
            center[coordinate] = // Store this step's value in the selected entry of center.
                0.5 * // Use this value as a factor in the product.
                (lower[coordinate] + // Use this value as a factor in the product.
                 upper[coordinate]); // Include the indexed entry from the upper bound as an additive contribution.
        } // Finish the current indexed update before advancing coordinate.

        return center; // Pass the resulting center back to the caller.
    } // End the lookup after resolving the requested value or its failure path.

    private static double[] ResolveInitialStandardDeviation( // Expose the result of resolve initial standard deviation through the double[] contract.
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        double scale, // Receive the scale through the double contract.
        double minimum) // Receive the minimum through the double contract.
    { // Resolve the requested value from the available inputs and state.
        double[] result = // Keep the result local to the operation that uses it below.
            new double[searchSpace.Dimension]; // Reserve the ordered storage for result before its entries are used.

        ReadOnlySpan<double> lower = // Read the lower endpoints through a non-owning view of the configured bounds.
            searchSpace.LowerBounds; // Read the current lower bounds into the local lower.

        ReadOnlySpan<double> upper = // Read the upper endpoints through a non-owning view of the configured bounds.
            searchSpace.UpperBounds; // Read the current upper bounds into the local upper.

        for (int coordinate = 0; // Walk the decision coordinates in representation order.
             coordinate < result.Length; // Keep this pass within the range ending at result.Length.
             coordinate++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the coordinate index.
            double width = // Keep the width local to the operation that uses it below.
                upper[coordinate] - // Use the indexed entry from the upper bound as the starting value of the difference.
                lower[coordinate]; // Use the indexed entry from the lower bound as the reference being subtracted.

            if (!double.IsFinite(width) || // Reject the invalid input or state before the remaining operation can use it.
                width < 0.0) // Allow this final alternative to satisfy the branch condition.
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Continuous Cross-Entropy requires finite ordered bounds."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Keep the validation failure inside the guard condition.

            result[coordinate] = // Store this step's value in the selected entry of result.
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    minimum, // Use this as the first value in the max comparison.
                    scale * // Compare against this second value before choosing the max.
                    width); // Use the width as a factor in the product.
        } // Finish the current indexed update before advancing coordinate.

        return result; // Pass the resulting result back to the caller.
    } // End the lookup after resolving the requested value or its failure path.

    private static double ResolveDynamicStandardDeviationSmoothing( // Expose the result of resolve dynamic standard deviation smoothing through the double contract.
        double beta, // Receive the beta through the double contract.
        double exponent, // Receive the exponent through the double contract.
        int iteration) // Use the current iteration index supplied by the caller.
    { // Resolve the requested value from the available inputs and state.
        double t = // Keep the t local to the operation that uses it below.
            iteration; // Keep iteration as the initial t for this operation.

        double betaT = // Keep the beta t local to the operation that uses it below.
            beta - // Use the beta as the starting value of the difference.
            (beta * // Subtract this value from the first term.
             Math.Pow( // Apply the specified exponent to the supplied base.
                 1.0 - (1.0 / t), // Pass the difference of these values to Pow.
                 exponent)); // Supply exponent as input 2 to Pow.

        if (!double.IsFinite(betaT) || // Reject the invalid input or state before the remaining operation can use it.
            betaT <= 0.0 || // Allow this condition as an alternative to the preceding predicate.
            betaT > beta) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Dynamic Cross-Entropy smoothing produced an invalid coefficient."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Keep the validation failure inside the guard condition.

        return betaT; // Pass the resulting beta t back to the caller.
    } // End the lookup after resolving the requested value or its failure path.

    private static (double Minimum, double Maximum) // Name the values returned together so callers can distinguish the endpoints.
        GetSigmaRange( // Expose the result of get sigma range through the (double Minimum, double Maximum) contract.
            ReadOnlySpan<double> standardDeviation) // Receive the standard deviation through the ReadOnlySpan<double> contract.
    { // Resolve the requested value from the available inputs and state.
        double minimum = // Keep the minimum local to the operation that uses it below.
            double.PositiveInfinity; // Read the current positive infinity into the local minimum.

        double maximum = // Keep the maximum local to the operation that uses it below.
            0.0; // Provide the initial value for the maximum.

        for (int i = 0; // Process the indexed range using i to select the current entry.
             i < standardDeviation.Length; // Keep this pass within the range ending at standardDeviation.Length.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            double value = // Keep the value local to the operation that uses it below.
                standardDeviation[i]; // Provide the initial value for the value.

            minimum = // Replace the minimum with the value returned by Min.
                Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                    minimum, // Use this as the first value in the min comparison.
                    value); // Compare against this second value before choosing the min.

            maximum = // Replace the maximum with the value returned by Max.
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    maximum, // Use this as the first value in the max comparison.
                    value); // Compare against this second value before choosing the max.
        } // Finish the current indexed update before advancing i.

        return (minimum, maximum); // Return the result of this expression to the caller.
    } // End the lookup after resolving the requested value or its failure path.

    private static int CompareFitness( // Expose the result of compare fitness through the int contract.
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        double left, // Receive the left through the double contract.
        double right) // Receive the right through the double contract.
    { // Prepare the local state needed to produce the result of CompareFitness.
        if (sense.IsBetter(left, right)) // Use the predicate's outcome to decide whether to enter the guarded work.
        { // Enter the replacement path only for a better objective under the configured sense.
            return -1; // Return the signed result selected by this branch.
        } // Keep the improvement update within the successful comparison branch.

        if (sense.IsBetter(right, left)) // Use the predicate's outcome to decide whether to enter the guarded work.
        { // Enter the replacement path only for a better objective under the configured sense.
            return 1; // Return the ordering result selected by the comparison above.
        } // Keep the improvement update within the successful comparison branch.

        return 0; // Return the ordering result selected by the comparison above.
    } // End CompareFitness after resolving its result or failure path.

    private static void RequireFinite( // Perform require finite using the supplied inputs.
        double objective) // Use the objective value supplied by the caller.
    { // Limit intermediate state for RequireFinite to the current operation.
        if (!double.IsFinite(objective)) // Reject the invalid input or state before the remaining operation can use it.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Continuous Cross-Entropy requires finite objective values."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Keep the validation failure inside the guard condition.
    } // Return control to the caller after RequireFinite completes.

    private sealed class GaussianSampler // Keep the state and operations for GaussianSampler together.
    { // Keep the implementation and owned state for GaussianSampler within this type.
        private bool _hasSpare; // Keep the has spare as state owned by this type.
        private double _spare; // Keep the spare as state owned by this type.

        public double Next( // Expose the result of next through the double contract.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Prepare the local state needed to produce the result of Next.
            if (_hasSpare) // Use the has spare flag to select this path.
            { // Keep the work that depends on this condition within the guarded path.
                _hasSpare = false; // Set the has spare for later work on this path.
                return _spare; // Pass the resulting spare back to the caller.
            } // Rejoin the enclosing operation after handling this condition.

            double u1 = // Keep the u1 local to the operation that uses it below.
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    double.Epsilon, // Use this as the first value in the max comparison.
                    random.NextDouble()); // Compare against this second value before choosing the max.

            double u2 = // Keep the u2 local to the operation that uses it below.
                random.NextDouble(); // Draw the stochastic input from the current random source.

            if (!double.IsFinite(u1) || // Reject the invalid input or state before the remaining operation can use it.
                !double.IsFinite(u2) || // Allow this alternative condition to satisfy the check.
                u1 <= 0.0 || // Allow this condition as an alternative to the preceding predicate.
                u1 > 1.0 || // Allow this condition as an alternative to the preceding predicate.
                u2 < 0.0 || // Allow this condition as an alternative to the preceding predicate.
                u2 >= 1.0) // Allow this final alternative to satisfy the branch condition.
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "The random source returned an invalid uniform variate."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Keep the validation failure inside the guard condition.

            double radius = // Keep the radius local to the operation that uses it below.
                Math.Sqrt( // Take the square root of the expression assembled below.
                    -2.0 * // Use this value as a factor in the product.
                    Math.Log(u1)); // Use this value as a factor in the product.

            double angle = // Keep the angle local to the operation that uses it below.
                2.0 * // Use this value as a factor in the product.
                Math.PI * // Use this value as a factor in the product.
                u2; // Use this value as a factor in the product.

            double first = // Keep the first local to the operation that uses it below.
                radius * // Use the radius as a factor in the product.
                Math.Cos(angle); // Use this value as a factor in the product.

            _spare = // Set the spare for later work on this path.
                radius * // Use the radius as a factor in the product.
                Math.Sin(angle); // Use this value as a factor in the product.

            _hasSpare = true; // Set the has spare for later work on this path.
            return first; // Pass the resulting first back to the caller.
        } // End Next after resolving its result or failure path.
    } // End the scope of the members that make up GaussianSampler.
} // End the scope of the members that make up ContinuousCrossEntropyOptimizer.
