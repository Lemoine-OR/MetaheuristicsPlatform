using MetaheuristicsPlatform.Algorithms.ArtificialBeeColony; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using Xunit; // Use xUnit's test discovery and assertion APIs.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ArtificialBeeColonyTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for ArtificialBeeColonyTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void DescriptorUsesCanonicalStableIdAndDoi() // Verify the scenario for descriptor uses canonical stable id and doi.
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new ArtificialBeeColonyOptimizer(); // Construct the value used for optimizer before invoking its consumers.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "artificial-bee-colony-karaboga-basturk-2007", // Supply the expected value from the fixture's contract.
            optimizer.Descriptor.Id); // Read the stable identifier advertised by the implementation.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference => // Match scientific reference evidence using the predicate that follows.
                reference.Doi == // Compare the recorded DOI against the publication identifier expected by this test.
                "10.1007/s10898-007-9149-x"); // Compare the preceding value against this reference.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OneCycleUsesInitializationEmployedAndOnlookerEvaluations() // Verify the scenario for one cycle uses initialization employed and onlooker evaluations.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            new ArtificialBeeColonyOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateSphere(3), // Use the value computed by CreateSphere as an input to Optimize.
                new ArtificialBeeColonyParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    FoodSourceCount = 4, // Set the constructed object's food source count before using it.
                    MaximumCycles = 1, // Set the constructed object's maximum cycles before using it.
                    AbandonmentLimit = 1000 // Set the constructed object's abandonment limit before using it.
                }, // Keep the completed fixture settings together as one input.
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 17UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(12, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
        Assert.Equal(1, result.Statistics.Iterations); // Check how many iterations the run actually completed.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "MaximumArtificialBeeColonyCycles", // Supply the expected value from the fixture's contract.
            result.StopDecision.Criterion); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void EvaluationBudgetStopsInsideCycleWithoutOvershoot() // Verify the scenario for evaluation budget stops inside cycle without overshoot.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            new ArtificialBeeColonyOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateSphere(3), // Use the value computed by CreateSphere as an input to Optimize.
                new ArtificialBeeColonyParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    FoodSourceCount = 4, // Set the constructed object's food source count before using it.
                    MaximumCycles = 100, // Set the constructed object's maximum cycles before using it.
                    AbandonmentLimit = 1000 // Set the constructed object's abandonment limit before using it.
                }, // Keep the completed fixture settings together as one input.
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new MaxEvaluationsStoppingCriterion(5), // Construct the value consumed as input 4 to Optimize.
                new OptimizationOptions { Seed = 23UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(5, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
        Assert.Equal(0, result.Statistics.Iterations); // Check how many iterations the run actually completed.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "MaxEvaluations", // Supply the expected value from the fixture's contract.
            result.StopDecision.Criterion); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ConstantObjectiveTriggersOneScoutAtLimit() // Verify the scenario for constant objective triggers one scout at limit.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            new ArtificialBeeColonyOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateConstantProblem(2), // Use the value computed by CreateConstantProblem as an input to Optimize.
                new ArtificialBeeColonyParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    FoodSourceCount = 4, // Set the constructed object's food source count before using it.
                    MaximumCycles = 1, // Set the constructed object's maximum cycles before using it.
                    AbandonmentLimit = 1 // Set the constructed object's abandonment limit before using it.
                }, // Keep the completed fixture settings together as one input.
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 7UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(13, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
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
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void FactoryCreatesArtificialBeeColony() // Verify the scenario for factory creates artificial bee colony.
    { // Set up the input and exercise the contract under test.
        ArtificialBeeColonyOptimizer optimizer = // Keep the optimizer local to the operation that uses it below.
            MetaheuristicFactory.Create<ArtificialBeeColonyOptimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.ArtificialBeeColony); // Use MetaheuristicAlgorithmIds's artificial bee colony as an input to Create.

        Assert.NotNull( // Require construction or lookup to return an instance for the scenario.
            optimizer); // Supply optimizer as input 1 to NotNull.
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationResult<double[]> RunDeterministic() => // Run the fixed-input scenario used to verify reproducibility.
        new ArtificialBeeColonyOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
            CreateSphere(5), // Use the sphere objective over five decision coordinates.
            new ArtificialBeeColonyParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                FoodSourceCount = 8, // Set the constructed object's food source count before using it.
                MaximumCycles = 6, // Set the constructed object's maximum cycles before using it.
                AbandonmentLimit = 40 // Set the constructed object's abandonment limit before using it.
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

    private static ContinuousOptimizationProblem // Construct the constant problem consumed by the caller.
        CreateConstantProblem(int dimension) => // Expose the result of create constant problem through the ContinuousOptimizationProblem contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            BoundedContinuousSearchSpace.Uniform( // Use the same lower and upper bounds for every decision coordinate.
                dimension, // Pass the number of decision coordinates to Uniform.
                -10.0, // Apply the same lower endpoint to every decision coordinate.
                10.0), // Apply the same upper endpoint to every decision coordinate.
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            static _ => 1.0); // Provide the callback that supplies this argument's behavior when invoked.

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
} // End the fixture scope for ArtificialBeeColonyTests.
