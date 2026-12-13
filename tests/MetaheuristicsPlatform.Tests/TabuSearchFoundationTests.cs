using MetaheuristicsPlatform.Algorithms.TS; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Neighborhoods;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using MetaheuristicsPlatform.Trajectory.Moves;

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class TabuSearchFoundationTests
{ // Keep scenario setup and checks for TabuSearchFoundationTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void ExpirationMemoryHonorsInclusiveTenureBoundary()
    { // Set up the input and exercise the contract under test.
        var memory = new ExpirationTabuMemory<int>();
        int attribute = 7;
        memory.Register(in attribute, tabuUntilIteration: 3);

        Assert.True(memory.IsTabu(in attribute, iteration: 1));
        Assert.True(memory.IsTabu(in attribute, iteration: 3));

        memory.Advance(iteration: 4);
        Assert.False(memory.IsTabu(in attribute, iteration: 4));
        Assert.Equal(0, memory.Count);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ExpirationMemoryCleansNonMonotonicVaryingTenuresInExpirationOrder()
    { // Set up the input and exercise the contract under test.
        var memory = new ExpirationTabuMemory<int>();
        int longLived = 1;
        int shortLived = 2;

        memory.Register(in longLived, tabuUntilIteration: 10);
        memory.Register(in shortLived, tabuUntilIteration: 5);

        memory.Advance(iteration: 6);

        Assert.True(memory.IsTabu(in longLived, iteration: 6));
        Assert.False(memory.IsTabu(in shortLived, iteration: 6));
        Assert.Equal(1, memory.Count);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ExpirationMemoryIgnoresStalePriorityRecordAfterReregistration()
    { // Set up the input and exercise the contract under test.
        var memory = new ExpirationTabuMemory<int>();
        int attribute = 5;
        memory.Register(in attribute, tabuUntilIteration: 2);
        memory.Register(in attribute, tabuUntilIteration: 5);

        memory.Advance(iteration: 3);

        Assert.True(memory.IsTabu(in attribute, iteration: 3));
        Assert.Equal(1, memory.Count);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void BestSoFarAspirationUsesOptimizationSense()
    { // Set up the input and exercise the contract under test.
        var criterion = new BestSoFarAspirationCriterion();
        var minimize = new TabuAspirationContext(1, 1, 10.0, 5.0, 4.0);
        var maximize = new TabuAspirationContext(1, 1, 10.0, 15.0, 16.0);

        Assert.True(criterion.IsAspirational(in minimize, OptimizationSense.Minimize));
        Assert.True(criterion.IsAspirational(in maximize, OptimizationSense.Maximize));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void NoAspirationEnablesPreEvaluationTabuRejection()
    { // Set up the input and exercise the contract under test.
        var criterion = new NoTabuAspirationCriterion();
        Assert.False(criterion.RequiresCandidateObjective);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void FixedTenureReturnsConfiguredValue()
    { // Set up the input and exercise the contract under test.
        var policy = new FixedTabuTenurePolicy(9);
        var context = new TabuTenureContext(1, 3.0, 2.0, 2.0, 2, 0, 0);
        var random = new Xoshiro256StarStarRandomSource(123UL);

        Assert.Equal(9, policy.GetTenure(in context, random));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void UniformRandomTenureStaysInsideInclusiveBounds()
    { // Set up the input and exercise the contract under test.
        var policy = new UniformRandomTabuTenurePolicy(3, 6);
        var context = new TabuTenureContext(1, 3.0, 2.0, 2.0, 2, 0, 0);
        var random = new Xoshiro256StarStarRandomSource(123UL);

        for (int i = 0; i < 100; i++)
        { // Process the current item selected by the i index.
            int tenure = policy.GetTenure(in context, random);
            Assert.InRange(tenure, 3, 6);
        } // Finish the current indexed update before advancing i.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ParametersRejectInvalidTenures()
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new TabuSearchParameters { FixedTabuTenure = 0 }.Validate());

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new TabuSearchParameters
            { // Supply the configuration values before the constructed object is used.
                RandomTenureMinimum = 5,
                RandomTenureMaximum = 4
            }.Validate());
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ExactDeltaPathAppliesOnlySelectedMove()
    { // Set up the input and exercise the contract under test.
        var moveOperator = new CountingMoveOperator();
        var optimizer = CreateOptimizer(
            moveOperator,
            deltaEvaluator: new QuadraticDeltaEvaluator(),
            memoryFactory: null);

        OptimizationResult<int> result = optimizer.Optimize(
            new QuadraticProblem(target: 2),
            new TabuSearchParameters { FixedTabuTenure = 2 },
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxIterationsStoppingCriterion(1),
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(1, moveOperator.ApplyCount);
        Assert.Equal(0, moveOperator.UndoCount);
        Assert.Equal(1, result.Statistics.Iterations); // Check how many iterations the run actually completed.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void EvaluationBudgetStopsInsideNeighborhoodScanWithoutOvershoot()
    { // Set up the input and exercise the contract under test.
        var moveOperator = new CountingMoveOperator();
        var optimizer = CreateOptimizer(
            moveOperator,
            deltaEvaluator: new QuadraticDeltaEvaluator(),
            memoryFactory: null);

        OptimizationResult<int> result = optimizer.Optimize(
            new QuadraticProblem(target: 2),
            new TabuSearchParameters { FixedTabuTenure = 2 },
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(2),
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal("MaxEvaluations", result.StopDecision.Criterion);
        Assert.Equal(2, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
        Assert.Equal(0, result.Statistics.Iterations); // Check how many iterations the run actually completed.
        Assert.Equal(0, moveOperator.ApplyCount);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void FullEvaluationPathUsesApplyUndoForCandidatesThenAppliesWinnerOnce()
    { // Set up the input and exercise the contract under test.
        var moveOperator = new CountingMoveOperator();
        var optimizer = CreateOptimizer(
            moveOperator,
            deltaEvaluator: null,
            memoryFactory: null);

        OptimizationResult<int> result = optimizer.Optimize(
            new QuadraticProblem(target: 2),
            new TabuSearchParameters { FixedTabuTenure = 2 },
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxIterationsStoppingCriterion(1),
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(3, moveOperator.ApplyCount);
        Assert.Equal(2, moveOperator.UndoCount);
        Assert.Equal(3, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void BestAdmissibleSelectionCanMoveThroughWorseningSolution()
    { // Set up the input and exercise the contract under test.
        var optimizer = CreateOptimizer(
            new CountingMoveOperator(),
            deltaEvaluator: new LandscapeDeltaEvaluator(),
            memoryFactory: null,
            initialValue: 1);

        OptimizationResult<int> result = optimizer.Optimize(
            new LandscapeProblem(),
            new TabuSearchParameters { FixedTabuTenure = 2 },
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxIterationsStoppingCriterion(2),
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(-1.0, result.BestFitness, precision: 12);
        Assert.Equal(3, result.BestSolution);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void BestSoFarAspirationReleasesImprovingTabuCandidate()
    { // Set up the input and exercise the contract under test.
        var optimizer = CreateOptimizer(
            new CountingMoveOperator(),
            deltaEvaluator: new QuadraticDeltaEvaluator(),
            memoryFactory: _ => new AlwaysTabuMemory<int>());

        OptimizationResult<int> result = optimizer.Optimize(
            new QuadraticProblem(target: 2),
            new TabuSearchParameters
            { // Supply the configuration values before the constructed object is used.
                FixedTabuTenure = 2,
                AspirationCriterionKind = TabuAspirationCriterionKind.BestSoFar
            },
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxIterationsStoppingCriterion(1),
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.True(result.BestFitness < 4.0);
        Assert.Equal(1, result.Statistics.Iterations); // Check how many iterations the run actually completed.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DisabledAspirationSkipsObjectiveEvaluationForTabuCandidate()
    { // Set up the input and exercise the contract under test.
        var optimizer = CreateOptimizer(
            new CountingMoveOperator(),
            deltaEvaluator: new QuadraticDeltaEvaluator(),
            memoryFactory: _ => new AlwaysTabuMemory<int>());

        OptimizationResult<int> result = optimizer.Optimize(
            new QuadraticProblem(target: 2),
            new TabuSearchParameters
            { // Supply the configuration values before the constructed object is used.
                FixedTabuTenure = 2,
                AspirationCriterionKind = TabuAspirationCriterionKind.None
            },
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxIterationsStoppingCriterion(10),
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal("NoAdmissibleMove", result.StopDecision.Criterion);
        Assert.Equal(1, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SearchReachesBestAlongSimpleLine()
    { // Set up the input and exercise the contract under test.
        var optimizer = CreateOptimizer(
            new CountingMoveOperator(),
            deltaEvaluator: new QuadraticDeltaEvaluator(target: 3),
            memoryFactory: null);

        OptimizationResult<int> result = optimizer.Optimize(
            new QuadraticProblem(target: 3),
            new TabuSearchParameters { FixedTabuTenure = 2 },
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxIterationsStoppingCriterion(3),
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(0.0, result.BestFitness, precision: 12);
        Assert.Equal(3, result.BestSolution);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DescriptorClassifiesTabuSearchAsMemoryBasedTrajectoryMethod()
    { // Set up the input and exercise the contract under test.
        var optimizer = CreateOptimizer(
            new CountingMoveOperator(),
            deltaEvaluator: new QuadraticDeltaEvaluator(),
            memoryFactory: null);

        Assert.Equal("tabu-search-glover", optimizer.Descriptor.Id);
        Assert.True((optimizer.Descriptor.Mechanisms &
                     MetaheuristicsPlatform.Classification.MetaheuristicMechanism.MemoryBased) != 0);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void CatalogExposesStableTabuSearchId()
    { // Set up the input and exercise the contract under test.
        var entry = MetaheuristicCatalog.GetRequired(MetaheuristicAlgorithmIds.TabuSearch);
        Assert.Equal("tabu-search-glover", entry.Id);
        Assert.True(entry.RequiresComposition);
    } // End the scenario after all assertions have been evaluated.

    private static TabuSearchOptimizer<int, StepMove, int, int, LineEnumerator>
        CreateOptimizer(
            CountingMoveOperator moveOperator,
            IMoveObjectiveDeltaEvaluator<int, StepMove>? deltaEvaluator,
            Func<int, ITabuMemory<int>>? memoryFactory,
            int initialValue = 0) =>
        new(
            new DelegateTabuSearchInitialSolutionGenerator<int>((_, _) => initialValue),
            new LineNeighborhood(),
            moveOperator,
            new LineAttributeProvider(),
            deltaEvaluator,
            memoryFactory: memoryFactory);

    private readonly struct StepMove
    { // Keep scenario setup and checks for StepMove together.
        public StepMove(int delta) => Delta = delta;
        public int Delta { get; }
    } // End the fixture scope for StepMove.

    private struct LineEnumerator : INeighborhoodEnumerator<StepMove>
    { // Keep scenario setup and checks for LineEnumerator together.
        private int _index;

        public bool MoveNext(out StepMove move)
        {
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
        }
    } // End the fixture scope for LineEnumerator.

    private sealed class LineNeighborhood :
        IEnumeratedNeighborhood<int, StepMove, LineEnumerator>
    { // Keep scenario setup and checks for LineNeighborhood together.
        public LineEnumerator GetEnumerator(in int solution) => new();
    } // End the fixture scope for LineNeighborhood.

    private sealed class CountingMoveOperator :
        IReversibleMoveOperator<int, StepMove, int>
    { // Keep scenario setup and checks for CountingMoveOperator together.
        public int ApplyCount { get; private set; }
        public int UndoCount { get; private set; }

        public int CaptureUndo(in int solution, in StepMove move) => solution;

        public void Apply(ref int solution, in StepMove move)
        {
            ApplyCount++;
            solution += move.Delta;
        }

        public void Undo(ref int solution, in StepMove move, in int undo)
        {
            UndoCount++;
            solution = undo;
        }
    } // End the fixture scope for CountingMoveOperator.

    private sealed class LineAttributeProvider :
        ITabuAttributeProvider<int, StepMove, int>
    { // Keep scenario setup and checks for LineAttributeProvider together.
        public int GetCandidateAttribute(in int solution, in StepMove move) =>
            solution + move.Delta;

        public int GetAttributeToForbid(in int solution, in StepMove move) =>
            solution;
    } // End the fixture scope for LineAttributeProvider.

    private sealed class QuadraticProblem : IOptimizationProblem<int>
    { // Keep scenario setup and checks for QuadraticProblem together.
        private readonly int _target;
        public QuadraticProblem(int target) => _target = target;
        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.
        public double Evaluate(int solution) =>
            (solution - _target) * (double)(solution - _target);
    } // End the fixture scope for QuadraticProblem.

    private sealed class QuadraticDeltaEvaluator :
        IMoveObjectiveDeltaEvaluator<int, StepMove>
    { // Keep scenario setup and checks for QuadraticDeltaEvaluator together.
        private readonly int _target;

        public QuadraticDeltaEvaluator(int target = 2) => _target = target;

        public bool TryEvaluateCandidateObjective(
            in int solution,
            double currentObjective,
            in StepMove move,
            out double candidateObjective)
        {
            int candidate = solution + move.Delta;
            candidateObjective = (candidate - _target) * (double)(candidate - _target);
            return true;
        }
    } // End the fixture scope for QuadraticDeltaEvaluator.

    private sealed class LandscapeProblem : IOptimizationProblem<int>
    { // Keep scenario setup and checks for LandscapeProblem together.
        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.
        public double Evaluate(int solution) => Landscape(solution);
        public static double Landscape(int x) => x switch
        {
            -1 => 4.0,
            0 => 3.0,
            1 => 0.0,
            2 => 2.0,
            3 => -1.0,
            _ => 10.0 + Math.Abs(x)
        };
    } // End the fixture scope for LandscapeProblem.

    private sealed class LandscapeDeltaEvaluator :
        IMoveObjectiveDeltaEvaluator<int, StepMove>
    { // Keep scenario setup and checks for LandscapeDeltaEvaluator together.
        public bool TryEvaluateCandidateObjective(
            in int solution,
            double currentObjective,
            in StepMove move,
            out double candidateObjective)
        {
            candidateObjective = LandscapeProblem.Landscape(solution + move.Delta);
            return true;
        }
    } // End the fixture scope for LandscapeDeltaEvaluator.

    private sealed class AlwaysTabuMemory<T> : ITabuMemory<T>
        where T : notnull
    { // Keep scenario setup and checks for AlwaysTabuMemory together.
        public int Count => 1;
        public void Advance(long iteration) { }
        public bool IsTabu(in T attribute, long iteration) => true;
        public void Register(in T attribute, long tabuUntilIteration) { }
    } // End the fixture scope for AlwaysTabuMemory.
} // End the fixture scope for TabuSearchFoundationTests.
