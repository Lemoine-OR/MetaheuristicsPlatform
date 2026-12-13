using MetaheuristicsPlatform.Algorithms.AdaptiveLargeNeighborhoodSearch; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.LargeNeighborhoodSearch; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.Neighborhood; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class AdaptiveLargeNeighborhoodSearchTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for AdaptiveLargeNeighborhoodSearchTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void RouletteSelectionUsesPublishedWeightProportions()
    { // Set up the input and exercise the contract under test.
        var random =
            new CountingRandomSource( // Construct the value used for the caller's random stream before invoking its consumers.
                nextDouble: 0.30); // Set the next double input explicitly for CountingRandomSource.

        int index =
            AdaptiveLargeNeighborhoodAdaptation.SelectIndex( // Compute index from the inputs supplied in the following call.
                new[] { 1.0, 3.0 },
                random); // Continue sampling from the stream supplied by the caller.

        Assert.Equal(1, index);
        Assert.Equal(1, random.NextDoubleCalls);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SegmentWeightUpdateMatchesRopkePisingerFormula()
    { // Set up the input and exercise the contract under test.
        double updated =
            AdaptiveLargeNeighborhoodAdaptation.UpdateWeight( // Compute updated from the inputs supplied in the following call.
                currentWeight: 2.0, // Set the current weight input explicitly for UpdateWeight.
                accumulatedScore: 12.0, // Set the accumulated score input explicitly for UpdateWeight.
                usageCount: 3, // Set the usage count input explicitly for UpdateWeight.
                reactionFactor: 0.25); // Set the reaction factor input explicitly for UpdateWeight.

        Assert.Equal(2.5, updated, 12);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            2.0, // Supply the expected value from the fixture's contract.
            AdaptiveLargeNeighborhoodAdaptation.UpdateWeight( // Read the observed result to compare against the expectation.
                currentWeight: 2.0, // Set the current weight input explicitly for UpdateWeight.
                accumulatedScore: 0.0, // Set the accumulated score input explicitly for UpdateWeight.
                usageCount: 0, // Set the usage count input explicitly for UpdateWeight.
                reactionFactor: 1.0), // Set the reaction factor input explicitly for UpdateWeight.
            12);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void NovelOutcomeRewardTiersAreCanonical()
    { // Set up the input and exercise the contract under test.
        var parameters = // Collect the settings used to define this fixture's search behavior.
            new AdaptiveLargeNeighborhoodSearchParameters(); // Construct the value used for the method-specific settings before invoking its consumers.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            33.0, // Supply the expected value from the fixture's contract.
            AdaptiveLargeNeighborhoodAdaptation.DetermineReward( // Read the observed result to compare against the expectation.
                true, true, true, true, parameters));

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            9.0, // Supply the expected value from the fixture's contract.
            AdaptiveLargeNeighborhoodAdaptation.DetermineReward( // Read the observed result to compare against the expectation.
                true, false, true, true, parameters));

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            13.0, // Supply the expected value from the fixture's contract.
            AdaptiveLargeNeighborhoodAdaptation.DetermineReward( // Read the observed result to compare against the expectation.
                true, false, false, true, parameters));

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.0, // Supply the expected value from the fixture's contract.
            AdaptiveLargeNeighborhoodAdaptation.DetermineReward( // Read the observed result to compare against the expectation.
                false, true, true, true, parameters));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void GeometricMetropolisAcceptanceIsSenseSymmetric()
    { // Set up the input and exercise the contract under test.
        var acceptance =
            new GeometricSimulatedAnnealingLargeNeighborhoodAcceptancePolicy( // Construct the value used for acceptance before invoking its consumers.
                initialTemperature: 1.0, // Set the initial temperature input explicitly for GeometricSimulatedAnnealingLargeNeighborhoodAcceptancePolicy.
                coolingRate: 1.0); // Set the cooling rate input explicitly for GeometricSimulatedAnnealingLargeNeighborhoodAcceptancePolicy.

        var random =
            new CountingRandomSource( // Construct the value used for the caller's random stream before invoking its consumers.
                nextDouble: 0.999999); // Set the next double input explicitly for CountingRandomSource.

        var improvingMin =
            new LargeNeighborhoodAcceptanceContext( // Construct the value used for improving min before invoking its consumers.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                1,
                10.0,
                9.0,
                9.0);

        var worseningMax =
            new LargeNeighborhoodAcceptanceContext( // Construct the value used for worsening max before invoking its consumers.
                OptimizationSense.Maximize, // Treat higher objective values as preferable.
                1,
                10.0,
                0.0,
                10.0);

        Assert.True( // Require the predicate below to hold for the resulting state.
            acceptance.ShouldAccept(
                in improvingMin, // Pass improvingMin by read-only reference to ShouldAccept.
                random)); // Pass the caller's random stream to ShouldAccept.

        Assert.False( // Require the scenario's rejection or negative predicate to hold.
            acceptance.ShouldAccept(
                in worseningMax, // Pass worseningMax by read-only reference to ShouldAccept.
                random)); // Pass the caller's random stream to ShouldAccept.

        Assert.Equal(1, random.NextDoubleCalls);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OneIterationUsesExactlyOneDestroyAndOneRepair()
    { // Set up the input and exercise the contract under test.
        var destroy =
            new CountingDestroy(); // Construct the value used for destroy before invoking its consumers.

        var repair =
            new ImprovingRepair(); // Construct the value used for repair before invoking its consumers.

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            CreateOptimizer( // Compute optimizer from the inputs supplied in the following call.
                destroy, // Carry the computed destroy into CreateOptimizer.
                repair); // Carry the computed repair into CreateOptimizer.

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new MinProblem(),
                new AdaptiveLargeNeighborhoodSearchParameters
                { // Supply the configuration values before the constructed object is used.
                    DestructionSize = 2, // Set the constructed object's destruction size before using it.
                    MaximumIterations = 1, // Bound the number of search updates this fixture can run.
                    SegmentLength = 1, // Set the constructed object's segment length before using it.
                    InitialTemperature = 1.0, // Set the constructed object's initial temperature before using it.
                    CoolingRate = 1.0 // Set the constructed object's cooling rate before using it.
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
                new OptimizationOptions { Seed = 123UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(1, destroy.Calls);
        Assert.Equal(1, repair.Calls);
        Assert.Equal(2, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
        Assert.Equal(1, result.Statistics.Iterations); // Check how many iterations the run actually completed.
        Assert.Equal(9, result.BestSolution);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void EvaluationBudgetStopsBeforeIncompleteAdaptiveCycleIsCounted()
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            CreateOptimizer( // Compute optimizer from the inputs supplied in the following call.
                new CountingDestroy(),
                new ImprovingRepair());

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new MinProblem(),
                new AdaptiveLargeNeighborhoodSearchParameters
                { // Supply the configuration values before the constructed object is used.
                    MaximumIterations = 10 // Bound the number of search updates this fixture can run.
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxEvaluationsStoppingCriterion(2),
                new OptimizationOptions { Seed = 456UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(2, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
        Assert.Equal(0, result.Statistics.Iterations); // Check how many iterations the run actually completed.
        Assert.Equal("MaxEvaluations", result.StopDecision.Criterion);
        Assert.Equal(9, result.BestSolution);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SameSeedProducesSameAdaptiveTrajectory()
    { // Set up the input and exercise the contract under test.
        OptimizationResult<int> first =
            RunSeeded();

        OptimizationResult<int> second =
            RunSeeded();

        Assert.Equal(first.BestFitness, second.BestFitness); // Check that both runs reach the same best objective value.
        Assert.Equal(first.BestSolution, second.BestSolution); // Check that both runs retain the same best solution.
        Assert.Equal(first.Statistics.Evaluations, second.Statistics.Evaluations); // Check that both runs spend the same objective-call budget.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DuplicateOperatorIdsAreRejected()
    { // Set up the input and exercise the contract under test.
        var destroy =
            new CountingDestroy(); // Construct the value used for destroy before invoking its consumers.

        var repair =
            new ImprovingRepair(); // Construct the value used for repair before invoking its consumers.

        Assert.Throws<ArgumentException>(
            () => // Defer the invalid call until the assertion can observe its exception.
                new AdaptiveLargeNeighborhoodSearchOptimizer<int,int>(
                    new ConstantInitial(10),
                    new[] // Build the sequence from the typed elements supplied below.
                    { // List the values in the order expected by the receiving operation.
                        new AdaptiveLargeNeighborhoodDestroyOperator<int,int>(
                            "same",
                            destroy),
                        new AdaptiveLargeNeighborhoodDestroyOperator<int,int>(
                            "same",
                            destroy)
                    }, // Complete the ordered fixture data before the next operation.
                    new[] // Build the sequence from the typed elements supplied below.
                    { // List the values in the order expected by the receiving operation.
                        new AdaptiveLargeNeighborhoodRepairOperator<int,int>(
                            "repair",
                            repair)
                    }, // Complete the ordered fixture data before the next operation.
                    EqualityComparer<int>.Default));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void StableIdCatalogAndTypedFactoryRegistrationAreAvailable()
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "adaptive-large-neighborhood-search-ropke-pisinger-2006", // Supply the expected value from the fixture's contract.
            MetaheuristicAlgorithmIds.AdaptiveLargeNeighborhoodSearch); // Read the observed result to compare against the expectation.

        MetaheuristicCatalogEntry entry =
            MetaheuristicCatalog.GetRequired( // Compute entry from the inputs supplied in the following call.
                MetaheuristicAlgorithmIds.AdaptiveLargeNeighborhoodSearch);

        Assert.True(entry.RequiresComposition);
        Assert.Equal("10.1287/trsc.1050.0135", entry.Doi);

        var configured =
            CreateOptimizer( // Compute configured from the inputs supplied in the following call.
                new CountingDestroy(),
                new ImprovingRepair());

        MetaheuristicFactory.Register(
            MetaheuristicAlgorithmIds.AdaptiveLargeNeighborhoodSearch,
            () => configured,
            replace: true); // Set the replace input explicitly for Register.

        AdaptiveLargeNeighborhoodSearchOptimizer<int,int> created =
            MetaheuristicFactory.Create<AdaptiveLargeNeighborhoodSearchOptimizer<int,int>>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.AdaptiveLargeNeighborhoodSearch);

        Assert.Same(configured, created);
    } // End the scenario after all assertions have been evaluated.

    private static AdaptiveLargeNeighborhoodSearchOptimizer<int,int>
        CreateOptimizer(
            CountingDestroy destroy,
            ImprovingRepair repair) =>
        new( // Assemble the target-typed result using the ordered inputs below.
            new ConstantInitial(10),
            new[] // Build the sequence from the typed elements supplied below.
            { // List the values in the order expected by the receiving operation.
                new AdaptiveLargeNeighborhoodDestroyOperator<int,int>(
                    "destroy",
                    destroy)
            }, // Complete the ordered fixture data before the next operation.
            new[] // Build the sequence from the typed elements supplied below.
            { // List the values in the order expected by the receiving operation.
                new AdaptiveLargeNeighborhoodRepairOperator<int,int>(
                    "repair",
                    repair)
            }, // Complete the ordered fixture data before the next operation.
            EqualityComparer<int>.Default);

    private static OptimizationResult<int> RunSeeded()
    { // Prepare the local state needed to produce the result of RunSeeded.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new AdaptiveLargeNeighborhoodSearchOptimizer<int,int>( // Construct the value used for optimizer before invoking its consumers.
                new ConstantInitial(20),
                new[] // Build the sequence from the typed elements supplied below.
                { // List the values in the order expected by the receiving operation.
                    new AdaptiveLargeNeighborhoodDestroyOperator<int,int>(
                        "d1",
                        new RandomDestroy(0)),
                    new AdaptiveLargeNeighborhoodDestroyOperator<int,int>(
                        "d2",
                        new RandomDestroy(1))
                }, // Complete the ordered fixture data before the next operation.
                new[] // Build the sequence from the typed elements supplied below.
                { // List the values in the order expected by the receiving operation.
                    new AdaptiveLargeNeighborhoodRepairOperator<int,int>(
                        "r1",
                        new RandomRepair(0)),
                    new AdaptiveLargeNeighborhoodRepairOperator<int,int>(
                        "r2",
                        new RandomRepair(1))
                }, // Complete the ordered fixture data before the next operation.
                EqualityComparer<int>.Default);

        return optimizer.Optimize( // Return the result of the operation configured by the following arguments.
            new MinProblem(),
            new AdaptiveLargeNeighborhoodSearchParameters
            { // Supply the configuration values before the constructed object is used.
                DestructionSize = 2, // Set the constructed object's destruction size before using it.
                MaximumIterations = 12, // Bound the number of search updates this fixture can run.
                SegmentLength = 4, // Set the constructed object's segment length before using it.
                InitialTemperature = 2.0, // Set the constructed object's initial temperature before using it.
                CoolingRate = 0.99 // Set the constructed object's cooling rate before using it.
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
            new OptimizationOptions { Seed = 20260822UL }, // Control the input random stream so repeated runs can be compared.
            cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.
    } // End RunSeeded after resolving its result or failure path.

    private sealed class MinProblem : IOptimizationProblem<int>
    { // Keep scenario setup and checks for MinProblem together.
        public OptimizationSense Sense =>
            OptimizationSense.Minimize;

        public double Evaluate(int solution) =>
            solution;
    } // End the fixture scope for MinProblem.

    private sealed class ConstantInitial :
        INeighborhoodSearchInitialSolutionGenerator<int>
    { // Keep scenario setup and checks for ConstantInitial together.
        private readonly int _value;

        public ConstantInitial(int value)
        { // Establish the initial state of ConstantInitial.
            _value = value;
        } // Complete ConstantInitial construction after its initialization steps.

        public int Create(
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            _value;
    } // End the fixture scope for ConstantInitial.

    private sealed class CountingDestroy :
        ILargeNeighborhoodDestroyOperator<int,int>
    { // Keep scenario setup and checks for CountingDestroy together.
        public int Calls { get; private set; }

        public int Destroy(
            ref int partialSolution, // Permit the fixture to mutate the partial integer candidate during construction.
            int destructionSize, // Use the caller's destruction size to scope this operation.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Prepare the local state needed to produce the result of Destroy.
            Calls++;
            partialSolution -= destructionSize;
            return destructionSize; // Pass the resulting destruction size back to the caller.
        } // End Destroy after resolving its result or failure path.
    } // End the fixture scope for CountingDestroy.

    private sealed class ImprovingRepair :
        ILargeNeighborhoodRepairOperator<int,int>
    { // Keep scenario setup and checks for ImprovingRepair together.
        public int Calls { get; private set; }

        public void Repair(
            ref int partialSolution, // Permit the fixture to mutate the partial integer candidate during construction.
            in int removedComponents,
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Apply the proposed operation to the supplied candidate or state.
            Calls++;
            partialSolution += removedComponents - 1;
        } // End the update before the surrounding search consumes the resulting state.
    } // End the fixture scope for ImprovingRepair.

    private sealed class RandomDestroy :
        ILargeNeighborhoodDestroyOperator<int,int>
    { // Keep scenario setup and checks for RandomDestroy together.
        private readonly int _bias;

        public RandomDestroy(int bias)
        { // Establish the initial state of RandomDestroy.
            _bias = bias;
        } // Complete RandomDestroy construction after its initialization steps.

        public int Destroy(
            ref int partialSolution, // Permit the fixture to mutate the partial integer candidate during construction.
            int destructionSize, // Use the caller's destruction size to scope this operation.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Prepare the local state needed to produce the result of Destroy.
            int removed =
                destructionSize +
                _bias +
                random.NextInt32(0, 2);

            partialSolution -= removed;
            return removed; // Pass the resulting removed back to the caller.
        } // End Destroy after resolving its result or failure path.
    } // End the fixture scope for RandomDestroy.

    private sealed class RandomRepair :
        ILargeNeighborhoodRepairOperator<int,int>
    { // Keep scenario setup and checks for RandomRepair together.
        private readonly int _bias;

        public RandomRepair(int bias)
        { // Establish the initial state of RandomRepair.
            _bias = bias;
        } // Complete RandomRepair construction after its initialization steps.

        public void Repair(
            ref int partialSolution, // Permit the fixture to mutate the partial integer candidate during construction.
            in int removedComponents,
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Apply the proposed operation to the supplied candidate or state.
            partialSolution +=
                removedComponents -
                _bias -
                random.NextInt32(0, 2);
        } // End the update before the surrounding search consumes the resulting state.
    } // End the fixture scope for RandomRepair.

    private sealed class CountingRandomSource : IRandomSource
    { // Keep scenario setup and checks for CountingRandomSource together.
        private readonly double _nextDouble;

        public CountingRandomSource(double nextDouble)
        { // Establish the initial state of CountingRandomSource.
            if (!double.IsFinite(nextDouble) ||
                nextDouble < 0.0 ||
                nextDouble >= 1.0)
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new ArgumentOutOfRangeException(nameof(nextDouble));
            } // Keep the validation failure inside the guard condition.

            _nextDouble = nextDouble;
        } // Complete CountingRandomSource construction after its initialization steps.

        public ulong Seed => 0UL;
        public int NextDoubleCalls { get; private set; }
        public ulong NextUInt64() => 0UL;

        public double NextDouble()
        { // Prepare the local state needed to produce the result of NextDouble.
            NextDoubleCalls++;
            return _nextDouble; // Pass the resulting next double back to the caller.
        } // End NextDouble after resolving its result or failure path.

        public int NextInt32(int exclusiveMax)
        { // Prepare the local state needed to produce the result of NextInt32.
            if (exclusiveMax <= 0)
                throw new ArgumentOutOfRangeException(nameof(exclusiveMax));

            return 0;
        } // End NextInt32 after resolving its result or failure path.

        public int NextInt32(
            int inclusiveMin,
            int exclusiveMax)
        { // Prepare the local state needed to produce the result of NextInt32.
            if (inclusiveMin >= exclusiveMax)
                throw new ArgumentOutOfRangeException(nameof(exclusiveMax));

            return inclusiveMin; // Pass the resulting inclusive min back to the caller.
        } // End NextInt32 after resolving its result or failure path.

        public void Fill(Span<byte> buffer)
        { // Limit intermediate state for Fill to the current operation.
            buffer.Clear();
        } // Return control to the caller after Fill completes.
    } // End the fixture scope for CountingRandomSource.
} // End the fixture scope for AdaptiveLargeNeighborhoodSearchTests.
