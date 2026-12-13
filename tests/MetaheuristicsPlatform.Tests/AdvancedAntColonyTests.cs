using MetaheuristicsPlatform.Algorithms.AntColony; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using Xunit; // Use xUnit's test discovery and assertion APIs.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class AdvancedAntColonyTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for AdvancedAntColonyTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void AcsDescriptorUsesCanonicalReference() // Verify the scenario for acs descriptor uses canonical reference.
    { // Set up the input and exercise the contract under test.
        var optimizer = CreateAcs(); // Keep the optimizer local to the operation that uses it below.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "ant-colony-system-dorigo-gambardella-1997", // Supply the expected value from the fixture's contract.
            optimizer.Descriptor.Id); // Read the stable identifier advertised by the implementation.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference => // Match scientific reference evidence using the predicate that follows.
                reference.Doi == "10.1109/4235.585892"); // Apply Contains at this point before continuing.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void MmasDescriptorUsesCanonicalReference() // Verify the scenario for mmas descriptor uses canonical reference.
    { // Set up the input and exercise the contract under test.
        var optimizer = CreateMmas(); // Keep the optimizer local to the operation that uses it below.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "max-min-ant-system-stutzle-hoos-2000", // Supply the expected value from the fixture's contract.
            optimizer.Descriptor.Id); // Read the stable identifier advertised by the implementation.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference => // Match scientific reference evidence using the predicate that follows.
                reference.Doi == "10.1016/S0167-739X(00)00043-1"); // Apply Contains at this point before continuing.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DefaultAdvancedParametersAreValid() // Verify the scenario for default advanced parameters are valid.
    { // Set up the input and exercise the contract under test.
        new AntColonySystemParameters().Validate(); // Check the preconditions enforced by Validate before continuing.
        new MaxMinAntSystemParameters().Validate(); // Check the preconditions enforced by Validate before continuing.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AcsUsesExactlyOneObjectiveEvaluationPerConstructedAnt() // Verify the scenario for acs uses exactly one objective evaluation per constructed ant.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            CreateAcs().Optimize( // Compute result from the inputs supplied in the following call.
                new TargetProblem(), // Construct the value consumed as input 1 to Optimize.
                new AntColonySystemParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    AntCount = 4, // Set the constructed object's ant count before using it.
                    MaximumIterations = 3 // Bound the number of search updates this fixture can run.
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 42UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(12, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
        Assert.Equal(3, result.Statistics.Iterations); // Check how many iterations the run actually completed.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void MmasBudgetStopsInsideColonyWithoutOvershoot() // Verify the scenario for mmas budget stops inside colony without overshoot.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            CreateMmas().Optimize( // Compute result from the inputs supplied in the following call.
                new TargetProblem(), // Construct the value consumed as input 1 to Optimize.
                new MaxMinAntSystemParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    AntCount = 10, // Set the constructed object's ant count before using it.
                    MaximumIterations = 10 // Bound the number of search updates this fixture can run.
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxEvaluationsStoppingCriterion(5), // Construct the value consumed as input 4 to Optimize.
                new OptimizationOptions { Seed = 7UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(5, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
        Assert.Equal("MaxEvaluations", result.StopDecision.Criterion); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0, result.Statistics.Iterations); // Check how many iterations the run actually completed.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SameSeedProducesSameAcsResult() // Verify the scenario for same seed produces same acs result.
    { // Set up the input and exercise the contract under test.
        var a = CreateAcs().Optimize( // Keep the a local to the operation that uses it below.
            new TargetProblem(), // Construct the value consumed as input 1 to Optimize.
            new AntColonySystemParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                AntCount = 6, // Set the constructed object's ant count before using it.
                MaximumIterations = 4 // Bound the number of search updates this fixture can run.
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
            new OptimizationOptions { Seed = 1234UL }, // Control the input random stream so repeated runs can be compared.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        var b = CreateAcs().Optimize( // Keep the b local to the operation that uses it below.
            new TargetProblem(), // Construct the value consumed as input 1 to Optimize.
            new AntColonySystemParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                AntCount = 6, // Set the constructed object's ant count before using it.
                MaximumIterations = 4 // Bound the number of search updates this fixture can run.
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
            new OptimizationOptions { Seed = 1234UL }, // Control the input random stream so repeated runs can be compared.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(a.BestSolution, b.BestSolution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(a.BestFitness, b.BestFitness); // Compare the observed result with the fixture's expectation.
        Assert.Equal(a.Statistics.Evaluations, b.Statistics.Evaluations); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void StableIdsSupportTypedFactoryRegistration() // Verify the scenario for stable ids support typed factory registration.
    { // Set up the input and exercise the contract under test.
        var acs = CreateAcs(); // Keep the acs local to the operation that uses it below.
        var mmas = CreateMmas(); // Keep the mmas local to the operation that uses it below.

        MetaheuristicFactory.Register( // Perform the register operation before continuing with this path.
            MetaheuristicAlgorithmIds.AntColonySystem, // Use MetaheuristicAlgorithmIds's ant colony system as an input to Register.
            () => acs, // Provide the callback that supplies this argument's behavior when invoked.
            replace: true); // Set the replace input explicitly for Register.

        MetaheuristicFactory.Register( // Perform the register operation before continuing with this path.
            MetaheuristicAlgorithmIds.MaxMinAntSystem, // Use MetaheuristicAlgorithmIds's max min ant system as an input to Register.
            () => mmas, // Provide the callback that supplies this argument's behavior when invoked.
            replace: true); // Set the replace input explicitly for Register.

        Assert.Same( // Verify that the operation preserves reference identity.
            acs, // Supply acs as input 1 to Same.
            MetaheuristicFactory.Create< // Resolve the registered optimizer through the production catalog to verify its wiring.
                AntColonySystemOptimizer<int,int,int,ThreeCandidateEnumerator>>( // Bind Create's generic slot 1 to AntColonySystemOptimizer<int,int,int,ThreeCandidateEnumerator>.
                MetaheuristicAlgorithmIds.AntColonySystem)); // Use the stable identifier associated with the concrete type expected by this test.

        Assert.Same( // Verify that the operation preserves reference identity.
            mmas, // Supply mmas as input 1 to Same.
            MetaheuristicFactory.Create< // Resolve the registered optimizer through the production catalog to verify its wiring.
                MaxMinAntSystemOptimizer<int,int,int,ThreeCandidateEnumerator>>( // Bind Create's generic slot 1 to MaxMinAntSystemOptimizer<int,int,int,ThreeCandidateEnumerator>.
                MetaheuristicAlgorithmIds.MaxMinAntSystem)); // Use the stable identifier associated with the concrete type expected by this test.
    } // End the scenario after all assertions have been evaluated.

    private static AntColonySystemOptimizer< // Construct the acs consumed by the caller.
        int,int,int,ThreeCandidateEnumerator> CreateAcs() => // Bind AntColonySystemOptimizer's generic slot 1 to int.
        new( // Assemble the target-typed result using the ordered inputs below.
            new SumToTargetConstructionModel(), // Construct the value consumed as input 1 to the enclosing constructor.
            new ConstantAntSystemDepositPolicy<int>(1.0)); // Construct the value consumed as input 2 to the enclosing constructor.

    private static MaxMinAntSystemOptimizer< // Construct the mmas consumed by the caller.
        int,int,int,ThreeCandidateEnumerator> CreateMmas() => // Bind MaxMinAntSystemOptimizer's generic slot 1 to int.
        new( // Assemble the target-typed result using the ordered inputs below.
            new SumToTargetConstructionModel(), // Construct the value consumed as input 1 to the enclosing constructor.
            new ConstantAntSystemDepositPolicy<int>(0.1)); // Construct the value consumed as input 2 to the enclosing constructor.

    private sealed class TargetProblem : IOptimizationProblem<int> // Provide the IOptimizationProblem<int> contract through TargetProblem.
    { // Keep scenario setup and checks for TargetProblem together.
        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.
        public double Evaluate(int solution) => // Score the fixture's integer representation through its objective contract.
            Math.Abs(10 - solution) + 1.0; // Use the magnitude so the sign does not affect this quantity.
    } // End the fixture scope for TargetProblem.

    private struct ThreeCandidateEnumerator : // Keep the fixture inputs and operations supplied by ThreeCandidateEnumerator together.
        IAntColonyCandidateEnumerator<int> // Provide the IAntColonyCandidateEnumerator<int> contract through this implementation.
    { // Keep scenario setup and checks for ThreeCandidateEnumerator together.
        private int _index; // Retain the fixture's index for use across its operations.

        public bool MoveNext(out int component) // Expose the result of move next through the bool contract.
        { // Prepare the local state needed to produce the result of MoveNext.
            _index++; // Advance the index after processing the current value.

            if (_index <= 3) // Enter this case when the value reaches the lower side of the comparison boundary.
            { // Keep the work that depends on this condition within the guarded path.
                component = _index; // Set the component for later work on this path.
                return true; // Report the affirmative outcome for this path.
            } // Rejoin the enclosing operation after handling this condition.

            component = default; // Set the component for later work on this path.
            return false; // Report the negative outcome for this path.
        } // End MoveNext after resolving its result or failure path.
    } // End the fixture scope for ThreeCandidateEnumerator.

    private sealed class SumToTargetConstructionModel : // Keep the fixture inputs and operations supplied by SumToTargetConstructionModel together.
        IAntColonyConstructionModel< // Supply the type arguments used by IAntColonyConstructionModel.
            int,int,int,ThreeCandidateEnumerator> // Bind IAntColonyConstructionModel's generic slot 1 to int.
    { // Keep scenario setup and checks for SumToTargetConstructionModel together.
        public int CreateInitialSolution( // Construct the initial solution consumed by the caller.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => 0; // Use the supplied random stream so this operation participates in the caller's stochastic sequence.

        public bool IsComplete( // Expose the predicate used to decide whether the current operation has finished.
            in int solution, // Read the integer fixture state without replacing it.
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            solution >= 10; // Produce the result of IsComplete from this expression.

        public ThreeCandidateEnumerator GetCandidateEnumerator( // Expose the result of get candidate enumerator through the ThreeCandidateEnumerator contract.
            in int solution, // Read the integer fixture state without replacing it.
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            new(); // Start with a freshly constructed value using its default configuration.

        public int GetPheromoneKey( // Expose the result of get pheromone key through the int contract.
            in int solution, // Read the integer fixture state without replacing it.
            in int component, // Receive the component through the int contract.
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            (solution * 10) + component; // Produce the result of GetPheromoneKey from this expression.

        public double EvaluateHeuristic( // Expose the result of evaluate heuristic through the double contract.
            in int solution, // Read the integer fixture state without replacing it.
            in int component, // Receive the component through the int contract.
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            1.0 / (1.0 + Math.Abs(10 - (solution + component))); // Produce the result of EvaluateHeuristic from this expression.

        public void ApplyComponent( // Perform apply component using the supplied inputs.
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            in int component, // Receive the component through the int contract.
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            solution += component; // Accumulate this contribution in the solution representation.
    } // End the fixture scope for SumToTargetConstructionModel.

    private sealed class NeverStoppingCriterion : IStoppingCriterion // Provide a fixture policy that leaves termination to the other configured limits.
    { // Keep scenario setup and checks for NeverStoppingCriterion together.
        public string Name => "Never"; // Identify the fixture policy that never asks the run to stop.

        public StoppingDecision Evaluate( // Implement the checkpoint decision exposed by this fixture's stopping policy.
            in OptimizationState state, // Read the current run snapshot without modifying it.
            OptimizationSense sense) => // Interpret objective comparisons using the caller's direction.
            StoppingDecision.Continue(Name); // Leave the run's termination decision to the other applicable limits.
    } // End the fixture scope for NeverStoppingCriterion.
} // End the fixture scope for AdvancedAntColonyTests.
