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
        new()
        {
            Id = MetaheuristicAlgorithmIds.CmaEs,
            Name = "Covariance Matrix Adaptation Evolution Strategy",
            Acronym = "CMA-ES",
            SolutionModel =
                MetaheuristicSolutionModel.Population,
            Families =
                MetaheuristicFamily.Evolutionary,
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.EvolutionaryOperators |
                MetaheuristicMechanism.Adaptive |
                MetaheuristicMechanism.MemoryBased,
            SearchSpaces =
                SearchSpaceKind.Continuous,
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
            [
                CmaEsReferences.HansenOstermeier2001,
                CmaEsReferences.HansenMullerKoumoutsakos2003
            ]
        };

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public CmaEsParameters CreateDefaultParameters() => // Expose the default configuration separately from the active run.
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
        {
            throw new NotSupportedException(
                "CMA-ES requires ISpanContinuousOptimizationProblem.");
        }

        int dimension =
            continuousProblem.SearchSpace.Dimension;

        if (dimension <= 0)
        {
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "CMA-ES requires a positive search-space dimension.");
        }

        int lambda =
            parameters.PopulationSize > 0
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
        {
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(parameters.ParentCount),
                "Resolved CMA-ES parent count must lie in [1,lambda].");
        }

        double[] weights =
            BuildPositiveWeights(mu);

        double squaredWeightSum = 0.0;

        for (int i = 0; i < weights.Length; i++) // Visit each element of weights in index order.
        { // Process the current item selected by the i index.
            squaredWeightSum +=
                weights[i] *
                weights[i];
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
             Math.Max(
                 0.0,
                 Math.Sqrt(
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
            Math.Min(
                1.0 - c1,
                (2.0 *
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

        double[] mean =
            ResolveInitialMean(
                continuousProblem.SearchSpace,
                parameters);

        double sigma =
            ResolveInitialStepSize(
                continuousProblem.SearchSpace,
                parameters);

        double[] covariance =
            new double[dimension * dimension];

        double[] eigenvectors =
            new double[dimension * dimension];

        double[] axisScales =
            new double[dimension];

        for (int i = 0; i < dimension; i++)
        { // Process the current item selected by the i index.
            covariance[(i * dimension) + i] = 1.0;
            eigenvectors[(i * dimension) + i] = 1.0;
            axisScales[i] = 1.0;
        } // Finish the current indexed update before advancing i.

        double conditionNumber = 1.0;

        double[] pSigma =
            new double[dimension];

        double[] pC =
            new double[dimension];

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
            population[k] =
                new double[dimension];

            normalizedSteps[k] =
                new double[dimension];

            order[k] = k;
        } // Finish the current indexed update before advancing k.

        double[] z =
            new double[dimension];

        double[] transformed =
            new double[dimension];

        double[] deltaMean =
            new double[dimension];

        double[] whitenedDelta =
            new double[dimension];

        var gaussian =
            new CmaEsGaussianSampler();

        var context =
            new OptimizationContext<double[]>(
                Descriptor,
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

            double? generationBest =
                null;

            for (int k = 0; k < lambda; k++)
            { // Process the current item selected by the k index.
                gaussian.Fill(
                    context.Random,
                    z);

                CmaEsSymmetricEigenSolver.Transform(
                    eigenvectors,
                    axisScales,
                    z,
                    transformed);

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

                state =
                    new CmaEsState(
                        Generation: generation - 1,
                        PopulationSize: lambda,
                        ParentCount: mu,
                        StepSize: sigma,
                        ConditionNumberEstimate: conditionNumber,
                        GenerationBestFitness: generationBest);

                double objective =
                    context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                        candidate, // Evaluate the proposed candidate through the run's accounting context.
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.

                if (!double.IsFinite(objective))
                {
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "CMA-ES requires finite objective values.");
                }

                fitness[k] =
                    objective;

                if (!generationBest.HasValue ||
                    problem.Sense.IsBetter(
                        objective,
                        generationBest.Value))
                {
                    generationBest =
                        objective;
                }

                StoppingDecision partialStop =
                    context.EvaluateStopping(state);

                if (partialStop.ShouldStop)
                {
                    // No covariance/mean update from a partial generation.
                    return context.Complete( // Finalize the run using the stop decision and state supplied below.
                        partialStop,
                        state); // Supply the algorithm's state snapshot for this lifecycle operation.
                }
            } // Finish the current indexed update before advancing k.

            Array.Sort(
                order,
                (left, right) =>
                    CompareFitness(
                        problem.Sense,
                        fitness[left],
                        fitness[right]));

            Array.Clear(
                mean,
                0,
                mean.Length);

            for (int rank = 0; rank < mu; rank++)
            { // Process the current item selected by the rank index.
                int index =
                    order[rank];

                double weight =
                    weights[rank];

                double[] candidate =
                    population[index];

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

            CmaEsSymmetricEigenSolver.ApplyInverseSquareRoot(
                eigenvectors,
                axisScales,
                deltaMean,
                whitenedDelta);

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

            double oldCovarianceFactor =
                1.0 -
                c1 -
                cMu +
                (hSigma
                    ? 0.0
                    : c1 *
                      cC *
                      (2.0 - cC));

            for (int row = 0;
                 row < dimension;
                 row++)
            { // Process the current item selected by the row index.
                for (int column = 0;
                     column <= row;
                     column++)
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
                         rank < mu;
                         rank++)
                    { // Process the current item selected by the rank index.
                        int index =
                            order[rank];

                        double[] step =
                            normalizedSteps[index];

                        rankMu +=
                            weights[rank] *
                            step[row] *
                            step[column];
                    } // Finish the current indexed update before advancing rank.

                    updated +=
                        cMu *
                        rankMu;

                    if (!double.IsFinite(updated))
                    {
                        throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                            "CMA-ES covariance update became non-finite.");
                    }

                    covariance[rc] =
                        updated;

                    covariance[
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
            {
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "CMA-ES step-size adaptation produced an invalid sigma.");
            }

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

            if (!double.IsFinite(conditionNumber) ||
                conditionNumber <= 0.0)
            {
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "CMA-ES covariance condition estimate is invalid.");
            }

            state =
                new CmaEsState(
                    Generation: generation,
                    PopulationSize: lambda,
                    ParentCount: mu,
                    StepSize: sigma,
                    ConditionNumberEstimate: conditionNumber,
                    GenerationBestFitness: generationBest);

            context.CompleteIteration(
                generationBest,
                state);

            StoppingDecision generationStop =
                context.EvaluateStopping(state);

            if (generationStop.ShouldStop)
            {
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    generationStop,
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            }
        } // Finish the current indexed update before advancing generation.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop(
                "MaximumCmaEsGenerations",
                "The configured CMA-ES generation limit was reached."),
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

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

            weights[rank] =
                weight;

            sum +=
                weight;
        } // Finish the current indexed update before advancing rank.

        for (int rank = 0;
             rank < parentCount;
             rank++)
        { // Process the current item selected by the rank index.
            weights[rank] /=
                sum;
        } // Finish the current indexed update before advancing rank.

        return weights;
    }

    private static double[] ResolveInitialMean(
        IBoundedContinuousSearchSpace searchSpace,
        CmaEsParameters parameters)
    {
        int dimension =
            searchSpace.Dimension;

        if (parameters.InitialMean is not null)
        {
            if (parameters.InitialMean.Length != dimension)
            {
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "InitialMean dimension does not match the search space.",
                    nameof(parameters));
            }

            double[] mean =
                (double[])parameters.InitialMean.Clone();

            if (!searchSpace.Contains(mean))
            {
                throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                    nameof(parameters),
                    "InitialMean must belong to the bounded search space.");
            }

            return mean;
        }

        double[] center =
            new double[dimension];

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
                width * width;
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
        {
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Unable to derive a valid default CMA-ES initial step size.");
        }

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
        OptimizationSense sense,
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
} // End the scope of the members that make up CmaEsOptimizer.
