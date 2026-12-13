using MetaheuristicsPlatform.Algorithms.IteratedGreedy; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class AdvancedIteratedGreedyTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for AdvancedIteratedGreedyTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void StagnationEscalatingDestructionSizeIncreasesAndCaps() // Verify the scenario for stagnation escalating destruction size increases and caps.
    { // Set up the input and exercise the contract under test.
        var policy = // Keep the policy local to the operation that uses it below.
            new StagnationEscalatingIteratedGreedyDestructionSizePolicy( // Construct the value used for policy before invoking its consumers.
                minimumDestructionSize: 2, // Set the minimum destruction size input explicitly for StagnationEscalatingIteratedGreedyDestructionSizePolicy.
                maximumDestructionSize: 5, // Set the maximum destruction size input explicitly for StagnationEscalatingIteratedGreedyDestructionSizePolicy.
                stagnationWindow: 3, // Set the stagnation window input explicitly for StagnationEscalatingIteratedGreedyDestructionSizePolicy.
                increment: 2); // Set the increment input explicitly for StagnationEscalatingIteratedGreedyDestructionSizePolicy.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            2, // Supply the expected value from the fixture's contract.
            Select(policy, 0)); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            2, // Supply the expected value from the fixture's contract.
            Select(policy, 2)); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            4, // Supply the expected value from the fixture's contract.
            Select(policy, 3)); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            5, // Supply the expected value from the fixture's contract.
            Select(policy, 6)); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            5, // Supply the expected value from the fixture's contract.
            Select(policy, 100)); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void LegacyConstructorKeepsFixedParameterDestructionSize() // Verify the scenario for legacy constructor keeps fixed parameter destruction size.
    { // Set up the input and exercise the contract under test.
        var observed = new List<int>(); // Keep the observed local to the operation that uses it below.

        var algorithm = // Keep the algorithm local to the operation that uses it below.
            new IteratedGreedyOptimizer<int,int>( // Construct the value used for algorithm before invoking its consumers.
                new ConstantInitial(10), // Construct the value consumed as input 1 to IteratedGreedyOptimizer<int,int>.
                new RecordingDestruction(observed), // Construct the value consumed as input 2 to IteratedGreedyOptimizer<int,int>.
                new WorseningConstruction(), // Construct the value consumed as input 3 to IteratedGreedyOptimizer<int,int>.
                ImprovingOnlyIteratedGreedyAcceptancePolicy.Instance); // Read the instance value for IteratedGreedyOptimizer<int,int>.

        algorithm.Optimize( // Run the configured optimizer against the supplied problem.
            new MinProblem(), // Construct the value consumed as input 1 to Optimize.
            new IteratedGreedyParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                DestructionSize = 3, // Set the constructed object's destruction size before using it.
                MaximumIterations = 2 // Bound the number of search updates this fixture can run.
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            new[] { 3, 3 }, // Supply the expected value from the fixture's contract.
            observed); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AdaptiveDestructionUsesBestSoFarStagnation() // Verify the scenario for adaptive destruction uses best so far stagnation.
    { // Set up the input and exercise the contract under test.
        var observed = new List<int>(); // Keep the observed local to the operation that uses it below.

        var policy = // Keep the policy local to the operation that uses it below.
            new StagnationEscalatingIteratedGreedyDestructionSizePolicy( // Construct the value used for policy before invoking its consumers.
                minimumDestructionSize: 1, // Set the minimum destruction size input explicitly for StagnationEscalatingIteratedGreedyDestructionSizePolicy.
                maximumDestructionSize: 3, // Set the maximum destruction size input explicitly for StagnationEscalatingIteratedGreedyDestructionSizePolicy.
                stagnationWindow: 1); // Set the stagnation window input explicitly for StagnationEscalatingIteratedGreedyDestructionSizePolicy.

        var algorithm = // Keep the algorithm local to the operation that uses it below.
            new IteratedGreedyOptimizer<int,int>( // Construct the value used for algorithm before invoking its consumers.
                new ConstantInitial(10), // Construct the value consumed as input 1 to IteratedGreedyOptimizer<int,int>.
                new RecordingDestruction(observed), // Construct the value consumed as input 2 to IteratedGreedyOptimizer<int,int>.
                new WorseningConstruction(), // Construct the value consumed as input 3 to IteratedGreedyOptimizer<int,int>.
                ImprovingOnlyIteratedGreedyAcceptancePolicy.Instance, // Read the instance value for IteratedGreedyOptimizer<int,int>.
                policy); // Supply policy as input 5 to IteratedGreedyOptimizer<int,int>.

        algorithm.Optimize( // Run the configured optimizer against the supplied problem.
            new MinProblem(), // Construct the value consumed as input 1 to Optimize.
            new IteratedGreedyParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                DestructionSize = 1, // Set the constructed object's destruction size before using it.
                MaximumIterations = 3 // Bound the number of search updates this fixture can run.
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            new[] { 1, 2, 3 }, // Supply the expected value from the fixture's contract.
            observed); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PartialImprovementRunsStrictlyBetweenDestroyAndReconstruct() // Verify the scenario for partial improvement runs strictly between destroy and reconstruct.
    { // Set up the input and exercise the contract under test.
        var trace = new List<string>(); // Keep the trace local to the operation that uses it below.

        var algorithm = // Keep the algorithm local to the operation that uses it below.
            new IteratedGreedyOptimizer<int,int>( // Construct the value used for algorithm before invoking its consumers.
                new ConstantInitial(10), // Construct the value consumed as input 1 to IteratedGreedyOptimizer<int,int>.
                new TraceDestruction(trace), // Construct the value consumed as input 2 to IteratedGreedyOptimizer<int,int>.
                new TraceConstruction(trace), // Construct the value consumed as input 3 to IteratedGreedyOptimizer<int,int>.
                ImprovingOnlyIteratedGreedyAcceptancePolicy.Instance, // Read the instance value for IteratedGreedyOptimizer<int,int>.
                FixedIteratedGreedyDestructionSizePolicy.Instance, // Read the instance value for IteratedGreedyOptimizer<int,int>.
                new TracePartialImprovement(trace)); // Construct the value consumed as input 6 to IteratedGreedyOptimizer<int,int>.

        algorithm.Optimize( // Run the configured optimizer against the supplied problem.
            new MinProblem(), // Construct the value consumed as input 1 to Optimize.
            new IteratedGreedyParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                DestructionSize = 2, // Set the constructed object's destruction size before using it.
                MaximumIterations = 1 // Bound the number of search updates this fixture can run.
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            new[] // Supply the expected value from the fixture's contract.
            { // List the values in the order expected by the receiving operation.
                "destroy", // Set the deterministic fixture value at position 0.
                "partial-improve", // Set the deterministic fixture value at position 1.
                "reconstruct" // Set the deterministic fixture value at position 2.
            }, // Complete the ordered fixture data before the next operation.
            trace); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void StoppingAfterCandidateEvaluationSeesFiniteLastCandidateObjective() // Verify the scenario for stopping after candidate evaluation sees finite last candidate objective.
    { // Set up the input and exercise the contract under test.
        var algorithm = // Keep the algorithm local to the operation that uses it below.
            new IteratedGreedyOptimizer<int,int>( // Construct the value used for algorithm before invoking its consumers.
                new ConstantInitial(10), // Construct the value consumed as input 1 to IteratedGreedyOptimizer<int,int>.
                new RecordingDestruction(new List<int>()), // Construct the value consumed as input 2 to IteratedGreedyOptimizer<int,int>.
                new ImprovingConstruction(), // Construct the value consumed as input 3 to IteratedGreedyOptimizer<int,int>.
                ImprovingOnlyIteratedGreedyAcceptancePolicy.Instance); // Read the instance value for IteratedGreedyOptimizer<int,int>.

        var result = // Keep the result local to the operation that uses it below.
            algorithm.Optimize( // Compute result from the inputs supplied in the following call.
                new MinProblem(), // Construct the value consumed as input 1 to Optimize.
                new IteratedGreedyParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    DestructionSize = 1, // Set the constructed object's destruction size before using it.
                    MaximumIterations = 5 // Bound the number of search updates this fixture can run.
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new CandidateObjectiveAwareStoppingCriterion(), // Construct the value consumed as input 4 to Optimize.
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "CandidateObjectiveObserved", // Supply the expected value from the fixture's contract.
            result.StopDecision.Criterion); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReviewedReferenceAuthorsAreExact() // Verify the scenario for reviewed reference authors are exact.
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "Kuo-Ching Ying; Shih-Wei Lin; Chen-Yang Cheng; Cheng-Ding He", // Supply the expected value from the fixture's contract.
            IteratedGreedyReferences.IteratedReferenceGreedy2017.Authors); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "Xue-Lei Jing; Quan-Ke Pan; Liang Gao; Yu-Long Wang", // Supply the expected value from the fixture's contract.
            IteratedGreedyReferences.JingPanGaoWang2020.Authors); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "Yuan-Zhen Li; Quan-Ke Pan; Jun-Qing Li; Liang Gao; Mehmet Fatih Tasgetiren", // Supply the expected value from the fixture's contract.
            IteratedGreedyReferences.LiPanLiGaoTasgetiren2021.Authors); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "10.1016/j.eswa.2025.130422", // Supply the expected value from the fixture's contract.
            IteratedGreedyReferences.ZhangQianHuLiYang2026.Doi); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void InvalidAdaptiveDestructionParametersAreRejected() // Verify the scenario for invalid adaptive destruction parameters are rejected.
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new StagnationEscalatingIteratedGreedyDestructionSizePolicy( // Construct the StagnationEscalatingIteratedGreedyDestructionSizePolicy value consumed at this point.
                0, 3, 1)); // Supply this fixed value at argument 1 of StagnationEscalatingIteratedGreedyDestructionSizePolicy.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new StagnationEscalatingIteratedGreedyDestructionSizePolicy( // Construct the StagnationEscalatingIteratedGreedyDestructionSizePolicy value consumed at this point.
                4, 3, 1)); // Supply this fixed value at argument 1 of StagnationEscalatingIteratedGreedyDestructionSizePolicy.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new StagnationEscalatingIteratedGreedyDestructionSizePolicy( // Construct the StagnationEscalatingIteratedGreedyDestructionSizePolicy value consumed at this point.
                1, 3, 0)); // Supply this fixed value at argument 1 of StagnationEscalatingIteratedGreedyDestructionSizePolicy.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new StagnationEscalatingIteratedGreedyDestructionSizePolicy( // Construct the StagnationEscalatingIteratedGreedyDestructionSizePolicy value consumed at this point.
                1, 3, 1, 0)); // Supply this fixed value at argument 1 of StagnationEscalatingIteratedGreedyDestructionSizePolicy.
    } // End the scenario after all assertions have been evaluated.

    private static int Select( // Expose the result of select through the int contract.
        IIteratedGreedyDestructionSizePolicy policy, // Receive the policy through the IIteratedGreedyDestructionSizePolicy contract.
        int stagnation) // Receive the stagnation through the int contract.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new IteratedGreedyDestructionSizeContext( // Construct the value used for the context carrying run state and services before invoking its consumers.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                Iteration: 1, // Supply the iteration value explicitly at this interface boundary.
                BaseDestructionSize: 4, // Set the base destruction size input explicitly for IteratedGreedyDestructionSizeContext.
                ConsecutiveNonImprovingIterations: stagnation, // Supply the iteration value explicitly at this interface boundary.
                CurrentObjective: 10.0, // Set the current objective input explicitly for IteratedGreedyDestructionSizeContext.
                BestObjective: 9.0); // Set the best objective input explicitly for IteratedGreedyDestructionSizeContext.

        return // Return the result produced by SelectDestructionSize directly to the caller.
            policy.SelectDestructionSize( // Compute the value returned to the caller at this exit point.
                in context); // Use the context carrying run state and services when determining the next selection.
    } // Return the selected item or outcome before the caller applies the next update.

    private sealed class MinProblem : // Keep the fixture inputs and operations supplied by MinProblem together.
        IOptimizationProblem<int> // Provide the IOptimizationProblem<int> contract through this implementation.
    { // Keep scenario setup and checks for MinProblem together.
        public OptimizationSense Sense => // Expose the sense through this member.
            OptimizationSense.Minimize; // Resolve the value returned as the sense.

        public double Evaluate( // Compute the objective or decision for the state supplied by the caller.
            int solution) => // Use the solution representation supplied by the caller.
            solution; // Use the supplied integer value directly as the fixture objective.
    } // End the fixture scope for MinProblem.

    private sealed class ConstantInitial : // Keep the fixture inputs and operations supplied by ConstantInitial together.
        MetaheuristicsPlatform.Algorithms.Neighborhood.INeighborhoodSearchInitialSolutionGenerator<int> // Provide the MetaheuristicsPlatform.Algorithms.Neighborhood.INeighborhoodSearchInitialSolutionGenerator<int> contract through this implementation.
    { // Keep scenario setup and checks for ConstantInitial together.
        private readonly int _value; // Retain the fixture's value for use across its operations.

        public ConstantInitial( // Initialize a ConstantInitial with the state supplied by its caller.
            int value) => // Receive the value through the int contract.
            _value = value; // Set the value for later work on this path.

        public int Create( // Construct the  consumed by the caller.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            _value; // Produce the result of Create from this expression.
    } // End the fixture scope for ConstantInitial.

    private sealed class RecordingDestruction : // Keep the fixture inputs and operations supplied by RecordingDestruction together.
        IIteratedGreedyDestruction<int,int> // Provide the IIteratedGreedyDestruction<int,int> contract through this implementation.
    { // Keep scenario setup and checks for RecordingDestruction together.
        private readonly List<int> _sizes; // Retain the fixture's sizes for use across its operations.

        public RecordingDestruction( // Initialize a RecordingDestruction with the state supplied by its caller.
            List<int> sizes) => // Receive the sizes through the List<int> contract.
            _sizes = sizes; // Set the sizes for later work on this path.

        public int Destroy( // Apply the fixture's destruction operation and return the information removed.
            ref int partialSolution, // Permit the fixture to mutate the partial integer candidate during construction.
            int destructionSize, // Use the caller's destruction size to scope this operation.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Prepare the local state needed to produce the result of Destroy.
            _sizes.Add( // Retain the supplied entry in the destination collection.
                destructionSize); // Use the current destruction size for Add.

            partialSolution -= // Remove this contribution from the partial solution.
                destructionSize; // Use this value for the partial solution update.

            return // Pass the resulting destruction size back to the caller.
                destructionSize; // Compute the value returned to the caller at this exit point.
        } // End Destroy after resolving its result or failure path.
    } // End the fixture scope for RecordingDestruction.

    private sealed class WorseningConstruction : // Keep the fixture inputs and operations supplied by WorseningConstruction together.
        IIteratedGreedyConstruction<int,int> // Provide the IIteratedGreedyConstruction<int,int> contract through this implementation.
    { // Keep scenario setup and checks for WorseningConstruction together.
        public void Reconstruct( // Perform reconstruct using the supplied inputs.
            ref int partialSolution, // Permit the fixture to mutate the partial integer candidate during construction.
            in int removedComponents, // Receive the removed components through the int contract.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Limit intermediate state for Reconstruct to the current operation.
            // Accumulate the reconstruction contribution into the fixture's partial solution.
            partialSolution +=
                removedComponents + 2; // Compute the next partial solution from the following expression.
        } // Return control to the caller after Reconstruct completes.
    } // End the fixture scope for WorseningConstruction.

    private sealed class ImprovingConstruction : // Keep the fixture inputs and operations supplied by ImprovingConstruction together.
        IIteratedGreedyConstruction<int,int> // Provide the IIteratedGreedyConstruction<int,int> contract through this implementation.
    { // Keep scenario setup and checks for ImprovingConstruction together.
        public void Reconstruct( // Perform reconstruct using the supplied inputs.
            ref int partialSolution, // Permit the fixture to mutate the partial integer candidate during construction.
            in int removedComponents, // Receive the removed components through the int contract.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Limit intermediate state for Reconstruct to the current operation.
            // Accumulate the reconstruction contribution into the fixture's partial solution.
            partialSolution +=
                removedComponents - 1; // Compute the next partial solution from the following expression.
        } // Return control to the caller after Reconstruct completes.
    } // End the fixture scope for ImprovingConstruction.

    private sealed class TraceDestruction : // Keep the fixture inputs and operations supplied by TraceDestruction together.
        IIteratedGreedyDestruction<int,int> // Provide the IIteratedGreedyDestruction<int,int> contract through this implementation.
    { // Keep scenario setup and checks for TraceDestruction together.
        private readonly List<string> _trace; // Retain the shared trace used to check the order of fixture operations.

        public TraceDestruction( // Initialize a TraceDestruction with the state supplied by its caller.
            List<string> trace) => // Receive the trace through the List<string> contract.
            _trace = trace; // Set the trace for later work on this path.

        public int Destroy( // Apply the fixture's destruction operation and return the information removed.
            ref int partialSolution, // Permit the fixture to mutate the partial integer candidate during construction.
            int destructionSize, // Use the caller's destruction size to scope this operation.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Prepare the local state needed to produce the result of Destroy.
            _trace.Add("destroy"); // Retain the supplied entry in the destination collection.
            partialSolution -= destructionSize; // Remove this contribution from the partial solution.
            return destructionSize; // Pass the resulting destruction size back to the caller.
        } // End Destroy after resolving its result or failure path.
    } // End the fixture scope for TraceDestruction.

    private sealed class TracePartialImprovement : // Keep the fixture inputs and operations supplied by TracePartialImprovement together.
        IIteratedGreedyPartialSolutionImprovement<int,int> // Provide the IIteratedGreedyPartialSolutionImprovement<int,int> contract through this implementation.
    { // Keep scenario setup and checks for TracePartialImprovement together.
        private readonly List<string> _trace; // Retain the shared trace used to check the order of fixture operations.

        public TracePartialImprovement( // Initialize a TracePartialImprovement with the state supplied by its caller.
            List<string> trace) => // Receive the trace through the List<string> contract.
            _trace = trace; // Set the trace for later work on this path.

        public void Improve( // Perform improve using the supplied inputs.
            ref int partialSolution, // Permit the fixture to mutate the partial integer candidate during construction.
            in int removedComponents, // Receive the removed components through the int contract.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
        { // Limit intermediate state for Improve to the current operation.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.
            _trace.Add("partial-improve"); // Retain the supplied entry in the destination collection.
            partialSolution--; // Reduce the partial solution after the current step.
        } // Return control to the caller after Improve completes.
    } // End the fixture scope for TracePartialImprovement.

    private sealed class TraceConstruction : // Keep the fixture inputs and operations supplied by TraceConstruction together.
        IIteratedGreedyConstruction<int,int> // Provide the IIteratedGreedyConstruction<int,int> contract through this implementation.
    { // Keep scenario setup and checks for TraceConstruction together.
        private readonly List<string> _trace; // Retain the shared trace used to check the order of fixture operations.

        public TraceConstruction( // Initialize a TraceConstruction with the state supplied by its caller.
            List<string> trace) => // Receive the trace through the List<string> contract.
            _trace = trace; // Set the trace for later work on this path.

        public void Reconstruct( // Perform reconstruct using the supplied inputs.
            ref int partialSolution, // Permit the fixture to mutate the partial integer candidate during construction.
            in int removedComponents, // Receive the removed components through the int contract.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Limit intermediate state for Reconstruct to the current operation.
            _trace.Add("reconstruct"); // Retain the supplied entry in the destination collection.
            partialSolution += removedComponents; // Accumulate this contribution in the partial solution.
        } // Return control to the caller after Reconstruct completes.
    } // End the fixture scope for TraceConstruction.

    private sealed class CandidateObjectiveAwareStoppingCriterion : // Keep the fixture inputs and operations supplied by CandidateObjectiveAwareStoppingCriterion together.
        IStoppingCriterion // Provide the IStoppingCriterion contract through this implementation.
    { // Keep scenario setup and checks for CandidateObjectiveAwareStoppingCriterion together.
        public string Name => // Expose the name through this member.
            "CandidateObjectiveObserved"; // Resolve the value returned as the name.

        public StoppingDecision Evaluate( // Implement the checkpoint decision exposed by this fixture's stopping policy.
            in OptimizationState state, // Read the current run snapshot without modifying it.
            OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
        { // Prepare the local state needed to produce the result of Evaluate.
            if (state.Evaluations < 2) // Enter this case when the value reaches the lower side of the comparison boundary.
                return StoppingDecision.Continue(Name); // Return the result produced by Continue directly to the caller.

            if (state.AlgorithmState is not IteratedGreedyState igState || // Reject the invalid input or state before the remaining operation can use it.
                !double.IsFinite(igState.LastCandidateObjective)) // Allow this alternative condition to satisfy the check.
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Stopping criterion received stale Iterated Greedy candidate state."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Keep the validation failure inside the guard condition.

            return StoppingDecision.Stop(Name); // Return the result produced by Stop directly to the caller.
        } // End Evaluate after resolving its result or failure path.
    } // End the fixture scope for CandidateObjectiveAwareStoppingCriterion.
} // End the fixture scope for AdvancedIteratedGreedyTests.
