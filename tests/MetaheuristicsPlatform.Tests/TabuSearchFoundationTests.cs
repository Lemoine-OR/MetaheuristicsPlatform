using MetaheuristicsPlatform.Algorithms.TS; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Neighborhoods; // Use the shared neighborhood definition and candidate enumeration contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using MetaheuristicsPlatform.Trajectory.Moves; // Use the platform contracts for proposing, evaluating, and applying moves.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class TabuSearchFoundationTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for TabuSearchFoundationTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void ExpirationMemoryHonorsInclusiveTenureBoundary() // Verify the scenario for expiration memory honors inclusive tenure boundary.
    { // Set up the input and exercise the contract under test.
        var memory = new ExpirationTabuMemory<int>(); // Keep the memory local to the operation that uses it below.
        int attribute = 7; // Keep the attribute local to the operation that uses it below.
        memory.Register(in attribute, tabuUntilIteration: 3); // Perform the register operation before continuing with this path.

        Assert.True(memory.IsTabu(in attribute, iteration: 1)); // Require the predicate for this scenario to hold.
        Assert.True(memory.IsTabu(in attribute, iteration: 3)); // Require the predicate for this scenario to hold.

        memory.Advance(iteration: 4); // Perform the advance operation before continuing with this path.
        Assert.False(memory.IsTabu(in attribute, iteration: 4)); // Require the predicate for this rejection case to be false.
        Assert.Equal(0, memory.Count); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ExpirationMemoryCleansNonMonotonicVaryingTenuresInExpirationOrder() // Verify the scenario for expiration memory cleans non monotonic varying tenures in expiration order.
    { // Set up the input and exercise the contract under test.
        var memory = new ExpirationTabuMemory<int>(); // Keep the memory local to the operation that uses it below.
        int longLived = 1; // Keep the long lived local to the operation that uses it below.
        int shortLived = 2; // Keep the short lived local to the operation that uses it below.

        memory.Register(in longLived, tabuUntilIteration: 10); // Perform the register operation before continuing with this path.
        memory.Register(in shortLived, tabuUntilIteration: 5); // Perform the register operation before continuing with this path.

        memory.Advance(iteration: 6); // Perform the advance operation before continuing with this path.

        Assert.True(memory.IsTabu(in longLived, iteration: 6)); // Require the predicate for this scenario to hold.
        Assert.False(memory.IsTabu(in shortLived, iteration: 6)); // Require the predicate for this rejection case to be false.
        Assert.Equal(1, memory.Count); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ExpirationMemoryIgnoresStalePriorityRecordAfterReregistration() // Verify the scenario for expiration memory ignores stale priority record after reregistration.
    { // Set up the input and exercise the contract under test.
        var memory = new ExpirationTabuMemory<int>(); // Keep the memory local to the operation that uses it below.
        int attribute = 5; // Keep the attribute local to the operation that uses it below.
        memory.Register(in attribute, tabuUntilIteration: 2); // Perform the register operation before continuing with this path.
        memory.Register(in attribute, tabuUntilIteration: 5); // Perform the register operation before continuing with this path.

        memory.Advance(iteration: 3); // Perform the advance operation before continuing with this path.

        Assert.True(memory.IsTabu(in attribute, iteration: 3)); // Require the predicate for this scenario to hold.
        Assert.Equal(1, memory.Count); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void BestSoFarAspirationUsesOptimizationSense() // Verify the scenario for best so far aspiration uses optimization sense.
    { // Set up the input and exercise the contract under test.
        var criterion = new BestSoFarAspirationCriterion(); // Keep the criterion local to the operation that uses it below.
        var minimize = new TabuAspirationContext(1, 1, 10.0, 5.0, 4.0); // Keep the minimize local to the operation that uses it below.
        var maximize = new TabuAspirationContext(1, 1, 10.0, 15.0, 16.0); // Keep the maximize local to the operation that uses it below.

        Assert.True(criterion.IsAspirational(in minimize, OptimizationSense.Minimize)); // Require the predicate for this scenario to hold.
        Assert.True(criterion.IsAspirational(in maximize, OptimizationSense.Maximize)); // Require the predicate for this scenario to hold.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void NoAspirationEnablesPreEvaluationTabuRejection() // Verify the scenario for no aspiration enables pre evaluation tabu rejection.
    { // Set up the input and exercise the contract under test.
        var criterion = new NoTabuAspirationCriterion(); // Keep the criterion local to the operation that uses it below.
        Assert.False(criterion.RequiresCandidateObjective); // Require the predicate for this rejection case to be false.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void FixedTenureReturnsConfiguredValue() // Verify the scenario for fixed tenure returns configured value.
    { // Set up the input and exercise the contract under test.
        var policy = new FixedTabuTenurePolicy(9); // Keep the policy local to the operation that uses it below.
        var context = new TabuTenureContext(1, 3.0, 2.0, 2.0, 2, 0, 0); // Keep the context local to the operation that uses it below.
        var random = new Xoshiro256StarStarRandomSource(123UL); // Keep the random local to the operation that uses it below.

        Assert.Equal(9, policy.GetTenure(in context, random)); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void UniformRandomTenureStaysInsideInclusiveBounds() // Verify the scenario for uniform random tenure stays inside inclusive bounds.
    { // Set up the input and exercise the contract under test.
        var policy = new UniformRandomTabuTenurePolicy(3, 6); // Keep the policy local to the operation that uses it below.
        var context = new TabuTenureContext(1, 3.0, 2.0, 2.0, 2, 0, 0); // Keep the context local to the operation that uses it below.
        var random = new Xoshiro256StarStarRandomSource(123UL); // Keep the random local to the operation that uses it below.

        for (int i = 0; i < 100; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            int tenure = policy.GetTenure(in context, random); // Keep the tenure local to the operation that uses it below.
            Assert.InRange(tenure, 3, 6); // Verify that the observed value lies within the specified interval.
        } // Finish the current indexed update before advancing i.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ParametersRejectInvalidTenures() // Verify the scenario for parameters reject invalid tenures.
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new TabuSearchParameters { FixedTabuTenure = 0 }.Validate()); // Defer the invalid call until the assertion can observe its exception.

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new TabuSearchParameters // Defer the invalid call until the assertion can observe its exception.
            { // Supply the configuration values before the constructed object is used.
                RandomTenureMinimum = 5, // Set the constructed object's random tenure minimum before using it.
                RandomTenureMaximum = 4 // Set the constructed object's random tenure maximum before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ExactDeltaPathAppliesOnlySelectedMove() // Verify the scenario for exact delta path applies only selected move.
    { // Set up the input and exercise the contract under test.
        var moveOperator = new CountingMoveOperator(); // Keep the move operator local to the operation that uses it below.
        var optimizer = CreateOptimizer( // Keep the optimizer local to the operation that uses it below.
            moveOperator, // Carry the computed move operator into CreateOptimizer.
            deltaEvaluator: new QuadraticDeltaEvaluator(), // Set the delta evaluator input explicitly for CreateOptimizer.
            memoryFactory: null); // Set the memory factory input explicitly for CreateOptimizer.

        OptimizationResult<int> result = optimizer.Optimize( // Retain the integer optimization result for the assertions that follow.
            new QuadraticProblem(target: 2), // Construct the value consumed as input 1 to Optimize.
            new TabuSearchParameters { FixedTabuTenure = 2 }, // Construct the value consumed as input 2 to Optimize.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxIterationsStoppingCriterion(1), // Construct the value consumed as input 4 to Optimize.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(1, moveOperator.ApplyCount); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0, moveOperator.UndoCount); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1, result.Statistics.Iterations); // Check how many iterations the run actually completed.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void EvaluationBudgetStopsInsideNeighborhoodScanWithoutOvershoot() // Verify the scenario for evaluation budget stops inside neighborhood scan without overshoot.
    { // Set up the input and exercise the contract under test.
        var moveOperator = new CountingMoveOperator(); // Keep the move operator local to the operation that uses it below.
        var optimizer = CreateOptimizer( // Keep the optimizer local to the operation that uses it below.
            moveOperator, // Carry the computed move operator into CreateOptimizer.
            deltaEvaluator: new QuadraticDeltaEvaluator(), // Set the delta evaluator input explicitly for CreateOptimizer.
            memoryFactory: null); // Set the memory factory input explicitly for CreateOptimizer.

        OptimizationResult<int> result = optimizer.Optimize( // Retain the integer optimization result for the assertions that follow.
            new QuadraticProblem(target: 2), // Construct the value consumed as input 1 to Optimize.
            new TabuSearchParameters { FixedTabuTenure = 2 }, // Construct the value consumed as input 2 to Optimize.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(2), // Construct the value consumed as input 4 to Optimize.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal("MaxEvaluations", result.StopDecision.Criterion); // Compare the observed result with the fixture's expectation.
        Assert.Equal(2, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
        Assert.Equal(0, result.Statistics.Iterations); // Check how many iterations the run actually completed.
        Assert.Equal(0, moveOperator.ApplyCount); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void FullEvaluationPathUsesApplyUndoForCandidatesThenAppliesWinnerOnce() // Verify the scenario for full evaluation path uses apply undo for candidates then applies winner once.
    { // Set up the input and exercise the contract under test.
        var moveOperator = new CountingMoveOperator(); // Keep the move operator local to the operation that uses it below.
        var optimizer = CreateOptimizer( // Keep the optimizer local to the operation that uses it below.
            moveOperator, // Carry the computed move operator into CreateOptimizer.
            deltaEvaluator: null, // Set the delta evaluator input explicitly for CreateOptimizer.
            memoryFactory: null); // Set the memory factory input explicitly for CreateOptimizer.

        OptimizationResult<int> result = optimizer.Optimize( // Retain the integer optimization result for the assertions that follow.
            new QuadraticProblem(target: 2), // Construct the value consumed as input 1 to Optimize.
            new TabuSearchParameters { FixedTabuTenure = 2 }, // Construct the value consumed as input 2 to Optimize.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxIterationsStoppingCriterion(1), // Construct the value consumed as input 4 to Optimize.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(3, moveOperator.ApplyCount); // Compare the observed result with the fixture's expectation.
        Assert.Equal(2, moveOperator.UndoCount); // Compare the observed result with the fixture's expectation.
        Assert.Equal(3, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void BestAdmissibleSelectionCanMoveThroughWorseningSolution() // Verify the scenario for best admissible selection can move through worsening solution.
    { // Set up the input and exercise the contract under test.
        var optimizer = CreateOptimizer( // Keep the optimizer local to the operation that uses it below.
            new CountingMoveOperator(), // Construct the value consumed as input 1 to CreateOptimizer.
            deltaEvaluator: new LandscapeDeltaEvaluator(), // Set the delta evaluator input explicitly for CreateOptimizer.
            memoryFactory: null, // Set the memory factory input explicitly for CreateOptimizer.
            initialValue: 1); // Set the initial value input explicitly for CreateOptimizer.

        OptimizationResult<int> result = optimizer.Optimize( // Retain the integer optimization result for the assertions that follow.
            new LandscapeProblem(), // Construct the value consumed as input 1 to Optimize.
            new TabuSearchParameters { FixedTabuTenure = 2 }, // Construct the value consumed as input 2 to Optimize.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxIterationsStoppingCriterion(2), // Construct the value consumed as input 4 to Optimize.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(-1.0, result.BestFitness, precision: 12); // Compare the observed result with the fixture's expectation.
        Assert.Equal(3, result.BestSolution); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void BestSoFarAspirationReleasesImprovingTabuCandidate() // Verify the scenario for best so far aspiration releases improving tabu candidate.
    { // Set up the input and exercise the contract under test.
        var optimizer = CreateOptimizer( // Keep the optimizer local to the operation that uses it below.
            new CountingMoveOperator(), // Construct the value consumed as input 1 to CreateOptimizer.
            deltaEvaluator: new QuadraticDeltaEvaluator(), // Set the delta evaluator input explicitly for CreateOptimizer.
            memoryFactory: _ => new AlwaysTabuMemory<int>()); // Set the memory factory input explicitly for CreateOptimizer.

        OptimizationResult<int> result = optimizer.Optimize( // Retain the integer optimization result for the assertions that follow.
            new QuadraticProblem(target: 2), // Construct the value consumed as input 1 to Optimize.
            new TabuSearchParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                FixedTabuTenure = 2, // Set the constructed object's fixed tabu tenure before using it.
                AspirationCriterionKind = TabuAspirationCriterionKind.BestSoFar // Set the constructed object's aspiration criterion kind before using it.
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxIterationsStoppingCriterion(1), // Construct the value consumed as input 4 to Optimize.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.True(result.BestFitness < 4.0); // Require the predicate for this scenario to hold.
        Assert.Equal(1, result.Statistics.Iterations); // Check how many iterations the run actually completed.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DisabledAspirationSkipsObjectiveEvaluationForTabuCandidate() // Verify the scenario for disabled aspiration skips objective evaluation for tabu candidate.
    { // Set up the input and exercise the contract under test.
        var optimizer = CreateOptimizer( // Keep the optimizer local to the operation that uses it below.
            new CountingMoveOperator(), // Construct the value consumed as input 1 to CreateOptimizer.
            deltaEvaluator: new QuadraticDeltaEvaluator(), // Set the delta evaluator input explicitly for CreateOptimizer.
            memoryFactory: _ => new AlwaysTabuMemory<int>()); // Set the memory factory input explicitly for CreateOptimizer.

        OptimizationResult<int> result = optimizer.Optimize( // Retain the integer optimization result for the assertions that follow.
            new QuadraticProblem(target: 2), // Construct the value consumed as input 1 to Optimize.
            new TabuSearchParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                FixedTabuTenure = 2, // Set the constructed object's fixed tabu tenure before using it.
                AspirationCriterionKind = TabuAspirationCriterionKind.None // Set the constructed object's aspiration criterion kind before using it.
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxIterationsStoppingCriterion(10), // Construct the value consumed as input 4 to Optimize.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal("NoAdmissibleMove", result.StopDecision.Criterion); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SearchReachesBestAlongSimpleLine() // Verify the scenario for search reaches best along simple line.
    { // Set up the input and exercise the contract under test.
        var optimizer = CreateOptimizer( // Keep the optimizer local to the operation that uses it below.
            new CountingMoveOperator(), // Construct the value consumed as input 1 to CreateOptimizer.
            deltaEvaluator: new QuadraticDeltaEvaluator(target: 3), // Set the delta evaluator input explicitly for CreateOptimizer.
            memoryFactory: null); // Set the memory factory input explicitly for CreateOptimizer.

        OptimizationResult<int> result = optimizer.Optimize( // Retain the integer optimization result for the assertions that follow.
            new QuadraticProblem(target: 3), // Construct the value consumed as input 1 to Optimize.
            new TabuSearchParameters { FixedTabuTenure = 2 }, // Construct the value consumed as input 2 to Optimize.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxIterationsStoppingCriterion(3), // Construct the value consumed as input 4 to Optimize.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(0.0, result.BestFitness, precision: 12); // Compare the observed result with the fixture's expectation.
        Assert.Equal(3, result.BestSolution); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DescriptorClassifiesTabuSearchAsMemoryBasedTrajectoryMethod() // Verify the scenario for descriptor classifies tabu search as memory based trajectory method.
    { // Set up the input and exercise the contract under test.
        var optimizer = CreateOptimizer( // Keep the optimizer local to the operation that uses it below.
            new CountingMoveOperator(), // Construct the value consumed as input 1 to CreateOptimizer.
            deltaEvaluator: new QuadraticDeltaEvaluator(), // Set the delta evaluator input explicitly for CreateOptimizer.
            memoryFactory: null); // Set the memory factory input explicitly for CreateOptimizer.

        Assert.Equal("tabu-search-glover", optimizer.Descriptor.Id); // Compare the observed result with the fixture's expectation.
        Assert.True((optimizer.Descriptor.Mechanisms & // Require the predicate for this scenario to hold.
                     MetaheuristicsPlatform.Classification.MetaheuristicMechanism.MemoryBased) != 0); // Keep only the bits enabled by both operands.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void CatalogExposesStableTabuSearchId() // Verify the scenario for catalog exposes stable tabu search id.
    { // Set up the input and exercise the contract under test.
        var entry = MetaheuristicCatalog.GetRequired(MetaheuristicAlgorithmIds.TabuSearch); // Keep the entry local to the operation that uses it below.
        Assert.Equal("tabu-search-glover", entry.Id); // Compare the observed result with the fixture's expectation.
        Assert.True(entry.RequiresComposition); // Require the predicate for this scenario to hold.
    } // End the scenario after all assertions have been evaluated.

    private static TabuSearchOptimizer<int, StepMove, int, int, LineEnumerator> // Construct the optimizer consumed by the caller.
        CreateOptimizer( // Expose the result of create optimizer through the TabuSearchOptimizer<int, StepMove, int, int, LineEnumerator> contract.
            CountingMoveOperator moveOperator, // Receive the move operator through the CountingMoveOperator contract.
            IMoveObjectiveDeltaEvaluator<int, StepMove>? deltaEvaluator, // Receive the delta evaluator through the IMoveObjectiveDeltaEvaluator<int, StepMove>? contract.
            Func<int, ITabuMemory<int>>? memoryFactory, // Receive the memory factory through the Func<int, ITabuMemory<int>>? contract.
            int initialValue = 0) => // Receive the initial value through the int contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            new DelegateTabuSearchInitialSolutionGenerator<int>((_, _) => initialValue), // Construct the value consumed as input 1 to the enclosing constructor.
            new LineNeighborhood(), // Construct the value consumed as input 2 to the enclosing constructor.
            moveOperator, // Supply moveOperator as input 3 to the enclosing constructor.
            new LineAttributeProvider(), // Construct the value consumed as input 4 to the enclosing constructor.
            deltaEvaluator, // Supply deltaEvaluator as input 5 to the enclosing constructor.
            memoryFactory: memoryFactory); // Set the memory factory input explicitly for the target-typed constructor.

    private readonly struct StepMove // Keep the fixture inputs and operations supplied by StepMove together.
    { // Keep scenario setup and checks for StepMove together.
        public StepMove(int delta) => Delta = delta; // Initialize the state owned by this StepMove instance.
        public int Delta { get; } // Expose the delta through this member.
    } // End the fixture scope for StepMove.

    private struct LineEnumerator : INeighborhoodEnumerator<StepMove> // Provide the INeighborhoodEnumerator<StepMove> contract through LineEnumerator.
    { // Keep scenario setup and checks for LineEnumerator together.
        private int _index; // Retain the fixture's index for use across its operations.

        public bool MoveNext(out StepMove move) // Expose the result of move next through the bool contract.
        { // Prepare the local state needed to produce the result of MoveNext.
            _index++; // Advance the index after processing the current value.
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

    private sealed class LineNeighborhood : // Keep the fixture inputs and operations supplied by LineNeighborhood together.
        IEnumeratedNeighborhood<int, StepMove, LineEnumerator> // Provide the IEnumeratedNeighborhood<int, StepMove, LineEnumerator> contract through this implementation.
    { // Keep scenario setup and checks for LineNeighborhood together.
        public LineEnumerator GetEnumerator(in int solution) => new(); // Expose the result of get enumerator through the LineEnumerator contract.
    } // End the fixture scope for LineNeighborhood.

    private sealed class CountingMoveOperator : // Keep the fixture inputs and operations supplied by CountingMoveOperator together.
        IReversibleMoveOperator<int, StepMove, int> // Provide the IReversibleMoveOperator<int, StepMove, int> contract through this implementation.
    { // Keep scenario setup and checks for CountingMoveOperator together.
        public int ApplyCount { get; private set; } // Expose the apply count through this member.
        public int UndoCount { get; private set; } // Expose the undo count through this member.

        public int CaptureUndo(in int solution, in StepMove move) => solution; // Expose the result of capture undo through the int contract.

        public void Apply(ref int solution, in StepMove move) // Apply the selected operation to the supplied candidate or search state.
        { // Apply the proposed operation to the supplied candidate or state.
            ApplyCount++; // Advance the apply count before processing the next candidate.
            solution += move.Delta; // Accumulate this contribution in the solution representation.
        } // End the update before the surrounding search consumes the resulting state.

        public void Undo(ref int solution, in StepMove move, in int undo) // Restore the state associated with the earlier change using the supplied undo information.
        { // Limit intermediate state for Undo to the current operation.
            UndoCount++; // Advance the undo count before processing the next candidate.
            solution = undo; // Update the solution representation for the current search step.
        } // Return control to the caller after Undo completes.
    } // End the fixture scope for CountingMoveOperator.

    private sealed class LineAttributeProvider : // Keep the fixture inputs and operations supplied by LineAttributeProvider together.
        ITabuAttributeProvider<int, StepMove, int> // Provide the ITabuAttributeProvider<int, StepMove, int> contract through this implementation.
    { // Keep scenario setup and checks for LineAttributeProvider together.
        public int GetCandidateAttribute(in int solution, in StepMove move) => // Expose the result of get candidate attribute through the int contract.
            solution + move.Delta; // Include the solution representation as an additive contribution.

        public int GetAttributeToForbid(in int solution, in StepMove move) => // Expose the result of get attribute to forbid through the int contract.
            solution; // Produce the result of GetAttributeToForbid from this expression.
    } // End the fixture scope for LineAttributeProvider.

    private sealed class QuadraticProblem : IOptimizationProblem<int> // Provide the IOptimizationProblem<int> contract through QuadraticProblem.
    { // Keep scenario setup and checks for QuadraticProblem together.
        private readonly int _target; // Retain the fixture's target for use across its operations.
        public QuadraticProblem(int target) => _target = target; // Initialize the state owned by this QuadraticProblem instance.
        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.
        public double Evaluate(int solution) => // Score the fixture's integer representation through its objective contract.
            (solution - _target) * (double)(solution - _target); // Produce the result of Evaluate from this expression.
    } // End the fixture scope for QuadraticProblem.

    private sealed class QuadraticDeltaEvaluator : // Keep the fixture inputs and operations supplied by QuadraticDeltaEvaluator together.
        IMoveObjectiveDeltaEvaluator<int, StepMove> // Provide the IMoveObjectiveDeltaEvaluator<int, StepMove> contract through this implementation.
    { // Keep scenario setup and checks for QuadraticDeltaEvaluator together.
        private readonly int _target; // Retain the fixture's target for use across its operations.

        public QuadraticDeltaEvaluator(int target = 2) => _target = target; // Initialize the state owned by this QuadraticDeltaEvaluator instance.

        public bool TryEvaluateCandidateObjective( // Attempt a candidate evaluation and use the success flag to indicate whether an objective is available.
            in int solution, // Read the integer fixture state without replacing it.
            double currentObjective, // Receive the objective already associated with the incumbent solution.
            in StepMove move, // Receive the move through the StepMove contract.
            out double candidateObjective) // Use the proposed candidate objective supplied by the caller.
        { // Attempt the operation while keeping an explicit outcome for the caller.
            int candidate = solution + move.Delta; // Keep the candidate local to the operation that uses it below.
            candidateObjective = (candidate - _target) * (double)(candidate - _target); // Update the proposed candidate objective for the current search step.
            return true; // Report that the attempted operation succeeded.
        } // Return the outcome after resolving the method's success and failure paths.
    } // End the fixture scope for QuadraticDeltaEvaluator.

    private sealed class LandscapeProblem : IOptimizationProblem<int> // Provide the IOptimizationProblem<int> contract through LandscapeProblem.
    { // Keep scenario setup and checks for LandscapeProblem together.
        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.
        public double Evaluate(int solution) => Landscape(solution); // Compute the objective or decision for the state supplied by the caller.
        public static double Landscape(int x) => x switch // Select the case or result associated with the current selector value.
        { // Choose an outcome according to the incoming mode or category.
            -1 => 4.0, // Supply the result associated with this explicit selector value.
            0 => 3.0, // Supply the result associated with this explicit selector value.
            1 => 0.0, // Supply the result associated with this explicit selector value.
            2 => 2.0, // Supply the result associated with this explicit selector value.
            3 => -1.0, // Supply the result associated with this explicit selector value.
            _ => 10.0 + Math.Abs(x) // Use this fallback for modes that have no more specific branch.
        }; // Expose the result of landscape through the double contract.
    } // End the fixture scope for LandscapeProblem.

    private sealed class LandscapeDeltaEvaluator : // Keep the fixture inputs and operations supplied by LandscapeDeltaEvaluator together.
        IMoveObjectiveDeltaEvaluator<int, StepMove> // Provide the IMoveObjectiveDeltaEvaluator<int, StepMove> contract through this implementation.
    { // Keep scenario setup and checks for LandscapeDeltaEvaluator together.
        public bool TryEvaluateCandidateObjective( // Attempt a candidate evaluation and use the success flag to indicate whether an objective is available.
            in int solution, // Read the integer fixture state without replacing it.
            double currentObjective, // Receive the objective already associated with the incumbent solution.
            in StepMove move, // Receive the move through the StepMove contract.
            out double candidateObjective) // Use the proposed candidate objective supplied by the caller.
        { // Attempt the operation while keeping an explicit outcome for the caller.
            candidateObjective = LandscapeProblem.Landscape(solution + move.Delta); // Update the proposed candidate objective for the current search step.
            return true; // Report that the attempted operation succeeded.
        } // Return the outcome after resolving the method's success and failure paths.
    } // End the fixture scope for LandscapeDeltaEvaluator.

    private sealed class AlwaysTabuMemory<T> : ITabuMemory<T> // Provide the ITabuMemory<T> contract through AlwaysTabuMemory.
        where T : notnull // Require T to satisfy the operations used by this generic implementation.
    { // Keep scenario setup and checks for AlwaysTabuMemory together.
        public int Count => 1; // Expose the count through this member.
        public void Advance(long iteration) { } // Keep this compact implementation of Advance within its method scope.
        public bool IsTabu(in T attribute, long iteration) => true; // Expose the result of is tabu through the bool contract.
        public void Register(in T attribute, long tabuUntilIteration) { } // Keep this compact implementation of Register within its method scope.
    } // End the fixture scope for AlwaysTabuMemory.
} // End the fixture scope for TabuSearchFoundationTests.
