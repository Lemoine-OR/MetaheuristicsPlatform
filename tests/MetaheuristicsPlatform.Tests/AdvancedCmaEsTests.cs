using MetaheuristicsPlatform.Algorithms.CMAES; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using Xunit; // Use xUnit's test discovery and assertion APIs.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class AdvancedCmaEsTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for AdvancedCmaEsTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void ActiveDescriptorUsesWeightedNegativeReference() // Verify the scenario for active descriptor uses weighted negative reference.
    { // Set up the input and exercise the contract under test.
        var optimizer = new ActiveCmaEsOptimizer(); // Keep the optimizer local to the operation that uses it below.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "active-cma-es-hansen-ros-2010", // Supply the expected value from the fixture's contract.
            optimizer.Descriptor.Id); // Read the stable identifier advertised by the implementation.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference => // Match scientific reference evidence using the predicate that follows.
                reference.Doi == // Compare the recorded DOI against the publication identifier expected by this test.
                "10.1145/1830761.1830788"); // Compare the preceding value against this reference.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SeparableDescriptorUsesRosHansenReference() // Verify the scenario for separable descriptor uses ros hansen reference.
    { // Set up the input and exercise the contract under test.
        var optimizer = new SeparableCmaEsOptimizer(); // Keep the optimizer local to the operation that uses it below.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "separable-cma-es-ros-hansen-2008", // Supply the expected value from the fixture's contract.
            optimizer.Descriptor.Id); // Read the stable identifier advertised by the implementation.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference => // Match scientific reference evidence using the predicate that follows.
                reference.Doi == // Compare the recorded DOI against the publication identifier expected by this test.
                "10.1007/978-3-540-87700-4_30"); // Compare the preceding value against this reference.
    } // End the scenario after all assertions have been evaluated.

    [Theory] // Run the scenario for each supplied input case.
    [InlineData(true)] // Supply one fixed input case to the parameterized test.
    [InlineData(false)] // Supply one fixed input case to the parameterized test.
    public void EvaluationBudgetStopsInsideGenerationWithoutOvershoot( // Verify the scenario for evaluation budget stops inside generation without overshoot.
        bool active) // Receive the active through the bool contract.
    { // Set up the input and exercise the contract under test.
        var parameters = // Collect the settings used to define this fixture's search behavior.
            new CmaEsParameters // Construct the value used for the method-specific settings before invoking its consumers.
            { // Supply the configuration values before the constructed object is used.
                PopulationSize = 10, // Fix the initial population size for this scenario.
                ParentCount = 5, // Set the constructed object's parent count before using it.
                MaximumGenerations = 50, // Bound the number of generations used by this verification workload.
                InitialStepSize = 1.0 // Set the constructed object's initial step size before using it.
            }; // Keep the completed fixture settings together as one input.

        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            active // Resolve result using the condition that selects the appropriate value.
                ? new ActiveCmaEsOptimizer().Optimize( // Use this value when the preceding condition holds.
                    CreateSphere(4), // Use the sphere objective over four decision coordinates.
                    parameters, // Apply the method-specific configuration selected by the caller.
                    new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                    new MaxEvaluationsStoppingCriterion(7), // Construct the value consumed as input 4 to Optimize.
                    new OptimizationOptions { Seed = 17UL }, // Control the input random stream so repeated runs can be compared.
                    cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                        TestContext.Current.CancellationToken) // Finish passing the inputs required by this operation.
                : new SeparableCmaEsOptimizer().Optimize( // Use this alternative when the preceding condition fails.
                    CreateSphere(4), // Use the sphere objective over four decision coordinates.
                    parameters, // Apply the method-specific configuration selected by the caller.
                    new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                    new MaxEvaluationsStoppingCriterion(7), // Construct the value consumed as input 4 to Optimize.
                    new OptimizationOptions { Seed = 17UL }, // Control the input random stream so repeated runs can be compared.
                    cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                        TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(7, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
        Assert.Equal(0, result.Statistics.Iterations); // Check how many iterations the run actually completed.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "MaxEvaluations", // Supply the expected value from the fixture's contract.
            result.StopDecision.Criterion); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ActiveDefaultOddPopulationCompletesOneGeneration() // Verify the scenario for active default odd population completes one generation.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            new ActiveCmaEsOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateSphere(3), // Use the value computed by CreateSphere as an input to Optimize.
                new CmaEsParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    MaximumGenerations = 1, // Bound the number of generations used by this verification workload.
                    InitialStepSize = 1.0 // Set the constructed object's initial step size before using it.
                }, // Keep the completed fixture settings together as one input.
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 77UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        // lambda = 4 + floor(3 ln(3)) = 7.
        Assert.Equal(7, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
        Assert.Equal(1, result.Statistics.Iterations); // Check how many iterations the run actually completed.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "MaximumActiveCmaEsGenerations", // Supply the expected value from the fixture's contract.
            result.StopDecision.Criterion); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ActiveSameSeedProducesSameResult() // Verify the scenario for active same seed produces same result.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> first = // Capture the first run's objective, solution, and accounting for comparison.
            RunActive(); // Use the result of RunActive as the first for subsequent work.

        OptimizationResult<double[]> second = // Capture the second run separately so it can be compared with the first.
            RunActive(); // Use the result of RunActive as the second for subsequent work.

        Assert.Equal(first.BestFitness, second.BestFitness); // Check that both runs reach the same best objective value.
        Assert.Equal(first.BestSolution, second.BestSolution); // Check that both runs retain the same best solution.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SeparableSameSeedProducesSameResult() // Verify the scenario for separable same seed produces same result.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> first = // Capture the first run's objective, solution, and accounting for comparison.
            RunSeparable(); // Use the result of RunSeparable as the first for subsequent work.

        OptimizationResult<double[]> second = // Capture the second run separately so it can be compared with the first.
            RunSeparable(); // Use the result of RunSeparable as the second for subsequent work.

        Assert.Equal(first.BestFitness, second.BestFitness); // Check that both runs reach the same best objective value.
        Assert.Equal(first.BestSolution, second.BestSolution); // Check that both runs retain the same best solution.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AdvancedIdsAreRegisteredByFactory() // Verify the scenario for advanced ids are registered by factory.
    { // Set up the input and exercise the contract under test.
        ActiveCmaEsOptimizer active = // Keep the active local to the operation that uses it below.
            MetaheuristicFactory.Create<ActiveCmaEsOptimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.ActiveCmaEs); // Use MetaheuristicAlgorithmIds's active cma es as an input to Create.

        SeparableCmaEsOptimizer separable = // Keep the separable local to the operation that uses it below.
            MetaheuristicFactory.Create<SeparableCmaEsOptimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.SeparableCmaEs); // Use MetaheuristicAlgorithmIds's separable cma es as an input to Create.

        Assert.NotNull(active); // Require a result to be available for the test.
        Assert.NotNull(separable); // Require a result to be available for the test.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ActiveRequiresAtLeastOneNonParentOffspring() // Verify the scenario for active requires at least one non parent offspring.
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new ActiveCmaEsOptimizer().Optimize( // Defer the invalid call until the assertion can observe its exception.
                CreateSphere(3), // Use the value computed by CreateSphere as an input to Optimize.
                new CmaEsParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    PopulationSize = 4, // Fix the initial population size for this scenario.
                    ParentCount = 4, // Set the constructed object's parent count before using it.
                    MaximumGenerations = 1, // Bound the number of generations used by this verification workload.
                    InitialStepSize = 1.0 // Set the constructed object's initial step size before using it.
                }, // Keep the completed fixture settings together as one input.
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 1UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken)); // Apply Throws at this point before continuing.
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationResult<double[]> RunActive() => // Expose the result of run active through the OptimizationResult<double[]> contract.
        new ActiveCmaEsOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
            CreateRotatedLikeQuadratic(5), // Use the value computed by CreateRotatedLikeQuadratic as an input to Optimize.
            new CmaEsParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                PopulationSize = 10, // Fix the initial population size for this scenario.
                ParentCount = 5, // Set the constructed object's parent count before using it.
                MaximumGenerations = 6, // Bound the number of generations used by this verification workload.
                InitialStepSize = 1.0 // Set the constructed object's initial step size before using it.
            }, // Keep the completed fixture settings together as one input.
            new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
            new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
            new OptimizationOptions { Seed = 1234UL }, // Control the input random stream so repeated runs can be compared.
            cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

    private static OptimizationResult<double[]> RunSeparable() => // Expose the result of run separable through the OptimizationResult<double[]> contract.
        new SeparableCmaEsOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
            CreateSphere(5), // Use the sphere objective over five decision coordinates.
            new CmaEsParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                PopulationSize = 10, // Fix the initial population size for this scenario.
                ParentCount = 5, // Set the constructed object's parent count before using it.
                MaximumGenerations = 6, // Bound the number of generations used by this verification workload.
                InitialStepSize = 1.0 // Set the constructed object's initial step size before using it.
            }, // Keep the completed fixture settings together as one input.
            new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
            new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
            new OptimizationOptions { Seed = 1234UL }, // Control the input random stream so repeated runs can be compared.
            cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

    private static ContinuousOptimizationProblem // Construct the sphere consumed by the caller.
        CreateSphere(int dimension) => // Expose the result of create sphere through the ContinuousOptimizationProblem contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            BoundedContinuousSearchSpace.Uniform( // Use the same lower and upper bounds for every decision coordinate.
                dimension, // Pass the number of decision coordinates to Uniform.
                -10.0, // Apply the same lower endpoint to every decision coordinate.
                10.0), // Apply the same upper endpoint to every decision coordinate.
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            Sphere); // Use the sum-of-squares objective with its known minimum at the origin.

    private static ContinuousOptimizationProblem // Construct the rotated like quadratic consumed by the caller.
        CreateRotatedLikeQuadratic(int dimension) => // Expose the result of create rotated like quadratic through the ContinuousOptimizationProblem contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            BoundedContinuousSearchSpace.Uniform( // Use the same lower and upper bounds for every decision coordinate.
                dimension, // Pass the number of decision coordinates to Uniform.
                -10.0, // Apply the same lower endpoint to every decision coordinate.
                10.0), // Apply the same upper endpoint to every decision coordinate.
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            RotatedLikeQuadratic); // Supply RotatedLikeQuadratic as input 3 to the enclosing constructor.

    private static double Sphere( // Define the sum-of-squares objective used to exercise this optimizer.
        ReadOnlySpan<double> x) // Read the candidate coordinates without copying them for the sphere objective.
    { // Prepare the local state needed to produce the result of Sphere.
        double sum = 0.0; // Start the coordinate sum from its additive identity.

        for (int i = 0; i < x.Length; i++) // Visit each element of x in index order.
        { // Process the current item selected by the i index.
            sum += x[i] * x[i]; // Accumulate this contribution in the running sum.
        } // Finish the current indexed update before advancing i.

        return sum; // Return the contributions accumulated over the input coordinates.
    } // End Sphere after resolving its result or failure path.

    private static double RotatedLikeQuadratic( // Expose the result of rotated like quadratic through the double contract.
        ReadOnlySpan<double> x) // Expose the result of rotated like quadratic through the double contract.
    { // Prepare the local state needed to produce the result of RotatedLikeQuadratic.
        double sum = 0.0; // Initialize the running sum before accumulating contributions.

        for (int i = 0; i < x.Length; i++) // Visit each element of x in index order.
        { // Process the current item selected by the i index.
            double coupled = // Keep the coupled local to the operation that uses it below.
                x[i] + // Include this value in the accumulated sum.
                (i == 0 // Include this value in the accumulated sum.
                    ? 0.0 // Use this value when the preceding condition holds.
                    : 0.35 * x[i - 1]); // Use this alternative when the preceding condition fails.

            sum += // Accumulate this contribution in the running sum.
                (1.0 + i) * // Use this value as a factor in the product.
                coupled * // Use the coupled as a factor in the product.
                coupled; // Use the coupled as a factor in the product.
        } // Finish the current indexed update before advancing i.

        return sum; // Return the running sum to the caller.
    } // End RotatedLikeQuadratic after resolving its result or failure path.

    private sealed class NeverStoppingCriterion : // Provide a fixture policy that leaves termination to the other configured limits.
        IStoppingCriterion // Provide the IStoppingCriterion contract through this implementation.
    { // Keep scenario setup and checks for NeverStoppingCriterion together.
        public string Name => "Never"; // Identify the fixture policy that never asks the run to stop.

        public StoppingDecision Evaluate( // Implement the checkpoint decision exposed by this fixture's stopping policy.
            in OptimizationState state, // Read the current run snapshot without modifying it.
            OptimizationSense sense) => // Interpret objective comparisons using the caller's direction.
            StoppingDecision.Continue(Name); // Leave the run's termination decision to the other applicable limits.
    } // End the fixture scope for NeverStoppingCriterion.
} // End the fixture scope for AdvancedCmaEsTests.
