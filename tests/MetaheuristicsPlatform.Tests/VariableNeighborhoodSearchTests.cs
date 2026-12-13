using MetaheuristicsPlatform.Algorithms.Neighborhood; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class VariableNeighborhoodSearchTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for VariableNeighborhoodSearchTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void VndRestartsAtFirstNeighborhoodAfterImprovement() // Verify the scenario for vnd restarts at first neighborhood after improvement.
    { // Set up the input and exercise the contract under test.
        var first = new ConditionalLocalSearch(from: 5, to: 10); // Keep the first local to the operation that uses it below.
        var second = new ConditionalLocalSearch(from: 0, to: 5); // Keep the second local to the operation that uses it below.

        var optimizer = new VariableNeighborhoodDescentOptimizer<int>( // Keep the optimizer local to the operation that uses it below.
            Initial(0), // Use the value computed by Initial as an input to VariableNeighborhoodDescentOptimizer<int>.
            new ILocalSearchProcedure<int>[] { first, second }); // Supply the ordered entries as one input to the enclosing operation.

        OptimizationResult<int> result = optimizer.Optimize( // Retain the integer optimization result for the assertions that follow.
            new QuadraticProblem(10), // Construct the value consumed as input 1 to Optimize.
            new VariableNeighborhoodDescentParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                MaximumNeighborhoodRestarts = 10 // Set the constructed object's maximum neighborhood restarts before using it.
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(10, result.BestSolution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0.0, result.BestFitness, 12); // Compare the observed result with the fixture's expectation.
        Assert.Equal("VariableNeighborhoodLocalOptimum", result.StopDecision.Criterion); // Compare the observed result with the fixture's expectation.
        Assert.Equal(3, first.Calls); // Compare the observed result with the fixture's expectation.
        Assert.Equal(2, second.Calls); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReusableVndProcedureCanBeComposedInsideVns() // Verify the scenario for reusable vnd procedure can be composed inside vns.
    { // Set up the input and exercise the contract under test.
        var vnd = new VariableNeighborhoodDescentProcedure<int>( // Keep the vnd local to the operation that uses it below.
            new ILocalSearchProcedure<int>[] // Supply the ordered entries as one input to the enclosing operation.
            { // List the values in the order expected by the receiving operation.
                new ConditionalLocalSearch(from: 6, to: 10), // Set entry 0 in the ordered data supplied by this initializer.
                new IdentityLocalSearch() // Set entry 1 in the ordered data supplied by this initializer.
            }); // Complete the initialized argument before invoking the surrounding operation.

        var optimizer = new VariableNeighborhoodSearchOptimizer<int>( // Keep the optimizer local to the operation that uses it below.
            Initial(0), // Use the value computed by Initial as an input to VariableNeighborhoodSearchOptimizer<int>.
            new ISolutionPerturbation<int>[] // Provide the integer perturbations that the fixture makes available to the search.
            { // List the values in the order expected by the receiving operation.
                Perturb(static (ref int x) => x = 6) // Set entry 0 in the ordered data supplied by this initializer.
            }, // Complete the ordered fixture data before the next operation.
            vnd); // Supply vnd as input 3 to VariableNeighborhoodSearchOptimizer<int>.

        OptimizationResult<int> result = optimizer.Optimize( // Retain the integer optimization result for the assertions that follow.
            new QuadraticProblem(10), // Construct the value consumed as input 1 to Optimize.
            new VariableNeighborhoodSearchParameters { MaximumCycles = 1 }, // Construct the value consumed as input 2 to Optimize.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(10, result.BestSolution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0.0, result.BestFitness, 12); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void VnsResetsShakingNeighborhoodAfterStrictImprovement() // Verify the scenario for vns resets shaking neighborhood after strict improvement.
    { // Set up the input and exercise the contract under test.
        var first = new CountingPerturbation(static (ref int _) => { }); // Keep the first local to the operation that uses it below.
        var second = new CountingPerturbation(static (ref int x) => x = 6); // Keep the second local to the operation that uses it below.

        var optimizer = new VariableNeighborhoodSearchOptimizer<int>( // Keep the optimizer local to the operation that uses it below.
            Initial(0), // Use the value computed by Initial as an input to VariableNeighborhoodSearchOptimizer<int>.
            new ISolutionPerturbation<int>[] { first, second }, // Supply the ordered entries as one input to the enclosing operation.
            new TwoBasinLocalSearch()); // Construct the value consumed as input 3 to VariableNeighborhoodSearchOptimizer<int>.

        OptimizationResult<int> result = optimizer.Optimize( // Retain the integer optimization result for the assertions that follow.
            new QuadraticProblem(10), // Construct the value consumed as input 1 to Optimize.
            new VariableNeighborhoodSearchParameters { MaximumCycles = 1 }, // Construct the value consumed as input 2 to Optimize.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(10, result.BestSolution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0.0, result.BestFitness, 12); // Compare the observed result with the fixture's expectation.
        Assert.Equal("MaximumVnsCycles", result.StopDecision.Criterion); // Compare the observed result with the fixture's expectation.
        Assert.Equal(2, first.Calls); // Compare the observed result with the fixture's expectation.
        Assert.Equal(2, second.Calls); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void VnsNeverLosesBestSoFarWhenLaterShakesAreWorse() // Verify the scenario for vns never loses best so far when later shakes are worse.
    { // Set up the input and exercise the contract under test.
        var optimizer = new VariableNeighborhoodSearchOptimizer<int>( // Keep the optimizer local to the operation that uses it below.
            Initial(10), // Use the value computed by Initial as an input to VariableNeighborhoodSearchOptimizer<int>.
            new ISolutionPerturbation<int>[] // Provide the integer perturbations that the fixture makes available to the search.
            { // List the values in the order expected by the receiving operation.
                Perturb(static (ref int x) => x = 0) // Set entry 0 in the ordered data supplied by this initializer.
            }, // Complete the ordered fixture data before the next operation.
            new IdentityLocalSearch()); // Construct the value consumed as input 3 to VariableNeighborhoodSearchOptimizer<int>.

        OptimizationResult<int> result = optimizer.Optimize( // Retain the integer optimization result for the assertions that follow.
            new QuadraticProblem(10), // Construct the value consumed as input 1 to Optimize.
            new VariableNeighborhoodSearchParameters { MaximumCycles = 2 }, // Construct the value consumed as input 2 to Optimize.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(10, result.BestSolution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0.0, result.BestFitness, 12); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void VariableNeighborhoodParametersRejectInvalidCaps() // Verify the scenario for variable neighborhood parameters reject invalid caps.
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new VariableNeighborhoodDescentParameters // Check the preconditions enforced by Validate before continuing.
            { // Supply the configuration values before the constructed object is used.
                MaximumNeighborhoodRestarts = 0 // Set the constructed object's maximum neighborhood restarts before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new VariableNeighborhoodSearchParameters // Check the preconditions enforced by Validate before continuing.
            { // Supply the configuration values before the constructed object is used.
                MaximumCycles = 0 // Set the constructed object's maximum cycles before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void VndAndVnsRequireAtLeastOneNeighborhood() // Verify the scenario for vnd and vns require at least one neighborhood.
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentException>(() => // Check how the operation rejects this invalid input or state.
            new VariableNeighborhoodDescentOptimizer<int>( // Construct the VariableNeighborhoodDescentOptimizer<int> value consumed at this point.
                Initial(0), // Use the value computed by Initial as an input to VariableNeighborhoodDescentOptimizer<int>.
                Array.Empty<ILocalSearchProcedure<int>>())); // Use the value computed by Empty as an input to VariableNeighborhoodDescentOptimizer<int>.

        Assert.Throws<ArgumentException>(() => // Check how the operation rejects this invalid input or state.
            new VariableNeighborhoodSearchOptimizer<int>( // Construct the VariableNeighborhoodSearchOptimizer<int> value consumed at this point.
                Initial(0), // Use the value computed by Initial as an input to VariableNeighborhoodSearchOptimizer<int>.
                Array.Empty<ISolutionPerturbation<int>>(), // Use the value computed by Empty as an input to VariableNeighborhoodSearchOptimizer<int>.
                new IdentityLocalSearch())); // Construct the value consumed as input 3 to VariableNeighborhoodSearchOptimizer<int>.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void CatalogContainsVariableNeighborhoodStableIds() // Verify the scenario for catalog contains variable neighborhood stable ids.
    { // Set up the input and exercise the contract under test.
        foreach (string id in new[] // Process each id from the supplied sequence.
                 { // List the values in the order expected by the receiving operation.
                     "variable-neighborhood-descent", // Set the deterministic fixture value at position 0.
                     "variable-neighborhood-search-mladenovic-hansen" // Set the deterministic fixture value at position 1.
                 }) // Complete the ordered fixture data before the next operation.
        { // Handle the current id from the input sequence.
            MetaheuristicCatalogEntry entry = MetaheuristicCatalog.GetRequired(id); // Keep the entry local to the operation that uses it below.
            Assert.Equal(id, entry.Id); // Compare the observed result with the fixture's expectation.
            Assert.True(entry.RequiresComposition); // Require the predicate for this scenario to hold.
        } // Finish the current id before advancing the sequence.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PublicAlgorithmIdsExposeVariableNeighborhoodMethods() // Verify the scenario for public algorithm ids expose variable neighborhood methods.
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "variable-neighborhood-descent", // Supply the expected value from the fixture's contract.
            MetaheuristicAlgorithmIds.VariableNeighborhoodDescent); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "variable-neighborhood-search-mladenovic-hansen", // Supply the expected value from the fixture's contract.
            MetaheuristicAlgorithmIds.VariableNeighborhoodSearch); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void VnsDescriptorCarriesOriginalScientificReference() // Verify the scenario for vns descriptor carries original scientific reference.
    { // Set up the input and exercise the contract under test.
        var optimizer = new VariableNeighborhoodSearchOptimizer<int>( // Keep the optimizer local to the operation that uses it below.
            Initial(0), // Use the value computed by Initial as an input to VariableNeighborhoodSearchOptimizer<int>.
            new ISolutionPerturbation<int>[] // Provide the integer perturbations that the fixture makes available to the search.
            { // List the values in the order expected by the receiving operation.
                Perturb(static (ref int _) => { }) // Set entry 0 in the ordered data supplied by this initializer.
            }, // Complete the ordered fixture data before the next operation.
            new IdentityLocalSearch()); // Construct the value consumed as input 3 to VariableNeighborhoodSearchOptimizer<int>.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference => reference.Doi == "10.1016/S0305-0548(97)00031-2"); // Provide the callback that supplies this argument's behavior when invoked.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference => reference.Doi == "10.1016/S0377-2217(00)00100-4"); // Provide the callback that supplies this argument's behavior when invoked.
    } // End the scenario after all assertions have been evaluated.

    private static INeighborhoodSearchInitialSolutionGenerator<int> Initial(int value) => // Expose the result of initial through the INeighborhoodSearchInitialSolutionGenerator<int> contract.
        new DelegateNeighborhoodSearchInitialSolutionGenerator<int>((_, _) => value); // Produce the result of Initial from this expression.

    private delegate void RefIntAction(ref int value); // Define the caller-supplied operation represented by RefIntAction.

    private static ISolutionPerturbation<int> Perturb(RefIntAction action) => // Expose the result of perturb through the ISolutionPerturbation<int> contract.
        new DelegateSolutionPerturbation<int>( // Produce the result of Perturb from this expression.
            (ref int solution, IOptimizationProblem<int> _, MetaheuristicsPlatform.Random.IRandomSource __) => // Supply a callback that the enclosing operation invokes with its current input.
                action(ref solution)); // Expose the result of perturb through the ISolutionPerturbation<int> contract.

    private sealed class CountingPerturbation : ISolutionPerturbation<int> // Provide the ISolutionPerturbation<int> contract through CountingPerturbation.
    { // Keep scenario setup and checks for CountingPerturbation together.
        private readonly RefIntAction _action; // Retain the fixture's action for use across its operations.

        public CountingPerturbation(RefIntAction action) => _action = action; // Initialize the state owned by this CountingPerturbation instance.

        public int Calls { get; private set; } // Expose the calls through this member.

        public void Perturb( // Perform perturb using the supplied inputs.
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            MetaheuristicsPlatform.Random.IRandomSource random) // Use the caller's random stream supplied by the caller.
        { // Limit intermediate state for Perturb to the current operation.
            Calls++; // Advance the calls after processing the current value.
            _action(ref solution); // Perform the action operation before continuing with this path.
        } // Return control to the caller after Perturb completes.
    } // End the fixture scope for CountingPerturbation.

    private sealed class ConditionalLocalSearch : ILocalSearchProcedure<int> // Provide the ILocalSearchProcedure<int> contract through ConditionalLocalSearch.
    { // Keep scenario setup and checks for ConditionalLocalSearch together.
        private readonly int _from; // Retain the fixture's from for use across its operations.
        private readonly int _to; // Keep the to as state owned by this type.

        public ConditionalLocalSearch(int from, int to) // Initialize a ConditionalLocalSearch with the state supplied by its caller.
        { // Establish the initial state of ConditionalLocalSearch.
            _from = from; // Set the from for later work on this path.
            _to = to; // Set the to for later work on this path.
        } // Complete ConditionalLocalSearch construction after its initialization steps.

        public int Calls { get; private set; } // Expose the calls through this member.

        public LocalSearchProcedureResult Improve( // Run the local improvement and report its result through the shared procedure contract.
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            double currentFitness, // Receive the recorded score of the current candidate before proposing an update.
            OptimizationContext<int> context, // Use the context carrying run state and services supplied by the caller.
            ISolutionCloner<int> solutionCloner, // Use the solution snapshot policy supplied by the caller.
            CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
        { // Prepare the local state needed to produce the result of Improve.
            Calls++; // Advance the calls after processing the current value.

            if (solution != _from) // Handle the case where the compared values differ.
            { // Resolve this case immediately instead of running the rest of the operation.
                return new LocalSearchProcedureResult( // Return the local-search outcome and its accounting through the common result contract.
                    currentFitness, // Pass the current fitness to LocalSearchProcedureResult.
                    0, // Supply this fixed value at argument 2 of LocalSearchProcedureResult.
                    localOptimum: true, // Supply the fixture's local-optimum flag to the returned procedure result.
                    StoppingDecision.Continue("LocalOptimum")); // Use the value computed by Continue as an input to LocalSearchProcedureResult.
            } // Continue into the remaining work only when this early-return condition does not hold.

            double candidateFitness = context.Evaluate(_to); // Compute the proposed fitness once for the operations that follow.
            if (!context.Problem.Sense.IsBetter(candidateFitness, currentFitness)) // Handle the case rejected by the predicate.
            { // Enter the replacement path only for a better objective under the configured sense.
                return new LocalSearchProcedureResult( // Return the local-search outcome and its accounting through the common result contract.
                    currentFitness, // Pass the current fitness to LocalSearchProcedureResult.
                    0, // Supply this fixed value at argument 2 of LocalSearchProcedureResult.
                    localOptimum: true, // Supply the fixture's local-optimum flag to the returned procedure result.
                    StoppingDecision.Continue("LocalOptimum")); // Use the value computed by Continue as an input to LocalSearchProcedureResult.
            } // Keep the improvement update within the successful comparison branch.

            solution = _to; // Update the solution representation for the current search step.

            return new LocalSearchProcedureResult( // Return the local-search outcome and its accounting through the common result contract.
                candidateFitness, // Pass the proposed fitness to LocalSearchProcedureResult.
                1, // Supply this fixed value at argument 2 of LocalSearchProcedureResult.
                localOptimum: true, // Supply the fixture's local-optimum flag to the returned procedure result.
                StoppingDecision.Continue("LocalOptimum")); // Use the value computed by Continue as an input to LocalSearchProcedureResult.
        } // End Improve after resolving its result or failure path.
    } // End the fixture scope for ConditionalLocalSearch.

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
} // End the fixture scope for VariableNeighborhoodSearchTests.
