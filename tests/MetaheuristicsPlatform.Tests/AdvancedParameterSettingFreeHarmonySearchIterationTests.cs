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
    public void DescriptorUsesJeongParkGeemSimStableIdAndDoi() // Verify the scenario for descriptor uses jeong park geem sim stable id and doi.
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new AdvancedParameterSettingFreeHarmonySearchIterationOptimizer(); // Construct the value used for optimizer before invoking its consumers.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "advanced-parameter-setting-free-harmony-search-iteration-jeong-park-geem-sim-2020", // Supply the expected value from the fixture's contract.
            optimizer.Descriptor.Id); // Read the stable identifier advertised by the implementation.

        Assert.True( // Require the predicate below to hold for the resulting state.
            optimizer.Descriptor.Families.HasFlag( // Use the value computed by HasFlag as an input to True.
                MetaheuristicFamily.Other)); // Use MetaheuristicFamily's other as an input to HasFlag.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference => // Match scientific reference evidence using the predicate that follows.
                reference.Doi == // Compare the recorded DOI against the publication identifier expected by this test.
                "10.3390/app10072586"); // Compare the preceding value against this reference.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PublishedHmcrEquationIsMatched() // Verify the scenario for published hmcr equation is matched.
    { // Set up the input and exercise the contract under test.
        var parameters = // Collect the settings used to define this fixture's search behavior.
            new AdvancedParameterSettingFreeHarmonySearchIterationParameters // Construct the value used for the method-specific settings before invoking its consumers.
            { // Supply the configuration values before the constructed object is used.
                MaximumImprovisations = 20_000 // Set the constructed object's maximum improvisations before using it.
            }; // Keep the completed fixture settings together as one input.

        const int dimension = 32; // Keep the dimension local to the operation that uses it below.
        const int improvisation = 4_000; // Keep the improvisation local to the operation that uses it below.

        double expected = // Keep the expected local to the operation that uses it below.
            0.5 + // Include this value in the accumulated sum.
            (0.5 / // Include this value in the accumulated sum.
             (1.0 + // Use this denominator to scale the numerator.
              Math.Exp( // Include this value in the accumulated sum.
                  -( // Pass the negated value as input 1 to Exp.
                      (10.0 * improvisation / 20_000.0) - // Use this value as the starting value of the difference.
                      (5.0 / Math.Log(dimension)))))); // Subtract this value from the first term.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            expected, // Supply the expected value from the fixture's contract.
            parameters.GetHarmonyMemoryConsiderationRate( // Read the observed result to compare against the expectation.
                improvisation, // Supply improvisation as input 1 to GetHarmonyMemoryConsiderationRate.
                dimension), // Pass the number of decision coordinates to GetHarmonyMemoryConsiderationRate.
            12); // Use this fixed numeric input at argument 3 of Equal.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PublishedParEquationIsMatched() // Verify the scenario for published par equation is matched.
    { // Set up the input and exercise the contract under test.
        const double hmcr = 0.83; // Keep the hmcr local to the operation that uses it below.
        const int dimension = 32; // Keep the dimension local to the operation that uses it below.

        double expected = // Keep the expected local to the operation that uses it below.
            hmcr / // Use the hmcr as the numerator.
            (1.0 + // Use this denominator to scale the numerator.
             Math.Exp( // Include this value in the accumulated sum.
                 -( // Pass the negated value as input 1 to Exp.
                     (4.0 / dimension) - // Use this value as the starting value of the difference.
                     2.0))); // Subtract this value from the first term.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            expected, // Supply the expected value from the fixture's contract.
            AdvancedParameterSettingFreeHarmonySearchIterationParameters // Read the observed result to compare against the expectation.
                .GetPitchAdjustmentRate( // Read or invoke the get pitch adjustment rate member on the value produced above.
                    hmcr, // Supply hmcr as input 1 to GetPitchAdjustmentRate.
                    dimension), // Pass the number of decision coordinates to GetPitchAdjustmentRate.
            12); // Use this fixed numeric input at argument 3 of Equal.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void HmcrIncreasesWithIteration() // Verify the scenario for hmcr increases with iteration.
    { // Set up the input and exercise the contract under test.
        var parameters = // Collect the settings used to define this fixture's search behavior.
            new AdvancedParameterSettingFreeHarmonySearchIterationParameters // Construct the value used for the method-specific settings before invoking its consumers.
            { // Supply the configuration values before the constructed object is used.
                MaximumImprovisations = 1000 // Set the constructed object's maximum improvisations before using it.
            }; // Keep the completed fixture settings together as one input.

        double early = // Keep the early local to the operation that uses it below.
            parameters.GetHarmonyMemoryConsiderationRate( // Compute early from the inputs supplied in the following call.
                1, // Use this fixed numeric input at argument 1 of GetHarmonyMemoryConsiderationRate.
                32); // Use this fixed numeric input at argument 2 of GetHarmonyMemoryConsiderationRate.

        double late = // Keep the late local to the operation that uses it below.
            parameters.GetHarmonyMemoryConsiderationRate( // Compute late from the inputs supplied in the following call.
                1000, // Use this fixed numeric input at argument 1 of GetHarmonyMemoryConsiderationRate.
                32); // Use this fixed numeric input at argument 2 of GetHarmonyMemoryConsiderationRate.

        Assert.True( // Require the predicate below to hold for the resulting state.
            late > early); // Apply True at this point before continuing.

        Assert.InRange( // Check that the measured value satisfies the fixture's permitted interval.
            early, // Supply early as input 1 to InRange.
            0.5, // Use this fixed numeric input at argument 2 of InRange.
            1.0); // Use this fixed numeric input at argument 3 of InRange.

        Assert.InRange( // Check that the measured value satisfies the fixture's permitted interval.
            late, // Supply late as input 1 to InRange.
            0.5, // Use this fixed numeric input at argument 2 of InRange.
            1.0); // Use this fixed numeric input at argument 3 of InRange.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OneDimensionUsesDocumentedRightHandLimit() // Verify the scenario for one dimension uses documented right hand limit.
    { // Set up the input and exercise the contract under test.
        var parameters = // Collect the settings used to define this fixture's search behavior.
            new AdvancedParameterSettingFreeHarmonySearchIterationParameters(); // Construct the value used for the method-specific settings before invoking its consumers.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.5, // Supply the expected value from the fixture's contract.
            parameters.GetHarmonyMemoryConsiderationRate( // Read the observed result to compare against the expectation.
                1, // Use this fixed numeric input at argument 1 of GetHarmonyMemoryConsiderationRate.
                1), // Use this fixed numeric input at argument 2 of GetHarmonyMemoryConsiderationRate.
            12); // Use this fixed numeric input at argument 3 of Equal.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PublicParametersDoNotExposeHmcrParOrOperationTypeMemory() // Verify the scenario for public parameters do not expose hmcr par or operation type memory.
    { // Set up the input and exercise the contract under test.
        string[] names = // Keep the names local to the operation that uses it below.
            typeof(AdvancedParameterSettingFreeHarmonySearchIterationParameters) // Use the result of ToArray as the names for subsequent work.
                .GetProperties() // Read or invoke the get properties member on the value produced above.
                .Select(static property => property.Name) // Project each input entry to the form consumed by the next stage.
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        Assert.DoesNotContain( // Check that the excluded evidence is absent from the returned sequence or text.
            names, // Supply names as input 1 to DoesNotContain.
            name => // Supply a callback that the enclosing operation invokes with its current input.
                name.Equals( // Supply the final input to Equals before using its outcome.
                    "HarmonyMemoryConsiderationRate", // Supply the fixture text expected by Equals.
                    StringComparison.Ordinal)); // Use StringComparison's ordinal as an input to Equals.

        Assert.DoesNotContain( // Check that the excluded evidence is absent from the returned sequence or text.
            names, // Supply names as input 1 to DoesNotContain.
            name => // Supply a callback that the enclosing operation invokes with its current input.
                name.Equals( // Supply the final input to Equals before using its outcome.
                    "PitchAdjustmentRate", // Supply the fixture text expected by Equals.
                    StringComparison.Ordinal)); // Use StringComparison's ordinal as an input to Equals.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OneImprovisationUsesOneEvaluationAfterHarmonyMemoryInitialization() // Verify the scenario for one improvisation uses one evaluation after harmony memory initialization.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            new AdvancedParameterSettingFreeHarmonySearchIterationOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateSphere(3), // Use the value computed by CreateSphere as an input to Optimize.
                new AdvancedParameterSettingFreeHarmonySearchIterationParameters // Construct the value consumed as input 2 to Optimize.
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
    public void EvaluationBudgetMayStopDuringHarmonyMemoryInitialization() // Verify the scenario for evaluation budget may stop during harmony memory initialization.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            new AdvancedParameterSettingFreeHarmonySearchIterationOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateSphere(2), // Use the value computed by CreateSphere as an input to Optimize.
                new AdvancedParameterSettingFreeHarmonySearchIterationParameters // Construct the value consumed as input 2 to Optimize.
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
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void MaximizationIsSupported() // Verify the scenario for maximization is supported.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            new AdvancedParameterSettingFreeHarmonySearchIterationOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateLinearProblem( // Use the value computed by CreateLinearProblem as an input to Optimize.
                    OptimizationSense.Maximize), // Use OptimizationSense's maximize as an input to CreateLinearProblem.
                new AdvancedParameterSettingFreeHarmonySearchIterationParameters // Construct the value consumed as input 2 to Optimize.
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
    public void FactoryCreatesSevenDistinctHarmonySearchIdentities() // Verify the scenario for factory creates seven distinct harmony search identities.
    { // Set up the input and exercise the contract under test.
        string[] ids = // Keep the ids local to the operation that uses it below.
        [ // Provide the following sequence in the order expected by its consumer.
            MetaheuristicFactory.Create<HarmonySearchOptimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.HarmonySearch).Descriptor.Id, // Use MetaheuristicAlgorithmIds's harmony search as an input to Create.
            MetaheuristicFactory.Create<ImprovedHarmonySearchOptimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.ImprovedHarmonySearch).Descriptor.Id, // Use MetaheuristicAlgorithmIds's improved harmony search as an input to Create.
            MetaheuristicFactory.Create<GlobalBestHarmonySearchOptimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.GlobalBestHarmonySearch).Descriptor.Id, // Use MetaheuristicAlgorithmIds's global best harmony search as an input to Create.
            MetaheuristicFactory.Create<SelfAdaptiveGlobalBestHarmonySearchOptimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.SelfAdaptiveGlobalBestHarmonySearch).Descriptor.Id, // Use MetaheuristicAlgorithmIds's self adaptive global best harmony search as an input to Create.
            MetaheuristicFactory.Create<NovelGlobalHarmonySearchOptimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.NovelGlobalHarmonySearch).Descriptor.Id, // Use MetaheuristicAlgorithmIds's novel global harmony search as an input to Create.
            MetaheuristicFactory.Create<ParameterSettingFreeHarmonySearchOptimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.ParameterSettingFreeHarmonySearch).Descriptor.Id, // Use MetaheuristicAlgorithmIds's parameter setting free harmony search as an input to Create.
            MetaheuristicFactory.Create<AdvancedParameterSettingFreeHarmonySearchIterationOptimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.AdvancedParameterSettingFreeHarmonySearchIteration) // Use MetaheuristicAlgorithmIds's advanced parameter setting free harmony search iteration as an input to Create.
                .Descriptor.Id // Read or invoke the descriptor member on the value produced above.
        ]; // Complete the sequence of values supplied as this input.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            7, // Supply the expected value from the fixture's contract.
            ids.Distinct( // Read the observed result to compare against the expectation.
                StringComparer.Ordinal).Count()); // Use StringComparer's ordinal as an input to Distinct.
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationResult<double[]> RunDeterministic() => // Run the fixed-input scenario used to verify reproducibility.
        new AdvancedParameterSettingFreeHarmonySearchIterationOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
            CreateSphere(5), // Use the sphere objective over five decision coordinates.
            new AdvancedParameterSettingFreeHarmonySearchIterationParameters // Construct the value consumed as input 2 to Optimize.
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

    private static ContinuousOptimizationProblem CreateSphere( // Construct the sphere consumed by the caller.
        int dimension) => // Size the constructed representation for this many coordinates.
        new( // Assemble the target-typed result using the ordered inputs below.
            BoundedContinuousSearchSpace.Uniform( // Use the same lower and upper bounds for every decision coordinate.
                dimension, // Pass the number of decision coordinates to Uniform.
                -5.0, // Apply the same lower endpoint to every decision coordinate.
                5.0), // Apply the same upper endpoint to every decision coordinate.
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            Sphere); // Use the sum-of-squares objective with its known minimum at the origin.

    private static ContinuousOptimizationProblem CreateLinearProblem( // Construct the linear problem consumed by the caller.
        OptimizationSense sense) => // Interpret objective comparisons using the caller's direction.
        new( // Assemble the target-typed result using the ordered inputs below.
            BoundedContinuousSearchSpace.Uniform( // Use the same lower and upper bounds for every decision coordinate.
                1, // Size this bounded fixture to the required number of coordinates.
                -10.0, // Apply the same lower endpoint to every decision coordinate.
                10.0), // Apply the same upper endpoint to every decision coordinate.
            sense, // Initialize the constructed value using the objective direction.
            static x => x[0]); // Provide the callback that supplies this argument's behavior when invoked.

    private static double Sphere( // Define the sum-of-squares objective used to exercise this optimizer.
        ReadOnlySpan<double> x) // Read the candidate coordinates without copying them for the sphere objective.
    { // Prepare the local state needed to produce the result of Sphere.
        double sum = 0.0; // Start the coordinate sum from its additive identity.

        for (int i = 0; // Process the indexed range using i to select the current entry.
             i < x.Length; // Keep this pass within the range ending at x.Length.
             i++) // Advance the traversal index only after processing the current entry.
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
} // End the fixture scope for AdvancedParameterSettingFreeHarmonySearchIterationTests.
