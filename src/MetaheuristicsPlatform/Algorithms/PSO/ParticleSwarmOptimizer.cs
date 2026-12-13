using MetaheuristicsPlatform.Algorithms.PSO.Dynamics;
using MetaheuristicsPlatform.Algorithms.PSO.Execution;
using MetaheuristicsPlatform.Algorithms.PSO.Social;
using MetaheuristicsPlatform.Algorithms.PSO.State;
using MetaheuristicsPlatform.Algorithms.PSO.Topologies;
using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.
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
{ // Keep the implementation and owned state for ParticleSwarmOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        { // Supply the configuration values before the constructed object is used.
            Id = "pso-continuous",
            Name = "Particle Swarm Optimization",
            Acronym = "PSO",
            SolutionModel =
                MetaheuristicSolutionModel.Population,
            Families = // Group the implementation under the scientific families listed below.
                MetaheuristicFamily.SwarmIntelligence,
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.Swarm |
                MetaheuristicMechanism.Adaptive,
            SearchSpaces = // Declare the search-space representations supported by this catalog descriptor.
                SearchSpaceKind.Continuous,
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = new[]
            { // List the values in the order expected by the receiving operation.
                PsoSocialReferences.KennedyEberhart1995,
                PsoSocialReferences.ClercKennedy2002,
                PsoSocialReferences.MendesKennedyNeves2004
            } // Keep the array entries together as one ordered input.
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
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.
        ArgumentNullException.ThrowIfNull(stoppingCriterion); // Require the policy that controls termination at search checkpoints.

        parameters.Validate(); // Reject inconsistent search settings before using them.

        if (problem is not
            ISpanContinuousOptimizationProblem continuousProblem)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new NotSupportedException(
                "The high-performance continuous PSO requires " +
                "ISpanContinuousOptimizationProblem.");
        } // Continue into the operation only when the guard permits it.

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
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Random-source factory returned null for the topology stream.");

        double[] velocityLimits =
            CreateVelocityLimits(
                continuousProblem.SearchSpace,
                parameters.VelocityLimitRangeFraction);

        var bounds =
            new PsoBoundsCache(
                continuousProblem.SearchSpace);

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new OptimizationContext<double[]>(
                Descriptor,
                problem,
                solutionCloner,
                stoppingCriterion,
                runtimeOptions,
                callback,
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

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
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        EvaluateAndInitializePersonalBest(
            continuousProblem,
            parameters,
            buffers,
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        CommitEvaluations(
            context,
            buffers);

        StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
            context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                algorithmState);

        if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
        { // Take the requested termination path before starting another search step.
            return context.Complete( // Finalize the run using the stop decision and state supplied below.
                stop, // Attach the current termination decision when finalizing the run.
                algorithmState);
        } // Keep the early return scoped to a positive stop decision.

        NeighborhoodGraphHolder graphHolder =
            new();

        while (true)
        { // Perform one pass while the loop condition still permits progress.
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
                    problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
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
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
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
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            EvaluateAndUpdatePersonalBest(
                continuousProblem,
                parameters,
                buffers,
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            CommitEvaluations(
                context,
                buffers);

            algorithmState =
                CreateIterationState(
                    parameters,
                    dimension);

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                algorithmState);

            stop =
                context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                    algorithmState);

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    stop, // Attach the current termination decision when finalizing the run.
                    algorithmState);
            } // Keep the early return scoped to a positive stop decision.

            if (parameters.Topology.Descriptor.Dynamics is
                PsoTopologyDynamics.FitnessDynamic or
                PsoTopologyDynamics.SpatialDynamic or
                PsoTopologyDynamics.AdaptiveDynamic or
                PsoTopologyDynamics.SelfOrganizing or
                PsoTopologyDynamics.DynamicRandom)
            {
                graphHolder.Graph = null;
            }
        } // Return to the condition before attempting another pass.
    } // End the run after its result or stopping path has been resolved.

    private static void InitializeSwarm(
        PsoSwarmBuffers buffers,
        IBoundedContinuousSearchSpace searchSpace,
        PsoParameters parameters,
        PsoParticleRandomStreams randomStreams,
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Prepare the state consumed by the first search update.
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
                { // Process the current item selected by the particle index.
                    IRandomSource random = // Resolve the random source used by the operations that follow.
                        randomStreams.Get(particle);

                    Span<double> position =
                        buffers.GetPosition(particle);

                    Span<double> velocity =
                        buffers.GetVelocity(particle);

                    searchSpace.Sample(
                        random, // Continue sampling from the stream supplied by the caller.
                        position);

                    for (int d = 0;
                         d < buffers.Dimension;
                         d++)
                    { // Process the current item selected by the d index.
                        double maxInitialVelocity =
                            (upper[d] - lower[d]) *
                            parameters.InitialVelocityRangeFraction;

                        velocity[d] =
                            ((2.0 *
                              random.NextDouble()) -
                             1.0) *
                            maxInitialVelocity;
                    } // Finish the current indexed update before advancing d.
                } // Finish the current indexed update before advancing particle.
            },
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    } // End initialization after setting up the initial search state.

    private static void EvaluateAndInitializePersonalBest(
        ISpanContinuousOptimizationProblem problem,
        PsoParameters parameters,
        PsoSwarmBuffers buffers,
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Keep the evaluation state and temporary results scoped to this call.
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
                { // Process the current item selected by the particle index.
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
                } // Finish the current indexed update before advancing particle.
            },
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    } // Finish this evaluation path before returning control to the caller.

    private static void EvaluateAndUpdatePersonalBest(
        ISpanContinuousOptimizationProblem problem,
        PsoParameters parameters,
        PsoSwarmBuffers buffers,
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Keep the evaluation state and temporary results scoped to this call.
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
                { // Process the current item selected by the particle index.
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
                } // Finish the current indexed update before advancing particle.
            },
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    } // Finish this evaluation path before returning control to the caller.

    private static EvaluationExecutionOptions
        ResolveEvaluationExecution(
            PsoParameters parameters)
    {
        if (parameters.EnableParallelObjectiveEvaluation)
        {
            return parameters.EvaluationExecution;
        }

        return new EvaluationExecutionOptions
        { // Supply the configuration values before the constructed object is used.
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
        { // Process the current item selected by the particle index.
            double fitness =
                buffers.CurrentFitness[particle];

            if (context.WouldImprove(fitness))
            {
                double[] snapshot =
                    buffers.GetPositionReadOnly(
                            particle)
                        .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

                context.RegisterOwnedExternalEvaluationSnapshot(
                    snapshot,
                    fitness);
            }
            else
            { // Handle the complementary case after the preceding condition failed.
                context.RegisterExternalEvaluation(
                    fitness);
            }
        } // Finish the current indexed update before advancing particle.
    }

    private static void EnsureGraph(
        NeighborhoodGraphHolder holder,
        IPsoTopology topology,
        PsoSwarmBuffers buffers,
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        long iteration,
        IRandomSource topologyRandom) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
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
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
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
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    }

    private static double[] CreateVelocityLimits(
        IBoundedContinuousSearchSpace searchSpace,
        double? rangeFraction)
    { // Prepare the inputs and configuration assembled by CreateVelocityLimits.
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
        { // Process the current item selected by the d index.
            limits[d] =
                (upper[d] - lower[d]) *
                rangeFraction.Value;
        } // Finish the current indexed update before advancing d.

        return limits;
    } // Finish construction before returning the requested component or value.

    private static PsoIterationState CreateIterationState(
        PsoParameters parameters,
        int dimension) => // Size the constructed representation for this many coordinates.
        new(
            parameters.SwarmSize,
            dimension,
            parameters.Topology.Descriptor.Id,
            parameters.InfluencePolicy.Descriptor.Id,
            parameters.VelocityDynamics.Id);

    private sealed class NeighborhoodGraphHolder
    { // Keep the implementation and owned state for NeighborhoodGraphHolder within this type.
        public MetaheuristicsPlatform.Graphs.NeighborhoodGraph?
            Graph { get; set; }
    } // End the scope of the members that make up NeighborhoodGraphHolder.
} // End the scope of the members that make up ParticleSwarmOptimizer.
