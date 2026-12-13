using MetaheuristicsPlatform.Algorithms.TA; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Neighborhoods; // Use the shared neighborhood definition and candidate enumeration contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using MetaheuristicsPlatform.Trajectory.Acceptance; // Bring the MetaheuristicsPlatform.Trajectory.Acceptance contracts into scope for this file.
using MetaheuristicsPlatform.Trajectory.Moves; // Use the platform contracts for proposing, evaluating, and applying moves.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ThresholdAcceptingTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for ThresholdAcceptingTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void AcceptancePolicyAcceptsImprovingAndEqualMoves() // Verify the scenario for acceptance policy accepts improving and equal moves.
    { // Set up the input and exercise the contract under test.
        var policy = // Keep the policy local to the operation that uses it below.
            new ThresholdAcceptancePolicy(0.0); // Construct the value used for policy before invoking its consumers.

        var random = // Keep the random local to the operation that uses it below.
            new FixedRandomSource(); // Construct the value used for the caller's random stream before invoking its consumers.

        var improving = // Keep the improving local to the operation that uses it below.
            new TrajectoryAcceptanceContext( // Construct the value used for improving before invoking its consumers.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                1, // Supply this fixed value at argument 2 of TrajectoryAcceptanceContext.
                10.0, // Supply this fixed value at argument 3 of TrajectoryAcceptanceContext.
                9.0, // Supply this fixed value at argument 4 of TrajectoryAcceptanceContext.
                10.0); // Supply this fixed value at argument 5 of TrajectoryAcceptanceContext.

        var equal = // Keep the equal local to the operation that uses it below.
            new TrajectoryAcceptanceContext( // Construct the value used for equal before invoking its consumers.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                2, // Supply this fixed value at argument 2 of TrajectoryAcceptanceContext.
                10.0, // Supply this fixed value at argument 3 of TrajectoryAcceptanceContext.
                10.0, // Supply this fixed value at argument 4 of TrajectoryAcceptanceContext.
                9.0); // Supply this fixed value at argument 5 of TrajectoryAcceptanceContext.

        Assert.True( // Require the predicate below to hold for the resulting state.
            policy.ShouldAccept( // Use the value computed by ShouldAccept as an input to True.
                in improving, // Pass improving by read-only reference to ShouldAccept.
                random)); // Pass the caller's random stream to ShouldAccept.

        Assert.True( // Require the predicate below to hold for the resulting state.
            policy.ShouldAccept( // Use the value computed by ShouldAccept as an input to True.
                in equal, // Pass equal by read-only reference to ShouldAccept.
                random)); // Pass the caller's random stream to ShouldAccept.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AcceptancePolicyUsesDeterministicWorseningThreshold() // Verify the scenario for acceptance policy uses deterministic worsening threshold.
    { // Set up the input and exercise the contract under test.
        var policy = // Keep the policy local to the operation that uses it below.
            new ThresholdAcceptancePolicy(2.0); // Construct the value used for policy before invoking its consumers.

        var random = // Keep the random local to the operation that uses it below.
            new FixedRandomSource(); // Construct the value used for the caller's random stream before invoking its consumers.

        var boundary = // Keep the boundary local to the operation that uses it below.
            new TrajectoryAcceptanceContext( // Construct the value used for boundary before invoking its consumers.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                1, // Supply this fixed value at argument 2 of TrajectoryAcceptanceContext.
                10.0, // Supply this fixed value at argument 3 of TrajectoryAcceptanceContext.
                12.0, // Supply this fixed value at argument 4 of TrajectoryAcceptanceContext.
                9.0); // Supply this fixed value at argument 5 of TrajectoryAcceptanceContext.

        var outside = // Keep the outside local to the operation that uses it below.
            new TrajectoryAcceptanceContext( // Construct the value used for outside before invoking its consumers.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                2, // Supply this fixed value at argument 2 of TrajectoryAcceptanceContext.
                10.0, // Supply this fixed value at argument 3 of TrajectoryAcceptanceContext.
                12.0001, // Supply this fixed value at argument 4 of TrajectoryAcceptanceContext.
                9.0); // Supply this fixed value at argument 5 of TrajectoryAcceptanceContext.

        Assert.True( // Require the predicate below to hold for the resulting state.
            policy.ShouldAccept( // Use the value computed by ShouldAccept as an input to True.
                in boundary, // Pass boundary by read-only reference to ShouldAccept.
                random)); // Pass the caller's random stream to ShouldAccept.

        Assert.False( // Require the scenario's rejection or negative predicate to hold.
            policy.ShouldAccept( // Use the value computed by ShouldAccept as an input to False.
                in outside, // Pass outside by read-only reference to ShouldAccept.
                random)); // Pass the caller's random stream to ShouldAccept.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0, // Supply the expected value from the fixture's contract.
            random.NextDoubleCalls); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AcceptancePolicyMirrorsMaximizationSense() // Verify the scenario for acceptance policy mirrors maximization sense.
    { // Set up the input and exercise the contract under test.
        var policy = // Keep the policy local to the operation that uses it below.
            new ThresholdAcceptancePolicy(1.5); // Construct the value used for policy before invoking its consumers.

        var random = // Keep the random local to the operation that uses it below.
            new FixedRandomSource(); // Construct the value used for the caller's random stream before invoking its consumers.

        var accepted = // Keep the accepted local to the operation that uses it below.
            new TrajectoryAcceptanceContext( // Construct the value used for accepted before invoking its consumers.
                OptimizationSense.Maximize, // Treat higher objective values as preferable.
                1, // Supply this fixed value at argument 2 of TrajectoryAcceptanceContext.
                10.0, // Supply this fixed value at argument 3 of TrajectoryAcceptanceContext.
                8.5, // Supply this fixed value at argument 4 of TrajectoryAcceptanceContext.
                12.0); // Supply this fixed value at argument 5 of TrajectoryAcceptanceContext.

        var rejected = // Keep the rejected local to the operation that uses it below.
            new TrajectoryAcceptanceContext( // Construct the value used for rejected before invoking its consumers.
                OptimizationSense.Maximize, // Treat higher objective values as preferable.
                2, // Supply this fixed value at argument 2 of TrajectoryAcceptanceContext.
                10.0, // Supply this fixed value at argument 3 of TrajectoryAcceptanceContext.
                8.4, // Supply this fixed value at argument 4 of TrajectoryAcceptanceContext.
                12.0); // Supply this fixed value at argument 5 of TrajectoryAcceptanceContext.

        Assert.True( // Require the predicate below to hold for the resulting state.
            policy.ShouldAccept( // Use the value computed by ShouldAccept as an input to True.
                in accepted, // Pass accepted by read-only reference to ShouldAccept.
                random)); // Pass the caller's random stream to ShouldAccept.

        Assert.False( // Require the scenario's rejection or negative predicate to hold.
            policy.ShouldAccept( // Use the value computed by ShouldAccept as an input to False.
                in rejected, // Pass rejected by read-only reference to ShouldAccept.
                random)); // Pass the caller's random stream to ShouldAccept.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ZeroThresholdReducesAcceptanceToNonWorseningMoves() // Verify the scenario for zero threshold reduces acceptance to non worsening moves.
    { // Set up the input and exercise the contract under test.
        var policy = // Keep the policy local to the operation that uses it below.
            new ThresholdAcceptancePolicy(0.0); // Construct the value used for policy before invoking its consumers.

        var worsening = // Keep the worsening local to the operation that uses it below.
            new TrajectoryAcceptanceContext( // Construct the value used for worsening before invoking its consumers.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                1, // Supply this fixed value at argument 2 of TrajectoryAcceptanceContext.
                3.0, // Supply this fixed value at argument 3 of TrajectoryAcceptanceContext.
                3.000001, // Supply this fixed value at argument 4 of TrajectoryAcceptanceContext.
                2.0); // Supply this fixed value at argument 5 of TrajectoryAcceptanceContext.

        Assert.False( // Require the scenario's rejection or negative predicate to hold.
            policy.ShouldAccept( // Use the value computed by ShouldAccept as an input to False.
                in worsening, // Pass worsening by read-only reference to ShouldAccept.
                new FixedRandomSource())); // Construct the value consumed as input 2 to ShouldAccept.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void LinearScheduleReachesZeroExactly() // Verify the scenario for linear schedule reaches zero exactly.
    { // Set up the input and exercise the contract under test.
        var schedule = // Keep the schedule local to the operation that uses it below.
            new LinearThresholdSchedule(0.25); // Construct the value used for schedule before invoking its consumers.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new ThresholdAcceptingScheduleContext( // Construct the value used for the context carrying run state and services before invoking its consumers.
                1, // Supply this fixed value at argument 1 of ThresholdAcceptingScheduleContext.
                100, // Supply this fixed value at argument 2 of ThresholdAcceptingScheduleContext.
                50, // Supply this fixed value at argument 3 of ThresholdAcceptingScheduleContext.
                1.0, // Supply this fixed value at argument 4 of ThresholdAcceptingScheduleContext.
                0.2); // Supply this fixed value at argument 5 of ThresholdAcceptingScheduleContext.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.0, // Supply the expected value from the fixture's contract.
            schedule.GetNextThreshold( // Read the observed result to compare against the expectation.
                in context)); // Pass the context carrying run state and services to GetNextThreshold.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void GeometricScheduleContractsThreshold() // Verify the scenario for geometric schedule contracts threshold.
    { // Set up the input and exercise the contract under test.
        var schedule = // Keep the schedule local to the operation that uses it below.
            new GeometricThresholdSchedule(0.8); // Construct the value used for schedule before invoking its consumers.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new ThresholdAcceptingScheduleContext( // Construct the value used for the context carrying run state and services before invoking its consumers.
                1, // Supply this fixed value at argument 1 of ThresholdAcceptingScheduleContext.
                100, // Supply this fixed value at argument 2 of ThresholdAcceptingScheduleContext.
                50, // Supply this fixed value at argument 3 of ThresholdAcceptingScheduleContext.
                10.0, // Supply this fixed value at argument 4 of ThresholdAcceptingScheduleContext.
                5.0); // Supply this fixed value at argument 5 of ThresholdAcceptingScheduleContext.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            4.0, // Supply the expected value from the fixture's contract.
            schedule.GetNextThreshold( // Read the observed result to compare against the expectation.
                in context), // Pass the context carrying run state and services to GetNextThreshold.
            12); // Use this fixed numeric input at argument 3 of Equal.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ExplicitScheduleRequiresMonotoneThresholdSequence() // Verify the scenario for explicit schedule requires monotone threshold sequence.
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentException>(() => // Check how the operation rejects this invalid input or state.
            new ExplicitThresholdSchedule( // Construct the ExplicitThresholdSchedule value consumed at this point.
                new[] // Build the sequence from the typed elements supplied below.
                { // List the values in the order expected by the receiving operation.
                    1.0, // Set the deterministic fixture value at position 0.
                    1.1, // Set the deterministic fixture value at position 1.
                    0.0 // Set the deterministic fixture value at position 2.
                })); // Apply Throws at this point before continuing.

        var schedule = // Keep the schedule local to the operation that uses it below.
            new ExplicitThresholdSchedule( // Construct the value used for schedule before invoking its consumers.
                new[] // Build the sequence from the typed elements supplied below.
                { // List the values in the order expected by the receiving operation.
                    0.8, // Set the deterministic fixture value at position 0.
                    0.3, // Set the deterministic fixture value at position 1.
                    0.0 // Set the deterministic fixture value at position 2.
                }); // Complete the initialized argument before invoking the surrounding operation.

        var first = // Keep the first local to the operation that uses it below.
            new ThresholdAcceptingScheduleContext( // Construct the value used for first before invoking its consumers.
                1, // Supply this fixed value at argument 1 of ThresholdAcceptingScheduleContext.
                0, // Supply this fixed value at argument 2 of ThresholdAcceptingScheduleContext.
                0, // Supply this fixed value at argument 3 of ThresholdAcceptingScheduleContext.
                1.0, // Supply this fixed value at argument 4 of ThresholdAcceptingScheduleContext.
                1.0); // Supply this fixed value at argument 5 of ThresholdAcceptingScheduleContext.

        var third = // Keep the third local to the operation that uses it below.
            new ThresholdAcceptingScheduleContext( // Construct the value used for third before invoking its consumers.
                3, // Supply this fixed value at argument 1 of ThresholdAcceptingScheduleContext.
                0, // Supply this fixed value at argument 2 of ThresholdAcceptingScheduleContext.
                0, // Supply this fixed value at argument 3 of ThresholdAcceptingScheduleContext.
                1.0, // Supply this fixed value at argument 4 of ThresholdAcceptingScheduleContext.
                0.3); // Supply this fixed value at argument 5 of ThresholdAcceptingScheduleContext.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.8, // Supply the expected value from the fixture's contract.
            schedule.GetNextThreshold( // Read the observed result to compare against the expectation.
                in first)); // Pass first by read-only reference to GetNextThreshold.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.0, // Supply the expected value from the fixture's contract.
            schedule.GetNextThreshold( // Read the observed result to compare against the expectation.
                in third)); // Pass third by read-only reference to GetNextThreshold.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OptimizerDeltaFastPathDoesNotApplyRejectedMove() // Verify the scenario for optimizer delta fast path does not apply rejected move.
    { // Set up the input and exercise the contract under test.
        var moveOperator = // Keep the move operator local to the operation that uses it below.
            new CountingIntMoveOperator(); // Construct the value used for move operator before invoking its consumers.

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new ThresholdAcceptingOptimizer< // Construct the value used for optimizer before invoking its consumers.
                int, // Bind ThresholdAcceptingOptimizer's generic slot 1 to int.
                int, // Bind ThresholdAcceptingOptimizer's generic slot 2 to int.
                int>( // Bind ThresholdAcceptingOptimizer's generic slot 3 to int.
                new ConstantInitialSolutionGenerator(0), // Construct the value consumed as argument 1.
                new ConstantMoveNeighborhood(+10), // Construct the value consumed as argument 2.
                moveOperator, // Supply the fixture's move implementation to exercise the real transition path.
                new IntDeltaEvaluator()); // Construct the value consumed as argument 4.

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new IdentityMinimizationProblem(), // Construct the value consumed as input 1 to Optimize.
                new ThresholdAcceptingParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    InitialThreshold = 1.0, // Set the constructed object's initial threshold before using it.
                    MinimumThreshold = 0.0, // Set the constructed object's minimum threshold before using it.
                    TransitionsPerThresholdLevel = 100, // Set the constructed object's transitions per threshold level before using it.
                    StopAtMinimumThreshold = false // Set the constructed object's stop at minimum threshold before using it.
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxEvaluationsStoppingCriterion(2), // Construct the value consumed as input 4 to Optimize.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "MaxEvaluations", // Supply the expected value from the fixture's contract.
            result.StopDecision.Criterion); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0, // Supply the expected value from the fixture's contract.
            result.BestSolution); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0, // Supply the expected value from the fixture's contract.
            moveOperator.ApplyCalls); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0, // Supply the expected value from the fixture's contract.
            moveOperator.UndoCalls); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OptimizerAdvancesThresholdLevelsAndStopsAtMinimum() // Verify the scenario for optimizer advances threshold levels and stops at minimum.
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new ThresholdAcceptingOptimizer< // Construct the value used for optimizer before invoking its consumers.
                int, // Bind ThresholdAcceptingOptimizer's generic slot 1 to int.
                int, // Bind ThresholdAcceptingOptimizer's generic slot 2 to int.
                int>( // Bind ThresholdAcceptingOptimizer's generic slot 3 to int.
                new ConstantInitialSolutionGenerator(5), // Construct the value consumed as argument 1.
                new ConstantMoveNeighborhood(-1), // Construct the value consumed as argument 2.
                new CountingIntMoveOperator(), // Construct the value consumed as argument 3.
                new IntDeltaEvaluator()); // Construct the value consumed as argument 4.

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new IdentityMinimizationProblem(), // Construct the value consumed as input 1 to Optimize.
                new ThresholdAcceptingParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    InitialThreshold = 1.0, // Set the constructed object's initial threshold before using it.
                    MinimumThreshold = 0.0, // Set the constructed object's minimum threshold before using it.
                    TransitionsPerThresholdLevel = 1, // Set the constructed object's transitions per threshold level before using it.
                    ThresholdSchedule = // Set the constructed object's threshold schedule before using it.
                        ThresholdAcceptingScheduleKind.Linear, // Use this value for the threshold schedule update.
                    LinearDecrement = 0.5, // Set the constructed object's linear decrement before using it.
                    StopAtMinimumThreshold = true // Set the constructed object's stop at minimum threshold before using it.
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "MinimumThreshold", // Supply the expected value from the fixture's contract.
            result.StopDecision.Criterion); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            3, // Supply the expected value from the fixture's contract.
            result.BestSolution); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void StableIdCatalogAndDescriptorExposeThresholdAccepting() // Verify the scenario for stable id catalog and descriptor expose threshold accepting.
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "threshold-accepting-dueck-scheuer-1990", // Supply the expected value from the fixture's contract.
            MetaheuristicAlgorithmIds.ThresholdAccepting); // Read the observed result to compare against the expectation.

        MetaheuristicCatalogEntry entry = // Keep the entry local to the operation that uses it below.
            MetaheuristicCatalog.GetRequired( // Compute entry from the inputs supplied in the following call.
                MetaheuristicAlgorithmIds.ThresholdAccepting); // Use MetaheuristicAlgorithmIds's threshold accepting as an input to GetRequired.

        Assert.True( // Require the predicate below to hold for the resulting state.
            entry.RequiresComposition); // Use entry's requires composition as an input to True.

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new ThresholdAcceptingOptimizer< // Construct the value used for optimizer before invoking its consumers.
                int, // Bind ThresholdAcceptingOptimizer's generic slot 1 to int.
                int, // Bind ThresholdAcceptingOptimizer's generic slot 2 to int.
                int>( // Bind ThresholdAcceptingOptimizer's generic slot 3 to int.
                new ConstantInitialSolutionGenerator(0), // Construct the value consumed as argument 1.
                new ConstantMoveNeighborhood(1), // Construct the value consumed as argument 2.
                new CountingIntMoveOperator(), // Construct the value consumed as argument 3.
                new IntDeltaEvaluator()); // Construct the value consumed as argument 4.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            MetaheuristicAlgorithmIds.ThresholdAccepting, // Supply the expected value from the fixture's contract.
            optimizer.Descriptor.Id); // Read the stable identifier advertised by the implementation.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference => // Match scientific reference evidence using the predicate that follows.
                reference.Doi == // Compare the recorded DOI against the publication identifier expected by this test.
                "10.1016/0021-9991(90)90201-B"); // Compare the preceding value against this reference.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ParametersRejectInvalidThresholdControls() // Verify the scenario for parameters reject invalid threshold controls.
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new ThresholdAcceptingParameters // Check the preconditions enforced by Validate before continuing.
            { // Supply the configuration values before the constructed object is used.
                InitialThreshold = -1.0 // Set the constructed object's initial threshold before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new ThresholdAcceptingParameters // Check the preconditions enforced by Validate before continuing.
            { // Supply the configuration values before the constructed object is used.
                InitialThreshold = 1.0, // Set the constructed object's initial threshold before using it.
                MinimumThreshold = 2.0 // Set the constructed object's minimum threshold before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new ThresholdAcceptingParameters // Check the preconditions enforced by Validate before continuing.
            { // Supply the configuration values before the constructed object is used.
                TransitionsPerThresholdLevel = 0 // Set the constructed object's transitions per threshold level before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<InvalidOperationException>(() => // Check how the operation rejects this invalid input or state.
            new ThresholdAcceptingParameters // Check the preconditions enforced by Validate before continuing.
            { // Supply the configuration values before the constructed object is used.
                ThresholdSchedule = // Set the constructed object's threshold schedule before using it.
                    ThresholdAcceptingScheduleKind.Explicit // Use this value for the threshold schedule update.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.
    } // End the scenario after all assertions have been evaluated.

    private sealed class IdentityMinimizationProblem : // Keep the fixture inputs and operations supplied by IdentityMinimizationProblem together.
        IOptimizationProblem<int> // Provide the IOptimizationProblem<int> contract through this implementation.
    { // Keep scenario setup and checks for IdentityMinimizationProblem together.
        public OptimizationSense Sense => // Expose the sense through this member.
            OptimizationSense.Minimize; // Resolve the value returned as the sense.

        public double Evaluate( // Compute the objective or decision for the state supplied by the caller.
            int solution) => // Use the solution representation supplied by the caller.
            solution; // Use the supplied integer value directly as the fixture objective.
    } // End the fixture scope for IdentityMinimizationProblem.

    private sealed class ConstantInitialSolutionGenerator : // Keep the fixture inputs and operations supplied by ConstantInitialSolutionGenerator together.
        IThresholdAcceptingInitialSolutionGenerator<int> // Provide the IThresholdAcceptingInitialSolutionGenerator<int> contract through this implementation.
    { // Keep scenario setup and checks for ConstantInitialSolutionGenerator together.
        private readonly int _value; // Retain the fixture's value for use across its operations.

        public ConstantInitialSolutionGenerator( // Initialize a ConstantInitialSolutionGenerator with the state supplied by its caller.
            int value) // Receive the value through the int contract.
        { // Establish the initial state of ConstantInitialSolutionGenerator.
            _value = value; // Set the value for later work on this path.
        } // Complete ConstantInitialSolutionGenerator construction after its initialization steps.

        public int Create( // Construct the  consumed by the caller.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            _value; // Produce the result of Create from this expression.
    } // End the fixture scope for ConstantInitialSolutionGenerator.

    private sealed class ConstantMoveNeighborhood : // Keep the fixture inputs and operations supplied by ConstantMoveNeighborhood together.
        IStochasticNeighborhood<int, int> // Provide the IStochasticNeighborhood<int, int> contract through this implementation.
    { // Keep scenario setup and checks for ConstantMoveNeighborhood together.
        private readonly int _move; // Retain the fixture's move for use across its operations.

        public ConstantMoveNeighborhood( // Initialize a ConstantMoveNeighborhood with the state supplied by its caller.
            int move) // Receive the move through the int contract.
        { // Establish the initial state of ConstantMoveNeighborhood.
            _move = move; // Set the move for later work on this path.
        } // Complete ConstantMoveNeighborhood construction after its initialization steps.

        public bool TrySampleMove( // Attempt sample move and expose the outcome to the caller.
            in int solution, // Read the integer fixture state without replacing it.
            IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            out int move) // Return the move through this output parameter.
        { // Attempt the operation while keeping an explicit outcome for the caller.
            move = // Set the move for later work on this path.
                _move; // Use this value for the move update.

            return true; // Report that the attempted operation succeeded.
        } // Return the outcome after resolving the method's success and failure paths.
    } // End the fixture scope for ConstantMoveNeighborhood.

    private sealed class CountingIntMoveOperator : // Keep the fixture inputs and operations supplied by CountingIntMoveOperator together.
        IReversibleMoveOperator<int, int, int> // Provide the IReversibleMoveOperator<int, int, int> contract through this implementation.
    { // Keep scenario setup and checks for CountingIntMoveOperator together.
        public int ApplyCalls { get; private set; } // Expose the apply calls through this member.

        public int UndoCalls { get; private set; } // Expose the undo calls through this member.

        public int CaptureUndo( // Capture the fixture's undo information before the proposed mutation can change the solution.
            in int solution, // Read the integer fixture state without replacing it.
            in int move) => // Receive the move through the int contract.
            solution; // Produce the result of CaptureUndo from this expression.

        public void Apply( // Apply the selected operation to the supplied candidate or search state.
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            in int move) // Receive the move through the int contract.
        { // Apply the proposed operation to the supplied candidate or state.
            ApplyCalls++; // Advance the apply calls after processing the current value.
            solution += // Accumulate this contribution in the solution representation.
                move; // Use this value for the solution update.
        } // End the update before the surrounding search consumes the resulting state.

        public void Undo( // Restore fixture state using the information captured before the update.
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            in int move, // Receive the move through the int contract.
            in int undo) // Receive the undo through the int contract.
        { // Limit intermediate state for Undo to the current operation.
            UndoCalls++; // Advance the undo calls after processing the current value.
            solution = // Update the solution representation for the current search step.
                undo; // Use this value for the solution update.
        } // Return control to the caller after Undo completes.
    } // End the fixture scope for CountingIntMoveOperator.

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
                solution + // Include the solution representation as an additive contribution.
                move; // Include the move in the accumulated sum.

            return true; // Report that the attempted operation succeeded.
        } // Return the outcome after resolving the method's success and failure paths.
    } // End the fixture scope for IntDeltaEvaluator.

    private sealed class FixedRandomSource : // Keep the fixture inputs and operations supplied by FixedRandomSource together.
        IRandomSource // Provide the IRandomSource contract through this implementation.
    { // Keep scenario setup and checks for FixedRandomSource together.
        public ulong Seed => 1UL; // Expose the seed through this member.

        public int NextDoubleCalls { get; private set; } // Expose the next double calls through this member.

        public ulong NextUInt64() => // Expose the result of next uint64 through the ulong contract.
            0UL; // Produce the result of NextUInt64 from this expression.

        public double NextDouble() // Supply controlled floating-point draws for the scenario.
        { // Prepare the local state needed to produce the result of NextDouble.
            NextDoubleCalls++; // Advance the next double calls after processing the current value.
            return 0.0; // Use this fixed outcome to exercise the caller's handling of the fixture.
        } // End NextDouble after resolving its result or failure path.

        public int NextInt32( // Implement the integer draw contract used by the controlled random fixture.
            int exclusiveMax) => // Receive the exclusive max through the int contract.
            0; // Produce the result of NextInt32 from this expression.

        public int NextInt32( // Implement the integer draw contract used by the controlled random fixture.
            int inclusiveMin, // Receive the inclusive min through the int contract.
            int exclusiveMax) => // Receive the exclusive max through the int contract.
            inclusiveMin; // Produce the result of NextInt32 from this expression.

        public void Fill( // Perform fill using the supplied inputs.
            Span<byte> buffer) => // Use the search workspace supplied by the caller.
            buffer.Clear(); // Discard the previous contents before this storage is reused.
    } // End the fixture scope for FixedRandomSource.
} // End the fixture scope for ThresholdAcceptingTests.