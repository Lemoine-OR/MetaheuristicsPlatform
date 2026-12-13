using MetaheuristicsPlatform.Algorithms.Neighborhood; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Neighborhoods; // Use the shared neighborhood definition and candidate enumeration contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using MetaheuristicsPlatform.Trajectory.Moves; // Use the platform contracts for proposing, evaluating, and applying moves.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class GuidedLocalSearchTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for GuidedLocalSearchTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void GlsPenalizationEscapesOriginalLocalOptimum() // Verify the scenario for gls penalization escapes original local optimum.
    { // Set up the input and exercise the contract under test.
        var optimizer = CreateOptimizer( // Keep the optimizer local to the operation that uses it below.
            new SingleFeatureModel(), // Construct the value consumed as input 1 to CreateOptimizer.
            penaltyDeltaEvaluator: null, // Set the penalty delta evaluator input explicitly for CreateOptimizer.
            objectiveDeltaEvaluator: null); // Set the objective delta evaluator input explicitly for CreateOptimizer.

        OptimizationResult<int> result = optimizer.Optimize( // Retain the integer optimization result for the assertions that follow.
            new PiecewiseMinProblem(), // Construct the value consumed as input 1 to Optimize.
            new GuidedLocalSearchParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                PenaltyWeight = 2.0, // Set the constructed object's penalty weight before using it.
                MaximumPenaltyUpdates = 1, // Set the constructed object's maximum penalty updates before using it.
                SelectionPolicy = LocalSearchSelectionPolicy.BestImprovement // Set the constructed object's selection policy before using it.
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(2, result.BestSolution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0.0, result.BestFitness, 12); // Compare the observed result with the fixture's expectation.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "MaximumGuidedPenaltyUpdates", // Supply the expected value from the fixture's contract.
            result.StopDecision.Criterion); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void GlsPenalizesAllMaximumUtilityTies() // Verify the scenario for gls penalizes all maximum utility ties.
    { // Set up the input and exercise the contract under test.
        var optimizer = CreateOptimizer( // Keep the optimizer local to the operation that uses it below.
            new TiedFeatureModel(), // Construct the value consumed as input 1 to CreateOptimizer.
            penaltyDeltaEvaluator: null, // Set the penalty delta evaluator input explicitly for CreateOptimizer.
            objectiveDeltaEvaluator: null); // Set the objective delta evaluator input explicitly for CreateOptimizer.

        OptimizationResult<int> result = optimizer.Optimize( // Retain the integer optimization result for the assertions that follow.
            new PiecewiseMinProblem(), // Construct the value consumed as input 1 to Optimize.
            new GuidedLocalSearchParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                PenaltyWeight = 1.0, // Set the constructed object's penalty weight before using it.
                MaximumPenaltyUpdates = 1 // Set the constructed object's maximum penalty updates before using it.
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        // At x=0, two active features have equal maximal utility.
        // Penalizing both raises h(0) from 5 to 7, enabling x=1 (h=6)
        // and subsequently the global optimum x=2.
        Assert.Equal(2, result.BestSolution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0.0, result.BestFitness, 12); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void GlsGeneralizesPenaltyDirectionToMaximization() // Verify the scenario for gls generalizes penalty direction to maximization.
    { // Set up the input and exercise the contract under test.
        var optimizer = CreateOptimizer( // Keep the optimizer local to the operation that uses it below.
            new SingleFeatureModel(), // Construct the value consumed as input 1 to CreateOptimizer.
            penaltyDeltaEvaluator: null, // Set the penalty delta evaluator input explicitly for CreateOptimizer.
            objectiveDeltaEvaluator: null); // Set the objective delta evaluator input explicitly for CreateOptimizer.

        OptimizationResult<int> result = optimizer.Optimize( // Retain the integer optimization result for the assertions that follow.
            new PiecewiseMaxProblem(), // Construct the value consumed as input 1 to Optimize.
            new GuidedLocalSearchParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                PenaltyWeight = 2.0, // Set the constructed object's penalty weight before using it.
                MaximumPenaltyUpdates = 1 // Set the constructed object's maximum penalty updates before using it.
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(2, result.BestSolution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(10.0, result.BestFitness, 12); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ExactObjectiveAndPenaltyDeltasAvoidFullCandidateEvaluation() // Verify the scenario for exact objective and penalty deltas avoid full candidate evaluation.
    { // Set up the input and exercise the contract under test.
        var problem = new CountingPiecewiseMinProblem(); // Keep the problem local to the operation that uses it below.
        var optimizer = CreateOptimizer( // Keep the optimizer local to the operation that uses it below.
            new SingleFeatureModel(), // Construct the value consumed as input 1 to CreateOptimizer.
            new SingleFeaturePenaltyDeltaEvaluator(), // Construct the value consumed as input 2 to CreateOptimizer.
            new PiecewiseObjectiveDeltaEvaluator()); // Construct the value consumed as input 3 to CreateOptimizer.

        OptimizationResult<int> result = optimizer.Optimize( // Retain the integer optimization result for the assertions that follow.
            problem, // Supply the objective, search space, and optimization sense for this run.
            new GuidedLocalSearchParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                PenaltyWeight = 2.0, // Set the constructed object's penalty weight before using it.
                MaximumPenaltyUpdates = 1 // Set the constructed object's maximum penalty updates before using it.
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(2, result.BestSolution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1, problem.FullEvaluations); // Compare the observed result with the fixture's expectation.
        Assert.True(result.Statistics.Evaluations > problem.FullEvaluations); // Require the predicate for this scenario to hold.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void GlsParametersRejectInvalidValues() // Verify the scenario for gls parameters reject invalid values.
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GuidedLocalSearchParameters // Check the preconditions enforced by Validate before continuing.
            { // Supply the configuration values before the constructed object is used.
                PenaltyWeight = 0.0 // Set the constructed object's penalty weight before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GuidedLocalSearchParameters // Check the preconditions enforced by Validate before continuing.
            { // Supply the configuration values before the constructed object is used.
                MaximumPenaltyUpdates = 0 // Set the constructed object's maximum penalty updates before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GuidedLocalSearchParameters // Check the preconditions enforced by Validate before continuing.
            { // Supply the configuration values before the constructed object is used.
                MaximumAcceptedMovesPerPenaltyPhase = 0 // Set the constructed object's maximum accepted moves per penalty phase before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GuidedLocalSearchParameters // Check the preconditions enforced by Validate before continuing.
            { // Supply the configuration values before the constructed object is used.
                SelectionPolicy = (LocalSearchSelectionPolicy)999 // Set the constructed object's selection policy before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void CatalogContainsGuidedLocalSearchStableId() // Verify the scenario for catalog contains guided local search stable id.
    { // Set up the input and exercise the contract under test.
        MetaheuristicCatalogEntry entry = // Keep the entry local to the operation that uses it below.
            MetaheuristicCatalog.GetRequired( // Compute entry from the inputs supplied in the following call.
                "guided-local-search-voudouris-tsang-1999"); // Supply the fixture text expected by GetRequired.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "guided-local-search-voudouris-tsang-1999", // Supply the expected value from the fixture's contract.
            entry.Id); // Read the observed result to compare against the expectation.
        Assert.True(entry.RequiresComposition); // Require the predicate for this scenario to hold.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PublicAlgorithmIdsExposeGuidedLocalSearch() // Verify the scenario for public algorithm ids expose guided local search.
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "guided-local-search-voudouris-tsang-1999", // Supply the expected value from the fixture's contract.
            MetaheuristicAlgorithmIds.GuidedLocalSearch); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DescriptorCarriesCanonicalGuidedLocalSearchReferences() // Verify the scenario for descriptor carries canonical guided local search references.
    { // Set up the input and exercise the contract under test.
        var optimizer = CreateOptimizer( // Keep the optimizer local to the operation that uses it below.
            new SingleFeatureModel(), // Construct the value consumed as input 1 to CreateOptimizer.
            penaltyDeltaEvaluator: null, // Set the penalty delta evaluator input explicitly for CreateOptimizer.
            objectiveDeltaEvaluator: null); // Set the objective delta evaluator input explicitly for CreateOptimizer.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference => // Match scientific reference evidence using the predicate that follows.
                reference.Doi == "10.1016/S0167-6377(96)00042-9"); // Apply Contains at this point before continuing.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference => // Match scientific reference evidence using the predicate that follows.
                reference.Doi == "10.1016/S0377-2217(98)00099-X"); // Apply Contains at this point before continuing.
    } // End the scenario after all assertions have been evaluated.

    private static GuidedLocalSearchOptimizer< // Construct the optimizer consumed by the caller.
        int, // Bind GuidedLocalSearchOptimizer's generic slot 1 to int.
        int, // Bind GuidedLocalSearchOptimizer's generic slot 2 to int.
        int, // Bind GuidedLocalSearchOptimizer's generic slot 3 to int.
        StepEnumerator, // Bind GuidedLocalSearchOptimizer's generic slot 4 to StepEnumerator.
        int, // Bind GuidedLocalSearchOptimizer's generic slot 5 to int.
        SingleFeatureEnumerator> CreateOptimizer( // Bind GuidedLocalSearchOptimizer's generic slot 6 to SingleFeatureEnumerator.
            IGuidedLocalSearchFeatureModel< // Supply the type arguments used by IGuidedLocalSearchFeatureModel.
                int, // Bind IGuidedLocalSearchFeatureModel's generic slot 1 to int.
                int, // Bind IGuidedLocalSearchFeatureModel's generic slot 2 to int.
                SingleFeatureEnumerator> featureModel, // Bind IGuidedLocalSearchFeatureModel's generic slot 3 to SingleFeatureEnumerator.
            IGuidedLocalSearchPenaltyDeltaEvaluator< // Supply the type arguments used by IGuidedLocalSearchPenaltyDeltaEvaluator.
                int, // Bind IGuidedLocalSearchPenaltyDeltaEvaluator's generic slot 1 to int.
                int, // Bind IGuidedLocalSearchPenaltyDeltaEvaluator's generic slot 2 to int.
                int>? penaltyDeltaEvaluator, // Bind IGuidedLocalSearchPenaltyDeltaEvaluator's generic slot 3 to int.
            IMoveObjectiveDeltaEvaluator<int, int>? objectiveDeltaEvaluator) => // Receive the objective delta evaluator through the IMoveObjectiveDeltaEvaluator<int, int>? contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            new DelegateNeighborhoodSearchInitialSolutionGenerator<int>( // Construct the value consumed as input 1 to the enclosing constructor.
                static (_, _) => 0), // Provide the callback that supplies this argument's behavior when invoked.
            new StepNeighborhood(), // Construct the value consumed as input 2 to the enclosing constructor.
            new IntMoveOperator(), // Construct the value consumed as input 3 to the enclosing constructor.
            featureModel, // Supply featureModel as input 4 to the enclosing constructor.
            objectiveDeltaEvaluator, // Supply objectiveDeltaEvaluator as input 5 to the enclosing constructor.
            penaltyDeltaEvaluator, // Supply penaltyDeltaEvaluator as input 6 to the enclosing constructor.
            new BoundsApplicability()); // Construct the value consumed as input 7 to the enclosing constructor.

    private sealed class StepNeighborhood : // Keep the fixture inputs and operations supplied by StepNeighborhood together.
        IEnumeratedNeighborhood<int, int, StepEnumerator> // Provide the IEnumeratedNeighborhood<int, int, StepEnumerator> contract through this implementation.
    { // Keep scenario setup and checks for StepNeighborhood together.
        public StepEnumerator GetEnumerator(in int solution) => new(); // Expose the result of get enumerator through the StepEnumerator contract.
    } // End the fixture scope for StepNeighborhood.

    private struct StepEnumerator : INeighborhoodEnumerator<int> // Provide the INeighborhoodEnumerator<int> contract through StepEnumerator.
    { // Keep scenario setup and checks for StepEnumerator together.
        private int _index; // Retain the fixture's index for use across its operations.

        public bool MoveNext(out int move) // Expose the result of move next through the bool contract.
        { // Prepare the local state needed to produce the result of MoveNext.
            if (_index == 0) // Apply the case that requires these values to match.
            { // Keep the work that depends on this condition within the guarded path.
                _index++; // Advance the index after processing the current value.
                move = -1; // Set the move for later work on this path.
                return true; // Report the affirmative outcome for this path.
            } // Rejoin the enclosing operation after handling this condition.

            if (_index == 1) // Apply the case that requires these values to match.
            { // Keep the work that depends on this condition within the guarded path.
                _index++; // Advance the index after processing the current value.
                move = 1; // Set the move for later work on this path.
                return true; // Report the affirmative outcome for this path.
            } // Rejoin the enclosing operation after handling this condition.

            move = default; // Set the move for later work on this path.
            return false; // Report the negative outcome for this path.
        } // End MoveNext after resolving its result or failure path.
    } // End the fixture scope for StepEnumerator.

    private sealed class BoundsApplicability : // Keep the fixture inputs and operations supplied by BoundsApplicability together.
        IMoveApplicability<int, int> // Provide the IMoveApplicability<int, int> contract through this implementation.
    { // Keep scenario setup and checks for BoundsApplicability together.
        public bool IsApplicable( // Expose the result of is applicable through the bool contract.
            in int solution, // Read the integer fixture state without replacing it.
            in int move) // Receive the move through the int contract.
        { // Prepare the local state needed to produce the result of IsApplicable.
            int candidate = solution + move; // Keep the candidate local to the operation that uses it below.
            return candidate >= 0 && candidate <= 2; // Return the result of this expression to the caller.
        } // End IsApplicable after resolving its result or failure path.
    } // End the fixture scope for BoundsApplicability.

    private sealed class IntMoveOperator : // Keep the fixture inputs and operations supplied by IntMoveOperator together.
        IReversibleMoveOperator<int, int, int> // Provide the IReversibleMoveOperator<int, int, int> contract through this implementation.
    { // Keep scenario setup and checks for IntMoveOperator together.
        public int CaptureUndo( // Capture the fixture's undo information before the proposed mutation can change the solution.
            in int solution, // Read the integer fixture state without replacing it.
            in int move) => // Receive the move through the int contract.
            solution; // Produce the result of CaptureUndo from this expression.

        public void Apply( // Apply the selected operation to the supplied candidate or search state.
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            in int move) => // Receive the move through the int contract.
            solution += move; // Accumulate this contribution in the solution representation.

        public void Undo( // Restore fixture state using the information captured before the update.
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            in int move, // Receive the move through the int contract.
            in int undo) => // Receive the undo through the int contract.
            solution = undo; // Update the solution representation for the current search step.
    } // End the fixture scope for IntMoveOperator.

    private sealed class SingleFeatureModel : // Keep the fixture inputs and operations supplied by SingleFeatureModel together.
        IGuidedLocalSearchFeatureModel< // Supply the type arguments used by IGuidedLocalSearchFeatureModel.
            int, // Bind IGuidedLocalSearchFeatureModel's generic slot 1 to int.
            int, // Bind IGuidedLocalSearchFeatureModel's generic slot 2 to int.
            SingleFeatureEnumerator> // Bind IGuidedLocalSearchFeatureModel's generic slot 3 to SingleFeatureEnumerator.
    { // Keep scenario setup and checks for SingleFeatureModel together.
        public SingleFeatureEnumerator GetEnumerator( // Expose the result of get enumerator through the SingleFeatureEnumerator contract.
            in int solution) => // Use the solution representation supplied by the caller.
            new(FeatureFor(solution)); // Produce the result of GetEnumerator from this expression.

        public double GetFeatureCost( // Expose the result of get feature cost through the double contract.
            in int solution, // Read the integer fixture state without replacing it.
            in int feature) => // Receive the feature through the int contract.
            feature == 0 ? 10.0 : 1.0; // Produce the result of GetFeatureCost from this expression.
    } // End the fixture scope for SingleFeatureModel.

    private sealed class TiedFeatureModel : // Keep the fixture inputs and operations supplied by TiedFeatureModel together.
        IGuidedLocalSearchFeatureModel< // Supply the type arguments used by IGuidedLocalSearchFeatureModel.
            int, // Bind IGuidedLocalSearchFeatureModel's generic slot 1 to int.
            int, // Bind IGuidedLocalSearchFeatureModel's generic slot 2 to int.
            SingleFeatureEnumerator> // Bind IGuidedLocalSearchFeatureModel's generic slot 3 to SingleFeatureEnumerator.
    { // Keep scenario setup and checks for TiedFeatureModel together.
        public SingleFeatureEnumerator GetEnumerator( // Expose the result of get enumerator through the SingleFeatureEnumerator contract.
            in int solution) => // Use the solution representation supplied by the caller.
            solution == 0 // Produce the result of GetEnumerator from this expression.
                ? new SingleFeatureEnumerator(0, 1) // Use this value when the preceding condition holds.
                : new SingleFeatureEnumerator(2); // Use this alternative when the preceding condition fails.

        public double GetFeatureCost( // Expose the result of get feature cost through the double contract.
            in int solution, // Read the integer fixture state without replacing it.
            in int feature) => // Receive the feature through the int contract.
            feature is 0 or 1 ? 10.0 : 1.0; // Produce the result of GetFeatureCost from this expression.
    } // End the fixture scope for TiedFeatureModel.

    private struct SingleFeatureEnumerator : // Keep the fixture inputs and operations supplied by SingleFeatureEnumerator together.
        IGuidedLocalSearchFeatureEnumerator<int> // Provide the IGuidedLocalSearchFeatureEnumerator<int> contract through this implementation.
    { // Keep scenario setup and checks for SingleFeatureEnumerator together.
        private readonly int _first; // Retain the fixture's first for use across its operations.
        private readonly int _second; // Retain the fixture's second for use across its operations.
        private readonly int _count; // Retain the fixture's count for use across its operations.
        private int _index; // Retain the fixture's index for use across its operations.

        public SingleFeatureEnumerator(int first) // Initialize a SingleFeatureEnumerator with the state supplied by its caller.
        { // Establish the initial state of SingleFeatureEnumerator.
            _first = first; // Set the first for later work on this path.
            _second = default; // Set the second for later work on this path.
            _count = 1; // Set the count for later work on this path.
            _index = 0; // Set the index for later work on this path.
        } // Complete SingleFeatureEnumerator construction after its initialization steps.

        public SingleFeatureEnumerator( // Initialize a SingleFeatureEnumerator with the state supplied by its caller.
            int first, // Receive the first through the int contract.
            int second) // Receive the second through the int contract.
        { // Establish the initial state of SingleFeatureEnumerator.
            _first = first; // Set the first for later work on this path.
            _second = second; // Set the second for later work on this path.
            _count = 2; // Set the count for later work on this path.
            _index = 0; // Set the index for later work on this path.
        } // Complete SingleFeatureEnumerator construction after its initialization steps.

        public bool MoveNext(out int feature) // Expose the result of move next through the bool contract.
        { // Prepare the local state needed to produce the result of MoveNext.
            if (_index >= _count) // Enter this case when the value reaches the upper side of the comparison boundary.
            { // Keep the work that depends on this condition within the guarded path.
                feature = default; // Set the feature for later work on this path.
                return false; // Report the negative outcome for this path.
            } // Rejoin the enclosing operation after handling this condition.

            feature = _index == 0 ? _first : _second; // Set the feature for later work on this path.
            _index++; // Advance the index after processing the current value.
            return true; // Report the affirmative outcome for this path.
        } // End MoveNext after resolving its result or failure path.
    } // End the fixture scope for SingleFeatureEnumerator.

    private sealed class PiecewiseObjectiveDeltaEvaluator : // Keep the fixture inputs and operations supplied by PiecewiseObjectiveDeltaEvaluator together.
        IMoveObjectiveDeltaEvaluator<int, int> // Provide the IMoveObjectiveDeltaEvaluator<int, int> contract through this implementation.
    { // Keep scenario setup and checks for PiecewiseObjectiveDeltaEvaluator together.
        public bool TryEvaluateCandidateObjective( // Attempt a candidate evaluation and use the success flag to indicate whether an objective is available.
            in int solution, // Read the integer fixture state without replacing it.
            double currentObjective, // Receive the objective already associated with the incumbent solution.
            in int move, // Receive the move through the int contract.
            out double candidateObjective) // Use the proposed candidate objective supplied by the caller.
        { // Attempt the operation while keeping an explicit outcome for the caller.
            candidateObjective = // Update the proposed candidate objective for the current search step.
                PiecewiseMinProblem.Value(solution + move); // Use the result of Value to refresh the candidate objective.
            return true; // Report that the attempted operation succeeded.
        } // Return the outcome after resolving the method's success and failure paths.
    } // End the fixture scope for PiecewiseObjectiveDeltaEvaluator.

    private sealed class SingleFeaturePenaltyDeltaEvaluator : // Keep the fixture inputs and operations supplied by SingleFeaturePenaltyDeltaEvaluator together.
        IGuidedLocalSearchPenaltyDeltaEvaluator< // Supply the type arguments used by IGuidedLocalSearchPenaltyDeltaEvaluator.
            int, // Bind IGuidedLocalSearchPenaltyDeltaEvaluator's generic slot 1 to int.
            int, // Bind IGuidedLocalSearchPenaltyDeltaEvaluator's generic slot 2 to int.
            int> // Bind IGuidedLocalSearchPenaltyDeltaEvaluator's generic slot 3 to int.
    { // Keep scenario setup and checks for SingleFeaturePenaltyDeltaEvaluator together.
        public bool TryEvaluateCandidatePenaltySum( // Attempt evaluate candidate penalty sum and expose the outcome to the caller.
            in int solution, // Read the integer fixture state without replacing it.
            long currentPenaltySum, // Receive the current penalty sum through the long contract.
            in int move, // Receive the move through the int contract.
            IReadOnlyDictionary<int, int> penalties, // Use the penalties tracked by the search supplied by the caller.
            out long candidatePenaltySum) // Return the candidate penalty sum through this output parameter.
        { // Attempt the operation while keeping an explicit outcome for the caller.
            int candidate = solution + move; // Keep the candidate local to the operation that uses it below.
            int feature = FeatureFor(candidate); // Keep the feature local to the operation that uses it below.
            penalties.TryGetValue(feature, out int penalty); // Look up the requested key and use the success flag before reading its value.
            candidatePenaltySum = penalty; // Set the candidate penalty sum for later work on this path.
            return true; // Report that the attempted operation succeeded.
        } // Return the outcome after resolving the method's success and failure paths.
    } // End the fixture scope for SingleFeaturePenaltyDeltaEvaluator.

    private sealed class PiecewiseMinProblem : // Keep the fixture inputs and operations supplied by PiecewiseMinProblem together.
        IOptimizationProblem<int> // Provide the IOptimizationProblem<int> contract through this implementation.
    { // Keep scenario setup and checks for PiecewiseMinProblem together.
        public OptimizationSense Sense => // Expose the sense through this member.
            OptimizationSense.Minimize; // Resolve the value returned as the sense.

        public double Evaluate(int solution) => // Score the fixture's integer representation through its objective contract.
            Value(solution); // Produce the result of Evaluate from this expression.

        public static double Value(int solution) => // Expose the result of value through the double contract.
            solution switch // Produce the result of Value from this expression.
            { // Choose an outcome according to the incoming mode or category.
                0 => 5.0, // Supply the result associated with this explicit selector value.
                1 => 6.0, // Supply the result associated with this explicit selector value.
                2 => 0.0, // Supply the result associated with this explicit selector value.
                _ => 1000.0 // Use this fallback for modes that have no more specific branch.
            }; // Expose the result of value through the double contract.
    } // End the fixture scope for PiecewiseMinProblem.

    private sealed class CountingPiecewiseMinProblem : // Keep the fixture inputs and operations supplied by CountingPiecewiseMinProblem together.
        IOptimizationProblem<int> // Provide the IOptimizationProblem<int> contract through this implementation.
    { // Keep scenario setup and checks for CountingPiecewiseMinProblem together.
        public int FullEvaluations { get; private set; } // Expose the full evaluations through this member.

        public OptimizationSense Sense => // Expose the sense through this member.
            OptimizationSense.Minimize; // Resolve the value returned as the sense.

        public double Evaluate(int solution) // Compute the objective or decision for the state supplied by the caller.
        { // Prepare the local state needed to produce the result of Evaluate.
            FullEvaluations++; // Advance the full evaluations after processing the current value.
            return PiecewiseMinProblem.Value(solution); // Return the result produced by Value directly to the caller.
        } // End Evaluate after resolving its result or failure path.
    } // End the fixture scope for CountingPiecewiseMinProblem.

    private sealed class PiecewiseMaxProblem : // Keep the fixture inputs and operations supplied by PiecewiseMaxProblem together.
        IOptimizationProblem<int> // Provide the IOptimizationProblem<int> contract through this implementation.
    { // Keep scenario setup and checks for PiecewiseMaxProblem together.
        public OptimizationSense Sense => // Expose the sense through this member.
            OptimizationSense.Maximize; // Resolve the value returned as the sense.

        public double Evaluate(int solution) => // Score the fixture's integer representation through its objective contract.
            solution switch // Produce the result of Evaluate from this expression.
            { // Choose an outcome according to the incoming mode or category.
                0 => 5.0, // Supply the result associated with this explicit selector value.
                1 => 4.0, // Supply the result associated with this explicit selector value.
                2 => 10.0, // Supply the result associated with this explicit selector value.
                _ => -1000.0 // Use this fallback for modes that have no more specific branch.
            }; // Expose the result of evaluate through the double contract.
    } // End the fixture scope for PiecewiseMaxProblem.

    private static int FeatureFor(int solution) => // Expose the result of feature for through the int contract.
        solution == 0 ? 0 : 1; // Produce the result of FeatureFor from this expression.
} // End the fixture scope for GuidedLocalSearchTests.
