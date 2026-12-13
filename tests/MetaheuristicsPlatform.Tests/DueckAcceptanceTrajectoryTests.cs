using MetaheuristicsPlatform.Algorithms.Acceptance; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Neighborhoods; // Use the shared neighborhood definition and candidate enumeration contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using MetaheuristicsPlatform.Trajectory.Acceptance; // Bring the MetaheuristicsPlatform.Trajectory.Acceptance contracts into scope for this file.
using MetaheuristicsPlatform.Trajectory.Moves; // Use the platform contracts for proposing, evaluating, and applying moves.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class DueckAcceptanceTrajectoryTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for DueckAcceptanceTrajectoryTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void GreatDelugeMinimizationUsesAbsoluteWaterLevel() // Verify the scenario for great deluge minimization uses absolute water level.
    { // Set up the input and exercise the contract under test.
        var p = new GreatDelugeAcceptancePolicy(10.0); // Keep the p local to the operation that uses it below.
        var r = new FixedRandomSource(); // Keep the r local to the operation that uses it below.
        var a = new TrajectoryAcceptanceContext(OptimizationSense.Minimize,1,8.0,10.0,7.0); // Keep the a local to the operation that uses it below.
        var b = new TrajectoryAcceptanceContext(OptimizationSense.Minimize,2,8.0,10.0001,7.0); // Keep the b local to the operation that uses it below.

        Assert.True(p.ShouldAccept(in a,r)); // Require the predicate for this scenario to hold.
        Assert.False(p.ShouldAccept(in b,r)); // Require the predicate for this rejection case to be false.
        Assert.Equal(0,r.NextDoubleCalls); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void GreatDelugeMaximizationMirrorsWaterLevel() // Verify the scenario for great deluge maximization mirrors water level.
    { // Set up the input and exercise the contract under test.
        var p = new GreatDelugeAcceptancePolicy(10.0); // Keep the p local to the operation that uses it below.
        var a = new TrajectoryAcceptanceContext(OptimizationSense.Maximize,1,12.0,10.0,14.0); // Keep the a local to the operation that uses it below.
        var b = new TrajectoryAcceptanceContext(OptimizationSense.Maximize,2,12.0,9.9999,14.0); // Keep the b local to the operation that uses it below.

        Assert.True(p.ShouldAccept(in a,new FixedRandomSource())); // Require the predicate for this scenario to hold.
        Assert.False(p.ShouldAccept(in b,new FixedRandomSource())); // Require the predicate for this rejection case to be false.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ClassicalGreatDelugeCanRejectCurrentImprovementAboveAdvancedLevel() // Verify the scenario for classical great deluge can reject current improvement above advanced level.
    { // Set up the input and exercise the contract under test.
        var p = new GreatDelugeAcceptancePolicy(5.0); // Keep the p local to the operation that uses it below.
        var c = new TrajectoryAcceptanceContext(OptimizationSense.Minimize,1,10.0,7.0,6.0); // Keep the c local to the operation that uses it below.
        Assert.False(p.ShouldAccept(in c,new FixedRandomSource())); // Require the predicate for this rejection case to be false.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void GreatDelugeLevelAdvancesLinearlyInBothSenses() // Verify the scenario for great deluge level advances linearly in both senses.
    { // Set up the input and exercise the contract under test.
        var min = new GreatDelugeAcceptancePolicy(10.0); // Keep the min local to the operation that uses it below.
        min.AdvanceLevel(OptimizationSense.Minimize,0.25); // Perform the advance level operation before continuing with this path.
        Assert.Equal(9.75,min.WaterLevel,12); // Compare the observed result with the fixture's expectation.

        var max = new GreatDelugeAcceptancePolicy(10.0); // Keep the max local to the operation that uses it below.
        max.AdvanceLevel(OptimizationSense.Maximize,0.25); // Perform the advance level operation before continuing with this path.
        Assert.Equal(10.25,max.WaterLevel,12); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void RecordToRecordTravelUsesBestRecordNotCurrentSolution() // Verify the scenario for record to record travel uses best record not current solution.
    { // Set up the input and exercise the contract under test.
        var p = new RecordToRecordTravelAcceptancePolicy(2.0); // Keep the p local to the operation that uses it below.
        var a = new TrajectoryAcceptanceContext(OptimizationSense.Minimize,1,20.0,12.0,10.0); // Keep the a local to the operation that uses it below.
        var b = new TrajectoryAcceptanceContext(OptimizationSense.Minimize,2,20.0,12.0001,10.0); // Keep the b local to the operation that uses it below.

        Assert.True(p.ShouldAccept(in a,new FixedRandomSource())); // Require the predicate for this scenario to hold.
        Assert.False(p.ShouldAccept(in b,new FixedRandomSource())); // Require the predicate for this rejection case to be false.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void RecordToRecordTravelMirrorsMaximizationSense() // Verify the scenario for record to record travel mirrors maximization sense.
    { // Set up the input and exercise the contract under test.
        var p = new RecordToRecordTravelAcceptancePolicy(2.0); // Keep the p local to the operation that uses it below.
        var a = new TrajectoryAcceptanceContext(OptimizationSense.Maximize,1,5.0,8.0,10.0); // Keep the a local to the operation that uses it below.
        var b = new TrajectoryAcceptanceContext(OptimizationSense.Maximize,2,5.0,7.9999,10.0); // Keep the b local to the operation that uses it below.

        Assert.True(p.ShouldAccept(in a,new FixedRandomSource())); // Require the predicate for this scenario to hold.
        Assert.False(p.ShouldAccept(in b,new FixedRandomSource())); // Require the predicate for this rejection case to be false.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ZeroRecordDeviationAcceptsOnlyRecordOrBetter() // Verify the scenario for zero record deviation accepts only record or better.
    { // Set up the input and exercise the contract under test.
        var p = new RecordToRecordTravelAcceptancePolicy(0.0); // Keep the p local to the operation that uses it below.
        var a = new TrajectoryAcceptanceContext(OptimizationSense.Minimize,1,10.0,8.0,8.0); // Keep the a local to the operation that uses it below.
        var b = new TrajectoryAcceptanceContext(OptimizationSense.Minimize,2,8.0,8.000001,8.0); // Keep the b local to the operation that uses it below.

        Assert.True(p.ShouldAccept(in a,new FixedRandomSource())); // Require the predicate for this scenario to hold.
        Assert.False(p.ShouldAccept(in b,new FixedRandomSource())); // Require the predicate for this rejection case to be false.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void GreatDelugeExactDeltaRejectsWithoutApplyingMove() // Verify the scenario for great deluge exact delta rejects without applying move.
    { // Set up the input and exercise the contract under test.
        var op = new CountingIntMoveOperator(); // Keep the op local to the operation that uses it below.
        var a = new GreatDelugeOptimizer<int,int,int>( // Keep the a local to the operation that uses it below.
            new ConstantInitial(0),new ConstantMove(+10),op,new IntDelta()); // Construct the value consumed as input 1 to GreatDelugeOptimizer<int,int,int>.

        var result = a.Optimize( // Keep the result local to the operation that uses it below.
            new MinProblem(), // Construct the value consumed as input 1 to Optimize.
            new GreatDelugeParameters { RainSpeed = 0.1 }, // Construct the value consumed as input 2 to Optimize.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(2), // Construct the value consumed as input 4 to Optimize.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(0,result.BestSolution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0,op.ApplyCalls); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0,op.UndoCalls); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void RecordToRecordTravelExactDeltaRejectsOutsideRecordBand() // Verify the scenario for record to record travel exact delta rejects outside record band.
    { // Set up the input and exercise the contract under test.
        var op = new CountingIntMoveOperator(); // Keep the op local to the operation that uses it below.
        var a = new RecordToRecordTravelOptimizer<int,int,int>( // Keep the a local to the operation that uses it below.
            new ConstantInitial(0),new ConstantMove(+10),op,new IntDelta()); // Construct the value consumed as input 1 to RecordToRecordTravelOptimizer<int,int,int>.

        var result = a.Optimize( // Keep the result local to the operation that uses it below.
            new MinProblem(), // Construct the value consumed as input 1 to Optimize.
            new RecordToRecordTravelParameters { Deviation = 1.0 }, // Construct the value consumed as input 2 to Optimize.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(2), // Construct the value consumed as input 4 to Optimize.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(0,result.BestSolution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0,op.ApplyCalls); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void RecordToRecordTravelAcceptsWorseningMoveInsideRecordBand() // Verify the scenario for record to record travel accepts worsening move inside record band.
    { // Set up the input and exercise the contract under test.
        var op = new CountingIntMoveOperator(); // Keep the op local to the operation that uses it below.
        var a = new RecordToRecordTravelOptimizer<int,int,int>( // Keep the a local to the operation that uses it below.
            new ConstantInitial(0),new ConstantMove(+1),op,new IntDelta()); // Construct the value consumed as input 1 to RecordToRecordTravelOptimizer<int,int,int>.

        var result = a.Optimize( // Keep the result local to the operation that uses it below.
            new MinProblem(), // Construct the value consumed as input 1 to Optimize.
            new RecordToRecordTravelParameters { Deviation = 2.0 }, // Construct the value consumed as input 2 to Optimize.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(2), // Construct the value consumed as input 4 to Optimize.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(0,result.BestSolution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1,op.ApplyCalls); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void GreatDelugeDoesNotPromoteRejectedImprovingProbe() // Verify the scenario for great deluge does not promote rejected improving probe.
    { // Set up the input and exercise the contract under test.
        var a = new GreatDelugeOptimizer<int,int,int>( // Keep the a local to the operation that uses it below.
            new ConstantInitial(10), // Construct the value consumed as input 1 to GreatDelugeOptimizer<int,int,int>.
            new SequenceMoves(-1,-1), // Construct the value consumed as input 2 to GreatDelugeOptimizer<int,int,int>.
            new CountingIntMoveOperator(), // Construct the value consumed as input 3 to GreatDelugeOptimizer<int,int,int>.
            new IntDelta()); // Construct the value consumed as input 4 to GreatDelugeOptimizer<int,int,int>.

        var result = a.Optimize( // Keep the result local to the operation that uses it below.
            new MinProblem(), // Construct the value consumed as input 1 to Optimize.
            new GreatDelugeParameters { RainSpeed = 100.0 }, // Construct the value consumed as input 2 to Optimize.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(3), // Construct the value consumed as input 4 to Optimize.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(9,result.BestSolution); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void StableIdsAndCatalogExposeDueckMethods() // Verify the scenario for stable ids and catalog expose dueck methods.
    { // Set up the input and exercise the contract under test.
        Assert.Equal("great-deluge-dueck-1993",MetaheuristicAlgorithmIds.GreatDeluge); // Compare the observed result with the fixture's expectation.
        Assert.Equal("record-to-record-travel-dueck-1993",MetaheuristicAlgorithmIds.RecordToRecordTravel); // Compare the observed result with the fixture's expectation.

        var g = MetaheuristicCatalog.GetRequired(MetaheuristicAlgorithmIds.GreatDeluge); // Keep the g local to the operation that uses it below.
        var r = MetaheuristicCatalog.GetRequired(MetaheuristicAlgorithmIds.RecordToRecordTravel); // Keep the r local to the operation that uses it below.

        Assert.True(g.RequiresComposition); // Require the predicate for this scenario to hold.
        Assert.True(r.RequiresComposition); // Require the predicate for this scenario to hold.
        Assert.Equal("10.1006/jcph.1993.1010",g.Doi); // Compare the observed result with the fixture's expectation.
        Assert.Equal("10.1006/jcph.1993.1010",r.Doi); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void InvalidMethodParametersAreRejected() // Verify the scenario for invalid method parameters are rejected.
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GreatDelugeParameters { RainSpeed = 0.0 }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new RecordToRecordTravelParameters { Deviation = -1.0 }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.
    } // End the scenario after all assertions have been evaluated.

    private sealed class MinProblem : IOptimizationProblem<int> // Provide the IOptimizationProblem<int> contract through MinProblem.
    { // Keep scenario setup and checks for MinProblem together.
        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.
        public double Evaluate(int solution) => solution; // Compute the objective or decision for the state supplied by the caller.
    } // End the fixture scope for MinProblem.

    private sealed class ConstantInitial : IAcceptanceTrajectoryInitialSolutionGenerator<int> // Provide the IAcceptanceTrajectoryInitialSolutionGenerator<int> contract through ConstantInitial.
    { // Keep scenario setup and checks for ConstantInitial together.
        private readonly int _value; // Retain the fixture's value for use across its operations.
        public ConstantInitial(int value) => _value = value; // Initialize the state owned by this ConstantInitial instance.
        public int Create(IOptimizationProblem<int> problem,IRandomSource random) => _value; // Construct the  consumed by the caller.
    } // End the fixture scope for ConstantInitial.

    private sealed class ConstantMove : IStochasticNeighborhood<int,int> // Provide the IStochasticNeighborhood<int,int> contract through ConstantMove.
    { // Keep scenario setup and checks for ConstantMove together.
        private readonly int _move; // Retain the fixture's move for use across its operations.
        public ConstantMove(int move) => _move = move; // Initialize the state owned by this ConstantMove instance.
        public bool TrySampleMove(in int solution,IRandomSource random,out int move) // Attempt sample move and expose the outcome to the caller.
        { // Attempt the operation while keeping an explicit outcome for the caller.
            move = _move; // Set the move for later work on this path.
            return true; // Report that the attempted operation succeeded.
        } // Return the outcome after resolving the method's success and failure paths.
    } // End the fixture scope for ConstantMove.

    private sealed class SequenceMoves : IStochasticNeighborhood<int,int> // Provide the IStochasticNeighborhood<int,int> contract through SequenceMoves.
    { // Keep scenario setup and checks for SequenceMoves together.
        private readonly int[] _moves; // Retain the fixture's moves for use across its operations.
        private int _index; // Retain the fixture's index for use across its operations.
        public SequenceMoves(params int[] moves) => _moves = moves; // Initialize the state owned by this SequenceMoves instance.
        public bool TrySampleMove(in int solution,IRandomSource random,out int move) // Attempt sample move and expose the outcome to the caller.
        { // Attempt the operation while keeping an explicit outcome for the caller.
            if (_index >= _moves.Length) { move = default; return false; } // Enter this case when the value reaches the upper side of the comparison boundary.
            move = _moves[_index++]; // Refresh the move from the selected indexed value.
            return true; // Report that the attempted operation succeeded.
        } // Return the outcome after resolving the method's success and failure paths.
    } // End the fixture scope for SequenceMoves.

    private sealed class CountingIntMoveOperator : IReversibleMoveOperator<int,int,int> // Provide the IReversibleMoveOperator<int,int,int> contract through CountingIntMoveOperator.
    { // Keep scenario setup and checks for CountingIntMoveOperator together.
        public int ApplyCalls { get; private set; } // Expose the apply calls through this member.
        public int UndoCalls { get; private set; } // Expose the undo calls through this member.
        public int CaptureUndo(in int solution,in int move) => solution; // Expose the result of capture undo through the int contract.
        public void Apply(ref int solution,in int move) { ApplyCalls++; solution += move; } // Apply the selected operation to the supplied candidate or search state.
        public void Undo(ref int solution,in int move,in int undo) { UndoCalls++; solution = undo; } // Restore the state associated with the earlier change using the supplied undo information.
    } // End the fixture scope for CountingIntMoveOperator.

    private sealed class IntDelta : IMoveObjectiveDeltaEvaluator<int,int> // Provide the IMoveObjectiveDeltaEvaluator<int,int> contract through IntDelta.
    { // Keep scenario setup and checks for IntDelta together.
        public bool TryEvaluateCandidateObjective( // Attempt a candidate evaluation and use the success flag to indicate whether an objective is available.
            in int solution,double currentObjective,in int move,out double candidateObjective) // Use the solution representation supplied by the caller.
        { // Attempt the operation while keeping an explicit outcome for the caller.
            candidateObjective = solution + move; // Update the proposed candidate objective for the current search step.
            return true; // Report that the attempted operation succeeded.
        } // Return the outcome after resolving the method's success and failure paths.
    } // End the fixture scope for IntDelta.

    private sealed class FixedRandomSource : IRandomSource // Provide the IRandomSource contract through FixedRandomSource.
    { // Keep scenario setup and checks for FixedRandomSource together.
        public ulong Seed => 1UL; // Expose the seed through this member.
        public int NextDoubleCalls { get; private set; } // Expose the next double calls through this member.
        public ulong NextUInt64() => 0UL; // Return a fixed unsigned draw to make this fixture deterministic.
        public double NextDouble() { NextDoubleCalls++; return 0.0; } // Keep this compact implementation of NextDouble within its method scope.
        public int NextInt32(int exclusiveMax) => 0; // Return the first eligible index for this deterministic fixture.
        public int NextInt32(int inclusiveMin,int exclusiveMax) => inclusiveMin; // Expose the result of next int32 through the int contract.
        public void Fill(Span<byte> buffer) => buffer.Clear(); // Perform fill using the supplied inputs.
    } // End the fixture scope for FixedRandomSource.
} // End the fixture scope for DueckAcceptanceTrajectoryTests.