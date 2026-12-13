using MetaheuristicsPlatform.Algorithms.Acceptance; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Neighborhoods; // Use the shared neighborhood definition and candidate enumeration contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using MetaheuristicsPlatform.Trajectory.Acceptance; // Bring the MetaheuristicsPlatform.Trajectory.Acceptance contracts into scope for this file.
using MetaheuristicsPlatform.Trajectory.Moves; // Use the platform contracts for proposing, evaluating, and applying moves.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class LateAcceptanceHillClimbingTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for LateAcceptanceHillClimbingTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void MinimizationAcceptsWorseningCandidateThatImprovesHistoryReference()
    { // Set up the input and exercise the contract under test.
        var policy = new LateAcceptancePolicy(2, 10.0);
        var random = new FixedRandomSource();
        var context = new TrajectoryAcceptanceContext(
            OptimizationSense.Minimize, 1, 8.0, 9.0, 7.0); // Read the minimize value for TrajectoryAcceptanceContext.

        Assert.True(policy.ShouldAccept(in context, random)); // Require the predicate for this scenario to hold.
        Assert.Equal(0, random.NextDoubleCalls); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void FinalFormAlsoAcceptsCandidateThatIsNotWorseThanCurrent()
    { // Set up the input and exercise the contract under test.
        var policy = new LateAcceptancePolicy(1, 5.0);
        policy.CompleteTransition(OptimizationSense.Minimize, 5.0);

        var context = new TrajectoryAcceptanceContext(
            OptimizationSense.Minimize, 2, 10.0, 9.0, 5.0); // Read the minimize value for TrajectoryAcceptanceContext.

        Assert.True(policy.ShouldAccept(in context, new FixedRandomSource())); // Require the predicate for this scenario to hold.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void CandidateWorseThanCurrentAndHistoryIsRejected()
    { // Set up the input and exercise the contract under test.
        var policy = new LateAcceptancePolicy(3, 10.0);
        var context = new TrajectoryAcceptanceContext(
            OptimizationSense.Minimize, 1, 9.0, 11.0, 8.0); // Read the minimize value for TrajectoryAcceptanceContext.

        Assert.False(policy.ShouldAccept(in context, new FixedRandomSource())); // Require the predicate for this rejection case to be false.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void HistoryEntriesImproveMonotonically()
    { // Set up the input and exercise the contract under test.
        var policy = new LateAcceptancePolicy(1, 10.0);

        policy.CompleteTransition(OptimizationSense.Minimize, 12.0);
        Assert.Equal(10.0, policy.CurrentReference); // Compare the observed result with the fixture's expectation.

        policy.CompleteTransition(OptimizationSense.Minimize, 8.0);
        Assert.Equal(8.0, policy.CurrentReference); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void MaximizationMirrorsLateAcceptanceRule()
    { // Set up the input and exercise the contract under test.
        var policy = new LateAcceptancePolicy(2, 10.0);
        var context = new TrajectoryAcceptanceContext(
            OptimizationSense.Maximize, 1, 12.0, 11.0, 14.0); // Read the maximize value for TrajectoryAcceptanceContext.

        Assert.True(policy.ShouldAccept(in context, new FixedRandomSource())); // Require the predicate for this scenario to hold.

        var rejected = new TrajectoryAcceptanceContext(
            OptimizationSense.Maximize, 2, 12.0, 9.0, 14.0); // Read the maximize value for TrajectoryAcceptanceContext.

        Assert.False(policy.ShouldAccept(in rejected, new FixedRandomSource())); // Require the predicate for this rejection case to be false.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void HistoryLengthOneReducesAcceptanceToHillClimbing()
    { // Set up the input and exercise the contract under test.
        var policy = new LateAcceptancePolicy(1, 10.0);

        var improving = new TrajectoryAcceptanceContext(
            OptimizationSense.Minimize, 1, 10.0, 9.0, 9.0); // Read the minimize value for TrajectoryAcceptanceContext.
        var worsening = new TrajectoryAcceptanceContext(
            OptimizationSense.Minimize, 1, 10.0, 10.1, 9.0); // Read the minimize value for TrajectoryAcceptanceContext.

        Assert.True(policy.ShouldAccept(in improving, new FixedRandomSource())); // Require the predicate for this scenario to hold.
        Assert.False(policy.ShouldAccept(in worsening, new FixedRandomSource())); // Require the predicate for this rejection case to be false.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ExactDeltaRejectionDoesNotApplyMove()
    { // Set up the input and exercise the contract under test.
        var op = new CountingIntMoveOperator();
        var algorithm = new LateAcceptanceHillClimbingOptimizer<int,int,int>(
            new ConstantInitial(0), // Construct the value consumed as input 1 to LateAcceptanceHillClimbingOptimizer<int,int,int>.
            new ConstantMove(+10), // Construct the value consumed as input 2 to LateAcceptanceHillClimbingOptimizer<int,int,int>.
            op, // Supply op as input 3 to LateAcceptanceHillClimbingOptimizer<int,int,int>.
            new IntDelta()); // Construct the value consumed as input 4 to LateAcceptanceHillClimbingOptimizer<int,int,int>.

        var result = algorithm.Optimize(
            new MinProblem(), // Construct the value consumed as input 1 to Optimize.
            new LateAcceptanceParameters { HistoryLength = 4 }, // Construct the value consumed as input 2 to Optimize.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(2), // Construct the value consumed as input 4 to Optimize.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(0, result.BestSolution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0, op.ApplyCalls); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0, op.UndoCalls); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void StableIdAndCatalogExposeLateAcceptance()
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "late-acceptance-hill-climbing-burke-bykov-2017", // Supply the expected value from the fixture's contract.
            MetaheuristicAlgorithmIds.LateAcceptanceHillClimbing); // Read the observed result to compare against the expectation.

        var entry = MetaheuristicCatalog.GetRequired(
            MetaheuristicAlgorithmIds.LateAcceptanceHillClimbing); // Use MetaheuristicAlgorithmIds's late acceptance hill climbing as an input to GetRequired.

        Assert.True(entry.RequiresComposition); // Require the predicate for this scenario to hold.
        Assert.Equal("10.1016/j.ejor.2016.07.012", entry.Doi); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void InvalidHistoryLengthIsRejected()
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new LateAcceptanceParameters { HistoryLength = 0 }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new LateAcceptancePolicy(0, 1.0));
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
        { // Attempt the operation while keeping an explicit outcome for the caller.
            move = _move; // Set the move for later work on this path.
            return true; // Report that the attempted operation succeeded.
        } // Return the outcome after resolving the method's success and failure paths.
    } // End the fixture scope for ConstantMove.

    private sealed class CountingIntMoveOperator : IReversibleMoveOperator<int,int,int>
    { // Keep scenario setup and checks for CountingIntMoveOperator together.
        public int ApplyCalls { get; private set; }
        public int UndoCalls { get; private set; }

        public int CaptureUndo(in int solution, in int move) => solution;

        public void Apply(ref int solution, in int move)
        { // Apply the proposed operation to the supplied candidate or state.
            ApplyCalls++;
            solution += move; // Accumulate this contribution in the solution representation.
        } // End the update before the surrounding search consumes the resulting state.

        public void Undo(ref int solution, in int move, in int undo)
        { // Limit intermediate state for Undo to the current operation.
            UndoCalls++;
            solution = undo; // Update the solution representation for the current search step.
        } // Return control to the caller after Undo completes.
    } // End the fixture scope for CountingIntMoveOperator.

    private sealed class IntDelta : IMoveObjectiveDeltaEvaluator<int,int>
    { // Keep scenario setup and checks for IntDelta together.
        public bool TryEvaluateCandidateObjective(
            in int solution, // Read the integer fixture state without replacing it.
            double currentObjective, // Receive the objective already associated with the incumbent solution.
            in int move, // Receive the move through the int contract.
            out double candidateObjective) // Use the proposed candidate objective supplied by the caller.
        { // Attempt the operation while keeping an explicit outcome for the caller.
            candidateObjective = solution + move; // Update the proposed candidate objective for the current search step.
            return true; // Report that the attempted operation succeeded.
        } // Return the outcome after resolving the method's success and failure paths.
    } // End the fixture scope for IntDelta.

    private sealed class FixedRandomSource : IRandomSource
    { // Keep scenario setup and checks for FixedRandomSource together.
        public ulong Seed => 1UL;
        public int NextDoubleCalls { get; private set; }

        public ulong NextUInt64() => 0UL;
        public double NextDouble()
        { // Prepare the local state needed to produce the result of NextDouble.
            NextDoubleCalls++;
            return 0.0;
        } // End NextDouble after resolving its result or failure path.

        public int NextInt32(int exclusiveMax) => 0;
        public int NextInt32(int inclusiveMin, int exclusiveMax) => inclusiveMin;
        public void Fill(Span<byte> buffer) => buffer.Clear();
    } // End the fixture scope for FixedRandomSource.
} // End the fixture scope for LateAcceptanceHillClimbingTests.
