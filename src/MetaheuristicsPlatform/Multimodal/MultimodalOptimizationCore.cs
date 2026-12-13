using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.

namespace MetaheuristicsPlatform.Multimodal;

/// <summary>Evaluates a bounded candidate during a search for distinct optima.</summary>
/// <param name="solution">Solution passed to the operation.</param>
/// <returns>The objective value of the candidate.</returns>
public delegate double ContinuousMultimodalEvaluator(
    ReadOnlySpan<double> solution); // Solution passed to the operation.

/// <summary>Supplies objective evaluation and bounds for a search that retains distinct optima.</summary>
public interface IContinuousMultimodalOptimizationProblem // Supplies objective evaluation and bounds for a search that retains distinct optima.
{
    /// <summary>Domain and coordinate dimensions of the problem.</summary>
    IBoundedContinuousSearchSpace SearchSpace { get; } // Domain and coordinate dimensions of the problem.
    /// <summary>Direction in which objective values are compared.</summary>
    OptimizationSense Sense { get; } // Direction in which objective values are compared.
    /// <summary>Evaluates the supplied solution using the configured objective or evaluator.</summary>
    /// <param name="solution">Solution passed to the operation.</param>
    /// <returns>The result of evaluating the solution.</returns>
    double Evaluate(ReadOnlySpan<double> solution); // Evaluates the supplied solution using the configured objective or evaluator.
}

/// <summary>Wraps a continuous bounded objective for multimodal optimization.</summary>
public sealed class ContinuousMultimodalOptimizationProblem :
    IContinuousMultimodalOptimizationProblem
{
    private readonly ContinuousMultimodalEvaluator _evaluator;

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="searchSpace">Bounds and dimensionality of the continuous decision space.</param>
    /// <param name="sense">Direction in which objective values are compared.</param>
    /// <param name="evaluator">Component that computes the problem objective.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public ContinuousMultimodalOptimizationProblem( // Initializes the component with the supplied settings.
        IBoundedContinuousSearchSpace searchSpace, // Bounds and dimensionality of the continuous decision space.
        OptimizationSense sense, // Direction in which objective values are compared.
        ContinuousMultimodalEvaluator evaluator) // Component that computes the problem objective.
    { // Establish the initial state of ContinuousMultimodalOptimizationProblem.
        ArgumentNullException.ThrowIfNull(searchSpace);
        ArgumentNullException.ThrowIfNull(evaluator); // Require the delegate that evaluates candidate quality.
        SearchSpace = searchSpace;
        Sense = sense;
        _evaluator = evaluator;
    } // Complete ContinuousMultimodalOptimizationProblem construction after its initialization steps.

    /// <summary>Domain and coordinate dimensions of the problem.</summary>
    public IBoundedContinuousSearchSpace SearchSpace { get; } // Domain and coordinate dimensions of the problem.
    /// <summary>Direction in which objective values are compared.</summary>
    public OptimizationSense Sense { get; } // Direction in which objective values are compared.

    /// <summary>Evaluates the supplied solution using the configured objective or evaluator.</summary>
    /// <param name="solution">Solution passed to the operation.</param>
    /// <returns>The result of evaluating the solution.</returns>
    public double Evaluate(ReadOnlySpan<double> solution) // Evaluates the supplied solution using the configured objective or evaluator.
    {
        if (solution.Length != SearchSpace.Dimension)
            throw new ArgumentException(
                "Solution dimension does not match the search space.",
                nameof(solution));

        double value = _evaluator(solution);

        if (!double.IsFinite(value))
            throw new InvalidOperationException(
                "Multimodal objective evaluation must be finite.");

        return value;
    }
}

/// <summary>Pairs a candidate solution with its objective value in a multimodal result.</summary>
public sealed class MultimodalPoint // Pairs a candidate solution with its objective value in a multimodal result.
{
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="solution">Solution represented by this entry.</param>
    /// <param name="objective">Objective value associated with the solution.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public MultimodalPoint(double[] solution, double objective) // Initializes the component with the supplied settings.
    { // Establish the initial state of MultimodalPoint.
        ArgumentNullException.ThrowIfNull(solution);
        Solution = (double[])solution.Clone();
        Objective = objective;
    } // Complete MultimodalPoint construction after its initialization steps.

    /// <summary>Solution represented by this entry.</summary>
    public double[] Solution { get; } // Solution represented by this entry.
    /// <summary>Objective value associated with this entry.</summary>
    public double Objective { get; } // Objective value associated with this entry.
}

/// <summary>Stores the optima and run accounting produced by a multimodal search.</summary>
public sealed class MultimodalOptimizationResult // Stores the optima and run accounting produced by a multimodal search.
{
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="optima">Collection of distinct optima found by the search.</param>
    /// <param name="evaluations">Number of objective evaluations recorded by the run.</param>
    /// <param name="iterations">Number of completed iterations recorded by the run.</param>
    /// <param name="seed">Random seed recorded for the run.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public MultimodalOptimizationResult( // Initializes the component with the supplied settings.
        IReadOnlyList<MultimodalPoint> optima, // Collection of distinct optima found by the search.
        int evaluations, // Number of objective evaluations recorded by the run.
        int iterations, // Number of completed iterations recorded by the run.
        ulong seed) // Random seed recorded for the run.
    { // Establish the initial state of MultimodalOptimizationResult.
        ArgumentNullException.ThrowIfNull(optima);
        Optima = optima;
        Evaluations = evaluations;
        Iterations = iterations;
        Seed = seed;
    } // Complete MultimodalOptimizationResult construction after its initialization steps.

    /// <summary>Distinct optima reported by the search.</summary>
    public IReadOnlyList<MultimodalPoint> Optima { get; } // Distinct optima reported by the search.
    /// <summary>Number of objective evaluations recorded by the run.</summary>
    public int Evaluations { get; } // Number of objective evaluations recorded by the run.
    /// <summary>Number of iterations recorded by the run.</summary>
    public int Iterations { get; } // Number of iterations recorded by the run.
    /// <summary>Random seed recorded for the run.</summary>
    public ulong Seed { get; } // Random seed recorded for the run.
}

/// <summary>Defines the execution contract for a multimodal optimizer.</summary>
/// <typeparam name="TParameters">Algorithm-specific settings used by the optimizer.</typeparam>
public interface IMultimodalOptimizer<in TParameters>
    where TParameters : IMetaheuristicParameters
{
    /// <summary>Runs the optimizer for the supplied problem or domain.</summary>
    /// <param name="problem">Bounded objective used to search for distinct optima.</param>
    /// <param name="parameters">Algorithm-specific settings for this run.</param>
    /// <param name="options">Optional common run settings, including the seed where applicable.</param>
    /// <param name="cancellationToken">Token used to observe cancellation during the run.</param>
    /// <returns>The result, including the outcome recorded by the implementation.</returns>
    MultimodalOptimizationResult Optimize( // Runs the optimizer for the supplied problem or domain.
        IContinuousMultimodalOptimizationProblem problem, // Bounded objective used to search for distinct optima.
        TParameters parameters, // Algorithm-specific settings for this run.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        CancellationToken cancellationToken = default); // Token used to observe cancellation during the run.
}

internal sealed class MultimodalCandidate
{
    public MultimodalCandidate(double[] position, double objective)
    { // Establish the initial state of MultimodalCandidate.
        Position = position;
        Objective = objective;
        PersonalBest = (double[])position.Clone();
        PersonalBestObjective = objective;
        Velocity = new double[position.Length];
    } // Complete MultimodalCandidate construction after its initialization steps.

    public double[] Position { get; }
    public double Objective { get; set; }
    public double[] PersonalBest { get; }
    public double PersonalBestObjective { get; set; }
    public double[] Velocity { get; }
    public double Score { get; set; }
    public bool Cleared { get; set; }
}

internal static class MultimodalToolkit
{
    public static IRandomSource CreateRandom(
        OptimizationOptions? options,
        out ulong seed)
    {
        options ??= new OptimizationOptions();
        options.Validate();
        seed = options.Seed;
        return options.RandomSourceFactory.Create(seed);
    }

    public static double Key(
        double objective,
        OptimizationSense sense)
    {
        return sense == OptimizationSense.Minimize
            ? objective
            : -objective;
    }

    public static bool Better(
        double left,
        double right,
        OptimizationSense sense)
    {
        return Key(left, sense) < Key(right, sense);
    }

    public static MultimodalCandidate Evaluate(
        IContinuousMultimodalOptimizationProblem problem,
        double[] position,
        ref int evaluations)
    {
        double objective = problem.Evaluate(position);
        evaluations++;
        return new MultimodalCandidate(position, objective);
    }

    public static List<MultimodalCandidate> Initialize(
        IContinuousMultimodalOptimizationProblem problem,
        int size,
        IRandomSource random,
        ref int evaluations)
    {
        List<MultimodalCandidate> population = new(size);

        for (int i = 0; i < size; i++)
        {
            double[] position = new double[problem.SearchSpace.Dimension];
            problem.SearchSpace.Sample(random, position);
            population.Add(Evaluate(problem, position, ref evaluations));
        }

        return population;
    }

    public static double Distance(
        ReadOnlySpan<double> left,
        ReadOnlySpan<double> right)
    {
        double sum = 0.0;
        for (int i = 0; i < left.Length; i++) // Visit each element of left in index order.
        {
            double delta = left[i] - right[i];
            sum += delta * delta;
        }

        return Math.Sqrt(sum);
    }

    public static int ClosestIndex(
        IReadOnlyList<MultimodalCandidate> population,
        ReadOnlySpan<double> position)
    {
        int best = 0;
        double bestDistance =
            Distance(population[0].Position, position);

        for (int i = 1; i < population.Count; i++)
        {
            double distance =
                Distance(population[i].Position, position);

            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = i;
            }
        }

        return best;
    }

    public static int[] NearestIndices(
        IReadOnlyList<MultimodalCandidate> population,
        int targetIndex,
        int count)
    {
        return Enumerable.Range(0, population.Count)
            .Where(index => index != targetIndex)
            .OrderBy(index =>
                Distance(
                    population[targetIndex].Position,
                    population[index].Position))
            .Take(Math.Min(count, population.Count - 1))
            .ToArray();
    }

    public static double MedianNearestNeighborDistance(
        IReadOnlyList<MultimodalCandidate> population)
    {
        if (population.Count < 2)
            return 0.0;

        double[] nearest = new double[population.Count];

        for (int i = 0; i < population.Count; i++)
        {
            double best = double.PositiveInfinity;

            for (int j = 0; j < population.Count; j++)
            {
                if (i == j)
                    continue;

                best = Math.Min(
                    best,
                    Distance(
                        population[i].Position,
                        population[j].Position));
            }

            nearest[i] = best;
        }

        Array.Sort(nearest);
        return nearest[nearest.Length / 2];
    }

    public static double[] SbxChild(
        ReadOnlySpan<double> first,
        ReadOnlySpan<double> second,
        IBoundedContinuousSearchSpace space,
        IRandomSource random,
        double crossoverProbability,
        double distributionIndex)
    {
        double[] child = first.ToArray();

        if (random.NextDouble() > crossoverProbability)
            return child;

        ReadOnlySpan<double> lower = space.LowerBounds;
        ReadOnlySpan<double> upper = space.UpperBounds;

        for (int i = 0; i < child.Length; i++) // Visit each element of child in index order.
        {
            if (random.NextDouble() > 0.5)
                continue;

            double u = random.NextDouble();
            double beta =
                u <= 0.5
                    ? Math.Pow(
                        2.0 * u,
                        1.0 / (distributionIndex + 1.0))
                    : Math.Pow(
                        1.0 / (2.0 * (1.0 - u)),
                        1.0 / (distributionIndex + 1.0));

            child[i] =
                Math.Clamp(
                    0.5 *
                    ((1.0 + beta) * first[i] +
                     (1.0 - beta) * second[i]),
                    lower[i],
                    upper[i]);
        }

        return child;
    }

    public static void PolynomialMutate(
        Span<double> position,
        IBoundedContinuousSearchSpace space,
        IRandomSource random,
        double probability,
        double distributionIndex)
    {
        ReadOnlySpan<double> lower = space.LowerBounds;
        ReadOnlySpan<double> upper = space.UpperBounds;

        for (int i = 0; i < position.Length; i++) // Visit each element of position in index order.
        {
            if (random.NextDouble() > probability)
                continue;

            double width = upper[i] - lower[i];
            if (width <= 0.0)
                continue;

            double u = random.NextDouble();
            double delta =
                u < 0.5
                    ? Math.Pow(
                        2.0 * u,
                        1.0 / (distributionIndex + 1.0)) - 1.0
                    : 1.0 -
                      Math.Pow(
                        2.0 * (1.0 - u),
                        1.0 / (distributionIndex + 1.0));

            position[i] =
                Math.Clamp(
                    position[i] + delta * width,
                    lower[i],
                    upper[i]);
        }
    }

    public static double[] DifferentialTrial(
        IReadOnlyList<MultimodalCandidate> population,
        int targetIndex,
        IReadOnlyList<int> pool,
        IBoundedContinuousSearchSpace space,
        IRandomSource random,
        double differentialWeight,
        double crossoverProbability)
    {
        int[] available =
            pool
                .Where(index => index != targetIndex)
                .Distinct()
                .ToArray();

        if (available.Length < 3)
            throw new ArgumentException(
                "Differential mutation requires at least three donor indices distinct from the target.",
                nameof(pool));

        int a =
            available[
                random.NextInt32(
                    available.Length)];

        int b;
        int c;

        do
        {
            b =
                available[
                    random.NextInt32(
                        available.Length)];
        }
        while (b == a);

        do
        {
            c =
                available[
                    random.NextInt32(
                        available.Length)];
        }
        while (c == a || c == b);

        double[] trial =
            (double[])population[targetIndex].Position.Clone();

        int forced = random.NextInt32(trial.Length);
        ReadOnlySpan<double> lower = space.LowerBounds;
        ReadOnlySpan<double> upper = space.UpperBounds;

        for (int d = 0; d < trial.Length; d++) // Visit each element of trial in index order.
        {
            if (d != forced &&
                random.NextDouble() > crossoverProbability)
                continue;

            trial[d] =
                population[a].Position[d] +
                differentialWeight *
                (population[b].Position[d] -
                 population[c].Position[d]);

            trial[d] =
                Math.Clamp(trial[d], lower[d], upper[d]);
        }

        return trial;
    }

    public static List<MultimodalPoint> ExtractDistinctOptima(
        IReadOnlyList<MultimodalCandidate> population,
        OptimizationSense sense,
        double nicheRadius,
        int maximumOptima)
    {
        List<MultimodalPoint> optima = new();

        foreach (MultimodalCandidate candidate in
            population.OrderBy(c => Key(c.Objective, sense)))
        { // Handle the current candidate from the input sequence.
            bool distinct =
                optima.All(point =>
                    Distance(
                        point.Solution,
                        candidate.Position) > nicheRadius);

            if (!distinct)
                continue;

            optima.Add(
                new MultimodalPoint(
                    candidate.Position,
                    candidate.Objective));

            if (optima.Count >= maximumOptima)
                break;
        } // Finish the current candidate before advancing the sequence.

        return optima;
    }
}
