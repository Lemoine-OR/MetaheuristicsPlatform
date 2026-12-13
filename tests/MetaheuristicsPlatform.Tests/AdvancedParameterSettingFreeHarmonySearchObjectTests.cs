using MetaheuristicsPlatform.Algorithms.HarmonySearch; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using Xunit; // Use xUnit's test discovery and assertion APIs.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class AdvancedParameterSettingFreeHarmonySearchObjectTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for AdvancedParameterSettingFreeHarmonySearchObjectTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void DescriptorUsesObjectStableIdAndJeongParkGeemSimDoi() // Verify the scenario for descriptor uses object stable id and jeong park geem sim doi.
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new AdvancedParameterSettingFreeHarmonySearchObjectOptimizer(); // Construct the value used for optimizer before invoking its consumers.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "advanced-parameter-setting-free-harmony-search-object-jeong-park-geem-sim-2020", // Supply the expected value from the fixture's contract.
            optimizer.Descriptor.Id); // Read the stable identifier advertised by the implementation.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference => // Match scientific reference evidence using the predicate that follows.
                reference.Doi == // Compare the recorded DOI against the publication identifier expected by this test.
                "10.3390/app10072586"); // Compare the preceding value against this reference.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PublishedObjectHmcrEquationIsMatched() // Verify the scenario for published object hmcr equation is matched.
    { // Set up the input and exercise the contract under test.
        var parameters = // Collect the settings used to define this fixture's search behavior.
            new AdvancedParameterSettingFreeHarmonySearchObjectParameters // Construct the value used for the method-specific settings before invoking its consumers.
            { // Supply the configuration values before the constructed object is used.
                TargetObjective = 0.0 // Set the constructed object's target objective before using it.
            }; // Keep the completed fixture settings together as one input.

        const double lossStart = 10.0; // Keep the loss start local to the operation that uses it below.
        const double lossMean = 5.0; // Keep the loss mean local to the operation that uses it below.
        const int dimension = 32; // Keep the dimension local to the operation that uses it below.

        double argument = // Keep the argument local to the operation that uses it below.
            10.0 - // Use this value as the starting value of the difference.
            (10.0 * ((lossMean - 0.0) / (lossStart - 0.0))) - // Subtract this value from the first term.
            (5.0 / Math.Log(dimension)); // Subtract this value from the first term.

        double expected = // Keep the expected local to the operation that uses it below.
            0.5 + // Include this value in the accumulated sum.
            (0.5 / // Include this value in the accumulated sum.
             (1.0 + // Use this denominator to scale the numerator.
              Math.Exp(-argument))); // Include this value in the accumulated sum.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            expected, // Supply the expected value from the fixture's contract.
            parameters.GetObjectHarmonyMemoryConsiderationRate( // Read the observed result to compare against the expectation.
                lossMean, // Supply lossMean as input 1 to GetObjectHarmonyMemoryConsiderationRate.
                lossStart, // Supply lossStart as input 2 to GetObjectHarmonyMemoryConsiderationRate.
                dimension), // Pass the number of decision coordinates to GetObjectHarmonyMemoryConsiderationRate.
            12); // Use this fixed numeric input at argument 3 of Equal.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PublishedParEquationIsMatched() // Verify the scenario for published par equation is matched.
    { // Set up the input and exercise the contract under test.
        const double hmcr = 0.8; // Keep the hmcr local to the operation that uses it below.

        double expected = // Keep the expected local to the operation that uses it below.
            hmcr / // Use the hmcr as the numerator.
            (1.0 + // Use this denominator to scale the numerator.
             Math.Exp( // Include this value in the accumulated sum.
                 -((4.0 / 32.0) - 2.0))); // Pass the negated value as input 1 to Exp.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            expected, // Supply the expected value from the fixture's contract.
            AdvancedParameterSettingFreeHarmonySearchObjectParameters // Read the observed result to compare against the expectation.
                .GetPitchAdjustmentRate( // Read or invoke the get pitch adjustment rate member on the value produced above.
                    hmcr, // Supply hmcr as input 1 to GetPitchAdjustmentRate.
                    32), // Use this fixed numeric input at argument 2 of GetPitchAdjustmentRate.
            12); // Use this fixed numeric input at argument 3 of Equal.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void EquationNineUsesImprovementBranchAtThreshold() // Verify the scenario for equation nine uses improvement branch at threshold.
    { // Set up the input and exercise the contract under test.
        var parameters = // Collect the settings used to define this fixture's search behavior.
            new AdvancedParameterSettingFreeHarmonySearchObjectParameters // Construct the value used for the method-specific settings before invoking its consumers.
            { // Supply the configuration values before the constructed object is used.
                TargetObjective = 0.0 // Set the constructed object's target objective before using it.
            }; // Keep the completed fixture settings together as one input.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.01, // Supply the expected value from the fixture's contract.
            parameters.GetAdaptiveBandwidthFraction( // Read the observed result to compare against the expectation.
                previousBlockMean: 8.0, // Set the previous block mean input explicitly for GetAdaptiveBandwidthFraction.
                currentBlockMean: 7.9, // Set the current block mean input explicitly for GetAdaptiveBandwidthFraction.
                lossStart: 10.0), // Set the loss start input explicitly for GetAdaptiveBandwidthFraction.
            12); // Use this fixed numeric input at argument 3 of Equal.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void EquationNineUsesFallbackWhenImprovementIsTooSmall() // Verify the scenario for equation nine uses fallback when improvement is too small.
    { // Set up the input and exercise the contract under test.
        var parameters = // Collect the settings used to define this fixture's search behavior.
            new AdvancedParameterSettingFreeHarmonySearchObjectParameters // Construct the value used for the method-specific settings before invoking its consumers.
            { // Supply the configuration values before the constructed object is used.
                TargetObjective = 0.0 // Set the constructed object's target objective before using it.
            }; // Keep the completed fixture settings together as one input.

        double expected = // Keep the expected local to the operation that uses it below.
            (1.0 - // Use this value as a factor in the product.
             ((10.0 - 8.0) / // Subtract this value from the first term.
              10.0)) * // Use this denominator to scale the numerator.
            0.1; // Use this value as a factor in the product.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            expected, // Supply the expected value from the fixture's contract.
            parameters.GetAdaptiveBandwidthFraction( // Read the observed result to compare against the expectation.
                previousBlockMean: 8.00001, // Set the previous block mean input explicitly for GetAdaptiveBandwidthFraction.
                currentBlockMean: 8.0, // Set the current block mean input explicitly for GetAdaptiveBandwidthFraction.
                lossStart: 10.0), // Set the loss start input explicitly for GetAdaptiveBandwidthFraction.
            12); // Use this fixed numeric input at argument 3 of Equal.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OneDimensionUsesDocumentedRightHandLimit() // Verify the scenario for one dimension uses documented right hand limit.
    { // Set up the input and exercise the contract under test.
        var parameters = // Collect the settings used to define this fixture's search behavior.
            new AdvancedParameterSettingFreeHarmonySearchObjectParameters // Construct the value used for the method-specific settings before invoking its consumers.
            { // Supply the configuration values before the constructed object is used.
                TargetObjective = 0.0 // Set the constructed object's target objective before using it.
            }; // Keep the completed fixture settings together as one input.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.5, // Supply the expected value from the fixture's contract.
            parameters.GetObjectHarmonyMemoryConsiderationRate( // Read the observed result to compare against the expectation.
                lossMean: 5.0, // Set the loss mean input explicitly for GetObjectHarmonyMemoryConsiderationRate.
                lossStart: 10.0, // Set the loss start input explicitly for GetObjectHarmonyMemoryConsiderationRate.
                dimension: 1), // Set the dimension input explicitly for GetObjectHarmonyMemoryConsiderationRate.
            12); // Use this fixed numeric input at argument 3 of Equal.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void MaximizationIsRejectedBecausePublishedEquationIsForMinimum() // Verify the scenario for maximization is rejected because published equation is for minimum.
    { // Set up the input and exercise the contract under test.
        Assert.Throws<NotSupportedException>( // Check how the operation rejects this invalid input or state.
            () => // Defer the invalid call until the assertion can observe its exception.
                new AdvancedParameterSettingFreeHarmonySearchObjectOptimizer() // Run the configured optimizer against the supplied problem.
                    .Optimize( // Measure or verify the production search with the configured fixture.
                        CreateLinearProblem( // Use the value computed by CreateLinearProblem as an input to Optimize.
                            OptimizationSense.Maximize), // Use OptimizationSense's maximize as an input to CreateLinearProblem.
                        new AdvancedParameterSettingFreeHarmonySearchObjectParameters // Construct the value consumed as input 2 to Optimize.
                        { // Supply the configuration values before the constructed object is used.
                            TargetObjective = 0.0, // Set the constructed object's target objective before using it.
                            HarmonyMemorySize = 3, // Fix the number of retained harmonies in the fixture.
                            MaximumImprovisations = 5 // Set the constructed object's maximum improvisations before using it.
                        }, // Keep the completed fixture settings together as one input.
                        new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                        new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                        new OptimizationOptions { Seed = 10UL }, // Control the input random stream so repeated runs can be compared.
                        cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                            TestContext.Current.CancellationToken)); // Apply Throws at this point before continuing.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void TargetCanStopDuringInitialization() // Verify the scenario for target can stop during initialization.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            new AdvancedParameterSettingFreeHarmonySearchObjectOptimizer() // Use the result of Optimize as the result for subsequent work.
                .Optimize( // Measure or verify the production search with the configured fixture.
                    CreateConstantProblem( // Use the value computed by CreateConstantProblem as an input to Optimize.
                        value: 0.0), // Set the value input explicitly for CreateConstantProblem.
                    new AdvancedParameterSettingFreeHarmonySearchObjectParameters // Construct the value consumed as input 2 to Optimize.
                    { // Supply the configuration values before the constructed object is used.
                        TargetObjective = 0.0, // Set the constructed object's target objective before using it.
                        HarmonyMemorySize = 5, // Fix the number of retained harmonies in the fixture.
                        MaximumImprovisations = 20 // Set the constructed object's maximum improvisations before using it.
                    }, // Keep the completed fixture settings together as one input.
                    new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                    new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                    new OptimizationOptions { Seed = 11UL }, // Control the input random stream so repeated runs can be compared.
                    cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                        TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            1, // Supply the expected value from the fixture's contract.
            result.Statistics.Evaluations); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "AdvancedParameterSettingFreeHarmonySearchObjectTarget", // Supply the expected value from the fixture's contract.
            result.StopDecision.Criterion); // Read the observed result to compare against the expectation.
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
    public void FactoryCreatesEightDistinctHarmonySearchIdentities() // Verify the scenario for factory creates eight distinct harmony search identities.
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
                MetaheuristicAlgorithmIds.AdvancedParameterSettingFreeHarmonySearchIteration).Descriptor.Id, // Use MetaheuristicAlgorithmIds's advanced parameter setting free harmony search iteration as an input to Create.
            MetaheuristicFactory.Create<AdvancedParameterSettingFreeHarmonySearchObjectOptimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.AdvancedParameterSettingFreeHarmonySearchObject).Descriptor.Id // Use MetaheuristicAlgorithmIds's advanced parameter setting free harmony search object as an input to Create.
        ]; // Complete the sequence of values supplied as this input.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            8, // Supply the expected value from the fixture's contract.
            ids.Distinct( // Read the observed result to compare against the expectation.
                StringComparer.Ordinal).Count()); // Use StringComparer's ordinal as an input to Distinct.
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationResult<double[]> RunDeterministic() => // Run the fixed-input scenario used to verify reproducibility.
        new AdvancedParameterSettingFreeHarmonySearchObjectOptimizer() // Run the configured optimizer against the supplied problem.
            .Optimize( // Measure or verify the production search with the configured fixture.
                CreateShiftedSphere( // Use the value computed by CreateShiftedSphere as an input to Optimize.
                    dimension: 5, // Set the dimension input explicitly for CreateShiftedSphere.
                    offset: 100.0), // Set the offset input explicitly for CreateShiftedSphere.
                new AdvancedParameterSettingFreeHarmonySearchObjectParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    TargetObjective = 100.0, // Set the constructed object's target objective before using it.
                    HarmonyMemorySize = 5, // Fix the number of retained harmonies in the fixture.
                    MaximumImprovisations = 30, // Set the constructed object's maximum improvisations before using it.
                    InitialPitchAdjustmentBandwidthFractionOfRange = 0.001 // Set the constructed object's initial pitch adjustment bandwidth fraction of range before using it.
                }, // Keep the completed fixture settings together as one input.
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 12345UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

    private static ContinuousOptimizationProblem CreateShiftedSphere( // Construct the shifted sphere consumed by the caller.
        int dimension, // Size the constructed representation for this many coordinates.
        double offset) => // Receive the offset through the double contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            BoundedContinuousSearchSpace.Uniform( // Use the same lower and upper bounds for every decision coordinate.
                dimension, // Pass the number of decision coordinates to Uniform.
                -5.0, // Apply the same lower endpoint to every decision coordinate.
                5.0), // Apply the same upper endpoint to every decision coordinate.
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            x => // Supply a callback that the enclosing operation invokes with its current input.
                offset + // Include the offset in the accumulated sum.
                Sphere(x)); // Include this value in the accumulated sum.

    private static ContinuousOptimizationProblem CreateConstantProblem( // Construct the constant problem consumed by the caller.
        double value) => // Receive the value through the double contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            BoundedContinuousSearchSpace.Uniform( // Use the same lower and upper bounds for every decision coordinate.
                2, // Size this bounded fixture to the required number of coordinates.
                -5.0, // Apply the same lower endpoint to every decision coordinate.
                5.0), // Apply the same upper endpoint to every decision coordinate.
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            _ => value); // Provide the callback that supplies this argument's behavior when invoked.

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
} // End the fixture scope for AdvancedParameterSettingFreeHarmonySearchObjectTests.
