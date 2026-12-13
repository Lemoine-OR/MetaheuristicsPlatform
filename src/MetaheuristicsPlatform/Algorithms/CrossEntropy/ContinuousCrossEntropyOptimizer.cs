using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.CrossEntropy;

/// <summary>
/// Continuous Cross-Entropy Method using an independent normal sampling model,
/// elite maximum-likelihood updates and Kroese-Porotsky-Rubinstein dynamic
/// standard-deviation smoothing.
/// </summary>
public sealed class ContinuousCrossEntropyOptimizer :
    IMetaheuristic<double[], ContinuousCrossEntropyParameters>
{ // Keep the implementation and owned state for ContinuousCrossEntropyOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.ContinuousCrossEntropy,
            Name = "Cross-Entropy Method - Continuous Optimization",
            Acronym = "CE",
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Evolutionary, // Classify the algorithm by its use of evolutionary search mechanisms.
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.Adaptive | // Advertise the algorithm's adaptive update mechanism.
                MetaheuristicMechanism.MemoryBased,
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
            [ // Provide the following sequence in the order expected by its consumer.
                CrossEntropyReferences.KroesePorotskyRubinstein2006,
                CrossEntropyReferences.Rubinstein1999,
                CrossEntropyReferences.DeBoerKroeseMannorRubinstein2005
            ] // Complete the sequence before passing its elements to the next operation.
        };

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public ContinuousCrossEntropyParameters CreateDefaultParameters() => // Expose the default configuration separately from the active run.
        new();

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
                "Continuous Cross-Entropy requires ISpanContinuousOptimizationProblem.");
        } // Continue into the operation only when the guard permits it.

        IBoundedContinuousSearchSpace searchSpace =
            continuousProblem.SearchSpace;

        int dimension =
            searchSpace.Dimension;

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Continuous Cross-Entropy requires a positive dimension.");
        } // Continue into the operation only when the guard permits it.

        int sampleCount = // Track the sample count separately from the candidate data.
            parameters.SampleCount;

        int eliteCount = // Track the elite count separately from the candidate data.
            Math.Clamp( // Project the value into the lower and upper limits supplied below.
                (int)Math.Ceiling(
                    parameters.EliteFraction *
                    sampleCount),
                1,
                sampleCount - 1);

        double[] mean = // Compute the current mean once for the operations that follow.
            ResolveInitialMean( // Compute the current mean using the operation and inputs below.
                searchSpace, // Pass the search-space representation and bounds to ResolveInitialMean.
                parameters.InitialMean); // Use the configured initial mean for this operation.

        double[] standardDeviation =
            ResolveInitialStandardDeviation(
                searchSpace, // Pass the search-space representation and bounds to ResolveInitialStandardDeviation.
                parameters.InitialStandardDeviationScale, // Use the configured initial standard deviation scale for this operation.
                parameters.MinimumStandardDeviation); // Use the configured minimum standard deviation for this operation.

        double[][] samples =
            new double[sampleCount][];

        double[] objectiveValues = // Allocate storage for the objective coordinates before filling its entries.
            new double[sampleCount]; // Allocate the array that will hold the objective coordinates.

        int[] order =
            new int[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        { // Process the current item selected by the i index.
            samples[i] =
                new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

            order[i] = i;
        } // Finish the current indexed update before advancing i.

        double[] eliteMean =
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        double[] eliteStandardDeviation =
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        var gaussian =
            new GaussianSampler();

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new OptimizationContext<double[]>( // Create shared evaluation, stopping, and progress accounting for continuous vectors.
                Descriptor,
                problem, // Pass the problem definition to OptimizationContext<double[]>.
                solutionCloner, // Pass the solution snapshot policy to OptimizationContext<double[]>.
                stoppingCriterion, // Pass the configured stopping policy to OptimizationContext<double[]>.
                options, // Pass the configured execution controls to OptimizationContext<double[]>.
                callback, // Pass the progress observer to OptimizationContext<double[]>.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        (double minSigma, double maxSigma) =
            GetSigmaRange(
                standardDeviation);

        ContinuousCrossEntropyState state =
            new( // Construct the value that holds the current algorithm state.
                Iteration: 0, // Supply the iteration value explicitly at this interface boundary.
                Phase: CrossEntropyPhase.Sampling,
                SampleCount: sampleCount,
                EliteCount: eliteCount,
                MeanSmoothing: parameters.MeanSmoothing, // Use the configured mean smoothing for this operation.
                DynamicStandardDeviationSmoothing: // Use the configured standard deviation smoothing base for this operation.
                    parameters.StandardDeviationSmoothingBase,
                MinimumCoordinateStandardDeviation: minSigma,
                MaximumCoordinateStandardDeviation: maxSigma,
                IterationBestFitness: null); // Supply the iteration value explicitly at this interface boundary.

        context.Start(state); // Publish the initial state before advancing the search.

        for (int iteration = 1; // Index this pass using the configured iteration limit as its boundary.
             iteration <= parameters.MaximumIterations;
             iteration++) // Advance the current iteration index after accounting for the current item.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                state with
                {
                    Iteration = iteration - 1,
                    Phase = CrossEntropyPhase.Sampling,
                    IterationBestFitness = null
                };

            double? iterationBest =
                null;

            for (int sampleIndex = 0;
                 sampleIndex < sampleCount;
                 sampleIndex++) // Advance the sample index before processing the next candidate.
            { // Process the current item selected by the sampleIndex index.
                double[] sample =
                    samples[sampleIndex];

                for (int coordinate = 0; // Index this pass using the number of decision coordinates as its boundary.
                     coordinate < dimension;
                     coordinate++)
                { // Process the current item selected by the coordinate index.
                    sample[coordinate] =
                        mean[coordinate] + // Include the indexed entry from the current mean as an additive contribution.
                        (standardDeviation[coordinate] *
                         gaussian.Next(context.Random));
                } // Finish the current indexed update before advancing coordinate.

                searchSpace.Clamp(
                    sample.AsSpan());

                double objective = // Keep the candidate's scalar objective for the comparison or update below.
                    context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                        sample,
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.

                RequireFinite(
                    objective); // Pass the objective value to RequireFinite.

                objectiveValues[sampleIndex] = // Write the indexed entry from the objective coordinates into its indexed slot.
                    objective;

                if (!iterationBest.HasValue ||
                    problem.Sense.IsBetter(
                        objective, // Pass the objective value to IsBetter.
                        iterationBest.Value))
                { // Enter the replacement path only for a better objective under the configured sense.
                    iterationBest =
                        objective;
                } // Keep the improvement update within the successful comparison branch.

                StoppingDecision partialStop =
                    context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.

                if (partialStop.ShouldStop)
                { // Honor the current stop decision before attempting more search work.
                    // Never update the sampling distribution from a partial
                    // iteration. This preserves exact CE generation semantics.
                    return context.Complete( // Finalize the run using the stop decision and state supplied below.
                        partialStop,
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.
                } // Keep the termination handling within the positive stop branch.
            } // Finish the current indexed update before advancing sampleIndex.

            Array.Sort(
                order,
                (left, right) =>
                    CompareFitness(
                        problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                        objectiveValues[left], // Use the indexed entry from the objective coordinates as an input to the comparison.
                        objectiveValues[right])); // Use the indexed entry from the objective coordinates as an input to the comparison.

            Array.Clear(
                eliteMean,
                0,
                eliteMean.Length);

            for (int rank = 0;
                 rank < eliteCount;
                 rank++)
            { // Process the current item selected by the rank index.
                double[] elite =
                    samples[order[rank]];

                for (int coordinate = 0; // Index this pass using the number of decision coordinates as its boundary.
                     coordinate < dimension;
                     coordinate++)
                { // Process the current item selected by the coordinate index.
                    eliteMean[coordinate] +=
                        elite[coordinate];
                } // Finish the current indexed update before advancing coordinate.
            } // Finish the current indexed update before advancing rank.

            for (int coordinate = 0; // Index this pass using the number of decision coordinates as its boundary.
                 coordinate < dimension;
                 coordinate++)
            { // Process the current item selected by the coordinate index.
                eliteMean[coordinate] /=
                    eliteCount;
            } // Finish the current indexed update before advancing coordinate.

            Array.Clear(
                eliteStandardDeviation,
                0,
                eliteStandardDeviation.Length);

            for (int rank = 0;
                 rank < eliteCount;
                 rank++)
            { // Process the current item selected by the rank index.
                double[] elite =
                    samples[order[rank]];

                for (int coordinate = 0; // Index this pass using the number of decision coordinates as its boundary.
                     coordinate < dimension;
                     coordinate++)
                { // Process the current item selected by the coordinate index.
                    double delta =
                        elite[coordinate] -
                        eliteMean[coordinate];

                    eliteStandardDeviation[coordinate] +=
                        delta *
                        delta;
                } // Finish the current indexed update before advancing coordinate.
            } // Finish the current indexed update before advancing rank.

            for (int coordinate = 0; // Index this pass using the number of decision coordinates as its boundary.
                 coordinate < dimension;
                 coordinate++)
            { // Process the current item selected by the coordinate index.
                eliteStandardDeviation[coordinate] =
                    Math.Sqrt( // Take the square root of the expression assembled below.
                        eliteStandardDeviation[coordinate] /
                        eliteCount);
            } // Finish the current indexed update before advancing coordinate.

            double betaT =
                ResolveDynamicStandardDeviationSmoothing(
                    parameters.StandardDeviationSmoothingBase, // Use the configured standard deviation smoothing base for this operation.
                    parameters.DynamicSmoothingExponent, // Use the configured dynamic smoothing exponent for this operation.
                    iteration); // Pass the current iteration index to ResolveDynamicStandardDeviationSmoothing.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                state with
                {
                    Phase = CrossEntropyPhase.DistributionUpdate,
                    DynamicStandardDeviationSmoothing = betaT,
                    IterationBestFitness = iterationBest
                };

            for (int coordinate = 0; // Index this pass using the number of decision coordinates as its boundary.
                 coordinate < dimension;
                 coordinate++)
            { // Process the current item selected by the coordinate index.
                mean[coordinate] = // Write the indexed entry from the current mean into its indexed slot.
                    (parameters.MeanSmoothing *
                     eliteMean[coordinate]) +
                    ((1.0 - parameters.MeanSmoothing) *
                     mean[coordinate]); // Use the indexed entry from the current mean in the multiplicative term.

                double updatedSigma =
                    (betaT *
                     eliteStandardDeviation[coordinate]) +
                    ((1.0 - betaT) *
                     standardDeviation[coordinate]);

                if (!double.IsFinite(updatedSigma) ||
                    updatedSigma < 0.0)
                { // Reject values that fail the numeric validity check before further arithmetic.
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "Continuous Cross-Entropy produced an invalid standard deviation.");
                } // Keep the validation failure inside the guard condition.

                standardDeviation[coordinate] =
                    Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                        parameters.MinimumStandardDeviation, // Use the configured minimum standard deviation for this operation.
                        updatedSigma);
            } // Finish the current indexed update before advancing coordinate.

            (minSigma, maxSigma) =
                GetSigmaRange(
                    standardDeviation);

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                new ContinuousCrossEntropyState(
                    Iteration: iteration, // Capture the current iteration index in the state snapshot.
                    Phase: CrossEntropyPhase.CompletedIteration,
                    SampleCount: sampleCount,
                    EliteCount: eliteCount,
                    MeanSmoothing: parameters.MeanSmoothing, // Use the configured mean smoothing for this operation.
                    DynamicStandardDeviationSmoothing: betaT,
                    MinimumCoordinateStandardDeviation: minSigma,
                    MaximumCoordinateStandardDeviation: maxSigma,
                    IterationBestFitness: iterationBest); // Supply the iteration value explicitly at this interface boundary.

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                iterationBest,
                state); // Publish the algorithm-specific state after completing this iteration.

            StoppingDecision globalStop =
                context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            if (globalStop.ShouldStop)
            { // Honor the current stop decision before attempting more search work.
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    globalStop,
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            } // Keep the termination handling within the positive stop branch.

            if (maxSigma <=
                parameters.MinimumStandardDeviation *
                (1.0 + 1e-12))
            {
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    StoppingDecision.Stop(
                        "CrossEntropyDistributionConverged",
                        "All coordinate standard deviations reached the configured numerical floor."),
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            }
        } // Finish the current indexed update before advancing iteration.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop(
                "MaximumCrossEntropyIterations",
                "The configured continuous Cross-Entropy iteration limit was reached."),
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static double[] ResolveInitialMean(
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        double[]? configured)
    { // Resolve the requested value from the available inputs and state.
        int dimension =
            searchSpace.Dimension;

        if (configured is not null)
        { // Use the optional input only after verifying that it was supplied.
            if (configured.Length != dimension)
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "InitialMean dimension does not match the search space.",
                    nameof(configured));
            } // Continue into the operation only when the guard permits it.

            double[] result =
                (double[])configured.Clone();

            if (!searchSpace.Contains(result))
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                    nameof(configured),
                    "InitialMean must belong to the bounded search space.");
            } // Continue into the operation only when the guard permits it.

            return result;
        } // Rejoin the common path after processing the available optional input.

        double[] center =
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        ReadOnlySpan<double> lower =
            searchSpace.LowerBounds;

        ReadOnlySpan<double> upper =
            searchSpace.UpperBounds;

        for (int coordinate = 0; // Index this pass using the number of decision coordinates as its boundary.
             coordinate < dimension;
             coordinate++)
        { // Process the current item selected by the coordinate index.
            center[coordinate] =
                0.5 *
                (lower[coordinate] +
                 upper[coordinate]); // Include the indexed entry from the upper bound as an additive contribution.
        } // Finish the current indexed update before advancing coordinate.

        return center;
    } // End the lookup after resolving the requested value or its failure path.

    private static double[] ResolveInitialStandardDeviation(
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        double scale,
        double minimum)
    { // Resolve the requested value from the available inputs and state.
        double[] result =
            new double[searchSpace.Dimension];

        ReadOnlySpan<double> lower =
            searchSpace.LowerBounds;

        ReadOnlySpan<double> upper =
            searchSpace.UpperBounds;

        for (int coordinate = 0; // Walk the decision coordinates in representation order.
             coordinate < result.Length;
             coordinate++)
        { // Process the current item selected by the coordinate index.
            double width =
                upper[coordinate] -
                lower[coordinate]; // Use the indexed entry from the lower bound as the reference being subtracted.

            if (!double.IsFinite(width) ||
                width < 0.0)
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Continuous Cross-Entropy requires finite ordered bounds.");
            } // Keep the validation failure inside the guard condition.

            result[coordinate] =
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    minimum,
                    scale *
                    width);
        } // Finish the current indexed update before advancing coordinate.

        return result;
    } // End the lookup after resolving the requested value or its failure path.

    private static double ResolveDynamicStandardDeviationSmoothing(
        double beta,
        double exponent,
        int iteration)
    { // Resolve the requested value from the available inputs and state.
        double t =
            iteration;

        double betaT =
            beta -
            (beta *
             Math.Pow( // Apply the specified exponent to the supplied base.
                 1.0 - (1.0 / t),
                 exponent));

        if (!double.IsFinite(betaT) ||
            betaT <= 0.0 ||
            betaT > beta)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Dynamic Cross-Entropy smoothing produced an invalid coefficient.");
        } // Keep the validation failure inside the guard condition.

        return betaT;
    } // End the lookup after resolving the requested value or its failure path.

    private static (double Minimum, double Maximum)
        GetSigmaRange(
            ReadOnlySpan<double> standardDeviation)
    { // Resolve the requested value from the available inputs and state.
        double minimum =
            double.PositiveInfinity;

        double maximum =
            0.0;

        for (int i = 0;
             i < standardDeviation.Length;
             i++)
        { // Process the current item selected by the i index.
            double value =
                standardDeviation[i];

            minimum =
                Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                    minimum,
                    value);

            maximum =
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    maximum,
                    value);
        } // Finish the current indexed update before advancing i.

        return (minimum, maximum);
    } // End the lookup after resolving the requested value or its failure path.

    private static int CompareFitness(
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        double left,
        double right)
    { // Prepare the local state needed to produce the result of CompareFitness.
        if (sense.IsBetter(left, right))
        { // Enter the replacement path only for a better objective under the configured sense.
            return -1;
        } // Keep the improvement update within the successful comparison branch.

        if (sense.IsBetter(right, left))
        { // Enter the replacement path only for a better objective under the configured sense.
            return 1;
        } // Keep the improvement update within the successful comparison branch.

        return 0;
    } // End CompareFitness after resolving its result or failure path.

    private static void RequireFinite(
        double objective)
    { // Limit intermediate state for RequireFinite to the current operation.
        if (!double.IsFinite(objective))
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Continuous Cross-Entropy requires finite objective values.");
        } // Keep the validation failure inside the guard condition.
    } // Return control to the caller after RequireFinite completes.

    private sealed class GaussianSampler
    { // Keep the implementation and owned state for GaussianSampler within this type.
        private bool _hasSpare;
        private double _spare;

        public double Next(
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Prepare the local state needed to produce the result of Next.
            if (_hasSpare)
            {
                _hasSpare = false;
                return _spare;
            }

            double u1 =
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    double.Epsilon,
                    random.NextDouble());

            double u2 =
                random.NextDouble();

            if (!double.IsFinite(u1) ||
                !double.IsFinite(u2) ||
                u1 <= 0.0 ||
                u1 > 1.0 ||
                u2 < 0.0 ||
                u2 >= 1.0)
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "The random source returned an invalid uniform variate.");
            } // Keep the validation failure inside the guard condition.

            double radius =
                Math.Sqrt( // Take the square root of the expression assembled below.
                    -2.0 *
                    Math.Log(u1));

            double angle =
                2.0 *
                Math.PI *
                u2;

            double first =
                radius *
                Math.Cos(angle);

            _spare =
                radius *
                Math.Sin(angle);

            _hasSpare = true;
            return first;
        } // End Next after resolving its result or failure path.
    } // End the scope of the members that make up GaussianSampler.
} // End the scope of the members that make up ContinuousCrossEntropyOptimizer.
