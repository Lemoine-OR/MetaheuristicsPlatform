using MetaheuristicsPlatform.Algorithms.Neighborhood; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class RestartIteratedLocalSearchTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for RestartIteratedLocalSearchTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void MultiStartRetainsBestSolutionAcrossIndependentStarts() // Verify the scenario for multi start retains best solution across independent starts.
    { // Set up the input and exercise the contract under test.
        var generator = new SequenceGenerator(0, 4, 5); // Keep the generator local to the operation that uses it below.
        var optimizer = new MultiStartLocalSearchOptimizer<int>( // Keep the optimizer local to the operation that uses it below.
            generator, // Supply generator as input 1 to MultiStartLocalSearchOptimizer<int>.
            new IdentityLocalSearch()); // Construct the value consumed as input 2 to MultiStartLocalSearchOptimizer<int>.

        OptimizationResult<int> result = optimizer.Optimize( // Retain the integer optimization result for the assertions that follow.
            new QuadraticProblem(5), // Construct the value consumed as input 1 to Optimize.
            new MultiStartLocalSearchParameters { MaximumStarts = 3 }, // Construct the value consumed as input 2 to Optimize.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(5, result.BestSolution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0.0, result.BestFitness, 12); // Compare the observed result with the fixture's expectation.
        Assert.Equal("MaximumStarts", result.StopDecision.Criterion); // Compare the observed result with the fixture's expectation.
        Assert.Equal(3, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void IlsPerturbationCanEscapeInitialBasin() // Verify the scenario for ils perturbation can escape initial basin.
    { // Set up the input and exercise the contract under test.
        var optimizer = new IteratedLocalSearchOptimizer<int>( // Keep the optimizer local to the operation that uses it below.
            Initial(0), // Use the value computed by Initial as an input to IteratedLocalSearchOptimizer<int>.
            new TwoBasinLocalSearch(), // Construct the value consumed as input 2 to IteratedLocalSearchOptimizer<int>.
            new DelegateSolutionPerturbation<int>( // Construct the value consumed as input 3 to IteratedLocalSearchOptimizer<int>.
                static (ref int solution, IOptimizationProblem<int> _, MetaheuristicsPlatform.Random.IRandomSource __) => // Supply a callback that the enclosing operation invokes with its current input.
                    solution += 6)); // Accumulate this contribution in the solution representation.

        OptimizationResult<int> result = optimizer.Optimize( // Retain the integer optimization result for the assertions that follow.
            new QuadraticProblem(10), // Construct the value consumed as input 1 to Optimize.
            new IteratedLocalSearchParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                MaximumIterations = 1, // Bound the number of search updates this fixture can run.
                Acceptance = NeighborhoodAcceptanceKind.ImprovingOnly // Set the constructed object's acceptance before using it.
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(10, result.BestSolution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0.0, result.BestFitness, 12); // Compare the observed result with the fixture's expectation.
        Assert.Equal("MaximumIlsIterations", result.StopDecision.Criterion); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void IlsAlwaysAcceptanceNeverLosesBestSoFar() // Verify the scenario for ils always acceptance never loses best so far.
    { // Set up the input and exercise the contract under test.
        var optimizer = new IteratedLocalSearchOptimizer<int>( // Keep the optimizer local to the operation that uses it below.
            Initial(10), // Use the value computed by Initial as an input to IteratedLocalSearchOptimizer<int>.
            new IdentityLocalSearch(), // Construct the value consumed as input 2 to IteratedLocalSearchOptimizer<int>.
            new DelegateSolutionPerturbation<int>( // Construct the value consumed as input 3 to IteratedLocalSearchOptimizer<int>.
                static (ref int solution, IOptimizationProblem<int> _, MetaheuristicsPlatform.Random.IRandomSource __) => // Supply a callback that the enclosing operation invokes with its current input.
                    solution = 0)); // Set the solution for later work on this path.

        OptimizationResult<int> result = optimizer.Optimize( // Retain the integer optimization result for the assertions that follow.
            new QuadraticProblem(10), // Construct the value consumed as input 1 to Optimize.
            new IteratedLocalSearchParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                MaximumIterations = 1, // Bound the number of search updates this fixture can run.
                Acceptance = NeighborhoodAcceptanceKind.Always // Set the constructed object's acceptance before using it.
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(10, result.BestSolution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0.0, result.BestFitness, 12); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void RestartAndIlsParametersRejectInvalidValues() // Verify the scenario for restart and ils parameters reject invalid values.
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new MultiStartLocalSearchParameters { MaximumStarts = 0 }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new IteratedLocalSearchParameters { MaximumIterations = 0 }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new IteratedLocalSearchParameters // Check the preconditions enforced by Validate before continuing.
            { // Supply the configuration values before the constructed object is used.
                Acceptance = (NeighborhoodAcceptanceKind)999 // Set the constructed object's acceptance before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void CatalogContainsRestartAndIlsStableIds() // Verify the scenario for catalog contains restart and ils stable ids.
    { // Set up the input and exercise the contract under test.
        string[] ids = // Keep the ids local to the operation that uses it below.
        [ // Provide the following sequence in the order expected by its consumer.
            "multi-start-local-search", // Include this entry in the order expected by the collection's consumer.
            "iterated-local-search-lourenco-martin-stutzle" // Include this entry in the order expected by the collection's consumer.
        ]; // Complete the sequence of values supplied as this input.

        foreach (string id in ids) // Process each id from the supplied sequence.
        { // Handle the current id from the input sequence.
            MetaheuristicCatalogEntry entry = MetaheuristicCatalog.GetRequired(id); // Keep the entry local to the operation that uses it below.
            Assert.Equal(id, entry.Id); // Compare the observed result with the fixture's expectation.
            Assert.True(entry.RequiresComposition); // Require the predicate for this scenario to hold.
        } // Finish the current id before advancing the sequence.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PublicAlgorithmIdsExposeRestartAndIls() // Verify the scenario for public algorithm ids expose restart and ils.
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "multi-start-local-search", // Supply the expected value from the fixture's contract.
            MetaheuristicAlgorithmIds.MultiStartLocalSearch); // Read the observed result to compare against the expectation.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "iterated-local-search-lourenco-martin-stutzle", // Supply the expected value from the fixture's contract.
            MetaheuristicAlgorithmIds.IteratedLocalSearch); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void IlsDescriptorCarriesCanonicalScientificReference() // Verify the scenario for ils descriptor carries canonical scientific reference.
    { // Set up the input and exercise the contract under test.
        var optimizer = new IteratedLocalSearchOptimizer<int>( // Keep the optimizer local to the operation that uses it below.
            Initial(0), // Use the value computed by Initial as an input to IteratedLocalSearchOptimizer<int>.
            new IdentityLocalSearch(), // Construct the value consumed as input 2 to IteratedLocalSearchOptimizer<int>.
            new DelegateSolutionPerturbation<int>( // Construct the value consumed as input 3 to IteratedLocalSearchOptimizer<int>.
                static (ref int solution, IOptimizationProblem<int> _, MetaheuristicsPlatform.Random.IRandomSource __) => // Supply a callback that the enclosing operation invokes with its current input.
                    solution++)); // Advance the solution representation after accounting for the current item.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference => reference.Doi == "10.1007/0-306-48056-5_11"); // Provide the callback that supplies this argument's behavior when invoked.
    } // End the scenario after all assertions have been evaluated.

    private static INeighborhoodSearchInitialSolutionGenerator<int> Initial(int value) => // Expose the result of initial through the INeighborhoodSearchInitialSolutionGenerator<int> contract.
        new DelegateNeighborhoodSearchInitialSolutionGenerator<int>((_, _) => value); // Produce the result of Initial from this expression.

    private sealed class SequenceGenerator : INeighborhoodSearchInitialSolutionGenerator<int> // Provide the INeighborhoodSearchInitialSolutionGenerator<int> contract through SequenceGenerator.
    { // Keep scenario setup and checks for SequenceGenerator together.
        private readonly int[] _values; // Retain the fixture's values for use across its operations.
        private int _index; // Retain the fixture's index for use across its operations.

        public SequenceGenerator(params int[] values) => _values = values; // Initialize the state owned by this SequenceGenerator instance.

        public int Create( // Construct the  consumed by the caller.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            MetaheuristicsPlatform.Random.IRandomSource random) // Use the caller's random stream supplied by the caller.
        { // Assemble the fixture supplied by Create.
            int index = Math.Min(_index, _values.Length - 1); // Keep the index local to the operation that uses it below.
            _index++; // Advance the index after processing the current value.
            return _values[index]; // Return the indexed entry from the coordinate values to the caller.
        } // Keep fixture construction outside the assertions so the test can focus on the outcome.
    } // End the fixture scope for SequenceGenerator.

    private sealed class IdentityLocalSearch : ILocalSearchProcedure<int> // Provide the ILocalSearchProcedure<int> contract through IdentityLocalSearch.
    { // Keep scenario setup and checks for IdentityLocalSearch together.
        public LocalSearchProcedureResult Improve( // Run the local improvement and report its result through the shared procedure contract.
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            double currentFitness, // Receive the recorded score of the current candidate before proposing an update.
            OptimizationContext<int> context, // Use the context carrying run state and services supplied by the caller.
            ISolutionCloner<int> solutionCloner, // Use the solution snapshot policy supplied by the caller.
            CancellationToken cancellationToken) => // Receive the cancellation signal owned by the caller.
            new( // Assemble the target-typed result using the ordered inputs below.
                currentFitness, // Initialize the constructed value using the current fitness.
                acceptedMoves: 0, // Set the accepted moves input explicitly for the target-typed constructor.
                localOptimum: true, // Supply the fixture's local-optimum flag to the returned procedure result.
                StoppingDecision.Continue("LocalOptimum")); // Use the value computed by Continue as argument 4.
    } // End the fixture scope for IdentityLocalSearch.

    private sealed class TwoBasinLocalSearch : ILocalSearchProcedure<int> // Provide the ILocalSearchProcedure<int> contract through TwoBasinLocalSearch.
    { // Keep scenario setup and checks for TwoBasinLocalSearch together.
        public LocalSearchProcedureResult Improve( // Run the local improvement and report its result through the shared procedure contract.
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            double currentFitness, // Receive the recorded score of the current candidate before proposing an update.
            OptimizationContext<int> context, // Use the context carrying run state and services supplied by the caller.
            ISolutionCloner<int> solutionCloner, // Use the solution snapshot policy supplied by the caller.
            CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
        { // Prepare the local state needed to produce the result of Improve.
            int localOptimum = solution >= 6 ? 10 : 0; // Keep the local optimum local to the operation that uses it below.
            if (solution == localOptimum) // Apply the case that requires these values to match.
            { // Resolve this case immediately instead of running the rest of the operation.
                return new LocalSearchProcedureResult( // Return the local-search outcome and its accounting through the common result contract.
                    currentFitness, // Pass the current fitness to LocalSearchProcedureResult.
                    0, // Supply this fixed value at argument 2 of LocalSearchProcedureResult.
                    localOptimum: true, // Supply the fixture's local-optimum flag to the returned procedure result.
                    StoppingDecision.Continue("LocalOptimum")); // Use the value computed by Continue as an input to LocalSearchProcedureResult.
            } // Continue into the remaining work only when this early-return condition does not hold.

            solution = localOptimum; // Update the solution representation for the current search step.
            double fitness = context.Evaluate(solution); // Compute the fitness data once for the operations that follow.
            return new LocalSearchProcedureResult( // Return the local-search outcome and its accounting through the common result contract.
                fitness, // Pass the fitness data to LocalSearchProcedureResult.
                1, // Supply this fixed value at argument 2 of LocalSearchProcedureResult.
                localOptimum: true, // Supply the fixture's local-optimum flag to the returned procedure result.
                StoppingDecision.Continue("LocalOptimum")); // Use the value computed by Continue as an input to LocalSearchProcedureResult.
        } // End Improve after resolving its result or failure path.
    } // End the fixture scope for TwoBasinLocalSearch.

    private sealed class QuadraticProblem : IOptimizationProblem<int> // Provide the IOptimizationProblem<int> contract through QuadraticProblem.
    { // Keep scenario setup and checks for QuadraticProblem together.
        private readonly int _target; // Retain the fixture's target for use across its operations.

        public QuadraticProblem(int target) => _target = target; // Initialize the state owned by this QuadraticProblem instance.

        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.

        public double Evaluate(int solution) => // Score the fixture's integer representation through its objective contract.
            (solution - _target) * (double)(solution - _target); // Produce the result of Evaluate from this expression.
    } // End the fixture scope for QuadraticProblem.
} // End the fixture scope for RestartIteratedLocalSearchTests.
