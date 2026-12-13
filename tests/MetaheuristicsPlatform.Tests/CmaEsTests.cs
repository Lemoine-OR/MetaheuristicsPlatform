using MetaheuristicsPlatform.Algorithms.CMAES; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using Xunit; // Use xUnit's test discovery and assertion APIs.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class CmaEsTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for CmaEsTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void DescriptorUsesCanonicalStableIdAndReference() // Verify the scenario for descriptor uses canonical stable id and reference.
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new CmaEsOptimizer(); // Construct the value used for optimizer before invoking its consumers.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "cma-es-hansen-ostermeier-2001", // Supply the expected value from the fixture's contract.
            optimizer.Descriptor.Id); // Read the stable identifier advertised by the implementation.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference => // Match scientific reference evidence using the predicate that follows.
                reference.Doi == // Compare the recorded DOI against the publication identifier expected by this test.
                "10.1162/106365601750190398"); // Compare the preceding value against this reference.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DefaultParametersAreValid() // Verify the scenario for default parameters are valid.
    { // Set up the input and exercise the contract under test.
        new CmaEsParameters().Validate(); // Check the preconditions enforced by Validate before continuing.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void InvalidParametersAreRejected() // Verify the scenario for invalid parameters are rejected.
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new CmaEsParameters // Defer the invalid call until the assertion can observe its exception.
            { // Supply the configuration values before the constructed object is used.
                PopulationSize = -1 // Fix the initial population size for this scenario.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new CmaEsParameters // Defer the invalid call until the assertion can observe its exception.
            { // Supply the configuration values before the constructed object is used.
                MaximumGenerations = 0 // Bound the number of generations used by this verification workload.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new CmaEsParameters // Defer the invalid call until the assertion can observe its exception.
            { // Supply the configuration values before the constructed object is used.
                InitialStepSize = 0.0 // Set the constructed object's initial step size before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new CmaEsParameters // Defer the invalid call until the assertion can observe its exception.
            { // Supply the configuration values before the constructed object is used.
                MinimumCovarianceEigenvalue = 0.0 // Set the constructed object's minimum covariance eigenvalue before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void CompleteGenerationsUseExactlyLambdaEvaluations() // Verify the scenario for complete generations use exactly lambda evaluations.
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new CmaEsOptimizer(); // Construct the value used for optimizer before invoking its consumers.

        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                CreateSphere(4), // Use the sphere objective over four decision coordinates.
                new CmaEsParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    PopulationSize = 8, // Fix the initial population size for this scenario.
                    ParentCount = 4, // Set the constructed object's parent count before using it.
                    MaximumGenerations = 3, // Bound the number of generations used by this verification workload.
                    InitialStepSize = 1.0 // Set the constructed object's initial step size before using it.
                }, // Keep the completed fixture settings together as one input.
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 42UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(24, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
        Assert.Equal(3, result.Statistics.Iterations); // Check how many iterations the run actually completed.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "MaximumCmaEsGenerations", // Supply the expected value from the fixture's contract.
            result.StopDecision.Criterion); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void EvaluationBudgetStopsInsideGenerationWithoutOvershoot() // Verify the scenario for evaluation budget stops inside generation without overshoot.
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new CmaEsOptimizer(); // Construct the value used for optimizer before invoking its consumers.

        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                CreateSphere(3), // Use the value computed by CreateSphere as an input to Optimize.
                new CmaEsParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    PopulationSize = 10, // Fix the initial population size for this scenario.
                    ParentCount = 5, // Set the constructed object's parent count before using it.
                    MaximumGenerations = 100, // Bound the number of generations used by this verification workload.
                    InitialStepSize = 1.0 // Set the constructed object's initial step size before using it.
                }, // Keep the completed fixture settings together as one input.
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new MaxEvaluationsStoppingCriterion(5), // Construct the value consumed as input 4 to Optimize.
                new OptimizationOptions { Seed = 7UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(5, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
        Assert.Equal(0, result.Statistics.Iterations); // Check how many iterations the run actually completed.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "MaxEvaluations", // Supply the expected value from the fixture's contract.
            result.StopDecision.Criterion); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SameSeedProducesSameResult() // Exercise reproducibility when both runs use the same seed.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> first = // Capture the first run's objective, solution, and accounting for comparison.
            RunDeterministic(); // Repeat the deterministic scenario independently.

        OptimizationResult<double[]> second = // Capture the second run separately so it can be compared with the first.
            RunDeterministic(); // Repeat the deterministic scenario independently.

        Assert.Equal(first.BestFitness, second.BestFitness); // Check that both runs reach the same best objective value.
        Assert.Equal(first.BestSolution, second.BestSolution); // Check that both runs retain the same best solution.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            first.Statistics.Evaluations, // Supply the expected value from the fixture's contract.
            second.Statistics.Evaluations); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void CanonicalIdIsRegisteredByFactory() // Verify the scenario for canonical id is registered by factory.
    { // Set up the input and exercise the contract under test.
        CmaEsOptimizer created = // Keep the created local to the operation that uses it below.
            MetaheuristicFactory.Create<CmaEsOptimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.CmaEs); // Use MetaheuristicAlgorithmIds's cma es as an input to Create.

        Assert.NotNull(created); // Require a result to be available for the test.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void InitialMeanMustBelongToBoundedSearchSpace() // Verify the scenario for initial mean must belong to bounded search space.
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new CmaEsOptimizer(); // Construct the value used for optimizer before invoking its consumers.

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => optimizer.Optimize( // Defer the invalid call until the assertion can observe its exception.
                CreateSphere(2), // Use the value computed by CreateSphere as an input to Optimize.
                new CmaEsParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    PopulationSize = 4, // Fix the initial population size for this scenario.
                    ParentCount = 2, // Set the constructed object's parent count before using it.
                    MaximumGenerations = 1, // Bound the number of generations used by this verification workload.
                    InitialMean = [100.0, 100.0], // Set the constructed object's initial mean before using it.
                    InitialStepSize = 1.0 // Set the constructed object's initial step size before using it.
                }, // Keep the completed fixture settings together as one input.
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 1UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken)); // Apply Throws at this point before continuing.
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationResult<double[]> RunDeterministic() => // Run the fixed-input scenario used to verify reproducibility.
        new CmaEsOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
            CreateSphere(5), // Use the sphere objective over five decision coordinates.
            new CmaEsParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                PopulationSize = 10, // Fix the initial population size for this scenario.
                ParentCount = 5, // Set the constructed object's parent count before using it.
                MaximumGenerations = 7, // Bound the number of generations used by this verification workload.
                InitialStepSize = 1.5 // Set the constructed object's initial step size before using it.
            }, // Keep the completed fixture settings together as one input.
            new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
            new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
            new OptimizationOptions { Seed = 123456UL }, // Control the input random stream so repeated runs can be compared.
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

    private sealed class NeverStoppingCriterion : // Provide a fixture policy that leaves termination to the other configured limits.
        IStoppingCriterion // Provide the IStoppingCriterion contract through this implementation.
    { // Keep scenario setup and checks for NeverStoppingCriterion together.
        public string Name => "Never"; // Identify the fixture policy that never asks the run to stop.

        public StoppingDecision Evaluate( // Implement the checkpoint decision exposed by this fixture's stopping policy.
            in OptimizationState state, // Read the current run snapshot without modifying it.
            OptimizationSense sense) => // Interpret objective comparisons using the caller's direction.
            StoppingDecision.Continue(Name); // Leave the run's termination decision to the other applicable limits.
    } // End the fixture scope for NeverStoppingCriterion.
} // End the fixture scope for CmaEsTests.
