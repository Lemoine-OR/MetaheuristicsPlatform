using MetaheuristicsPlatform.Algorithms.Neighborhood; // Bring the MetaheuristicsPlatform.Algorithms.Neighborhood contracts into scope for this file.
using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.Constructive; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Constructive namespace.

/// <summary>
/// Reactive GRASP of Prais and Ribeiro.
/// The RCL parameter alpha is sampled from a discrete probability distribution whose
/// weights are periodically updated from the average locally improved solution quality.
/// </summary>
public sealed class ReactiveGraspOptimizer<TSolution> : // Keep the state and operations for ReactiveGraspOptimizer together.
    IMetaheuristic<TSolution, ReactiveGraspParameters> // Provide the IMetaheuristic<TSolution, ReactiveGraspParameters> contract through this implementation.
{ // Keep the implementation and owned state for ReactiveGraspOptimizer within this type.
    private readonly IGraspConstructionProcedure<TSolution> _construction; // Keep the construction as state owned by this type.
    private readonly ILocalSearchProcedure<TSolution> _localSearch; // Keep the local search as state owned by this type.

    /// <summary>Creates a Reactive GRASP composition.</summary>
    public ReactiveGraspOptimizer( // Creates a Reactive GRASP composition.
        IGraspConstructionProcedure<TSolution> construction, // Receive the construction through the IGraspConstructionProcedure<TSolution> contract.
        ILocalSearchProcedure<TSolution> localSearch) // Receive the local search through the ILocalSearchProcedure<TSolution> contract.
    { // Establish the initial state of ReactiveGraspOptimizer.
        _construction = // Set the construction for later work on this path.
            construction ?? throw new ArgumentNullException(nameof(construction)); // Compute the next construction from the following expression.
        _localSearch = // Set the local search for later work on this path.
            localSearch ?? throw new ArgumentNullException(nameof(localSearch)); // Compute the next local search from the following expression.
    } // Complete ReactiveGraspOptimizer construction after its initialization steps.

    /// <inheritdoc />
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the descriptor through this member.
    { // Supply the configuration values before the constructed object is used.
        Id = "reactive-grasp-prais-ribeiro-2000", // Set the id for later work on this path.
        Name = "Reactive GRASP - Prais-Ribeiro", // Set the constructed object's name before using it.
        Acronym = "R-GRASP", // Set the constructed object's acronym before using it.
        SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
        Families = // Group the implementation under the scientific families listed below.
            MetaheuristicFamily.Constructive | // Compute the next families from the following expression.
            MetaheuristicFamily.LocalSearch, // Include this flag alongside the other capabilities described by the mask.
        Mechanisms = // Record the operational mechanisms exposed in the descriptor.
            MetaheuristicMechanism.Constructive | // Compute the next mechanisms from the following expression.
            MetaheuristicMechanism.Neighborhood | // Include this flag alongside the other capabilities described by the mask.
            MetaheuristicMechanism.Adaptive, // Include this flag alongside the other capabilities described by the mask.
        SearchSpaces = // Declare the search-space representations supported by this catalog descriptor.
            SearchSpaceKind.Binary | // Include this representation in the descriptor's supported-space mask.
            SearchSpaceKind.Integer | // Include this representation in the descriptor's supported-space mask.
            SearchSpaceKind.Permutation | // Include this representation in the descriptor's supported-space mask.
            SearchSpaceKind.Combinatorial | // Include this representation in the descriptor's supported-space mask.
            SearchSpaceKind.Mixed | // Include this representation in the descriptor's supported-space mask.
            SearchSpaceKind.Continuous, // Include this flag alongside the other capabilities described by the mask.
        IsStochastic = true, // Indicate that the algorithm consumes a random stream.
        References = // Associate the descriptor with its existing scientific reference records.
        [ // Provide the following sequence in the order expected by its consumer.
            GraspReferences.FeoResende1995, // Include this entry in the order expected by the collection's consumer.
            GraspReferences.PraisRibeiro2000 // Include this entry in the order expected by the collection's consumer.
        ] // Complete the sequence before passing its elements to the next operation.
    }; // Complete the initialized value before exposing it to subsequent work.

    /// <inheritdoc />
    public ReactiveGraspParameters CreateDefaultParameters() => new(); // Construct the default parameters consumed by the caller.

    /// <inheritdoc />
    public OptimizationResult<TSolution> Optimize( // Run the configured search using the objective, representation, and controls provided by the caller.
        IOptimizationProblem<TSolution> problem, // Use the problem definition supplied by the caller.
        ReactiveGraspParameters parameters, // Use the method-specific settings supplied by the caller.
        ISolutionCloner<TSolution> solutionCloner, // Use the solution snapshot policy supplied by the caller.
        IStoppingCriterion stoppingCriterion, // Receive the policy that decides when to stop at a checkpoint.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        IOptimizationCallback<TSolution>? callback = null, // Use the progress observer supplied by the caller.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.
        ArgumentNullException.ThrowIfNull(stoppingCriterion); // Require the policy that controls termination at search checkpoints.

        parameters.Validate(); // Reject inconsistent search settings before using them.

        var context = new OptimizationContext<TSolution>( // Keep the context local to the operation that uses it below.
            Descriptor, // Supply Descriptor as input 1 to OptimizationContext<TSolution>.
            problem, // Pass the problem definition to OptimizationContext<TSolution>.
            solutionCloner, // Pass the solution snapshot policy to OptimizationContext<TSolution>.
            stoppingCriterion, // Pass the configured stopping policy to OptimizationContext<TSolution>.
            options, // Pass the configured execution controls to OptimizationContext<TSolution>.
            callback, // Pass the progress observer to OptimizationContext<TSolution>.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        var controller = // Keep the controller local to the operation that uses it below.
            new PraisRibeiroReactiveAlphaController( // Construct the value used for controller before invoking its consumers.
                parameters.AlphaValues, // Use the configured alpha values for this operation.
                parameters.ProbabilityUpdatePeriod, // Use the configured probability update period for this operation.
                problem.Sense); // Pass the configured optimization direction to PraisRibeiroReactiveAlphaController.

        var state = new ReactiveGraspState( // Keep the state local to the operation that uses it below.
            OuterIterationsCompleted: 0, // Supply the iteration value explicitly at this interface boundary.
            ConstructionSteps: 0, // Set the construction steps input explicitly for ReactiveGraspState.
            GreedyScoreEvaluations: 0, // Supply the objective-call accounting for this operation or result.
            AcceptedLocalMoves: 0, // Set the accepted local moves input explicitly for ReactiveGraspState.
            CurrentAlpha: double.NaN, // Set the current alpha input explicitly for ReactiveGraspState.
            DistinctAlphaValuesObserved: 0, // Set the distinct alpha values observed input explicitly for ReactiveGraspState.
            ProbabilityUpdates: 0); // Set the probability updates input explicitly for ReactiveGraspState.

        context.Start(state); // Publish the initial state before advancing the search.

        long totalConstructionSteps = 0; // Keep the total construction steps local to the operation that uses it below.
        long totalGreedyScoreEvaluations = 0; // Keep the total greedy score evaluations local to the operation that uses it below.
        long totalAcceptedLocalMoves = 0; // Keep the total accepted local moves local to the operation that uses it below.

        for (int outerIteration = 1; // Index this pass using the configured iteration limit as its boundary.
             outerIteration <= parameters.MaximumIterations; // Keep this pass within the range ending at parameters.MaximumIterations.
             outerIteration++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the outerIteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            int alphaIndex = // Record the alpha index for later lookup or update.
                controller.SelectAlphaIndex(context.Random); // Use the result of SelectAlphaIndex as the alpha index for subsequent work.

            double alpha = // Keep the alpha local to the operation that uses it below.
                controller.GetAlpha(alphaIndex); // Use the result of GetAlpha as the alpha for subsequent work.

            GraspConstructionResult<TSolution> constructionResult = // Keep the construction result local to the operation that uses it below.
                _construction.Construct( // Compute construction result from the inputs supplied in the following call.
                    problem, // Pass the problem definition to Construct.
                    context.Random, // Use the run-owned random stream instead of drawing from unrelated state.
                    alpha, // Supply alpha as input 3 to Construct.
                    parameters.MaximumConstructionSteps, // Use the configured maximum construction steps for this operation.
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            totalConstructionSteps += // Accumulate this contribution in the total construction steps.
                constructionResult.ConstructionSteps; // Use this value for the total construction steps update.
            totalGreedyScoreEvaluations += // Accumulate this contribution in the total greedy score evaluations.
                constructionResult.GreedyScoreEvaluations; // Use this value for the total greedy score evaluations update.

            state = new ReactiveGraspState( // Update the current algorithm state for the current search step.
                outerIteration - 1, // Pass the difference of these values to ReactiveGraspState.
                totalConstructionSteps, // Carry the computed total construction steps into ReactiveGraspState.
                totalGreedyScoreEvaluations, // Carry the computed total greedy score evaluations into ReactiveGraspState.
                totalAcceptedLocalMoves, // Carry the computed total accepted local moves into ReactiveGraspState.
                alpha, // Carry the computed alpha into ReactiveGraspState.
                controller.DistinctObserved, // Read the distinct observed value for ReactiveGraspState.
                controller.ProbabilityUpdates); // Read the probability updates value for ReactiveGraspState.

            TSolution solution = // Keep the solution local to the operation that uses it below.
                constructionResult.Solution; // Read the current solution into the local solution.

            double fitness = // Compute the fitness data once for the operations that follow.
                context.Evaluate( // Evaluate through the shared context so the run accounts for the objective call.
                    solution, // Supply the solution representation to the evaluation operation.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.

            StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
                context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
            } // Keep the early return scoped to a positive stop decision.

            LocalSearchProcedureResult localResult = // Keep the local result local to the operation that uses it below.
                _localSearch.Improve( // Compute local result from the inputs supplied in the following call.
                    ref solution, // Pass the solution representation to Improve.
                    fitness, // Pass the fitness data to Improve.
                    context, // Pass the context carrying run state and services to Improve.
                    solutionCloner, // Pass the solution snapshot policy to Improve.
                    cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

            fitness = localResult.Fitness; // Update the fitness data for the current search step.
            totalAcceptedLocalMoves += // Accumulate this contribution in the total accepted local moves.
                localResult.AcceptedMoves; // Use this value for the total accepted local moves update.

            if (localResult.StoppingDecision.ShouldStop) // Propagate a stop reported by local improvement to the enclosing search.
            { // Honor the current stop decision before attempting more search work.
                state = new ReactiveGraspState( // Update the current algorithm state for the current search step.
                    outerIteration - 1, // Pass the difference of these values to ReactiveGraspState.
                    totalConstructionSteps, // Carry the computed total construction steps into ReactiveGraspState.
                    totalGreedyScoreEvaluations, // Carry the computed total greedy score evaluations into ReactiveGraspState.
                    totalAcceptedLocalMoves, // Carry the computed total accepted local moves into ReactiveGraspState.
                    alpha, // Carry the computed alpha into ReactiveGraspState.
                    controller.DistinctObserved, // Read the distinct observed value for ReactiveGraspState.
                    controller.ProbabilityUpdates); // Read the probability updates value for ReactiveGraspState.

                return context.Complete( // Finalize the run using the stop decision and state supplied below.
                    localResult.StoppingDecision, // Use localResult's stopping decision as an input to Complete.
                    state); // Supply the algorithm's state snapshot for this lifecycle operation.
            } // Keep the termination handling within the positive stop branch.

            controller.Observe( // Perform the observe operation before continuing with this path.
                alphaIndex, // Use the current alpha index for Observe.
                fitness); // Pass the fitness data to Observe.

            state = new ReactiveGraspState( // Update the current algorithm state for the current search step.
                outerIteration, // Carry the computed outer iteration into ReactiveGraspState.
                totalConstructionSteps, // Carry the computed total construction steps into ReactiveGraspState.
                totalGreedyScoreEvaluations, // Carry the computed total greedy score evaluations into ReactiveGraspState.
                totalAcceptedLocalMoves, // Carry the computed total accepted local moves into ReactiveGraspState.
                alpha, // Carry the computed alpha into ReactiveGraspState.
                controller.DistinctObserved, // Read the distinct observed value for ReactiveGraspState.
                controller.ProbabilityUpdates); // Read the probability updates value for ReactiveGraspState.

            context.CompleteIteration( // Publish the algorithm state at the completed-iteration boundary.
                fitness, // Carry the fitness data across the search step boundary.
                state); // Publish the algorithm-specific state after completing this iteration.

            stop = // Update the checkpoint decision for the current search step.
                context.EvaluateStopping(state); // Check the configured stopping policy against the current run snapshot.

            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
            { // Take the requested termination path before starting another search step.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
            } // Keep the early return scoped to a positive stop decision.
        } // Finish the current indexed update before advancing outerIteration.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                "MaximumReactiveGraspIterations", // Supply the literal text used by Stop on this path.
                "The configured Reactive GRASP outer-iteration limit was reached."), // Supply the literal text used by Stop on this path.
            new ReactiveGraspState( // Construct the value consumed as input 2 to Complete.
                parameters.MaximumIterations, // Capture the configured iteration limit in the state snapshot.
                totalConstructionSteps, // Carry the computed total construction steps into ReactiveGraspState.
                totalGreedyScoreEvaluations, // Carry the computed total greedy score evaluations into ReactiveGraspState.
                totalAcceptedLocalMoves, // Carry the computed total accepted local moves into ReactiveGraspState.
                state.CurrentAlpha, // Read the current alpha value for ReactiveGraspState.
                controller.DistinctObserved, // Read the distinct observed value for ReactiveGraspState.
                controller.ProbabilityUpdates)); // Read the probability updates value for ReactiveGraspState.
    } // End the run after its result or stopping path has been resolved.
} // End the scope of the members that make up ReactiveGraspOptimizer.

/// <summary>Observable Reactive GRASP state for callbacks and custom stopping criteria.</summary>
public readonly record struct ReactiveGraspState( // Keep the supplied values together in the ReactiveGraspState record.
    int OuterIterationsCompleted, // Receive the outer iterations completed through the int contract.
    long ConstructionSteps, // Receive the construction steps through the long contract.
    long GreedyScoreEvaluations, // Receive the greedy score evaluations through the long contract.
    long AcceptedLocalMoves, // Receive the accepted local moves through the long contract.
    double CurrentAlpha, // Receive the current alpha through the double contract.
    int DistinctAlphaValuesObserved, // Receive the distinct alpha values observed through the int contract.
    int ProbabilityUpdates); // Receive the probability updates through the int contract.
