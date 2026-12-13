using MetaheuristicsPlatform.Algorithms.Firefly; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using Xunit; // Use xUnit's test discovery and assertion APIs.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class FireflyAlgorithmTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for FireflyAlgorithmTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void DescriptorUsesCanonicalStableIdAndPrimaryDoi() // Verify the scenario for descriptor uses canonical stable id and primary doi.
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new FireflyOptimizer(); // Construct the value used for optimizer before invoking its consumers.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "firefly-algorithm-yang-2009", // Supply the expected value from the fixture's contract.
            optimizer.Descriptor.Id); // Read the stable identifier advertised by the implementation.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference => // Match scientific reference evidence using the predicate that follows.
                reference.Doi == // Compare the recorded DOI against the publication identifier expected by this test.
                "10.1007/978-3-642-04944-6_14"); // Compare the preceding value against this reference.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void TwoFirefliesWithPureAttractionPerformExactlyOneMove() // Verify the scenario for two fireflies with pure attraction perform exactly one move.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            new FireflyOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateLinearProblem( // Use the value computed by CreateLinearProblem as an input to Optimize.
                    OptimizationSense.Minimize), // Use OptimizationSense's minimize as an input to CreateLinearProblem.
                new FireflyParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    PopulationSize = 2, // Fix the initial population size for this scenario.
                    MaximumIterations = 1, // Bound the number of search updates this fixture can run.
                    BaseAttractiveness = 1.0, // Set the constructed object's base attractiveness before using it.
                    LightAbsorptionCoefficient = 0.0, // Set the constructed object's light absorption coefficient before using it.
                    RandomizationAmplitude = 0.0 // Set the constructed object's randomization amplitude before using it.
                }, // Keep the completed fixture settings together as one input.
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 17UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(3, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
        Assert.Equal(1, result.Statistics.Iterations); // Check how many iterations the run actually completed.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "MaximumFireflyIterations", // Supply the expected value from the fixture's contract.
            result.StopDecision.Criterion); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void EvaluationBudgetStopsInsidePairwiseSweepWithoutCountingIteration() // Verify the scenario for evaluation budget stops inside pairwise sweep without counting iteration.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            new FireflyOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateLinearProblem( // Use the value computed by CreateLinearProblem as an input to Optimize.
                    OptimizationSense.Minimize), // Use OptimizationSense's minimize as an input to CreateLinearProblem.
                new FireflyParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    PopulationSize = 2, // Fix the initial population size for this scenario.
                    MaximumIterations = 10, // Bound the number of search updates this fixture can run.
                    BaseAttractiveness = 1.0, // Set the constructed object's base attractiveness before using it.
                    LightAbsorptionCoefficient = 0.0, // Set the constructed object's light absorption coefficient before using it.
                    RandomizationAmplitude = 0.0 // Set the constructed object's randomization amplitude before using it.
                }, // Keep the completed fixture settings together as one input.
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new MaxEvaluationsStoppingCriterion(3), // Construct the value consumed as input 4 to Optimize.
                new OptimizationOptions { Seed = 23UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(3, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
        Assert.Equal(0, result.Statistics.Iterations); // Check how many iterations the run actually completed.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "MaxEvaluations", // Supply the expected value from the fixture's contract.
            result.StopDecision.Criterion); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ConstantBrightnessCompletesIterationWithoutAttractionEvaluations() // Verify the scenario for constant brightness completes iteration without attraction evaluations.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            new FireflyOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateConstantProblem(3), // Use the value computed by CreateConstantProblem as an input to Optimize.
                new FireflyParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    PopulationSize = 4, // Fix the initial population size for this scenario.
                    MaximumIterations = 1 // Bound the number of search updates this fixture can run.
                }, // Keep the completed fixture settings together as one input.
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 7UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(4, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
        Assert.Equal(1, result.Statistics.Iterations); // Check how many iterations the run actually completed.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void MaximizationUsesObjectiveSenseSymmetrically() // Verify the scenario for maximization uses objective sense symmetrically.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            new FireflyOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateLinearProblem( // Use the value computed by CreateLinearProblem as an input to Optimize.
                    OptimizationSense.Maximize), // Use OptimizationSense's maximize as an input to CreateLinearProblem.
                new FireflyParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    PopulationSize = 2, // Fix the initial population size for this scenario.
                    MaximumIterations = 1, // Bound the number of search updates this fixture can run.
                    BaseAttractiveness = 1.0, // Set the constructed object's base attractiveness before using it.
                    LightAbsorptionCoefficient = 0.0, // Set the constructed object's light absorption coefficient before using it.
                    RandomizationAmplitude = 0.0 // Set the constructed object's randomization amplitude before using it.
                }, // Keep the completed fixture settings together as one input.
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 31UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(3, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
        Assert.Equal(1, result.Statistics.Iterations); // Check how many iterations the run actually completed.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SameSeedProducesSameResult() // Exercise reproducibility when both runs use the same seed.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> first = // Capture the first run's objective, solution, and accounting for comparison.
            RunDeterministic(); // Repeat the deterministic scenario independently.

        OptimizationResult<double[]> second = // Capture the second run separately so it can be compared with the first.
            RunDeterministic(); // Repeat the deterministic scenario independently.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            first.BestFitness, // Supply the expected value from the fixture's contract.
            second.BestFitness); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            first.BestSolution, // Supply the expected value from the fixture's contract.
            second.BestSolution); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            first.Statistics.Evaluations, // Supply the expected value from the fixture's contract.
            second.Statistics.Evaluations); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void InvalidParametersAreRejected() // Verify the scenario for invalid parameters are rejected.
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => // Defer the invalid call until the assertion can observe its exception.
                new FireflyParameters // Check the preconditions enforced by Validate before continuing.
                { // Supply the configuration values before the constructed object is used.
                    PopulationSize = 1 // Fix the initial population size for this scenario.
                }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => // Defer the invalid call until the assertion can observe its exception.
                new FireflyParameters // Check the preconditions enforced by Validate before continuing.
                { // Supply the configuration values before the constructed object is used.
                    LightAbsorptionCoefficient = -1.0 // Set the constructed object's light absorption coefficient before using it.
                }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void FactoryCreatesFireflyAlgorithm() // Verify the scenario for factory creates firefly algorithm.
    { // Set up the input and exercise the contract under test.
        FireflyOptimizer optimizer = // Keep the optimizer local to the operation that uses it below.
            MetaheuristicFactory.Create<FireflyOptimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.Firefly); // Use MetaheuristicAlgorithmIds's firefly as an input to Create.

        Assert.NotNull( // Require construction or lookup to return an instance for the scenario.
            optimizer); // Supply optimizer as input 1 to NotNull.
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationResult<double[]> RunDeterministic() => // Run the fixed-input scenario used to verify reproducibility.
        new FireflyOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
            CreateSphere(5), // Use the sphere objective over five decision coordinates.
            new FireflyParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                PopulationSize = 8, // Fix the initial population size for this scenario.
                MaximumIterations = 5, // Bound the number of search updates this fixture can run.
                BaseAttractiveness = 1.0, // Set the constructed object's base attractiveness before using it.
                LightAbsorptionCoefficient = 0.5, // Set the constructed object's light absorption coefficient before using it.
                RandomizationAmplitude = 0.2 // Set the constructed object's randomization amplitude before using it.
            }, // Keep the completed fixture settings together as one input.
            new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
            new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
            new OptimizationOptions { Seed = 12345UL }, // Control the input random stream so repeated runs can be compared.
            cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

    private static ContinuousOptimizationProblem // Construct the linear problem consumed by the caller.
        CreateLinearProblem(OptimizationSense sense) => // Expose the result of create linear problem through the ContinuousOptimizationProblem contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            BoundedContinuousSearchSpace.Uniform( // Use the same lower and upper bounds for every decision coordinate.
                1, // Size this bounded fixture to the required number of coordinates.
                -10.0, // Apply the same lower endpoint to every decision coordinate.
                10.0), // Apply the same upper endpoint to every decision coordinate.
            sense, // Initialize the constructed value using the objective direction.
            static x => x[0]); // Provide the callback that supplies this argument's behavior when invoked.

    private static ContinuousOptimizationProblem // Construct the constant problem consumed by the caller.
        CreateConstantProblem(int dimension) => // Expose the result of create constant problem through the ContinuousOptimizationProblem contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            BoundedContinuousSearchSpace.Uniform( // Use the same lower and upper bounds for every decision coordinate.
                dimension, // Pass the number of decision coordinates to Uniform.
                -10.0, // Apply the same lower endpoint to every decision coordinate.
                10.0), // Apply the same upper endpoint to every decision coordinate.
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            static _ => 1.0); // Provide the callback that supplies this argument's behavior when invoked.

    private static ContinuousOptimizationProblem // Construct the sphere consumed by the caller.
        CreateSphere(int dimension) => // Expose the result of create sphere through the ContinuousOptimizationProblem contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            BoundedContinuousSearchSpace.Uniform( // Use the same lower and upper bounds for every decision coordinate.
                dimension, // Pass the number of decision coordinates to Uniform.
                -5.0, // Apply the same lower endpoint to every decision coordinate.
                5.0), // Apply the same upper endpoint to every decision coordinate.
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            Sphere); // Use the sum-of-squares objective with its known minimum at the origin.

    private static double Sphere( // Define the sum-of-squares objective used to exercise this optimizer.
        ReadOnlySpan<double> x) // Read the candidate coordinates without copying them for the sphere objective.
    { // Prepare the local state needed to produce the result of Sphere.
        double sum = 0.0; // Start the coordinate sum from its additive identity.

        for (int i = 0; i < x.Length; i++) // Visit each element of x in index order.
        { // Process the current item selected by the i index.
            sum += // Accumulate this contribution in the running sum.
                x[i] * // Use this value as a factor in the product.
                x[i]; // Use this value as a factor in the product.
        } // Finish the current indexed update before advancing i.

        return sum; // Return the contributions accumulated over the input coordinates.
    } // End Sphere after resolving its result or failure path.

    private sealed class NeverStoppingCriterion : // Provide a fixture policy that leaves termination to the other configured limits.
        IStoppingCriterion // Provide the IStoppingCriterion contract through this implementation.
    { // Keep scenario setup and checks for NeverStoppingCriterion together.
        public string Name => // Expose the name through this member.
            "Never"; // Resolve the value returned as the name.

        public StoppingDecision Evaluate( // Implement the checkpoint decision exposed by this fixture's stopping policy.
            in OptimizationState state, // Read the current run snapshot without modifying it.
            OptimizationSense sense) => // Interpret objective comparisons using the caller's direction.
            StoppingDecision.Continue( // Allow this search to proceed until another applicable limit stops it.
                Name); // Supply Name as input 1 to Continue.
    } // End the fixture scope for NeverStoppingCriterion.
} // End the fixture scope for FireflyAlgorithmTests.
