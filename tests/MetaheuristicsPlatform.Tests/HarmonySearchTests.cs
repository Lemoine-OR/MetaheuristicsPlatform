using MetaheuristicsPlatform.Algorithms.HarmonySearch; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using Xunit; // Use xUnit's test discovery and assertion APIs.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class HarmonySearchTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for HarmonySearchTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void DescriptorUsesCanonicalStableIdPrimaryDoiAndOtherFamily() // Verify the scenario for descriptor uses canonical stable id primary doi and other family.
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new HarmonySearchOptimizer(); // Construct the value used for optimizer before invoking its consumers.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "harmony-search-geem-kim-loganathan-2001", // Supply the expected value from the fixture's contract.
            optimizer.Descriptor.Id); // Read the stable identifier advertised by the implementation.

        Assert.True( // Require the predicate below to hold for the resulting state.
            optimizer.Descriptor.Families.HasFlag( // Use the value computed by HasFlag as an input to True.
                MetaheuristicFamily.Other)); // Use MetaheuristicFamily's other as an input to HasFlag.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference => // Match scientific reference evidence using the predicate that follows.
                reference.Doi == // Compare the recorded DOI against the publication identifier expected by this test.
                "10.1177/003754970107600201"); // Compare the preceding value against this reference.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OneImprovisationUsesOneEvaluationAfterHarmonyMemoryInitialization() // Verify the scenario for one improvisation uses one evaluation after harmony memory initialization.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            new HarmonySearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateSphere(3), // Use the value computed by CreateSphere as an input to Optimize.
                new HarmonySearchParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    HarmonyMemorySize = 4, // Fix the number of retained harmonies in the fixture.
                    MaximumImprovisations = 1, // Set the constructed object's maximum improvisations before using it.
                    HarmonyMemoryConsiderationRate = 1.0, // Set the constructed object's harmony memory consideration rate before using it.
                    PitchAdjustmentRate = 0.0, // Set the constructed object's pitch adjustment rate before using it.
                    PitchAdjustmentBandwidth = 0.0 // Set the constructed object's pitch adjustment bandwidth before using it.
                }, // Keep the completed fixture settings together as one input.
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 17UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            5, // Supply the expected value from the fixture's contract.
            result.Statistics.Evaluations); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            1, // Supply the expected value from the fixture's contract.
            result.Statistics.Iterations); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "MaximumHarmonySearchImprovisations", // Supply the expected value from the fixture's contract.
            result.StopDecision.Criterion); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void EvaluationBudgetMayStopDuringHarmonyMemoryInitialization() // Verify the scenario for evaluation budget may stop during harmony memory initialization.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            new HarmonySearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateSphere(2), // Use the value computed by CreateSphere as an input to Optimize.
                new HarmonySearchParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    HarmonyMemorySize = 5, // Fix the number of retained harmonies in the fixture.
                    MaximumImprovisations = 10 // Set the constructed object's maximum improvisations before using it.
                }, // Keep the completed fixture settings together as one input.
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new MaxEvaluationsStoppingCriterion(3), // Construct the value consumed as input 4 to Optimize.
                new OptimizationOptions { Seed = 23UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            3, // Supply the expected value from the fixture's contract.
            result.Statistics.Evaluations); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0, // Supply the expected value from the fixture's contract.
            result.Statistics.Iterations); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "MaxEvaluations", // Supply the expected value from the fixture's contract.
            result.StopDecision.Criterion); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void MaximizationUsesObjectiveSenseSymmetrically() // Verify the scenario for maximization uses objective sense symmetrically.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            new HarmonySearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateLinearProblem( // Use the value computed by CreateLinearProblem as an input to Optimize.
                    OptimizationSense.Maximize), // Use OptimizationSense's maximize as an input to CreateLinearProblem.
                new HarmonySearchParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    HarmonyMemorySize = 3, // Fix the number of retained harmonies in the fixture.
                    MaximumImprovisations = 4, // Set the constructed object's maximum improvisations before using it.
                    HarmonyMemoryConsiderationRate = 0.0, // Set the constructed object's harmony memory consideration rate before using it.
                    PitchAdjustmentRate = 0.0 // Set the constructed object's pitch adjustment rate before using it.
                }, // Keep the completed fixture settings together as one input.
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 31UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            7, // Supply the expected value from the fixture's contract.
            result.Statistics.Evaluations); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            4, // Supply the expected value from the fixture's contract.
            result.Statistics.Iterations); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void RandomOnlyImprovisationKeepsBestSolutionInsideBounds() // Verify the scenario for random only improvisation keeps best solution inside bounds.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            new HarmonySearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateSphere(5), // Use the sphere objective over five decision coordinates.
                new HarmonySearchParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    HarmonyMemorySize = 4, // Fix the number of retained harmonies in the fixture.
                    MaximumImprovisations = 8, // Set the constructed object's maximum improvisations before using it.
                    HarmonyMemoryConsiderationRate = 0.0, // Set the constructed object's harmony memory consideration rate before using it.
                    PitchAdjustmentRate = 1.0, // Set the constructed object's pitch adjustment rate before using it.
                    PitchAdjustmentBandwidth = 100.0 // Set the constructed object's pitch adjustment bandwidth before using it.
                }, // Keep the completed fixture settings together as one input.
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 41UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.All( // Apply the property being tested to every returned element.
            result.BestSolution, // Use result's best solution as an input to All.
            coordinate => // Supply a callback that the enclosing operation invokes with its current input.
                Assert.InRange( // Check that the measured value satisfies the fixture's permitted interval.
                    coordinate, // Supply coordinate as input 1 to InRange.
                    -5.0, // Pass the negated value as input 2 to InRange.
                    5.0)); // Use this fixed numeric input at argument 3 of InRange.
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
                new HarmonySearchParameters // Check the preconditions enforced by Validate before continuing.
                { // Supply the configuration values before the constructed object is used.
                    HarmonyMemorySize = 0 // Fix the number of retained harmonies in the fixture.
                }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => // Defer the invalid call until the assertion can observe its exception.
                new HarmonySearchParameters // Check the preconditions enforced by Validate before continuing.
                { // Supply the configuration values before the constructed object is used.
                    HarmonyMemoryConsiderationRate = 1.01 // Set the constructed object's harmony memory consideration rate before using it.
                }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => // Defer the invalid call until the assertion can observe its exception.
                new HarmonySearchParameters // Check the preconditions enforced by Validate before continuing.
                { // Supply the configuration values before the constructed object is used.
                    PitchAdjustmentRate = -0.01 // Set the constructed object's pitch adjustment rate before using it.
                }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => // Defer the invalid call until the assertion can observe its exception.
                new HarmonySearchParameters // Check the preconditions enforced by Validate before continuing.
                { // Supply the configuration values before the constructed object is used.
                    PitchAdjustmentBandwidth = -1.0 // Set the constructed object's pitch adjustment bandwidth before using it.
                }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void FactoryCreatesHarmonySearch() // Verify the scenario for factory creates harmony search.
    { // Set up the input and exercise the contract under test.
        HarmonySearchOptimizer optimizer = // Keep the optimizer local to the operation that uses it below.
            MetaheuristicFactory.Create<HarmonySearchOptimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.HarmonySearch); // Use MetaheuristicAlgorithmIds's harmony search as an input to Create.

        Assert.NotNull( // Require construction or lookup to return an instance for the scenario.
            optimizer); // Supply optimizer as input 1 to NotNull.
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationResult<double[]> RunDeterministic() => // Run the fixed-input scenario used to verify reproducibility.
        new HarmonySearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
            CreateSphere(5), // Use the sphere objective over five decision coordinates.
            new HarmonySearchParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                HarmonyMemorySize = 8, // Fix the number of retained harmonies in the fixture.
                MaximumImprovisations = 20, // Set the constructed object's maximum improvisations before using it.
                HarmonyMemoryConsiderationRate = 0.9, // Set the constructed object's harmony memory consideration rate before using it.
                PitchAdjustmentRate = 0.3, // Set the constructed object's pitch adjustment rate before using it.
                PitchAdjustmentBandwidth = 0.1 // Set the constructed object's pitch adjustment bandwidth before using it.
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
} // End the fixture scope for HarmonySearchTests.