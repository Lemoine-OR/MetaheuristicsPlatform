using MetaheuristicsPlatform.Algorithms.PSO.Dynamics;
using MetaheuristicsPlatform.Algorithms.PSO.Execution;
using MetaheuristicsPlatform.Algorithms.PSO.Social;
using MetaheuristicsPlatform.Algorithms.PSO.State;
using MetaheuristicsPlatform.Algorithms.PSO.Topologies;
using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Execution;
using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.PSO;

/// <summary>
/// High-performance synchronous continuous Particle Swarm Optimizer.
/// </summary>
public sealed class ParticleSwarmOptimizer :
    IMetaheuristic<double[], PsoParameters>
{
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        {
            Id = "pso-continuous",
            Name = "Particle Swarm Optimization",
            Acronym = "PSO",
            SolutionModel =
                MetaheuristicSolutionModel.Population,
            Families =
                MetaheuristicFamily.SwarmIntelligence,
            Mechanisms =
                MetaheuristicMechanism.Swarm |
                MetaheuristicMechanism.Adaptive,
            SearchSpaces =
                SearchSpaceKind.Continuous,
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = new[]
            {
                PsoSocialReferences.KennedyEberhart1995,
                PsoSocialReferences.ClercKennedy2002,
                PsoSocialReferences.MendesKennedyNeves2004
            }
        };

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public PsoParameters CreateDefaultParameters() => // Expose the default configuration separately from the active run.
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
        PsoParameters parameters, // Algorithm-specific configuration for this run.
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

        if (problem is not
            ISpanContinuousOptimizationProblem continuousProblem)
        {
            throw new NotSupportedException(
                "The high-performance continuous PSO requires " +
                "ISpanContinuousOptimizationProblem.");
        }

        OptimizationOptions runtimeOptions =
            options ?? new OptimizationOptions();

        runtimeOptions.Validate();

        int swarmSize =
            parameters.SwarmSize;

        int dimension =
            continuousProblem.SearchSpace.Dimension;

        var buffers =
            new PsoSwarmBuffers(
                swarmSize,
                dimension);

        var randomStreams =
            new PsoParticleRandomStreams(
                swarmSize,
                runtimeOptions.Seed,
                runtimeOptions.RandomSourceFactory);

        double[] attractionScratch =
            GC.AllocateUninitializedArray<double>(
                checked(swarmSize * dimension));

        int[] neighborhoodBestGuides =
            GC.AllocateUninitializedArray<int>(
                swarmSize);

        IRandomSource topologyRandom =
            runtimeOptions.RandomSourceFactory.Create(
                RandomStreamSeed.Derive(
                    runtimeOptions.Seed,
                    0x50534F5F544F504FUL)) ??
            throw new InvalidOperationException(
                "Random-source factory returned null for the topology stream.");

        double[] velocityLimits =
            CreateVelocityLimits(
                continuousProblem.SearchSpace,
                parameters.VelocityLimitRangeFraction);

        var bounds =
            new PsoBoundsCache(
                continuousProblem.SearchSpace);

        var context =
            new OptimizationContext<double[]>(
                Descriptor,
                problem,
                solutionCloner,
                stoppingCriterion,
                runtimeOptions,
                callback,
                cancellationToken);

        PsoIterationState algorithmState =
            CreateIterationState(
                parameters,
                dimension);

        context.Start(algorithmState);

        InitializeSwarm(
            buffers,
            continuousProblem.SearchSpace,
            parameters,
            randomStreams,
            cancellationToken);

        EvaluateAndInitializePersonalBest(
            continuousProblem,
            parameters,
            buffers,
            cancellationToken);

        CommitEvaluations(
            context,
            buffers);

        StoppingDecision stop =
            context.EvaluateStopping(
                algorithmState);

        if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
        {
            return context.Complete( // Finalize the run using the stop decision and state supplied below.
                stop,
                algorithmState);
        }

        NeighborhoodGraphHolder graphHolder =
            new();

        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            bool implicitFullyConnectedCanonical =
                parameters.Topology is FullyConnectedTopology &&
                parameters.InfluencePolicy is CanonicalBestInfluencePolicy;

            PsoSocialContext socialContext;

            if (implicitFullyConnectedCanonical)
            {
                socialContext =
                    new PsoSocialContext(
                        buffers.Positions,
                        buffers.PersonalBestPositions,
                        buffers.PersonalBestFitness,
                        swarmSize,
                        dimension,
                        problem.Sense);
            }
            else
            { // Handle the complementary case after the preceding condition failed.
                EnsureGraph(
                    graphHolder,
                    parameters.Topology,
                    buffers,
                    problem.Sense,
                    context.State.Iteration,
                    topologyRandom);

                socialContext =
                    new PsoSocialContext(
                        buffers.Positions,
                        buffers.PersonalBestPositions,
                        buffers.PersonalBestFitness,
                        swarmSize,
                        dimension,
                        graphHolder.Graph!,
                        problem.Sense);
            }

            PsoVelocityCoefficients dynamics =
                parameters.VelocityDynamics
                    .GetCoefficients(
                        context.State.Iteration);

            if (parameters.InfluencePolicy is
                CanonicalBestInfluencePolicy)
            {
                PsoNeighborhoodGuideCache.Fill(
                    neighborhoodBestGuides,
                    socialContext,
                    parameters.Topology,
                    parameters.MovementExecution,
                    cancellationToken);
            }

            MovePopulation(
                buffers,
                socialContext,
                parameters,
                dynamics,
                randomStreams,
                neighborhoodBestGuides,
                bounds,
                velocityLimits,
                attractionScratch,
                cancellationToken);

            EvaluateAndUpdatePersonalBest(
                continuousProblem,
                parameters,
                buffers,
                cancellationToken);

            CommitEvaluations(
                context,
                buffers);

            algorithmState =
                CreateIterationState(
                    parameters,
                    dimension);

            context.CompleteIteration(
                context.State.BestFitness,
                algorithmState);

            stop =
                context.EvaluateStopping(
                    algorithmState);

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            {
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    stop,
                    algorithmState);
            }

            if (parameters.Topology.Descriptor.Dynamics is
                PsoTopologyDynamics.FitnessDynamic or
                PsoTopologyDynamics.SpatialDynamic or
                PsoTopologyDynamics.AdaptiveDynamic or
                PsoTopologyDynamics.SelfOrganizing or
                PsoTopologyDynamics.DynamicRandom)
            {
                graphHolder.Graph = null;
            }
        }
    }

    private static void InitializeSwarm(
        PsoSwarmBuffers buffers,
        IBoundedContinuousSearchSpace searchSpace,
        PsoParameters parameters,
        PsoParticleRandomStreams randomStreams,
        CancellationToken cancellationToken)
    {
        double[] lower =
            searchSpace.LowerBounds.ToArray();

        double[] upper =
            searchSpace.UpperBounds.ToArray();

        PsoRangeExecutor.ForParticles(
            buffers.SwarmSize,
            buffers.Dimension,
            parameters.MovementExecution,
            (start, end) =>
            {
                for (int particle = start;
                     particle < end;
                     particle++)
                {
                    IRandomSource random =
                        randomStreams.Get(particle);

                    Span<double> position =
                        buffers.GetPosition(particle);

                    Span<double> velocity =
                        buffers.GetVelocity(particle);

                    searchSpace.Sample(
                        random,
                        position);

                    for (int d = 0;
                         d < buffers.Dimension;
                         d++)
                    {
                        double maxInitialVelocity =
                            (upper[d] - lower[d]) *
                            parameters.InitialVelocityRangeFraction;

                        velocity[d] =
                            ((2.0 *
                              random.NextDouble()) -
                             1.0) *
                            maxInitialVelocity;
                    }
                }
            },
            cancellationToken);
    }

    private static void EvaluateAndInitializePersonalBest(
        ISpanContinuousOptimizationProblem problem,
        PsoParameters parameters,
        PsoSwarmBuffers buffers,
        CancellationToken cancellationToken)
    {
        EvaluationExecutionOptions execution =
            ResolveEvaluationExecution(
                parameters);

        EvaluationCharacteristics characteristics =
            ResolveEvaluationCharacteristics(
                problem,
                parameters);

        EvaluationExecutor.ForCandidates(
            buffers.SwarmSize,
            buffers.Dimension,
            characteristics,
            execution,
            (start, end) =>
            {
                for (int particle = start;
                     particle < end;
                     particle++)
                {
                    ReadOnlySpan<double> position =
                        buffers.GetPositionReadOnly(
                            particle);

                    double fitness =
                        problem.Evaluate(
                            position);

                    buffers.CurrentFitness[particle] =
                        fitness;

                    position.CopyTo(
                        buffers.GetPersonalBestPosition(
                            particle));

                    buffers.PersonalBestFitness[particle] =
                        fitness;
                }
            },
            cancellationToken);
    }

    private static void EvaluateAndUpdatePersonalBest(
        ISpanContinuousOptimizationProblem problem,
        PsoParameters parameters,
        PsoSwarmBuffers buffers,
        CancellationToken cancellationToken)
    {
        EvaluationExecutionOptions execution =
            ResolveEvaluationExecution(
                parameters);

        EvaluationCharacteristics characteristics =
            ResolveEvaluationCharacteristics(
                problem,
                parameters);

        OptimizationSense sense =
            problem.Sense;

        EvaluationExecutor.ForCandidates(
            buffers.SwarmSize,
            buffers.Dimension,
            characteristics,
            execution,
            (start, end) =>
            {
                for (int particle = start;
                     particle < end;
                     particle++)
                {
                    ReadOnlySpan<double> position =
                        buffers.GetPositionReadOnly(
                            particle);

                    double fitness =
                        problem.Evaluate(
                            position);

                    buffers.CurrentFitness[particle] =
                        fitness;

                    double personalBest =
                        buffers.PersonalBestFitness[
                            particle];

                    if (double.IsNaN(personalBest) ||
                        sense.IsBetter(
                            fitness,
                            personalBest))
                    {
                        position.CopyTo(
                            buffers.GetPersonalBestPosition(
                                particle));

                        buffers.PersonalBestFitness[
                            particle] =
                            fitness;
                    }
                }
            },
            cancellationToken);
    }

    private static EvaluationExecutionOptions
        ResolveEvaluationExecution(
            PsoParameters parameters)
    {
        if (parameters.EnableParallelObjectiveEvaluation)
        {
            return parameters.EvaluationExecution;
        }

        return new EvaluationExecutionOptions
        {
            Mode =
                MetaheuristicsPlatform.Execution.EvaluationExecutionMode.Sequential
        };
    }

    private static EvaluationCharacteristics
        ResolveEvaluationCharacteristics(
            ISpanContinuousOptimizationProblem problem,
            PsoParameters parameters)
    {
        if (parameters.EnableParallelObjectiveEvaluation)
        {
            return problem.EvaluationCharacteristics;
        }

        EvaluationCharacteristics source =
            problem.EvaluationCharacteristics;

        return source with
        {
            SupportsParallelEvaluation = false
        };
    }
    private static void CommitEvaluations(
        OptimizationContext<double[]> context,
        PsoSwarmBuffers buffers)
    {
        for (int particle = 0;
             particle < buffers.SwarmSize;
             particle++)
        {
            double fitness =
                buffers.CurrentFitness[particle];

            if (context.WouldImprove(fitness))
            {
                double[] snapshot =
                    buffers.GetPositionReadOnly(
                            particle)
                        .ToArray();

                context.RegisterOwnedExternalEvaluationSnapshot(
                    snapshot,
                    fitness);
            }
            else
            { // Handle the complementary case after the preceding condition failed.
                context.RegisterExternalEvaluation(
                    fitness);
            }
        }
    }

    private static void EnsureGraph(
        NeighborhoodGraphHolder holder,
        IPsoTopology topology,
        PsoSwarmBuffers buffers,
        OptimizationSense sense,
        long iteration,
        IRandomSource topologyRandom)
    {
        if (holder.Graph is not null)
        {
            return;
        }

        var topologyContext =
            new PsoTopologyContext(
                buffers.SwarmSize,
                iteration,
                sense,
                currentFitness:
                    buffers.CurrentFitness,
                personalBestFitness:
                    buffers.PersonalBestFitness);

        holder.Graph =
            topology.CreateGraph(
                topologyContext,
                topologyRandom);
    }

    private static void MovePopulation(
        PsoSwarmBuffers buffers,
        PsoSocialContext socialContext,
        PsoParameters parameters,
        PsoVelocityCoefficients dynamics,
        PsoParticleRandomStreams randomStreams,
        int[] neighborhoodBestGuides,
        PsoBoundsCache bounds,
        double[] velocityLimits,
        double[] attractionScratch,
        CancellationToken cancellationToken)
    {
        PsoRangeExecutor.ForParticles(
            buffers.SwarmSize,
            buffers.Dimension,
            parameters.MovementExecution,
            (start, end) =>
            {
                PsoMovementKernel.UpdateRange(
                    start,
                    end,
                    buffers,
                    socialContext,
                    parameters.InfluencePolicy,
                    dynamics,
                    randomStreams,
                    neighborhoodBestGuides,
                    bounds.Lower,
                    bounds.Upper,
                    velocityLimits,
                    parameters.BoundaryHandling,
                    attractionScratch);
            },
            cancellationToken);
    }

    private static double[] CreateVelocityLimits(
        IBoundedContinuousSearchSpace searchSpace,
        double? rangeFraction)
    {
        if (!rangeFraction.HasValue)
        {
            return Array.Empty<double>();
        }

        double[] limits =
            new double[searchSpace.Dimension];

        double[] lower =
            searchSpace.LowerBounds.ToArray();

        double[] upper =
            searchSpace.UpperBounds.ToArray();

        for (int d = 0;
             d < limits.Length;
             d++)
        {
            limits[d] =
                (upper[d] - lower[d]) *
                rangeFraction.Value;
        }

        return limits;
    }

    private static PsoIterationState CreateIterationState(
        PsoParameters parameters,
        int dimension) =>
        new(
            parameters.SwarmSize,
            dimension,
            parameters.Topology.Descriptor.Id,
            parameters.InfluencePolicy.Descriptor.Id,
            parameters.VelocityDynamics.Id);

    private sealed class NeighborhoodGraphHolder
    {
        public MetaheuristicsPlatform.Graphs.NeighborhoodGraph?
            Graph { get; set; }
    }
}
