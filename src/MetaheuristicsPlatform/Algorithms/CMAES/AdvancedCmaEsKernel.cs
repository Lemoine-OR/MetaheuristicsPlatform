using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.CMAES;

internal enum AdvancedCmaEsMode
{
    ActiveFullCovariance = 0,
    SeparableCovariance = 1
}

internal static class AdvancedCmaEsKernel
{ // Keep the implementation and owned state for AdvancedCmaEsKernel within this type.
    public static OptimizationResult<double[]> Optimize(
        MetaheuristicDescriptor descriptor,
        AdvancedCmaEsMode mode,
        IOptimizationProblem<double[]> problem,
        CmaEsParameters parameters,
        ISolutionCloner<double[]> solutionCloner,
        IStoppingCriterion stoppingCriterion, // Receive the policy that decides when to stop at a checkpoint.
        OptimizationOptions? options,
        IOptimizationCallback<double[]>? callback,
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(descriptor); // Require the metadata record before resolving the catalog entry.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.
        ArgumentNullException.ThrowIfNull(stoppingCriterion); // Require the policy that controls termination at search checkpoints.

        parameters.Validate(); // Reject inconsistent search settings before using them.

        if (problem is not ISpanContinuousOptimizationProblem continuousProblem) // Require the bounded continuous span contract before using its representation-specific path.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new NotSupportedException(
                "Advanced CMA-ES requires ISpanContinuousOptimizationProblem.");
        } // Continue into the operation only when the guard permits it.

        int dimension = continuousProblem.SearchSpace.Dimension; // Read the representation dimension from the configured search space.

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Advanced CMA-ES requires a positive search-space dimension.");
        } // Continue into the operation only when the guard permits it.

        int lambda =
            parameters.PopulationSize > 0
                ? parameters.PopulationSize
                : 4 + (int)Math.Floor(3.0 * Math.Log(dimension));

        lambda = Math.Max(2, lambda);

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

        if (mode == AdvancedCmaEsMode.ActiveFullCovariance &&
            mu >= lambda)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(parameters.ParentCount),
                "Active CMA-ES requires at least one non-parent offspring.");
        } // Continue into the operation only when the guard permits it.

        double[] positiveWeights = BuildPositiveWeights(mu);
        double squaredWeightSum = 0.0;

        for (int i = 0; i < positiveWeights.Length; i++) // Visit each element of positiveWeights in index order.
        { // Process the current item selected by the i index.
            squaredWeightSum +=
                positiveWeights[i] *
                positiveWeights[i];
        } // Finish the current indexed update before advancing i.

        double muEffective =
            1.0 / squaredWeightSum;

        double n = dimension;

        double cSigma =
            mode == AdvancedCmaEsMode.SeparableCovariance
                ? (muEffective + 2.0) /
                  (n + muEffective + 3.0)
                : (muEffective + 2.0) /
                  (n + muEffective + 5.0);

        double dSigma =
            1.0 +
            cSigma +
            (2.0 *
             Math.Max(
                 0.0,
                 Math.Sqrt(
                     (muEffective - 1.0) /
                     (n + 1.0)) -
                 1.0));

        double cC =
            mode == AdvancedCmaEsMode.SeparableCovariance
                ? 4.0 / (n + 4.0)
                : (4.0 + (muEffective / n)) /
                  (n + 4.0 + ((2.0 * muEffective) / n));

        double c1 =
            2.0 /
            (Math.Pow(n + 1.3, 2.0) +
             muEffective);

        double cMu =
            Math.Min(
                1.0 - c1,
                (2.0 *
                 (muEffective -
                  2.0 +
                  (1.0 / muEffective))) /
                (Math.Pow(n + 2.0, 2.0) +
                 muEffective));

        double cCovSeparable =
            ResolveSeparableCovarianceLearningRate(
                n,
                muEffective);

        double[] activeWeights =
            mode == AdvancedCmaEsMode.ActiveFullCovariance
                ? BuildActiveWeights(
                    lambda,
                    mu,
                    positiveWeights,
                    n,
                    muEffective,
                    c1,
                    cMu)
                : positiveWeights;

        double chiN =
            Math.Sqrt(n) *
            (1.0 -
             (1.0 / (4.0 * n)) +
             (1.0 / (21.0 * n * n)));

        double[] mean =
            ResolveInitialMean(
                continuousProblem.SearchSpace,
                parameters);

        double sigma =
            ResolveInitialStepSize(
                continuousProblem.SearchSpace,
                parameters);

        double[] pSigma = new double[dimension];
        double[] pC = new double[dimension];

        double[] covariance =
            mode == AdvancedCmaEsMode.ActiveFullCovariance
                ? new double[dimension * dimension]
                : Array.Empty<double>();

        double[] eigenvectors =
            mode == AdvancedCmaEsMode.ActiveFullCovariance
                ? new double[dimension * dimension]
                : Array.Empty<double>();

        double[] axisScales =
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        double[] variances =
            mode == AdvancedCmaEsMode.SeparableCovariance
                ? new double[dimension]
                : Array.Empty<double>();

        for (int i = 0; i < dimension; i++)
        { // Process the current item selected by the i index.
            axisScales[i] = 1.0;

            if (mode == AdvancedCmaEsMode.ActiveFullCovariance)
            {
                covariance[(i * dimension) + i] = 1.0;
                eigenvectors[(i * dimension) + i] = 1.0;
            }
            else
            { // Handle the complementary case after the preceding condition failed.
                variances[i] = 1.0;
            }
        } // Finish the current indexed update before advancing i.

        double conditionNumber = 1.0;

        double[][] population =
            new double[lambda][];

        double[][] normalizedSteps =
            new double[lambda][];

        double[] fitness =
            new double[lambda];

        int[] order =
            new int[lambda];

        for (int k = 0; k < lambda; k++)
        { // Process the current item selected by the k index.
            population[k] = new double[dimension];
            normalizedSteps[k] = new double[dimension];
            order[k] = k;
        } // Finish the current indexed update before advancing k.

        double[] z = new double[dimension];
        double[] transformed = new double[dimension];
        double[] deltaMean = new double[dimension];
        double[] whitenedDelta = new double[dimension];
        double[] negativeWhitened = new double[dimension];
        double[] activeStepScale = new double[lambda];

        var gaussian =
            new CmaEsGaussianSampler();

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new OptimizationContext<double[]>(
                descriptor,
                problem,
                solutionCloner,
                stoppingCriterion,
                options,
                callback,
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        CmaEsState state =
            new(
                Generation: 0,
                PopulationSize: lambda,
                ParentCount: mu,
                StepSize: sigma,
                ConditionNumberEstimate: conditionNumber,
                GenerationBestFitness: null);

        context.Start(state); // Publish the initial state before advancing the search.

        for (int generation = 1;
             generation <= parameters.MaximumGenerations;
             generation++)
        { // Process the current item selected by the generation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            double[] oldMean =
                (double[])mean.Clone();

            double? generationBest = null;

            for (int k = 0; k < lambda; k++)
            { // Process the current item selected by the k index.
                gaussian.Fill(
                    context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                    z);

                if (mode == AdvancedCmaEsMode.ActiveFullCovariance)
                {
                    CmaEsSymmetricEigenSolver.Transform(
                        eigenvectors,
                        axisScales,
                        z,
                        transformed);
                }
                else
                { // Handle the complementary case after the preceding condition failed.
                    for (int i = 0; i < dimension; i++)
                    { // Process the current item selected by the i index.
                        transformed[i] =
                            axisScales[i] *
                            z[i];
                    } // Finish the current indexed update before advancing i.
                }

                double[] candidate =
                    population[k];

                for (int i = 0; i < dimension; i++)
                { // Process the current item selected by the i index.
                    candidate[i] =
                        oldMean[i] +
                        (sigma * transformed[i]);
                } // Finish the current indexed update before advancing i.

                continuousProblem.SearchSpace.Clamp(
                    candidate.AsSpan());

                double[] step =
                    normalizedSteps[k];

                for (int i = 0; i < dimension; i++)
                { // Process the current item selected by the i index.
                    step[i] =
                        (candidate[i] -
                         oldMean[i]) /
                        sigma;
                } // Finish the current indexed update before advancing i.

                state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                    new CmaEsState(
                        Generation: generation - 1,
                        PopulationSize: lambda,
                        ParentCount: mu,
                        StepSize: sigma,
                        ConditionNumberEstimate: conditionNumber,
                        GenerationBestFitness: generationBest);

                double objective = // Keep the candidate's scalar objective for the comparison or update below.
                    context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                        candidate, // Evaluate the proposed candidate through the run's accounting context.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.

                if (!double.IsFinite(objective))
                { // Reject values that fail the numeric validity check before further arithmetic.
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "Advanced CMA-ES requires finite objective values.");
                } // Keep the validation failure inside the guard condition.

                fitness[k] = objective;

                if (!generationBest.HasValue ||
                    problem.Sense.IsBetter(
                        objective,
                        generationBest.Value))
                {
                    generationBest = objective;
                }

                StoppingDecision partialStop =
                    context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

                if (partialStop.ShouldStop)
                {
                    // Never update the distribution from a partial generation.
                    return context.Complete( // Finalize the run using the stop decision and state supplied below.
                        partialStop,
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.
                }
            } // Finish the current indexed update before advancing k.

            Array.Sort(
                order,
                (left, right) =>
                    CompareFitness(
                        problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                        fitness[left],
                        fitness[right]));

            Array.Clear(
                mean,
                0,
                mean.Length);

            for (int rank = 0; rank < mu; rank++)
            { // Process the current item selected by the rank index.
                int index = order[rank];
                double weight = positiveWeights[rank];
                double[] candidate = population[index];

                for (int i = 0; i < dimension; i++)
                { // Process the current item selected by the i index.
                    mean[i] +=
                        weight *
                        candidate[i];
                } // Finish the current indexed update before advancing i.
            } // Finish the current indexed update before advancing rank.

            for (int i = 0; i < dimension; i++)
            { // Process the current item selected by the i index.
                deltaMean[i] =
                    (mean[i] -
                     oldMean[i]) /
                    sigma;
            } // Finish the current indexed update before advancing i.

            if (mode == AdvancedCmaEsMode.ActiveFullCovariance)
            {
                CmaEsSymmetricEigenSolver.ApplyInverseSquareRoot(
                    eigenvectors,
                    axisScales,
                    deltaMean,
                    whitenedDelta);
            }
            else
            { // Handle the complementary case after the preceding condition failed.
                for (int i = 0; i < dimension; i++)
                { // Process the current item selected by the i index.
                    whitenedDelta[i] =
                        deltaMean[i] /
                        axisScales[i];
                } // Finish the current indexed update before advancing i.
            }

            double sigmaPathScale =
                Math.Sqrt(
                    cSigma *
                    (2.0 - cSigma) *
                    muEffective);

            for (int i = 0; i < dimension; i++)
            { // Process the current item selected by the i index.
                pSigma[i] =
                    ((1.0 - cSigma) *
                     pSigma[i]) +
                    (sigmaPathScale *
                     whitenedDelta[i]);
            } // Finish the current indexed update before advancing i.

            double pSigmaNorm =
                EuclideanNorm(pSigma);

            double decayCorrection =
                Math.Sqrt(
                    1.0 -
                    Math.Pow(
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
                hSigma
                    ? Math.Sqrt(
                        cC *
                        (2.0 - cC) *
                        muEffective)
                    : 0.0;

            for (int i = 0; i < dimension; i++)
            { // Process the current item selected by the i index.
                pC[i] =
                    ((1.0 - cC) *
                     pC[i]) +
                    (covariancePathScale *
                     deltaMean[i]);
            } // Finish the current indexed update before advancing i.

            if (mode == AdvancedCmaEsMode.ActiveFullCovariance)
            {
                UpdateActiveFullCovariance(
                    covariance,
                    eigenvectors,
                    axisScales,
                    normalizedSteps,
                    order,
                    activeWeights,
                    activeStepScale,
                    negativeWhitened,
                    dimension,
                    mu,
                    c1,
                    cMu,
                    cC,
                    hSigma,
                    pC);

                conditionNumber =
                    CmaEsSymmetricEigenSolver.Decompose(
                        covariance,
                        dimension,
                        parameters.MinimumCovarianceEigenvalue,
                        eigenvectors,
                        axisScales);

                CmaEsSymmetricEigenSolver.ReconstructPositiveDefinite(
                    eigenvectors,
                    axisScales,
                    covariance);
            }
            else
            { // Handle the complementary case after the preceding condition failed.
                conditionNumber =
                    UpdateSeparableCovariance(
                        variances,
                        axisScales,
                        normalizedSteps,
                        order,
                        positiveWeights,
                        dimension,
                        muEffective,
                        cCovSeparable,
                        cC,
                        hSigma,
                        pC,
                        parameters.MinimumCovarianceEigenvalue);
            }

            sigma *=
                Math.Exp(
                    (cSigma / dSigma) *
                    ((pSigmaNorm / chiN) -
                     1.0));

            if (!double.IsFinite(sigma) ||
                sigma <= 0.0)
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Advanced CMA-ES step-size adaptation produced an invalid sigma.");
            } // Keep the validation failure inside the guard condition.

            if (!double.IsFinite(conditionNumber) ||
                conditionNumber <= 0.0)
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Advanced CMA-ES covariance condition estimate is invalid.");
            } // Keep the validation failure inside the guard condition.

            state = // Replace the previous progress snapshot with the state prepared for this checkpoint.
                new CmaEsState(
                    Generation: generation,
                    PopulationSize: lambda,
                    ParentCount: mu,
                    StepSize: sigma,
                    ConditionNumberEstimate: conditionNumber,
                    GenerationBestFitness: generationBest);

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                generationBest,
                state); // Publish the algorithm-specific state after completing this iteration.

            StoppingDecision generationStop =
                context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

            if (generationStop.ShouldStop)
            {
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    generationStop,
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            }
        } // Finish the current indexed update before advancing generation.

        string criterion =
            mode == AdvancedCmaEsMode.ActiveFullCovariance
                ? "MaximumActiveCmaEsGenerations"
                : "MaximumSeparableCmaEsGenerations";

        string message =
            mode == AdvancedCmaEsMode.ActiveFullCovariance
                ? "The configured Active CMA-ES generation limit was reached."
                : "The configured sep-CMA-ES generation limit was reached.";

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop(
                criterion,
                message),
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static void UpdateActiveFullCovariance(
        double[] covariance,
        double[] eigenvectors,
        double[] axisScales,
        double[][] normalizedSteps,
        int[] order,
        double[] activeWeights,
        double[] activeStepScale,
        double[] negativeWhitened,
        int dimension,
        int parentCount,
        double c1,
        double cMu,
        double cC,
        bool hSigma,
        double[] pC)
    { // Keep the intermediate state for UpdateActiveFullCovariance local to this update.
        double weightSum = 0.0;

        for (int rank = 0; rank < activeWeights.Length; rank++) // Visit each element of activeWeights in index order.
        { // Process the current item selected by the rank index.
            weightSum += activeWeights[rank];
            activeStepScale[rank] = 1.0;
        } // Finish the current indexed update before advancing rank.

        for (int rank = parentCount;
             rank < activeWeights.Length;
             rank++)
        { // Process the current item selected by the rank index.
            int index = order[rank];

            CmaEsSymmetricEigenSolver.ApplyInverseSquareRoot(
                eigenvectors,
                axisScales,
                normalizedSteps[index],
                negativeWhitened);

            double normSquared = 0.0;

            for (int i = 0; i < dimension; i++)
            { // Process the current item selected by the i index.
                normSquared +=
                    negativeWhitened[i] *
                    negativeWhitened[i];
            } // Finish the current indexed update before advancing i.

            activeStepScale[rank] =
                dimension /
                Math.Max(
                    double.Epsilon,
                    normSquared);
        } // Finish the current indexed update before advancing rank.

        double oldCovarianceFactor =
            1.0 -
            c1 -
            (cMu * weightSum) +
            (hSigma
                ? 0.0
                : c1 *
                  cC *
                  (2.0 - cC));

        for (int row = 0; row < dimension; row++)
        { // Process the current item selected by the row index.
            for (int column = 0; column <= row; column++)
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

                double rankUpdate = 0.0;

                for (int rank = 0;
                     rank < activeWeights.Length;
                     rank++)
                { // Process the current item selected by the rank index.
                    int index = order[rank];
                    double[] step = normalizedSteps[index];

                    rankUpdate +=
                        activeWeights[rank] *
                        activeStepScale[rank] *
                        step[row] *
                        step[column];
                } // Finish the current indexed update before advancing rank.

                updated +=
                    cMu *
                    rankUpdate;

                if (!double.IsFinite(updated))
                { // Reject values that fail the numeric validity check before further arithmetic.
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "Active CMA-ES covariance update became non-finite.");
                } // Keep the validation failure inside the guard condition.

                covariance[rc] =
                    updated;

                covariance[
                    (column * dimension) +
                    row] =
                    updated;
            } // Finish the current indexed update before advancing column.
        } // Finish the current indexed update before advancing row.

    } // Finish the update before the next search step observes the resulting state.

    private static double UpdateSeparableCovariance(
        double[] variances,
        double[] axisScales,
        double[][] normalizedSteps,
        int[] order,
        double[] positiveWeights,
        int dimension,
        double muEffective,
        double cCov,
        double cC,
        bool hSigma,
        double[] pC,
        double minimumEigenvalue)
    { // Keep the intermediate state for UpdateSeparableCovariance local to this update.
        double minVariance =
            double.PositiveInfinity;

        double maxVariance =
            0.0;

        for (int coordinate = 0;
             coordinate < dimension;
             coordinate++)
        { // Process the current item selected by the coordinate index.
            double rankMu = 0.0;

            for (int rank = 0;
                 rank < positiveWeights.Length;
                 rank++)
            { // Process the current item selected by the rank index.
                double step =
                    normalizedSteps[
                        order[rank]][coordinate];

                rankMu +=
                    positiveWeights[rank] *
                    step *
                    step;
            } // Finish the current indexed update before advancing rank.

            double retention =
                1.0 -
                cCov +
                (hSigma
                    ? 0.0
                    : (cCov / muEffective) *
                      cC *
                      (2.0 - cC));

            double updated =
                (retention *
                 variances[coordinate]) +
                ((cCov / muEffective) *
                 pC[coordinate] *
                 pC[coordinate]) +
                (cCov *
                 (1.0 - (1.0 / muEffective)) *
                 rankMu);

            if (!double.IsFinite(updated))
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "sep-CMA-ES diagonal covariance update became non-finite.");
            } // Keep the validation failure inside the guard condition.

            updated =
                Math.Max(
                    minimumEigenvalue,
                    updated);

            variances[coordinate] =
                updated;

            axisScales[coordinate] =
                Math.Sqrt(updated);

            minVariance =
                Math.Min(
                    minVariance,
                    updated);

            maxVariance =
                Math.Max(
                    maxVariance,
                    updated);
        } // Finish the current indexed update before advancing coordinate.

        return
            maxVariance /
            minVariance;
    } // Finish the update before the next search step observes the resulting state.

    private static double[] BuildPositiveWeights(
        int parentCount)
    {
        double[] weights =
            new double[parentCount];

        double sum = 0.0;

        for (int rank = 0;
             rank < parentCount;
             rank++)
        { // Process the current item selected by the rank index.
            double weight =
                Math.Log(
                    parentCount + 0.5) -
                Math.Log(rank + 1.0);

            weights[rank] = weight;
            sum += weight;
        } // Finish the current indexed update before advancing rank.

        for (int rank = 0;
             rank < parentCount;
             rank++)
        { // Process the current item selected by the rank index.
            weights[rank] /= sum;
        } // Finish the current indexed update before advancing rank.

        return weights;
    }

    private static double[] BuildActiveWeights(
        int populationSize,
        int parentCount,
        double[] positiveWeights,
        double dimension,
        double muEffectivePositive,
        double c1,
        double cMu)
    {
        if (cMu <= 0.0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(parentCount),
                "Active CMA-ES requires a parent configuration with positive rank-mu learning rate.");
        } // Continue into the operation only when the guard permits it.

        double[] weights =
            new double[populationSize];

        for (int i = 0; i < parentCount; i++)
        { // Process the current item selected by the i index.
            weights[i] = positiveWeights[i];
        } // Finish the current indexed update before advancing i.

        double negativeAbsoluteSum = 0.0;
        double negativeSquaredSum = 0.0;

        double zeroCrossing =
            (populationSize + 1.0) /
            2.0;

        for (int rank = parentCount;
             rank < populationSize;
             rank++)
        { // Process the current item selected by the rank index.
            double rawWeight =
                Math.Log(zeroCrossing) -
                Math.Log(rank + 1.0);

            if (rawWeight >= 0.0)
            {
                // A custom parent count may stop before the canonical
                // positive-weight boundary. Such omitted positive ranks
                // contribute zero rather than being reinterpreted as
                // negative covariance information.
                weights[rank] = 0.0;
                continue;
            }

            double magnitude =
                -rawWeight;

            weights[rank] =
                rawWeight;

            negativeAbsoluteSum += magnitude;
            negativeSquaredSum +=
                magnitude *
                magnitude;
        } // Finish the current indexed update before advancing rank.

        if (negativeAbsoluteSum <= 0.0 ||
            negativeSquaredSum <= 0.0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(parentCount),
                "Active CMA-ES requires at least one strictly negative ranked covariance weight.");
        } // Continue into the operation only when the guard permits it.

        double muEffectiveNegative =
            (negativeAbsoluteSum *
             negativeAbsoluteSum) /
            negativeSquaredSum;

        double alphaMu =
            1.0 +
            (c1 / cMu);

        double alphaMuEffective =
            1.0 +
            ((2.0 * muEffectiveNegative) /
             (muEffectivePositive + 2.0));

        double alphaPositiveDefinite =
            (1.0 - c1 - cMu) /
            (dimension * cMu);

        double negativeMass =
            Math.Max(
                0.0,
                Math.Min(
                    alphaMu,
                    Math.Min(
                        alphaMuEffective,
                        alphaPositiveDefinite)));

        for (int rank = parentCount;
             rank < populationSize;
             rank++)
        { // Process the current item selected by the rank index.
            weights[rank] =
                (weights[rank] /
                 negativeAbsoluteSum) *
                negativeMass;
        } // Finish the current indexed update before advancing rank.

        return weights;
    }

    private static double ResolveSeparableCovarianceLearningRate(
        double dimension,
        double muEffective)
    {
        double defaultRate =
            (1.0 / muEffective) *
            (2.0 /
             Math.Pow(
                 dimension + Math.Sqrt(2.0),
                 2.0));

        defaultRate +=
            (1.0 - (1.0 / muEffective)) *
            Math.Min(
                1.0,
                ((2.0 * muEffective) - 1.0) /
                (Math.Pow(dimension + 2.0, 2.0) +
                 muEffective));

        return
            Math.Min(
                1.0,
                ((dimension + 2.0) / 3.0) *
                defaultRate);
    }

    private static double[] ResolveInitialMean(
        IBoundedContinuousSearchSpace searchSpace,
        CmaEsParameters parameters)
    {
        int dimension = searchSpace.Dimension;

        if (parameters.InitialMean is not null)
        {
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

            return mean;
        }

        double[] center =
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        ReadOnlySpan<double> lower =
            searchSpace.LowerBounds;

        ReadOnlySpan<double> upper =
            searchSpace.UpperBounds;

        for (int i = 0; i < dimension; i++)
        { // Process the current item selected by the i index.
            center[i] =
                0.5 *
                (lower[i] + upper[i]);
        } // Finish the current indexed update before advancing i.

        return center;
    }

    private static double ResolveInitialStepSize(
        IBoundedContinuousSearchSpace searchSpace,
        CmaEsParameters parameters)
    {
        if (parameters.InitialStepSize.HasValue)
        {
            return parameters.InitialStepSize.Value;
        }

        ReadOnlySpan<double> lower =
            searchSpace.LowerBounds;

        ReadOnlySpan<double> upper =
            searchSpace.UpperBounds;

        double squaredWidthSum = 0.0;

        for (int i = 0; i < searchSpace.Dimension; i++)
        { // Process the current item selected by the i index.
            double width =
                upper[i] -
                lower[i];

            squaredWidthSum +=
                width *
                width;
        } // Finish the current indexed update before advancing i.

        double rmsWidth =
            Math.Sqrt(
                squaredWidthSum /
                searchSpace.Dimension);

        double sigma =
            0.3 *
            rmsWidth;

        if (!double.IsFinite(sigma) ||
            sigma <= 0.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Unable to derive a valid default Advanced CMA-ES initial step size.");
        } // Keep the validation failure inside the guard condition.

        return sigma;
    }

    private static double EuclideanNorm(
        ReadOnlySpan<double> vector)
    {
        double squared = 0.0;

        for (int i = 0; i < vector.Length; i++) // Visit each element of vector in index order.
        { // Process the current item selected by the i index.
            squared +=
                vector[i] *
                vector[i];
        } // Finish the current indexed update before advancing i.

        return Math.Sqrt(squared);
    }

    private static int CompareFitness(
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        double left,
        double right)
    {
        if (sense.IsBetter(left, right))
        {
            return -1;
        }

        if (sense.IsBetter(right, left))
        {
            return 1;
        }

        return 0;
    }
} // End the scope of the members that make up AdvancedCmaEsKernel.
