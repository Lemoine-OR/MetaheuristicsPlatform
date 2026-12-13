using MetaheuristicsPlatform.Algorithms.PSO.Dynamics; // Bring the MetaheuristicsPlatform.Algorithms.PSO.Dynamics contracts into scope for this file.
using MetaheuristicsPlatform.Algorithms.PSO.Execution; // Bring the MetaheuristicsPlatform.Algorithms.PSO.Execution contracts into scope for this file.
using MetaheuristicsPlatform.Algorithms.PSO.Social; // Bring the MetaheuristicsPlatform.Algorithms.PSO.Social contracts into scope for this file.
using MetaheuristicsPlatform.Algorithms.PSO.State; // Bring the MetaheuristicsPlatform.Algorithms.PSO.State contracts into scope for this file.
using MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Bring the MetaheuristicsPlatform.Algorithms.PSO.Topologies contracts into scope for this file.
using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.
using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.PSO; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO namespace.

/// <summary>
/// High-performance synchronous continuous Particle Swarm Optimizer.
/// </summary>
public sealed class ParticleSwarmOptimizer : // Keep the state and operations for ParticleSwarmOptimizer together.
    IMetaheuristic<double[], PsoParameters> // Provide the IMetaheuristic<double[], PsoParameters> contract through this implementation.
{ // Keep the implementation and owned state for ParticleSwarmOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = "pso-continuous", // Set the id for later work on this path.
            Name = "Particle Swarm Optimization", // Set the constructed object's name before using it.
            Acronym = "PSO", // Set the constructed object's acronym before using it.
            SolutionModel = // Set the constructed object's solution model before using it.
                MetaheuristicSolutionModel.Population, // Use this value for the solution model update.
            Families = // Group the implementation under the scientific families listed below.
                MetaheuristicFamily.SwarmIntelligence, // Use this value for the families update.
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.Swarm | // Compute the next mechanisms from the following expression.
                MetaheuristicMechanism.Adaptive, // Include this flag alongside the other capabilities described by the mask.
            SearchSpaces = // Declare the search-space representations supported by this catalog descriptor.
                SearchSpaceKind.Continuous, // Use this value for the search spaces update.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = new[] // Set the constructed object's references before using it.
            { // List the values in the order expected by the receiving operation.
                PsoSocialReferences.KennedyEberhart1995, // Set entry 0 in the ordered data supplied by this initializer.
                PsoSocialReferences.ClercKennedy2002, // Set entry 1 in the ordered data supplied by this initializer.
                PsoSocialReferences.MendesKennedyNeves2004 // Set entry 2 in the ordered data supplied by this initializer.
            } // Keep the array entries together as one ordered input.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public PsoParameters CreateDefaultParameters() => // Expose the default configuration separately from the active run.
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

        if (problem is not // Reject the invalid input or state before the remaining operation can use it.
            ISpanContinuousOptimizationProblem continuousProblem) // Use the completed condition to select whether this branch may proceed.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new NotSupportedException( // Reject an operation outside the contract supported by this implementation.
                "The high-performance continuous PSO requires " + // Include this value in the accumulated sum.
                "ISpanContinuousOptimizationProblem."); // Include this value in the accumulated sum.
        } // Continue into the operation only when the guard permits it.

        OptimizationOptions runtimeOptions = // Keep the runtime options local to the operation that uses it below.
            options ?? new OptimizationOptions(); // Provide the initial value for the runtime options.

        runtimeOptions.Validate(); // Check the preconditions enforced by Validate before continuing.

        int swarmSize = // Keep the swarm size local to the operation that uses it below.
            parameters.SwarmSize; // Read the current swarm size into the local swarm size.

        int dimension = // Resolve the number of coordinates before allocating or traversing candidate storage.
            continuousProblem.SearchSpace.Dimension; // Read the current dimension into the local dimension.

        var buffers = // Keep the buffers local to the operation that uses it below.
            new PsoSwarmBuffers( // Construct the value used for the search workspace before invoking its consumers.
                swarmSize, // Pass the number of particles in the swarm to PsoSwarmBuffers.
                dimension); // Pass the number of decision coordinates to PsoSwarmBuffers.

        var randomStreams = // Keep the random streams local to the operation that uses it below.
            new PsoParticleRandomStreams( // Construct the value used for the indexed random streams for this run before invoking its consumers.
                swarmSize, // Pass the number of particles in the swarm to PsoParticleRandomStreams.
                runtimeOptions.Seed, // Read the seed value for PsoParticleRandomStreams.
                runtimeOptions.RandomSourceFactory); // Read the random source factory value for PsoParticleRandomStreams.

        double[] attractionScratch = // Keep the attraction scratch local to the operation that uses it below.
            GC.AllocateUninitializedArray<double>( // Compute attraction scratch from the inputs supplied in the following call.
                checked(swarmSize * dimension)); // Finish establishing the local attraction scratch before using it below.

        int[] neighborhoodBestGuides = // Keep the neighborhood best guides local to the operation that uses it below.
            GC.AllocateUninitializedArray<int>( // Compute neighborhood best guides from the inputs supplied in the following call.
                swarmSize); // Pass the number of particles in the swarm to AllocateUninitializedArray.

        IRandomSource topologyRandom = // Keep the topology random local to the operation that uses it below.
            runtimeOptions.RandomSourceFactory.Create( // Provide the initial value for the topology random.
                RandomStreamSeed.Derive( // Use the value computed by Derive as an input to Create.
                    runtimeOptions.Seed, // Use runtimeOptions's seed as an input to Derive.
                    0x50534F5F544F504FUL)) ?? // Use this fixed numeric input at argument 2 of Derive.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Random-source factory returned null for the topology stream."); // Supply this fixed value at argument 1 of InvalidOperationException.

        double[] velocityLimits = // Keep the velocity limits local to the operation that uses it below.
            CreateVelocityLimits( // Compute velocity limits from the inputs supplied in the following call.
                continuousProblem.SearchSpace, // Use the dimension and bounds from the checked continuous problem contract.
                parameters.VelocityLimitRangeFraction); // Use the configured velocity limit range fraction for this operation.

        var bounds = // Keep the bounds local to the operation that uses it below.
            new PsoBoundsCache( // Construct the value used for the applicable variable bounds before invoking its consumers.
                continuousProblem.SearchSpace); // Pass the configured search space to PsoBoundsCache.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new OptimizationContext<double[]>( // Create shared evaluation, stopping, and progress accounting for continuous vectors.
                Descriptor, // Supply Descriptor as input 1 to OptimizationContext<double[]>.
                problem, // Pass the problem definition to OptimizationContext<double[]>.
                solutionCloner, // Pass the solution snapshot policy to OptimizationContext<double[]>.
                stoppingCriterion, // Pass the configured stopping policy to OptimizationContext<double[]>.
                runtimeOptions, // Supply runtimeOptions as input 5 to OptimizationContext<double[]>.
                callback, // Pass the progress observer to OptimizationContext<double[]>.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        PsoIterationState algorithmState = // Keep the algorithm state local to the operation that uses it below.
            CreateIterationState( // Compute algorithm state from the inputs supplied in the following call.
                parameters, // Capture the method-specific settings in the state snapshot.
                dimension); // Capture the number of decision coordinates in the state snapshot.

        context.Start(algorithmState); // Perform the start operation before continuing with this path.

        InitializeSwarm( // Prepare state through InitializeSwarm before consuming it.
            buffers, // Use the search workspace when building the requested state or component.
            continuousProblem.SearchSpace, // Use the dimension and bounds from the checked continuous problem contract.
            parameters, // Use the method-specific settings when building the requested state or component.
            randomStreams, // Use the indexed random streams for this run when building the requested state or component.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        EvaluateAndInitializePersonalBest( // Perform the evaluate and initialize personal best operation before continuing with this path.
            continuousProblem, // Supply the problem definition to the evaluation operation.
            parameters, // Supply the method-specific settings to the evaluation operation.
            buffers, // Supply the search workspace to the evaluation operation.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        CommitEvaluations( // Apply the change through CommitEvaluations before the following search work.
            context, // Pass the context carrying run state and services to CommitEvaluations.
            buffers); // Pass the search workspace to CommitEvaluations.

        StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
            context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                algorithmState); // Supply algorithmState as input 1 to EvaluateStopping.

        if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
        { // Take the requested termination path before starting another search step.
            return context.Complete( // Finalize the run using the stop decision and state supplied below.
                stop, // Attach the current termination decision when finalizing the run.
                algorithmState); // Supply algorithmState as input 2 to Complete.
        } // Keep the early return scoped to a positive stop decision.

        NeighborhoodGraphHolder graphHolder = // Keep the graph holder local to the operation that uses it below.
            new(); // Construct the value used for graph holder before invoking its consumers.

        while (true) // Use the exit checks inside the loop to determine when the work is finished.
        { // Perform one pass while the loop condition still permits progress.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            bool implicitFullyConnectedCanonical = // Keep the implicit fully connected canonical local to the operation that uses it below.
                parameters.Topology is FullyConnectedTopology && // Provide the initial value for the implicit fully connected canonical.
                parameters.InfluencePolicy is CanonicalBestInfluencePolicy; // Finish establishing the local implicit fully connected canonical before using it below.

            PsoSocialContext socialContext; // Reserve the local social context for the value established below.

            if (implicitFullyConnectedCanonical) // Use the implicit fully connected canonical flag to select this path.
            { // Keep the work that requires this condition separate from its alternative.
                socialContext = // Set the social context for later work on this path.
                    new PsoSocialContext( // Use this value for the social context update.
                        buffers.Positions, // Read the positions value for PsoSocialContext.
                        buffers.PersonalBestPositions, // Read the personal best positions value for PsoSocialContext.
                        buffers.PersonalBestFitness, // Read the personal best fitness value for PsoSocialContext.
                        swarmSize, // Pass the number of particles in the swarm to PsoSocialContext.
                        dimension, // Pass the number of decision coordinates to PsoSocialContext.
                        problem.Sense); // Pass the configured optimization direction to PsoSocialContext.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                EnsureGraph( // Perform the ensure graph operation before continuing with this path.
                    graphHolder, // Supply graphHolder as input 1 to EnsureGraph.
                    parameters.Topology, // Use the configured topology for this operation.
                    buffers, // Pass the search workspace to EnsureGraph.
                    problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                    context.State.Iteration, // Read the iteration value for EnsureGraph.
                    topologyRandom); // Supply topologyRandom as input 6 to EnsureGraph.

                socialContext = // Set the social context for later work on this path.
                    new PsoSocialContext( // Use this value for the social context update.
                        buffers.Positions, // Read the positions value for PsoSocialContext.
                        buffers.PersonalBestPositions, // Read the personal best positions value for PsoSocialContext.
                        buffers.PersonalBestFitness, // Read the personal best fitness value for PsoSocialContext.
                        swarmSize, // Pass the number of particles in the swarm to PsoSocialContext.
                        dimension, // Pass the number of decision coordinates to PsoSocialContext.
                        graphHolder.Graph!, // Use the value after applying the operation specified for this argument.
                        problem.Sense); // Pass the configured optimization direction to PsoSocialContext.
            } // Finish the alternative path before continuing.

            PsoVelocityCoefficients dynamics = // Keep the dynamics local to the operation that uses it below.
                parameters.VelocityDynamics // Use the result of GetCoefficients as the dynamics for subsequent work.
                    .GetCoefficients( // Read or invoke the get coefficients member on the value produced above.
                        context.State.Iteration); // Read the iteration value for GetCoefficients.

            if (parameters.InfluencePolicy is // Select this path according to the type, pattern, or comparison check.
                CanonicalBestInfluencePolicy) // Finish evaluating the condition before choosing the permitted path.
            { // Keep the work that depends on this condition within the guarded path.
                PsoNeighborhoodGuideCache.Fill( // Initialize the selected region with a uniform value.
                    neighborhoodBestGuides, // Supply neighborhoodBestGuides as input 1 to Fill.
                    socialContext, // Supply socialContext as input 2 to Fill.
                    parameters.Topology, // Use the configured topology for this operation.
                    parameters.MovementExecution, // Use the configured movement execution for this operation.
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
            } // Rejoin the enclosing operation after handling this condition.

            MovePopulation( // Perform the move population operation before continuing with this path.
                buffers, // Pass the search workspace to MovePopulation.
                socialContext, // Supply socialContext as input 2 to MovePopulation.
                parameters, // Pass the method-specific settings to MovePopulation.
                dynamics, // Supply dynamics as input 4 to MovePopulation.
                randomStreams, // Pass the indexed random streams for this run to MovePopulation.
                neighborhoodBestGuides, // Supply neighborhoodBestGuides as input 6 to MovePopulation.
                bounds, // Pass the applicable variable bounds to MovePopulation.
                velocityLimits, // Supply velocityLimits as input 8 to MovePopulation.
                attractionScratch, // Supply attractionScratch as input 9 to MovePopulation.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            EvaluateAndUpdatePersonalBest( // Perform the evaluate and update personal best operation before continuing with this path.
                continuousProblem, // Supply the problem definition to the evaluation operation.
                parameters, // Supply the method-specific settings to the evaluation operation.
                buffers, // Supply the search workspace to the evaluation operation.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            CommitEvaluations( // Apply the change through CommitEvaluations before the following search work.
                context, // Pass the context carrying run state and services to CommitEvaluations.
                buffers); // Pass the search workspace to CommitEvaluations.

            algorithmState = // Replace the algorithm state with the value returned by CreateIterationState.
                CreateIterationState( // Use the result of CreateIterationState to refresh the algorithm state.
                    parameters, // Capture the method-specific settings in the state snapshot.
                    dimension); // Capture the number of decision coordinates in the state snapshot.

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                context.State.BestFitness, // Use the best objective recorded by the shared run context at this checkpoint.
                algorithmState); // Supply algorithmState as input 2 to CompleteIteration.

            stop = // Update the checkpoint decision for the current search step.
                context.EvaluateStopping( // Consult the run's stop policy at this checkpoint.
                    algorithmState); // Supply algorithmState as input 1 to EvaluateStopping.

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    stop, // Attach the current termination decision when finalizing the run.
                    algorithmState); // Supply algorithmState as input 2 to Complete.
            } // Keep the early return scoped to a positive stop decision.

            if (parameters.Topology.Descriptor.Dynamics is // Select this path according to the type, pattern, or comparison check.
                PsoTopologyDynamics.FitnessDynamic or // Accept this pattern as one of the eligible alternatives.
                PsoTopologyDynamics.SpatialDynamic or // Accept this pattern as one of the eligible alternatives.
                PsoTopologyDynamics.AdaptiveDynamic or // Accept this pattern as one of the eligible alternatives.
                PsoTopologyDynamics.SelfOrganizing or // Accept this pattern as one of the eligible alternatives.
                PsoTopologyDynamics.DynamicRandom) // Use the completed condition to select whether this branch may proceed.
            { // Keep the work that depends on this condition within the guarded path.
                graphHolder.Graph = null; // Update the graph on the existing instance.
            } // Rejoin the enclosing operation after handling this condition.
        } // Return to the condition before attempting another pass.
    } // End the run after its result or stopping path has been resolved.

    private static void InitializeSwarm( // Perform initialize swarm using the supplied inputs.
        PsoSwarmBuffers buffers, // Use the search workspace supplied by the caller.
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        PsoParameters parameters, // Use the method-specific settings supplied by the caller.
        PsoParticleRandomStreams randomStreams, // Use the indexed random streams for this run supplied by the caller.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Prepare the state consumed by the first search update.
        double[] lower = // Compute the lower bound once for the operations that follow.
            searchSpace.LowerBounds.ToArray(); // Compute the lower bound using the operation and inputs below.

        double[] upper = // Compute the upper bound once for the operations that follow.
            searchSpace.UpperBounds.ToArray(); // Compute the upper bound using the operation and inputs below.

        PsoRangeExecutor.ForParticles( // Perform the for particles operation before continuing with this path.
            buffers.SwarmSize, // Use buffers's swarm size as an input to ForParticles.
            buffers.Dimension, // Pass the number of decision coordinates to ForParticles.
            parameters.MovementExecution, // Use the configured movement execution for this operation.
            (start, end) => // Supply a callback that the enclosing operation invokes with its current input.
            { // Keep the callback's work scoped to the current invocation.
                for (int particle = start; // Process the particle at the current swarm index.
                     particle < end; // Keep this pass within the range ending at end.
                     particle++) // Advance the index of the particle being processed after accounting for the current item.
                { // Process the current item selected by the particle index.
                    IRandomSource random = // Resolve the random source used by the operations that follow.
                        randomStreams.Get(particle); // Compute the caller's random stream using the operation and inputs below.

                    Span<double> position = // Keep the position local to the operation that uses it below.
                        buffers.GetPosition(particle); // Use the result of GetPosition as the position for subsequent work.

                    Span<double> velocity = // Compute the particle velocity data once for the operations that follow.
                        buffers.GetVelocity(particle); // Compute the particle velocity data using the operation and inputs below.

                    searchSpace.Sample( // Sample an initial candidate using the configured representation and bounds.
                        random, // Continue sampling from the stream supplied by the caller.
                        position); // Supply position as input 2 to Sample.

                    for (int d = 0; // Index this pass using the number of decision coordinates as its boundary.
                         d < buffers.Dimension; // Keep this pass within the range ending at buffers.Dimension.
                         d++) // Advance the traversal index only after processing the current entry.
                    { // Process the current item selected by the d index.
                        double maxInitialVelocity = // Keep the max initial velocity local to the operation that uses it below.
                            (upper[d] - lower[d]) * // Use this value as a factor in the product.
                            parameters.InitialVelocityRangeFraction; // Use this value as a factor in the product.

                        velocity[d] = // Write the indexed entry from the particle velocity data into its indexed slot.
                            ((2.0 * // Use this value as a factor in the product.
                              random.NextDouble()) - // Draw the stochastic input from the current random source.
                             1.0) * // Subtract this value from the first term.
                            maxInitialVelocity; // Use the max initial velocity as a factor in the product.
                    } // Finish the current indexed update before advancing d.
                } // Finish the current indexed update before advancing particle.
            }, // Finish supplying this expression's values before proceeding to its consumer.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    } // End initialization after setting up the initial search state.

    private static void EvaluateAndInitializePersonalBest( // Perform evaluate and initialize personal best using the supplied inputs.
        ISpanContinuousOptimizationProblem problem, // Use the problem definition supplied by the caller.
        PsoParameters parameters, // Use the method-specific settings supplied by the caller.
        PsoSwarmBuffers buffers, // Use the search workspace supplied by the caller.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Keep the evaluation state and temporary results scoped to this call.
        EvaluationExecutionOptions execution = // Keep the execution local to the operation that uses it below.
            ResolveEvaluationExecution( // Compute execution from the inputs supplied in the following call.
                parameters); // Pass the method-specific settings to ResolveEvaluationExecution.

        EvaluationCharacteristics characteristics = // Keep the characteristics local to the operation that uses it below.
            ResolveEvaluationCharacteristics( // Compute characteristics from the inputs supplied in the following call.
                problem, // Pass the problem definition to ResolveEvaluationCharacteristics.
                parameters); // Pass the method-specific settings to ResolveEvaluationCharacteristics.

        EvaluationExecutor.ForCandidates( // Dispatch the evaluation work using the requested execution policy.
            buffers.SwarmSize, // Use buffers's swarm size as an input to ForCandidates.
            buffers.Dimension, // Pass the number of decision coordinates to ForCandidates.
            characteristics, // Supply characteristics as input 3 to ForCandidates.
            execution, // Supply execution as input 4 to ForCandidates.
            (start, end) => // Supply a callback that the enclosing operation invokes with its current input.
            { // Keep the callback's work scoped to the current invocation.
                for (int particle = start; // Process the particle at the current swarm index.
                     particle < end; // Keep this pass within the range ending at end.
                     particle++) // Advance the index of the particle being processed after accounting for the current item.
                { // Process the current item selected by the particle index.
                    ReadOnlySpan<double> position = // Keep the position local to the operation that uses it below.
                        buffers.GetPositionReadOnly( // Compute position from the inputs supplied in the following call.
                            particle); // Pass the index of the particle being processed to GetPositionReadOnly.

                    double fitness = // Compute the fitness data once for the operations that follow.
                        problem.Evaluate( // Compute the fitness data using the operation and inputs below.
                            position); // Supply position as input 1 to Evaluate.

                    buffers.CurrentFitness[particle] = // Store this step's value in the selected entry of buffers.CurrentFitness.
                        fitness; // Store the updated value for later work in this operation.

                    position.CopyTo( // Transfer the values in source order into the selected destination.
                        buffers.GetPersonalBestPosition( // Write the copied values into this destination while preserving source order.
                            particle)); // Pass the index of the particle being processed to GetPersonalBestPosition.

                    buffers.PersonalBestFitness[particle] = // Store this step's value in the selected entry of buffers.PersonalBestFitness.
                        fitness; // Store the updated value for later work in this operation.
                } // Finish the current indexed update before advancing particle.
            }, // Finish supplying this expression's values before proceeding to its consumer.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    } // Finish this evaluation path before returning control to the caller.

    private static void EvaluateAndUpdatePersonalBest( // Perform evaluate and update personal best using the supplied inputs.
        ISpanContinuousOptimizationProblem problem, // Use the problem definition supplied by the caller.
        PsoParameters parameters, // Use the method-specific settings supplied by the caller.
        PsoSwarmBuffers buffers, // Use the search workspace supplied by the caller.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Keep the evaluation state and temporary results scoped to this call.
        EvaluationExecutionOptions execution = // Keep the execution local to the operation that uses it below.
            ResolveEvaluationExecution( // Compute execution from the inputs supplied in the following call.
                parameters); // Pass the method-specific settings to ResolveEvaluationExecution.

        EvaluationCharacteristics characteristics = // Keep the characteristics local to the operation that uses it below.
            ResolveEvaluationCharacteristics( // Compute characteristics from the inputs supplied in the following call.
                problem, // Pass the problem definition to ResolveEvaluationCharacteristics.
                parameters); // Pass the method-specific settings to ResolveEvaluationCharacteristics.

        OptimizationSense sense = // Keep the sense local to the operation that uses it below.
            problem.Sense; // Read the current sense into the local sense.

        EvaluationExecutor.ForCandidates( // Dispatch the evaluation work using the requested execution policy.
            buffers.SwarmSize, // Use buffers's swarm size as an input to ForCandidates.
            buffers.Dimension, // Pass the number of decision coordinates to ForCandidates.
            characteristics, // Supply characteristics as input 3 to ForCandidates.
            execution, // Supply execution as input 4 to ForCandidates.
            (start, end) => // Supply a callback that the enclosing operation invokes with its current input.
            { // Keep the callback's work scoped to the current invocation.
                for (int particle = start; // Process the particle at the current swarm index.
                     particle < end; // Keep this pass within the range ending at end.
                     particle++) // Advance the index of the particle being processed after accounting for the current item.
                { // Process the current item selected by the particle index.
                    ReadOnlySpan<double> position = // Keep the position local to the operation that uses it below.
                        buffers.GetPositionReadOnly( // Compute position from the inputs supplied in the following call.
                            particle); // Pass the index of the particle being processed to GetPositionReadOnly.

                    double fitness = // Compute the fitness data once for the operations that follow.
                        problem.Evaluate( // Compute the fitness data using the operation and inputs below.
                            position); // Supply position as input 1 to Evaluate.

                    buffers.CurrentFitness[particle] = // Store this step's value in the selected entry of buffers.CurrentFitness.
                        fitness; // Store the updated value for later work in this operation.

                    double personalBest = // Read the particle's historical best state from the relevant indexed position.
                        buffers.PersonalBestFitness[ // Provide the initial value for the personal best.
                            particle]; // Finish establishing the local personal best before using it below.

                    if (double.IsNaN(personalBest) || // Take this branch when any of the stated alternatives holds.
                        sense.IsBetter( // Allow this alternative condition to satisfy the check.
                            fitness, // Pass the fitness data to IsBetter.
                            personalBest)) // Pass the particle's historical best state to IsBetter.
                    { // Enter the replacement path only for a better objective under the configured sense.
                        position.CopyTo( // Transfer the values in source order into the selected destination.
                            buffers.GetPersonalBestPosition( // Write the copied values into this destination while preserving source order.
                                particle)); // Pass the index of the particle being processed to GetPersonalBestPosition.

                        buffers.PersonalBestFitness[ // Store this step's value in the selected entry of buffers.PersonalBestFitness.
                            particle] = // Store the value for the selected collection entry update.
                            fitness; // Store the updated value for later work in this operation.
                    } // Keep the improvement update within the successful comparison branch.
                } // Finish the current indexed update before advancing particle.
            }, // Finish supplying this expression's values before proceeding to its consumer.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    } // Finish this evaluation path before returning control to the caller.

    private static EvaluationExecutionOptions // Resolve the policy that controls how objective evaluations are dispatched.
        ResolveEvaluationExecution( // Expose the result of resolve evaluation execution through the EvaluationExecutionOptions contract.
            PsoParameters parameters) // Use the method-specific settings supplied by the caller.
    { // Resolve the requested value from the available inputs and state.
        if (parameters.EnableParallelObjectiveEvaluation) // Use the completed condition to select whether this branch may proceed.
        { // Resolve this case immediately instead of running the rest of the operation.
            return parameters.EvaluationExecution; // Expose the resulting evaluation execution to the caller.
        } // Continue into the remaining work only when this early-return condition does not hold.

        return new EvaluationExecutionOptions // Package this path's result using EvaluationExecutionOptions.
        { // Supply the configuration values before the constructed object is used.
            Mode = // Set the constructed object's mode before using it.
                MetaheuristicsPlatform.Execution.EvaluationExecutionMode.Sequential // Use this value for the mode update.
        }; // Complete the initialized value before exposing it to subsequent work.
    } // End the lookup after resolving the requested value or its failure path.

    private static EvaluationCharacteristics // Resolve the evaluation hints used to select the execution policy.
        ResolveEvaluationCharacteristics( // Expose the result of resolve evaluation characteristics through the EvaluationCharacteristics contract.
            ISpanContinuousOptimizationProblem problem, // Use the problem definition supplied by the caller.
            PsoParameters parameters) // Use the method-specific settings supplied by the caller.
    { // Resolve the requested value from the available inputs and state.
        if (parameters.EnableParallelObjectiveEvaluation) // Use the completed condition to select whether this branch may proceed.
        { // Resolve this case immediately instead of running the rest of the operation.
            return problem.EvaluationCharacteristics; // Expose the resulting evaluation characteristics to the caller.
        } // Continue into the remaining work only when this early-return condition does not hold.

        EvaluationCharacteristics source = // Keep the source local to the operation that uses it below.
            problem.EvaluationCharacteristics; // Read the current evaluation characteristics into the local source.

        return source with // Create the next snapshot by overriding the specified values.
        { // Select the fields overridden in the next snapshot.
            SupportsParallelEvaluation = false // Set the constructed object's supports parallel evaluation before using it.
        }; // Complete the initialized value before exposing it to subsequent work.
    } // End the lookup after resolving the requested value or its failure path.
    private static void CommitEvaluations( // Perform commit evaluations using the supplied inputs.
        OptimizationContext<double[]> context, // Use the context carrying run state and services supplied by the caller.
        PsoSwarmBuffers buffers) // Use the search workspace supplied by the caller.
    { // Limit intermediate state for CommitEvaluations to the current operation.
        for (int particle = 0; // Process the particle at the current swarm index.
             particle < buffers.SwarmSize; // Keep this pass within the range ending at buffers.SwarmSize.
             particle++) // Advance the index of the particle being processed after accounting for the current item.
        { // Process the current item selected by the particle index.
            double fitness = // Read the fitness data from the relevant indexed position.
                buffers.CurrentFitness[particle]; // Provide the initial value for the fitness.

            if (context.WouldImprove(fitness)) // Use the predicate's outcome to decide whether to enter the guarded work.
            { // Keep the work that requires this condition separate from its alternative.
                double[] snapshot = // Keep the snapshot local to the operation that uses it below.
                    buffers.GetPositionReadOnly( // Compute snapshot from the inputs supplied in the following call.
                            particle) // Pass the index of the particle being processed to GetPositionReadOnly.
                        .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

                context.RegisterOwnedExternalEvaluationSnapshot( // Perform the register owned external evaluation snapshot operation before continuing with this path.
                    snapshot, // Supply snapshot as input 1 to RegisterOwnedExternalEvaluationSnapshot.
                    fitness); // Pass the fitness data to RegisterOwnedExternalEvaluationSnapshot.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                context.RegisterExternalEvaluation( // Update run accounting for an objective that was evaluated outside the context's own evaluator.
                    fitness); // Pass the fitness data to RegisterExternalEvaluation.
            } // Finish the alternative path before continuing.
        } // Finish the current indexed update before advancing particle.
    } // Return control to the caller after CommitEvaluations completes.

    private static void EnsureGraph( // Perform ensure graph using the supplied inputs.
        NeighborhoodGraphHolder holder, // Receive the holder through the NeighborhoodGraphHolder contract.
        IPsoTopology topology, // Receive the topology through the IPsoTopology contract.
        PsoSwarmBuffers buffers, // Use the search workspace supplied by the caller.
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        long iteration, // Use the current iteration index supplied by the caller.
        IRandomSource topologyRandom) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Limit intermediate state for EnsureGraph to the current operation.
        if (holder.Graph is not null) // Use the completed condition to select whether this branch may proceed.
        { // Use the optional input only after verifying that it was supplied.
            return; // Exit this path before performing the remaining work of the operation.
        } // Rejoin the common path after processing the available optional input.

        var topologyContext = // Keep the topology context local to the operation that uses it below.
            new PsoTopologyContext( // Construct the value used for topology context before invoking its consumers.
                buffers.SwarmSize, // Read the swarm size value for PsoTopologyContext.
                iteration, // Pass the current iteration index to PsoTopologyContext.
                sense, // Pass the objective direction to PsoTopologyContext.
                currentFitness: // Set the current fitness input explicitly for PsoTopologyContext.
                    buffers.CurrentFitness, // Supply the PsoTopologyContext instance constructed for this argument.
                personalBestFitness: // Set the personal best fitness input explicitly for PsoTopologyContext.
                    buffers.PersonalBestFitness); // Finish establishing the local topology context before using it below.

        holder.Graph = // Update the graph on the existing instance.
            topology.CreateGraph( // Use the result of CreateGraph to refresh the graph.
                topologyContext, // Carry the computed topology context into CreateGraph.
                topologyRandom); // Carry the computed topology random into CreateGraph.
    } // Return control to the caller after EnsureGraph completes.

    private static void MovePopulation( // Perform move population using the supplied inputs.
        PsoSwarmBuffers buffers, // Use the search workspace supplied by the caller.
        PsoSocialContext socialContext, // Receive the social context through the PsoSocialContext contract.
        PsoParameters parameters, // Use the method-specific settings supplied by the caller.
        PsoVelocityCoefficients dynamics, // Receive the dynamics through the PsoVelocityCoefficients contract.
        PsoParticleRandomStreams randomStreams, // Use the indexed random streams for this run supplied by the caller.
        int[] neighborhoodBestGuides, // Receive the neighborhood best guides through the int[] contract.
        PsoBoundsCache bounds, // Use the applicable variable bounds supplied by the caller.
        double[] velocityLimits, // Receive the velocity limits through the double[] contract.
        double[] attractionScratch, // Receive the attraction scratch through the double[] contract.
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Limit intermediate state for MovePopulation to the current operation.
        PsoRangeExecutor.ForParticles( // Perform the for particles operation before continuing with this path.
            buffers.SwarmSize, // Use buffers's swarm size as an input to ForParticles.
            buffers.Dimension, // Pass the number of decision coordinates to ForParticles.
            parameters.MovementExecution, // Use the configured movement execution for this operation.
            (start, end) => // Supply a callback that the enclosing operation invokes with its current input.
            { // Keep the callback's work scoped to the current invocation.
                PsoMovementKernel.UpdateRange( // Apply the change through UpdateRange before the following search work.
                    start, // Carry the computed start into UpdateRange.
                    end, // Carry the computed end into UpdateRange.
                    buffers, // Pass the search workspace to UpdateRange.
                    socialContext, // Carry the computed social context into UpdateRange.
                    parameters.InfluencePolicy, // Use the configured influence policy for this operation.
                    dynamics, // Carry the computed dynamics into UpdateRange.
                    randomStreams, // Pass the indexed random streams for this run to UpdateRange.
                    neighborhoodBestGuides, // Carry the computed neighborhood best guides into UpdateRange.
                    bounds.Lower, // Pass the lower endpoint to UpdateRange.
                    bounds.Upper, // Pass the upper endpoint to UpdateRange.
                    velocityLimits, // Carry the computed velocity limits into UpdateRange.
                    parameters.BoundaryHandling, // Use the configured boundary handling for this operation.
                    attractionScratch); // Carry the computed attraction scratch into UpdateRange.
            }, // Finish supplying this expression's values before proceeding to its consumer.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    } // Return control to the caller after MovePopulation completes.

    private static double[] CreateVelocityLimits( // Construct the velocity limits consumed by the caller.
        IBoundedContinuousSearchSpace searchSpace, // Use the bounds and dimension from the supplied continuous representation.
        double? rangeFraction) // Receive the range fraction through the double? contract.
    { // Prepare the inputs and configuration assembled by CreateVelocityLimits.
        if (!rangeFraction.HasValue) // Handle the case rejected by the predicate.
        { // Resolve this case immediately instead of running the rest of the operation.
            return Array.Empty<double>(); // Return the result produced by Empty directly to the caller.
        } // Continue into the remaining work only when this early-return condition does not hold.

        double[] limits = // Keep the limits local to the operation that uses it below.
            new double[searchSpace.Dimension]; // Reserve the ordered storage for limits before its entries are used.

        double[] lower = // Compute the lower bound once for the operations that follow.
            searchSpace.LowerBounds.ToArray(); // Compute the lower bound using the operation and inputs below.

        double[] upper = // Compute the upper bound once for the operations that follow.
            searchSpace.UpperBounds.ToArray(); // Compute the upper bound using the operation and inputs below.

        for (int d = 0; // Process the indexed range using d to select the current entry.
             d < limits.Length; // Keep this pass within the range ending at limits.Length.
             d++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the d index.
            limits[d] = // Store this step's value in the selected entry of limits.
                (upper[d] - lower[d]) * // Use this value as a factor in the product.
                rangeFraction.Value; // Use this value as a factor in the product.
        } // Finish the current indexed update before advancing d.

        return limits; // Pass the resulting limits back to the caller.
    } // Finish construction before returning the requested component or value.

    private static PsoIterationState CreateIterationState( // Construct the iteration state consumed by the caller.
        PsoParameters parameters, // Use the method-specific settings supplied by the caller.
        int dimension) => // Size the constructed representation for this many coordinates.
        new( // Assemble the target-typed result using the ordered inputs below.
            parameters.SwarmSize, // Use the configured swarm size for this operation.
            dimension, // Initialize the constructed value using the number of decision coordinates.
            parameters.Topology.Descriptor.Id, // Read the id value for the enclosing constructor.
            parameters.InfluencePolicy.Descriptor.Id, // Read the id value for the enclosing constructor.
            parameters.VelocityDynamics.Id); // Read the id value for the enclosing constructor.

    private sealed class NeighborhoodGraphHolder // Keep the state and operations for NeighborhoodGraphHolder together.
    { // Keep the implementation and owned state for NeighborhoodGraphHolder within this type.
        public MetaheuristicsPlatform.Graphs.NeighborhoodGraph? // Expose the graph through this member.
            Graph { get; set; } // Expose the graph through the declared property accessors.
    } // End the scope of the members that make up NeighborhoodGraphHolder.
} // End the scope of the members that make up ParticleSwarmOptimizer.
