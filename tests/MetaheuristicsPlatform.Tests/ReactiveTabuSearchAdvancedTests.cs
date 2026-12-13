using MetaheuristicsPlatform.Algorithms.TS; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Neighborhoods; // Use the shared neighborhood definition and candidate enumeration contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using MetaheuristicsPlatform.Trajectory.Moves; // Use the platform contracts for proposing, evaluating, and applying moves.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ReactiveTabuSearchAdvancedTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for ReactiveTabuSearchAdvancedTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void RepetitionMemoryTreatsFirstVisitAsNew()
    { // Set up the input and exercise the contract under test.
        var memory = new ConfigurationRepetitionMemory();
        TabuSearchRepetitionObservation observation =
            memory.Observe(42UL, iteration: 0);

        Assert.False(observation.IsRepetition);
        Assert.Equal(1, observation.VisitCount);
        Assert.Equal(0, observation.CycleLength);
        Assert.Equal(1, memory.Count);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void RepetitionMemoryReportsCycleLengthAndVisitCount()
    { // Set up the input and exercise the contract under test.
        var memory = new ConfigurationRepetitionMemory();
        memory.Observe(7UL, iteration: 2);

        TabuSearchRepetitionObservation observation =
            memory.Observe(7UL, iteration: 9);

        Assert.True(observation.IsRepetition);
        Assert.Equal(2, observation.PreviousIteration);
        Assert.Equal(7, observation.CycleLength);
        Assert.Equal(2, observation.VisitCount);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AttributeFrequencyMemoryCountsSelections()
    { // Set up the input and exercise the contract under test.
        var memory = new AttributeFrequencyMemory<int>();
        int attribute = 5;

        Assert.Equal(0, memory.GetFrequency(in attribute));
        Assert.Equal(1, memory.Record(in attribute));
        Assert.Equal(2, memory.Record(in attribute));
        Assert.Equal(2, memory.GetFrequency(in attribute));
        Assert.Equal(1, memory.Count);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReactiveTenureStartsAtConfiguredInitialValue()
    { // Set up the input and exercise the contract under test.
        var policy = new ReactiveTabuTenurePolicy(
            initialTenure: 3,
            minimumTenure: 1,
            maximumTenure: 20);

        Assert.Equal(3, policy.CurrentTenure);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReactiveTenureIncreasesWhenConfigurationRepeats()
    { // Set up the input and exercise the contract under test.
        var policy = new ReactiveTabuTenurePolicy(
            initialTenure: 2,
            minimumTenure: 1,
            maximumTenure: 20,
            increaseFactor: 1.5);

        TabuSearchRepetitionObservation repetition =
            new(
                isRepetition: true,
                previousIteration: 1, // Supply the iteration value explicitly at this interface boundary.
                cycleLength: 4,
                visitCount: 2);

        var context = new ReactiveTabuTenureContext(
            iteration: 5, // Supply the iteration value explicitly at this interface boundary.
            in repetition,
            currentObjective: 3.0,
            bestObjective: 2.0);

        ReactiveTabuReaction reaction =
            policy.Observe(in context);

        Assert.True(reaction.TenureChanged);
        Assert.Equal(3, reaction.TabuTenure);
        Assert.Equal(1, policy.RepetitionsObserved);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReactiveTenureDecreasesAfterRepetitionEvidenceDisappears()
    { // Set up the input and exercise the contract under test.
        var policy = new ReactiveTabuTenurePolicy(
            initialTenure: 4,
            minimumTenure: 1,
            maximumTenure: 20,
            increaseFactor: 1.5,
            decreaseFactor: 0.5,
            decreaseAfterIterationsWithoutRepetition: 3); // Supply the iteration value explicitly at this interface boundary.

        TabuSearchRepetitionObservation repetition =
            new(true, 0, 2, 2);
        var repeatedContext =
            new ReactiveTabuTenureContext(
                2,
                in repetition,
                3.0,
                2.0);

        _ = policy.Observe(in repeatedContext);
        Assert.Equal(6, policy.CurrentTenure);

        TabuSearchRepetitionObservation fresh =
            new(false, -1, 0, 1);
        var quietContext =
            new ReactiveTabuTenureContext(
                5,
                in fresh,
                3.0,
                2.0);

        ReactiveTabuReaction reaction =
            policy.Observe(in quietContext);

        Assert.True(reaction.TenureChanged);
        Assert.Equal(3, reaction.TabuTenure);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReactiveTenureMaintainsMovingAverageCycleLength()
    { // Set up the input and exercise the contract under test.
        var policy = new ReactiveTabuTenurePolicy(
            cycleMovingAverageAlpha: 0.5,
            diversificationRepetitionThreshold: 100);

        TabuSearchRepetitionObservation first =
            new(true, 0, 4, 2);
        var firstContext =
            new ReactiveTabuTenureContext(
                4,
                in first,
                0.0,
                0.0);
        _ = policy.Observe(in firstContext);

        TabuSearchRepetitionObservation second =
            new(true, 4, 8, 3);
        var secondContext =
            new ReactiveTabuTenureContext(
                12,
                in second,
                0.0,
                0.0);
        _ = policy.Observe(in secondContext);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            6.0, // Supply the expected value from the fixture's contract.
            policy.MovingAverageCycleLength, // Read the observed result to compare against the expectation.
            precision: 12); // Use this decimal precision when comparing the expected floating-point values.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReactiveTenureRequestsEscapeProportionalToCycleAverage()
    { // Set up the input and exercise the contract under test.
        var policy = new ReactiveTabuTenurePolicy(
            diversificationRepetitionThreshold: 2,
            diversificationCycleMultiplier: 1.5,
            cycleMovingAverageAlpha: 1.0);

        TabuSearchRepetitionObservation first =
            new(true, 0, 4, 2);
        var firstContext =
            new ReactiveTabuTenureContext(
                4,
                in first,
                0.0,
                0.0);
        ReactiveTabuReaction firstReaction =
            policy.Observe(in firstContext);

        Assert.False(firstReaction.DiversificationRequested);

        TabuSearchRepetitionObservation second =
            new(true, 4, 6, 3);
        var secondContext =
            new ReactiveTabuTenureContext(
                10,
                in second,
                0.0,
                0.0);
        ReactiveTabuReaction reaction =
            policy.Observe(in secondContext);

        Assert.True(reaction.DiversificationRequested);
        Assert.Equal(9, reaction.DiversificationMoves);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReactiveTenureSaturatesSafelyAtConfiguredMaximum()
    { // Set up the input and exercise the contract under test.
        var policy = new ReactiveTabuTenurePolicy(
            initialTenure: 2,
            minimumTenure: 1,
            maximumTenure: 7,
            increaseFactor: double.MaxValue,
            diversificationRepetitionThreshold: 100);

        TabuSearchRepetitionObservation repetition =
            new(true, 0, 1, 2);
        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new ReactiveTabuTenureContext(
                1,
                in repetition,
                0.0,
                0.0);

        ReactiveTabuReaction reaction =
            policy.Observe(in context);

        Assert.Equal(7, reaction.TabuTenure);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReactiveDiversificationLengthSaturatesSafelyAtConfiguredMaximum()
    { // Set up the input and exercise the contract under test.
        var policy = new ReactiveTabuTenurePolicy(
            diversificationRepetitionThreshold: 1,
            diversificationCycleMultiplier: double.MaxValue,
            maximumDiversificationMoves: 9);

        TabuSearchRepetitionObservation repetition =
            new(true, 0, 4, 2);
        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new ReactiveTabuTenureContext(
                4,
                in repetition,
                0.0,
                0.0);

        ReactiveTabuReaction reaction =
            policy.Observe(in context);

        Assert.True(reaction.DiversificationRequested);
        Assert.Equal(9, reaction.DiversificationMoves);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AcknowledgingDiversificationResetsReactiveTriggerCount()
    { // Set up the input and exercise the contract under test.
        var policy = new ReactiveTabuTenurePolicy(
            diversificationRepetitionThreshold: 1);

        TabuSearchRepetitionObservation repetition =
            new(true, 0, 2, 2);
        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new ReactiveTabuTenureContext(
                2,
                in repetition,
                0.0,
                0.0);

        Assert.True( // Require the predicate below to hold for the resulting state.
            policy.Observe(in context)
                .DiversificationRequested);

        policy.AcknowledgeDiversification();

        TabuSearchRepetitionObservation fresh =
            new(false, -1, 0, 1);
        var freshContext =
            new ReactiveTabuTenureContext(
                3,
                in fresh,
                0.0,
                0.0);

        Assert.False( // Require the scenario's rejection or negative predicate to hold.
            policy.Observe(in freshContext)
                .DiversificationRequested);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReactiveParametersRejectInvalidTenureBounds()
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new ReactiveTabuSearchParameters // Defer the invalid call until the assertion can observe its exception.
            { // Supply the configuration values before the constructed object is used.
                InitialTabuTenure = 5,
                MinimumTabuTenure = 1,
                MaximumTabuTenure = 4
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReactiveParametersRejectInvalidFeedbackFactors()
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new ReactiveTabuSearchParameters // Defer the invalid call until the assertion can observe its exception.
            { // Supply the configuration values before the constructed object is used.
                TenureIncreaseFactor = 1.0
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new ReactiveTabuSearchParameters // Defer the invalid call until the assertion can observe its exception.
            { // Supply the configuration values before the constructed object is used.
                TenureDecreaseFactor = 1.0
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void TabuComponentCatalogHasAtLeastTenUniqueExecutableIds()
    { // Set up the input and exercise the contract under test.
        Assert.True( // Require the predicate below to hold for the resulting state.
            TabuSearchComponentCatalog.All.Count >= 10);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            TabuSearchComponentCatalog.All.Count, // Supply the expected value from the fixture's contract.
            TabuSearchComponentCatalog.All // Read the observed result to compare against the expectation.
                .Select(static entry => entry.Id)
                .Distinct(StringComparer.Ordinal)
                .Count());
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReactiveComponentCatalogResolvesCanonicalTenureId()
    { // Set up the input and exercise the contract under test.
        TabuSearchComponentDescriptor descriptor = // Compute the implementation descriptor once for the operations that follow.
            TabuSearchComponentCatalog.GetRequired( // Compute the implementation descriptor using the operation and inputs below.
                TabuSearchComponentIds.ReactiveTenure);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "ReactiveTabuTenurePolicy", // Supply the expected value from the fixture's contract.
            descriptor.ImplementationType); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReactiveAlgorithmCatalogExposesStablePublicId()
    { // Set up the input and exercise the contract under test.
        var entry =
            MetaheuristicCatalog.GetRequired(
                MetaheuristicAlgorithmIds.ReactiveTabuSearch);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "reactive-tabu-search-battiti-tecchiolli-1994", // Supply the expected value from the fixture's contract.
            entry.Id); // Read the observed result to compare against the expectation.
        Assert.True(entry.RequiresComposition);
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "10.1287/ijoc.6.2.126", // Supply the expected value from the fixture's contract.
            entry.Doi); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReactiveDescriptorIsAdaptiveMemoryBasedTrajectoryMethod()
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            CreateOptimizer(
                new CountingMoveOperator(),
                new NeverTabuMemory<int>());

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            MetaheuristicAlgorithmIds.ReactiveTabuSearch, // Supply the expected value from the fixture's contract.
            optimizer.Descriptor.Id); // Read the stable identifier advertised by the implementation.

        Assert.True( // Require the predicate below to hold for the resulting state.
            (optimizer.Descriptor.Mechanisms &
             MetaheuristicsPlatform.Classification.MetaheuristicMechanism.Adaptive) != 0);

        Assert.True( // Require the predicate below to hold for the resulting state.
            (optimizer.Descriptor.Mechanisms &
             MetaheuristicsPlatform.Classification.MetaheuristicMechanism.MemoryBased) != 0);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReactiveExactDeltaPathAppliesOnlySelectedMoveInNormalIteration()
    { // Set up the input and exercise the contract under test.
        var moveOperator =
            new CountingMoveOperator();

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            CreateOptimizer(
                moveOperator,
                new NeverTabuMemory<int>());

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new QuadraticProblem(target: 2),
                new ReactiveTabuSearchParameters
                { // Supply the configuration values before the constructed object is used.
                    DiversificationRepetitionThreshold = 100
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxIterationsStoppingCriterion(1),
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(1, moveOperator.ApplyCount);
        Assert.Equal(0, moveOperator.UndoCount);
        Assert.Equal(1, result.Statistics.Iterations); // Check how many iterations the run actually completed.
        Assert.Equal(3, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReactiveEvaluationBudgetStopsInsideNormalNeighborhoodScanWithoutOvershoot()
    { // Set up the input and exercise the contract under test.
        var moveOperator =
            new CountingMoveOperator();

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            CreateOptimizer(
                moveOperator,
                new NeverTabuMemory<int>());

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new QuadraticProblem(target: 2),
                new ReactiveTabuSearchParameters
                { // Supply the configuration values before the constructed object is used.
                    DiversificationRepetitionThreshold = 100
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxEvaluationsStoppingCriterion(2),
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal("MaxEvaluations", result.StopDecision.Criterion);
        Assert.Equal(2, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
        Assert.Equal(0, result.Statistics.Iterations); // Check how many iterations the run actually completed.
        Assert.Equal(0, moveOperator.ApplyCount);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DefaultOptionalLongTermControlsStayOff()
    { // Set up the input and exercise the contract under test.
        ReactiveTabuSearchState? finalState = null;

        var callback =
            new DelegateOptimizationCallback<int>(
                (in OptimizationEvent<int> e) =>
                { // Keep the callback's work scoped to the current invocation.
                    if (e.AlgorithmData is ReactiveTabuSearchState state)
                    {
                        finalState = state;
                    }
                });

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            CreateOptimizer(
                new CountingMoveOperator(),
                new NeverTabuMemory<int>());

        _ = optimizer.Optimize(
            new QuadraticProblem(target: 2),
            new ReactiveTabuSearchParameters
            { // Supply the configuration values before the constructed object is used.
                DiversificationRepetitionThreshold = 100
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxIterationsStoppingCriterion(1),
            callback: callback, // Forward the observer for the optimization lifecycle.
            cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.True(finalState.HasValue);
        Assert.Equal(0, finalState.Value.FrequencyTrackedAttributes);
        Assert.Equal(0, finalState.Value.IntensificationRestarts);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReactiveFullEvaluationFallbackUsesApplyEvaluateUndoThenAppliesWinner()
    { // Set up the input and exercise the contract under test.
        var moveOperator =
            new CountingMoveOperator();

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new ReactiveTabuSearchOptimizer<
                int,
                StepMove,
                int,
                int,
                LineEnumerator>(
                new DelegateTabuSearchInitialSolutionGenerator<int>(
                    (_, _) => 0),
                new LineNeighborhood(),
                moveOperator,
                new LineAttributeProvider(),
                new DelegateTabuSearchSolutionSignatureProvider<int>(
                    (in int value) => unchecked((ulong)(long)value)),
                deltaEvaluator: null,
                memoryFactory: _ => new NeverTabuMemory<int>());

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new QuadraticProblem(target: 2),
                new ReactiveTabuSearchParameters
                { // Supply the configuration values before the constructed object is used.
                    DiversificationRepetitionThreshold = 100
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxIterationsStoppingCriterion(1),
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(3, moveOperator.ApplyCount);
        Assert.Equal(2, moveOperator.UndoCount);
        Assert.Equal(3, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReactiveSearchDetectsRepeatedConfigurationAndRaisesTenure()
    { // Set up the input and exercise the contract under test.
        ReactiveTabuSearchState? finalState = null;

        var callback =
            new DelegateOptimizationCallback<int>(
                (in OptimizationEvent<int> e) =>
                { // Keep the callback's work scoped to the current invocation.
                    if (e.AlgorithmData is ReactiveTabuSearchState state)
                    {
                        finalState = state;
                    }
                });

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            CreateOptimizer(
                new CountingMoveOperator(),
                new NeverTabuMemory<int>(),
                initialValue: 0,
                deltaEvaluator: new AbsoluteValueDeltaEvaluator());

        _ = optimizer.Optimize(
            new AbsoluteValueProblem(),
            new ReactiveTabuSearchParameters
            { // Supply the configuration values before the constructed object is used.
                InitialTabuTenure = 1,
                DiversificationRepetitionThreshold = 100
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxIterationsStoppingCriterion(2),
            callback: callback, // Forward the observer for the optimization lifecycle.
            cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.True(finalState.HasValue);
        Assert.True( // Require the predicate below to hold for the resulting state.
            finalState.Value.RepeatedConfigurations >= 1);
        Assert.True( // Require the predicate below to hold for the resulting state.
            finalState.Value.CurrentTabuTenure > 1);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PersistentRepetitionActivatesRandomWalkDiversification()
    { // Set up the input and exercise the contract under test.
        ReactiveTabuSearchState? finalState = null;

        var callback =
            new DelegateOptimizationCallback<int>(
                (in OptimizationEvent<int> e) =>
                { // Keep the callback's work scoped to the current invocation.
                    if (e.AlgorithmData is ReactiveTabuSearchState state)
                    {
                        finalState = state;
                    }
                });

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            CreateOptimizer(
                new CountingMoveOperator(),
                new NeverTabuMemory<int>(),
                initialValue: 0,
                deltaEvaluator: new AbsoluteValueDeltaEvaluator());

        _ = optimizer.Optimize(
            new AbsoluteValueProblem(),
            new ReactiveTabuSearchParameters
            { // Supply the configuration values before the constructed object is used.
                DiversificationRepetitionThreshold = 1,
                DiversificationCycleMultiplier = 1.0,
                MaximumDiversificationMoves = 10
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxIterationsStoppingCriterion(3),
            options: new OptimizationOptions { Seed = 123UL },
            callback: callback, // Forward the observer for the optimization lifecycle.
            cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.True(finalState.HasValue);
        Assert.True( // Require the predicate below to hold for the resulting state.
            finalState.Value.DiversificationPhases >= 1);
        Assert.True( // Require the predicate below to hold for the resulting state.
            finalState.Value.DiversificationMoves >= 1);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void EliteIntensificationRestartsAfterConfiguredStagnation()
    { // Set up the input and exercise the contract under test.
        ReactiveTabuSearchState? finalState = null;

        var callback =
            new DelegateOptimizationCallback<int>(
                (in OptimizationEvent<int> e) =>
                { // Keep the callback's work scoped to the current invocation.
                    if (e.AlgorithmData is ReactiveTabuSearchState state)
                    {
                        finalState = state;
                    }
                });

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            CreateOptimizer(
                new CountingMoveOperator(),
                new NeverTabuMemory<int>(),
                initialValue: 0,
                deltaEvaluator: new AbsoluteValueDeltaEvaluator());

        _ = optimizer.Optimize(
            new AbsoluteValueProblem(),
            new ReactiveTabuSearchParameters
            { // Supply the configuration values before the constructed object is used.
                IntensificationAfterIterationsWithoutImprovement = 1,
                DiversificationRepetitionThreshold = 100
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxIterationsStoppingCriterion(1),
            callback: callback, // Forward the observer for the optimization lifecycle.
            cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.True(finalState.HasValue);
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            1, // Supply the expected value from the fixture's contract.
            finalState.Value.IntensificationRestarts); // Read the observed result to compare against the expectation.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.0, // Supply the expected value from the fixture's contract.
            finalState.Value.CurrentObjective, // Read the observed result to compare against the expectation.
            precision: 12); // Use this decimal precision when comparing the expected floating-point values.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void FrequencyPenaltyBreaksEqualObjectiveTieTowardLessVisitedAttribute()
    { // Set up the input and exercise the contract under test.
        var moveOperator =
            new CountingMoveOperator();

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            CreateOptimizer(
                moveOperator,
                new NeverTabuMemory<int>(),
                initialValue: 0,
                deltaEvaluator: new AbsoluteValueDeltaEvaluator());

        _ = optimizer.Optimize(
            new AbsoluteValueProblem(),
            new ReactiveTabuSearchParameters
            { // Supply the configuration values before the constructed object is used.
                FrequencyPenaltyWeight = 10.0,
                DiversificationRepetitionThreshold = 100
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxIterationsStoppingCriterion(3),
            cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            1, // Supply the expected value from the fixture's contract.
            moveOperator.LastAppliedDelta); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    private static ReactiveTabuSearchOptimizer<
        int,
        StepMove,
        int,
        int,
        LineEnumerator> CreateOptimizer(
            CountingMoveOperator moveOperator,
            ITabuMemory<int> memory,
            int initialValue = 0,
            IMoveObjectiveDeltaEvaluator<int, StepMove>? deltaEvaluator = null) =>
        new(
            new DelegateTabuSearchInitialSolutionGenerator<int>(
                (_, _) => initialValue),
            new LineNeighborhood(),
            moveOperator,
            new LineAttributeProvider(),
            new DelegateTabuSearchSolutionSignatureProvider<int>(
                (in int value) =>
                    unchecked((ulong)(long)value)),
            deltaEvaluator ?? new QuadraticDeltaEvaluator(target: 2),
            memoryFactory: _ => memory);

    private readonly struct StepMove
    { // Keep scenario setup and checks for StepMove together.
        public StepMove(int delta)
        { // Establish the initial state of StepMove.
            Delta = delta;
        } // Complete StepMove construction after its initialization steps.

        public int Delta { get; }
    } // End the fixture scope for StepMove.

    private struct LineEnumerator :
        INeighborhoodEnumerator<StepMove>
    { // Keep scenario setup and checks for LineEnumerator together.
        private int _index;

        public bool MoveNext(out StepMove move)
        { // Prepare the local state needed to produce the result of MoveNext.
            _index++;

            if (_index == 1)
            {
                move = new StepMove(-1);
                return true;
            }

            if (_index == 2)
            {
                move = new StepMove(1);
                return true;
            }

            move = default;
            return false;
        } // End MoveNext after resolving its result or failure path.
    } // End the fixture scope for LineEnumerator.

    private sealed class LineNeighborhood :
        IEnumeratedNeighborhood<
            int,
            StepMove,
            LineEnumerator>
    { // Keep scenario setup and checks for LineNeighborhood together.
        public LineEnumerator GetEnumerator(
            in int solution) =>
            new();
    } // End the fixture scope for LineNeighborhood.

    private sealed class CountingMoveOperator :
        IReversibleMoveOperator<
            int,
            StepMove,
            int>
    { // Keep scenario setup and checks for CountingMoveOperator together.
        public int ApplyCount { get; private set; }
        public int UndoCount { get; private set; }
        public int LastAppliedDelta { get; private set; }

        public int CaptureUndo(
            in int solution, // Read the integer fixture state without replacing it.
            in StepMove move) =>
            solution;

        public void Apply(
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            in StepMove move)
        { // Apply the proposed operation to the supplied candidate or state.
            ApplyCount++; // Advance the apply count before processing the next candidate.
            LastAppliedDelta = move.Delta;
            solution += move.Delta; // Accumulate this contribution in the solution representation.
        } // End the update before the surrounding search consumes the resulting state.

        public void Undo(
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            in StepMove move,
            in int undo)
        { // Limit intermediate state for Undo to the current operation.
            UndoCount++; // Advance the undo count before processing the next candidate.
            solution = undo; // Update the solution representation for the current search step.
        } // Return control to the caller after Undo completes.
    } // End the fixture scope for CountingMoveOperator.

    private sealed class LineAttributeProvider :
        ITabuAttributeProvider<
            int,
            StepMove,
            int>
    { // Keep scenario setup and checks for LineAttributeProvider together.
        public int GetCandidateAttribute(
            in int solution, // Read the integer fixture state without replacing it.
            in StepMove move) =>
            solution + move.Delta; // Include the solution representation as an additive contribution.

        public int GetAttributeToForbid(
            in int solution, // Read the integer fixture state without replacing it.
            in StepMove move) =>
            solution;
    } // End the fixture scope for LineAttributeProvider.

    private sealed class QuadraticProblem :
        IOptimizationProblem<int>
    { // Keep scenario setup and checks for QuadraticProblem together.
        private readonly int _target;

        public QuadraticProblem(int target)
        { // Establish the initial state of QuadraticProblem.
            _target = target; // Update the target candidate index for the current search step.
        } // Complete QuadraticProblem construction after its initialization steps.

        public OptimizationSense Sense =>
            OptimizationSense.Minimize;

        public double Evaluate(int solution) =>
            (solution - _target) *
            (double)(solution - _target);
    } // End the fixture scope for QuadraticProblem.

    private sealed class AbsoluteValueProblem :
        IOptimizationProblem<int>
    { // Keep scenario setup and checks for AbsoluteValueProblem together.
        public OptimizationSense Sense =>
            OptimizationSense.Minimize;

        public double Evaluate(int solution) =>
            Math.Abs(solution);
    } // End the fixture scope for AbsoluteValueProblem.

    private sealed class QuadraticDeltaEvaluator :
        IMoveObjectiveDeltaEvaluator<
            int,
            StepMove>
    { // Keep scenario setup and checks for QuadraticDeltaEvaluator together.
        private readonly int _target;

        public QuadraticDeltaEvaluator(int target)
        { // Establish the initial state of QuadraticDeltaEvaluator.
            _target = target; // Update the target candidate index for the current search step.
        } // Complete QuadraticDeltaEvaluator construction after its initialization steps.

        public bool TryEvaluateCandidateObjective(
            in int solution, // Read the integer fixture state without replacing it.
            double currentObjective, // Receive the objective already associated with the incumbent solution.
            in StepMove move,
            out double candidateObjective)
        { // Attempt the operation while keeping an explicit outcome for the caller.
            int candidate =
                solution + move.Delta; // Include the solution representation as an additive contribution.

            candidateObjective = // Update the proposed candidate objective for the current search step.
                (candidate - _target) *
                (double)(candidate - _target);

            return true; // Report that the attempted operation succeeded.
        } // Return the outcome after resolving the method's success and failure paths.
    } // End the fixture scope for QuadraticDeltaEvaluator.

    private sealed class AbsoluteValueDeltaEvaluator :
        IMoveObjectiveDeltaEvaluator<
            int,
            StepMove>
    { // Keep scenario setup and checks for AbsoluteValueDeltaEvaluator together.
        public bool TryEvaluateCandidateObjective(
            in int solution, // Read the integer fixture state without replacing it.
            double currentObjective, // Receive the objective already associated with the incumbent solution.
            in StepMove move,
            out double candidateObjective)
        { // Attempt the operation while keeping an explicit outcome for the caller.
            candidateObjective = // Update the proposed candidate objective for the current search step.
                Math.Abs(solution + move.Delta);

            return true; // Report that the attempted operation succeeded.
        } // Return the outcome after resolving the method's success and failure paths.
    } // End the fixture scope for AbsoluteValueDeltaEvaluator.

    private sealed class NeverTabuMemory<T> :
        ITabuMemory<T>
        where T : notnull
    { // Keep scenario setup and checks for NeverTabuMemory together.
        public int Count => 0;

        public void Advance(long iteration)
        { // Limit intermediate state for Advance to the current operation.
        } // Return control to the caller after Advance completes.

        public bool IsTabu(
            in T attribute,
            long iteration) =>
            false;

        public void Register(
            in T attribute,
            long tabuUntilIteration)
        { // Limit intermediate state for Register to the current operation.
        } // Return control to the caller after Register completes.
    } // End the fixture scope for NeverTabuMemory.
} // End the fixture scope for ReactiveTabuSearchAdvancedTests.
