using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.PSO.Cooperative;

/// <summary>
/// Cooperative PSO using the CPSO-SK component decomposition of
/// van den Bergh and Engelbrecht (2004).
/// </summary>
public sealed class CooperativeParticleSwarmOptimizer :
    IMetaheuristic<double[], CooperativePsoParameters>
{
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        {
            Id = MetaheuristicAlgorithmIds.CooperativeParticleSwarm,
            Name = "Cooperative Particle Swarm Optimization (CPSO-SK)",
            Acronym = "CPSO-SK",
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.SwarmIntelligence,
            Mechanisms = MetaheuristicMechanism.Swarm,
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = [CooperativePsoReferences.VanDenBerghEngelbrecht2004]
        };

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public CooperativePsoParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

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
        CooperativePsoParameters parameters, // Algorithm-specific configuration for this run.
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
            throw new NotSupportedException("CPSO-SK requires ISpanContinuousOptimizationProblem.");

        IBoundedContinuousSearchSpace searchSpace = continuousProblem.SearchSpace;
        int dimension = searchSpace.Dimension;
        int subSwarmCount = Math.Min(parameters.SubswarmCount, dimension);
        int subSwarmSize = parameters.SubswarmSize;

        int[] starts = new int[subSwarmCount];
        int[] lengths = new int[subSwarmCount];
        BuildBalancedPartition(dimension, subSwarmCount, starts, lengths);

        double[] lower = searchSpace.LowerBounds.ToArray();
        double[] upper = searchSpace.UpperBounds.ToArray();

        double[][][] positions = new double[subSwarmCount][][];
        double[][][] velocities = new double[subSwarmCount][][];
        double[][][] personalBest = new double[subSwarmCount][][];
        double[][] personalBestFitness = new double[subSwarmCount][];
        double[][] bestComponent = new double[subSwarmCount][];
        double[] contextVector = new double[dimension];
        double[] candidate = new double[dimension];

        var context = new OptimizationContext<double[]>(
            Descriptor, problem, solutionCloner, stoppingCriterion,
            options, callback, cancellationToken);

        var state = new CooperativePsoState(0, subSwarmCount, subSwarmSize, null);
        context.Start(state);

        searchSpace.Sample(context.Random, contextVector);

        for (int s = 0; s < subSwarmCount; s++)
        {
            int length = lengths[s];
            positions[s] = CreateMatrix(subSwarmSize, length);
            velocities[s] = CreateMatrix(subSwarmSize, length);
            personalBest[s] = CreateMatrix(subSwarmSize, length);
            personalBestFitness[s] = new double[subSwarmSize];
            bestComponent[s] = new double[length];

            for (int p = 0; p < subSwarmSize; p++)
            {
                for (int d = 0; d < length; d++)
                {
                    int globalD = starts[s] + d;
                    positions[s][p][d] =
                        lower[globalD] +
                        context.Random.NextDouble() *
                        (upper[globalD] - lower[globalD]);

                    double vmax =
                        (upper[globalD] - lower[globalD]) *
                        parameters.InitialVelocityRangeFraction;

                    velocities[s][p][d] =
                        (2.0 * context.Random.NextDouble() - 1.0) * vmax;
                }

                Compose(candidate, contextVector, positions[s][p], starts[s], length);
                double fitness = context.Evaluate(candidate, state);
                RequireFinite(fitness);
                personalBestFitness[s][p] = fitness;
                Array.Copy(positions[s][p], personalBest[s][p], length);

                StoppingDecision stop = context.EvaluateStopping(state);
                if (stop.ShouldStop) return context.Complete(stop, state);
            }

            int best = BestIndex(personalBestFitness[s], problem.Sense);
            Array.Copy(personalBest[s][best], bestComponent[s], length);
            CopyComponent(bestComponent[s], contextVector, starts[s], length);
        }

        double contextFitness = EvaluateContext(contextVector, context, state);

        for (int iteration = 1; iteration <= parameters.MaximumIterations; iteration++)
        {
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            state = new CooperativePsoState(
                iteration - 1, subSwarmCount, subSwarmSize, contextFitness);

            for (int s = 0; s < subSwarmCount; s++)
            {
                int length = lengths[s];
                int best = BestIndex(personalBestFitness[s], problem.Sense);
                Array.Copy(personalBest[s][best], bestComponent[s], length);

                for (int p = 0; p < subSwarmSize; p++)
                {
                    for (int d = 0; d < length; d++)
                    {
                        velocities[s][p][d] =
                            parameters.InertiaWeight * velocities[s][p][d] +
                            parameters.CognitiveCoefficient *
                                context.Random.NextDouble() *
                                (personalBest[s][p][d] - positions[s][p][d]) +
                            parameters.SocialCoefficient *
                                context.Random.NextDouble() *
                                (bestComponent[s][d] - positions[s][p][d]);

                        positions[s][p][d] += velocities[s][p][d];

                        int globalD = starts[s] + d;
                        positions[s][p][d] =
                            Math.Clamp(positions[s][p][d], lower[globalD], upper[globalD]);
                    }

                    Compose(candidate, contextVector, positions[s][p], starts[s], length);
                    double fitness = context.Evaluate(candidate, state);
                    RequireFinite(fitness);

                    if (problem.Sense.IsBetter(fitness, personalBestFitness[s][p]))
                    {
                        personalBestFitness[s][p] = fitness;
                        Array.Copy(positions[s][p], personalBest[s][p], length);
                    }

                    StoppingDecision stop = context.EvaluateStopping(state);
                    if (stop.ShouldStop) return context.Complete(stop, state);
                }

                best = BestIndex(personalBestFitness[s], problem.Sense);
                Array.Copy(personalBest[s][best], bestComponent[s], length);
                CopyComponent(bestComponent[s], contextVector, starts[s], length);
                contextFitness = EvaluateContext(contextVector, context, state);

                StoppingDecision contextStop = context.EvaluateStopping(state);
                if (contextStop.ShouldStop) return context.Complete(contextStop, state);
            }

            state = new CooperativePsoState(
                iteration, subSwarmCount, subSwarmSize, contextFitness);
            context.CompleteIteration(contextFitness, state);

            StoppingDecision iterationStop = context.EvaluateStopping(state);
            if (iterationStop.ShouldStop) return context.Complete(iterationStop, state);
        }

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop(
                "MaximumCpsoIterations",
                "The configured CPSO-SK iteration limit was reached."),
            state);
    }

    private static double EvaluateContext(
        double[] vector,
        OptimizationContext<double[]> context,
        CooperativePsoState state)
    {
        double value = context.Evaluate(vector, state);
        RequireFinite(value);
        return value;
    }

    private static void BuildBalancedPartition(
        int dimension,
        int groups,
        int[] starts,
        int[] lengths)
    {
        int baseLength = dimension / groups;
        int remainder = dimension % groups;
        int offset = 0;

        for (int group = 0; group < groups; group++)
        {
            int length = baseLength + (group < remainder ? 1 : 0);
            starts[group] = offset;
            lengths[group] = length;
            offset += length;
        }
    }

    private static void Compose(
        double[] destination,
        double[] context,
        double[] component,
        int start,
        int length)
    {
        Array.Copy(context, destination, context.Length);
        Array.Copy(component, 0, destination, start, length);
    }

    private static void CopyComponent(
        double[] component,
        double[] context,
        int start,
        int length) =>
        Array.Copy(component, 0, context, start, length);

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
            throw new InvalidOperationException("CPSO-SK requires finite objective values.");
    }
}
