using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.PSO.Standard2007;

/// <summary>
/// Standard PSO 2007 with the Bratton-Kennedy parameterization and
/// adaptive random informer graph.
/// </summary>
public sealed class StandardPso2007Optimizer :
    IMetaheuristic<double[], StandardPso2007Parameters>
{
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        {
            Id = MetaheuristicAlgorithmIds.StandardParticleSwarm2007,
            Name = "Standard Particle Swarm Optimization 2007",
            Acronym = "SPSO-2007",
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.SwarmIntelligence,
            Mechanisms = MetaheuristicMechanism.Swarm,
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = [StandardPso2007References.BrattonKennedy2007]
        };

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public StandardPso2007Parameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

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
        StandardPso2007Parameters parameters, // Algorithm-specific configuration for this run.
        ISolutionCloner<double[]> solutionCloner, // Cloner used to capture independent solution snapshots.
        IStoppingCriterion stoppingCriterion, // Receive the policy that decides when to stop at a checkpoint.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        IOptimizationCallback<double[]>? callback = null, // Optional observer of the optimization lifecycle.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    {
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.
        ArgumentNullException.ThrowIfNull(stoppingCriterion); // Require the policy that controls termination at search checkpoints.
        parameters.Validate(); // Reject inconsistent search settings before using them.

        if (problem is not ISpanContinuousOptimizationProblem continuousProblem)
            throw new NotSupportedException("SPSO-2007 requires ISpanContinuousOptimizationProblem.");

        IBoundedContinuousSearchSpace searchSpace = continuousProblem.SearchSpace;
        int dimension = searchSpace.Dimension;
        int n = parameters.ResolveSwarmSize(dimension);
        if (n <= 1) throw new InvalidOperationException("SPSO-2007 requires at least two particles.");

        double[] lower = searchSpace.LowerBounds.ToArray();
        double[] upper = searchSpace.UpperBounds.ToArray();

        double[][] positions = CreateMatrix(n, dimension);
        double[][] velocities = CreateMatrix(n, dimension);
        double[][] personalBest = CreateMatrix(n, dimension);
        double[] personalBestFitness = new double[n];
        bool[][] informs = CreateInformerGraph(n);

        var context = new OptimizationContext<double[]>(
            Descriptor, problem, solutionCloner, stoppingCriterion,
            options, callback, cancellationToken);

        var state = new StandardPso2007State(
            0, n, parameters.ExpectedInformerCount, null);
        context.Start(state);

        for (int particle = 0; particle < n; particle++)
        {
            searchSpace.Sample(context.Random, positions[particle]);

            for (int d = 0; d < dimension; d++)
            {
                velocities[particle][d] =
                    (lower[d] - positions[particle][d]) +
                    context.Random.NextDouble() *
                    (upper[d] - lower[d]);
            }

            double fitness = context.Evaluate(positions[particle], state);
            RequireFinite(fitness);
            personalBestFitness[particle] = fitness;
            Array.Copy(positions[particle], personalBest[particle], dimension);

            StoppingDecision stop = context.EvaluateStopping(state);
            if (stop.ShouldStop) return context.Complete(stop, state);
        }

        RandomizeInformerGraph(informs, parameters.ExpectedInformerCount, context);
        double previousGlobalBest = personalBestFitness[BestIndex(personalBestFitness, problem.Sense)];

        for (int iteration = 1; iteration <= parameters.MaximumIterations; iteration++)
        {
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            int globalBestIndex = BestIndex(personalBestFitness, problem.Sense);
            double globalBestFitness = personalBestFitness[globalBestIndex];

            state = new StandardPso2007State(
                iteration - 1, n, parameters.ExpectedInformerCount, globalBestFitness);

            for (int particle = 0; particle < n; particle++)
            {
                int neighborhoodBest =
                    BestInformerForTarget(
                        particle,
                        informs,
                        personalBestFitness,
                        problem.Sense);

                for (int d = 0; d < dimension; d++)
                {
                    velocities[particle][d] =
                        parameters.InertiaWeight * velocities[particle][d] +
                        parameters.AccelerationCoefficient *
                            context.Random.NextDouble() *
                            (personalBest[particle][d] - positions[particle][d]) +
                        parameters.AccelerationCoefficient *
                            context.Random.NextDouble() *
                            (personalBest[neighborhoodBest][d] - positions[particle][d]);

                    positions[particle][d] += velocities[particle][d];
                }

                searchSpace.Clamp(positions[particle]);

                double fitness = context.Evaluate(positions[particle], state);
                RequireFinite(fitness);

                if (problem.Sense.IsBetter(fitness, personalBestFitness[particle]))
                {
                    personalBestFitness[particle] = fitness;
                    Array.Copy(positions[particle], personalBest[particle], dimension);
                }

                StoppingDecision stop = context.EvaluateStopping(state);
                if (stop.ShouldStop) return context.Complete(stop, state);
            }

            globalBestIndex = BestIndex(personalBestFitness, problem.Sense);
            globalBestFitness = personalBestFitness[globalBestIndex];

            if (!problem.Sense.IsBetter(globalBestFitness, previousGlobalBest))
                RandomizeInformerGraph(informs, parameters.ExpectedInformerCount, context);

            previousGlobalBest = globalBestFitness;

            state = new StandardPso2007State(
                iteration, n, parameters.ExpectedInformerCount, globalBestFitness);
            context.CompleteIteration(globalBestFitness, state);

            StoppingDecision iterationStop = context.EvaluateStopping(state);
            if (iterationStop.ShouldStop) return context.Complete(iterationStop, state);
        }

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop(
                "MaximumSpso2007Iterations",
                "The configured SPSO-2007 iteration limit was reached."),
            state);
    }

    private static void RandomizeInformerGraph(
        bool[][] informs,
        int informingAttempts,
        OptimizationContext<double[]> context)
    {
        int n = informs.Length;

        for (int source = 0; source < n; source++)
            Array.Clear(informs[source]);

        for (int source = 0; source < n; source++)
        {
            informs[source][source] = true;

            for (int attempt = 0; attempt < informingAttempts; attempt++)
            {
                int target = NextIndex(context, n);
                informs[source][target] = true;
            }
        }
    }

    private static int NextIndex(
        OptimizationContext<double[]> context,
        int count)
    {
        int index =
            (int)(context.Random.NextDouble() * count);

        return index >= count
            ? count - 1
            : index;
    }

    private static int BestInformerForTarget(
        int target,
        bool[][] informs,
        ReadOnlySpan<double> personalBestFitness,
        OptimizationSense sense)
    {
        int best = target;
        bool found = false;

        for (int source = 0; source < informs.Length; source++) // Visit each element of informs in index order.
        {
            if (!informs[source][target])
                continue;

            if (!found ||
                sense.IsBetter(
                    personalBestFitness[source],
                    personalBestFitness[best]))
            {
                best = source;
                found = true;
            }
        }

        return best;
    }

    private static bool[][] CreateInformerGraph(int swarmSize)
    {
        bool[][] result = new bool[swarmSize][];

        for (int row = 0; row < swarmSize; row++)
            result[row] = new bool[swarmSize];

        return result;
    }

    private static double[][] CreateMatrix(int rows, int columns)
    {
        double[][] result = new double[rows][];
        for (int row = 0; row < rows; row++)
            result[row] = new double[columns];
        return result;
    }

    private static int BestIndex(ReadOnlySpan<double> values, OptimizationSense sense)
    {
        int best = 0;
        for (int i = 1; i < values.Length; i++)
            if (sense.IsBetter(values[i], values[best]))
                best = i;
        return best;
    }

    private static void RequireFinite(double value)
    {
        if (!double.IsFinite(value))
            throw new InvalidOperationException("SPSO-2007 requires finite objective values.");
    }
}
