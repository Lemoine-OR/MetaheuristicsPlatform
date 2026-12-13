using MetaheuristicsPlatform.Algorithms.TA; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Neighborhoods; // Use the shared neighborhood definition and candidate enumeration contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using MetaheuristicsPlatform.Trajectory.Acceptance;
using MetaheuristicsPlatform.Trajectory.Moves; // Use the platform contracts for proposing, evaluating, and applying moves.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ThresholdAcceptingTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for ThresholdAcceptingTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void AcceptancePolicyAcceptsImprovingAndEqualMoves()
    { // Set up the input and exercise the contract under test.
        var policy =
            new ThresholdAcceptancePolicy(0.0);

        var random =
            new FixedRandomSource();

        var improving =
            new TrajectoryAcceptanceContext(
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                1,
                10.0,
                9.0,
                10.0);

        var equal =
            new TrajectoryAcceptanceContext(
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                2,
                10.0,
                10.0,
                9.0);

        Assert.True( // Require the predicate below to hold for the resulting state.
            policy.ShouldAccept(
                in improving,
                random)); // Pass the caller's random stream to ShouldAccept.

        Assert.True( // Require the predicate below to hold for the resulting state.
            policy.ShouldAccept(
                in equal,
                random)); // Pass the caller's random stream to ShouldAccept.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AcceptancePolicyUsesDeterministicWorseningThreshold()
    { // Set up the input and exercise the contract under test.
        var policy =
            new ThresholdAcceptancePolicy(2.0);

        var random =
            new FixedRandomSource();

        var boundary =
            new TrajectoryAcceptanceContext(
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                1,
                10.0,
                12.0,
                9.0);

        var outside =
            new TrajectoryAcceptanceContext(
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                2,
                10.0,
                12.0001,
                9.0);

        Assert.True( // Require the predicate below to hold for the resulting state.
            policy.ShouldAccept(
                in boundary,
                random)); // Pass the caller's random stream to ShouldAccept.

        Assert.False( // Require the scenario's rejection or negative predicate to hold.
            policy.ShouldAccept(
                in outside,
                random)); // Pass the caller's random stream to ShouldAccept.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0, // Supply the expected value from the fixture's contract.
            random.NextDoubleCalls); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AcceptancePolicyMirrorsMaximizationSense()
    { // Set up the input and exercise the contract under test.
        var policy =
            new ThresholdAcceptancePolicy(1.5);

        var random =
            new FixedRandomSource();

        var accepted =
            new TrajectoryAcceptanceContext(
                OptimizationSense.Maximize, // Treat higher objective values as preferable.
                1,
                10.0,
                8.5,
                12.0);

        var rejected =
            new TrajectoryAcceptanceContext(
                OptimizationSense.Maximize, // Treat higher objective values as preferable.
                2,
                10.0,
                8.4,
                12.0);

        Assert.True( // Require the predicate below to hold for the resulting state.
            policy.ShouldAccept(
                in accepted,
                random)); // Pass the caller's random stream to ShouldAccept.

        Assert.False( // Require the scenario's rejection or negative predicate to hold.
            policy.ShouldAccept(
                in rejected,
                random)); // Pass the caller's random stream to ShouldAccept.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ZeroThresholdReducesAcceptanceToNonWorseningMoves()
    { // Set up the input and exercise the contract under test.
        var policy =
            new ThresholdAcceptancePolicy(0.0);

        var worsening =
            new TrajectoryAcceptanceContext(
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                1,
                3.0,
                3.000001,
                2.0);

        Assert.False( // Require the scenario's rejection or negative predicate to hold.
            policy.ShouldAccept(
                in worsening,
                new FixedRandomSource()));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void LinearScheduleReachesZeroExactly()
    { // Set up the input and exercise the contract under test.
        var schedule =
            new LinearThresholdSchedule(0.25);

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new ThresholdAcceptingScheduleContext(
                1,
                100,
                50,
                1.0,
                0.2);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.0, // Supply the expected value from the fixture's contract.
            schedule.GetNextThreshold( // Read the observed result to compare against the expectation.
                in context)); // Pass the context carrying run state and services to GetNextThreshold.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void GeometricScheduleContractsThreshold()
    { // Set up the input and exercise the contract under test.
        var schedule =
            new GeometricThresholdSchedule(0.8);

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new ThresholdAcceptingScheduleContext(
                1,
                100,
                50,
                10.0,
                5.0);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            4.0, // Supply the expected value from the fixture's contract.
            schedule.GetNextThreshold( // Read the observed result to compare against the expectation.
                in context), // Pass the context carrying run state and services to GetNextThreshold.
            12);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ExplicitScheduleRequiresMonotoneThresholdSequence()
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentException>(() =>
            new ExplicitThresholdSchedule(
                new[] // Build the sequence from the typed elements supplied below.
                { // List the values in the order expected by the receiving operation.
                    1.0,
                    1.1,
                    0.0
                }));

        var schedule =
            new ExplicitThresholdSchedule(
                new[] // Build the sequence from the typed elements supplied below.
                { // List the values in the order expected by the receiving operation.
                    0.8,
                    0.3,
                    0.0
                });

        var first =
            new ThresholdAcceptingScheduleContext(
                1,
                0,
                0,
                1.0,
                1.0);

        var third =
            new ThresholdAcceptingScheduleContext(
                3,
                0,
                0,
                1.0,
                0.3);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.8, // Supply the expected value from the fixture's contract.
            schedule.GetNextThreshold( // Read the observed result to compare against the expectation.
                in first));

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.0, // Supply the expected value from the fixture's contract.
            schedule.GetNextThreshold( // Read the observed result to compare against the expectation.
                in third));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OptimizerDeltaFastPathDoesNotApplyRejectedMove()
    { // Set up the input and exercise the contract under test.
        var moveOperator =
            new CountingIntMoveOperator();

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new ThresholdAcceptingOptimizer<
                int,
                int,
                int>(
                new ConstantInitialSolutionGenerator(0),
                new ConstantMoveNeighborhood(+10),
                moveOperator,
                new IntDeltaEvaluator());

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new IdentityMinimizationProblem(),
                new ThresholdAcceptingParameters
                { // Supply the configuration values before the constructed object is used.
                    InitialThreshold = 1.0,
                    MinimumThreshold = 0.0,
                    TransitionsPerThresholdLevel = 100,
                    StopAtMinimumThreshold = false
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxEvaluationsStoppingCriterion(2),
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
    public void OptimizerAdvancesThresholdLevelsAndStopsAtMinimum()
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new ThresholdAcceptingOptimizer<
                int,
                int,
                int>(
                new ConstantInitialSolutionGenerator(5),
                new ConstantMoveNeighborhood(-1),
                new CountingIntMoveOperator(),
                new IntDeltaEvaluator());

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new IdentityMinimizationProblem(),
                new ThresholdAcceptingParameters
                { // Supply the configuration values before the constructed object is used.
                    InitialThreshold = 1.0,
                    MinimumThreshold = 0.0,
                    TransitionsPerThresholdLevel = 1,
                    ThresholdSchedule =
                        ThresholdAcceptingScheduleKind.Linear,
                    LinearDecrement = 0.5,
                    StopAtMinimumThreshold = true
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
    public void StableIdCatalogAndDescriptorExposeThresholdAccepting()
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "threshold-accepting-dueck-scheuer-1990", // Supply the expected value from the fixture's contract.
            MetaheuristicAlgorithmIds.ThresholdAccepting); // Read the observed result to compare against the expectation.

        MetaheuristicCatalogEntry entry =
            MetaheuristicCatalog.GetRequired(
                MetaheuristicAlgorithmIds.ThresholdAccepting);

        Assert.True( // Require the predicate below to hold for the resulting state.
            entry.RequiresComposition);

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new ThresholdAcceptingOptimizer<
                int,
                int,
                int>(
                new ConstantInitialSolutionGenerator(0),
                new ConstantMoveNeighborhood(1),
                new CountingIntMoveOperator(),
                new IntDeltaEvaluator());

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            MetaheuristicAlgorithmIds.ThresholdAccepting, // Supply the expected value from the fixture's contract.
            optimizer.Descriptor.Id); // Read the stable identifier advertised by the implementation.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference => // Match scientific reference evidence using the predicate that follows.
                reference.Doi == // Compare the recorded DOI against the publication identifier expected by this test.
                "10.1016/0021-9991(90)90201-B");
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ParametersRejectInvalidThresholdControls()
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new ThresholdAcceptingParameters
            { // Supply the configuration values before the constructed object is used.
                InitialThreshold = -1.0
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new ThresholdAcceptingParameters
            { // Supply the configuration values before the constructed object is used.
                InitialThreshold = 1.0,
                MinimumThreshold = 2.0
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new ThresholdAcceptingParameters
            { // Supply the configuration values before the constructed object is used.
                TransitionsPerThresholdLevel = 0
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<InvalidOperationException>(() =>
            new ThresholdAcceptingParameters
            { // Supply the configuration values before the constructed object is used.
                ThresholdSchedule =
                    ThresholdAcceptingScheduleKind.Explicit
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.
    } // End the scenario after all assertions have been evaluated.

    private sealed class IdentityMinimizationProblem :
        IOptimizationProblem<int>
    { // Keep scenario setup and checks for IdentityMinimizationProblem together.
        public OptimizationSense Sense =>
            OptimizationSense.Minimize;

        public double Evaluate(
            int solution) =>
            solution;
    } // End the fixture scope for IdentityMinimizationProblem.

    private sealed class ConstantInitialSolutionGenerator :
        IThresholdAcceptingInitialSolutionGenerator<int>
    { // Keep scenario setup and checks for ConstantInitialSolutionGenerator together.
        private readonly int _value;

        public ConstantInitialSolutionGenerator(
            int value)
        { // Establish the initial state of ConstantInitialSolutionGenerator.
            _value = value;
        } // Complete ConstantInitialSolutionGenerator construction after its initialization steps.

        public int Create(
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            _value;
    } // End the fixture scope for ConstantInitialSolutionGenerator.

    private sealed class ConstantMoveNeighborhood :
        IStochasticNeighborhood<int, int>
    { // Keep scenario setup and checks for ConstantMoveNeighborhood together.
        private readonly int _move;

        public ConstantMoveNeighborhood(
            int move)
        { // Establish the initial state of ConstantMoveNeighborhood.
            _move = move;
        } // Complete ConstantMoveNeighborhood construction after its initialization steps.

        public bool TrySampleMove(
            in int solution, // Read the integer fixture state without replacing it.
            IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            out int move)
        { // Attempt the operation while keeping an explicit outcome for the caller.
            move =
                _move;

            return true; // Report that the attempted operation succeeded.
        } // Return the outcome after resolving the method's success and failure paths.
    } // End the fixture scope for ConstantMoveNeighborhood.

    private sealed class CountingIntMoveOperator :
        IReversibleMoveOperator<int, int, int>
    { // Keep scenario setup and checks for CountingIntMoveOperator together.
        public int ApplyCalls { get; private set; }

        public int UndoCalls { get; private set; }

        public int CaptureUndo(
            in int solution, // Read the integer fixture state without replacing it.
            in int move) =>
            solution;

        public void Apply(
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            in int move)
        { // Apply the proposed operation to the supplied candidate or state.
            ApplyCalls++;
            solution += // Accumulate this contribution in the solution representation.
                move;
        } // End the update before the surrounding search consumes the resulting state.

        public void Undo(
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            in int move,
            in int undo)
        { // Limit intermediate state for Undo to the current operation.
            UndoCalls++;
            solution = // Update the solution representation for the current search step.
                undo;
        } // Return control to the caller after Undo completes.
    } // End the fixture scope for CountingIntMoveOperator.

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
                solution + // Include the solution representation as an additive contribution.
                move;

            return true; // Report that the attempted operation succeeded.
        } // Return the outcome after resolving the method's success and failure paths.
    } // End the fixture scope for IntDeltaEvaluator.

    private sealed class FixedRandomSource :
        IRandomSource
    { // Keep scenario setup and checks for FixedRandomSource together.
        public ulong Seed => 1UL;

        public int NextDoubleCalls { get; private set; }

        public ulong NextUInt64() =>
            0UL;

        public double NextDouble()
        { // Prepare the local state needed to produce the result of NextDouble.
            NextDoubleCalls++;
            return 0.0;
        } // End NextDouble after resolving its result or failure path.

        public int NextInt32(
            int exclusiveMax) =>
            0;

        public int NextInt32(
            int inclusiveMin,
            int exclusiveMax) =>
            inclusiveMin;

        public void Fill(
            Span<byte> buffer) =>
            buffer.Clear();
    } // End the fixture scope for FixedRandomSource.
} // End the fixture scope for ThresholdAcceptingTests.