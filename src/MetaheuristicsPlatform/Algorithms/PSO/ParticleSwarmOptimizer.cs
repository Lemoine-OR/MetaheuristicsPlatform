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
        new() // Construct the target-typed value before applying the settings below.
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
            throw new NotSupportedException( // Reject an operation outside the contract supported by this implementation.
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
                swarmSize, // Pass the number of particles in the swarm to PsoSwarmBuffers.
                dimension); // Pass the number of decision coordinates to PsoSwarmBuffers.

        var randomStreams =
            new PsoParticleRandomStreams(
                swarmSize, // Pass the number of particles in the swarm to PsoParticleRandomStreams.
                runtimeOptions.Seed,
                runtimeOptions.RandomSourceFactory);

        double[] attractionScratch =
            GC.AllocateUninitializedArray<double>(
                checked(swarmSize * dimension));

        int[] neighborhoodBestGuides =
            GC.AllocateUninitializedArray<int>(
                swarmSize); // Pass the number of particles in the swarm to AllocateUninitializedArray.

        IRandomSource topologyRandom =
            runtimeOptions.RandomSourceFactory.Create(
                RandomStreamSeed.Derive(
                    runtimeOptions.Seed,
                    0x50534F5F544F504FUL)) ??
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Random-source factory returned null for the topology stream.");

        double[] velocityLimits =
            CreateVelocityLimits(
                continuousProblem.SearchSpace, // Use the dimension and bounds from the checked continuous problem contract.
                parameters.VelocityLimitRangeFraction); // Use the configured velocity limit range fraction for this operation.

        var bounds =
            new PsoBoundsCache(
                continuousProblem.SearchSpace); // Pass the configured search space to PsoBoundsCache.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new OptimizationContext<double[]>( // Create shared evaluation, stopping, and progress accounting for continuous vectors.
                Descriptor,
                problem, // Pass the problem definition to OptimizationContext<double[]>.
                solutionCloner, // Pass the solution snapshot policy to OptimizationContext<double[]>.
                stoppingCriterion, // Pass the configured stopping policy to OptimizationContext<double[]>.
                runtimeOptions,
                callback, // Pass the progress observer to OptimizationContext<double[]>.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        PsoIterationState algorithmState =
            CreateIterationState(
                parameters, // Capture the method-specific settings in the state snapshot.
                dimension); // Capture the number of decision coordinates in the state snapshot.

        context.Start(algorithmState);

        InitializeSwarm(
            buffers, // Use the search workspace when building the requested state or component.
            continuousProblem.SearchSpace, // Use the dimension and bounds from the checked continuous problem contract.
            parameters, // Use the method-specific settings when building the requested state or component.
            randomStreams, // Use the indexed random streams for this run when building the requested state or component.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        EvaluateAndInitializePersonalBest(
            continuousProblem, // Supply the problem definition to the evaluation operation.
            parameters, // Supply the method-specific settings to the evaluation operation.
            buffers, // Supply the search workspace to the evaluation operation.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        CommitEvaluations(
            context, // Pass the context carrying run state and services to CommitEvaluations.
            buffers); // Pass the search workspace to CommitEvaluations.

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
            { // Keep the work that requires this condition separate from its alternative.
                socialContext =
                    new PsoSocialContext(
                        buffers.Positions,
                        buffers.PersonalBestPositions,
                        buffers.PersonalBestFitness,
                        swarmSize, // Pass the number of particles in the swarm to PsoSocialContext.
                        dimension, // Pass the number of decision coordinates to PsoSocialContext.
                        problem.Sense); // Pass the configured optimization direction to PsoSocialContext.
            } // Finish the selected case before the common continuation.
            else
            { // Handle the complementary case after the preceding condition failed.
                EnsureGraph(
                    graphHolder,
                    parameters.Topology, // Use the configured topology for this operation.
                    buffers, // Pass the search workspace to EnsureGraph.
                    problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                    context.State.Iteration,
                    topologyRandom);

                socialContext =
                    new PsoSocialContext(
                        buffers.Positions,
                        buffers.PersonalBestPositions,
                        buffers.PersonalBestFitness,
                        swarmSize, // Pass the number of particles in the swarm to PsoSocialContext.
                        dimension, // Pass the number of decision coordinates to PsoSocialContext.
                        graphHolder.Graph!,
                        problem.Sense); // Pass the configured optimization direction to PsoSocialContext.
            } // Finish the alternative path before continuing.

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
                    parameters.Topology, // Use the configured topology for this operation.
                    parameters.MovementExecution, // Use the configured movement execution for this operation.
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
            }

            MovePopulation(
                buffers, // Pass the search workspace to MovePopulation.
                socialContext,
                parameters, // Pass the method-specific settings to MovePopulation.
                dynamics,
                randomStreams, // Pass the indexed random streams for this run to MovePopulation.
                neighborhoodBestGuides,
                bounds, // Pass the applicable variable bounds to MovePopulation.
                velocityLimits,
                attractionScratch,
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            EvaluateAndUpdatePersonalBest(
                continuousProblem, // Supply the problem definition to the evaluation operation.
                parameters, // Supply the method-specific settings to the evaluation operation.
                buffers, // Supply the search workspace to the evaluation operation.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            CommitEvaluations(
                context, // Pass the context carrying run state and services to CommitEvaluations.
                buffers); // Pass the search workspace to CommitEvaluations.

            algorithmState =
                CreateIterationState(
                    parameters, // Capture the method-specific settings in the state snapshot.
                    dimension); // Capture the number of decision coordinates in the state snapshot.

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                algorithmState);

            stop = // Update the checkpoint decision for the current search step.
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
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        PsoParameters parameters,
        PsoParticleRandomStreams randomStreams,
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Prepare the state consumed by the first search update.
        double[] lower = // Compute the lower bound once for the operations that follow.
            searchSpace.LowerBounds.ToArray(); // Compute the lower bound using the operation and inputs below.

        double[] upper = // Compute the upper bound once for the operations that follow.
            searchSpace.UpperBounds.ToArray(); // Compute the upper bound using the operation and inputs below.

        PsoRangeExecutor.ForParticles(
            buffers.SwarmSize,
            buffers.Dimension, // Pass the number of decision coordinates to ForParticles.
            parameters.MovementExecution, // Use the configured movement execution for this operation.
            (start, end) =>
            { // Keep the callback's work scoped to the current invocation.
                for (int particle = start; // Process the particle at the current swarm index.
                     particle < end;
                     particle++) // Advance the index of the particle being processed after accounting for the current item.
                { // Process the current item selected by the particle index.
                    IRandomSource random = // Resolve the random source used by the operations that follow.
                        randomStreams.Get(particle); // Compute the caller's random stream using the operation and inputs below.

                    Span<double> position =
                        buffers.GetPosition(particle);

                    Span<double> velocity = // Compute the particle velocity data once for the operations that follow.
                        buffers.GetVelocity(particle); // Compute the particle velocity data using the operation and inputs below.

                    searchSpace.Sample(
                        random, // Continue sampling from the stream supplied by the caller.
                        position);

                    for (int d = 0; // Index this pass using the number of decision coordinates as its boundary.
                         d < buffers.Dimension;
                         d++)
                    { // Process the current item selected by the d index.
                        double maxInitialVelocity =
                            (upper[d] - lower[d]) *
                            parameters.InitialVelocityRangeFraction;

                        velocity[d] = // Write the indexed entry from the particle velocity data into its indexed slot.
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
                parameters); // Pass the method-specific settings to ResolveEvaluationExecution.

        EvaluationCharacteristics characteristics =
            ResolveEvaluationCharacteristics(
                problem, // Pass the problem definition to ResolveEvaluationCharacteristics.
                parameters); // Pass the method-specific settings to ResolveEvaluationCharacteristics.

        EvaluationExecutor.ForCandidates(
            buffers.SwarmSize,
            buffers.Dimension, // Pass the number of decision coordinates to ForCandidates.
            characteristics,
            execution,
            (start, end) =>
            { // Keep the callback's work scoped to the current invocation.
                for (int particle = start; // Process the particle at the current swarm index.
                     particle < end;
                     particle++) // Advance the index of the particle being processed after accounting for the current item.
                { // Process the current item selected by the particle index.
                    ReadOnlySpan<double> position =
                        buffers.GetPositionReadOnly(
                            particle); // Pass the index of the particle being processed to GetPositionReadOnly.

                    double fitness = // Compute the fitness data once for the operations that follow.
                        problem.Evaluate( // Compute the fitness data using the operation and inputs below.
                            position);

                    buffers.CurrentFitness[particle] =
                        fitness;

                    position.CopyTo(
                        buffers.GetPersonalBestPosition(
                            particle)); // Pass the index of the particle being processed to GetPersonalBestPosition.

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
                parameters); // Pass the method-specific settings to ResolveEvaluationExecution.

        EvaluationCharacteristics characteristics =
            ResolveEvaluationCharacteristics(
                problem, // Pass the problem definition to ResolveEvaluationCharacteristics.
                parameters); // Pass the method-specific settings to ResolveEvaluationCharacteristics.

        OptimizationSense sense =
            problem.Sense;

        EvaluationExecutor.ForCandidates(
            buffers.SwarmSize,
            buffers.Dimension, // Pass the number of decision coordinates to ForCandidates.
            characteristics,
            execution,
            (start, end) =>
            { // Keep the callback's work scoped to the current invocation.
                for (int particle = start; // Process the particle at the current swarm index.
                     particle < end;
                     particle++) // Advance the index of the particle being processed after accounting for the current item.
                { // Process the current item selected by the particle index.
                    ReadOnlySpan<double> position =
                        buffers.GetPositionReadOnly(
                            particle); // Pass the index of the particle being processed to GetPositionReadOnly.

                    double fitness = // Compute the fitness data once for the operations that follow.
                        problem.Evaluate( // Compute the fitness data using the operation and inputs below.
                            position);

                    buffers.CurrentFitness[particle] =
                        fitness;

                    double personalBest = // Read the particle's historical best state from the relevant indexed position.
                        buffers.PersonalBestFitness[
                            particle];

                    if (double.IsNaN(personalBest) ||
                        sense.IsBetter(
                            fitness, // Pass the fitness data to IsBetter.
                            personalBest)) // Pass the particle's historical best state to IsBetter.
                    { // Enter the replacement path only for a better objective under the configured sense.
                        position.CopyTo(
                            buffers.GetPersonalBestPosition(
                                particle)); // Pass the index of the particle being processed to GetPersonalBestPosition.

                        buffers.PersonalBestFitness[
                            particle] =
                            fitness;
                    } // Keep the improvement update within the successful comparison branch.
                } // Finish the current indexed update before advancing particle.
            },
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    } // Finish this evaluation path before returning control to the caller.

    private static EvaluationExecutionOptions
        ResolveEvaluationExecution(
            PsoParameters parameters)
    { // Resolve the requested value from the available inputs and state.
        if (parameters.EnableParallelObjectiveEvaluation)
        {
            return parameters.EvaluationExecution;
        }

        return new EvaluationExecutionOptions // Package this path's result using EvaluationExecutionOptions.
        { // Supply the configuration values before the constructed object is used.
            Mode =
                MetaheuristicsPlatform.Execution.EvaluationExecutionMode.Sequential
        };
    } // End the lookup after resolving the requested value or its failure path.

    private static EvaluationCharacteristics
        ResolveEvaluationCharacteristics(
            ISpanContinuousOptimizationProblem problem,
            PsoParameters parameters)
    { // Resolve the requested value from the available inputs and state.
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
    } // End the lookup after resolving the requested value or its failure path.
    private static void CommitEvaluations(
        OptimizationContext<double[]> context,
        PsoSwarmBuffers buffers)
    { // Limit intermediate state for CommitEvaluations to the current operation.
        for (int particle = 0; // Process the particle at the current swarm index.
             particle < buffers.SwarmSize;
             particle++) // Advance the index of the particle being processed after accounting for the current item.
        { // Process the current item selected by the particle index.
            double fitness = // Read the fitness data from the relevant indexed position.
                buffers.CurrentFitness[particle];

            if (context.WouldImprove(fitness))
            { // Keep the work that requires this condition separate from its alternative.
                double[] snapshot =
                    buffers.GetPositionReadOnly(
                            particle) // Pass the index of the particle being processed to GetPositionReadOnly.
                        .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

                context.RegisterOwnedExternalEvaluationSnapshot(
                    snapshot,
                    fitness); // Pass the fitness data to RegisterOwnedExternalEvaluationSnapshot.
            } // Finish the selected case before the common continuation.
            else
            { // Handle the complementary case after the preceding condition failed.
                context.RegisterExternalEvaluation(
                    fitness); // Pass the fitness data to RegisterExternalEvaluation.
            } // Finish the alternative path before continuing.
        } // Finish the current indexed update before advancing particle.
    } // Return control to the caller after CommitEvaluations completes.

    private static void EnsureGraph(
        NeighborhoodGraphHolder holder,
        IPsoTopology topology,
        PsoSwarmBuffers buffers,
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        long iteration,
        IRandomSource topologyRandom) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Limit intermediate state for EnsureGraph to the current operation.
        if (holder.Graph is not null)
        { // Use the optional input only after verifying that it was supplied.
            return;
        } // Rejoin the common path after processing the available optional input.

        var topologyContext =
            new PsoTopologyContext(
                buffers.SwarmSize,
                iteration, // Pass the current iteration index to PsoTopologyContext.
                sense, // Pass the objective direction to PsoTopologyContext.
                currentFitness:
                    buffers.CurrentFitness,
                personalBestFitness:
                    buffers.PersonalBestFitness);

        holder.Graph =
            topology.CreateGraph(
                topologyContext,
                topologyRandom);
    } // Return control to the caller after EnsureGraph completes.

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
    { // Limit intermediate state for MovePopulation to the current operation.
        PsoRangeExecutor.ForParticles(
            buffers.SwarmSize,
            buffers.Dimension, // Pass the number of decision coordinates to ForParticles.
            parameters.MovementExecution, // Use the configured movement execution for this operation.
            (start, end) =>
            { // Keep the callback's work scoped to the current invocation.
                PsoMovementKernel.UpdateRange(
                    start,
                    end,
                    buffers, // Pass the search workspace to UpdateRange.
                    socialContext,
                    parameters.InfluencePolicy, // Use the configured influence policy for this operation.
                    dynamics,
                    randomStreams, // Pass the indexed random streams for this run to UpdateRange.
                    neighborhoodBestGuides,
                    bounds.Lower, // Pass the lower endpoint to UpdateRange.
                    bounds.Upper, // Pass the upper endpoint to UpdateRange.
                    velocityLimits,
                    parameters.BoundaryHandling, // Use the configured boundary handling for this operation.
                    attractionScratch);
            },
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    } // Return control to the caller after MovePopulation completes.

    private static double[] CreateVelocityLimits(
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        double? rangeFraction)
    { // Prepare the inputs and configuration assembled by CreateVelocityLimits.
        if (!rangeFraction.HasValue)
        {
            return Array.Empty<double>();
        }

        double[] limits =
            new double[searchSpace.Dimension];

        double[] lower = // Compute the lower bound once for the operations that follow.
            searchSpace.LowerBounds.ToArray(); // Compute the lower bound using the operation and inputs below.

        double[] upper = // Compute the upper bound once for the operations that follow.
            searchSpace.UpperBounds.ToArray(); // Compute the upper bound using the operation and inputs below.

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
            parameters.SwarmSize, // Use the configured swarm size for this operation.
            dimension, // Initialize the constructed value using the number of decision coordinates.
            parameters.Topology.Descriptor.Id,
            parameters.InfluencePolicy.Descriptor.Id,
            parameters.VelocityDynamics.Id);

    private sealed class NeighborhoodGraphHolder
    { // Keep the implementation and owned state for NeighborhoodGraphHolder within this type.
        public MetaheuristicsPlatform.Graphs.NeighborhoodGraph?
            Graph { get; set; }
    } // End the scope of the members that make up NeighborhoodGraphHolder.
} // End the scope of the members that make up ParticleSwarmOptimizer.
