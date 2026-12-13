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
            memory.Observe(42UL, iteration: 0); // Use the result of Observe as the observation for subsequent work.

        Assert.False(observation.IsRepetition); // Require the predicate for this rejection case to be false.
        Assert.Equal(1, observation.VisitCount); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0, observation.CycleLength); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1, memory.Count); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void RepetitionMemoryReportsCycleLengthAndVisitCount()
    { // Set up the input and exercise the contract under test.
        var memory = new ConfigurationRepetitionMemory();
        memory.Observe(7UL, iteration: 2);

        TabuSearchRepetitionObservation observation =
            memory.Observe(7UL, iteration: 9); // Use the result of Observe as the observation for subsequent work.

        Assert.True(observation.IsRepetition); // Require the predicate for this scenario to hold.
        Assert.Equal(2, observation.PreviousIteration); // Compare the observed result with the fixture's expectation.
        Assert.Equal(7, observation.CycleLength); // Compare the observed result with the fixture's expectation.
        Assert.Equal(2, observation.VisitCount); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AttributeFrequencyMemoryCountsSelections()
    { // Set up the input and exercise the contract under test.
        var memory = new AttributeFrequencyMemory<int>();
        int attribute = 5;

        Assert.Equal(0, memory.GetFrequency(in attribute)); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1, memory.Record(in attribute)); // Compare the observed result with the fixture's expectation.
        Assert.Equal(2, memory.Record(in attribute)); // Compare the observed result with the fixture's expectation.
        Assert.Equal(2, memory.GetFrequency(in attribute)); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1, memory.Count); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReactiveTenureStartsAtConfiguredInitialValue()
    { // Set up the input and exercise the contract under test.
        var policy = new ReactiveTabuTenurePolicy(
            initialTenure: 3, // Supply this fixed value at argument 1 of ReactiveTabuTenurePolicy.
            minimumTenure: 1, // Supply this fixed value at argument 2 of ReactiveTabuTenurePolicy.
            maximumTenure: 20); // Supply this fixed value at argument 3 of ReactiveTabuTenurePolicy.

        Assert.Equal(3, policy.CurrentTenure); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReactiveTenureIncreasesWhenConfigurationRepeats()
    { // Set up the input and exercise the contract under test.
        var policy = new ReactiveTabuTenurePolicy(
            initialTenure: 2, // Supply this fixed value at argument 1 of ReactiveTabuTenurePolicy.
            minimumTenure: 1, // Supply this fixed value at argument 2 of ReactiveTabuTenurePolicy.
            maximumTenure: 20, // Supply this fixed value at argument 3 of ReactiveTabuTenurePolicy.
            increaseFactor: 1.5); // Supply this fixed value at argument 4 of ReactiveTabuTenurePolicy.

        TabuSearchRepetitionObservation repetition =
            new( // Construct the value used for repetition before invoking its consumers.
                isRepetition: true, // Use this fixed value in constructor argument 1.
                previousIteration: 1, // Supply the iteration value explicitly at this interface boundary.
                cycleLength: 4, // Use this fixed value in constructor argument 3.
                visitCount: 2); // Use this fixed value in constructor argument 4.

        var context = new ReactiveTabuTenureContext(
            iteration: 5, // Supply the iteration value explicitly at this interface boundary.
            in repetition, // Pass repetition by read-only reference to ReactiveTabuTenureContext.
            currentObjective: 3.0, // Supply this fixed value at argument 3 of ReactiveTabuTenureContext.
            bestObjective: 2.0); // Supply this fixed value at argument 4 of ReactiveTabuTenureContext.

        ReactiveTabuReaction reaction =
            policy.Observe(in context); // Use the result of Observe as the reaction for subsequent work.

        Assert.True(reaction.TenureChanged); // Require the predicate for this scenario to hold.
        Assert.Equal(3, reaction.TabuTenure); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1, policy.RepetitionsObserved); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReactiveTenureDecreasesAfterRepetitionEvidenceDisappears()
    { // Set up the input and exercise the contract under test.
        var policy = new ReactiveTabuTenurePolicy(
            initialTenure: 4, // Supply this fixed value at argument 1 of ReactiveTabuTenurePolicy.
            minimumTenure: 1, // Supply this fixed value at argument 2 of ReactiveTabuTenurePolicy.
            maximumTenure: 20, // Supply this fixed value at argument 3 of ReactiveTabuTenurePolicy.
            increaseFactor: 1.5, // Supply this fixed value at argument 4 of ReactiveTabuTenurePolicy.
            decreaseFactor: 0.5, // Supply this fixed value at argument 5 of ReactiveTabuTenurePolicy.
            decreaseAfterIterationsWithoutRepetition: 3); // Supply the iteration value explicitly at this interface boundary.

        TabuSearchRepetitionObservation repetition =
            new(true, 0, 2, 2); // Construct the value used for repetition before invoking its consumers.
        var repeatedContext =
            new ReactiveTabuTenureContext( // Construct the value used for repeated context before invoking its consumers.
                2, // Supply this fixed value at argument 1 of ReactiveTabuTenureContext.
                in repetition, // Pass repetition by read-only reference to ReactiveTabuTenureContext.
                3.0, // Supply this fixed value at argument 3 of ReactiveTabuTenureContext.
                2.0); // Supply this fixed value at argument 4 of ReactiveTabuTenureContext.

        _ = policy.Observe(in repeatedContext); // Replace the  with the value returned by Observe.
        Assert.Equal(6, policy.CurrentTenure); // Compare the observed result with the fixture's expectation.

        TabuSearchRepetitionObservation fresh =
            new(false, -1, 0, 1); // Construct the value used for fresh before invoking its consumers.
        var quietContext =
            new ReactiveTabuTenureContext( // Construct the value used for quiet context before invoking its consumers.
                5, // Supply this fixed value at argument 1 of ReactiveTabuTenureContext.
                in fresh, // Pass fresh by read-only reference to ReactiveTabuTenureContext.
                3.0, // Supply this fixed value at argument 3 of ReactiveTabuTenureContext.
                2.0); // Supply this fixed value at argument 4 of ReactiveTabuTenureContext.

        ReactiveTabuReaction reaction =
            policy.Observe(in quietContext); // Use the result of Observe as the reaction for subsequent work.

        Assert.True(reaction.TenureChanged); // Require the predicate for this scenario to hold.
        Assert.Equal(3, reaction.TabuTenure); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReactiveTenureMaintainsMovingAverageCycleLength()
    { // Set up the input and exercise the contract under test.
        var policy = new ReactiveTabuTenurePolicy(
            cycleMovingAverageAlpha: 0.5, // Supply this fixed value at argument 1 of ReactiveTabuTenurePolicy.
            diversificationRepetitionThreshold: 100); // Supply this fixed value at argument 2 of ReactiveTabuTenurePolicy.

        TabuSearchRepetitionObservation first =
            new(true, 0, 4, 2); // Construct the value used for first before invoking its consumers.
        var firstContext =
            new ReactiveTabuTenureContext( // Construct the value used for first context before invoking its consumers.
                4, // Supply this fixed value at argument 1 of ReactiveTabuTenureContext.
                in first, // Pass first by read-only reference to ReactiveTabuTenureContext.
                0.0, // Supply this fixed value at argument 3 of ReactiveTabuTenureContext.
                0.0); // Supply this fixed value at argument 4 of ReactiveTabuTenureContext.
        _ = policy.Observe(in firstContext); // Replace the  with the value returned by Observe.

        TabuSearchRepetitionObservation second =
            new(true, 4, 8, 3); // Construct the value used for second before invoking its consumers.
        var secondContext =
            new ReactiveTabuTenureContext( // Construct the value used for second context before invoking its consumers.
                12, // Supply this fixed value at argument 1 of ReactiveTabuTenureContext.
                in second, // Pass second by read-only reference to ReactiveTabuTenureContext.
                0.0, // Supply this fixed value at argument 3 of ReactiveTabuTenureContext.
                0.0); // Supply this fixed value at argument 4 of ReactiveTabuTenureContext.
        _ = policy.Observe(in secondContext); // Replace the  with the value returned by Observe.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            6.0, // Supply the expected value from the fixture's contract.
            policy.MovingAverageCycleLength, // Read the observed result to compare against the expectation.
            precision: 12); // Use this decimal precision when comparing the expected floating-point values.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReactiveTenureRequestsEscapeProportionalToCycleAverage()
    { // Set up the input and exercise the contract under test.
        var policy = new ReactiveTabuTenurePolicy(
            diversificationRepetitionThreshold: 2, // Supply this fixed value at argument 1 of ReactiveTabuTenurePolicy.
            diversificationCycleMultiplier: 1.5, // Supply this fixed value at argument 2 of ReactiveTabuTenurePolicy.
            cycleMovingAverageAlpha: 1.0); // Supply this fixed value at argument 3 of ReactiveTabuTenurePolicy.

        TabuSearchRepetitionObservation first =
            new(true, 0, 4, 2); // Construct the value used for first before invoking its consumers.
        var firstContext =
            new ReactiveTabuTenureContext( // Construct the value used for first context before invoking its consumers.
                4, // Supply this fixed value at argument 1 of ReactiveTabuTenureContext.
                in first, // Pass first by read-only reference to ReactiveTabuTenureContext.
                0.0, // Supply this fixed value at argument 3 of ReactiveTabuTenureContext.
                0.0); // Supply this fixed value at argument 4 of ReactiveTabuTenureContext.
        ReactiveTabuReaction firstReaction =
            policy.Observe(in firstContext); // Use the result of Observe as the first reaction for subsequent work.

        Assert.False(firstReaction.DiversificationRequested); // Require the predicate for this rejection case to be false.

        TabuSearchRepetitionObservation second =
            new(true, 4, 6, 3); // Construct the value used for second before invoking its consumers.
        var secondContext =
            new ReactiveTabuTenureContext( // Construct the value used for second context before invoking its consumers.
                10, // Supply this fixed value at argument 1 of ReactiveTabuTenureContext.
                in second, // Pass second by read-only reference to ReactiveTabuTenureContext.
                0.0, // Supply this fixed value at argument 3 of ReactiveTabuTenureContext.
                0.0); // Supply this fixed value at argument 4 of ReactiveTabuTenureContext.
        ReactiveTabuReaction reaction =
            policy.Observe(in secondContext); // Use the result of Observe as the reaction for subsequent work.

        Assert.True(reaction.DiversificationRequested); // Require the predicate for this scenario to hold.
        Assert.Equal(9, reaction.DiversificationMoves); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReactiveTenureSaturatesSafelyAtConfiguredMaximum()
    { // Set up the input and exercise the contract under test.
        var policy = new ReactiveTabuTenurePolicy(
            initialTenure: 2, // Supply this fixed value at argument 1 of ReactiveTabuTenurePolicy.
            minimumTenure: 1, // Supply this fixed value at argument 2 of ReactiveTabuTenurePolicy.
            maximumTenure: 7, // Supply this fixed value at argument 3 of ReactiveTabuTenurePolicy.
            increaseFactor: double.MaxValue, // Set the increase factor input explicitly for ReactiveTabuTenurePolicy.
            diversificationRepetitionThreshold: 100); // Supply this fixed value at argument 5 of ReactiveTabuTenurePolicy.

        TabuSearchRepetitionObservation repetition =
            new(true, 0, 1, 2); // Construct the value used for repetition before invoking its consumers.
        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new ReactiveTabuTenureContext( // Construct the value used for the context carrying run state and services before invoking its consumers.
                1, // Supply this fixed value at argument 1 of ReactiveTabuTenureContext.
                in repetition, // Pass repetition by read-only reference to ReactiveTabuTenureContext.
                0.0, // Supply this fixed value at argument 3 of ReactiveTabuTenureContext.
                0.0); // Supply this fixed value at argument 4 of ReactiveTabuTenureContext.

        ReactiveTabuReaction reaction =
            policy.Observe(in context); // Use the result of Observe as the reaction for subsequent work.

        Assert.Equal(7, reaction.TabuTenure); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReactiveDiversificationLengthSaturatesSafelyAtConfiguredMaximum()
    { // Set up the input and exercise the contract under test.
        var policy = new ReactiveTabuTenurePolicy(
            diversificationRepetitionThreshold: 1, // Supply this fixed value at argument 1 of ReactiveTabuTenurePolicy.
            diversificationCycleMultiplier: double.MaxValue, // Set the diversification cycle multiplier input explicitly for ReactiveTabuTenurePolicy.
            maximumDiversificationMoves: 9); // Supply this fixed value at argument 3 of ReactiveTabuTenurePolicy.

        TabuSearchRepetitionObservation repetition =
            new(true, 0, 4, 2); // Construct the value used for repetition before invoking its consumers.
        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new ReactiveTabuTenureContext( // Construct the value used for the context carrying run state and services before invoking its consumers.
                4, // Supply this fixed value at argument 1 of ReactiveTabuTenureContext.
                in repetition, // Pass repetition by read-only reference to ReactiveTabuTenureContext.
                0.0, // Supply this fixed value at argument 3 of ReactiveTabuTenureContext.
                0.0); // Supply this fixed value at argument 4 of ReactiveTabuTenureContext.

        ReactiveTabuReaction reaction =
            policy.Observe(in context); // Use the result of Observe as the reaction for subsequent work.

        Assert.True(reaction.DiversificationRequested); // Require the predicate for this scenario to hold.
        Assert.Equal(9, reaction.DiversificationMoves); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AcknowledgingDiversificationResetsReactiveTriggerCount()
    { // Set up the input and exercise the contract under test.
        var policy = new ReactiveTabuTenurePolicy(
            diversificationRepetitionThreshold: 1); // Supply this fixed value at argument 1 of ReactiveTabuTenurePolicy.

        TabuSearchRepetitionObservation repetition =
            new(true, 0, 2, 2); // Construct the value used for repetition before invoking its consumers.
        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new ReactiveTabuTenureContext( // Construct the value used for the context carrying run state and services before invoking its consumers.
                2, // Supply this fixed value at argument 1 of ReactiveTabuTenureContext.
                in repetition, // Pass repetition by read-only reference to ReactiveTabuTenureContext.
                0.0, // Supply this fixed value at argument 3 of ReactiveTabuTenureContext.
                0.0); // Supply this fixed value at argument 4 of ReactiveTabuTenureContext.

        Assert.True( // Require the predicate below to hold for the resulting state.
            policy.Observe(in context) // Read the diversification requested value for True.
                .DiversificationRequested);

        policy.AcknowledgeDiversification();

        TabuSearchRepetitionObservation fresh =
            new(false, -1, 0, 1); // Construct the value used for fresh before invoking its consumers.
        var freshContext =
            new ReactiveTabuTenureContext( // Construct the value used for fresh context before invoking its consumers.
                3, // Supply this fixed value at argument 1 of ReactiveTabuTenureContext.
                in fresh, // Pass fresh by read-only reference to ReactiveTabuTenureContext.
                0.0, // Supply this fixed value at argument 3 of ReactiveTabuTenureContext.
                0.0); // Supply this fixed value at argument 4 of ReactiveTabuTenureContext.

        Assert.False( // Require the scenario's rejection or negative predicate to hold.
            policy.Observe(in freshContext) // Read the diversification requested value for False.
                .DiversificationRequested);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReactiveParametersRejectInvalidTenureBounds()
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new ReactiveTabuSearchParameters // Defer the invalid call until the assertion can observe its exception.
            { // Supply the configuration values before the constructed object is used.
                InitialTabuTenure = 5, // Set the constructed object's initial tabu tenure before using it.
                MinimumTabuTenure = 1, // Set the constructed object's minimum tabu tenure before using it.
                MaximumTabuTenure = 4 // Set the constructed object's maximum tabu tenure before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReactiveParametersRejectInvalidFeedbackFactors()
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new ReactiveTabuSearchParameters // Defer the invalid call until the assertion can observe its exception.
            { // Supply the configuration values before the constructed object is used.
                TenureIncreaseFactor = 1.0 // Set the constructed object's tenure increase factor before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new ReactiveTabuSearchParameters // Defer the invalid call until the assertion can observe its exception.
            { // Supply the configuration values before the constructed object is used.
                TenureDecreaseFactor = 1.0 // Set the constructed object's tenure decrease factor before using it.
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
                .Select(static entry => entry.Id) // Project each input entry to the form consumed by the next stage.
                .Distinct(StringComparer.Ordinal)
                .Count());
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReactiveComponentCatalogResolvesCanonicalTenureId()
    { // Set up the input and exercise the contract under test.
        TabuSearchComponentDescriptor descriptor = // Compute the implementation descriptor once for the operations that follow.
            TabuSearchComponentCatalog.GetRequired( // Compute the implementation descriptor using the operation and inputs below.
                TabuSearchComponentIds.ReactiveTenure); // Use TabuSearchComponentIds's reactive tenure as an input to GetRequired.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "ReactiveTabuTenurePolicy", // Supply the expected value from the fixture's contract.
            descriptor.ImplementationType); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReactiveAlgorithmCatalogExposesStablePublicId()
    { // Set up the input and exercise the contract under test.
        var entry =
            MetaheuristicCatalog.GetRequired( // Compute entry from the inputs supplied in the following call.
                MetaheuristicAlgorithmIds.ReactiveTabuSearch); // Use MetaheuristicAlgorithmIds's reactive tabu search as an input to GetRequired.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "reactive-tabu-search-battiti-tecchiolli-1994", // Supply the expected value from the fixture's contract.
            entry.Id); // Read the observed result to compare against the expectation.
        Assert.True(entry.RequiresComposition); // Require the predicate for this scenario to hold.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "10.1287/ijoc.6.2.126", // Supply the expected value from the fixture's contract.
            entry.Doi); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReactiveDescriptorIsAdaptiveMemoryBasedTrajectoryMethod()
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            CreateOptimizer( // Compute optimizer from the inputs supplied in the following call.
                new CountingMoveOperator(), // Construct the value consumed as input 1 to CreateOptimizer.
                new NeverTabuMemory<int>()); // Construct the value consumed as input 2 to CreateOptimizer.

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
            new CountingMoveOperator(); // Construct the value used for move operator before invoking its consumers.

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            CreateOptimizer( // Compute optimizer from the inputs supplied in the following call.
                moveOperator, // Carry the computed move operator into CreateOptimizer.
                new NeverTabuMemory<int>()); // Construct the value consumed as input 2 to CreateOptimizer.

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new QuadraticProblem(target: 2), // Construct the value consumed as input 1 to Optimize.
                new ReactiveTabuSearchParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    DiversificationRepetitionThreshold = 100 // Set the constructed object's diversification repetition threshold before using it.
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxIterationsStoppingCriterion(1), // Construct the value consumed as input 4 to Optimize.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(1, moveOperator.ApplyCount); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0, moveOperator.UndoCount); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1, result.Statistics.Iterations); // Check how many iterations the run actually completed.
        Assert.Equal(3, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReactiveEvaluationBudgetStopsInsideNormalNeighborhoodScanWithoutOvershoot()
    { // Set up the input and exercise the contract under test.
        var moveOperator =
            new CountingMoveOperator(); // Construct the value used for move operator before invoking its consumers.

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            CreateOptimizer( // Compute optimizer from the inputs supplied in the following call.
                moveOperator, // Carry the computed move operator into CreateOptimizer.
                new NeverTabuMemory<int>()); // Construct the value consumed as input 2 to CreateOptimizer.

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new QuadraticProblem(target: 2), // Construct the value consumed as input 1 to Optimize.
                new ReactiveTabuSearchParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    DiversificationRepetitionThreshold = 100 // Set the constructed object's diversification repetition threshold before using it.
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxEvaluationsStoppingCriterion(2), // Construct the value consumed as input 4 to Optimize.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal("MaxEvaluations", result.StopDecision.Criterion); // Compare the observed result with the fixture's expectation.
        Assert.Equal(2, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
        Assert.Equal(0, result.Statistics.Iterations); // Check how many iterations the run actually completed.
        Assert.Equal(0, moveOperator.ApplyCount); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DefaultOptionalLongTermControlsStayOff()
    { // Set up the input and exercise the contract under test.
        ReactiveTabuSearchState? finalState = null;

        var callback =
            new DelegateOptimizationCallback<int>( // Construct the value used for the progress observer before invoking its consumers.
                (in OptimizationEvent<int> e) => // Supply a callback that the enclosing operation invokes with its current input.
                { // Keep the callback's work scoped to the current invocation.
                    if (e.AlgorithmData is ReactiveTabuSearchState state) // Use the specialized ReactiveTabuSearchState path when the value supports that contract.
                    { // Keep the work that depends on this condition within the guarded path.
                        finalState = state; // Set the final state for later work on this path.
                    } // Rejoin the enclosing operation after handling this condition.
                }); // Finish supplying the callback before returning from the enclosing call.

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            CreateOptimizer( // Compute optimizer from the inputs supplied in the following call.
                new CountingMoveOperator(), // Construct the value consumed as input 1 to CreateOptimizer.
                new NeverTabuMemory<int>()); // Construct the value consumed as input 2 to CreateOptimizer.

        _ = optimizer.Optimize( // Replace the  with the value returned by Optimize.
            new QuadraticProblem(target: 2), // Construct the value consumed as input 1 to Optimize.
            new ReactiveTabuSearchParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                DiversificationRepetitionThreshold = 100 // Set the constructed object's diversification repetition threshold before using it.
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxIterationsStoppingCriterion(1), // Construct the value consumed as input 4 to Optimize.
            callback: callback, // Forward the observer for the optimization lifecycle.
            cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.True(finalState.HasValue); // Require the predicate for this scenario to hold.
        Assert.Equal(0, finalState.Value.FrequencyTrackedAttributes); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0, finalState.Value.IntensificationRestarts); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReactiveFullEvaluationFallbackUsesApplyEvaluateUndoThenAppliesWinner()
    { // Set up the input and exercise the contract under test.
        var moveOperator =
            new CountingMoveOperator(); // Construct the value used for move operator before invoking its consumers.

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new ReactiveTabuSearchOptimizer< // Construct the value used for optimizer before invoking its consumers.
                int,
                StepMove,
                int,
                int,
                LineEnumerator>(
                new DelegateTabuSearchInitialSolutionGenerator<int>(
                    (_, _) => 0), // Provide the callback that supplies this argument's behavior when invoked.
                new LineNeighborhood(),
                moveOperator,
                new LineAttributeProvider(),
                new DelegateTabuSearchSolutionSignatureProvider<int>(
                    (in int value) => unchecked((ulong)(long)value)), // Provide the callback that supplies this argument's behavior when invoked.
                deltaEvaluator: null,
                memoryFactory: _ => new NeverTabuMemory<int>()); // Provide the callback that supplies this argument's behavior when invoked.

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new QuadraticProblem(target: 2), // Construct the value consumed as input 1 to Optimize.
                new ReactiveTabuSearchParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    DiversificationRepetitionThreshold = 100 // Set the constructed object's diversification repetition threshold before using it.
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxIterationsStoppingCriterion(1), // Construct the value consumed as input 4 to Optimize.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(3, moveOperator.ApplyCount); // Compare the observed result with the fixture's expectation.
        Assert.Equal(2, moveOperator.UndoCount); // Compare the observed result with the fixture's expectation.
        Assert.Equal(3, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReactiveSearchDetectsRepeatedConfigurationAndRaisesTenure()
    { // Set up the input and exercise the contract under test.
        ReactiveTabuSearchState? finalState = null;

        var callback =
            new DelegateOptimizationCallback<int>( // Construct the value used for the progress observer before invoking its consumers.
                (in OptimizationEvent<int> e) => // Supply a callback that the enclosing operation invokes with its current input.
                { // Keep the callback's work scoped to the current invocation.
                    if (e.AlgorithmData is ReactiveTabuSearchState state) // Use the specialized ReactiveTabuSearchState path when the value supports that contract.
                    { // Keep the work that depends on this condition within the guarded path.
                        finalState = state; // Set the final state for later work on this path.
                    } // Rejoin the enclosing operation after handling this condition.
                }); // Finish supplying the callback before returning from the enclosing call.

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            CreateOptimizer( // Compute optimizer from the inputs supplied in the following call.
                new CountingMoveOperator(), // Construct the value consumed as input 1 to CreateOptimizer.
                new NeverTabuMemory<int>(), // Construct the value consumed as input 2 to CreateOptimizer.
                initialValue: 0, // Set the initial value input explicitly for CreateOptimizer.
                deltaEvaluator: new AbsoluteValueDeltaEvaluator()); // Set the delta evaluator input explicitly for CreateOptimizer.

        _ = optimizer.Optimize( // Replace the  with the value returned by Optimize.
            new AbsoluteValueProblem(), // Construct the value consumed as input 1 to Optimize.
            new ReactiveTabuSearchParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                InitialTabuTenure = 1, // Set the constructed object's initial tabu tenure before using it.
                DiversificationRepetitionThreshold = 100 // Set the constructed object's diversification repetition threshold before using it.
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxIterationsStoppingCriterion(2), // Construct the value consumed as input 4 to Optimize.
            callback: callback, // Forward the observer for the optimization lifecycle.
            cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.True(finalState.HasValue); // Require the predicate for this scenario to hold.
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
            new DelegateOptimizationCallback<int>( // Construct the value used for the progress observer before invoking its consumers.
                (in OptimizationEvent<int> e) => // Supply a callback that the enclosing operation invokes with its current input.
                { // Keep the callback's work scoped to the current invocation.
                    if (e.AlgorithmData is ReactiveTabuSearchState state) // Use the specialized ReactiveTabuSearchState path when the value supports that contract.
                    { // Keep the work that depends on this condition within the guarded path.
                        finalState = state; // Set the final state for later work on this path.
                    } // Rejoin the enclosing operation after handling this condition.
                }); // Finish supplying the callback before returning from the enclosing call.

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            CreateOptimizer( // Compute optimizer from the inputs supplied in the following call.
                new CountingMoveOperator(), // Construct the value consumed as input 1 to CreateOptimizer.
                new NeverTabuMemory<int>(), // Construct the value consumed as input 2 to CreateOptimizer.
                initialValue: 0, // Set the initial value input explicitly for CreateOptimizer.
                deltaEvaluator: new AbsoluteValueDeltaEvaluator()); // Set the delta evaluator input explicitly for CreateOptimizer.

        _ = optimizer.Optimize( // Replace the  with the value returned by Optimize.
            new AbsoluteValueProblem(), // Construct the value consumed as input 1 to Optimize.
            new ReactiveTabuSearchParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                DiversificationRepetitionThreshold = 1, // Set the constructed object's diversification repetition threshold before using it.
                DiversificationCycleMultiplier = 1.0, // Set the constructed object's diversification cycle multiplier before using it.
                MaximumDiversificationMoves = 10 // Set the constructed object's maximum diversification moves before using it.
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxIterationsStoppingCriterion(3), // Construct the value consumed as input 4 to Optimize.
            options: new OptimizationOptions { Seed = 123UL }, // Set the options input explicitly for Optimize.
            callback: callback, // Forward the observer for the optimization lifecycle.
            cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.True(finalState.HasValue); // Require the predicate for this scenario to hold.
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
            new DelegateOptimizationCallback<int>( // Construct the value used for the progress observer before invoking its consumers.
                (in OptimizationEvent<int> e) => // Supply a callback that the enclosing operation invokes with its current input.
                { // Keep the callback's work scoped to the current invocation.
                    if (e.AlgorithmData is ReactiveTabuSearchState state) // Use the specialized ReactiveTabuSearchState path when the value supports that contract.
                    { // Keep the work that depends on this condition within the guarded path.
                        finalState = state; // Set the final state for later work on this path.
                    } // Rejoin the enclosing operation after handling this condition.
                }); // Finish supplying the callback before returning from the enclosing call.

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            CreateOptimizer( // Compute optimizer from the inputs supplied in the following call.
                new CountingMoveOperator(), // Construct the value consumed as input 1 to CreateOptimizer.
                new NeverTabuMemory<int>(), // Construct the value consumed as input 2 to CreateOptimizer.
                initialValue: 0, // Set the initial value input explicitly for CreateOptimizer.
                deltaEvaluator: new AbsoluteValueDeltaEvaluator()); // Set the delta evaluator input explicitly for CreateOptimizer.

        _ = optimizer.Optimize( // Replace the  with the value returned by Optimize.
            new AbsoluteValueProblem(), // Construct the value consumed as input 1 to Optimize.
            new ReactiveTabuSearchParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                IntensificationAfterIterationsWithoutImprovement = 1, // Set the constructed object's intensification after iterations without improvement before using it.
                DiversificationRepetitionThreshold = 100 // Set the constructed object's diversification repetition threshold before using it.
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxIterationsStoppingCriterion(1), // Construct the value consumed as input 4 to Optimize.
            callback: callback, // Forward the observer for the optimization lifecycle.
            cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.True(finalState.HasValue); // Require the predicate for this scenario to hold.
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
            new CountingMoveOperator(); // Construct the value used for move operator before invoking its consumers.

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            CreateOptimizer( // Compute optimizer from the inputs supplied in the following call.
                moveOperator, // Carry the computed move operator into CreateOptimizer.
                new NeverTabuMemory<int>(), // Construct the value consumed as input 2 to CreateOptimizer.
                initialValue: 0, // Set the initial value input explicitly for CreateOptimizer.
                deltaEvaluator: new AbsoluteValueDeltaEvaluator()); // Set the delta evaluator input explicitly for CreateOptimizer.

        _ = optimizer.Optimize( // Replace the  with the value returned by Optimize.
            new AbsoluteValueProblem(), // Construct the value consumed as input 1 to Optimize.
            new ReactiveTabuSearchParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                FrequencyPenaltyWeight = 10.0, // Set the constructed object's frequency penalty weight before using it.
                DiversificationRepetitionThreshold = 100 // Set the constructed object's diversification repetition threshold before using it.
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxIterationsStoppingCriterion(3), // Construct the value consumed as input 4 to Optimize.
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
            CountingMoveOperator moveOperator, // Receive the move operator through the CountingMoveOperator contract.
            ITabuMemory<int> memory, // Receive the memory through the ITabuMemory<int> contract.
            int initialValue = 0, // Receive the initial value through the int contract.
            IMoveObjectiveDeltaEvaluator<int, StepMove>? deltaEvaluator = null) => // Receive the delta evaluator through the IMoveObjectiveDeltaEvaluator<int, StepMove>? contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            new DelegateTabuSearchInitialSolutionGenerator<int>( // Construct the value consumed as input 1 to the enclosing constructor.
                (_, _) => initialValue), // Provide the callback that supplies this argument's behavior when invoked.
            new LineNeighborhood(), // Construct the value consumed as input 2 to the enclosing constructor.
            moveOperator, // Supply moveOperator as input 3 to the enclosing constructor.
            new LineAttributeProvider(), // Construct the value consumed as input 4 to the enclosing constructor.
            new DelegateTabuSearchSolutionSignatureProvider<int>( // Construct the value consumed as input 5 to the enclosing constructor.
                (in int value) => // Supply a callback that the enclosing operation invokes with its current input.
                    unchecked((ulong)(long)value)),
            deltaEvaluator ?? new QuadraticDeltaEvaluator(target: 2),
            memoryFactory: _ => memory); // Set the memory factory input explicitly for the target-typed constructor.

    private readonly struct StepMove
    { // Keep scenario setup and checks for StepMove together.
        public StepMove(int delta)
        { // Establish the initial state of StepMove.
            Delta = delta; // Set the delta for later work on this path.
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

            if (_index == 1) // Apply the case that requires these values to match.
            { // Keep the work that depends on this condition within the guarded path.
                move = new StepMove(-1); // Set the move for later work on this path.
                return true; // Report the affirmative outcome for this path.
            } // Rejoin the enclosing operation after handling this condition.

            if (_index == 2) // Apply the case that requires these values to match.
            { // Keep the work that depends on this condition within the guarded path.
                move = new StepMove(1); // Set the move for later work on this path.
                return true; // Report the affirmative outcome for this path.
            } // Rejoin the enclosing operation after handling this condition.

            move = default; // Set the move for later work on this path.
            return false; // Report the negative outcome for this path.
        } // End MoveNext after resolving its result or failure path.
    } // End the fixture scope for LineEnumerator.

    private sealed class LineNeighborhood :
        IEnumeratedNeighborhood<
            int,
            StepMove,
            LineEnumerator>
    { // Keep scenario setup and checks for LineNeighborhood together.
        public LineEnumerator GetEnumerator(
            in int solution) => // Use the solution representation supplied by the caller.
            new(); // Start with a freshly constructed value using its default configuration.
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
            in StepMove move) => // Receive the move through the StepMove contract.
            solution;

        public void Apply(
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            in StepMove move) // Receive the move through the StepMove contract.
        { // Apply the proposed operation to the supplied candidate or state.
            ApplyCount++; // Advance the apply count before processing the next candidate.
            LastAppliedDelta = move.Delta; // Set the last applied delta for later work on this path.
            solution += move.Delta; // Accumulate this contribution in the solution representation.
        } // End the update before the surrounding search consumes the resulting state.

        public void Undo(
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            in StepMove move, // Receive the move through the StepMove contract.
            in int undo) // Receive the undo through the int contract.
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
            in StepMove move) => // Receive the move through the StepMove contract.
            solution + move.Delta; // Include the solution representation as an additive contribution.

        public int GetAttributeToForbid(
            in int solution, // Read the integer fixture state without replacing it.
            in StepMove move) => // Receive the move through the StepMove contract.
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
            (solution - _target) * // Use this value as a factor in the product.
            (double)(solution - _target); // Use this value as a factor in the product.
    } // End the fixture scope for QuadraticProblem.

    private sealed class AbsoluteValueProblem :
        IOptimizationProblem<int>
    { // Keep scenario setup and checks for AbsoluteValueProblem together.
        public OptimizationSense Sense =>
            OptimizationSense.Minimize;

        public double Evaluate(int solution) =>
            Math.Abs(solution); // Use the magnitude so the sign does not affect this quantity.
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
            in StepMove move, // Receive the move through the StepMove contract.
            out double candidateObjective) // Use the proposed candidate objective supplied by the caller.
        { // Attempt the operation while keeping an explicit outcome for the caller.
            int candidate =
                solution + move.Delta; // Include the solution representation as an additive contribution.

            candidateObjective = // Update the proposed candidate objective for the current search step.
                (candidate - _target) * // Use this value as a factor in the product.
                (double)(candidate - _target); // Use this value as a factor in the product.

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
            in StepMove move, // Receive the move through the StepMove contract.
            out double candidateObjective) // Use the proposed candidate objective supplied by the caller.
        { // Attempt the operation while keeping an explicit outcome for the caller.
            candidateObjective = // Update the proposed candidate objective for the current search step.
                Math.Abs(solution + move.Delta); // Use the magnitude so the sign does not affect this quantity.

            return true; // Report that the attempted operation succeeded.
        } // Return the outcome after resolving the method's success and failure paths.
    } // End the fixture scope for AbsoluteValueDeltaEvaluator.

    private sealed class NeverTabuMemory<T> :
        ITabuMemory<T>
        where T : notnull // Require T to satisfy the operations used by this generic implementation.
    { // Keep scenario setup and checks for NeverTabuMemory together.
        public int Count => 0;

        public void Advance(long iteration)
        { // Limit intermediate state for Advance to the current operation.
        } // Return control to the caller after Advance completes.

        public bool IsTabu(
            in T attribute, // Receive the attribute through the T contract.
            long iteration) => // Use the current iteration index supplied by the caller.
            false;

        public void Register(
            in T attribute, // Receive the attribute through the T contract.
            long tabuUntilIteration) // Receive the tabu until iteration through the long contract.
        { // Limit intermediate state for Register to the current operation.
        } // Return control to the caller after Register completes.
    } // End the fixture scope for NeverTabuMemory.
} // End the fixture scope for ReactiveTabuSearchAdvancedTests.
