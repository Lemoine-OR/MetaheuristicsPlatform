using MetaheuristicsPlatform.Algorithms.AntColony; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using Xunit; // Use xUnit's test discovery and assertion APIs.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class AntSystemTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for AntSystemTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void DescriptorUsesStableCanonicalIdAndReference() // Verify the scenario for descriptor uses stable canonical id and reference.
    { // Set up the input and exercise the contract under test.
        AntSystemOptimizer<int, int, int, ThreeCandidateEnumerator> optimizer = // Keep the optimizer local to the operation that uses it below.
            CreateOptimizer(); // Use the result of CreateOptimizer as the optimizer for subsequent work.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "ant-system-dorigo-maniezzo-colorni-1996", // Supply the expected value from the fixture's contract.
            optimizer.Descriptor.Id); // Read the stable identifier advertised by the implementation.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference => // Match scientific reference evidence using the predicate that follows.
                reference.Doi == "10.1109/3477.484436"); // Apply Contains at this point before continuing.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DefaultParametersAreValid() // Verify the scenario for default parameters are valid.
    { // Set up the input and exercise the contract under test.
        new AntSystemParameters().Validate(); // Check the preconditions enforced by Validate before continuing.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void InvalidParametersAreRejected() // Verify the scenario for invalid parameters are rejected.
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new AntSystemParameters { AntCount = 0 }.Validate()); // Defer the invalid call until the assertion can observe its exception.

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new AntSystemParameters { MaximumIterations = 0 }.Validate()); // Defer the invalid call until the assertion can observe its exception.

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new AntSystemParameters { Alpha = -1.0 }.Validate()); // Defer the invalid call until the assertion can observe its exception.

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new AntSystemParameters { Beta = -1.0 }.Validate()); // Defer the invalid call until the assertion can observe its exception.

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new AntSystemParameters { EvaporationRate = 0.0 }.Validate()); // Defer the invalid call until the assertion can observe its exception.

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new AntSystemParameters { EvaporationRate = 1.0 }.Validate()); // Defer the invalid call until the assertion can observe its exception.

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new AntSystemParameters { InitialPheromone = 0.0 }.Validate()); // Defer the invalid call until the assertion can observe its exception.

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new AntSystemParameters { MaximumConstructionSteps = 0 }.Validate()); // Defer the invalid call until the assertion can observe its exception.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void FullIterationsUseExactlyOneObjectiveEvaluationPerAnt() // Verify the scenario for full iterations use exactly one objective evaluation per ant.
    { // Set up the input and exercise the contract under test.
        AntSystemOptimizer<int, int, int, ThreeCandidateEnumerator> optimizer = // Keep the optimizer local to the operation that uses it below.
            CreateOptimizer(); // Use the result of CreateOptimizer as the optimizer for subsequent work.

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new TargetProblem(), // Construct the value consumed as input 1 to Optimize.
                new AntSystemParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    AntCount = 4, // Set the constructed object's ant count before using it.
                    MaximumIterations = 3, // Bound the number of search updates this fixture can run.
                    Alpha = 1.0, // Set the constructed object's alpha before using it.
                    Beta = 1.0 // Set the constructed object's beta before using it.
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 42UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(12, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
        Assert.Equal(3, result.Statistics.Iterations); // Check how many iterations the run actually completed.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "MaximumAntSystemIterations", // Supply the expected value from the fixture's contract.
            result.StopDecision.Criterion); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void GlobalEvaluationBudgetStopsInsideColonyWithoutOvershoot() // Verify the scenario for global evaluation budget stops inside colony without overshoot.
    { // Set up the input and exercise the contract under test.
        AntSystemOptimizer<int, int, int, ThreeCandidateEnumerator> optimizer = // Keep the optimizer local to the operation that uses it below.
            CreateOptimizer(); // Use the result of CreateOptimizer as the optimizer for subsequent work.

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new TargetProblem(), // Construct the value consumed as input 1 to Optimize.
                new AntSystemParameters // Construct the value consumed as input 2 to Optimize.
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
    public void SameSeedProducesSameResult() // Exercise reproducibility when both runs use the same seed.
    { // Set up the input and exercise the contract under test.
        AntSystemOptimizer<int, int, int, ThreeCandidateEnumerator> first = // Keep the first local to the operation that uses it below.
            CreateOptimizer(); // Use the result of CreateOptimizer as the first for subsequent work.

        AntSystemOptimizer<int, int, int, ThreeCandidateEnumerator> second = // Keep the second local to the operation that uses it below.
            CreateOptimizer(); // Use the result of CreateOptimizer as the second for subsequent work.

        AntSystemParameters parameters = // Keep the parameters local to the operation that uses it below.
            new() // Construct the value that holds the method-specific settings.
            { // Supply the configuration values before the constructed object is used.
                AntCount = 8, // Set the constructed object's ant count before using it.
                MaximumIterations = 5, // Bound the number of search updates this fixture can run.
                Alpha = 1.0, // Set the constructed object's alpha before using it.
                Beta = 2.0 // Set the constructed object's beta before using it.
            }; // Keep the completed fixture settings together as one input.

        OptimizationResult<int> a = // Keep the a local to the operation that uses it below.
            first.Optimize( // Use the result of Optimize as the a for subsequent work.
                new TargetProblem(), // Construct the value consumed as input 1 to Optimize.
                parameters, // Apply the method-specific configuration selected by the caller.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 123456UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        OptimizationResult<int> b = // Keep the b local to the operation that uses it below.
            second.Optimize( // Use the result of Optimize as the b for subsequent work.
                new TargetProblem(), // Construct the value consumed as input 1 to Optimize.
                parameters, // Apply the method-specific configuration selected by the caller.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 123456UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(a.BestSolution, b.BestSolution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(a.BestFitness, b.BestFitness); // Compare the observed result with the fixture's expectation.
        Assert.Equal(a.Statistics.Evaluations, b.Statistics.Evaluations); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PositiveInverseDepositRejectsUnsupportedObjectiveScales() // Verify the scenario for positive inverse deposit rejects unsupported objective scales.
    { // Set up the input and exercise the contract under test.
        var policy = // Keep the policy local to the operation that uses it below.
            new PositiveInverseObjectiveAntSystemDepositPolicy<int>(); // Construct the value used for policy before invoking its consumers.

        Assert.Throws<InvalidOperationException>( // Check how the operation rejects this invalid input or state.
            () => policy.GetDeposit( // Defer the invalid call until the assertion can observe its exception.
                1, // Use this fixed numeric input at argument 1 of GetDeposit.
                1.0, // Use this fixed numeric input at argument 2 of GetDeposit.
                0, // Use this fixed numeric input at argument 3 of GetDeposit.
                1, // Use this fixed numeric input at argument 4 of GetDeposit.
                new MaximizeProblem())); // Construct the value consumed as input 5 to GetDeposit.

        Assert.Throws<InvalidOperationException>( // Check how the operation rejects this invalid input or state.
            () => policy.GetDeposit( // Defer the invalid call until the assertion can observe its exception.
                1, // Use this fixed numeric input at argument 1 of GetDeposit.
                0.0, // Use this fixed numeric input at argument 2 of GetDeposit.
                0, // Use this fixed numeric input at argument 3 of GetDeposit.
                1, // Use this fixed numeric input at argument 4 of GetDeposit.
                new TargetProblem())); // Construct the value consumed as input 5 to GetDeposit.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void IncompleteConstructionWithoutCandidatesIsRejected() // Verify the scenario for incomplete construction without candidates is rejected.
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new AntSystemOptimizer<int, int, int, EmptyCandidateEnumerator>( // Construct the value used for optimizer before invoking its consumers.
                new EmptyModel(), // Construct the value consumed as input 1 to AntSystemOptimizer<int, int, int, EmptyCandidateEnumerator>.
                new ConstantAntSystemDepositPolicy<int>()); // Construct the value consumed as input 2 to AntSystemOptimizer<int, int, int, EmptyCandidateEnumerator>.

        Assert.Throws<InvalidOperationException>( // Check how the operation rejects this invalid input or state.
            () => optimizer.Optimize( // Defer the invalid call until the assertion can observe its exception.
                new TargetProblem(), // Construct the value consumed as input 1 to Optimize.
                new AntSystemParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    AntCount = 1, // Set the constructed object's ant count before using it.
                    MaximumIterations = 1 // Bound the number of search updates this fixture can run.
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 1UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: TestContext.Current.CancellationToken)); // Pass the caller's cancellation signal to Optimize.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void NonPositiveHeuristicIsRejectedWhenBetaIsPositive() // Verify the scenario for non positive heuristic is rejected when beta is positive.
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new AntSystemOptimizer<int, int, int, ThreeCandidateEnumerator>( // Construct the value used for optimizer before invoking its consumers.
                new ZeroHeuristicModel(), // Construct the value consumed as input 1 to AntSystemOptimizer<int, int, int, ThreeCandidateEnumerator>.
                new ConstantAntSystemDepositPolicy<int>()); // Construct the value consumed as input 2 to AntSystemOptimizer<int, int, int, ThreeCandidateEnumerator>.

        Assert.Throws<InvalidOperationException>( // Check how the operation rejects this invalid input or state.
            () => optimizer.Optimize( // Defer the invalid call until the assertion can observe its exception.
                new TargetProblem(), // Construct the value consumed as input 1 to Optimize.
                new AntSystemParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    AntCount = 1, // Set the constructed object's ant count before using it.
                    MaximumIterations = 1, // Bound the number of search updates this fixture can run.
                    Beta = 1.0 // Set the constructed object's beta before using it.
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 2UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: TestContext.Current.CancellationToken)); // Pass the caller's cancellation signal to Optimize.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void StableIdSupportsTypedFactoryRegistration() // Verify the scenario for stable id supports typed factory registration.
    { // Set up the input and exercise the contract under test.
        AntSystemOptimizer<int, int, int, ThreeCandidateEnumerator> configured = // Keep the configured local to the operation that uses it below.
            CreateOptimizer(); // Use the result of CreateOptimizer as the configured for subsequent work.

        MetaheuristicFactory.Register( // Perform the register operation before continuing with this path.
            MetaheuristicAlgorithmIds.AntSystem, // Use MetaheuristicAlgorithmIds's ant system as an input to Register.
            () => configured, // Provide the callback that supplies this argument's behavior when invoked.
            replace: true); // Set the replace input explicitly for Register.

        AntSystemOptimizer<int, int, int, ThreeCandidateEnumerator> created = // Keep the created local to the operation that uses it below.
            MetaheuristicFactory.Create< // Resolve the registered optimizer through the production catalog to verify its wiring.
                AntSystemOptimizer<int, int, int, ThreeCandidateEnumerator>>( // Bind Create's generic slot 1 to AntSystemOptimizer<int, int, int, ThreeCandidateEnumerator>.
                MetaheuristicAlgorithmIds.AntSystem); // Use MetaheuristicAlgorithmIds's ant system as an input to Create.

        Assert.Same(configured, created); // Verify that the operation preserves reference identity.
    } // End the scenario after all assertions have been evaluated.

    private static AntSystemOptimizer<int, int, int, ThreeCandidateEnumerator> // Construct the optimizer consumed by the caller.
        CreateOptimizer() => // Expose the result of create optimizer through the AntSystemOptimizer<int, int, int, ThreeCandidateEnumerator> contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            new SumToTargetConstructionModel(), // Construct the value consumed as input 1 to the enclosing constructor.
            new ConstantAntSystemDepositPolicy<int>(1.0)); // Construct the value consumed as input 2 to the enclosing constructor.

    private sealed class TargetProblem : IOptimizationProblem<int> // Provide the IOptimizationProblem<int> contract through TargetProblem.
    { // Keep scenario setup and checks for TargetProblem together.
        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.

        public double Evaluate(int solution) => // Score the fixture's integer representation through its objective contract.
            Math.Abs(10 - solution) + 1.0; // Use the magnitude so the sign does not affect this quantity.
    } // End the fixture scope for TargetProblem.

    private sealed class MaximizeProblem : IOptimizationProblem<int> // Provide the IOptimizationProblem<int> contract through MaximizeProblem.
    { // Keep scenario setup and checks for MaximizeProblem together.
        public OptimizationSense Sense => OptimizationSense.Maximize; // Define the fixture objective so larger values are preferred.

        public double Evaluate(int solution) => solution; // Compute the objective or decision for the state supplied by the caller.
    } // End the fixture scope for MaximizeProblem.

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

    private readonly struct EmptyCandidateEnumerator : // Keep the fixture inputs and operations supplied by EmptyCandidateEnumerator together.
        IAntColonyCandidateEnumerator<int> // Provide the IAntColonyCandidateEnumerator<int> contract through this implementation.
    { // Keep scenario setup and checks for EmptyCandidateEnumerator together.
        public bool MoveNext(out int component) // Expose the result of move next through the bool contract.
        { // Prepare the local state needed to produce the result of MoveNext.
            component = default; // Set the component for later work on this path.
            return false; // Report the negative outcome for this path.
        } // End MoveNext after resolving its result or failure path.
    } // End the fixture scope for EmptyCandidateEnumerator.

    private sealed class SumToTargetConstructionModel : // Keep the fixture inputs and operations supplied by SumToTargetConstructionModel together.
        IAntColonyConstructionModel<int, int, int, ThreeCandidateEnumerator> // Provide the IAntColonyConstructionModel<int, int, int, ThreeCandidateEnumerator> contract through this implementation.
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

    private sealed class ZeroHeuristicModel : // Keep the fixture inputs and operations supplied by ZeroHeuristicModel together.
        IAntColonyConstructionModel<int, int, int, ThreeCandidateEnumerator> // Provide the IAntColonyConstructionModel<int, int, int, ThreeCandidateEnumerator> contract through this implementation.
    { // Keep scenario setup and checks for ZeroHeuristicModel together.
        public int CreateInitialSolution( // Construct the initial solution consumed by the caller.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => 0; // Use the supplied random stream so this operation participates in the caller's stochastic sequence.

        public bool IsComplete( // Expose the predicate used to decide whether the current operation has finished.
            in int solution, // Read the integer fixture state without replacing it.
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            solution > 0; // Produce the result of IsComplete from this expression.

        public ThreeCandidateEnumerator GetCandidateEnumerator( // Expose the result of get candidate enumerator through the ThreeCandidateEnumerator contract.
            in int solution, // Read the integer fixture state without replacing it.
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            new(); // Start with a freshly constructed value using its default configuration.

        public int GetPheromoneKey( // Expose the result of get pheromone key through the int contract.
            in int solution, // Read the integer fixture state without replacing it.
            in int component, // Receive the component through the int contract.
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            component; // Produce the result of GetPheromoneKey from this expression.

        public double EvaluateHeuristic( // Expose the result of evaluate heuristic through the double contract.
            in int solution, // Read the integer fixture state without replacing it.
            in int component, // Receive the component through the int contract.
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            0.0; // Produce the result of EvaluateHeuristic from this expression.

        public void ApplyComponent( // Perform apply component using the supplied inputs.
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            in int component, // Receive the component through the int contract.
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            solution = component; // Update the solution representation for the current search step.
    } // End the fixture scope for ZeroHeuristicModel.

    private sealed class EmptyModel : // Keep the fixture inputs and operations supplied by EmptyModel together.
        IAntColonyConstructionModel<int, int, int, EmptyCandidateEnumerator> // Provide the IAntColonyConstructionModel<int, int, int, EmptyCandidateEnumerator> contract through this implementation.
    { // Keep scenario setup and checks for EmptyModel together.
        public int CreateInitialSolution( // Construct the initial solution consumed by the caller.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => 0; // Use the supplied random stream so this operation participates in the caller's stochastic sequence.

        public bool IsComplete( // Expose the predicate used to decide whether the current operation has finished.
            in int solution, // Read the integer fixture state without replacing it.
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            false; // Produce the result of IsComplete from this expression.

        public EmptyCandidateEnumerator GetCandidateEnumerator( // Expose the result of get candidate enumerator through the EmptyCandidateEnumerator contract.
            in int solution, // Read the integer fixture state without replacing it.
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            new(); // Start with a freshly constructed value using its default configuration.

        public int GetPheromoneKey( // Expose the result of get pheromone key through the int contract.
            in int solution, // Read the integer fixture state without replacing it.
            in int component, // Receive the component through the int contract.
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            component; // Produce the result of GetPheromoneKey from this expression.

        public double EvaluateHeuristic( // Expose the result of evaluate heuristic through the double contract.
            in int solution, // Read the integer fixture state without replacing it.
            in int component, // Receive the component through the int contract.
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            1.0; // Produce the result of EvaluateHeuristic from this expression.

        public void ApplyComponent( // Perform apply component using the supplied inputs.
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            in int component, // Receive the component through the int contract.
            IOptimizationProblem<int> problem) // Receive the objective and direction contract for the integer fixture.
        { // Apply the proposed operation to the supplied candidate or state.
        } // End the update before the surrounding search consumes the resulting state.
    } // End the fixture scope for EmptyModel.

    private sealed class NeverStoppingCriterion : IStoppingCriterion // Provide a fixture policy that leaves termination to the other configured limits.
    { // Keep scenario setup and checks for NeverStoppingCriterion together.
        public string Name => "Never"; // Identify the fixture policy that never asks the run to stop.

        public StoppingDecision Evaluate( // Implement the checkpoint decision exposed by this fixture's stopping policy.
            in OptimizationState state, // Read the current run snapshot without modifying it.
            OptimizationSense sense) => // Interpret objective comparisons using the caller's direction.
            StoppingDecision.Continue(Name); // Leave the run's termination decision to the other applicable limits.
    } // End the fixture scope for NeverStoppingCriterion.
} // End the fixture scope for AntSystemTests.
