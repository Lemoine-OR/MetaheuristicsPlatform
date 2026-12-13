using MetaheuristicsPlatform.Algorithms.IteratedGreedy; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.Neighborhood; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class IteratedGreedyTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for IteratedGreedyTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void ImprovingOnlyAcceptanceIsStrictAndDeterministic() // Verify the scenario for improving only acceptance is strict and deterministic.
    { // Set up the input and exercise the contract under test.
        var policy = ImprovingOnlyIteratedGreedyAcceptancePolicy.Instance; // Keep the policy local to the operation that uses it below.
        var random = new FixedRandomSource(0.5); // Keep the random local to the operation that uses it below.

        var improving = new IteratedGreedyAcceptanceContext( // Keep the improving local to the operation that uses it below.
            OptimizationSense.Minimize, 1, 10.0, 9.0, 9.0); // Read the minimize value for IteratedGreedyAcceptanceContext.
        var equal = new IteratedGreedyAcceptanceContext( // Keep the equal local to the operation that uses it below.
            OptimizationSense.Minimize, 1, 10.0, 10.0, 10.0); // Read the minimize value for IteratedGreedyAcceptanceContext.

        Assert.True(policy.ShouldAccept(in improving, random)); // Require the predicate for this scenario to hold.
        Assert.False(policy.ShouldAccept(in equal, random)); // Require the predicate for this rejection case to be false.
        Assert.Equal(0, random.NextDoubleCalls); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ConstantTemperatureAcceptanceUsesMetropolisProbability() // Verify the scenario for constant temperature acceptance uses metropolis probability.
    { // Set up the input and exercise the contract under test.
        var policy = new ConstantTemperatureIteratedGreedyAcceptancePolicy(1.0); // Keep the policy local to the operation that uses it below.
        var candidate = new IteratedGreedyAcceptanceContext( // Keep the candidate local to the operation that uses it below.
            OptimizationSense.Minimize, 1, 10.0, 12.0, 10.0); // Read the minimize value for IteratedGreedyAcceptanceContext.

        Assert.True(policy.ShouldAccept(in candidate, new FixedRandomSource(0.10))); // Require the predicate for this scenario to hold.
        Assert.False(policy.ShouldAccept(in candidate, new FixedRandomSource(0.20))); // Require the predicate for this rejection case to be false.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ConstantTemperatureAcceptanceMirrorsMaximization() // Verify the scenario for constant temperature acceptance mirrors maximization.
    { // Set up the input and exercise the contract under test.
        var policy = new ConstantTemperatureIteratedGreedyAcceptancePolicy(1.0); // Keep the policy local to the operation that uses it below.
        var candidate = new IteratedGreedyAcceptanceContext( // Keep the candidate local to the operation that uses it below.
            OptimizationSense.Maximize, 1, 10.0, 8.0, 10.0); // Read the maximize value for IteratedGreedyAcceptanceContext.

        Assert.Equal(2.0, candidate.Degradation); // Compare the observed result with the fixture's expectation.
        Assert.True(policy.ShouldAccept(in candidate, new FixedRandomSource(0.10))); // Require the predicate for this scenario to hold.
        Assert.False(policy.ShouldAccept(in candidate, new FixedRandomSource(0.20))); // Require the predicate for this rejection case to be false.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DestructionPrecedesReconstructionAndImprovingCandidateIsAccepted() // Verify the scenario for destruction precedes reconstruction and improving candidate is accepted.
    { // Set up the input and exercise the contract under test.
        var trace = new List<string>(); // Keep the trace local to the operation that uses it below.
        var algorithm = new IteratedGreedyOptimizer<int,int>( // Keep the algorithm local to the operation that uses it below.
            new ConstantInitial(10), // Construct the value consumed as input 1 to IteratedGreedyOptimizer<int,int>.
            new RecordingDestruction(trace), // Construct the value consumed as input 2 to IteratedGreedyOptimizer<int,int>.
            new ImprovingConstruction(trace), // Construct the value consumed as input 3 to IteratedGreedyOptimizer<int,int>.
            ImprovingOnlyIteratedGreedyAcceptancePolicy.Instance); // Read the instance value for IteratedGreedyOptimizer<int,int>.

        var result = algorithm.Optimize( // Keep the result local to the operation that uses it below.
            new MinProblem(), // Construct the value consumed as input 1 to Optimize.
            new IteratedGreedyParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                DestructionSize = 2, // Set the constructed object's destruction size before using it.
                MaximumIterations = 1 // Bound the number of search updates this fixture can run.
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(9, result.BestSolution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(new[] { "destroy:2", "construct:2" }, trace); // Compare the observed result with the fixture's expectation.
        Assert.Equal("MaximumIteratedGreedyIterations", result.StopDecision.Criterion); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void WorseningCandidateCanBeRejectedWithoutLosingBestSoFar() // Verify the scenario for worsening candidate can be rejected without losing best so far.
    { // Set up the input and exercise the contract under test.
        var algorithm = new IteratedGreedyOptimizer<int,int>( // Keep the algorithm local to the operation that uses it below.
            new ConstantInitial(10), // Construct the value consumed as input 1 to IteratedGreedyOptimizer<int,int>.
            new RecordingDestruction(new List<string>()), // Construct the value consumed as input 2 to IteratedGreedyOptimizer<int,int>.
            new WorseningConstruction(), // Construct the value consumed as input 3 to IteratedGreedyOptimizer<int,int>.
            ImprovingOnlyIteratedGreedyAcceptancePolicy.Instance); // Read the instance value for IteratedGreedyOptimizer<int,int>.

        var result = algorithm.Optimize( // Keep the result local to the operation that uses it below.
            new MinProblem(), // Construct the value consumed as input 1 to Optimize.
            new IteratedGreedyParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                DestructionSize = 2, // Set the constructed object's destruction size before using it.
                MaximumIterations = 1 // Bound the number of search updates this fixture can run.
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(10, result.BestSolution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(10.0, result.BestFitness); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PartialSolutionIsNeverEvaluatedBeforeReconstruction() // Verify the scenario for partial solution is never evaluated before reconstruction.
    { // Set up the input and exercise the contract under test.
        var algorithm = new IteratedGreedyOptimizer<int,int>( // Keep the algorithm local to the operation that uses it below.
            new ConstantInitial(10), // Construct the value consumed as input 1 to IteratedGreedyOptimizer<int,int>.
            new SentinelDestruction(), // Construct the value consumed as input 2 to IteratedGreedyOptimizer<int,int>.
            new SentinelConstruction(), // Construct the value consumed as input 3 to IteratedGreedyOptimizer<int,int>.
            ImprovingOnlyIteratedGreedyAcceptancePolicy.Instance); // Read the instance value for IteratedGreedyOptimizer<int,int>.

        var result = algorithm.Optimize( // Keep the result local to the operation that uses it below.
            new RejectPartialProblem(), // Construct the value consumed as input 1 to Optimize.
            new IteratedGreedyParameters { MaximumIterations = 1 }, // Bound the search effort so the fixture exercises a small, known run.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(9, result.BestSolution); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OptionalLocalSearchRunsOnInitialAndReconstructedSolutions() // Verify the scenario for optional local search runs on initial and reconstructed solutions.
    { // Set up the input and exercise the contract under test.
        var localSearch = new DecrementLocalSearch(); // Keep the local search local to the operation that uses it below.
        var algorithm = new IteratedGreedyOptimizer<int,int>( // Keep the algorithm local to the operation that uses it below.
            new ConstantInitial(10), // Construct the value consumed as input 1 to IteratedGreedyOptimizer<int,int>.
            new RecordingDestruction(new List<string>()), // Construct the value consumed as input 2 to IteratedGreedyOptimizer<int,int>.
            new ImprovingConstruction(new List<string>()), // Construct the value consumed as input 3 to IteratedGreedyOptimizer<int,int>.
            ImprovingOnlyIteratedGreedyAcceptancePolicy.Instance, // Read the instance value for IteratedGreedyOptimizer<int,int>.
            localSearch); // Supply localSearch as input 5 to IteratedGreedyOptimizer<int,int>.

        var result = algorithm.Optimize( // Keep the result local to the operation that uses it below.
            new MinProblem(), // Construct the value consumed as input 1 to Optimize.
            new IteratedGreedyParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                DestructionSize = 2, // Set the constructed object's destruction size before using it.
                MaximumIterations = 1 // Bound the number of search updates this fixture can run.
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(7, result.BestSolution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(2, localSearch.Invocations); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void StableIdAndCatalogExposeIteratedGreedy() // Verify the scenario for stable id and catalog expose iterated greedy.
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "iterated-greedy-ruiz-stutzle-2007", // Supply the expected value from the fixture's contract.
            MetaheuristicAlgorithmIds.IteratedGreedy); // Read the observed result to compare against the expectation.

        var entry = MetaheuristicCatalog.GetRequired( // Keep the entry local to the operation that uses it below.
            MetaheuristicAlgorithmIds.IteratedGreedy); // Use MetaheuristicAlgorithmIds's iterated greedy as an input to GetRequired.

        Assert.True(entry.RequiresComposition); // Require the predicate for this scenario to hold.
        Assert.Equal("10.1016/j.ejor.2005.12.009", entry.Doi); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void InvalidParametersAndTemperatureAreRejected() // Verify the scenario for invalid parameters and temperature are rejected.
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new IteratedGreedyParameters { DestructionSize = 0 }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new IteratedGreedyParameters { MaximumIterations = 0 }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new ConstantTemperatureIteratedGreedyAcceptancePolicy(0.0)); // Apply Throws at this point before continuing.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new ConstantTemperatureIteratedGreedyAcceptancePolicy(double.NaN)); // Apply Throws at this point before continuing.
    } // End the scenario after all assertions have been evaluated.

    private sealed class MinProblem : IOptimizationProblem<int> // Provide the IOptimizationProblem<int> contract through MinProblem.
    { // Keep scenario setup and checks for MinProblem together.
        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.
        public double Evaluate(int solution) => solution; // Compute the objective or decision for the state supplied by the caller.
    } // End the fixture scope for MinProblem.

    private sealed class RejectPartialProblem : IOptimizationProblem<int> // Provide the IOptimizationProblem<int> contract through RejectPartialProblem.
    { // Keep scenario setup and checks for RejectPartialProblem together.
        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.

        public double Evaluate(int solution) // Compute the objective or decision for the state supplied by the caller.
        { // Prepare the local state needed to produce the result of Evaluate.
            if (solution < 0) // Handle a negative value for the solution representation.
                throw new InvalidOperationException("A partial solution was evaluated."); // Stop this path and report the exception instead of returning a partial result.

            return solution; // Return the solution representation to the caller.
        } // End Evaluate after resolving its result or failure path.
    } // End the fixture scope for RejectPartialProblem.

    private sealed class ConstantInitial : INeighborhoodSearchInitialSolutionGenerator<int> // Provide the INeighborhoodSearchInitialSolutionGenerator<int> contract through ConstantInitial.
    { // Keep scenario setup and checks for ConstantInitial together.
        private readonly int _value; // Retain the fixture's value for use across its operations.

        public ConstantInitial(int value) => _value = value; // Initialize the state owned by this ConstantInitial instance.

        public int Create( // Construct the  consumed by the caller.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => _value; // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    } // End the fixture scope for ConstantInitial.

    private sealed class RecordingDestruction : IIteratedGreedyDestruction<int,int> // Provide the IIteratedGreedyDestruction<int,int> contract through RecordingDestruction.
    { // Keep scenario setup and checks for RecordingDestruction together.
        private readonly List<string> _trace; // Retain the shared trace used to check the order of fixture operations.

        public RecordingDestruction(List<string> trace) => _trace = trace; // Initialize the state owned by this RecordingDestruction instance.

        public int Destroy( // Apply the fixture's destruction operation and return the information removed.
            ref int partialSolution, // Permit the fixture to mutate the partial integer candidate during construction.
            int destructionSize, // Use the caller's destruction size to scope this operation.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Prepare the local state needed to produce the result of Destroy.
            _trace.Add($"destroy:{destructionSize}"); // Retain the supplied entry in the destination collection.
            partialSolution -= destructionSize; // Remove this contribution from the partial solution.
            return destructionSize; // Pass the resulting destruction size back to the caller.
        } // End Destroy after resolving its result or failure path.
    } // End the fixture scope for RecordingDestruction.

    private sealed class ImprovingConstruction : IIteratedGreedyConstruction<int,int> // Provide the IIteratedGreedyConstruction<int,int> contract through ImprovingConstruction.
    { // Keep scenario setup and checks for ImprovingConstruction together.
        private readonly List<string> _trace; // Retain the shared trace used to check the order of fixture operations.

        public ImprovingConstruction(List<string> trace) => _trace = trace; // Initialize the state owned by this ImprovingConstruction instance.

        public void Reconstruct( // Perform reconstruct using the supplied inputs.
            ref int partialSolution, // Permit the fixture to mutate the partial integer candidate during construction.
            in int removedComponents, // Receive the removed components through the int contract.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Limit intermediate state for Reconstruct to the current operation.
            _trace.Add($"construct:{removedComponents}"); // Retain the supplied entry in the destination collection.
            partialSolution += removedComponents - 1; // Accumulate this contribution in the partial solution.
        } // Return control to the caller after Reconstruct completes.
    } // End the fixture scope for ImprovingConstruction.

    private sealed class WorseningConstruction : IIteratedGreedyConstruction<int,int> // Provide the IIteratedGreedyConstruction<int,int> contract through WorseningConstruction.
    { // Keep scenario setup and checks for WorseningConstruction together.
        public void Reconstruct( // Perform reconstruct using the supplied inputs.
            ref int partialSolution, // Permit the fixture to mutate the partial integer candidate during construction.
            in int removedComponents, // Receive the removed components through the int contract.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Limit intermediate state for Reconstruct to the current operation.
            partialSolution += removedComponents + 2; // Accumulate this contribution in the partial solution.
        } // Return control to the caller after Reconstruct completes.
    } // End the fixture scope for WorseningConstruction.

    private sealed class SentinelDestruction : IIteratedGreedyDestruction<int,int> // Provide the IIteratedGreedyDestruction<int,int> contract through SentinelDestruction.
    { // Keep scenario setup and checks for SentinelDestruction together.
        public int Destroy( // Apply the fixture's destruction operation and return the information removed.
            ref int partialSolution, // Permit the fixture to mutate the partial integer candidate during construction.
            int destructionSize, // Use the caller's destruction size to scope this operation.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Prepare the local state needed to produce the result of Destroy.
            partialSolution = -999; // Set the partial solution for later work on this path.
            return 9; // Use this fixed outcome to exercise the caller's handling of the fixture.
        } // End Destroy after resolving its result or failure path.
    } // End the fixture scope for SentinelDestruction.

    private sealed class SentinelConstruction : IIteratedGreedyConstruction<int,int> // Provide the IIteratedGreedyConstruction<int,int> contract through SentinelConstruction.
    { // Keep scenario setup and checks for SentinelConstruction together.
        public void Reconstruct( // Perform reconstruct using the supplied inputs.
            ref int partialSolution, // Permit the fixture to mutate the partial integer candidate during construction.
            in int removedComponents, // Receive the removed components through the int contract.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Limit intermediate state for Reconstruct to the current operation.
            partialSolution = removedComponents; // Set the partial solution for later work on this path.
        } // Return control to the caller after Reconstruct completes.
    } // End the fixture scope for SentinelConstruction.

    private sealed class DecrementLocalSearch : ILocalSearchProcedure<int> // Provide the ILocalSearchProcedure<int> contract through DecrementLocalSearch.
    { // Keep scenario setup and checks for DecrementLocalSearch together.
        public int Invocations { get; private set; } // Expose the invocations through this member.

        public LocalSearchProcedureResult Improve( // Run the local improvement and report its result through the shared procedure contract.
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            double currentFitness, // Receive the recorded score of the current candidate before proposing an update.
            OptimizationContext<int> context, // Use the context carrying run state and services supplied by the caller.
            ISolutionCloner<int> solutionCloner, // Use the solution snapshot policy supplied by the caller.
            CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
        { // Prepare the local state needed to produce the result of Improve.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.
            Invocations++; // Advance the invocations after processing the current value.
            solution--; // Reduce the solution after the current step.
            double fitness = context.Evaluate(solution); // Compute the fitness data once for the operations that follow.

            return new LocalSearchProcedureResult( // Return the local-search outcome and its accounting through the common result contract.
                fitness, // Pass the fitness data to LocalSearchProcedureResult.
                1, // Supply this fixed value at argument 2 of LocalSearchProcedureResult.
                false, // Supply this fixed value at argument 3 of LocalSearchProcedureResult.
                StoppingDecision.Continue("TestLocalSearch")); // Use the value computed by Continue as an input to LocalSearchProcedureResult.
        } // End Improve after resolving its result or failure path.
    } // End the fixture scope for DecrementLocalSearch.

    private sealed class FixedRandomSource : IRandomSource // Provide the IRandomSource contract through FixedRandomSource.
    { // Keep scenario setup and checks for FixedRandomSource together.
        private readonly double _nextDouble; // Retain the fixture's next double for use across its operations.

        public FixedRandomSource(double nextDouble) => _nextDouble = nextDouble; // Initialize the state owned by this FixedRandomSource instance.

        public ulong Seed => 1UL; // Expose the seed through this member.
        public int NextDoubleCalls { get; private set; } // Expose the next double calls through this member.

        public ulong NextUInt64() => 0UL; // Return a fixed unsigned draw to make this fixture deterministic.

        public double NextDouble() // Supply controlled floating-point draws for the scenario.
        { // Prepare the local state needed to produce the result of NextDouble.
            NextDoubleCalls++; // Advance the next double calls after processing the current value.
            return _nextDouble; // Pass the resulting next double back to the caller.
        } // End NextDouble after resolving its result or failure path.

        public int NextInt32(int exclusiveMax) => 0; // Return the first eligible index for this deterministic fixture.

        public int NextInt32(int inclusiveMin, int exclusiveMax) => inclusiveMin; // Expose the result of next int32 through the int contract.

        public void Fill(Span<byte> buffer) => buffer.Clear(); // Perform fill using the supplied inputs.
    } // End the fixture scope for FixedRandomSource.
} // End the fixture scope for IteratedGreedyTests.
