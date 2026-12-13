using MetaheuristicsPlatform.Algorithms.Neighborhood; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Neighborhoods; // Use the shared neighborhood definition and candidate enumeration contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using MetaheuristicsPlatform.Trajectory.Moves; // Use the platform contracts for proposing, evaluating, and applying moves.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class LocalSearchFoundationTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for LocalSearchFoundationTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void BestImprovementLocalSearchReachesLineOptimum() // Verify the scenario for best improvement local search reaches line optimum.
    { // Set up the input and exercise the contract under test.
        var optimizer = new BestImprovementLocalSearchOptimizer<int, StepMove, int, LineEnumerator>( // Keep the optimizer local to the operation that uses it below.
            Initial(0), new LineNeighborhood(), new StepMoveOperator(), new QuadraticDelta(3)); // Use the value computed by Initial as an input to BestImprovementLocalSearchOptimizer<int, StepMove, int, LineEnumerator>.

        OptimizationResult<int> result = optimizer.Optimize( // Retain the integer optimization result for the assertions that follow.
            new QuadraticProblem(3), // Construct the value consumed as input 1 to Optimize.
            new LocalSearchParameters(), // Construct the value consumed as input 2 to Optimize.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxIterationsStoppingCriterion(100), // Construct the value consumed as input 4 to Optimize.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(3, result.BestSolution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0.0, result.BestFitness, 12); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void FirstImprovementLocalSearchReachesLineOptimum() // Verify the scenario for first improvement local search reaches line optimum.
    { // Set up the input and exercise the contract under test.
        var optimizer = new FirstImprovementLocalSearchOptimizer<int, StepMove, int, LineEnumerator>( // Keep the optimizer local to the operation that uses it below.
            Initial(0), new LineNeighborhood(), new StepMoveOperator(), new QuadraticDelta(3)); // Use the value computed by Initial as an input to FirstImprovementLocalSearchOptimizer<int, StepMove, int, LineEnumerator>.

        OptimizationResult<int> result = optimizer.Optimize( // Retain the integer optimization result for the assertions that follow.
            new QuadraticProblem(3), // Construct the value consumed as input 1 to Optimize.
            new LocalSearchParameters(), // Construct the value consumed as input 2 to Optimize.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxIterationsStoppingCriterion(100), // Construct the value consumed as input 4 to Optimize.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(3, result.BestSolution); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void BestImprovementChoosesSteepestCandidateOnFirstStep() // Verify the scenario for best improvement chooses steepest candidate on first step.
    { // Set up the input and exercise the contract under test.
        var optimizer = new BestImprovementLocalSearchOptimizer<int, StepMove, int, TwoStepEnumerator>( // Keep the optimizer local to the operation that uses it below.
            Initial(0), new TwoStepNeighborhood(), new StepMoveOperator(), new QuadraticDelta(2)); // Use the value computed by Initial as an input to BestImprovementLocalSearchOptimizer<int, StepMove, int, TwoStepEnumerator>.

        OptimizationResult<int> result = optimizer.Optimize( // Retain the integer optimization result for the assertions that follow.
            new QuadraticProblem(2), // Construct the value consumed as input 1 to Optimize.
            new LocalSearchParameters { MaximumAcceptedMoves = 1 }, // Construct the value consumed as input 2 to Optimize.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxIterationsStoppingCriterion(100), // Construct the value consumed as input 4 to Optimize.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(2, result.BestSolution); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void FirstImprovementRespectsEnumerationOrder() // Verify the scenario for first improvement respects enumeration order.
    { // Set up the input and exercise the contract under test.
        var optimizer = new FirstImprovementLocalSearchOptimizer<int, StepMove, int, TwoStepEnumerator>( // Keep the optimizer local to the operation that uses it below.
            Initial(0), new TwoStepNeighborhood(), new StepMoveOperator(), new QuadraticDelta(2)); // Use the value computed by Initial as an input to FirstImprovementLocalSearchOptimizer<int, StepMove, int, TwoStepEnumerator>.

        OptimizationResult<int> result = optimizer.Optimize( // Retain the integer optimization result for the assertions that follow.
            new QuadraticProblem(2), // Construct the value consumed as input 1 to Optimize.
            new LocalSearchParameters { MaximumAcceptedMoves = 1 }, // Construct the value consumed as input 2 to Optimize.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxIterationsStoppingCriterion(100), // Construct the value consumed as input 4 to Optimize.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(1, result.BestSolution); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DeltaPathAppliesOnlySelectedMove() // Verify the scenario for delta path applies only selected move.
    { // Set up the input and exercise the contract under test.
        var moveOperator = new StepMoveOperator(); // Keep the move operator local to the operation that uses it below.
        var optimizer = new BestImprovementLocalSearchOptimizer<int, StepMove, int, LineEnumerator>( // Keep the optimizer local to the operation that uses it below.
            Initial(0), new LineNeighborhood(), moveOperator, new QuadraticDelta(1)); // Use the value computed by Initial as an input to BestImprovementLocalSearchOptimizer<int, StepMove, int, LineEnumerator>.

        _ = optimizer.Optimize( // Replace the  with the value returned by Optimize.
            new QuadraticProblem(1), // Construct the value consumed as input 1 to Optimize.
            new LocalSearchParameters { MaximumAcceptedMoves = 1 }, // Construct the value consumed as input 2 to Optimize.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxIterationsStoppingCriterion(100), // Construct the value consumed as input 4 to Optimize.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(1, moveOperator.ApplyCount); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0, moveOperator.UndoCount); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void FullEvaluationFallbackRestoresCandidates() // Verify the scenario for full evaluation fallback restores candidates.
    { // Set up the input and exercise the contract under test.
        var moveOperator = new StepMoveOperator(); // Keep the move operator local to the operation that uses it below.
        var optimizer = new BestImprovementLocalSearchOptimizer<int, StepMove, int, LineEnumerator>( // Keep the optimizer local to the operation that uses it below.
            Initial(0), new LineNeighborhood(), moveOperator); // Use the value computed by Initial as an input to BestImprovementLocalSearchOptimizer<int, StepMove, int, LineEnumerator>.

        _ = optimizer.Optimize( // Replace the  with the value returned by Optimize.
            new QuadraticProblem(1), // Construct the value consumed as input 1 to Optimize.
            new LocalSearchParameters { MaximumAcceptedMoves = 1 }, // Construct the value consumed as input 2 to Optimize.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxIterationsStoppingCriterion(100), // Construct the value consumed as input 4 to Optimize.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.True(moveOperator.ApplyCount >= 3); // Require the predicate for this scenario to hold.
        Assert.True(moveOperator.UndoCount >= 2); // Require the predicate for this scenario to hold.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void EvaluationBudgetStopsInsideScanWithoutOvershoot() // Verify the scenario for evaluation budget stops inside scan without overshoot.
    { // Set up the input and exercise the contract under test.
        var moveOperator = new StepMoveOperator(); // Keep the move operator local to the operation that uses it below.
        var optimizer = new BestImprovementLocalSearchOptimizer<int, StepMove, int, LineEnumerator>( // Keep the optimizer local to the operation that uses it below.
            Initial(0), new LineNeighborhood(), moveOperator, new QuadraticDelta(2)); // Use the value computed by Initial as an input to BestImprovementLocalSearchOptimizer<int, StepMove, int, LineEnumerator>.

        OptimizationResult<int> result = optimizer.Optimize( // Retain the integer optimization result for the assertions that follow.
            new QuadraticProblem(2), // Construct the value consumed as input 1 to Optimize.
            new LocalSearchParameters(), // Construct the value consumed as input 2 to Optimize.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(2), // Construct the value consumed as input 4 to Optimize.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal("MaxEvaluations", result.StopDecision.Criterion); // Compare the observed result with the fixture's expectation.
        Assert.Equal(2, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
        Assert.Equal(0, moveOperator.ApplyCount); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0, result.BestSolution); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void BestImprovementSupportsMaximization() // Verify the scenario for best improvement supports maximization.
    { // Set up the input and exercise the contract under test.
        var optimizer = new BestImprovementLocalSearchOptimizer<int, StepMove, int, LineEnumerator>( // Keep the optimizer local to the operation that uses it below.
            Initial(0), new LineNeighborhood(), new StepMoveOperator(), new PeakDelta(2)); // Use the value computed by Initial as an input to BestImprovementLocalSearchOptimizer<int, StepMove, int, LineEnumerator>.

        OptimizationResult<int> result = optimizer.Optimize( // Retain the integer optimization result for the assertions that follow.
            new PeakProblem(2), // Construct the value consumed as input 1 to Optimize.
            new LocalSearchParameters(), // Construct the value consumed as input 2 to Optimize.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxIterationsStoppingCriterion(100), // Construct the value consumed as input 4 to Optimize.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(2, result.BestSolution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0.0, result.BestFitness, 12); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void LocalSearchParametersRejectNonPositiveLimit() // Verify the scenario for local search parameters reject non positive limit.
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new LocalSearchParameters { MaximumAcceptedMoves = 0 }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void MoveProcedureRejectsUnknownSelectionPolicy() // Verify the scenario for move procedure rejects unknown selection policy.
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new MoveLocalSearchProcedure<int, StepMove, int, LineEnumerator>( // Construct the MoveLocalSearchProcedure<int, StepMove, int, LineEnumerator> value consumed at this point.
                new LineNeighborhood(), // Construct the value consumed as input 1 to MoveLocalSearchProcedure<int, StepMove, int, LineEnumerator>.
                new StepMoveOperator(), // Construct the value consumed as input 2 to MoveLocalSearchProcedure<int, StepMove, int, LineEnumerator>.
                (LocalSearchSelectionPolicy)999)); // Pass the value using the LocalSearchSelectionPolicy representation expected at this point.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void CatalogContainsBothLocalSearchCoreIds() // Verify the scenario for catalog contains both local search core ids.
    { // Set up the input and exercise the contract under test.
        string[] ids = // Keep the ids local to the operation that uses it below.
        [ // Provide the following sequence in the order expected by its consumer.
            "local-search-best-improvement", // Include this entry in the order expected by the collection's consumer.
            "local-search-first-improvement" // Include this entry in the order expected by the collection's consumer.
        ]; // Complete the sequence of values supplied as this input.

        foreach (string id in ids) // Process each id from the supplied sequence.
        { // Handle the current id from the input sequence.
            MetaheuristicCatalogEntry entry = MetaheuristicCatalog.GetRequired(id); // Keep the entry local to the operation that uses it below.
            Assert.Equal(id, entry.Id); // Compare the observed result with the fixture's expectation.
            Assert.True(entry.RequiresComposition); // Require the predicate for this scenario to hold.
        } // Finish the current id before advancing the sequence.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void LocalSearchDescriptorsRemainDistinct() // Verify the scenario for local search descriptors remain distinct.
    { // Set up the input and exercise the contract under test.
        var best = new BestImprovementLocalSearchOptimizer<int, StepMove, int, LineEnumerator>( // Keep the best available while comparing subsequent candidates.
            Initial(0), new LineNeighborhood(), new StepMoveOperator(), new QuadraticDelta(1)); // Compute the best solution retained so far using the operation and inputs below.
        var first = new FirstImprovementLocalSearchOptimizer<int, StepMove, int, LineEnumerator>( // Keep the first local to the operation that uses it below.
            Initial(0), new LineNeighborhood(), new StepMoveOperator(), new QuadraticDelta(1)); // Use the value computed by Initial as an input to FirstImprovementLocalSearchOptimizer<int, StepMove, int, LineEnumerator>.

        Assert.NotEqual(best.Descriptor.Id, first.Descriptor.Id); // Check that the result differs from the excluded value.
        Assert.Equal("LS-BI", best.Descriptor.Acronym); // Compare the observed result with the fixture's expectation.
        Assert.Equal("LS-FI", first.Descriptor.Acronym); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PublicAlgorithmIdsExposeLocalSearchCore() // Verify the scenario for public algorithm ids expose local search core.
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "local-search-best-improvement", // Supply the expected value from the fixture's contract.
            MetaheuristicAlgorithmIds.LocalSearchBestImprovement); // Read the observed result to compare against the expectation.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "local-search-first-improvement", // Supply the expected value from the fixture's contract.
            MetaheuristicAlgorithmIds.LocalSearchFirstImprovement); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    private static INeighborhoodSearchInitialSolutionGenerator<int> Initial(int value) => // Expose the result of initial through the INeighborhoodSearchInitialSolutionGenerator<int> contract.
        new DelegateNeighborhoodSearchInitialSolutionGenerator<int>((_, _) => value); // Produce the result of Initial from this expression.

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

    private sealed class LineNeighborhood : IEnumeratedNeighborhood<int, StepMove, LineEnumerator> // Provide the IEnumeratedNeighborhood<int, StepMove, LineEnumerator> contract through LineNeighborhood.
    { // Keep scenario setup and checks for LineNeighborhood together.
        public LineEnumerator GetEnumerator(in int solution) => new(); // Expose the result of get enumerator through the LineEnumerator contract.
    } // End the fixture scope for LineNeighborhood.

    private struct TwoStepEnumerator : INeighborhoodEnumerator<StepMove> // Provide the INeighborhoodEnumerator<StepMove> contract through TwoStepEnumerator.
    { // Keep scenario setup and checks for TwoStepEnumerator together.
        private int _index; // Retain the fixture's index for use across its operations.

        public bool MoveNext(out StepMove move) // Expose the result of move next through the bool contract.
        { // Prepare the local state needed to produce the result of MoveNext.
            _index++; // Advance the index after processing the current value.
            if (_index == 1) // Apply the case that requires these values to match.
            { // Keep the work that depends on this condition within the guarded path.
                move = new StepMove(1); // Set the move for later work on this path.
                return true; // Report the affirmative outcome for this path.
            } // Rejoin the enclosing operation after handling this condition.
            if (_index == 2) // Apply the case that requires these values to match.
            { // Keep the work that depends on this condition within the guarded path.
                move = new StepMove(2); // Set the move for later work on this path.
                return true; // Report the affirmative outcome for this path.
            } // Rejoin the enclosing operation after handling this condition.
            move = default; // Set the move for later work on this path.
            return false; // Report the negative outcome for this path.
        } // End MoveNext after resolving its result or failure path.
    } // End the fixture scope for TwoStepEnumerator.

    private sealed class TwoStepNeighborhood : IEnumeratedNeighborhood<int, StepMove, TwoStepEnumerator> // Provide the IEnumeratedNeighborhood<int, StepMove, TwoStepEnumerator> contract through TwoStepNeighborhood.
    { // Keep scenario setup and checks for TwoStepNeighborhood together.
        public TwoStepEnumerator GetEnumerator(in int solution) => new(); // Expose the result of get enumerator through the TwoStepEnumerator contract.
    } // End the fixture scope for TwoStepNeighborhood.

    private sealed class StepMoveOperator : IReversibleMoveOperator<int, StepMove, int> // Provide the IReversibleMoveOperator<int, StepMove, int> contract through StepMoveOperator.
    { // Keep scenario setup and checks for StepMoveOperator together.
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
    } // End the fixture scope for StepMoveOperator.

    private sealed class QuadraticDelta : IMoveObjectiveDeltaEvaluator<int, StepMove> // Provide the IMoveObjectiveDeltaEvaluator<int, StepMove> contract through QuadraticDelta.
    { // Keep scenario setup and checks for QuadraticDelta together.
        private readonly int _target; // Retain the fixture's target for use across its operations.
        public QuadraticDelta(int target) => _target = target; // Initialize the state owned by this QuadraticDelta instance.

        public bool TryEvaluateCandidateObjective( // Attempt a candidate evaluation and use the success flag to indicate whether an objective is available.
            in int solution, // Read the integer fixture state without replacing it.
            double currentObjective, // Receive the objective already associated with the incumbent solution.
            in StepMove move, // Receive the move through the StepMove contract.
            out double candidateObjective) // Use the proposed candidate objective supplied by the caller.
        { // Attempt the operation while keeping an explicit outcome for the caller.
            int x = solution + move.Delta; // Keep the x local to the operation that uses it below.
            candidateObjective = (x - _target) * (double)(x - _target); // Update the proposed candidate objective for the current search step.
            return true; // Report that the attempted operation succeeded.
        } // Return the outcome after resolving the method's success and failure paths.
    } // End the fixture scope for QuadraticDelta.

    private sealed class QuadraticProblem : IOptimizationProblem<int> // Provide the IOptimizationProblem<int> contract through QuadraticProblem.
    { // Keep scenario setup and checks for QuadraticProblem together.
        private readonly int _target; // Retain the fixture's target for use across its operations.
        public QuadraticProblem(int target) => _target = target; // Initialize the state owned by this QuadraticProblem instance.
        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.
        public double Evaluate(int solution) => // Score the fixture's integer representation through its objective contract.
            (solution - _target) * (double)(solution - _target); // Produce the result of Evaluate from this expression.
    } // End the fixture scope for QuadraticProblem.

    private sealed class PeakProblem : IOptimizationProblem<int> // Provide the IOptimizationProblem<int> contract through PeakProblem.
    { // Keep scenario setup and checks for PeakProblem together.
        private readonly int _target; // Retain the fixture's target for use across its operations.
        public PeakProblem(int target) => _target = target; // Initialize the state owned by this PeakProblem instance.
        public OptimizationSense Sense => OptimizationSense.Maximize; // Define the fixture objective so larger values are preferred.
        public double Evaluate(int solution) => // Score the fixture's integer representation through its objective contract.
            -(solution - _target) * (double)(solution - _target); // Produce the result of Evaluate from this expression.
    } // End the fixture scope for PeakProblem.

    private sealed class PeakDelta : IMoveObjectiveDeltaEvaluator<int, StepMove> // Provide the IMoveObjectiveDeltaEvaluator<int, StepMove> contract through PeakDelta.
    { // Keep scenario setup and checks for PeakDelta together.
        private readonly int _target; // Retain the fixture's target for use across its operations.
        public PeakDelta(int target) => _target = target; // Initialize the state owned by this PeakDelta instance.

        public bool TryEvaluateCandidateObjective( // Attempt a candidate evaluation and use the success flag to indicate whether an objective is available.
            in int solution, // Read the integer fixture state without replacing it.
            double currentObjective, // Receive the objective already associated with the incumbent solution.
            in StepMove move, // Receive the move through the StepMove contract.
            out double candidateObjective) // Use the proposed candidate objective supplied by the caller.
        { // Attempt the operation while keeping an explicit outcome for the caller.
            int x = solution + move.Delta; // Keep the x local to the operation that uses it below.
            candidateObjective = -(x - _target) * (double)(x - _target); // Update the proposed candidate objective for the current search step.
            return true; // Report that the attempted operation succeeded.
        } // Return the outcome after resolving the method's success and failure paths.
    } // End the fixture scope for PeakDelta.
} // End the fixture scope for LocalSearchFoundationTests.
