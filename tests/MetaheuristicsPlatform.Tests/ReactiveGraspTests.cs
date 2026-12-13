using MetaheuristicsPlatform.Algorithms.Constructive; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.Neighborhood; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using Xunit; // Use xUnit's test discovery and assertion APIs.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ReactiveGraspTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for ReactiveGraspTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void InitialReactiveProbabilitiesAreUniform() // Verify the scenario for initial reactive probabilities are uniform.
    { // Set up the input and exercise the contract under test.
        var controller = // Keep the controller local to the operation that uses it below.
            new PraisRibeiroReactiveAlphaController( // Construct the value used for controller before invoking its consumers.
                new[] { 0.1, 0.5, 0.9 }, // Supply the ordered entries as one input to the enclosing operation.
                probabilityUpdatePeriod: 10, // Set the probability update period input explicitly for PraisRibeiroReactiveAlphaController.
                OptimizationSense.Minimize); // Read the minimize value for PraisRibeiroReactiveAlphaController.

        Assert.Equal(1.0 / 3.0, controller.GetProbability(0), 12); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1.0 / 3.0, controller.GetProbability(1), 12); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1.0 / 3.0, controller.GetProbability(2), 12); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0, controller.ProbabilityUpdates); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void MinimizationRatioUpdateFavorsLowerAverageObjective() // Verify the scenario for minimization ratio update favors lower average objective.
    { // Set up the input and exercise the contract under test.
        var controller = // Keep the controller local to the operation that uses it below.
            new PraisRibeiroReactiveAlphaController( // Construct the value used for controller before invoking its consumers.
                new[] { 0.1, 0.9 }, // Supply the ordered entries as one input to the enclosing operation.
                probabilityUpdatePeriod: 2, // Set the probability update period input explicitly for PraisRibeiroReactiveAlphaController.
                OptimizationSense.Minimize); // Read the minimize value for PraisRibeiroReactiveAlphaController.

        controller.Observe(0, 10.0); // Perform the observe operation before continuing with this path.
        controller.Observe(1, 20.0); // Perform the observe operation before continuing with this path.

        Assert.Equal(2.0 / 3.0, controller.GetProbability(0), 12); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1.0 / 3.0, controller.GetProbability(1), 12); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1, controller.ProbabilityUpdates); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void MaximizationMirrorRatioFavorsHigherAverageObjective() // Verify the scenario for maximization mirror ratio favors higher average objective.
    { // Set up the input and exercise the contract under test.
        var controller = // Keep the controller local to the operation that uses it below.
            new PraisRibeiroReactiveAlphaController( // Construct the value used for controller before invoking its consumers.
                new[] { 0.1, 0.9 }, // Supply the ordered entries as one input to the enclosing operation.
                probabilityUpdatePeriod: 2, // Set the probability update period input explicitly for PraisRibeiroReactiveAlphaController.
                OptimizationSense.Maximize); // Read the maximize value for PraisRibeiroReactiveAlphaController.

        controller.Observe(0, 20.0); // Perform the observe operation before continuing with this path.
        controller.Observe(1, 10.0); // Perform the observe operation before continuing with this path.

        Assert.Equal(2.0 / 3.0, controller.GetProbability(0), 12); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1.0 / 3.0, controller.GetProbability(1), 12); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1, controller.ProbabilityUpdates); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ProbabilityUpdateWaitsUntilEveryAlphaHasBeenObserved() // Verify the scenario for probability update waits until every alpha has been observed.
    { // Set up the input and exercise the contract under test.
        var controller = // Keep the controller local to the operation that uses it below.
            new PraisRibeiroReactiveAlphaController( // Construct the value used for controller before invoking its consumers.
                new[] { 0.1, 0.9 }, // Supply the ordered entries as one input to the enclosing operation.
                probabilityUpdatePeriod: 1, // Set the probability update period input explicitly for PraisRibeiroReactiveAlphaController.
                OptimizationSense.Minimize); // Read the minimize value for PraisRibeiroReactiveAlphaController.

        controller.Observe(0, 10.0); // Perform the observe operation before continuing with this path.

        Assert.Equal(0, controller.ProbabilityUpdates); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1, controller.DistinctObserved); // Compare the observed result with the fixture's expectation.

        controller.Observe(1, 20.0); // Perform the observe operation before continuing with this path.

        Assert.Equal(1, controller.ProbabilityUpdates); // Compare the observed result with the fixture's expectation.
        Assert.Equal(2, controller.DistinctObserved); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void CanonicalRatioUpdateRejectsZeroOrNegativeObjectives() // Verify the scenario for canonical ratio update rejects zero or negative objectives.
    { // Set up the input and exercise the contract under test.
        var controller = // Keep the controller local to the operation that uses it below.
            new PraisRibeiroReactiveAlphaController( // Construct the value used for controller before invoking its consumers.
                new[] { 0.1, 0.9 }, // Supply the ordered entries as one input to the enclosing operation.
                probabilityUpdatePeriod: 2, // Set the probability update period input explicitly for PraisRibeiroReactiveAlphaController.
                OptimizationSense.Minimize); // Read the minimize value for PraisRibeiroReactiveAlphaController.

        controller.Observe(0, 10.0); // Perform the observe operation before continuing with this path.

        InvalidOperationException exception = // Keep the exception local to the operation that uses it below.
            Assert.Throws<InvalidOperationException>( // Compute exception from the inputs supplied in the following call.
                () => controller.Observe(1, 0.0)); // Defer the invalid call until the assertion can observe its exception.

        Assert.True( // Require the predicate below to hold for the resulting state.
            exception.Message.Contains( // Use the value computed by Contains as an input to True.
                "strictly positive", // Supply the fixture text expected by Contains.
                StringComparison.OrdinalIgnoreCase)); // Use StringComparison's ordinal ignore case as an input to Contains.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void RouletteSelectionUsesCurrentReactiveProbabilities() // Verify the scenario for roulette selection uses current reactive probabilities.
    { // Set up the input and exercise the contract under test.
        var controller = // Keep the controller local to the operation that uses it below.
            new PraisRibeiroReactiveAlphaController( // Construct the value used for controller before invoking its consumers.
                new[] { 0.1, 0.9 }, // Supply the ordered entries as one input to the enclosing operation.
                probabilityUpdatePeriod: 2, // Set the probability update period input explicitly for PraisRibeiroReactiveAlphaController.
                OptimizationSense.Minimize); // Read the minimize value for PraisRibeiroReactiveAlphaController.

        controller.Observe(0, 10.0); // Perform the observe operation before continuing with this path.
        controller.Observe(1, 20.0); // Perform the observe operation before continuing with this path.

        int selected = // Keep the selected local to the operation that uses it below.
            controller.SelectAlphaIndex( // Compute selected from the inputs supplied in the following call.
                new FixedDoubleRandomSource(0.80)); // Construct the value consumed as input 1 to SelectAlphaIndex.

        Assert.Equal(1, selected); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0.9, controller.GetAlpha(selected), 12); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReactiveParametersRejectInvalidAlphaSets() // Verify the scenario for reactive parameters reject invalid alpha sets.
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentException>(() => // Check how the operation rejects this invalid input or state.
            new ReactiveGraspParameters // Check the preconditions enforced by Validate before continuing.
            { // Supply the configuration values before the constructed object is used.
                AlphaValues = Array.Empty<double>() // Set the constructed object's alpha values before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentException>(() => // Check how the operation rejects this invalid input or state.
            new ReactiveGraspParameters // Check the preconditions enforced by Validate before continuing.
            { // Supply the configuration values before the constructed object is used.
                AlphaValues = new[] { 0.2, 0.2 } // Set the constructed object's alpha values before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new ReactiveGraspParameters // Check the preconditions enforced by Validate before continuing.
            { // Supply the configuration values before the constructed object is used.
                AlphaValues = new[] { -0.1, 0.5 } // Set the constructed object's alpha values before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new ReactiveGraspParameters // Check the preconditions enforced by Validate before continuing.
            { // Supply the configuration values before the constructed object is used.
                ProbabilityUpdatePeriod = 0 // Set the constructed object's probability update period before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReactiveOptimizerUsesCommonIterationStoppingLifecycle() // Verify the scenario for reactive optimizer uses common iteration stopping lifecycle.
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new ReactiveGraspOptimizer<int>( // Construct the value used for optimizer before invoking its consumers.
                new PositiveFixedConstructionProcedure(), // Construct the value consumed as input 1 to ReactiveGraspOptimizer<int>.
                new NoOpLocalSearchProcedure()); // Construct the value consumed as input 2 to ReactiveGraspOptimizer<int>.

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new PositiveMinimizationProblem(), // Construct the value consumed as input 1 to Optimize.
                new ReactiveGraspParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    MaximumIterations = 20, // Bound the number of search updates this fixture can run.
                    AlphaValues = new[] { 0.2 }, // Set the constructed object's alpha values before using it.
                    ProbabilityUpdatePeriod = 1 // Set the constructed object's probability update period before using it.
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxIterationsStoppingCriterion(3), // Construct the value consumed as input 4 to Optimize.
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal("MaxIterations", result.StopDecision.Criterion); // Compare the observed result with the fixture's expectation.
        Assert.Equal("reactive-grasp-prais-ribeiro-2000", result.Algorithm.Id); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void CanonicalGraspNowUsesCommonIterationStoppingLifecycle() // Verify the scenario for canonical grasp now uses common iteration stopping lifecycle.
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new GraspOptimizer<int>( // Construct the value used for optimizer before invoking its consumers.
                new PositiveFixedConstructionProcedure(), // Construct the value consumed as input 1 to GraspOptimizer<int>.
                new NoOpLocalSearchProcedure()); // Construct the value consumed as input 2 to GraspOptimizer<int>.

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new PositiveMinimizationProblem(), // Construct the value consumed as input 1 to Optimize.
                new GraspParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    MaximumIterations = 20, // Bound the number of search updates this fixture can run.
                    Alpha = 0.2 // Set the constructed object's alpha before using it.
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxIterationsStoppingCriterion(2), // Construct the value consumed as input 4 to Optimize.
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal("MaxIterations", result.StopDecision.Criterion); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void StableIdAndRuntimeCatalogExposeReactiveGrasp() // Verify the scenario for stable id and runtime catalog expose reactive grasp.
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "reactive-grasp-prais-ribeiro-2000", // Supply the expected value from the fixture's contract.
            MetaheuristicAlgorithmIds.ReactiveGrasp); // Read the observed result to compare against the expectation.

        MetaheuristicCatalogEntry entry = // Keep the entry local to the operation that uses it below.
            MetaheuristicCatalog.GetRequired( // Compute entry from the inputs supplied in the following call.
                MetaheuristicAlgorithmIds.ReactiveGrasp); // Use MetaheuristicAlgorithmIds's reactive grasp as an input to GetRequired.

        Assert.Equal("constructive-methods", entry.Category); // Compare the observed result with the fixture's expectation.
        Assert.True(entry.RequiresComposition); // Require the predicate for this scenario to hold.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReactiveDescriptorCarriesPraisRibeiroReference() // Verify the scenario for reactive descriptor carries prais ribeiro reference.
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new ReactiveGraspOptimizer<int>( // Construct the value used for optimizer before invoking its consumers.
                new PositiveFixedConstructionProcedure(), // Construct the value consumed as input 1 to ReactiveGraspOptimizer<int>.
                new NoOpLocalSearchProcedure()); // Construct the value consumed as input 2 to ReactiveGraspOptimizer<int>.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference => // Match scientific reference evidence using the predicate that follows.
                reference.Doi == "10.1287/ijoc.12.3.164.12639"); // Apply Contains at this point before continuing.
    } // End the scenario after all assertions have been evaluated.

    private sealed class PositiveMinimizationProblem : // Keep the fixture inputs and operations supplied by PositiveMinimizationProblem together.
        IOptimizationProblem<int> // Provide the IOptimizationProblem<int> contract through this implementation.
    { // Keep scenario setup and checks for PositiveMinimizationProblem together.
        public OptimizationSense Sense => // Expose the sense through this member.
            OptimizationSense.Minimize; // Resolve the value returned as the sense.

        public double Evaluate(int solution) => // Score the fixture's integer representation through its objective contract.
            Math.Max(1.0, solution); // Resolve the extremum of the supplied values before using it below.
    } // End the fixture scope for PositiveMinimizationProblem.

    private sealed class PositiveFixedConstructionProcedure : // Keep the fixture inputs and operations supplied by PositiveFixedConstructionProcedure together.
        IGraspConstructionProcedure<int> // Provide the IGraspConstructionProcedure<int> contract through this implementation.
    { // Keep scenario setup and checks for PositiveFixedConstructionProcedure together.
        public GraspConstructionResult<int> Construct( // Expose the result of construct through the GraspConstructionResult<int> contract.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            double alpha, // Receive the alpha through the double contract.
            int maximumConstructionSteps, // Receive the maximum construction steps through the int contract.
            CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
        { // Prepare the local state needed to produce the result of Construct.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            return new GraspConstructionResult<int>( // Package this path's result using GraspConstructionResult<int>.
                Solution: 10, // Set the solution input explicitly for GraspConstructionResult<int>.
                ConstructionSteps: 1, // Set the construction steps input explicitly for GraspConstructionResult<int>.
                GreedyScoreEvaluations: 1); // Supply the objective-call accounting for this operation or result.
        } // End Construct after resolving its result or failure path.
    } // End the fixture scope for PositiveFixedConstructionProcedure.

    private sealed class NoOpLocalSearchProcedure : // Keep the fixture inputs and operations supplied by NoOpLocalSearchProcedure together.
        ILocalSearchProcedure<int> // Provide the ILocalSearchProcedure<int> contract through this implementation.
    { // Keep scenario setup and checks for NoOpLocalSearchProcedure together.
        public LocalSearchProcedureResult Improve( // Run the local improvement and report its result through the shared procedure contract.
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            double currentFitness, // Receive the recorded score of the current candidate before proposing an update.
            OptimizationContext<int> context, // Use the context carrying run state and services supplied by the caller.
            ISolutionCloner<int> solutionCloner, // Use the solution snapshot policy supplied by the caller.
            CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
        { // Prepare the local state needed to produce the result of Improve.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            return new LocalSearchProcedureResult( // Return the local-search outcome and its accounting through the common result contract.
                currentFitness, // Pass the current fitness to LocalSearchProcedureResult.
                acceptedMoves: 0, // Set the accepted moves input explicitly for LocalSearchProcedureResult.
                localOptimum: true, // Supply the fixture's local-optimum flag to the returned procedure result.
                StoppingDecision.Continue("NoOpLocalSearch")); // Use the value computed by Continue as an input to LocalSearchProcedureResult.
        } // End Improve after resolving its result or failure path.
    } // End the fixture scope for NoOpLocalSearchProcedure.

    private sealed class FixedDoubleRandomSource : // Keep the fixture inputs and operations supplied by FixedDoubleRandomSource together.
        IRandomSource // Provide the IRandomSource contract through this implementation.
    { // Keep scenario setup and checks for FixedDoubleRandomSource together.
        private readonly double _value; // Retain the fixture's value for use across its operations.

        public FixedDoubleRandomSource(double value) // Initialize a FixedDoubleRandomSource with the state supplied by its caller.
        { // Establish the initial state of FixedDoubleRandomSource.
            _value = value; // Set the value for later work on this path.
        } // Complete FixedDoubleRandomSource construction after its initialization steps.

        public ulong Seed => 1UL; // Expose the seed through this member.

        public ulong NextUInt64() => 0UL; // Return a fixed unsigned draw to make this fixture deterministic.

        public double NextDouble() => _value; // Expose the result of next double through the double contract.

        public int NextInt32(int exclusiveMax) => 0; // Return the first eligible index for this deterministic fixture.

        public int NextInt32( // Implement the integer draw contract used by the controlled random fixture.
            int inclusiveMin, // Receive the inclusive min through the int contract.
            int exclusiveMax) => // Receive the exclusive max through the int contract.
            inclusiveMin; // Produce the result of NextInt32 from this expression.

        public void Fill(Span<byte> buffer) => // Perform fill using the supplied inputs.
            buffer.Clear(); // Discard the previous contents before this storage is reused.
    } // End the fixture scope for FixedDoubleRandomSource.
} // End the fixture scope for ReactiveGraspTests.
