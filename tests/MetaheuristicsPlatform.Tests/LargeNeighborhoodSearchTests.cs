using MetaheuristicsPlatform.Algorithms.LargeNeighborhoodSearch; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.Neighborhood; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class LargeNeighborhoodSearchTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for LargeNeighborhoodSearchTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void ImprovingOnlyAcceptanceIsStrictAndSenseSymmetric() // Verify the scenario for improving only acceptance is strict and sense symmetric.
    { // Set up the input and exercise the contract under test.
        var random = // Keep the random local to the operation that uses it below.
            new CountingRandomSource(0.5); // Construct the value used for the caller's random stream before invoking its consumers.

        var minimizeImproving = // Keep the minimize improving local to the operation that uses it below.
            new LargeNeighborhoodAcceptanceContext( // Construct the value used for minimize improving before invoking its consumers.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                1, // Supply this fixed value at argument 2 of LargeNeighborhoodAcceptanceContext.
                10.0, // Supply this fixed value at argument 3 of LargeNeighborhoodAcceptanceContext.
                9.0, // Supply this fixed value at argument 4 of LargeNeighborhoodAcceptanceContext.
                9.0); // Supply this fixed value at argument 5 of LargeNeighborhoodAcceptanceContext.

        var minimizeEqual = // Keep the minimize equal local to the operation that uses it below.
            new LargeNeighborhoodAcceptanceContext( // Construct the value used for minimize equal before invoking its consumers.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                1, // Supply this fixed value at argument 2 of LargeNeighborhoodAcceptanceContext.
                10.0, // Supply this fixed value at argument 3 of LargeNeighborhoodAcceptanceContext.
                10.0, // Supply this fixed value at argument 4 of LargeNeighborhoodAcceptanceContext.
                10.0); // Supply this fixed value at argument 5 of LargeNeighborhoodAcceptanceContext.

        var maximizeImproving = // Keep the maximize improving local to the operation that uses it below.
            new LargeNeighborhoodAcceptanceContext( // Construct the value used for maximize improving before invoking its consumers.
                OptimizationSense.Maximize, // Treat higher objective values as preferable.
                1, // Supply this fixed value at argument 2 of LargeNeighborhoodAcceptanceContext.
                10.0, // Supply this fixed value at argument 3 of LargeNeighborhoodAcceptanceContext.
                11.0, // Supply this fixed value at argument 4 of LargeNeighborhoodAcceptanceContext.
                11.0); // Supply this fixed value at argument 5 of LargeNeighborhoodAcceptanceContext.

        Assert.True( // Require the predicate below to hold for the resulting state.
            ImprovingOnlyLargeNeighborhoodAcceptancePolicy.Instance.ShouldAccept( // Use the value computed by ShouldAccept as an input to True.
                in minimizeImproving, // Pass minimizeImproving by read-only reference to ShouldAccept.
                random)); // Pass the caller's random stream to ShouldAccept.

        Assert.False( // Require the scenario's rejection or negative predicate to hold.
            ImprovingOnlyLargeNeighborhoodAcceptancePolicy.Instance.ShouldAccept( // Use the value computed by ShouldAccept as an input to False.
                in minimizeEqual, // Pass minimizeEqual by read-only reference to ShouldAccept.
                random)); // Pass the caller's random stream to ShouldAccept.

        Assert.True( // Require the predicate below to hold for the resulting state.
            ImprovingOnlyLargeNeighborhoodAcceptancePolicy.Instance.ShouldAccept( // Use the value computed by ShouldAccept as an input to True.
                in maximizeImproving, // Pass maximizeImproving by read-only reference to ShouldAccept.
                random)); // Pass the caller's random stream to ShouldAccept.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0, // Supply the expected value from the fixture's contract.
            random.NextDoubleCalls); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DestroyPrecedesRepairAndImprovingCandidateIsAccepted() // Verify the scenario for destroy precedes repair and improving candidate is accepted.
    { // Set up the input and exercise the contract under test.
        var trace = // Keep the trace local to the operation that uses it below.
            new List<string>(); // Construct the value used for trace before invoking its consumers.

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new LargeNeighborhoodSearchOptimizer<int,int>( // Construct the value used for optimizer before invoking its consumers.
                new ConstantInitial(10), // Construct the value consumed as input 1 to LargeNeighborhoodSearchOptimizer<int,int>.
                new RecordingDestroy(trace), // Construct the value consumed as input 2 to LargeNeighborhoodSearchOptimizer<int,int>.
                new ImprovingRepair(trace)); // Construct the value consumed as input 3 to LargeNeighborhoodSearchOptimizer<int,int>.

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new MinProblem(), // Construct the value consumed as input 1 to Optimize.
                new LargeNeighborhoodSearchParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    DestructionSize = 2, // Set the constructed object's destruction size before using it.
                    MaximumIterations = 1 // Bound the number of search updates this fixture can run.
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            new[] { "destroy:2", "repair:2" }, // Supply the expected value from the fixture's contract.
            trace); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            9, // Supply the expected value from the fixture's contract.
            result.BestSolution); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            2, // Supply the expected value from the fixture's contract.
            result.Statistics.Evaluations); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            1, // Supply the expected value from the fixture's contract.
            result.Statistics.Iterations); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "MaximumLargeNeighborhoodSearchIterations", // Supply the expected value from the fixture's contract.
            result.StopDecision.Criterion); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PartialSolutionIsNeverEvaluated() // Verify the scenario for partial solution is never evaluated.
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new LargeNeighborhoodSearchOptimizer<int,int>( // Construct the value used for optimizer before invoking its consumers.
                new ConstantInitial(10), // Construct the value consumed as input 1 to LargeNeighborhoodSearchOptimizer<int,int>.
                new SentinelDestroy(), // Construct the value consumed as input 2 to LargeNeighborhoodSearchOptimizer<int,int>.
                new SentinelRepair()); // Construct the value consumed as input 3 to LargeNeighborhoodSearchOptimizer<int,int>.

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new RejectPartialProblem(), // Construct the value consumed as input 1 to Optimize.
                new LargeNeighborhoodSearchParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    MaximumIterations = 1 // Bound the number of search updates this fixture can run.
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            9, // Supply the expected value from the fixture's contract.
            result.BestSolution); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void EvaluationBudgetStopsBeforeIncompleteCycleIsCounted() // Verify the scenario for evaluation budget stops before incomplete cycle is counted.
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new LargeNeighborhoodSearchOptimizer<int,int>( // Construct the value used for optimizer before invoking its consumers.
                new ConstantInitial(10), // Construct the value consumed as input 1 to LargeNeighborhoodSearchOptimizer<int,int>.
                new RecordingDestroy(new List<string>()), // Construct the value consumed as input 2 to LargeNeighborhoodSearchOptimizer<int,int>.
                new ImprovingRepair(new List<string>())); // Construct the value consumed as input 3 to LargeNeighborhoodSearchOptimizer<int,int>.

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new MinProblem(), // Construct the value consumed as input 1 to Optimize.
                new LargeNeighborhoodSearchParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    DestructionSize = 2, // Set the constructed object's destruction size before using it.
                    MaximumIterations = 10 // Bound the number of search updates this fixture can run.
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxEvaluationsStoppingCriterion(2), // Construct the value consumed as input 4 to Optimize.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            2, // Supply the expected value from the fixture's contract.
            result.Statistics.Evaluations); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0, // Supply the expected value from the fixture's contract.
            result.Statistics.Iterations); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "MaxEvaluations", // Supply the expected value from the fixture's contract.
            result.StopDecision.Criterion); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            9, // Supply the expected value from the fixture's contract.
            result.BestSolution); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void WorseningCandidateIsRejectedWithoutLosingBestSoFar() // Verify the scenario for worsening candidate is rejected without losing best so far.
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new LargeNeighborhoodSearchOptimizer<int,int>( // Construct the value used for optimizer before invoking its consumers.
                new ConstantInitial(10), // Construct the value consumed as input 1 to LargeNeighborhoodSearchOptimizer<int,int>.
                new RecordingDestroy(new List<string>()), // Construct the value consumed as input 2 to LargeNeighborhoodSearchOptimizer<int,int>.
                new WorseningRepair()); // Construct the value consumed as input 3 to LargeNeighborhoodSearchOptimizer<int,int>.

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new MinProblem(), // Construct the value consumed as input 1 to Optimize.
                new LargeNeighborhoodSearchParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    DestructionSize = 2, // Set the constructed object's destruction size before using it.
                    MaximumIterations = 1 // Bound the number of search updates this fixture can run.
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            10, // Supply the expected value from the fixture's contract.
            result.BestSolution); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            10.0, // Supply the expected value from the fixture's contract.
            result.BestFitness); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SameSeedProducesSameDestroyRepairTrajectory() // Verify the scenario for same seed produces same destroy repair trajectory.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<int> first = // Keep the first local to the operation that uses it below.
            RunSeeded(); // Use the result of RunSeeded as the first for subsequent work.

        OptimizationResult<int> second = // Keep the second local to the operation that uses it below.
            RunSeeded(); // Use the result of RunSeeded as the second for subsequent work.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            first.BestFitness, // Supply the expected value from the fixture's contract.
            second.BestFitness); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            first.BestSolution, // Supply the expected value from the fixture's contract.
            second.BestSolution); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            first.Statistics.Evaluations, // Supply the expected value from the fixture's contract.
            second.Statistics.Evaluations); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void StableIdCatalogAndTypedFactoryRegistrationAreAvailable() // Verify the scenario for stable id catalog and typed factory registration are available.
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "large-neighborhood-search-shaw-1998", // Supply the expected value from the fixture's contract.
            MetaheuristicAlgorithmIds.LargeNeighborhoodSearch); // Read the observed result to compare against the expectation.

        MetaheuristicCatalogEntry entry = // Keep the entry local to the operation that uses it below.
            MetaheuristicCatalog.GetRequired( // Compute entry from the inputs supplied in the following call.
                MetaheuristicAlgorithmIds.LargeNeighborhoodSearch); // Use MetaheuristicAlgorithmIds's large neighborhood search as an input to GetRequired.

        Assert.True( // Require the predicate below to hold for the resulting state.
            entry.RequiresComposition); // Use entry's requires composition as an input to True.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "10.1007/3-540-49481-2_30", // Supply the expected value from the fixture's contract.
            entry.Doi); // Read the observed result to compare against the expectation.

        var configured = // Keep the configured local to the operation that uses it below.
            new LargeNeighborhoodSearchOptimizer<int,int>( // Construct the value used for configured before invoking its consumers.
                new ConstantInitial(10), // Construct the value consumed as input 1 to LargeNeighborhoodSearchOptimizer<int,int>.
                new RecordingDestroy(new List<string>()), // Construct the value consumed as input 2 to LargeNeighborhoodSearchOptimizer<int,int>.
                new ImprovingRepair(new List<string>())); // Construct the value consumed as input 3 to LargeNeighborhoodSearchOptimizer<int,int>.

        MetaheuristicFactory.Register( // Perform the register operation before continuing with this path.
            MetaheuristicAlgorithmIds.LargeNeighborhoodSearch, // Use MetaheuristicAlgorithmIds's large neighborhood search as an input to Register.
            () => configured, // Provide the callback that supplies this argument's behavior when invoked.
            replace: true); // Set the replace input explicitly for Register.

        LargeNeighborhoodSearchOptimizer<int,int> created = // Keep the created local to the operation that uses it below.
            MetaheuristicFactory.Create<LargeNeighborhoodSearchOptimizer<int,int>>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.LargeNeighborhoodSearch); // Use MetaheuristicAlgorithmIds's large neighborhood search as an input to Create.

        Assert.Same( // Verify that the operation preserves reference identity.
            configured, // Supply configured as input 1 to Same.
            created); // Supply created as input 2 to Same.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void InvalidParametersAreRejected() // Verify the scenario for invalid parameters are rejected.
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => // Defer the invalid call until the assertion can observe its exception.
                new LargeNeighborhoodSearchParameters // Check the preconditions enforced by Validate before continuing.
                { // Supply the configuration values before the constructed object is used.
                    DestructionSize = 0 // Set the constructed object's destruction size before using it.
                }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => // Defer the invalid call until the assertion can observe its exception.
                new LargeNeighborhoodSearchParameters // Check the preconditions enforced by Validate before continuing.
                { // Supply the configuration values before the constructed object is used.
                    MaximumIterations = 0 // Bound the number of search updates this fixture can run.
                }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationResult<int> RunSeeded() // Expose the result of run seeded through the OptimizationResult<int> contract.
    { // Prepare the local state needed to produce the result of RunSeeded.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new LargeNeighborhoodSearchOptimizer<int,int>( // Construct the value used for optimizer before invoking its consumers.
                new ConstantInitial(20), // Construct the value consumed as input 1 to LargeNeighborhoodSearchOptimizer<int,int>.
                new RandomDestroy(), // Construct the value consumed as input 2 to LargeNeighborhoodSearchOptimizer<int,int>.
                new RandomRepair()); // Construct the value consumed as input 3 to LargeNeighborhoodSearchOptimizer<int,int>.

        return optimizer.Optimize( // Return the result of the operation configured by the following arguments.
            new MinProblem(), // Construct the value consumed as input 1 to Optimize.
            new LargeNeighborhoodSearchParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                DestructionSize = 3, // Set the constructed object's destruction size before using it.
                MaximumIterations = 8 // Bound the number of search updates this fixture can run.
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
            new OptimizationOptions { Seed = 20260822UL }, // Control the input random stream so repeated runs can be compared.
            cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.
    } // End RunSeeded after resolving its result or failure path.

    private sealed class CountingRandomSource : IRandomSource // Provide the IRandomSource contract through CountingRandomSource.
    { // Keep scenario setup and checks for CountingRandomSource together.
        private readonly double _nextDouble; // Retain the fixture's next double for use across its operations.

        public CountingRandomSource( // Initialize a CountingRandomSource with the state supplied by its caller.
            double nextDouble) // Receive the next double through the double contract.
        { // Establish the initial state of CountingRandomSource.
            if (!double.IsFinite(nextDouble) || // Reject the invalid input or state before the remaining operation can use it.
                nextDouble < 0.0 || // Allow this condition as an alternative to the preceding predicate.
                nextDouble >= 1.0) // Allow this final alternative to satisfy the branch condition.
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new ArgumentOutOfRangeException(nameof(nextDouble)); // Stop this path and report the exception instead of returning a partial result.
            } // Keep the validation failure inside the guard condition.

            _nextDouble = // Set the next double for later work on this path.
                nextDouble; // Use this value for the next double update.
        } // Complete CountingRandomSource construction after its initialization steps.

        public ulong Seed => // Expose the seed through this member.
            0UL; // Resolve the value returned as the seed.

        public int NextDoubleCalls { get; private set; } // Expose the next double calls through this member.

        public ulong NextUInt64() => // Expose the result of next uint64 through the ulong contract.
            0UL; // Produce the result of NextUInt64 from this expression.

        public double NextDouble() // Supply controlled floating-point draws for the scenario.
        { // Prepare the local state needed to produce the result of NextDouble.
            NextDoubleCalls++; // Advance the next double calls after processing the current value.

            return _nextDouble; // Pass the resulting next double back to the caller.
        } // End NextDouble after resolving its result or failure path.

        public int NextInt32( // Implement the integer draw contract used by the controlled random fixture.
            int exclusiveMax) // Receive the exclusive max through the int contract.
        { // Prepare the local state needed to produce the result of NextInt32.
            if (exclusiveMax <= 0) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentOutOfRangeException(nameof(exclusiveMax)); // Stop this path and report the exception instead of returning a partial result.
            } // Continue into the operation only when the guard permits it.

            return 0; // Use this fixed outcome to exercise the caller's handling of the fixture.
        } // End NextInt32 after resolving its result or failure path.

        public int NextInt32( // Implement the integer draw contract used by the controlled random fixture.
            int inclusiveMin, // Receive the inclusive min through the int contract.
            int exclusiveMax) // Receive the exclusive max through the int contract.
        { // Prepare the local state needed to produce the result of NextInt32.
            if (inclusiveMin >= exclusiveMax) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentOutOfRangeException(nameof(exclusiveMax)); // Stop this path and report the exception instead of returning a partial result.
            } // Continue into the operation only when the guard permits it.

            return inclusiveMin; // Pass the resulting inclusive min back to the caller.
        } // End NextInt32 after resolving its result or failure path.

        public void Fill( // Perform fill using the supplied inputs.
            Span<byte> buffer) // Use the search workspace supplied by the caller.
        { // Limit intermediate state for Fill to the current operation.
            buffer.Clear(); // Discard the previous contents before this storage is reused.
        } // Return control to the caller after Fill completes.
    } // End the fixture scope for CountingRandomSource.

    private sealed class MinProblem : IOptimizationProblem<int> // Provide the IOptimizationProblem<int> contract through MinProblem.
    { // Keep scenario setup and checks for MinProblem together.
        public OptimizationSense Sense => // Expose the sense through this member.
            OptimizationSense.Minimize; // Resolve the value returned as the sense.

        public double Evaluate( // Compute the objective or decision for the state supplied by the caller.
            int solution) => // Use the solution representation supplied by the caller.
            solution; // Use the supplied integer value directly as the fixture objective.
    } // End the fixture scope for MinProblem.

    private sealed class RejectPartialProblem : IOptimizationProblem<int> // Provide the IOptimizationProblem<int> contract through RejectPartialProblem.
    { // Keep scenario setup and checks for RejectPartialProblem together.
        public OptimizationSense Sense => // Expose the sense through this member.
            OptimizationSense.Minimize; // Resolve the value returned as the sense.

        public double Evaluate( // Compute the objective or decision for the state supplied by the caller.
            int solution) // Use the solution representation supplied by the caller.
        { // Prepare the local state needed to produce the result of Evaluate.
            if (solution < 0) // Handle a negative value for the solution representation.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "A partial solution was evaluated."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Continue into the operation only when the guard permits it.

            return solution; // Return the solution representation to the caller.
        } // End Evaluate after resolving its result or failure path.
    } // End the fixture scope for RejectPartialProblem.

    private sealed class ConstantInitial : // Keep the fixture inputs and operations supplied by ConstantInitial together.
        INeighborhoodSearchInitialSolutionGenerator<int> // Provide the INeighborhoodSearchInitialSolutionGenerator<int> contract through this implementation.
    { // Keep scenario setup and checks for ConstantInitial together.
        private readonly int _value; // Retain the fixture's value for use across its operations.

        public ConstantInitial( // Initialize a ConstantInitial with the state supplied by its caller.
            int value) // Receive the value through the int contract.
        { // Establish the initial state of ConstantInitial.
            // Store the value used by later fixture operations.
            _value =
                value; // Use this value for the value update.
        } // Complete ConstantInitial construction after its initialization steps.

        public int Create( // Construct the  consumed by the caller.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            _value; // Produce the result of Create from this expression.
    } // End the fixture scope for ConstantInitial.

    private sealed class RecordingDestroy : // Keep the fixture inputs and operations supplied by RecordingDestroy together.
        ILargeNeighborhoodDestroyOperator<int,int> // Provide the ILargeNeighborhoodDestroyOperator<int,int> contract through this implementation.
    { // Keep scenario setup and checks for RecordingDestroy together.
        private readonly List<string> _trace; // Retain the shared trace used to check the order of fixture operations.

        public RecordingDestroy( // Initialize a RecordingDestroy with the state supplied by its caller.
            List<string> trace) // Receive the trace through the List<string> contract.
        { // Establish the initial state of RecordingDestroy.
            // Keep the shared trace used to check the order of fixture operations.
            _trace =
                trace; // Use this value for the trace update.
        } // Complete RecordingDestroy construction after its initialization steps.

        public int Destroy( // Apply the fixture's destruction operation and return the information removed.
            ref int partialSolution, // Permit the fixture to mutate the partial integer candidate during construction.
            int destructionSize, // Use the caller's destruction size to scope this operation.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Prepare the local state needed to produce the result of Destroy.
            _trace.Add( // Retain the supplied entry in the destination collection.
                $"destroy:{destructionSize}"); // Apply Add at this point before continuing.

            partialSolution -= // Remove this contribution from the partial solution.
                destructionSize; // Use this value for the partial solution update.

            return destructionSize; // Pass the resulting destruction size back to the caller.
        } // End Destroy after resolving its result or failure path.
    } // End the fixture scope for RecordingDestroy.

    private sealed class ImprovingRepair : // Keep the fixture inputs and operations supplied by ImprovingRepair together.
        ILargeNeighborhoodRepairOperator<int,int> // Provide the ILargeNeighborhoodRepairOperator<int,int> contract through this implementation.
    { // Keep scenario setup and checks for ImprovingRepair together.
        private readonly List<string> _trace; // Retain the shared trace used to check the order of fixture operations.

        public ImprovingRepair( // Initialize a ImprovingRepair with the state supplied by its caller.
            List<string> trace) // Receive the trace through the List<string> contract.
        { // Establish the initial state of ImprovingRepair.
            // Keep the shared trace used to check the order of fixture operations.
            _trace =
                trace; // Use this value for the trace update.
        } // Complete ImprovingRepair construction after its initialization steps.

        public void Repair( // Apply the fixture repair that enforces the representation's required state.
            ref int partialSolution, // Permit the fixture to mutate the partial integer candidate during construction.
            in int removedComponents, // Receive the removed components through the int contract.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Apply the proposed operation to the supplied candidate or state.
            _trace.Add( // Retain the supplied entry in the destination collection.
                $"repair:{removedComponents}"); // Apply Add at this point before continuing.

            partialSolution += // Accumulate this contribution in the partial solution.
                removedComponents - // Use the removed components as the starting value of the difference.
                1; // Subtract this value from the first term.
        } // End the update before the surrounding search consumes the resulting state.
    } // End the fixture scope for ImprovingRepair.

    private sealed class WorseningRepair : // Keep the fixture inputs and operations supplied by WorseningRepair together.
        ILargeNeighborhoodRepairOperator<int,int> // Provide the ILargeNeighborhoodRepairOperator<int,int> contract through this implementation.
    { // Keep scenario setup and checks for WorseningRepair together.
        public void Repair( // Apply the fixture repair that enforces the representation's required state.
            ref int partialSolution, // Permit the fixture to mutate the partial integer candidate during construction.
            in int removedComponents, // Receive the removed components through the int contract.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Apply the proposed operation to the supplied candidate or state.
            partialSolution += // Accumulate this contribution in the partial solution.
                removedComponents + // Include the removed components in the accumulated sum.
                2; // Include this value in the accumulated sum.
        } // End the update before the surrounding search consumes the resulting state.
    } // End the fixture scope for WorseningRepair.

    private sealed class SentinelDestroy : // Keep the fixture inputs and operations supplied by SentinelDestroy together.
        ILargeNeighborhoodDestroyOperator<int,int> // Provide the ILargeNeighborhoodDestroyOperator<int,int> contract through this implementation.
    { // Keep scenario setup and checks for SentinelDestroy together.
        public int Destroy( // Apply the fixture's destruction operation and return the information removed.
            ref int partialSolution, // Permit the fixture to mutate the partial integer candidate during construction.
            int destructionSize, // Use the caller's destruction size to scope this operation.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Prepare the local state needed to produce the result of Destroy.
            partialSolution = // Set the partial solution for later work on this path.
                -999; // Use this value for the partial solution update.

            return destructionSize; // Pass the resulting destruction size back to the caller.
        } // End Destroy after resolving its result or failure path.
    } // End the fixture scope for SentinelDestroy.

    private sealed class SentinelRepair : // Keep the fixture inputs and operations supplied by SentinelRepair together.
        ILargeNeighborhoodRepairOperator<int,int> // Provide the ILargeNeighborhoodRepairOperator<int,int> contract through this implementation.
    { // Keep scenario setup and checks for SentinelRepair together.
        public void Repair( // Apply the fixture repair that enforces the representation's required state.
            ref int partialSolution, // Permit the fixture to mutate the partial integer candidate during construction.
            in int removedComponents, // Receive the removed components through the int contract.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Apply the proposed operation to the supplied candidate or state.
            // Replace the partial solution with the value produced by this fixture.
            partialSolution =
                9; // Use this value for the partial solution update.
        } // End the update before the surrounding search consumes the resulting state.
    } // End the fixture scope for SentinelRepair.

    private sealed class RandomDestroy : // Keep the fixture inputs and operations supplied by RandomDestroy together.
        ILargeNeighborhoodDestroyOperator<int,int> // Provide the ILargeNeighborhoodDestroyOperator<int,int> contract through this implementation.
    { // Keep scenario setup and checks for RandomDestroy together.
        public int Destroy( // Apply the fixture's destruction operation and return the information removed.
            ref int partialSolution, // Permit the fixture to mutate the partial integer candidate during construction.
            int destructionSize, // Use the caller's destruction size to scope this operation.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Prepare the local state needed to produce the result of Destroy.
            int removed = // Keep the removed local to the operation that uses it below.
                destructionSize + // Include the destruction size in the accumulated sum.
                random.NextInt32(0, 3); // Draw an integer from the current random source.

            partialSolution -= // Remove this contribution from the partial solution.
                removed; // Use this value for the partial solution update.

            return removed; // Pass the resulting removed back to the caller.
        } // End Destroy after resolving its result or failure path.
    } // End the fixture scope for RandomDestroy.

    private sealed class RandomRepair : // Keep the fixture inputs and operations supplied by RandomRepair together.
        ILargeNeighborhoodRepairOperator<int,int> // Provide the ILargeNeighborhoodRepairOperator<int,int> contract through this implementation.
    { // Keep scenario setup and checks for RandomRepair together.
        public void Repair( // Apply the fixture repair that enforces the representation's required state.
            ref int partialSolution, // Permit the fixture to mutate the partial integer candidate during construction.
            in int removedComponents, // Receive the removed components through the int contract.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Apply the proposed operation to the supplied candidate or state.
            partialSolution += // Accumulate this contribution in the partial solution.
                removedComponents - // Use the removed components as the starting value of the difference.
                random.NextInt32(0, 2); // Draw an integer from the current random source.
        } // End the update before the surrounding search consumes the resulting state.
    } // End the fixture scope for RandomRepair.
} // End the fixture scope for LargeNeighborhoodSearchTests.
