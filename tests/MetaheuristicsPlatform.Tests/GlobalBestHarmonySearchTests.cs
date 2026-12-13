using MetaheuristicsPlatform.Algorithms.HarmonySearch; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using Xunit; // Use xUnit's test discovery and assertion APIs.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class GlobalBestHarmonySearchTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for GlobalBestHarmonySearchTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void DescriptorUsesOmranMahdaviStableIdAndPrimaryDoi() // Verify the scenario for descriptor uses omran mahdavi stable id and primary doi.
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new GlobalBestHarmonySearchOptimizer(); // Construct the value used for optimizer before invoking its consumers.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "global-best-harmony-search-omran-mahdavi-2008", // Supply the expected value from the fixture's contract.
            optimizer.Descriptor.Id); // Read the stable identifier advertised by the implementation.

        Assert.True( // Require the predicate below to hold for the resulting state.
            optimizer.Descriptor.Families.HasFlag( // Use the value computed by HasFlag as an input to True.
                MetaheuristicFamily.Other)); // Use MetaheuristicFamily's other as an input to HasFlag.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference => // Match scientific reference evidence using the predicate that follows.
                reference.Doi == // Compare the recorded DOI against the publication identifier expected by this test.
                "10.1016/j.amc.2007.09.004"); // Compare the preceding value against this reference.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DynamicParScheduleMatchesPublishedEquation() // Verify the scenario for dynamic par schedule matches published equation.
    { // Set up the input and exercise the contract under test.
        var parameters = // Collect the settings used to define this fixture's search behavior.
            new GlobalBestHarmonySearchParameters // Construct the value used for the method-specific settings before invoking its consumers.
            { // Supply the configuration values before the constructed object is used.
                MaximumImprovisations = 100, // Set the constructed object's maximum improvisations before using it.
                MinimumPitchAdjustmentRate = 0.01, // Set the constructed object's minimum pitch adjustment rate before using it.
                MaximumPitchAdjustmentRate = 0.99 // Set the constructed object's maximum pitch adjustment rate before using it.
            }; // Keep the completed fixture settings together as one input.

        double expectedAtOne = // Keep the expected at one local to the operation that uses it below.
            0.01 + // Include this value in the accumulated sum.
            ((0.99 - 0.01) / 100.0); // Include this value in the accumulated sum.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            expectedAtOne, // Supply the expected value from the fixture's contract.
            parameters.GetPitchAdjustmentRate(1), // Read the observed result to compare against the expectation.
            12); // Use this fixed numeric input at argument 3 of Equal.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.99, // Supply the expected value from the fixture's contract.
            parameters.GetPitchAdjustmentRate(100), // Read the observed result to compare against the expectation.
            12); // Use this fixed numeric input at argument 3 of Equal.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PublicParametersContainNoBandwidth() // Verify the scenario for public parameters contain no bandwidth.
    { // Set up the input and exercise the contract under test.
        string[] names = // Keep the names local to the operation that uses it below.
            typeof(GlobalBestHarmonySearchParameters) // Use the result of ToArray as the names for subsequent work.
                .GetProperties() // Read or invoke the get properties member on the value produced above.
                .Select(static property => property.Name) // Project each input entry to the form consumed by the next stage.
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        Assert.DoesNotContain( // Check that the excluded evidence is absent from the returned sequence or text.
            names, // Supply names as input 1 to DoesNotContain.
            name => // Supply a callback that the enclosing operation invokes with its current input.
                name.Contains( // Supply the final input to Contains before using its outcome.
                    "Bandwidth", // Supply the fixture text expected by Contains.
                    StringComparison.OrdinalIgnoreCase)); // Use StringComparison's ordinal ignore case as an input to Contains.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OneImprovisationUsesOneEvaluationAfterHarmonyMemoryInitialization() // Verify the scenario for one improvisation uses one evaluation after harmony memory initialization.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            new GlobalBestHarmonySearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateSphere(3), // Use the value computed by CreateSphere as an input to Optimize.
                new GlobalBestHarmonySearchParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    HarmonyMemorySize = 4, // Fix the number of retained harmonies in the fixture.
                    MaximumImprovisations = 1, // Set the constructed object's maximum improvisations before using it.
                    HarmonyMemoryConsiderationRate = 1.0, // Set the constructed object's harmony memory consideration rate before using it.
                    MinimumPitchAdjustmentRate = 1.0, // Set the constructed object's minimum pitch adjustment rate before using it.
                    MaximumPitchAdjustmentRate = 1.0 // Set the constructed object's maximum pitch adjustment rate before using it.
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
            "MaximumGlobalBestHarmonySearchImprovisations", // Supply the expected value from the fixture's contract.
            result.StopDecision.Criterion); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void EvaluationBudgetMayStopDuringHarmonyMemoryInitialization() // Verify the scenario for evaluation budget may stop during harmony memory initialization.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            new GlobalBestHarmonySearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateSphere(2), // Use the value computed by CreateSphere as an input to Optimize.
                new GlobalBestHarmonySearchParameters // Construct the value consumed as input 2 to Optimize.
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
            new GlobalBestHarmonySearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateLinearProblem( // Use the value computed by CreateLinearProblem as an input to Optimize.
                    OptimizationSense.Maximize), // Use OptimizationSense's maximize as an input to CreateLinearProblem.
                new GlobalBestHarmonySearchParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    HarmonyMemorySize = 3, // Fix the number of retained harmonies in the fixture.
                    MaximumImprovisations = 4, // Set the constructed object's maximum improvisations before using it.
                    HarmonyMemoryConsiderationRate = 0.0 // Set the constructed object's harmony memory consideration rate before using it.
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
    public void InvalidParBoundsAreRejected() // Verify the scenario for invalid par bounds are rejected.
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentException>( // Check how the operation rejects this invalid input or state.
            () => // Defer the invalid call until the assertion can observe its exception.
                new GlobalBestHarmonySearchParameters // Check the preconditions enforced by Validate before continuing.
                { // Supply the configuration values before the constructed object is used.
                    MinimumPitchAdjustmentRate = 0.9, // Set the constructed object's minimum pitch adjustment rate before using it.
                    MaximumPitchAdjustmentRate = 0.1 // Set the constructed object's maximum pitch adjustment rate before using it.
                }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => // Defer the invalid call until the assertion can observe its exception.
                new GlobalBestHarmonySearchParameters // Check the preconditions enforced by Validate before continuing.
                { // Supply the configuration values before the constructed object is used.
                    HarmonyMemoryConsiderationRate = 1.1 // Set the constructed object's harmony memory consideration rate before using it.
                }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void FactoryCreatesThreeDistinctHarmonySearchIdentities() // Verify the scenario for factory creates three distinct harmony search identities.
    { // Set up the input and exercise the contract under test.
        HarmonySearchOptimizer canonical = // Keep the canonical local to the operation that uses it below.
            MetaheuristicFactory.Create<HarmonySearchOptimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.HarmonySearch); // Use MetaheuristicAlgorithmIds's harmony search as an input to Create.

        ImprovedHarmonySearchOptimizer improved = // Keep the improved local to the operation that uses it below.
            MetaheuristicFactory.Create<ImprovedHarmonySearchOptimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.ImprovedHarmonySearch); // Use MetaheuristicAlgorithmIds's improved harmony search as an input to Create.

        GlobalBestHarmonySearchOptimizer globalBest = // Compute the global best solution once for the operations that follow.
            MetaheuristicFactory.Create<GlobalBestHarmonySearchOptimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.GlobalBestHarmonySearch); // Use MetaheuristicAlgorithmIds's global best harmony search as an input to Create.

        Assert.NotEqual( // Check that the result differs from the excluded value.
            canonical.Descriptor.Id, // Read the id value for NotEqual.
            improved.Descriptor.Id); // Read the id value for NotEqual.

        Assert.NotEqual( // Check that the result differs from the excluded value.
            canonical.Descriptor.Id, // Read the id value for NotEqual.
            globalBest.Descriptor.Id); // Read the id value for NotEqual.

        Assert.NotEqual( // Check that the result differs from the excluded value.
            improved.Descriptor.Id, // Read the id value for NotEqual.
            globalBest.Descriptor.Id); // Read the id value for NotEqual.
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationResult<double[]> RunDeterministic() => // Run the fixed-input scenario used to verify reproducibility.
        new GlobalBestHarmonySearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
            CreateSphere(5), // Use the sphere objective over five decision coordinates.
            new GlobalBestHarmonySearchParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                HarmonyMemorySize = 5, // Fix the number of retained harmonies in the fixture.
                MaximumImprovisations = 20, // Set the constructed object's maximum improvisations before using it.
                HarmonyMemoryConsiderationRate = 0.9, // Set the constructed object's harmony memory consideration rate before using it.
                MinimumPitchAdjustmentRate = 0.01, // Set the constructed object's minimum pitch adjustment rate before using it.
                MaximumPitchAdjustmentRate = 0.99 // Set the constructed object's maximum pitch adjustment rate before using it.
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
} // End the fixture scope for GlobalBestHarmonySearchTests.
