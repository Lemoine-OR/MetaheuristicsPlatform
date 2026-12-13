using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.CMAES;

/// <summary>
/// Canonical full-covariance CMA-ES with positive logarithmic recombination,
/// rank-one/rank-mu covariance adaptation and cumulative step-size adaptation.
/// </summary>
public sealed class CmaEsOptimizer :
    IMetaheuristic<double[], CmaEsParameters>
{ // Keep the implementation and owned state for CmaEsOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.CmaEs,
            Name = "Covariance Matrix Adaptation Evolution Strategy", // Set the constructed object's name before using it.
            Acronym = "CMA-ES", // Set the constructed object's acronym before using it.
            SolutionModel = // Set the constructed object's solution model before using it.
                MetaheuristicSolutionModel.Population,
            Families = // Group the implementation under the scientific families listed below.
                MetaheuristicFamily.Evolutionary,
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.EvolutionaryOperators |
                MetaheuristicMechanism.Adaptive | // Advertise the algorithm's adaptive update mechanism.
                MetaheuristicMechanism.MemoryBased,
            SearchSpaces = // Declare the search-space representations supported by this catalog descriptor.
                SearchSpaceKind.Continuous,
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
            [ // Provide the following sequence in the order expected by its consumer.
                CmaEsReferences.HansenOstermeier2001,
                CmaEsReferences.HansenMullerKoumoutsakos2003
            ] // Complete the sequence before passing its elements to the next operation.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public CmaEsParameters CreateDefaultParameters() => // Expose the default configuration separately from the active run.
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
        CmaEsParameters parameters, // Algorithm-specific configuration for this run.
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

        if (problem is not
            ISpanContinuousOptimizationProblem continuousProblem)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new NotSupportedException( // Reject an operation outside the contract supported by this implementation.
                "CMA-ES requires ISpanContinuousOptimizationProblem.");
        } // Continue into the operation only when the guard permits it.

        int dimension =
            continuousProblem.SearchSpace.Dimension;

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "CMA-ES requires a positive search-space dimension.");
        } // Continue into the operation only when the guard permits it.

        int lambda =
            parameters.PopulationSize > 0 // Resolve lambda using the condition that selects the appropriate value.
                ? parameters.PopulationSize
                : 4 +
                  (int)Math.Floor(
                      3.0 *
                      Math.Log(dimension));

        lambda =
            Math.Max(2, lambda);

        int mu =
            parameters.ParentCount > 0
                ? parameters.ParentCount
                : lambda / 2;

        if (mu <= 0 || mu > lambda)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(parameters.ParentCount),
                "Resolved CMA-ES parent count must lie in [1,lambda].");
        } // Continue into the operation only when the guard permits it.

        double[] weights = // Compute the configured weight data once for the operations that follow.
            BuildPositiveWeights(mu); // Compute the configured weight data using the operation and inputs below.

        double squaredWeightSum = 0.0;

        for (int i = 0; i < weights.Length; i++) // Visit each element of weights in index order.
        { // Process the current item selected by the i index.
            squaredWeightSum +=
                weights[i] * // Use the indexed entry from the configured weight data in the multiplicative term.
                weights[i]; // Use the indexed entry from the configured weight data in the multiplicative term.
        } // Finish the current indexed update before advancing i.

        double muEffective =
            1.0 /
            squaredWeightSum;

        double n =
            dimension;

        double cSigma =
            (muEffective + 2.0) /
            (n + muEffective + 5.0);

        double dSigma =
            1.0 +
            (2.0 *
             Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                 0.0, // Use this as the first value in the max comparison.
                 Math.Sqrt( // Take the square root of the expression assembled below.
                     (muEffective - 1.0) /
                     (n + 1.0)) -
                 1.0)) +
            cSigma;

        double cC =
            (4.0 + (muEffective / n)) /
            (n + 4.0 +
             ((2.0 * muEffective) / n));

        double c1 =
            2.0 /
            (Math.Pow(n + 1.3, 2.0) +
             muEffective);

        double cMu =
            Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                1.0 - c1, // Use this as the first value in the min comparison.
                (2.0 * // Compare against this second value before choosing the min.
                 (muEffective -
                  2.0 +
                  (1.0 / muEffective))) /
                (Math.Pow(n + 2.0, 2.0) +
                 muEffective));

        double chiN =
            Math.Sqrt(n) *
            (1.0 -
             (1.0 / (4.0 * n)) +
             (1.0 / (21.0 * n * n)));

        double[] mean = // Compute the current mean once for the operations that follow.
            ResolveInitialMean( // Compute the current mean using the operation and inputs below.
                continuousProblem.SearchSpace, // Use the dimension and bounds from the checked continuous problem contract.
                parameters); // Pass the method-specific settings to ResolveInitialMean.

        double sigma =
            ResolveInitialStepSize( // Compute sigma from the inputs supplied in the following call.
                continuousProblem.SearchSpace, // Use the dimension and bounds from the checked continuous problem contract.
                parameters); // Pass the method-specific settings to ResolveInitialStepSize.

        double[] covariance =
            new double[dimension * dimension]; // Reserve the ordered storage for covariance before its entries are used.

        double[] eigenvectors =
            new double[dimension * dimension]; // Reserve the ordered storage for eigenvectors before its entries are used.

        double[] axisScales =
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
        { // Process the current item selected by the i index.
            covariance[(i * dimension) + i] = 1.0; // Store this step's value in the selected entry of covariance.
            eigenvectors[(i * dimension) + i] = 1.0; // Store this step's value in the selected entry of eigenvectors.
            axisScales[i] = 1.0; // Store this step's value in the selected entry of axisScales.
        } // Finish the current indexed update before advancing i.

        double conditionNumber = 1.0;

        double[] pSigma =
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        double[] pC =
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        double[][] population = // Allocate storage for the parent population before filling its entries.
            new double[lambda][]; // Allocate the array that will hold the parent population.

        double[][] normalizedSteps =
            new double[lambda][]; // Reserve the ordered storage for normalized steps before its entries are used.

        double[] fitness = // Allocate storage for the fitness data before filling its entries.
            new double[lambda]; // Allocate the array that will hold the fitness data.

        int[] order =
            new int[lambda]; // Reserve the ordered storage for order before its entries are used.

        for (int k = 0; k < lambda; k++)
        { // Process the current item selected by the k index.
            population[k] = // Write the indexed entry from the parent population into its indexed slot.
                new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

            normalizedSteps[k] = // Store this step's value in the selected entry of normalizedSteps.
                new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

            order[k] = k; // Store this step's value in the selected entry of order.
        } // Finish the current indexed update before advancing k.

        double[] z =
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        double[] transformed =
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        double[] deltaMean =
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        double[] whitenedDelta =
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        var gaussian =
            new CmaEsGaussianSampler(); // Construct the value used for gaussian before invoking its consumers.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new OptimizationContext<double[]>( // Create shared evaluation, stopping, and progress accounting for continuous vectors.
                Descriptor,
                problem, // Pass the problem definition to OptimizationContext<double[]>.
                solutionCloner, // Pass the solution snapshot policy to OptimizationContext<double[]>.
                stoppingCriterion, // Pass the configured stopping policy to OptimizationContext<double[]>.
                options, // Pass the configured execution controls to OptimizationContext<double[]>.
                callback, // Pass the progress observer to OptimizationContext<double[]>.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        CmaEsState state =
            new( // Construct the value that holds the current algorithm state.
                Generation: 0, // Set the generation input explicitly for the target-typed constructor.
                PopulationSize: lambda, // Set the population size input explicitly for the target-typed constructor.
                ParentCount: mu, // Set the parent count input explicitly for the target-typed constructor.
                StepSize: sigma, // Set the step size input explicitly for the target-typed constructor.
                ConditionNumberEstimate: conditionNumber, // Set the condition number estimate input explicitly for the target-typed constructor.
                GenerationBestFitness: null); // Set the generation best fitness input explicitly for the target-typed constructor.

        context.Start(state); // Publish the initial state before advancing the search.

        for (int generation = 1; // Index this pass using the configured generation limit as its boundary.
             generation <= parameters.MaximumGenerations; // Keep this pass within the range ending at parameters.MaximumGenerations.
             generation++) // Advance the current generation index after accounting for the current item.
        { // Process the current item selected by the generation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            double[] oldMean =
                (double[])mean.Clone();

            double? generationBest =
                null;

            for (int k = 0; k < lambda; k++)
            { // Process the current item selected by the k index.
                gaussian.Fill(
                    context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                    z);

                CmaEsSymmetricEigenSolver.Transform(
                    eigenvectors,
                    axisScales,
                    z,
                    transformed);

                double[] candidate = // Read the candidate solution from the relevant indexed position.
                    population[k];

                for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
                { // Process the current item selected by the i index.
                    candidate[i] = // Write the indexed entry from the candidate solution into its indexed slot.
                        oldMean[i] +
                        (sigma * transformed[i]);
                } // Finish the current indexed update before advancing i.

                continuousProblem.SearchSpace.Clamp(
                    candidate.AsSpan()); // Project this proposed value into the permitted interval.

                double[] step = // Read the size of the proposed update from the relevant indexed position.
                    normalizedSteps[k];

                for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
                { // Process the current item selected by the i index.
                    step[i] = // Write the indexed entry from the size of the proposed update into its indexed slot.
                        (candidate[i] -
                         oldMean[i]) /
                        sigma;
                } // Finish the current indexed update before advancing i.

                state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                    new CmaEsState(
                        Generation: generation - 1, // Set the generation input explicitly for CmaEsState.
                        PopulationSize: lambda, // Set the population size input explicitly for CmaEsState.
                        ParentCount: mu, // Set the parent count input explicitly for CmaEsState.
                        StepSize: sigma, // Set the step size input explicitly for CmaEsState.
                        ConditionNumberEstimate: conditionNumber, // Set the condition number estimate input explicitly for CmaEsState.
                        GenerationBestFitness: generationBest); // Set the generation best fitness input explicitly for CmaEsState.

                double objective = // Keep the candidate's scalar objective for the comparison or update below.
                    context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                        candidate, // Evaluate the proposed candidate through the run's accounting context.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.

                if (!double.IsFinite(objective))
                { // Reject values that fail the numeric validity check before further arithmetic.
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "CMA-ES requires finite objective values.");
                } // Keep the validation failure inside the guard condition.

                fitness[k] = // Write the indexed entry from the fitness data into its indexed slot.
                    objective;

                if (!generationBest.HasValue ||
                    problem.Sense.IsBetter(
                        objective, // Pass the objective value to IsBetter.
                        generationBest.Value))
                { // Enter the replacement path only for a better objective under the configured sense.
                    generationBest =
                        objective;
                } // Keep the improvement update within the successful comparison branch.

                StoppingDecision partialStop =
                    context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

                if (partialStop.ShouldStop)
                { // Honor the current stop decision before attempting more search work.
                    // No covariance/mean update from a partial generation.
                    return context.Complete( // Finalize the run using the stop decision and state supplied below.
                        partialStop,
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.
                } // Keep the termination handling within the positive stop branch.
            } // Finish the current indexed update before advancing k.

            Array.Sort(
                order,
                (left, right) =>
                    CompareFitness(
                        problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                        fitness[left], // Use the indexed entry from the fitness data as an input to the comparison.
                        fitness[right])); // Use the indexed entry from the fitness data as an input to the comparison.

            Array.Clear(
                mean, // Pass the current mean to Clear.
                0,
                mean.Length);

            for (int rank = 0; rank < mu; rank++)
            { // Process the current item selected by the rank index.
                int index =
                    order[rank];

                double weight = // Read the configured weight data from the relevant indexed position.
                    weights[rank];

                double[] candidate = // Read the candidate solution from the relevant indexed position.
                    population[index];

                for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
                { // Process the current item selected by the i index.
                    mean[i] += // Accumulate this contribution in the indexed entry from the current mean.
                        weight * // Use the configured weight data in the multiplicative term.
                        candidate[i]; // Use the indexed entry from the candidate solution in the multiplicative term.
                } // Finish the current indexed update before advancing i.
            } // Finish the current indexed update before advancing rank.

            for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
            { // Process the current item selected by the i index.
                deltaMean[i] = // Store this step's value in the selected entry of deltaMean.
                    (mean[i] -
                     oldMean[i]) /
                    sigma;
            } // Finish the current indexed update before advancing i.

            CmaEsSymmetricEigenSolver.ApplyInverseSquareRoot(
                eigenvectors,
                axisScales,
                deltaMean,
                whitenedDelta);

            double sigmaPathScale =
                Math.Sqrt( // Take the square root of the expression assembled below.
                    cSigma *
                    (2.0 - cSigma) *
                    muEffective);

            for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
            { // Process the current item selected by the i index.
                pSigma[i] = // Store this step's value in the selected entry of pSigma.
                    ((1.0 - cSigma) *
                     pSigma[i]) +
                    (sigmaPathScale *
                     whitenedDelta[i]);
            } // Finish the current indexed update before advancing i.

            double pSigmaNorm =
                EuclideanNorm(pSigma);

            double decayCorrection =
                Math.Sqrt( // Take the square root of the expression assembled below.
                    1.0 -
                    Math.Pow( // Apply the specified exponent to the supplied base.
                        1.0 - cSigma,
                        2.0 * generation));

            double normalizedPath =
                pSigmaNorm /
                (decayCorrection * chiN);

            bool hSigma =
                normalizedPath <
                (1.4 +
                 (2.0 / (n + 1.0)));

            double covariancePathScale =
                hSigma // Resolve covariance path scale using the condition that selects the appropriate value.
                    ? Math.Sqrt(
                          cC *
                          (2.0 - cC) *
                          muEffective)
                    : 0.0;

            for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
            { // Process the current item selected by the i index.
                pC[i] = // Store this step's value in the selected entry of pC.
                    ((1.0 - cC) *
                     pC[i]) +
                    (covariancePathScale *
                     deltaMean[i]);
            } // Finish the current indexed update before advancing i.

            double oldCovarianceFactor =
                1.0 -
                c1 -
                cMu +
                (hSigma
                    ? 0.0
                    : c1 *
                      cC *
                      (2.0 - cC));

            for (int row = 0; // Index this pass using the number of decision coordinates as its boundary.
                 row < dimension; // Keep this pass within the range ending at dimension.
                 row++) // Advance the traversal index only after processing the current entry.
            { // Process the current item selected by the row index.
                for (int column = 0;
                     column <= row; // Keep this pass within the range ending at row.
                     column++) // Advance the traversal index only after processing the current entry.
                { // Process the current item selected by the column index.
                    int rc =
                        (row * dimension) +
                        column;

                    double updated =
                        oldCovarianceFactor *
                        covariance[rc];

                    updated +=
                        c1 *
                        pC[row] *
                        pC[column];

                    double rankMu = 0.0;

                    for (int rank = 0;
                         rank < mu; // Keep this pass within the range ending at mu.
                         rank++) // Advance the traversal index only after processing the current entry.
                    { // Process the current item selected by the rank index.
                        int index =
                            order[rank];

                        double[] step = // Read the size of the proposed update from the relevant indexed position.
                            normalizedSteps[index];

                        rankMu +=
                            weights[rank] * // Use the indexed entry from the configured weight data in the multiplicative term.
                            step[row] * // Use the indexed entry from the size of the proposed update in the multiplicative term.
                            step[column]; // Use the indexed entry from the size of the proposed update in the multiplicative term.
                    } // Finish the current indexed update before advancing rank.

                    updated +=
                        cMu *
                        rankMu;

                    if (!double.IsFinite(updated))
                    { // Reject values that fail the numeric validity check before further arithmetic.
                        throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                            "CMA-ES covariance update became non-finite.");
                    } // Keep the validation failure inside the guard condition.

                    covariance[rc] = // Store this step's value in the selected entry of covariance.
                        updated;

                    covariance[ // Store this step's value in the selected entry of covariance.
                        (column * dimension) +
                        row] =
                        updated;
                } // Finish the current indexed update before advancing column.
            } // Finish the current indexed update before advancing row.

            sigma *=
                Math.Exp(
                    (cSigma / dSigma) *
                    ((pSigmaNorm / chiN) -
                     1.0));

            if (!double.IsFinite(sigma) ||
                sigma <= 0.0)
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "CMA-ES step-size adaptation produced an invalid sigma.");
            } // Keep the validation failure inside the guard condition.

            conditionNumber =
                CmaEsSymmetricEigenSolver.Decompose(
                    covariance,
                    dimension, // Pass the number of decision coordinates to Decompose.
                    parameters.MinimumCovarianceEigenvalue, // Use the configured minimum covariance eigenvalue for this operation.
                    eigenvectors,
                    axisScales);

            CmaEsSymmetricEigenSolver.ReconstructPositiveDefinite(
                eigenvectors,
                axisScales,
                covariance);

            if (!double.IsFinite(conditionNumber) ||
                conditionNumber <= 0.0)
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "CMA-ES covariance condition estimate is invalid.");
            } // Keep the validation failure inside the guard condition.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                new CmaEsState(
                    Generation: generation, // Capture the current generation index in the state snapshot.
                    PopulationSize: lambda, // Set the population size input explicitly for CmaEsState.
                    ParentCount: mu, // Set the parent count input explicitly for CmaEsState.
                    StepSize: sigma, // Set the step size input explicitly for CmaEsState.
                    ConditionNumberEstimate: conditionNumber, // Set the condition number estimate input explicitly for CmaEsState.
                    GenerationBestFitness: generationBest); // Set the generation best fitness input explicitly for CmaEsState.

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                generationBest,
                state); // Publish the algorithm-specific state after completing this iteration.

            StoppingDecision generationStop =
                context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

            if (generationStop.ShouldStop)
            { // Honor the current stop decision before attempting more search work.
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    generationStop,
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            } // Keep the termination handling within the positive stop branch.
        } // Finish the current indexed update before advancing generation.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop(
                "MaximumCmaEsGenerations",
                "The configured CMA-ES generation limit was reached."),
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static double[] BuildPositiveWeights(
        int parentCount) // Use the caller's parent count to scope this operation.
    { // Prepare the local state needed to produce the result of BuildPositiveWeights.
        double[] weights = // Allocate storage for the configured weight data before filling its entries.
            new double[parentCount]; // Allocate the array that will hold the configured weight data.

        double sum = 0.0; // Initialize the running sum before accumulating contributions.

        for (int rank = 0;
             rank < parentCount; // Keep this pass within the range ending at parentCount.
             rank++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the rank index.
            double weight =
                Math.Log( // Compute the configured weight data using the operation and inputs below.
                    parentCount + 0.5) -
                Math.Log(rank + 1.0); // Compute the configured weight data using the operation and inputs below.

            weights[rank] = // Write the indexed entry from the configured weight data into its indexed slot.
                weight;

            sum += // Accumulate this contribution in the running sum.
                weight;
        } // Finish the current indexed update before advancing rank.

        for (int rank = 0;
             rank < parentCount; // Keep this pass within the range ending at parentCount.
             rank++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the rank index.
            weights[rank] /= // Normalize the indexed entry from the configured weight data by the supplied divisor.
                sum;
        } // Finish the current indexed update before advancing rank.

        return weights; // Return the configured weight data to the caller.
    } // End BuildPositiveWeights after resolving its result or failure path.

    private static double[] ResolveInitialMean(
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        CmaEsParameters parameters) // Use the method-specific settings supplied by the caller.
    { // Resolve the requested value from the available inputs and state.
        int dimension =
            searchSpace.Dimension;

        if (parameters.InitialMean is not null)
        { // Use the optional input only after verifying that it was supplied.
            if (parameters.InitialMean.Length != dimension)
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "InitialMean dimension does not match the search space.",
                    nameof(parameters));
            } // Continue into the operation only when the guard permits it.

            double[] mean =
                (double[])parameters.InitialMean.Clone();

            if (!searchSpace.Contains(mean))
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                    nameof(parameters),
                    "InitialMean must belong to the bounded search space.");
            } // Continue into the operation only when the guard permits it.

            return mean; // Return the current mean to the caller.
        } // Rejoin the common path after processing the available optional input.

        double[] center =
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        ReadOnlySpan<double> lower =
            searchSpace.LowerBounds;

        ReadOnlySpan<double> upper =
            searchSpace.UpperBounds;

        for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
        { // Process the current item selected by the i index.
            center[i] = // Store this step's value in the selected entry of center.
                0.5 *
                (lower[i] + upper[i]);
        } // Finish the current indexed update before advancing i.

        return center; // Pass the resulting center back to the caller.
    } // End the lookup after resolving the requested value or its failure path.

    private static double ResolveInitialStepSize(
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        CmaEsParameters parameters) // Use the method-specific settings supplied by the caller.
    { // Resolve the requested value from the available inputs and state.
        if (parameters.InitialStepSize.HasValue)
        {
            return parameters.InitialStepSize.Value;
        }

        ReadOnlySpan<double> lower =
            searchSpace.LowerBounds;

        ReadOnlySpan<double> upper =
            searchSpace.UpperBounds;

        double squaredWidthSum = 0.0;

        for (int i = 0; i < searchSpace.Dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
        { // Process the current item selected by the i index.
            double width =
                upper[i] -
                lower[i]; // Use the indexed entry from the lower bound as the reference being subtracted.

            squaredWidthSum +=
                width * width;
        } // Finish the current indexed update before advancing i.

        double rmsWidth =
            Math.Sqrt( // Take the square root of the expression assembled below.
                squaredWidthSum /
                searchSpace.Dimension); // Use the number of decision coordinates as the normalization divisor.

        double sigma =
            0.3 *
            rmsWidth;

        if (!double.IsFinite(sigma) ||
            sigma <= 0.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Unable to derive a valid default CMA-ES initial step size.");
        } // Keep the validation failure inside the guard condition.

        return sigma; // Pass the resulting sigma back to the caller.
    } // End the lookup after resolving the requested value or its failure path.

    private static double EuclideanNorm(
        ReadOnlySpan<double> vector)
    { // Prepare the local state needed to produce the result of EuclideanNorm.
        double squared = 0.0;

        for (int i = 0; i < vector.Length; i++) // Visit each element of vector in index order.
        { // Process the current item selected by the i index.
            squared +=
                vector[i] *
                vector[i];
        } // Finish the current indexed update before advancing i.

        return Math.Sqrt(squared);
    } // End EuclideanNorm after resolving its result or failure path.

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
} // End the scope of the members that make up CmaEsOptimizer.
