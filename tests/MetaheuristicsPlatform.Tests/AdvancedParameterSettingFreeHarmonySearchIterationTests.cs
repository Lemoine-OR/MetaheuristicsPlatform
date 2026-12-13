using MetaheuristicsPlatform.Algorithms.HarmonySearch; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using Xunit; // Use xUnit's test discovery and assertion APIs.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class AdvancedParameterSettingFreeHarmonySearchIterationTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for AdvancedParameterSettingFreeHarmonySearchIterationTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void DescriptorUsesJeongParkGeemSimStableIdAndDoi()
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new AdvancedParameterSettingFreeHarmonySearchIterationOptimizer(); // Construct the value used for optimizer before invoking its consumers.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "advanced-parameter-setting-free-harmony-search-iteration-jeong-park-geem-sim-2020", // Supply the expected value from the fixture's contract.
            optimizer.Descriptor.Id); // Read the stable identifier advertised by the implementation.

        Assert.True( // Require the predicate below to hold for the resulting state.
            optimizer.Descriptor.Families.HasFlag(
                MetaheuristicFamily.Other));

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference => // Match scientific reference evidence using the predicate that follows.
                reference.Doi == // Compare the recorded DOI against the publication identifier expected by this test.
                "10.3390/app10072586");
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PublishedHmcrEquationIsMatched()
    { // Set up the input and exercise the contract under test.
        var parameters = // Collect the settings used to define this fixture's search behavior.
            new AdvancedParameterSettingFreeHarmonySearchIterationParameters // Construct the value used for the method-specific settings before invoking its consumers.
            { // Supply the configuration values before the constructed object is used.
                MaximumImprovisations = 20_000 // Set the constructed object's maximum improvisations before using it.
            }; // Keep the completed fixture settings together as one input.

        const int dimension = 32;
        const int improvisation = 4_000;

        double expected =
            0.5 +
            (0.5 /
             (1.0 +
              Math.Exp(
                  -(
                      (10.0 * improvisation / 20_000.0) -
                      (5.0 / Math.Log(dimension))))));

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            expected, // Supply the expected value from the fixture's contract.
            parameters.GetHarmonyMemoryConsiderationRate( // Read the observed result to compare against the expectation.
                improvisation,
                dimension), // Pass the number of decision coordinates to GetHarmonyMemoryConsiderationRate.
            12);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PublishedParEquationIsMatched()
    { // Set up the input and exercise the contract under test.
        const double hmcr = 0.83;
        const int dimension = 32;

        double expected =
            hmcr /
            (1.0 +
             Math.Exp(
                 -(
                     (4.0 / dimension) -
                     2.0)));

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            expected, // Supply the expected value from the fixture's contract.
            AdvancedParameterSettingFreeHarmonySearchIterationParameters // Read the observed result to compare against the expectation.
                .GetPitchAdjustmentRate(
                    hmcr,
                    dimension), // Pass the number of decision coordinates to GetPitchAdjustmentRate.
            12);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void HmcrIncreasesWithIteration()
    { // Set up the input and exercise the contract under test.
        var parameters = // Collect the settings used to define this fixture's search behavior.
            new AdvancedParameterSettingFreeHarmonySearchIterationParameters // Construct the value used for the method-specific settings before invoking its consumers.
            { // Supply the configuration values before the constructed object is used.
                MaximumImprovisations = 1000 // Set the constructed object's maximum improvisations before using it.
            }; // Keep the completed fixture settings together as one input.

        double early =
            parameters.GetHarmonyMemoryConsiderationRate( // Compute early from the inputs supplied in the following call.
                1,
                32);

        double late =
            parameters.GetHarmonyMemoryConsiderationRate( // Compute late from the inputs supplied in the following call.
                1000,
                32);

        Assert.True( // Require the predicate below to hold for the resulting state.
            late > early);

        Assert.InRange( // Check that the measured value satisfies the fixture's permitted interval.
            early,
            0.5,
            1.0);

        Assert.InRange( // Check that the measured value satisfies the fixture's permitted interval.
            late,
            0.5,
            1.0);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OneDimensionUsesDocumentedRightHandLimit()
    { // Set up the input and exercise the contract under test.
        var parameters = // Collect the settings used to define this fixture's search behavior.
            new AdvancedParameterSettingFreeHarmonySearchIterationParameters(); // Construct the value used for the method-specific settings before invoking its consumers.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.5, // Supply the expected value from the fixture's contract.
            parameters.GetHarmonyMemoryConsiderationRate( // Read the observed result to compare against the expectation.
                1,
                1),
            12);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PublicParametersDoNotExposeHmcrParOrOperationTypeMemory()
    { // Set up the input and exercise the contract under test.
        string[] names =
            typeof(AdvancedParameterSettingFreeHarmonySearchIterationParameters)
                .GetProperties()
                .Select(static property => property.Name)
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        Assert.DoesNotContain(
            names,
            name =>
                name.Equals(
                    "HarmonyMemoryConsiderationRate",
                    StringComparison.Ordinal));

        Assert.DoesNotContain(
            names,
            name =>
                name.Equals(
                    "PitchAdjustmentRate",
                    StringComparison.Ordinal));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OneImprovisationUsesOneEvaluationAfterHarmonyMemoryInitialization()
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            new AdvancedParameterSettingFreeHarmonySearchIterationOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateSphere(3),
                new AdvancedParameterSettingFreeHarmonySearchIterationParameters
                { // Supply the configuration values before the constructed object is used.
                    HarmonyMemorySize = 4, // Fix the number of retained harmonies in the fixture.
                    MaximumImprovisations = 1 // Set the constructed object's maximum improvisations before using it.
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
            "MaximumAdvancedParameterSettingFreeHarmonySearchIterationImprovisations", // Supply the expected value from the fixture's contract.
            result.StopDecision.Criterion); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void EvaluationBudgetMayStopDuringHarmonyMemoryInitialization()
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            new AdvancedParameterSettingFreeHarmonySearchIterationOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateSphere(2),
                new AdvancedParameterSettingFreeHarmonySearchIterationParameters
                { // Supply the configuration values before the constructed object is used.
                    HarmonyMemorySize = 5, // Fix the number of retained harmonies in the fixture.
                    MaximumImprovisations = 10 // Set the constructed object's maximum improvisations before using it.
                }, // Keep the completed fixture settings together as one input.
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new MaxEvaluationsStoppingCriterion(3),
                new OptimizationOptions { Seed = 23UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            3, // Supply the expected value from the fixture's contract.
            result.Statistics.Evaluations); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0, // Supply the expected value from the fixture's contract.
            result.Statistics.Iterations); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void MaximizationIsSupported()
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            new AdvancedParameterSettingFreeHarmonySearchIterationOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateLinearProblem(
                    OptimizationSense.Maximize),
                new AdvancedParameterSettingFreeHarmonySearchIterationParameters
                { // Supply the configuration values before the constructed object is used.
                    HarmonyMemorySize = 3, // Fix the number of retained harmonies in the fixture.
                    MaximumImprovisations = 4 // Set the constructed object's maximum improvisations before using it.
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
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void FactoryCreatesSevenDistinctHarmonySearchIdentities()
    { // Set up the input and exercise the contract under test.
        string[] ids =
        [ // Provide the following sequence in the order expected by its consumer.
            MetaheuristicFactory.Create<HarmonySearchOptimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.HarmonySearch).Descriptor.Id,
            MetaheuristicFactory.Create<ImprovedHarmonySearchOptimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.ImprovedHarmonySearch).Descriptor.Id,
            MetaheuristicFactory.Create<GlobalBestHarmonySearchOptimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.GlobalBestHarmonySearch).Descriptor.Id,
            MetaheuristicFactory.Create<SelfAdaptiveGlobalBestHarmonySearchOptimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.SelfAdaptiveGlobalBestHarmonySearch).Descriptor.Id,
            MetaheuristicFactory.Create<NovelGlobalHarmonySearchOptimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.NovelGlobalHarmonySearch).Descriptor.Id,
            MetaheuristicFactory.Create<ParameterSettingFreeHarmonySearchOptimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.ParameterSettingFreeHarmonySearch).Descriptor.Id,
            MetaheuristicFactory.Create<AdvancedParameterSettingFreeHarmonySearchIterationOptimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.AdvancedParameterSettingFreeHarmonySearchIteration)
                .Descriptor.Id
        ];

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            7, // Supply the expected value from the fixture's contract.
            ids.Distinct( // Read the observed result to compare against the expectation.
                StringComparer.Ordinal).Count());
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationResult<double[]> RunDeterministic() => // Run the fixed-input scenario used to verify reproducibility.
        new AdvancedParameterSettingFreeHarmonySearchIterationOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
            CreateSphere(5), // Use the sphere objective over five decision coordinates.
            new AdvancedParameterSettingFreeHarmonySearchIterationParameters
            { // Supply the configuration values before the constructed object is used.
                HarmonyMemorySize = 10, // Fix the number of retained harmonies in the fixture.
                MaximumImprovisations = 40, // Set the constructed object's maximum improvisations before using it.
                PitchAdjustmentBandwidthFractionOfRange = 0.001 // Set the constructed object's pitch adjustment bandwidth fraction of range before using it.
            }, // Keep the completed fixture settings together as one input.
            new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
            new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
            new OptimizationOptions { Seed = 12345UL }, // Control the input random stream so repeated runs can be compared.
            cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

    private static ContinuousOptimizationProblem CreateSphere(
        int dimension) => // Size the constructed representation for this many coordinates.
        new( // Assemble the target-typed result using the ordered inputs below.
            BoundedContinuousSearchSpace.Uniform( // Use the same lower and upper bounds for every decision coordinate.
                dimension, // Pass the number of decision coordinates to Uniform.
                -5.0, // Apply the same lower endpoint to every decision coordinate.
                5.0), // Apply the same upper endpoint to every decision coordinate.
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            Sphere); // Use the sum-of-squares objective with its known minimum at the origin.

    private static ContinuousOptimizationProblem CreateLinearProblem(
        OptimizationSense sense) => // Interpret objective comparisons using the caller's direction.
        new( // Assemble the target-typed result using the ordered inputs below.
            BoundedContinuousSearchSpace.Uniform( // Use the same lower and upper bounds for every decision coordinate.
                1, // Size this bounded fixture to the required number of coordinates.
                -10.0, // Apply the same lower endpoint to every decision coordinate.
                10.0), // Apply the same upper endpoint to every decision coordinate.
            sense, // Initialize the constructed value using the objective direction.
            static x => x[0]);

    private static double Sphere( // Define the sum-of-squares objective used to exercise this optimizer.
        ReadOnlySpan<double> x) // Read the candidate coordinates without copying them for the sphere objective.
    { // Prepare the local state needed to produce the result of Sphere.
        double sum = 0.0; // Start the coordinate sum from its additive identity.

        for (int i = 0;
             i < x.Length; // Keep this pass within the range ending at x.Length.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            sum += // Accumulate this contribution in the running sum.
                x[i] *
                x[i];
        } // Finish the current indexed update before advancing i.

        return sum; // Return the contributions accumulated over the input coordinates.
    } // End Sphere after resolving its result or failure path.

    private sealed class NeverStoppingCriterion : // Provide a fixture policy that leaves termination to the other configured limits.
        IStoppingCriterion
    { // Keep scenario setup and checks for NeverStoppingCriterion together.
        public string Name =>
            "Never";

        public StoppingDecision Evaluate( // Implement the checkpoint decision exposed by this fixture's stopping policy.
            in OptimizationState state, // Read the current run snapshot without modifying it.
            OptimizationSense sense) => // Interpret objective comparisons using the caller's direction.
            StoppingDecision.Continue(
                Name);
    } // End the fixture scope for NeverStoppingCriterion.
} // End the fixture scope for AdvancedParameterSettingFreeHarmonySearchIterationTests.
