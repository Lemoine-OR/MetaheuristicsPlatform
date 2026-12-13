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
    public void ForwardRelinkingSelectsBestTargetDirectedMoveAndReachesGuide()
    { // Set up the input and exercise the contract under test.
        var problem =
            new PositiveIntMinimizationProblem();

        var procedure =
            CreateForwardProcedure();

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new OptimizationContext<int>(
                TestDescriptor(), // Compute the context carrying run state and services using the operation and inputs below.
                problem, // Pass the problem definition to OptimizationContext<int>.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxEvaluationsStoppingCriterion(100));

        context.Start();

        int initiating = 5;
        int guide = 1;
        double initiatingFitness =
            context.Evaluate(initiating);

        PathRelinkingProcedureResult<int> result =
            procedure.Relink(
                in initiating,
                initiatingFitness,
                in guide,
                context, // Pass the context carrying run state and services to Relink.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                maximumPathSteps: 10,
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.True(result.ReachedGuidingSolution);
        Assert.Equal(1, result.BestSolution);
        Assert.Equal(1.0, result.BestFitness);
        Assert.Equal(2, result.PathSteps);
        Assert.True(result.CandidateEvaluations >= 2);
        Assert.False(result.StoppingDecision.ShouldStop);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ForwardRelinkingRejectsMoveThatDoesNotDecreaseGuideDistance()
    { // Set up the input and exercise the contract under test.
        var problem =
            new PositiveIntMinimizationProblem();

        var procedure =
            new GreedyForwardPathRelinkingProcedure<
                int,
                int,
                int,
                OneMoveEnumerator>(
                new InvalidAwayNeighborhood(),
                new IntDistance(),
                new IntMoveOperator(),
                new IntDeltaEvaluator());

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new OptimizationContext<int>(
                TestDescriptor(), // Compute the context carrying run state and services using the operation and inputs below.
                problem, // Pass the problem definition to OptimizationContext<int>.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxEvaluationsStoppingCriterion(100));

        context.Start();

        int initiating = 3;
        int guide = 1;
        double initiatingFitness =
            context.Evaluate(initiating);

        Assert.Throws<InvalidOperationException>(() =>
            procedure.Relink(
                in initiating,
                initiatingFitness,
                in guide,
                context, // Pass the context carrying run state and services to Relink.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                maximumPathSteps: 10,
                TestContext.Current.CancellationToken)); // Pass the caller's cancellation signal to Relink.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ElitePoolRejectsNonDiverseCandidate()
    { // Set up the input and exercise the contract under test.
        var problem =
            new PositiveIntMinimizationProblem();

        var pool =
            new EliteSolutionPool<int>(
                capacity: 3,
                minimumDistance: 3,
                new IntDistance(),
                problem, // Pass the problem definition to EliteSolutionPool<int>.
                new ImmutableSolutionCloner<int>());

        int first = 10;
        int tooClose = 12;

        Assert.True(pool.TryAdd(in first, 10.0, out _));
        Assert.False(pool.TryAdd(in tooClose, 12.0, out _));
        Assert.Equal(1, pool.Count);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ElitePoolReplacesWorstWhenBetterDiverseCandidateArrives()
    { // Set up the input and exercise the contract under test.
        var problem =
            new PositiveIntMinimizationProblem();

        var pool =
            new EliteSolutionPool<int>(
                capacity: 2,
                minimumDistance: 1,
                new IntDistance(),
                problem, // Pass the problem definition to EliteSolutionPool<int>.
                new ImmutableSolutionCloner<int>());

        int ten = 10;
        int eight = 8;
        int seven = 7;

        Assert.True(pool.TryAdd(in ten, 10.0, out _));
        Assert.True(pool.TryAdd(in eight, 8.0, out _));

        Assert.True( // Require the predicate below to hold for the resulting state.
            pool.TryAdd(
                in seven,
                7.0,
                out bool replaced));

        Assert.True(replaced);
        Assert.Equal(2, pool.Count);

        Assert.True( // Require the predicate below to hold for the resulting state.
            pool.TrySelectGuide(
                in seven,
                new FixedRandomSource(),
                out int guide));

        Assert.Equal(8, guide);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ParametersRejectInvalidEliteAndPathLimits()
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GraspPathRelinkingParameters
            { // Supply the configuration values before the constructed object is used.
                ElitePoolSize = 0
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GraspPathRelinkingParameters
            { // Supply the configuration values before the constructed object is used.
                MinimumEliteDistance = 0
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GraspPathRelinkingParameters
            { // Supply the configuration values before the constructed object is used.
                MaximumPathSteps = 0
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OptimizerUsesCommonOuterIterationStoppingLifecycle()
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new GraspPathRelinkingOptimizer<int>(
                new SequenceConstructionProcedure(5, 3, 4),
                new NoOpLocalSearchProcedure(),
                CreateForwardProcedure(),
                new IntDistance());

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new PositiveIntMinimizationProblem(),
                new GraspPathRelinkingParameters
                { // Supply the configuration values before the constructed object is used.
                    MaximumIterations = 20, // Bound the number of search updates this fixture can run.
                    Alpha = 0.2,
                    ElitePoolSize = 3,
                    MinimumEliteDistance = 1,
                    MaximumPathSteps = 10
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxIterationsStoppingCriterion(2),
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal("MaxIterations", result.StopDecision.Criterion);
        Assert.Equal("grasp-path-relinking", result.Algorithm.Id);
        Assert.Equal(3, result.BestSolution);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void StableIdAndRuntimeCatalogExposeGraspPathRelinking()
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "grasp-path-relinking", // Supply the expected value from the fixture's contract.
            MetaheuristicAlgorithmIds.GraspPathRelinking); // Read the observed result to compare against the expectation.

        MetaheuristicCatalogEntry entry =
            MetaheuristicCatalog.GetRequired(
                MetaheuristicAlgorithmIds.GraspPathRelinking);

        Assert.Equal("constructive-methods", entry.Category);
        Assert.True(entry.RequiresComposition);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DescriptorCarriesAiexEtAlPathRelinkingReference()
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new GraspPathRelinkingOptimizer<int>(
                new SequenceConstructionProcedure(5),
                new NoOpLocalSearchProcedure(),
                CreateForwardProcedure(),
                new IntDistance());

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference => // Match scientific reference evidence using the predicate that follows.
                reference.Doi == "10.1287/ijoc.1030.0059");

        Assert.True( // Require the predicate below to hold for the resulting state.
            optimizer.Descriptor.Families.HasFlag(
                MetaheuristicFamily.Hybrid));

        Assert.True( // Require the predicate below to hold for the resulting state.
            optimizer.Descriptor.Mechanisms.HasFlag(
                MetaheuristicMechanism.MemoryBased));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AdvancedBackwardRelinkingUsesKnownEliteFitnessAndReachesOppositeEndpoint()
    { // Set up the input and exercise the contract under test.
        var problem = new PositiveIntMinimizationProblem();
        var procedure = CreateAdvancedProcedure();
        var context = new OptimizationContext<int>(
            TestDescriptor(), // Compute the context carrying run state and services using the operation and inputs below.
            problem, // Pass the problem definition to OptimizationContext<int>.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100));

        context.Start();

        int initiating = 5;
        int guide = 1;
        double initiatingFitness = context.Evaluate(initiating);

        PathRelinkingProcedureResult<int> result =
            procedure.RelinkAdvanced(
                in initiating,
                initiatingFitness,
                in guide,
                guidingFitness: 1.0,
                new PathRelinkingExecutionOptions(
                    PathRelinkingDirectionStrategy.Backward,
                    PathRelinkingMoveSelectionStrategy.Greedy,
                    1.0,
                    0.2),
                context, // Pass the context carrying run state and services to RelinkAdvanced.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                maximumPathSteps: 20,
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.True(result.ReachedGuidingSolution);
        Assert.Equal(1, result.BestSolution);
        Assert.Equal(1.0, result.BestFitness);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AdvancedBackAndForwardTraversesBothDirections()
    { // Set up the input and exercise the contract under test.
        var problem = new PositiveIntMinimizationProblem();
        var procedure = CreateAdvancedProcedure();
        var context = new OptimizationContext<int>(
            TestDescriptor(), // Compute the context carrying run state and services using the operation and inputs below.
            problem, // Pass the problem definition to OptimizationContext<int>.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100));

        context.Start();

        int initiating = 5;
        int guide = 1;
        double initiatingFitness = context.Evaluate(initiating);

        PathRelinkingProcedureResult<int> result =
            procedure.RelinkAdvanced(
                in initiating,
                initiatingFitness,
                in guide,
                1.0,
                new PathRelinkingExecutionOptions(
                    PathRelinkingDirectionStrategy.BackAndForward,
                    PathRelinkingMoveSelectionStrategy.Greedy,
                    1.0,
                    0.2),
                context, // Pass the context carrying run state and services to RelinkAdvanced.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                20,
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.True(result.ReachedGuidingSolution);
        Assert.True(result.PathSteps > 2);
        Assert.Equal(1, result.BestSolution);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AdvancedMixedRelinkingAlternatesEndpointsUntilTheyMeet()
    { // Set up the input and exercise the contract under test.
        var problem = new PositiveIntMinimizationProblem();
        var procedure = CreateAdvancedProcedure();
        var context = new OptimizationContext<int>(
            TestDescriptor(), // Compute the context carrying run state and services using the operation and inputs below.
            problem, // Pass the problem definition to OptimizationContext<int>.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100));

        context.Start();

        int initiating = 5;
        int guide = 1;
        double initiatingFitness = context.Evaluate(initiating);

        PathRelinkingProcedureResult<int> result =
            procedure.RelinkAdvanced(
                in initiating,
                initiatingFitness,
                in guide,
                1.0,
                new PathRelinkingExecutionOptions(
                    PathRelinkingDirectionStrategy.Mixed,
                    PathRelinkingMoveSelectionStrategy.Greedy,
                    1.0,
                    0.2),
                context, // Pass the context carrying run state and services to RelinkAdvanced.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                20,
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.True(result.ReachedGuidingSolution);
        Assert.True(result.PathSteps >= 2);
        Assert.Equal(1, result.BestSolution);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void TruncatedPathRelinkingStopsAfterRequestedDistanceFraction()
    { // Set up the input and exercise the contract under test.
        var problem = new PositiveIntMinimizationProblem();
        var procedure = CreateAdvancedProcedure();
        var context = new OptimizationContext<int>(
            TestDescriptor(), // Compute the context carrying run state and services using the operation and inputs below.
            problem, // Pass the problem definition to OptimizationContext<int>.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100));

        context.Start();

        int initiating = 5;
        int guide = 1;
        double initiatingFitness = context.Evaluate(initiating);

        PathRelinkingProcedureResult<int> result =
            procedure.RelinkAdvanced(
                in initiating,
                initiatingFitness,
                in guide,
                1.0,
                new PathRelinkingExecutionOptions(
                    PathRelinkingDirectionStrategy.Forward,
                    PathRelinkingMoveSelectionStrategy.Greedy,
                    0.5,
                    0.2),
                context, // Pass the context carrying run state and services to RelinkAdvanced.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                20,
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.False(result.ReachedGuidingSolution);
        Assert.Equal(1, result.PathSteps);
        Assert.Equal("PathRelinkingTruncatedFractionCompleted", result.StoppingDecision.Criterion);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void GreedyRandomizedAdaptivePathRelinkingUsesRclSampling()
    { // Set up the input and exercise the contract under test.
        var problem = new PositiveIntMinimizationProblem();
        var procedure = CreateAdvancedProcedure();
        var context = new OptimizationContext<int>(
            TestDescriptor(), // Compute the context carrying run state and services using the operation and inputs below.
            problem, // Pass the problem definition to OptimizationContext<int>.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
            new OptimizationOptions { Seed = 1UL });

        context.Start();

        int initiating = 5;
        int guide = 1;
        double initiatingFitness = context.Evaluate(initiating);

        PathRelinkingProcedureResult<int> result =
            procedure.RelinkAdvanced(
                in initiating,
                initiatingFitness,
                in guide,
                1.0,
                new PathRelinkingExecutionOptions(
                    PathRelinkingDirectionStrategy.Forward,
                    PathRelinkingMoveSelectionStrategy.GreedyRandomizedAdaptive,
                    1.0,
                    1.0),
                context, // Pass the context carrying run state and services to RelinkAdvanced.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                20,
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.True(result.ReachedGuidingSolution);
        Assert.True(result.CandidateEvaluations >= result.PathSteps);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ElitePoolCanReturnStoredGuideFitnessWithoutReevaluation()
    { // Set up the input and exercise the contract under test.
        var pool = new EliteSolutionPool<int>(
            3,
            1,
            new IntDistance(),
            new PositiveIntMinimizationProblem(),
            new ImmutableSolutionCloner<int>());

        int elite = 7;
        int initiating = 10;
        Assert.True(pool.TryAdd(in elite, 7.0, out _));

        Assert.True( // Require the predicate below to hold for the resulting state.
            pool.TrySelectGuide(
                in initiating,
                new FixedRandomSource(),
                out int guide,
                out double guideFitness));

        Assert.Equal(7, guide);
        Assert.Equal(7.0, guideFitness);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AdvancedParametersRejectInvalidPathFractionAndRclAlpha()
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
    public void EvolutionaryAdmissionReplacesClosestDominatedElite()
    { // Set up the input and exercise the contract under test.
        var pool = new EliteSolutionPool<int>(
            3,
            1,
            new IntDistance(),
            new PositiveIntMinimizationProblem(),
            new ImmutableSolutionCloner<int>());

        int ten = 10;
        int twenty = 20;
        int thirty = 30;
        int fifteen = 15;

        Assert.True(pool.TryAdd(in ten, 10.0, out _));
        Assert.True(pool.TryAdd(in twenty, 20.0, out _));
        Assert.True(pool.TryAdd(in thirty, 30.0, out _));

        Assert.True( // Require the predicate below to hold for the resulting state.
            pool.TryAddEvolutionary(
                in fifteen,
                15.0,
                out bool replaced));

        Assert.True(replaced);

        var values = new List<int>();

        for (int i = 0; i < pool.Count; i++)
        { // Process the current item selected by the i index.
            pool.GetAt(i, out int solution, out _);
            values.Add(solution);
        } // Finish the current indexed update before advancing i.

        Assert.Contains(10, values);
        Assert.Contains(15, values);
        Assert.Contains(30, values);
        Assert.DoesNotContain(20, values);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void EvolutionaryAllPairsFindsInteriorImprovement()
    { // Set up the input and exercise the contract under test.
        var problem =
            new CenteredIntMinimizationProblem(center: 5);

        var cloner =
            new ImmutableSolutionCloner<int>();

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new OptimizationContext<int>(
                TestDescriptor(), // Compute the context carrying run state and services using the operation and inputs below.
                problem, // Pass the problem definition to OptimizationContext<int>.
                cloner, // Pass the solution snapshot policy to OptimizationContext<int>.
                new MaxEvaluationsStoppingCriterion(1000),
                new OptimizationOptions { Seed = 1UL });

        context.Start();

        var pool =
            new EliteSolutionPool<int>(
                3,
                1,
                new IntDistance(),
                problem, // Pass the problem definition to EliteSolutionPool<int>.
                cloner); // Pass the solution snapshot policy to EliteSolutionPool<int>.

        int one = 1;
        int nine = 9;
        int eleven = 11;

        Assert.True( // Require the predicate below to hold for the resulting state.
            pool.TryAdd(
                in one,
                context.Evaluate(one),
                out _));
        Assert.True( // Require the predicate below to hold for the resulting state.
            pool.TryAdd(
                in nine,
                context.Evaluate(nine),
                out _));
        Assert.True( // Require the predicate below to hold for the resulting state.
            pool.TryAdd(
                in eleven,
                context.Evaluate(eleven),
                out _));

        var pairwise =
            new AdvancedPathRelinkingProcedure<
                int,
                int,
                int,
                TowardGuideMoveEnumerator>(
                    new IntTowardGuideNeighborhood(),
                    new IntDistance(),
                    new IntMoveOperator());

        var evolutionary =
            new EvolutionaryPathRelinkingProcedure<int>(
                pairwise,
                new NoOpLocalSearchProcedure());

        EvolutionaryPathRelinkingResult<int> result =
            evolutionary.Evolve(
                pool,
                new PathRelinkingExecutionOptions(
                    PathRelinkingDirectionStrategy.Forward,
                    PathRelinkingMoveSelectionStrategy.Greedy,
                    1.0,
                    0.2),
                context, // Pass the context carrying run state and services to Evolve.
                cloner, // Pass the solution snapshot policy to Evolve.
                maximumGenerations: 5,
                maximumPathSteps: 20,
                improveOffspring: false,
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(5, result.BestSolution);
        Assert.Equal(0.0, result.BestFitness);
        Assert.True(result.GenerationsCompleted >= 1);
        Assert.True(result.PairRelinkings >= 3);
        Assert.False(result.StoppingDecision.ShouldStop);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OptimizerRunsEvolutionaryPathRelinkingPostOptimization()
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new GraspPathRelinkingOptimizer<int>(
                new SequenceConstructionProcedure(1, 9, 11),
                new NoOpLocalSearchProcedure(),
                new AdvancedPathRelinkingProcedure<
                    int,
                    int,
                    int,
                    TowardGuideMoveEnumerator>(
                        new IntTowardGuideNeighborhood(),
                        new IntDistance(),
                        new IntMoveOperator()),
                new IntDistance());

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new CenteredIntMinimizationProblem(center: 5),
                new GraspPathRelinkingParameters
                { // Supply the configuration values before the constructed object is used.
                    MaximumIterations = 3, // Bound the number of search updates this fixture can run.
                    ElitePoolSize = 3,
                    MinimumEliteDistance = 1,
                    MaximumPathSteps = 1,
                    PathDirection = PathRelinkingDirectionStrategy.Forward,
                    PathMoveSelection = PathRelinkingMoveSelectionStrategy.Greedy,
                    PathFraction = 0.1,
                    EvolutionaryPathRelinkingEnabled = true,
                    MaximumEvolutionaryGenerations = 5,
                    MaximumEvolutionaryPathSteps = 20,
                    ImproveEvolutionaryOffspring = false,
                    EvolutionaryPathDirection = PathRelinkingDirectionStrategy.Forward,
                    EvolutionaryPathMoveSelection = PathRelinkingMoveSelectionStrategy.Greedy,
                    EvolutionaryPathFraction = 1.0
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxEvaluationsStoppingCriterion(1000),
                new OptimizationOptions { Seed = 1UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "MaximumGraspPathRelinkingIterations", // Supply the expected value from the fixture's contract.
            result.StopDecision.Criterion); // Read the observed result to compare against the expectation.
        Assert.Equal(5, result.BestSolution);
        Assert.Equal(0.0, result.BestFitness);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void EvolutionaryParametersRejectInvalidGenerationAndPathLimits()
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GraspPathRelinkingParameters
            { // Supply the configuration values before the constructed object is used.
                MaximumEvolutionaryGenerations = 0
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GraspPathRelinkingParameters
            { // Supply the configuration values before the constructed object is used.
                MaximumEvolutionaryPathSteps = 0
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GraspPathRelinkingParameters
            { // Supply the configuration values before the constructed object is used.
                EvolutionaryPathFraction = 0.0
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GraspPathRelinkingParameters
            { // Supply the configuration values before the constructed object is used.
                EvolutionaryPathRelinkingAlpha = 1.01
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DescriptorCarriesResendeWerneckEvolutionaryReference()
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new GraspPathRelinkingOptimizer<int>(
                new SequenceConstructionProcedure(5),
                new NoOpLocalSearchProcedure(),
                CreateForwardProcedure(),
                new IntDistance());

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference => // Match scientific reference evidence using the predicate that follows.
                reference.Doi == // Compare the recorded DOI against the publication identifier expected by this test.
                "10.1023/B:HEUR.0000019986.96257.50");

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference => // Match scientific reference evidence using the predicate that follows.
                reference.Doi == // Compare the recorded DOI against the publication identifier expected by this test.
                "10.1016/j.cor.2008.05.011");
    } // End the scenario after all assertions have been evaluated.
    private static AdvancedPathRelinkingProcedure<
        int,
        int,
        int,
        TowardGuideMoveEnumerator> CreateAdvancedProcedure() =>
        new(
            new IntTowardGuideNeighborhood(),
            new IntDistance(),
            new IntMoveOperator(),
            new IntDeltaEvaluator());
    private static GreedyForwardPathRelinkingProcedure<
        int,
        int,
        int,
        TowardGuideMoveEnumerator> CreateForwardProcedure() =>
        new(
            new IntTowardGuideNeighborhood(),
            new IntDistance(),
            new IntMoveOperator(),
            new IntDeltaEvaluator());

    private static MetaheuristicDescriptor TestDescriptor() =>
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = "test-path-relinking",
            Name = "Test Path Relinking",
            SolutionModel = MetaheuristicSolutionModel.SingleSolution
        }; // Keep the completed fixture settings together as one input.

    private sealed class PositiveIntMinimizationProblem :
        IOptimizationProblem<int>
    { // Keep scenario setup and checks for PositiveIntMinimizationProblem together.
        public OptimizationSense Sense =>
            OptimizationSense.Minimize;

        public double Evaluate(int solution) =>
            solution;
    } // End the fixture scope for PositiveIntMinimizationProblem.

    private sealed class CenteredIntMinimizationProblem :
        IOptimizationProblem<int>
    { // Keep scenario setup and checks for CenteredIntMinimizationProblem together.
        private readonly int _center;

        public CenteredIntMinimizationProblem(int center)
        { // Establish the initial state of CenteredIntMinimizationProblem.
            _center = center;
        } // Complete CenteredIntMinimizationProblem construction after its initialization steps.

        public OptimizationSense Sense =>
            OptimizationSense.Minimize;

        public double Evaluate(int solution) =>
            Math.Abs(solution - _center);
    } // End the fixture scope for CenteredIntMinimizationProblem.
    private sealed class IntDistance :
        IPathRelinkingDistance<int>
    { // Keep scenario setup and checks for IntDistance together.
        public int GetDistance(
            in int first,
            in int second,
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            Math.Abs(first - second);
    } // End the fixture scope for IntDistance.

    private sealed class IntTowardGuideNeighborhood :
        IPathRelinkingNeighborhood<
            int,
            int,
            TowardGuideMoveEnumerator>
    { // Keep scenario setup and checks for IntTowardGuideNeighborhood together.
        public TowardGuideMoveEnumerator GetEnumerator(
            in int current,
            in int guiding,
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            new(current, guiding);
    } // End the fixture scope for IntTowardGuideNeighborhood.

    private struct TowardGuideMoveEnumerator :
        INeighborhoodEnumerator<int>
    { // Keep scenario setup and checks for TowardGuideMoveEnumerator together.
        private readonly int _direction;
        private readonly int _distance;
        private int _index;

        public TowardGuideMoveEnumerator(
            int current,
            int guiding)
        { // Establish the initial state of TowardGuideMoveEnumerator.
            _direction =
                Math.Sign(guiding - current);
            _distance = // Update the computed distance for the current search step.
                Math.Abs(guiding - current);
            _index = 0;
        } // Complete TowardGuideMoveEnumerator construction after its initialization steps.

        public bool MoveNext(out int move)
        { // Prepare the local state needed to produce the result of MoveNext.
            if (_direction == 0 ||
                _index >= Math.Min(2, _distance))
            {
                move = default;
                return false;
            }

            _index++;
            move =
                _direction * _index;
            return true;
        } // End MoveNext after resolving its result or failure path.
    } // End the fixture scope for TowardGuideMoveEnumerator.

    private sealed class InvalidAwayNeighborhood :
        IPathRelinkingNeighborhood<
            int,
            int,
            OneMoveEnumerator>
    { // Keep scenario setup and checks for InvalidAwayNeighborhood together.
        public OneMoveEnumerator GetEnumerator(
            in int current,
            in int guiding,
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            new(+1);
    } // End the fixture scope for InvalidAwayNeighborhood.

    private struct OneMoveEnumerator :
        INeighborhoodEnumerator<int>
    { // Keep scenario setup and checks for OneMoveEnumerator together.
        private readonly int _move;
        private bool _used;

        public OneMoveEnumerator(int move)
        { // Establish the initial state of OneMoveEnumerator.
            _move = move;
            _used = false;
        } // Complete OneMoveEnumerator construction after its initialization steps.

        public bool MoveNext(out int move)
        { // Prepare the local state needed to produce the result of MoveNext.
            if (_used)
            {
                move = default;
                return false;
            }

            _used = true;
            move = _move;
            return true;
        } // End MoveNext after resolving its result or failure path.
    } // End the fixture scope for OneMoveEnumerator.

    private sealed class IntMoveOperator :
        IReversibleMoveOperator<int, int, int>
    { // Keep scenario setup and checks for IntMoveOperator together.
        public int CaptureUndo(
            in int solution, // Read the integer fixture state without replacing it.
            in int move) =>
            solution;

        public void Apply(
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            in int move) =>
            solution += move; // Accumulate this contribution in the solution representation.

        public void Undo(
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            in int move,
            in int undo) =>
            solution = undo; // Update the solution representation for the current search step.
    } // End the fixture scope for IntMoveOperator.

    private sealed class IntDeltaEvaluator :
        IMoveObjectiveDeltaEvaluator<int, int>
    { // Keep scenario setup and checks for IntDeltaEvaluator together.
        public bool TryEvaluateCandidateObjective(
            in int solution, // Read the integer fixture state without replacing it.
            double currentObjective, // Receive the objective already associated with the incumbent solution.
            in int move,
            out double candidateObjective)
        { // Attempt the operation while keeping an explicit outcome for the caller.
            candidateObjective = // Update the proposed candidate objective for the current search step.
                solution + move; // Include the solution representation as an additive contribution.
            return true; // Report that the attempted operation succeeded.
        } // Return the outcome after resolving the method's success and failure paths.
    } // End the fixture scope for IntDeltaEvaluator.

    private sealed class SequenceConstructionProcedure :
        IGraspConstructionProcedure<int>
    { // Keep scenario setup and checks for SequenceConstructionProcedure together.
        private readonly int[] _values;
        private int _index;

        public SequenceConstructionProcedure(
            params int[] values)
        { // Establish the initial state of SequenceConstructionProcedure.
            _values = values; // Update the coordinate values for the current search step.
        } // Complete SequenceConstructionProcedure construction after its initialization steps.

        public GraspConstructionResult<int> Construct(
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            double alpha,
            int maximumConstructionSteps,
            CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
        { // Prepare the local state needed to produce the result of Construct.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            int value =
                _values[Math.Min(
                    _index,
                    _values.Length - 1)];

            _index++;

            return new GraspConstructionResult<int>( // Package this path's result using GraspConstructionResult<int>.
                value,
                ConstructionSteps: 1,
                GreedyScoreEvaluations: 1); // Supply the objective-call accounting for this operation or result.
        } // End Construct after resolving its result or failure path.
    } // End the fixture scope for SequenceConstructionProcedure.

    private sealed class NoOpLocalSearchProcedure :
        ILocalSearchProcedure<int>
    { // Keep scenario setup and checks for NoOpLocalSearchProcedure together.
        public LocalSearchProcedureResult Improve(
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            double currentFitness, // Receive the recorded score of the current candidate before proposing an update.
            OptimizationContext<int> context,
            ISolutionCloner<int> solutionCloner,
            CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
        { // Prepare the local state needed to produce the result of Improve.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            return new LocalSearchProcedureResult( // Return the local-search outcome and its accounting through the common result contract.
                currentFitness, // Pass the current fitness to LocalSearchProcedureResult.
                acceptedMoves: 0,
                localOptimum: true, // Supply the fixture's local-optimum flag to the returned procedure result.
                StoppingDecision.Continue("NoOpLocalSearch"));
        } // End Improve after resolving its result or failure path.
    } // End the fixture scope for NoOpLocalSearchProcedure.

    private sealed class FixedRandomSource :
        IRandomSource
    { // Keep scenario setup and checks for FixedRandomSource together.
        public ulong Seed => 1UL;

        public ulong NextUInt64() => 0UL;

        public double NextDouble() => 0.0;

        public int NextInt32(int exclusiveMax) => 0;

        public int NextInt32(
            int inclusiveMin,
            int exclusiveMax) =>
            inclusiveMin;

        public void Fill(Span<byte> buffer) =>
            buffer.Clear();
    } // End the fixture scope for FixedRandomSource.
} // End the fixture scope for GraspPathRelinkingTests.