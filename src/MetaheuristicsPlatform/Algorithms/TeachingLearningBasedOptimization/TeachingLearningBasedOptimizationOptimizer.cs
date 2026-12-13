using MetaheuristicsPlatform.Callbacks;
using MetaheuristicsPlatform.Catalog;
using MetaheuristicsPlatform.Classification;
using MetaheuristicsPlatform.Core;
using MetaheuristicsPlatform.SearchSpaces.Continuous;
using MetaheuristicsPlatform.Stopping;

namespace MetaheuristicsPlatform.Algorithms.TeachingLearningBasedOptimization;

/// <summary>Implements Teaching-Learning-Based Optimization for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous derivative-free optimization using teacher-phase mean displacement and learner-to-learner interaction without algorithm-specific tuning parameters</remarks>
public sealed class TeachingLearningBasedOptimizationOptimizer :
    IMetaheuristic<double[], TeachingLearningBasedOptimizationParameters>
{
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        {
            Id = MetaheuristicAlgorithmIds.TeachingLearningBasedOptimization,
            Name = "Teaching-Learning-Based Optimization",
            Acronym = "TLBO",
            SolutionModel = MetaheuristicSolutionModel.Population,
            Families = MetaheuristicFamily.Other,
            Mechanisms = MetaheuristicMechanism.Swarm,
            SearchSpaces = SearchSpaceKind.Continuous,
            IsStochastic = true,
            References = [TeachingLearningBasedOptimizationReferences.RaoSavsaniVakharia2011]
        };

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public TeachingLearningBasedOptimizationParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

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
        IOptimizationProblem<double[]> problem,
        TeachingLearningBasedOptimizationParameters parameters,
        ISolutionCloner<double[]> solutionCloner,
        IStoppingCriterion stoppingCriterion,
        OptimizationOptions? options = null,
        IOptimizationCallback<double[]>? callback = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(problem);
        ArgumentNullException.ThrowIfNull(parameters);
        ArgumentNullException.ThrowIfNull(solutionCloner);
        ArgumentNullException.ThrowIfNull(stoppingCriterion);
        parameters.Validate();

        if (problem is not ISpanContinuousOptimizationProblem continuousProblem)
            throw new NotSupportedException("TLBO requires ISpanContinuousOptimizationProblem.");

        IBoundedContinuousSearchSpace searchSpace = continuousProblem.SearchSpace;
        int dimension = searchSpace.Dimension;
        if (dimension <= 0)
            throw new InvalidOperationException("TLBO requires a positive dimension.");

        int n = parameters.PopulationSize;
        double[][] learners = CreatePopulation(n, dimension);
        double[] objectives = new double[n];
        double[] teacher = new double[dimension];
        double[] mean = new double[dimension];
        double[] candidate = new double[dimension];

        var context = new OptimizationContext<double[]>(
            Descriptor, problem, solutionCloner, stoppingCriterion,
            options, callback, cancellationToken);

        var state = new TeachingLearningBasedOptimizationState(
            0, TeachingLearningBasedOptimizationPhase.Initialization, n, null);
        context.Start(state);

        for (int i = 0; i < n; i++)
        {
            searchSpace.Sample(context.Random, learners[i]);
            objectives[i] = context.Evaluate(learners[i], state);
            RequireFinite(objectives[i]);
            StoppingDecision stop = context.EvaluateStopping(state);
            if (stop.ShouldStop)
                return context.Complete(stop, state);
        }

        for (int iteration = 1; iteration <= parameters.MaximumIterations; iteration++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            ComputeMean(learners, mean);
            int teacherIndex = BestIndex(objectives, problem.Sense);
            Array.Copy(learners[teacherIndex], teacher, dimension);

            state = new TeachingLearningBasedOptimizationState(
                iteration - 1,
                TeachingLearningBasedOptimizationPhase.Teacher,
                n,
                objectives[teacherIndex]);

            for (int i = 0; i < n; i++)
            {
                int teachingFactor = context.Random.NextDouble() < 0.5 ? 1 : 2;
                double r = context.Random.NextDouble();
                for (int d = 0; d < dimension; d++)
                    candidate[d] = learners[i][d] + r * (teacher[d] - teachingFactor * mean[d]);

                searchSpace.Clamp(candidate);
                double candidateObjective = context.Evaluate(candidate, state);
                RequireFinite(candidateObjective);

                if (problem.Sense.IsBetter(candidateObjective, objectives[i]))
                {
                    Array.Copy(candidate, learners[i], dimension);
                    objectives[i] = candidateObjective;
                }

                StoppingDecision stop = context.EvaluateStopping(state);
                if (stop.ShouldStop)
                    return context.Complete(stop, state);
            }

            state = state with { Phase = TeachingLearningBasedOptimizationPhase.Learner };

            for (int i = 0; i < n; i++)
            {
                int partner;
                do { partner = context.Random.NextInt32(n); } while (partner == i);

                double r = context.Random.NextDouble();
                bool iIsBetter = problem.Sense.IsBetter(objectives[i], objectives[partner]);
                for (int d = 0; d < dimension; d++)
                {
                    double direction = iIsBetter
                        ? learners[i][d] - learners[partner][d]
                        : learners[partner][d] - learners[i][d];
                    candidate[d] = learners[i][d] + r * direction;
                }

                searchSpace.Clamp(candidate);
                double candidateObjective = context.Evaluate(candidate, state);
                RequireFinite(candidateObjective);

                if (problem.Sense.IsBetter(candidateObjective, objectives[i]))
                {
                    Array.Copy(candidate, learners[i], dimension);
                    objectives[i] = candidateObjective;
                }

                StoppingDecision stop = context.EvaluateStopping(state);
                if (stop.ShouldStop)
                    return context.Complete(stop, state);
            }

            double best = BestObjective(objectives, problem.Sense);
            state = new TeachingLearningBasedOptimizationState(
                iteration,
                TeachingLearningBasedOptimizationPhase.CompletedIteration,
                n,
                best);

            context.CompleteIteration(best, state);
            StoppingDecision iterationStop = context.EvaluateStopping(state);
            if (iterationStop.ShouldStop)
                return context.Complete(iterationStop, state);
        }

        return context.Complete(
            StoppingDecision.Stop(
                "MaximumTeachingLearningBasedOptimizationIterations",
                "The configured TLBO iteration limit was reached."),
            state);
    }

    private static double[][] CreatePopulation(int count, int dimension)
    {
        double[][] result = new double[count][];
        for (int i = 0; i < count; i++) result[i] = new double[dimension];
        return result;
    }

    private static void ComputeMean(double[][] population, Span<double> mean)
    {
        mean.Clear();
        for (int i = 0; i < population.Length; i++)
            for (int d = 0; d < mean.Length; d++)
                mean[d] += population[i][d];
        for (int d = 0; d < mean.Length; d++) mean[d] /= population.Length;
    }

    private static int BestIndex(ReadOnlySpan<double> values, OptimizationSense sense)
    {
        int best = 0;
        for (int i = 1; i < values.Length; i++)
            if (sense.IsBetter(values[i], values[best])) best = i;
        return best;
    }

    private static double BestObjective(ReadOnlySpan<double> values, OptimizationSense sense)
    {
        return values[BestIndex(values, sense)];
    }

    private static void RequireFinite(double value)
    {
        if (!double.IsFinite(value))
            throw new InvalidOperationException("TLBO requires finite objective values.");
    }
}
