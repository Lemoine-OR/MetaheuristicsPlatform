using MetaheuristicsPlatform.Algorithms.Acceptance; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Neighborhoods;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using MetaheuristicsPlatform.Trajectory;
using MetaheuristicsPlatform.Trajectory.Acceptance;
using MetaheuristicsPlatform.Trajectory.Moves;

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class DemonBasedAcceptanceTests
{ // Keep scenario setup and checks for DemonBasedAcceptanceTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void MinimizationAcceptsWorseningCandidateWithinCredit()
    { // Set up the input and exercise the contract under test.
        var policy = new DemonAcceptancePolicy(3.0);
        var random = new FixedRandomSource();
        var context = new TrajectoryAcceptanceContext(
            OptimizationSense.Minimize, 1, 10.0, 12.5, 9.0);

        Assert.True(policy.ShouldAccept(in context, random));
        Assert.Equal(0, random.NextDoubleCalls);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void MinimizationRejectsWorseningCandidateBeyondCredit()
    { // Set up the input and exercise the contract under test.
        var policy = new DemonAcceptancePolicy(2.0);
        var context = new TrajectoryAcceptanceContext(
            OptimizationSense.Minimize, 1, 10.0, 12.5, 9.0);

        Assert.False(policy.ShouldAccept(in context, new FixedRandomSource()));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AcceptedImprovementReplenishesCredit()
    { // Set up the input and exercise the contract under test.
        var policy = new DemonAcceptancePolicy(2.0);
        var step = new TrajectoryStepResult(
            true, true, true, false,
            10.0, 7.0, 7.0,
            TrajectoryTransitionQuality.Improving);

        policy.CompleteTransition(OptimizationSense.Minimize, in step);

        Assert.Equal(5.0, policy.Credit);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AcceptedWorseningMoveSpendsCredit()
    { // Set up the input and exercise the contract under test.
        var policy = new DemonAcceptancePolicy(5.0);
        var step = new TrajectoryStepResult(
            true, true, true, false,
            10.0, 13.0, 13.0,
            TrajectoryTransitionQuality.Worsening);

        policy.CompleteTransition(OptimizationSense.Minimize, in step);

        Assert.Equal(2.0, policy.Credit);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void RejectedCandidateLeavesCreditUnchanged()
    { // Set up the input and exercise the contract under test.
        var policy = new DemonAcceptancePolicy(2.0);
        var step = new TrajectoryStepResult(
            false, true, false, false,
            10.0, 13.0, 10.0,
            TrajectoryTransitionQuality.Worsening);

        policy.CompleteTransition(OptimizationSense.Minimize, in step);

        Assert.Equal(2.0, policy.Credit);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AcceptedMovesPreserveMinimizationEnergyInvariant()
    { // Set up the input and exercise the contract under test.
        var policy = new DemonAcceptancePolicy(4.0);
        const double initialTotal = 10.0 + 4.0;

        var improve = new TrajectoryStepResult(
            true, true, true, false,
            10.0, 8.0, 8.0,
            TrajectoryTransitionQuality.Improving);
        policy.CompleteTransition(OptimizationSense.Minimize, in improve);
        Assert.Equal(initialTotal, 8.0 + policy.Credit, 12);

        var worsen = new TrajectoryStepResult(
            true, true, true, false,
            8.0, 11.0, 11.0,
            TrajectoryTransitionQuality.Worsening);
        policy.CompleteTransition(OptimizationSense.Minimize, in worsen);
        Assert.Equal(initialTotal, 11.0 + policy.Credit, 12);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void MaximizationMirrorsDemonEnergyOrientation()
    { // Set up the input and exercise the contract under test.
        var policy = new DemonAcceptancePolicy(3.0);
        var accept = new TrajectoryAcceptanceContext(
            OptimizationSense.Maximize, 1, 10.0, 8.0, 12.0);
        var reject = new TrajectoryAcceptanceContext(
            OptimizationSense.Maximize, 1, 10.0, 6.0, 12.0);

        Assert.True(policy.ShouldAccept(in accept, new FixedRandomSource()));
        Assert.False(policy.ShouldAccept(in reject, new FixedRandomSource()));

        var step = new TrajectoryStepResult(
            true, true, true, false,
            10.0, 8.0, 8.0,
            TrajectoryTransitionQuality.Worsening);
        policy.CompleteTransition(OptimizationSense.Maximize, in step);
        Assert.Equal(1.0, policy.Credit);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AcceptedMovesPreserveMaximizationEnergyInvariant()
    { // Set up the input and exercise the contract under test.
        var policy = new DemonAcceptancePolicy(4.0);
        const double initialTotal = -10.0 + 4.0;

        var improve = new TrajectoryStepResult(
            true, true, true, false,
            10.0, 12.0, 12.0,
            TrajectoryTransitionQuality.Improving);
        policy.CompleteTransition(OptimizationSense.Maximize, in improve);
        Assert.Equal(initialTotal, -12.0 + policy.Credit, 12);

        var worsen = new TrajectoryStepResult(
            true, true, true, false,
            12.0, 9.0, 9.0,
            TrajectoryTransitionQuality.Worsening);
        policy.CompleteTransition(OptimizationSense.Maximize, in worsen);
        Assert.Equal(initialTotal, -9.0 + policy.Credit, 12);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ZeroInitialCreditStillAcceptsImprovementsAndAccumulatesBudget()
    { // Set up the input and exercise the contract under test.
        var policy = new DemonAcceptancePolicy(0.0);
        var context = new TrajectoryAcceptanceContext(
            OptimizationSense.Minimize, 1, 10.0, 7.0, 7.0);

        Assert.True(policy.ShouldAccept(in context, new FixedRandomSource()));

        var step = new TrajectoryStepResult(
            true, true, true, false,
            10.0, 7.0, 7.0,
            TrajectoryTransitionQuality.Improving);
        policy.CompleteTransition(OptimizationSense.Minimize, in step);
        Assert.Equal(3.0, policy.Credit);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ExactDeltaRejectionDoesNotApplyMove()
    { // Set up the input and exercise the contract under test.
        var op = new CountingIntMoveOperator();
        var algorithm = new DemonBasedAcceptanceOptimizer<int,int,int>(
            new ConstantInitial(0),
            new ConstantMove(+10),
            op,
            new IntDelta());

        var result = algorithm.Optimize(
            new MinProblem(),
            new DemonAcceptanceParameters { InitialCredit = 1.0 },
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(2),
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(0, result.BestSolution);
        Assert.Equal(0, op.ApplyCalls);
        Assert.Equal(0, op.UndoCalls);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void StableIdAndCatalogExposeDemonBasedAcceptance()
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "demon-based-acceptance-talbi-2009", // Supply the expected value from the fixture's contract.
            MetaheuristicAlgorithmIds.DemonBasedAcceptance); // Read the observed result to compare against the expectation.

        var entry = MetaheuristicCatalog.GetRequired(
            MetaheuristicAlgorithmIds.DemonBasedAcceptance);

        Assert.True(entry.RequiresComposition);
        Assert.Equal("10.1002/9780470496916.ch2", entry.Doi);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void InvalidCreditIsRejected()
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new DemonAcceptanceParameters { InitialCredit = -1.0 }.Validate());
        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new DemonAcceptanceParameters { InitialCredit = double.NaN }.Validate());
        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new DemonAcceptancePolicy(-0.1));
    } // End the scenario after all assertions have been evaluated.

    private sealed class MinProblem : IOptimizationProblem<int>
    { // Keep scenario setup and checks for MinProblem together.
        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.
        public double Evaluate(int solution) => solution;
    } // End the fixture scope for MinProblem.

    private sealed class ConstantInitial : IAcceptanceTrajectoryInitialSolutionGenerator<int>
    { // Keep scenario setup and checks for ConstantInitial together.
        private readonly int _value;
        public ConstantInitial(int value) => _value = value;
        public int Create(IOptimizationProblem<int> problem, IRandomSource random) => _value;
    } // End the fixture scope for ConstantInitial.

    private sealed class ConstantMove : IStochasticNeighborhood<int,int>
    { // Keep scenario setup and checks for ConstantMove together.
        private readonly int _move;
        public ConstantMove(int move) => _move = move;

        public bool TrySampleMove(in int solution, IRandomSource random, out int move)
        {
            move = _move;
            return true;
        }
    } // End the fixture scope for ConstantMove.

    private sealed class CountingIntMoveOperator : IReversibleMoveOperator<int,int,int>
    { // Keep scenario setup and checks for CountingIntMoveOperator together.
        public int ApplyCalls { get; private set; }
        public int UndoCalls { get; private set; }

        public int CaptureUndo(in int solution, in int move) => solution;

        public void Apply(ref int solution, in int move)
        {
            ApplyCalls++;
            solution += move;
        }

        public void Undo(ref int solution, in int move, in int undo)
        {
            UndoCalls++;
            solution = undo;
        }
    } // End the fixture scope for CountingIntMoveOperator.

    private sealed class IntDelta : IMoveObjectiveDeltaEvaluator<int,int>
    { // Keep scenario setup and checks for IntDelta together.
        public bool TryEvaluateCandidateObjective(
            in int solution,
            double currentObjective,
            in int move,
            out double candidateObjective)
        {
            candidateObjective = solution + move;
            return true;
        }
    } // End the fixture scope for IntDelta.

    private sealed class FixedRandomSource : IRandomSource
    { // Keep scenario setup and checks for FixedRandomSource together.
        public ulong Seed => 1UL;
        public int NextDoubleCalls { get; private set; }

        public ulong NextUInt64() => 0UL;
        public double NextDouble()
        {
            NextDoubleCalls++;
            return 0.0;
        }

        public int NextInt32(int exclusiveMax) => 0;
        public int NextInt32(int inclusiveMin, int exclusiveMax) => inclusiveMin;
        public void Fill(Span<byte> buffer) => buffer.Clear();
    } // End the fixture scope for FixedRandomSource.
} // End the fixture scope for DemonBasedAcceptanceTests.
