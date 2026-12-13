using MetaheuristicsPlatform.Algorithms.LargeNeighborhoodSearch; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.Neighborhood; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class LargeNeighborhoodSearchTests
{ // Keep scenario setup and checks for LargeNeighborhoodSearchTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void ImprovingOnlyAcceptanceIsStrictAndSenseSymmetric()
    { // Set up the input and exercise the contract under test.
        var random =
            new CountingRandomSource(0.5);

        var minimizeImproving =
            new LargeNeighborhoodAcceptanceContext(
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                1,
                10.0,
                9.0,
                9.0);

        var minimizeEqual =
            new LargeNeighborhoodAcceptanceContext(
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                1,
                10.0,
                10.0,
                10.0);

        var maximizeImproving =
            new LargeNeighborhoodAcceptanceContext(
                OptimizationSense.Maximize, // Treat higher objective values as preferable.
                1,
                10.0,
                11.0,
                11.0);

        Assert.True(
            ImprovingOnlyLargeNeighborhoodAcceptancePolicy.Instance.ShouldAccept(
                in minimizeImproving,
                random));

        Assert.False(
            ImprovingOnlyLargeNeighborhoodAcceptancePolicy.Instance.ShouldAccept(
                in minimizeEqual,
                random));

        Assert.True(
            ImprovingOnlyLargeNeighborhoodAcceptancePolicy.Instance.ShouldAccept(
                in maximizeImproving,
                random));

        Assert.Equal(
            0,
            random.NextDoubleCalls);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DestroyPrecedesRepairAndImprovingCandidateIsAccepted()
    { // Set up the input and exercise the contract under test.
        var trace =
            new List<string>();

        var optimizer =
            new LargeNeighborhoodSearchOptimizer<int,int>(
                new ConstantInitial(10),
                new RecordingDestroy(trace),
                new ImprovingRepair(trace));

        OptimizationResult<int> result =
            optimizer.Optimize(
                new MinProblem(),
                new LargeNeighborhoodSearchParameters
                {
                    DestructionSize = 2,
                    MaximumIterations = 1
                },
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxEvaluationsStoppingCriterion(100),
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(
            new[] { "destroy:2", "repair:2" },
            trace);

        Assert.Equal(
            9,
            result.BestSolution);

        Assert.Equal(
            2,
            result.Statistics.Evaluations);

        Assert.Equal(
            1,
            result.Statistics.Iterations);

        Assert.Equal(
            "MaximumLargeNeighborhoodSearchIterations",
            result.StopDecision.Criterion);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PartialSolutionIsNeverEvaluated()
    { // Set up the input and exercise the contract under test.
        var optimizer =
            new LargeNeighborhoodSearchOptimizer<int,int>(
                new ConstantInitial(10),
                new SentinelDestroy(),
                new SentinelRepair());

        OptimizationResult<int> result =
            optimizer.Optimize(
                new RejectPartialProblem(),
                new LargeNeighborhoodSearchParameters
                {
                    MaximumIterations = 1
                },
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxEvaluationsStoppingCriterion(100),
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(
            9,
            result.BestSolution);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void EvaluationBudgetStopsBeforeIncompleteCycleIsCounted()
    { // Set up the input and exercise the contract under test.
        var optimizer =
            new LargeNeighborhoodSearchOptimizer<int,int>(
                new ConstantInitial(10),
                new RecordingDestroy(new List<string>()),
                new ImprovingRepair(new List<string>()));

        OptimizationResult<int> result =
            optimizer.Optimize(
                new MinProblem(),
                new LargeNeighborhoodSearchParameters
                {
                    DestructionSize = 2,
                    MaximumIterations = 10
                },
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxEvaluationsStoppingCriterion(2),
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(
            2,
            result.Statistics.Evaluations);

        Assert.Equal(
            0,
            result.Statistics.Iterations);

        Assert.Equal(
            "MaxEvaluations",
            result.StopDecision.Criterion);

        Assert.Equal(
            9,
            result.BestSolution);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void WorseningCandidateIsRejectedWithoutLosingBestSoFar()
    { // Set up the input and exercise the contract under test.
        var optimizer =
            new LargeNeighborhoodSearchOptimizer<int,int>(
                new ConstantInitial(10),
                new RecordingDestroy(new List<string>()),
                new WorseningRepair());

        OptimizationResult<int> result =
            optimizer.Optimize(
                new MinProblem(),
                new LargeNeighborhoodSearchParameters
                {
                    DestructionSize = 2,
                    MaximumIterations = 1
                },
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxEvaluationsStoppingCriterion(100),
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(
            10,
            result.BestSolution);

        Assert.Equal(
            10.0,
            result.BestFitness);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SameSeedProducesSameDestroyRepairTrajectory()
    { // Set up the input and exercise the contract under test.
        OptimizationResult<int> first =
            RunSeeded();

        OptimizationResult<int> second =
            RunSeeded();

        Assert.Equal(
            first.BestFitness,
            second.BestFitness);

        Assert.Equal(
            first.BestSolution,
            second.BestSolution);

        Assert.Equal(
            first.Statistics.Evaluations,
            second.Statistics.Evaluations);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void StableIdCatalogAndTypedFactoryRegistrationAreAvailable()
    { // Set up the input and exercise the contract under test.
        Assert.Equal(
            "large-neighborhood-search-shaw-1998",
            MetaheuristicAlgorithmIds.LargeNeighborhoodSearch);

        MetaheuristicCatalogEntry entry =
            MetaheuristicCatalog.GetRequired(
                MetaheuristicAlgorithmIds.LargeNeighborhoodSearch);

        Assert.True(
            entry.RequiresComposition);

        Assert.Equal(
            "10.1007/3-540-49481-2_30",
            entry.Doi);

        var configured =
            new LargeNeighborhoodSearchOptimizer<int,int>(
                new ConstantInitial(10),
                new RecordingDestroy(new List<string>()),
                new ImprovingRepair(new List<string>()));

        MetaheuristicFactory.Register(
            MetaheuristicAlgorithmIds.LargeNeighborhoodSearch,
            () => configured,
            replace: true);

        LargeNeighborhoodSearchOptimizer<int,int> created =
            MetaheuristicFactory.Create<LargeNeighborhoodSearchOptimizer<int,int>>(
                MetaheuristicAlgorithmIds.LargeNeighborhoodSearch);

        Assert.Same(
            configured,
            created);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void InvalidParametersAreRejected()
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () =>
                new LargeNeighborhoodSearchParameters
                {
                    DestructionSize = 0
                }.Validate());

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () =>
                new LargeNeighborhoodSearchParameters
                {
                    MaximumIterations = 0
                }.Validate());
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationResult<int> RunSeeded()
    {
        var optimizer =
            new LargeNeighborhoodSearchOptimizer<int,int>(
                new ConstantInitial(20),
                new RandomDestroy(),
                new RandomRepair());

        return optimizer.Optimize(
            new MinProblem(),
            new LargeNeighborhoodSearchParameters
            {
                DestructionSize = 3,
                MaximumIterations = 8
            },
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100),
            new OptimizationOptions { Seed = 20260822UL }, // Control the input random stream so repeated runs can be compared.
            cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.
    }

    private sealed class CountingRandomSource : IRandomSource
    { // Keep scenario setup and checks for CountingRandomSource together.
        private readonly double _nextDouble;

        public CountingRandomSource(
            double nextDouble)
        { // Establish the initial state of CountingRandomSource.
            if (!double.IsFinite(nextDouble) ||
                nextDouble < 0.0 ||
                nextDouble >= 1.0)
            {
                throw new ArgumentOutOfRangeException(nameof(nextDouble));
            }

            _nextDouble =
                nextDouble;
        } // Complete CountingRandomSource construction after its initialization steps.

        public ulong Seed =>
            0UL;

        public int NextDoubleCalls { get; private set; }

        public ulong NextUInt64() =>
            0UL;

        public double NextDouble()
        {
            NextDoubleCalls++;

            return _nextDouble;
        }

        public int NextInt32(
            int exclusiveMax)
        {
            if (exclusiveMax <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(exclusiveMax));
            }

            return 0;
        }

        public int NextInt32(
            int inclusiveMin,
            int exclusiveMax)
        {
            if (inclusiveMin >= exclusiveMax)
            {
                throw new ArgumentOutOfRangeException(nameof(exclusiveMax));
            }

            return inclusiveMin;
        }

        public void Fill(
            Span<byte> buffer)
        {
            buffer.Clear();
        }
    } // End the fixture scope for CountingRandomSource.

    private sealed class MinProblem : IOptimizationProblem<int>
    { // Keep scenario setup and checks for MinProblem together.
        public OptimizationSense Sense =>
            OptimizationSense.Minimize;

        public double Evaluate(
            int solution) =>
            solution;
    } // End the fixture scope for MinProblem.

    private sealed class RejectPartialProblem : IOptimizationProblem<int>
    { // Keep scenario setup and checks for RejectPartialProblem together.
        public OptimizationSense Sense =>
            OptimizationSense.Minimize;

        public double Evaluate(
            int solution)
        {
            if (solution < 0)
            {
                throw new InvalidOperationException(
                    "A partial solution was evaluated.");
            }

            return solution;
        }
    } // End the fixture scope for RejectPartialProblem.

    private sealed class ConstantInitial :
        INeighborhoodSearchInitialSolutionGenerator<int>
    { // Keep scenario setup and checks for ConstantInitial together.
        private readonly int _value;

        public ConstantInitial(
            int value)
        { // Establish the initial state of ConstantInitial.
            _value =
                value;
        } // Complete ConstantInitial construction after its initialization steps.

        public int Create(
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) =>
            _value;
    } // End the fixture scope for ConstantInitial.

    private sealed class RecordingDestroy :
        ILargeNeighborhoodDestroyOperator<int,int>
    { // Keep scenario setup and checks for RecordingDestroy together.
        private readonly List<string> _trace;

        public RecordingDestroy(
            List<string> trace)
        { // Establish the initial state of RecordingDestroy.
            _trace =
                trace;
        } // Complete RecordingDestroy construction after its initialization steps.

        public int Destroy(
            ref int partialSolution,
            int destructionSize,
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random)
        {
            _trace.Add(
                $"destroy:{destructionSize}");

            partialSolution -=
                destructionSize;

            return destructionSize;
        }
    } // End the fixture scope for RecordingDestroy.

    private sealed class ImprovingRepair :
        ILargeNeighborhoodRepairOperator<int,int>
    { // Keep scenario setup and checks for ImprovingRepair together.
        private readonly List<string> _trace;

        public ImprovingRepair(
            List<string> trace)
        { // Establish the initial state of ImprovingRepair.
            _trace =
                trace;
        } // Complete ImprovingRepair construction after its initialization steps.

        public void Repair(
            ref int partialSolution,
            in int removedComponents,
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random)
        {
            _trace.Add(
                $"repair:{removedComponents}");

            partialSolution +=
                removedComponents -
                1;
        }
    } // End the fixture scope for ImprovingRepair.

    private sealed class WorseningRepair :
        ILargeNeighborhoodRepairOperator<int,int>
    { // Keep scenario setup and checks for WorseningRepair together.
        public void Repair(
            ref int partialSolution,
            in int removedComponents,
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random)
        {
            partialSolution +=
                removedComponents +
                2;
        }
    } // End the fixture scope for WorseningRepair.

    private sealed class SentinelDestroy :
        ILargeNeighborhoodDestroyOperator<int,int>
    { // Keep scenario setup and checks for SentinelDestroy together.
        public int Destroy(
            ref int partialSolution,
            int destructionSize,
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random)
        {
            partialSolution =
                -999;

            return destructionSize;
        }
    } // End the fixture scope for SentinelDestroy.

    private sealed class SentinelRepair :
        ILargeNeighborhoodRepairOperator<int,int>
    { // Keep scenario setup and checks for SentinelRepair together.
        public void Repair(
            ref int partialSolution,
            in int removedComponents,
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random)
        {
            partialSolution =
                9;
        }
    } // End the fixture scope for SentinelRepair.

    private sealed class RandomDestroy :
        ILargeNeighborhoodDestroyOperator<int,int>
    { // Keep scenario setup and checks for RandomDestroy together.
        public int Destroy(
            ref int partialSolution,
            int destructionSize,
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random)
        {
            int removed =
                destructionSize +
                random.NextInt32(0, 3);

            partialSolution -=
                removed;

            return removed;
        }
    } // End the fixture scope for RandomDestroy.

    private sealed class RandomRepair :
        ILargeNeighborhoodRepairOperator<int,int>
    { // Keep scenario setup and checks for RandomRepair together.
        public void Repair(
            ref int partialSolution,
            in int removedComponents,
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random)
        {
            partialSolution +=
                removedComponents -
                random.NextInt32(0, 2);
        }
    } // End the fixture scope for RandomRepair.
} // End the fixture scope for LargeNeighborhoodSearchTests.
