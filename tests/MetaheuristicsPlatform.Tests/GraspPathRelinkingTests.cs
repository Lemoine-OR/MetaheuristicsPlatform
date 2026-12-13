using MetaheuristicsPlatform.Algorithms.Constructive; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.Neighborhood; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Neighborhoods; // Use the shared neighborhood definition and candidate enumeration contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using MetaheuristicsPlatform.Trajectory.Moves; // Use the platform contracts for proposing, evaluating, and applying moves.
using Xunit; // Use xUnit's test discovery and assertion APIs.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class GraspPathRelinkingTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for GraspPathRelinkingTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void ForwardRelinkingSelectsBestTargetDirectedMoveAndReachesGuide() // Verify the scenario for forward relinking selects best target directed move and reaches guide.
    { // Set up the input and exercise the contract under test.
        var problem = // Keep the problem local to the operation that uses it below.
            new PositiveIntMinimizationProblem(); // Construct the value used for the problem definition before invoking its consumers.

        var procedure = // Keep the procedure local to the operation that uses it below.
            CreateForwardProcedure(); // Use the result of CreateForwardProcedure as the procedure for subsequent work.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new OptimizationContext<int>( // Construct the value used for the context carrying run state and services before invoking its consumers.
                TestDescriptor(), // Compute the context carrying run state and services using the operation and inputs below.
                problem, // Pass the problem definition to OptimizationContext<int>.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxEvaluationsStoppingCriterion(100)); // Construct the value consumed as input 4 to OptimizationContext<int>.

        context.Start(); // Publish the start of the run before its search steps proceed.

        int initiating = 5; // Keep the initiating local to the operation that uses it below.
        int guide = 1; // Keep the guide local to the operation that uses it below.
        double initiatingFitness = // Keep the initiating fitness local to the operation that uses it below.
            context.Evaluate(initiating); // Use the result of Evaluate as the initiating fitness for subsequent work.

        PathRelinkingProcedureResult<int> result = // Keep the result local to the operation that uses it below.
            procedure.Relink( // Compute result from the inputs supplied in the following call.
                in initiating, // Pass initiating by read-only reference to Relink.
                initiatingFitness, // Supply initiatingFitness as input 2 to Relink.
                in guide, // Pass guide by read-only reference to Relink.
                context, // Pass the context carrying run state and services to Relink.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                maximumPathSteps: 10, // Set the maximum path steps input explicitly for Relink.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.True(result.ReachedGuidingSolution); // Require the predicate for this scenario to hold.
        Assert.Equal(1, result.BestSolution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1.0, result.BestFitness); // Compare the observed result with the fixture's expectation.
        Assert.Equal(2, result.PathSteps); // Compare the observed result with the fixture's expectation.
        Assert.True(result.CandidateEvaluations >= 2); // Require the predicate for this scenario to hold.
        Assert.False(result.StoppingDecision.ShouldStop); // Require the predicate for this rejection case to be false.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ForwardRelinkingRejectsMoveThatDoesNotDecreaseGuideDistance() // Verify the scenario for forward relinking rejects move that does not decrease guide distance.
    { // Set up the input and exercise the contract under test.
        var problem = // Keep the problem local to the operation that uses it below.
            new PositiveIntMinimizationProblem(); // Construct the value used for the problem definition before invoking its consumers.

        var procedure = // Keep the procedure local to the operation that uses it below.
            new GreedyForwardPathRelinkingProcedure< // Construct the value used for procedure before invoking its consumers.
                int, // Bind GreedyForwardPathRelinkingProcedure's generic slot 1 to int.
                int, // Bind GreedyForwardPathRelinkingProcedure's generic slot 2 to int.
                int, // Bind GreedyForwardPathRelinkingProcedure's generic slot 3 to int.
                OneMoveEnumerator>( // Bind GreedyForwardPathRelinkingProcedure's generic slot 4 to OneMoveEnumerator.
                new InvalidAwayNeighborhood(), // Construct the value consumed as argument 1.
                new IntDistance(), // Construct the value consumed as argument 2.
                new IntMoveOperator(), // Construct the value consumed as argument 3.
                new IntDeltaEvaluator()); // Construct the value consumed as argument 4.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new OptimizationContext<int>( // Construct the value used for the context carrying run state and services before invoking its consumers.
                TestDescriptor(), // Compute the context carrying run state and services using the operation and inputs below.
                problem, // Pass the problem definition to OptimizationContext<int>.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxEvaluationsStoppingCriterion(100)); // Construct the value consumed as input 4 to OptimizationContext<int>.

        context.Start(); // Publish the start of the run before its search steps proceed.

        int initiating = 3; // Keep the initiating local to the operation that uses it below.
        int guide = 1; // Keep the guide local to the operation that uses it below.
        double initiatingFitness = // Keep the initiating fitness local to the operation that uses it below.
            context.Evaluate(initiating); // Use the result of Evaluate as the initiating fitness for subsequent work.

        Assert.Throws<InvalidOperationException>(() => // Check how the operation rejects this invalid input or state.
            procedure.Relink( // Supply the final input to Relink before using its outcome.
                in initiating, // Pass initiating by read-only reference to Relink.
                initiatingFitness, // Supply initiatingFitness as input 2 to Relink.
                in guide, // Pass guide by read-only reference to Relink.
                context, // Pass the context carrying run state and services to Relink.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                maximumPathSteps: 10, // Set the maximum path steps input explicitly for Relink.
                TestContext.Current.CancellationToken)); // Pass the caller's cancellation signal to Relink.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ElitePoolRejectsNonDiverseCandidate() // Verify the scenario for elite pool rejects non diverse candidate.
    { // Set up the input and exercise the contract under test.
        var problem = // Keep the problem local to the operation that uses it below.
            new PositiveIntMinimizationProblem(); // Construct the value used for the problem definition before invoking its consumers.

        var pool = // Keep the pool local to the operation that uses it below.
            new EliteSolutionPool<int>( // Construct the value used for pool before invoking its consumers.
                capacity: 3, // Set the capacity input explicitly for EliteSolutionPool<int>.
                minimumDistance: 3, // Set the minimum distance input explicitly for EliteSolutionPool<int>.
                new IntDistance(), // Construct the value consumed as input 3 to EliteSolutionPool<int>.
                problem, // Pass the problem definition to EliteSolutionPool<int>.
                new ImmutableSolutionCloner<int>()); // Construct the value consumed as input 5 to EliteSolutionPool<int>.

        int first = 10; // Keep the first local to the operation that uses it below.
        int tooClose = 12; // Keep the too close local to the operation that uses it below.

        Assert.True(pool.TryAdd(in first, 10.0, out _)); // Require the predicate for this scenario to hold.
        Assert.False(pool.TryAdd(in tooClose, 12.0, out _)); // Require the predicate for this rejection case to be false.
        Assert.Equal(1, pool.Count); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ElitePoolReplacesWorstWhenBetterDiverseCandidateArrives() // Verify the scenario for elite pool replaces worst when better diverse candidate arrives.
    { // Set up the input and exercise the contract under test.
        var problem = // Keep the problem local to the operation that uses it below.
            new PositiveIntMinimizationProblem(); // Construct the value used for the problem definition before invoking its consumers.

        var pool = // Keep the pool local to the operation that uses it below.
            new EliteSolutionPool<int>( // Construct the value used for pool before invoking its consumers.
                capacity: 2, // Set the capacity input explicitly for EliteSolutionPool<int>.
                minimumDistance: 1, // Set the minimum distance input explicitly for EliteSolutionPool<int>.
                new IntDistance(), // Construct the value consumed as input 3 to EliteSolutionPool<int>.
                problem, // Pass the problem definition to EliteSolutionPool<int>.
                new ImmutableSolutionCloner<int>()); // Construct the value consumed as input 5 to EliteSolutionPool<int>.

        int ten = 10; // Keep the ten local to the operation that uses it below.
        int eight = 8; // Keep the eight local to the operation that uses it below.
        int seven = 7; // Keep the seven local to the operation that uses it below.

        Assert.True(pool.TryAdd(in ten, 10.0, out _)); // Require the predicate for this scenario to hold.
        Assert.True(pool.TryAdd(in eight, 8.0, out _)); // Require the predicate for this scenario to hold.

        Assert.True( // Require the predicate below to hold for the resulting state.
            pool.TryAdd( // Use the value computed by TryAdd as an input to True.
                in seven, // Pass seven by read-only reference to TryAdd.
                7.0, // Use this fixed numeric input at argument 2 of TryAdd.
                out bool replaced)); // Receive the replaced produced by TryAdd in this scope.

        Assert.True(replaced); // Require the predicate for this scenario to hold.
        Assert.Equal(2, pool.Count); // Compare the observed result with the fixture's expectation.

        Assert.True( // Require the predicate below to hold for the resulting state.
            pool.TrySelectGuide( // Use the value computed by TrySelectGuide as an input to True.
                in seven, // Pass seven by read-only reference to TrySelectGuide.
                new FixedRandomSource(), // Construct the value consumed as input 2 to TrySelectGuide.
                out int guide)); // Receive the guide produced by TrySelectGuide in this scope.

        Assert.Equal(8, guide); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ParametersRejectInvalidEliteAndPathLimits() // Verify the scenario for parameters reject invalid elite and path limits.
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GraspPathRelinkingParameters // Check the preconditions enforced by Validate before continuing.
            { // Supply the configuration values before the constructed object is used.
                ElitePoolSize = 0 // Set the constructed object's elite pool size before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GraspPathRelinkingParameters // Check the preconditions enforced by Validate before continuing.
            { // Supply the configuration values before the constructed object is used.
                MinimumEliteDistance = 0 // Set the constructed object's minimum elite distance before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GraspPathRelinkingParameters // Check the preconditions enforced by Validate before continuing.
            { // Supply the configuration values before the constructed object is used.
                MaximumPathSteps = 0 // Set the constructed object's maximum path steps before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OptimizerUsesCommonOuterIterationStoppingLifecycle() // Verify the scenario for optimizer uses common outer iteration stopping lifecycle.
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new GraspPathRelinkingOptimizer<int>( // Construct the value used for optimizer before invoking its consumers.
                new SequenceConstructionProcedure(5, 3, 4), // Construct the value consumed as input 1 to GraspPathRelinkingOptimizer<int>.
                new NoOpLocalSearchProcedure(), // Construct the value consumed as input 2 to GraspPathRelinkingOptimizer<int>.
                CreateForwardProcedure(), // Use the value computed by CreateForwardProcedure as an input to GraspPathRelinkingOptimizer<int>.
                new IntDistance()); // Construct the value consumed as input 4 to GraspPathRelinkingOptimizer<int>.

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new PositiveIntMinimizationProblem(), // Construct the value consumed as input 1 to Optimize.
                new GraspPathRelinkingParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    MaximumIterations = 20, // Bound the number of search updates this fixture can run.
                    Alpha = 0.2, // Set the constructed object's alpha before using it.
                    ElitePoolSize = 3, // Set the constructed object's elite pool size before using it.
                    MinimumEliteDistance = 1, // Set the constructed object's minimum elite distance before using it.
                    MaximumPathSteps = 10 // Set the constructed object's maximum path steps before using it.
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxIterationsStoppingCriterion(2), // Construct the value consumed as input 4 to Optimize.
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal("MaxIterations", result.StopDecision.Criterion); // Compare the observed result with the fixture's expectation.
        Assert.Equal("grasp-path-relinking", result.Algorithm.Id); // Compare the observed result with the fixture's expectation.
        Assert.Equal(3, result.BestSolution); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void StableIdAndRuntimeCatalogExposeGraspPathRelinking() // Verify the scenario for stable id and runtime catalog expose grasp path relinking.
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "grasp-path-relinking", // Supply the expected value from the fixture's contract.
            MetaheuristicAlgorithmIds.GraspPathRelinking); // Read the observed result to compare against the expectation.

        MetaheuristicCatalogEntry entry = // Keep the entry local to the operation that uses it below.
            MetaheuristicCatalog.GetRequired( // Compute entry from the inputs supplied in the following call.
                MetaheuristicAlgorithmIds.GraspPathRelinking); // Use MetaheuristicAlgorithmIds's grasp path relinking as an input to GetRequired.

        Assert.Equal("constructive-methods", entry.Category); // Compare the observed result with the fixture's expectation.
        Assert.True(entry.RequiresComposition); // Require the predicate for this scenario to hold.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DescriptorCarriesAiexEtAlPathRelinkingReference() // Verify the scenario for descriptor carries aiex et al path relinking reference.
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new GraspPathRelinkingOptimizer<int>( // Construct the value used for optimizer before invoking its consumers.
                new SequenceConstructionProcedure(5), // Construct the value consumed as input 1 to GraspPathRelinkingOptimizer<int>.
                new NoOpLocalSearchProcedure(), // Construct the value consumed as input 2 to GraspPathRelinkingOptimizer<int>.
                CreateForwardProcedure(), // Use the value computed by CreateForwardProcedure as an input to GraspPathRelinkingOptimizer<int>.
                new IntDistance()); // Construct the value consumed as input 4 to GraspPathRelinkingOptimizer<int>.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference => // Match scientific reference evidence using the predicate that follows.
                reference.Doi == "10.1287/ijoc.1030.0059"); // Apply Contains at this point before continuing.

        Assert.True( // Require the predicate below to hold for the resulting state.
            optimizer.Descriptor.Families.HasFlag( // Use the value computed by HasFlag as an input to True.
                MetaheuristicFamily.Hybrid)); // Use MetaheuristicFamily's hybrid as an input to HasFlag.

        Assert.True( // Require the predicate below to hold for the resulting state.
            optimizer.Descriptor.Mechanisms.HasFlag( // Use the value computed by HasFlag as an input to True.
                MetaheuristicMechanism.MemoryBased)); // Use MetaheuristicMechanism's memory based as an input to HasFlag.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AdvancedBackwardRelinkingUsesKnownEliteFitnessAndReachesOppositeEndpoint() // Verify the scenario for advanced backward relinking uses known elite fitness and reaches opposite endpoint.
    { // Set up the input and exercise the contract under test.
        var problem = new PositiveIntMinimizationProblem(); // Keep the problem local to the operation that uses it below.
        var procedure = CreateAdvancedProcedure(); // Keep the procedure local to the operation that uses it below.
        var context = new OptimizationContext<int>( // Keep the context local to the operation that uses it below.
            TestDescriptor(), // Compute the context carrying run state and services using the operation and inputs below.
            problem, // Pass the problem definition to OptimizationContext<int>.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100)); // Construct the value consumed as input 4 to OptimizationContext<int>.

        context.Start(); // Publish the start of the run before its search steps proceed.

        int initiating = 5; // Keep the initiating local to the operation that uses it below.
        int guide = 1; // Keep the guide local to the operation that uses it below.
        double initiatingFitness = context.Evaluate(initiating); // Keep the initiating fitness local to the operation that uses it below.

        PathRelinkingProcedureResult<int> result = // Keep the result local to the operation that uses it below.
            procedure.RelinkAdvanced( // Compute result from the inputs supplied in the following call.
                in initiating, // Pass initiating by read-only reference to RelinkAdvanced.
                initiatingFitness, // Supply initiatingFitness as input 2 to RelinkAdvanced.
                in guide, // Pass guide by read-only reference to RelinkAdvanced.
                guidingFitness: 1.0, // Set the guiding fitness input explicitly for RelinkAdvanced.
                new PathRelinkingExecutionOptions( // Construct the value consumed as input 5 to RelinkAdvanced.
                    PathRelinkingDirectionStrategy.Backward, // Read the backward value for PathRelinkingExecutionOptions.
                    PathRelinkingMoveSelectionStrategy.Greedy, // Read the greedy value for PathRelinkingExecutionOptions.
                    1.0, // Supply this fixed value at argument 3 of PathRelinkingExecutionOptions.
                    0.2), // Supply this fixed value at argument 4 of PathRelinkingExecutionOptions.
                context, // Pass the context carrying run state and services to RelinkAdvanced.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                maximumPathSteps: 20, // Set the maximum path steps input explicitly for RelinkAdvanced.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.True(result.ReachedGuidingSolution); // Require the predicate for this scenario to hold.
        Assert.Equal(1, result.BestSolution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1.0, result.BestFitness); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AdvancedBackAndForwardTraversesBothDirections() // Verify the scenario for advanced back and forward traverses both directions.
    { // Set up the input and exercise the contract under test.
        var problem = new PositiveIntMinimizationProblem(); // Keep the problem local to the operation that uses it below.
        var procedure = CreateAdvancedProcedure(); // Keep the procedure local to the operation that uses it below.
        var context = new OptimizationContext<int>( // Keep the context local to the operation that uses it below.
            TestDescriptor(), // Compute the context carrying run state and services using the operation and inputs below.
            problem, // Pass the problem definition to OptimizationContext<int>.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100)); // Construct the value consumed as input 4 to OptimizationContext<int>.

        context.Start(); // Publish the start of the run before its search steps proceed.

        int initiating = 5; // Keep the initiating local to the operation that uses it below.
        int guide = 1; // Keep the guide local to the operation that uses it below.
        double initiatingFitness = context.Evaluate(initiating); // Keep the initiating fitness local to the operation that uses it below.

        PathRelinkingProcedureResult<int> result = // Keep the result local to the operation that uses it below.
            procedure.RelinkAdvanced( // Compute result from the inputs supplied in the following call.
                in initiating, // Pass initiating by read-only reference to RelinkAdvanced.
                initiatingFitness, // Supply initiatingFitness as input 2 to RelinkAdvanced.
                in guide, // Pass guide by read-only reference to RelinkAdvanced.
                1.0, // Use this fixed numeric input at argument 4 of RelinkAdvanced.
                new PathRelinkingExecutionOptions( // Construct the value consumed as input 5 to RelinkAdvanced.
                    PathRelinkingDirectionStrategy.BackAndForward, // Read the back and forward value for PathRelinkingExecutionOptions.
                    PathRelinkingMoveSelectionStrategy.Greedy, // Read the greedy value for PathRelinkingExecutionOptions.
                    1.0, // Supply this fixed value at argument 3 of PathRelinkingExecutionOptions.
                    0.2), // Supply this fixed value at argument 4 of PathRelinkingExecutionOptions.
                context, // Pass the context carrying run state and services to RelinkAdvanced.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                20, // Use this fixed numeric input at argument 8 of RelinkAdvanced.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.True(result.ReachedGuidingSolution); // Require the predicate for this scenario to hold.
        Assert.True(result.PathSteps > 2); // Require the predicate for this scenario to hold.
        Assert.Equal(1, result.BestSolution); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AdvancedMixedRelinkingAlternatesEndpointsUntilTheyMeet() // Verify the scenario for advanced mixed relinking alternates endpoints until they meet.
    { // Set up the input and exercise the contract under test.
        var problem = new PositiveIntMinimizationProblem(); // Keep the problem local to the operation that uses it below.
        var procedure = CreateAdvancedProcedure(); // Keep the procedure local to the operation that uses it below.
        var context = new OptimizationContext<int>( // Keep the context local to the operation that uses it below.
            TestDescriptor(), // Compute the context carrying run state and services using the operation and inputs below.
            problem, // Pass the problem definition to OptimizationContext<int>.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100)); // Construct the value consumed as input 4 to OptimizationContext<int>.

        context.Start(); // Publish the start of the run before its search steps proceed.

        int initiating = 5; // Keep the initiating local to the operation that uses it below.
        int guide = 1; // Keep the guide local to the operation that uses it below.
        double initiatingFitness = context.Evaluate(initiating); // Keep the initiating fitness local to the operation that uses it below.

        PathRelinkingProcedureResult<int> result = // Keep the result local to the operation that uses it below.
            procedure.RelinkAdvanced( // Compute result from the inputs supplied in the following call.
                in initiating, // Pass initiating by read-only reference to RelinkAdvanced.
                initiatingFitness, // Supply initiatingFitness as input 2 to RelinkAdvanced.
                in guide, // Pass guide by read-only reference to RelinkAdvanced.
                1.0, // Use this fixed numeric input at argument 4 of RelinkAdvanced.
                new PathRelinkingExecutionOptions( // Construct the value consumed as input 5 to RelinkAdvanced.
                    PathRelinkingDirectionStrategy.Mixed, // Read the mixed value for PathRelinkingExecutionOptions.
                    PathRelinkingMoveSelectionStrategy.Greedy, // Read the greedy value for PathRelinkingExecutionOptions.
                    1.0, // Supply this fixed value at argument 3 of PathRelinkingExecutionOptions.
                    0.2), // Supply this fixed value at argument 4 of PathRelinkingExecutionOptions.
                context, // Pass the context carrying run state and services to RelinkAdvanced.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                20, // Use this fixed numeric input at argument 8 of RelinkAdvanced.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.True(result.ReachedGuidingSolution); // Require the predicate for this scenario to hold.
        Assert.True(result.PathSteps >= 2); // Require the predicate for this scenario to hold.
        Assert.Equal(1, result.BestSolution); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void TruncatedPathRelinkingStopsAfterRequestedDistanceFraction() // Verify the scenario for truncated path relinking stops after requested distance fraction.
    { // Set up the input and exercise the contract under test.
        var problem = new PositiveIntMinimizationProblem(); // Keep the problem local to the operation that uses it below.
        var procedure = CreateAdvancedProcedure(); // Keep the procedure local to the operation that uses it below.
        var context = new OptimizationContext<int>( // Keep the context local to the operation that uses it below.
            TestDescriptor(), // Compute the context carrying run state and services using the operation and inputs below.
            problem, // Pass the problem definition to OptimizationContext<int>.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100)); // Construct the value consumed as input 4 to OptimizationContext<int>.

        context.Start(); // Publish the start of the run before its search steps proceed.

        int initiating = 5; // Keep the initiating local to the operation that uses it below.
        int guide = 1; // Keep the guide local to the operation that uses it below.
        double initiatingFitness = context.Evaluate(initiating); // Keep the initiating fitness local to the operation that uses it below.

        PathRelinkingProcedureResult<int> result = // Keep the result local to the operation that uses it below.
            procedure.RelinkAdvanced( // Compute result from the inputs supplied in the following call.
                in initiating, // Pass initiating by read-only reference to RelinkAdvanced.
                initiatingFitness, // Supply initiatingFitness as input 2 to RelinkAdvanced.
                in guide, // Pass guide by read-only reference to RelinkAdvanced.
                1.0, // Use this fixed numeric input at argument 4 of RelinkAdvanced.
                new PathRelinkingExecutionOptions( // Construct the value consumed as input 5 to RelinkAdvanced.
                    PathRelinkingDirectionStrategy.Forward, // Read the forward value for PathRelinkingExecutionOptions.
                    PathRelinkingMoveSelectionStrategy.Greedy, // Read the greedy value for PathRelinkingExecutionOptions.
                    0.5, // Supply this fixed value at argument 3 of PathRelinkingExecutionOptions.
                    0.2), // Supply this fixed value at argument 4 of PathRelinkingExecutionOptions.
                context, // Pass the context carrying run state and services to RelinkAdvanced.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                20, // Use this fixed numeric input at argument 8 of RelinkAdvanced.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.False(result.ReachedGuidingSolution); // Require the predicate for this rejection case to be false.
        Assert.Equal(1, result.PathSteps); // Compare the observed result with the fixture's expectation.
        Assert.Equal("PathRelinkingTruncatedFractionCompleted", result.StoppingDecision.Criterion); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void GreedyRandomizedAdaptivePathRelinkingUsesRclSampling() // Verify the scenario for greedy randomized adaptive path relinking uses rcl sampling.
    { // Set up the input and exercise the contract under test.
        var problem = new PositiveIntMinimizationProblem(); // Keep the problem local to the operation that uses it below.
        var procedure = CreateAdvancedProcedure(); // Keep the procedure local to the operation that uses it below.
        var context = new OptimizationContext<int>( // Keep the context local to the operation that uses it below.
            TestDescriptor(), // Compute the context carrying run state and services using the operation and inputs below.
            problem, // Pass the problem definition to OptimizationContext<int>.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
            new OptimizationOptions { Seed = 1UL }); // Construct the value consumed as input 5 to OptimizationContext<int>.

        context.Start(); // Publish the start of the run before its search steps proceed.

        int initiating = 5; // Keep the initiating local to the operation that uses it below.
        int guide = 1; // Keep the guide local to the operation that uses it below.
        double initiatingFitness = context.Evaluate(initiating); // Keep the initiating fitness local to the operation that uses it below.

        PathRelinkingProcedureResult<int> result = // Keep the result local to the operation that uses it below.
            procedure.RelinkAdvanced( // Compute result from the inputs supplied in the following call.
                in initiating, // Pass initiating by read-only reference to RelinkAdvanced.
                initiatingFitness, // Supply initiatingFitness as input 2 to RelinkAdvanced.
                in guide, // Pass guide by read-only reference to RelinkAdvanced.
                1.0, // Use this fixed numeric input at argument 4 of RelinkAdvanced.
                new PathRelinkingExecutionOptions( // Construct the value consumed as input 5 to RelinkAdvanced.
                    PathRelinkingDirectionStrategy.Forward, // Read the forward value for PathRelinkingExecutionOptions.
                    PathRelinkingMoveSelectionStrategy.GreedyRandomizedAdaptive, // Read the greedy randomized adaptive value for PathRelinkingExecutionOptions.
                    1.0, // Supply this fixed value at argument 3 of PathRelinkingExecutionOptions.
                    1.0), // Supply this fixed value at argument 4 of PathRelinkingExecutionOptions.
                context, // Pass the context carrying run state and services to RelinkAdvanced.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                20, // Use this fixed numeric input at argument 8 of RelinkAdvanced.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.True(result.ReachedGuidingSolution); // Require the predicate for this scenario to hold.
        Assert.True(result.CandidateEvaluations >= result.PathSteps); // Require the predicate for this scenario to hold.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ElitePoolCanReturnStoredGuideFitnessWithoutReevaluation() // Verify the scenario for elite pool can return stored guide fitness without reevaluation.
    { // Set up the input and exercise the contract under test.
        var pool = new EliteSolutionPool<int>( // Keep the pool local to the operation that uses it below.
            3, // Supply this fixed value at argument 1 of EliteSolutionPool<int>.
            1, // Supply this fixed value at argument 2 of EliteSolutionPool<int>.
            new IntDistance(), // Construct the value consumed as input 3 to EliteSolutionPool<int>.
            new PositiveIntMinimizationProblem(), // Construct the value consumed as input 4 to EliteSolutionPool<int>.
            new ImmutableSolutionCloner<int>()); // Construct the value consumed as input 5 to EliteSolutionPool<int>.

        int elite = 7; // Keep the elite local to the operation that uses it below.
        int initiating = 10; // Keep the initiating local to the operation that uses it below.
        Assert.True(pool.TryAdd(in elite, 7.0, out _)); // Require the predicate for this scenario to hold.

        Assert.True( // Require the predicate below to hold for the resulting state.
            pool.TrySelectGuide( // Use the value computed by TrySelectGuide as an input to True.
                in initiating, // Pass initiating by read-only reference to TrySelectGuide.
                new FixedRandomSource(), // Construct the value consumed as input 2 to TrySelectGuide.
                out int guide, // Receive the guide produced by TrySelectGuide in this scope.
                out double guideFitness)); // Receive the guide fitness produced by TrySelectGuide in this scope.

        Assert.Equal(7, guide); // Compare the observed result with the fixture's expectation.
        Assert.Equal(7.0, guideFitness); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AdvancedParametersRejectInvalidPathFractionAndRclAlpha() // Verify the scenario for advanced parameters reject invalid path fraction and rcl alpha.
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GraspPathRelinkingParameters { PathFraction = 0.0 }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GraspPathRelinkingParameters { PathFraction = 1.01 }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GraspPathRelinkingParameters { PathRelinkingAlpha = -0.01 }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GraspPathRelinkingParameters { PathRelinkingAlpha = 1.01 }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void EvolutionaryAdmissionReplacesClosestDominatedElite() // Verify the scenario for evolutionary admission replaces closest dominated elite.
    { // Set up the input and exercise the contract under test.
        var pool = new EliteSolutionPool<int>( // Keep the pool local to the operation that uses it below.
            3, // Supply this fixed value at argument 1 of EliteSolutionPool<int>.
            1, // Supply this fixed value at argument 2 of EliteSolutionPool<int>.
            new IntDistance(), // Construct the value consumed as input 3 to EliteSolutionPool<int>.
            new PositiveIntMinimizationProblem(), // Construct the value consumed as input 4 to EliteSolutionPool<int>.
            new ImmutableSolutionCloner<int>()); // Construct the value consumed as input 5 to EliteSolutionPool<int>.

        int ten = 10; // Keep the ten local to the operation that uses it below.
        int twenty = 20; // Keep the twenty local to the operation that uses it below.
        int thirty = 30; // Keep the thirty local to the operation that uses it below.
        int fifteen = 15; // Keep the fifteen local to the operation that uses it below.

        Assert.True(pool.TryAdd(in ten, 10.0, out _)); // Require the predicate for this scenario to hold.
        Assert.True(pool.TryAdd(in twenty, 20.0, out _)); // Require the predicate for this scenario to hold.
        Assert.True(pool.TryAdd(in thirty, 30.0, out _)); // Require the predicate for this scenario to hold.

        Assert.True( // Require the predicate below to hold for the resulting state.
            pool.TryAddEvolutionary( // Use the value computed by TryAddEvolutionary as an input to True.
                in fifteen, // Pass fifteen by read-only reference to TryAddEvolutionary.
                15.0, // Use this fixed numeric input at argument 2 of TryAddEvolutionary.
                out bool replaced)); // Receive the replaced produced by TryAddEvolutionary in this scope.

        Assert.True(replaced); // Require the predicate for this scenario to hold.

        var values = new List<int>(); // Keep the values local to the operation that uses it below.

        for (int i = 0; i < pool.Count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            pool.GetAt(i, out int solution, out _); // Perform the get at operation before continuing with this path.
            values.Add(solution); // Retain the supplied entry in the destination collection.
        } // Finish the current indexed update before advancing i.

        Assert.Contains(10, values); // Require the expected evidence within the returned sequence or text.
        Assert.Contains(15, values); // Require the expected evidence within the returned sequence or text.
        Assert.Contains(30, values); // Require the expected evidence within the returned sequence or text.
        Assert.DoesNotContain(20, values); // Check that the excluded evidence is absent from the returned sequence or text.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void EvolutionaryAllPairsFindsInteriorImprovement() // Verify the scenario for evolutionary all pairs finds interior improvement.
    { // Set up the input and exercise the contract under test.
        var problem = // Keep the problem local to the operation that uses it below.
            new CenteredIntMinimizationProblem(center: 5); // Construct the value used for the problem definition before invoking its consumers.

        var cloner = // Keep the cloner local to the operation that uses it below.
            new ImmutableSolutionCloner<int>(); // Construct the value used for the solution snapshot policy before invoking its consumers.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new OptimizationContext<int>( // Construct the value used for the context carrying run state and services before invoking its consumers.
                TestDescriptor(), // Compute the context carrying run state and services using the operation and inputs below.
                problem, // Pass the problem definition to OptimizationContext<int>.
                cloner, // Pass the solution snapshot policy to OptimizationContext<int>.
                new MaxEvaluationsStoppingCriterion(1000), // Construct the value consumed as input 4 to OptimizationContext<int>.
                new OptimizationOptions { Seed = 1UL }); // Construct the value consumed as input 5 to OptimizationContext<int>.

        context.Start(); // Publish the start of the run before its search steps proceed.

        var pool = // Keep the pool local to the operation that uses it below.
            new EliteSolutionPool<int>( // Construct the value used for pool before invoking its consumers.
                3, // Supply this fixed value at argument 1 of EliteSolutionPool<int>.
                1, // Supply this fixed value at argument 2 of EliteSolutionPool<int>.
                new IntDistance(), // Construct the value consumed as input 3 to EliteSolutionPool<int>.
                problem, // Pass the problem definition to EliteSolutionPool<int>.
                cloner); // Pass the solution snapshot policy to EliteSolutionPool<int>.

        int one = 1; // Keep the one local to the operation that uses it below.
        int nine = 9; // Keep the nine local to the operation that uses it below.
        int eleven = 11; // Keep the eleven local to the operation that uses it below.

        Assert.True( // Require the predicate below to hold for the resulting state.
            pool.TryAdd( // Use the value computed by TryAdd as an input to True.
                in one, // Pass one by read-only reference to TryAdd.
                context.Evaluate(one), // Use the value computed by Evaluate as an input to TryAdd.
                out _)); // Supply _ as input 3 to TryAdd.
        Assert.True( // Require the predicate below to hold for the resulting state.
            pool.TryAdd( // Use the value computed by TryAdd as an input to True.
                in nine, // Pass nine by read-only reference to TryAdd.
                context.Evaluate(nine), // Use the value computed by Evaluate as an input to TryAdd.
                out _)); // Supply _ as input 3 to TryAdd.
        Assert.True( // Require the predicate below to hold for the resulting state.
            pool.TryAdd( // Use the value computed by TryAdd as an input to True.
                in eleven, // Pass eleven by read-only reference to TryAdd.
                context.Evaluate(eleven), // Use the value computed by Evaluate as an input to TryAdd.
                out _)); // Supply _ as input 3 to TryAdd.

        var pairwise = // Keep the pairwise local to the operation that uses it below.
            new AdvancedPathRelinkingProcedure< // Construct the value used for pairwise before invoking its consumers.
                int, // Bind AdvancedPathRelinkingProcedure's generic slot 1 to int.
                int, // Bind AdvancedPathRelinkingProcedure's generic slot 2 to int.
                int, // Bind AdvancedPathRelinkingProcedure's generic slot 3 to int.
                TowardGuideMoveEnumerator>( // Bind AdvancedPathRelinkingProcedure's generic slot 4 to TowardGuideMoveEnumerator.
                    new IntTowardGuideNeighborhood(), // Construct the value consumed as argument 1.
                    new IntDistance(), // Construct the value consumed as argument 2.
                    new IntMoveOperator()); // Construct the value consumed as argument 3.

        var evolutionary = // Keep the evolutionary local to the operation that uses it below.
            new EvolutionaryPathRelinkingProcedure<int>( // Construct the value used for evolutionary before invoking its consumers.
                pairwise, // Supply pairwise as input 1 to EvolutionaryPathRelinkingProcedure<int>.
                new NoOpLocalSearchProcedure()); // Construct the value consumed as input 2 to EvolutionaryPathRelinkingProcedure<int>.

        EvolutionaryPathRelinkingResult<int> result = // Keep the result local to the operation that uses it below.
            evolutionary.Evolve( // Compute result from the inputs supplied in the following call.
                pool, // Supply pool as input 1 to Evolve.
                new PathRelinkingExecutionOptions( // Construct the value consumed as input 2 to Evolve.
                    PathRelinkingDirectionStrategy.Forward, // Read the forward value for PathRelinkingExecutionOptions.
                    PathRelinkingMoveSelectionStrategy.Greedy, // Read the greedy value for PathRelinkingExecutionOptions.
                    1.0, // Supply this fixed value at argument 3 of PathRelinkingExecutionOptions.
                    0.2), // Supply this fixed value at argument 4 of PathRelinkingExecutionOptions.
                context, // Pass the context carrying run state and services to Evolve.
                cloner, // Pass the solution snapshot policy to Evolve.
                maximumGenerations: 5, // Set the maximum generations input explicitly for Evolve.
                maximumPathSteps: 20, // Set the maximum path steps input explicitly for Evolve.
                improveOffspring: false, // Set the improve offspring input explicitly for Evolve.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(5, result.BestSolution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0.0, result.BestFitness); // Compare the observed result with the fixture's expectation.
        Assert.True(result.GenerationsCompleted >= 1); // Require the predicate for this scenario to hold.
        Assert.True(result.PairRelinkings >= 3); // Require the predicate for this scenario to hold.
        Assert.False(result.StoppingDecision.ShouldStop); // Require the predicate for this rejection case to be false.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OptimizerRunsEvolutionaryPathRelinkingPostOptimization() // Verify the scenario for optimizer runs evolutionary path relinking post optimization.
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new GraspPathRelinkingOptimizer<int>( // Construct the value used for optimizer before invoking its consumers.
                new SequenceConstructionProcedure(1, 9, 11), // Construct the value consumed as input 1 to GraspPathRelinkingOptimizer<int>.
                new NoOpLocalSearchProcedure(), // Construct the value consumed as input 2 to GraspPathRelinkingOptimizer<int>.
                new AdvancedPathRelinkingProcedure< // Construct the value consumed as input 3 to GraspPathRelinkingOptimizer<int>.
                    int, // Bind AdvancedPathRelinkingProcedure's generic slot 1 to int.
                    int, // Bind AdvancedPathRelinkingProcedure's generic slot 2 to int.
                    int, // Bind AdvancedPathRelinkingProcedure's generic slot 3 to int.
                    TowardGuideMoveEnumerator>( // Bind AdvancedPathRelinkingProcedure's generic slot 4 to TowardGuideMoveEnumerator.
                        new IntTowardGuideNeighborhood(), // Construct the value consumed as argument 1.
                        new IntDistance(), // Construct the value consumed as argument 2.
                        new IntMoveOperator()), // Construct the value consumed as argument 3.
                new IntDistance()); // Construct the value consumed as input 4 to GraspPathRelinkingOptimizer<int>.

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new CenteredIntMinimizationProblem(center: 5), // Construct the value consumed as input 1 to Optimize.
                new GraspPathRelinkingParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    MaximumIterations = 3, // Bound the number of search updates this fixture can run.
                    ElitePoolSize = 3, // Set the constructed object's elite pool size before using it.
                    MinimumEliteDistance = 1, // Set the constructed object's minimum elite distance before using it.
                    MaximumPathSteps = 1, // Set the constructed object's maximum path steps before using it.
                    PathDirection = PathRelinkingDirectionStrategy.Forward, // Set the constructed object's path direction before using it.
                    PathMoveSelection = PathRelinkingMoveSelectionStrategy.Greedy, // Set the constructed object's path move selection before using it.
                    PathFraction = 0.1, // Set the constructed object's path fraction before using it.
                    EvolutionaryPathRelinkingEnabled = true, // Set the constructed object's evolutionary path relinking enabled before using it.
                    MaximumEvolutionaryGenerations = 5, // Set the constructed object's maximum evolutionary generations before using it.
                    MaximumEvolutionaryPathSteps = 20, // Set the constructed object's maximum evolutionary path steps before using it.
                    ImproveEvolutionaryOffspring = false, // Set the constructed object's improve evolutionary offspring before using it.
                    EvolutionaryPathDirection = PathRelinkingDirectionStrategy.Forward, // Set the constructed object's evolutionary path direction before using it.
                    EvolutionaryPathMoveSelection = PathRelinkingMoveSelectionStrategy.Greedy, // Set the constructed object's evolutionary path move selection before using it.
                    EvolutionaryPathFraction = 1.0 // Set the constructed object's evolutionary path fraction before using it.
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxEvaluationsStoppingCriterion(1000), // Construct the value consumed as input 4 to Optimize.
                new OptimizationOptions { Seed = 1UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "MaximumGraspPathRelinkingIterations", // Supply the expected value from the fixture's contract.
            result.StopDecision.Criterion); // Read the observed result to compare against the expectation.
        Assert.Equal(5, result.BestSolution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0.0, result.BestFitness); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void EvolutionaryParametersRejectInvalidGenerationAndPathLimits() // Verify the scenario for evolutionary parameters reject invalid generation and path limits.
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GraspPathRelinkingParameters // Check the preconditions enforced by Validate before continuing.
            { // Supply the configuration values before the constructed object is used.
                MaximumEvolutionaryGenerations = 0 // Set the constructed object's maximum evolutionary generations before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GraspPathRelinkingParameters // Check the preconditions enforced by Validate before continuing.
            { // Supply the configuration values before the constructed object is used.
                MaximumEvolutionaryPathSteps = 0 // Set the constructed object's maximum evolutionary path steps before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GraspPathRelinkingParameters // Check the preconditions enforced by Validate before continuing.
            { // Supply the configuration values before the constructed object is used.
                EvolutionaryPathFraction = 0.0 // Set the constructed object's evolutionary path fraction before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GraspPathRelinkingParameters // Check the preconditions enforced by Validate before continuing.
            { // Supply the configuration values before the constructed object is used.
                EvolutionaryPathRelinkingAlpha = 1.01 // Set the constructed object's evolutionary path relinking alpha before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DescriptorCarriesResendeWerneckEvolutionaryReference() // Verify the scenario for descriptor carries resende werneck evolutionary reference.
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new GraspPathRelinkingOptimizer<int>( // Construct the value used for optimizer before invoking its consumers.
                new SequenceConstructionProcedure(5), // Construct the value consumed as input 1 to GraspPathRelinkingOptimizer<int>.
                new NoOpLocalSearchProcedure(), // Construct the value consumed as input 2 to GraspPathRelinkingOptimizer<int>.
                CreateForwardProcedure(), // Use the value computed by CreateForwardProcedure as an input to GraspPathRelinkingOptimizer<int>.
                new IntDistance()); // Construct the value consumed as input 4 to GraspPathRelinkingOptimizer<int>.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference => // Match scientific reference evidence using the predicate that follows.
                reference.Doi == // Compare the recorded DOI against the publication identifier expected by this test.
                "10.1023/B:HEUR.0000019986.96257.50"); // Compare the preceding value against this reference.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference => // Match scientific reference evidence using the predicate that follows.
                reference.Doi == // Compare the recorded DOI against the publication identifier expected by this test.
                "10.1016/j.cor.2008.05.011"); // Compare the preceding value against this reference.
    } // End the scenario after all assertions have been evaluated.
    private static AdvancedPathRelinkingProcedure< // Construct the advanced procedure consumed by the caller.
        int, // Bind AdvancedPathRelinkingProcedure's generic slot 1 to int.
        int, // Bind AdvancedPathRelinkingProcedure's generic slot 2 to int.
        int, // Bind AdvancedPathRelinkingProcedure's generic slot 3 to int.
        TowardGuideMoveEnumerator> CreateAdvancedProcedure() => // Bind AdvancedPathRelinkingProcedure's generic slot 4 to TowardGuideMoveEnumerator.
        new( // Assemble the target-typed result using the ordered inputs below.
            new IntTowardGuideNeighborhood(), // Construct the value consumed as input 1 to the enclosing constructor.
            new IntDistance(), // Construct the value consumed as input 2 to the enclosing constructor.
            new IntMoveOperator(), // Construct the value consumed as input 3 to the enclosing constructor.
            new IntDeltaEvaluator()); // Construct the value consumed as input 4 to the enclosing constructor.
    private static GreedyForwardPathRelinkingProcedure< // Construct the forward procedure consumed by the caller.
        int, // Bind GreedyForwardPathRelinkingProcedure's generic slot 1 to int.
        int, // Bind GreedyForwardPathRelinkingProcedure's generic slot 2 to int.
        int, // Bind GreedyForwardPathRelinkingProcedure's generic slot 3 to int.
        TowardGuideMoveEnumerator> CreateForwardProcedure() => // Bind GreedyForwardPathRelinkingProcedure's generic slot 4 to TowardGuideMoveEnumerator.
        new( // Assemble the target-typed result using the ordered inputs below.
            new IntTowardGuideNeighborhood(), // Construct the value consumed as input 1 to the enclosing constructor.
            new IntDistance(), // Construct the value consumed as input 2 to the enclosing constructor.
            new IntMoveOperator(), // Construct the value consumed as input 3 to the enclosing constructor.
            new IntDeltaEvaluator()); // Construct the value consumed as input 4 to the enclosing constructor.

    private static MetaheuristicDescriptor TestDescriptor() => // Expose the result of test descriptor through the MetaheuristicDescriptor contract.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = "test-path-relinking", // Set the id for later work on this path.
            Name = "Test Path Relinking", // Set the constructed object's name before using it.
            SolutionModel = MetaheuristicSolutionModel.SingleSolution // Set the constructed object's solution model before using it.
        }; // Keep the completed fixture settings together as one input.

    private sealed class PositiveIntMinimizationProblem : // Keep the fixture inputs and operations supplied by PositiveIntMinimizationProblem together.
        IOptimizationProblem<int> // Provide the IOptimizationProblem<int> contract through this implementation.
    { // Keep scenario setup and checks for PositiveIntMinimizationProblem together.
        public OptimizationSense Sense => // Expose the sense through this member.
            OptimizationSense.Minimize; // Resolve the value returned as the sense.

        public double Evaluate(int solution) => // Score the fixture's integer representation through its objective contract.
            solution; // Use the supplied integer value directly as the fixture objective.
    } // End the fixture scope for PositiveIntMinimizationProblem.

    private sealed class CenteredIntMinimizationProblem : // Keep the fixture inputs and operations supplied by CenteredIntMinimizationProblem together.
        IOptimizationProblem<int> // Provide the IOptimizationProblem<int> contract through this implementation.
    { // Keep scenario setup and checks for CenteredIntMinimizationProblem together.
        private readonly int _center; // Retain the fixture's center for use across its operations.

        public CenteredIntMinimizationProblem(int center) // Initialize a CenteredIntMinimizationProblem with the state supplied by its caller.
        { // Establish the initial state of CenteredIntMinimizationProblem.
            _center = center; // Set the center for later work on this path.
        } // Complete CenteredIntMinimizationProblem construction after its initialization steps.

        public OptimizationSense Sense => // Expose the sense through this member.
            OptimizationSense.Minimize; // Resolve the value returned as the sense.

        public double Evaluate(int solution) => // Score the fixture's integer representation through its objective contract.
            Math.Abs(solution - _center); // Use the magnitude so the sign does not affect this quantity.
    } // End the fixture scope for CenteredIntMinimizationProblem.
    private sealed class IntDistance : // Keep the fixture inputs and operations supplied by IntDistance together.
        IPathRelinkingDistance<int> // Provide the IPathRelinkingDistance<int> contract through this implementation.
    { // Keep scenario setup and checks for IntDistance together.
        public int GetDistance( // Expose the result of get distance through the int contract.
            in int first, // Receive the first through the int contract.
            in int second, // Receive the second through the int contract.
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            Math.Abs(first - second); // Use the magnitude so the sign does not affect this quantity.
    } // End the fixture scope for IntDistance.

    private sealed class IntTowardGuideNeighborhood : // Keep the fixture inputs and operations supplied by IntTowardGuideNeighborhood together.
        IPathRelinkingNeighborhood< // Supply the type arguments used by IPathRelinkingNeighborhood.
            int, // Bind IPathRelinkingNeighborhood's generic slot 1 to int.
            int, // Bind IPathRelinkingNeighborhood's generic slot 2 to int.
            TowardGuideMoveEnumerator> // Bind IPathRelinkingNeighborhood's generic slot 3 to TowardGuideMoveEnumerator.
    { // Keep scenario setup and checks for IntTowardGuideNeighborhood together.
        public TowardGuideMoveEnumerator GetEnumerator( // Expose the result of get enumerator through the TowardGuideMoveEnumerator contract.
            in int current, // Use the incumbent solution supplied by the caller.
            in int guiding, // Receive the guiding through the int contract.
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            new(current, guiding); // Produce the result of GetEnumerator from this expression.
    } // End the fixture scope for IntTowardGuideNeighborhood.

    private struct TowardGuideMoveEnumerator : // Keep the fixture inputs and operations supplied by TowardGuideMoveEnumerator together.
        INeighborhoodEnumerator<int> // Provide the INeighborhoodEnumerator<int> contract through this implementation.
    { // Keep scenario setup and checks for TowardGuideMoveEnumerator together.
        private readonly int _direction; // Retain the fixture's direction for use across its operations.
        private readonly int _distance; // Retain the fixture's distance for use across its operations.
        private int _index; // Retain the fixture's index for use across its operations.

        public TowardGuideMoveEnumerator( // Initialize a TowardGuideMoveEnumerator with the state supplied by its caller.
            int current, // Use the incumbent solution supplied by the caller.
            int guiding) // Receive the guiding through the int contract.
        { // Establish the initial state of TowardGuideMoveEnumerator.
            _direction = // Replace the direction with the value returned by Sign.
                Math.Sign(guiding - current); // Use the result of Sign to refresh the direction.
            _distance = // Update the computed distance for the current search step.
                Math.Abs(guiding - current); // Use the magnitude so the sign does not affect this quantity.
            _index = 0; // Set the index for later work on this path.
        } // Complete TowardGuideMoveEnumerator construction after its initialization steps.

        public bool MoveNext(out int move) // Expose the result of move next through the bool contract.
        { // Prepare the local state needed to produce the result of MoveNext.
            if (_direction == 0 || // Take this branch when any of the stated alternatives holds.
                _index >= Math.Min(2, _distance)) // Allow this final alternative to satisfy the branch condition.
            { // Keep the work that depends on this condition within the guarded path.
                move = default; // Set the move for later work on this path.
                return false; // Report the negative outcome for this path.
            } // Rejoin the enclosing operation after handling this condition.

            _index++; // Advance the index after processing the current value.
            move = // Set the move for later work on this path.
                _direction * _index; // Compute the next move from the following expression.
            return true; // Report the affirmative outcome for this path.
        } // End MoveNext after resolving its result or failure path.
    } // End the fixture scope for TowardGuideMoveEnumerator.

    private sealed class InvalidAwayNeighborhood : // Keep the fixture inputs and operations supplied by InvalidAwayNeighborhood together.
        IPathRelinkingNeighborhood< // Supply the type arguments used by IPathRelinkingNeighborhood.
            int, // Bind IPathRelinkingNeighborhood's generic slot 1 to int.
            int, // Bind IPathRelinkingNeighborhood's generic slot 2 to int.
            OneMoveEnumerator> // Bind IPathRelinkingNeighborhood's generic slot 3 to OneMoveEnumerator.
    { // Keep scenario setup and checks for InvalidAwayNeighborhood together.
        public OneMoveEnumerator GetEnumerator( // Expose the result of get enumerator through the OneMoveEnumerator contract.
            in int current, // Use the incumbent solution supplied by the caller.
            in int guiding, // Receive the guiding through the int contract.
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            new(+1); // Produce the result of GetEnumerator from this expression.
    } // End the fixture scope for InvalidAwayNeighborhood.

    private struct OneMoveEnumerator : // Keep the fixture inputs and operations supplied by OneMoveEnumerator together.
        INeighborhoodEnumerator<int> // Provide the INeighborhoodEnumerator<int> contract through this implementation.
    { // Keep scenario setup and checks for OneMoveEnumerator together.
        private readonly int _move; // Retain the fixture's move for use across its operations.
        private bool _used; // Retain the fixture's used for use across its operations.

        public OneMoveEnumerator(int move) // Initialize a OneMoveEnumerator with the state supplied by its caller.
        { // Establish the initial state of OneMoveEnumerator.
            _move = move; // Set the move for later work on this path.
            _used = false; // Set the used for later work on this path.
        } // Complete OneMoveEnumerator construction after its initialization steps.

        public bool MoveNext(out int move) // Expose the result of move next through the bool contract.
        { // Prepare the local state needed to produce the result of MoveNext.
            if (_used) // Use the used flag to select this path.
            { // Keep the work that depends on this condition within the guarded path.
                move = default; // Set the move for later work on this path.
                return false; // Report the negative outcome for this path.
            } // Rejoin the enclosing operation after handling this condition.

            _used = true; // Set the used for later work on this path.
            move = _move; // Set the move for later work on this path.
            return true; // Report the affirmative outcome for this path.
        } // End MoveNext after resolving its result or failure path.
    } // End the fixture scope for OneMoveEnumerator.

    private sealed class IntMoveOperator : // Keep the fixture inputs and operations supplied by IntMoveOperator together.
        IReversibleMoveOperator<int, int, int> // Provide the IReversibleMoveOperator<int, int, int> contract through this implementation.
    { // Keep scenario setup and checks for IntMoveOperator together.
        public int CaptureUndo( // Capture the fixture's undo information before the proposed mutation can change the solution.
            in int solution, // Read the integer fixture state without replacing it.
            in int move) => // Receive the move through the int contract.
            solution; // Produce the result of CaptureUndo from this expression.

        public void Apply( // Apply the selected operation to the supplied candidate or search state.
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            in int move) => // Receive the move through the int contract.
            solution += move; // Accumulate this contribution in the solution representation.

        public void Undo( // Restore fixture state using the information captured before the update.
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            in int move, // Receive the move through the int contract.
            in int undo) => // Receive the undo through the int contract.
            solution = undo; // Update the solution representation for the current search step.
    } // End the fixture scope for IntMoveOperator.

    private sealed class IntDeltaEvaluator : // Keep the fixture inputs and operations supplied by IntDeltaEvaluator together.
        IMoveObjectiveDeltaEvaluator<int, int> // Provide the IMoveObjectiveDeltaEvaluator<int, int> contract through this implementation.
    { // Keep scenario setup and checks for IntDeltaEvaluator together.
        public bool TryEvaluateCandidateObjective( // Attempt a candidate evaluation and use the success flag to indicate whether an objective is available.
            in int solution, // Read the integer fixture state without replacing it.
            double currentObjective, // Receive the objective already associated with the incumbent solution.
            in int move, // Receive the move through the int contract.
            out double candidateObjective) // Use the proposed candidate objective supplied by the caller.
        { // Attempt the operation while keeping an explicit outcome for the caller.
            candidateObjective = // Update the proposed candidate objective for the current search step.
                solution + move; // Include the solution representation as an additive contribution.
            return true; // Report that the attempted operation succeeded.
        } // Return the outcome after resolving the method's success and failure paths.
    } // End the fixture scope for IntDeltaEvaluator.

    private sealed class SequenceConstructionProcedure : // Keep the fixture inputs and operations supplied by SequenceConstructionProcedure together.
        IGraspConstructionProcedure<int> // Provide the IGraspConstructionProcedure<int> contract through this implementation.
    { // Keep scenario setup and checks for SequenceConstructionProcedure together.
        private readonly int[] _values; // Retain the fixture's values for use across its operations.
        private int _index; // Retain the fixture's index for use across its operations.

        public SequenceConstructionProcedure( // Initialize a SequenceConstructionProcedure with the state supplied by its caller.
            params int[] values) // Use the coordinate values supplied by the caller.
        { // Establish the initial state of SequenceConstructionProcedure.
            _values = values; // Update the coordinate values for the current search step.
        } // Complete SequenceConstructionProcedure construction after its initialization steps.

        public GraspConstructionResult<int> Construct( // Expose the result of construct through the GraspConstructionResult<int> contract.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            double alpha, // Receive the alpha through the double contract.
            int maximumConstructionSteps, // Receive the maximum construction steps through the int contract.
            CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
        { // Prepare the local state needed to produce the result of Construct.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            int value = // Keep the value local to the operation that uses it below.
                _values[Math.Min( // Provide the initial value for the value.
                    _index, // Use this as the first value in the min comparison.
                    _values.Length - 1)]; // Compare against this second value before choosing the min.

            _index++; // Advance the index after processing the current value.

            return new GraspConstructionResult<int>( // Package this path's result using GraspConstructionResult<int>.
                value, // Supply value as input 1 to GraspConstructionResult<int>.
                ConstructionSteps: 1, // Set the construction steps input explicitly for GraspConstructionResult<int>.
                GreedyScoreEvaluations: 1); // Supply the objective-call accounting for this operation or result.
        } // End Construct after resolving its result or failure path.
    } // End the fixture scope for SequenceConstructionProcedure.

    private sealed class NoOpLocalSearchProcedure : // Keep the fixture inputs and operations supplied by NoOpLocalSearchProcedure together.
        ILocalSearchProcedure<int> // Provide the ILocalSearchProcedure<int> contract through this implementation.
    { // Keep scenario setup and checks for NoOpLocalSearchProcedure together.
        public LocalSearchProcedureResult Improve( // Run the local improvement and report its result through the shared procedure contract.
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            double currentFitness, // Receive the recorded score of the current candidate before proposing an update.
            OptimizationContext<int> context, // Use the context carrying run state and services supplied by the caller.
            ISolutionCloner<int> solutionCloner, // Use the solution snapshot policy supplied by the caller.
            CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
        { // Prepare the local state needed to produce the result of Improve.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            return new LocalSearchProcedureResult( // Return the local-search outcome and its accounting through the common result contract.
                currentFitness, // Pass the current fitness to LocalSearchProcedureResult.
                acceptedMoves: 0, // Set the accepted moves input explicitly for LocalSearchProcedureResult.
                localOptimum: true, // Supply the fixture's local-optimum flag to the returned procedure result.
                StoppingDecision.Continue("NoOpLocalSearch")); // Use the value computed by Continue as an input to LocalSearchProcedureResult.
        } // End Improve after resolving its result or failure path.
    } // End the fixture scope for NoOpLocalSearchProcedure.

    private sealed class FixedRandomSource : // Keep the fixture inputs and operations supplied by FixedRandomSource together.
        IRandomSource // Provide the IRandomSource contract through this implementation.
    { // Keep scenario setup and checks for FixedRandomSource together.
        public ulong Seed => 1UL; // Expose the seed through this member.

        public ulong NextUInt64() => 0UL; // Return a fixed unsigned draw to make this fixture deterministic.

        public double NextDouble() => 0.0; // Expose the result of next double through the double contract.

        public int NextInt32(int exclusiveMax) => 0; // Return the first eligible index for this deterministic fixture.

        public int NextInt32( // Implement the integer draw contract used by the controlled random fixture.
            int inclusiveMin, // Receive the inclusive min through the int contract.
            int exclusiveMax) => // Receive the exclusive max through the int contract.
            inclusiveMin; // Produce the result of NextInt32 from this expression.

        public void Fill(Span<byte> buffer) => // Perform fill using the supplied inputs.
            buffer.Clear(); // Discard the previous contents before this storage is reused.
    } // End the fixture scope for FixedRandomSource.
} // End the fixture scope for GraspPathRelinkingTests.