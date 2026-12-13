using MetaheuristicsPlatform.Algorithms.CMAES; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using Xunit; // Use xUnit's test discovery and assertion APIs.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class RestartCmaEsTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for RestartCmaEsTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void IpopDescriptorUsesCanonicalRestartReference() // Verify the scenario for ipop descriptor uses canonical restart reference.
    { // Set up the input and exercise the contract under test.
        var optimizer = new IpopCmaEsOptimizer(); // Keep the optimizer local to the operation that uses it below.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "ipop-cma-es-auger-hansen-2005", // Supply the expected value from the fixture's contract.
            optimizer.Descriptor.Id); // Read the stable identifier advertised by the implementation.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference => // Match scientific reference evidence using the predicate that follows.
                reference.Doi == // Compare the recorded DOI against the publication identifier expected by this test.
                "10.1109/CEC.2005.1554902"); // Compare the preceding value against this reference.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void BipopDescriptorUsesCanonicalBiPopulationReference() // Verify the scenario for bipop descriptor uses canonical bi population reference.
    { // Set up the input and exercise the contract under test.
        var optimizer = new BipopCmaEsOptimizer(); // Keep the optimizer local to the operation that uses it below.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "bipop-cma-es-hansen-2009", // Supply the expected value from the fixture's contract.
            optimizer.Descriptor.Id); // Read the stable identifier advertised by the implementation.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference => // Match scientific reference evidence using the predicate that follows.
                reference.Doi == // Compare the recorded DOI against the publication identifier expected by this test.
                "10.1145/1570256.1570333"); // Compare the preceding value against this reference.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void IpopDoublesPopulationAcrossRestarts() // Verify the scenario for ipop doubles population across restarts.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            new IpopCmaEsOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateSphere(3), // Use the value computed by CreateSphere as an input to Optimize.
                new RestartCmaEsParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    InitialPopulationSize = 4, // Set the constructed object's initial population size before using it.
                    MaximumRestarts = 2, // Set the constructed object's maximum restarts before using it.
                    MaximumGenerationsPerRestart = 1, // Set the constructed object's maximum generations per restart before using it.
                    PopulationMultiplier = 2.0, // Set the constructed object's population multiplier before using it.
                    InitialStepSize = 1.0 // Set the constructed object's initial step size before using it.
                }, // Keep the completed fixture settings together as one input.
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 17UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        // 4 + 8 + 16 offspring evaluations.
        Assert.Equal(28, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
        Assert.Equal(3, result.Statistics.Iterations); // Check how many iterations the run actually completed.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "MaximumIpopCmaEsRestarts", // Supply the expected value from the fixture's contract.
            result.StopDecision.Criterion); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void BipopBalancesSmallAndLargeBudgets() // Verify the scenario for bipop balances small and large budgets.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            new BipopCmaEsOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateSphere(3), // Use the value computed by CreateSphere as an input to Optimize.
                new RestartCmaEsParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    InitialPopulationSize = 4, // Set the constructed object's initial population size before using it.
                    MaximumRestarts = 3, // Set the constructed object's maximum restarts before using it.
                    MaximumGenerationsPerRestart = 1, // Set the constructed object's maximum generations per restart before using it.
                    PopulationMultiplier = 2.0, // Set the constructed object's population multiplier before using it.
                    InitialStepSize = 1.0 // Set the constructed object's initial step size before using it.
                }, // Keep the completed fixture settings together as one input.
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 99UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        // initial/small budget: 4; first large: 8;
        // next small is in [4,4] because lambda_large=8;
        // budgets tie at 8, therefore the next run is large with lambda=16.
        Assert.Equal(32, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
        Assert.Equal(4, result.Statistics.Iterations); // Check how many iterations the run actually completed.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "MaximumBipopCmaEsRestarts", // Supply the expected value from the fixture's contract.
            result.StopDecision.Criterion); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Theory] // Run the scenario for each supplied input case.
    [InlineData(true)] // Supply one fixed input case to the parameterized test.
    [InlineData(false)] // Supply one fixed input case to the parameterized test.
    public void GlobalEvaluationBudgetNeverOvershootsAcrossRestarts( // Verify the scenario for global evaluation budget never overshoots across restarts.
        bool bipop) // Receive the bipop through the bool contract.
    { // Set up the input and exercise the contract under test.
        RestartCmaEsParameters parameters = // Keep the parameters local to the operation that uses it below.
            new() // Construct the value that holds the method-specific settings.
            { // Supply the configuration values before the constructed object is used.
                InitialPopulationSize = 4, // Set the constructed object's initial population size before using it.
                MaximumRestarts = 5, // Set the constructed object's maximum restarts before using it.
                MaximumGenerationsPerRestart = 2, // Set the constructed object's maximum generations per restart before using it.
                InitialStepSize = 1.0 // Set the constructed object's initial step size before using it.
            }; // Keep the completed fixture settings together as one input.

        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            bipop // Resolve result using the condition that selects the appropriate value.
                ? new BipopCmaEsOptimizer().Optimize( // Use this value when the preceding condition holds.
                    CreateSphere(3), // Use the value computed by CreateSphere as an input to Optimize.
                    parameters, // Apply the method-specific configuration selected by the caller.
                    new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                    new MaxEvaluationsStoppingCriterion(7), // Construct the value consumed as input 4 to Optimize.
                    new OptimizationOptions { Seed = 3UL }, // Control the input random stream so repeated runs can be compared.
                    cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                        TestContext.Current.CancellationToken) // Finish passing the inputs required by this operation.
                : new IpopCmaEsOptimizer().Optimize( // Use this alternative when the preceding condition fails.
                    CreateSphere(3), // Use the value computed by CreateSphere as an input to Optimize.
                    parameters, // Apply the method-specific configuration selected by the caller.
                    new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                    new MaxEvaluationsStoppingCriterion(7), // Construct the value consumed as input 4 to Optimize.
                    new OptimizationOptions { Seed = 3UL }, // Control the input random stream so repeated runs can be compared.
                    cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                        TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(7, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "MaxEvaluations", // Supply the expected value from the fixture's contract.
            result.StopDecision.Criterion); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void BipopIsDeterministicForSameSeed() // Verify the scenario for bipop is deterministic for same seed.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> first = // Capture the first run's objective, solution, and accounting for comparison.
            RunBipop(); // Use the result of RunBipop as the first for subsequent work.

        OptimizationResult<double[]> second = // Capture the second run separately so it can be compared with the first.
            RunBipop(); // Use the result of RunBipop as the second for subsequent work.

        Assert.Equal(first.BestFitness, second.BestFitness); // Check that both runs reach the same best objective value.
        Assert.Equal(first.BestSolution, second.BestSolution); // Check that both runs retain the same best solution.
        Assert.Equal(first.Statistics.Evaluations, second.Statistics.Evaluations); // Check that both runs spend the same objective-call budget.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void RestartIdsAreRegisteredByFactory() // Verify the scenario for restart ids are registered by factory.
    { // Set up the input and exercise the contract under test.
        IpopCmaEsOptimizer ipop = // Keep the ipop local to the operation that uses it below.
            MetaheuristicFactory.Create<IpopCmaEsOptimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.IpopCmaEs); // Use MetaheuristicAlgorithmIds's ipop cma es as an input to Create.

        BipopCmaEsOptimizer bipop = // Keep the bipop local to the operation that uses it below.
            MetaheuristicFactory.Create<BipopCmaEsOptimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.BipopCmaEs); // Use MetaheuristicAlgorithmIds's bipop cma es as an input to Create.

        Assert.NotNull(ipop); // Require a result to be available for the test.
        Assert.NotNull(bipop); // Require a result to be available for the test.
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationResult<double[]> RunBipop() => // Expose the result of run bipop through the OptimizationResult<double[]> contract.
        new BipopCmaEsOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
            CreateSphere(5), // Use the sphere objective over five decision coordinates.
            new RestartCmaEsParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                InitialPopulationSize = 6, // Set the constructed object's initial population size before using it.
                MaximumRestarts = 3, // Set the constructed object's maximum restarts before using it.
                MaximumGenerationsPerRestart = 2, // Set the constructed object's maximum generations per restart before using it.
                InitialStepSize = 1.0 // Set the constructed object's initial step size before using it.
            }, // Keep the completed fixture settings together as one input.
            new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
            new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
            new OptimizationOptions { Seed = 12345UL }, // Control the input random stream so repeated runs can be compared.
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
} // End the fixture scope for RestartCmaEsTests.
