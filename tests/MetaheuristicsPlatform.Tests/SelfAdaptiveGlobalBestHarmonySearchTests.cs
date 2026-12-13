using MetaheuristicsPlatform.Algorithms.HarmonySearch; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using Xunit; // Use xUnit's test discovery and assertion APIs.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class SelfAdaptiveGlobalBestHarmonySearchTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for SelfAdaptiveGlobalBestHarmonySearchTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void DescriptorUsesPanSuganthanTasgetirenLiangStableIdAndPrimaryDoi() // Verify the scenario for descriptor uses pan suganthan tasgetiren liang stable id and primary doi.
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new SelfAdaptiveGlobalBestHarmonySearchOptimizer(); // Construct the value used for optimizer before invoking its consumers.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "self-adaptive-global-best-harmony-search-pan-suganthan-tasgetiren-liang-2010", // Supply the expected value from the fixture's contract.
            optimizer.Descriptor.Id); // Read the stable identifier advertised by the implementation.

        Assert.True( // Require the predicate below to hold for the resulting state.
            optimizer.Descriptor.Families.HasFlag( // Use the value computed by HasFlag as an input to True.
                MetaheuristicFamily.Other)); // Use MetaheuristicFamily's other as an input to HasFlag.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference => // Match scientific reference evidence using the predicate that follows.
                reference.Doi == // Compare the recorded DOI against the publication identifier expected by this test.
                "10.1016/j.amc.2010.01.088"); // Compare the preceding value against this reference.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DefaultsMatchPublishedSghsLearningSettings() // Verify the scenario for defaults match published sghs learning settings.
    { // Set up the input and exercise the contract under test.
        var parameters = // Collect the settings used to define this fixture's search behavior.
            new SelfAdaptiveGlobalBestHarmonySearchParameters(); // Construct the value used for the method-specific settings before invoking its consumers.

        Assert.Equal(5, parameters.HarmonyMemorySize); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0.98, parameters.InitialMeanHarmonyMemoryConsiderationRate, 12); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0.9, parameters.InitialMeanPitchAdjustmentRate, 12); // Compare the observed result with the fixture's expectation.
        Assert.Equal(100, parameters.LearningPeriod); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0.0005, parameters.MinimumPitchAdjustmentBandwidth, 12); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0.1, parameters.MaximumPitchAdjustmentBandwidthFractionOfRange, 12); // Compare the observed result with the fixture's expectation.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.01, // Supply the expected value from the fixture's contract.
            SelfAdaptiveGlobalBestHarmonySearchParameters // Read the observed result to compare against the expectation.
                .HarmonyMemoryConsiderationRateStandardDeviation, // Read or invoke the harmony memory consideration rate standard deviation member on the value produced above.
            12); // Use this fixed numeric input at argument 3 of Equal.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.05, // Supply the expected value from the fixture's contract.
            SelfAdaptiveGlobalBestHarmonySearchParameters // Read the observed result to compare against the expectation.
                .PitchAdjustmentRateStandardDeviation, // Read or invoke the pitch adjustment rate standard deviation member on the value produced above.
            12); // Use this fixed numeric input at argument 3 of Equal.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void BandwidthScheduleMatchesPublishedPiecewiseRule() // Verify the scenario for bandwidth schedule matches published piecewise rule.
    { // Set up the input and exercise the contract under test.
        var parameters = // Collect the settings used to define this fixture's search behavior.
            new SelfAdaptiveGlobalBestHarmonySearchParameters // Construct the value used for the method-specific settings before invoking its consumers.
            { // Supply the configuration values before the constructed object is used.
                MaximumImprovisations = 100, // Set the constructed object's maximum improvisations before using it.
                MinimumPitchAdjustmentBandwidth = 0.0005, // Set the constructed object's minimum pitch adjustment bandwidth before using it.
                MaximumPitchAdjustmentBandwidthFractionOfRange = 0.1 // Set the constructed object's maximum pitch adjustment bandwidth fraction of range before using it.
            }; // Keep the completed fixture settings together as one input.

        double maximum = // Keep the maximum local to the operation that uses it below.
            1.0; // Provide the initial value for the maximum.

        double expectedAtOne = // Keep the expected at one local to the operation that uses it below.
            maximum - // Use the maximum as the starting value of the difference.
            (((maximum - 0.0005) / 100.0) * 2.0); // Subtract this value from the first term.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            expectedAtOne, // Supply the expected value from the fixture's contract.
            parameters.GetPitchAdjustmentBandwidth(1, 10.0), // Read the observed result to compare against the expectation.
            12); // Use this fixed numeric input at argument 3 of Equal.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.0005, // Supply the expected value from the fixture's contract.
            parameters.GetPitchAdjustmentBandwidth(50, 10.0), // Read the observed result to compare against the expectation.
            12); // Use this fixed numeric input at argument 3 of Equal.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.0005, // Supply the expected value from the fixture's contract.
            parameters.GetPitchAdjustmentBandwidth(100, 10.0), // Read the observed result to compare against the expectation.
            12); // Use this fixed numeric input at argument 3 of Equal.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SampledRatesRemainInsidePublishedRanges() // Verify the scenario for sampled rates remain inside published ranges.
    { // Set up the input and exercise the contract under test.
        var callback = // Keep the callback local to the operation that uses it below.
            new StateCaptureCallback(); // Construct the value used for the progress observer before invoking its consumers.

        _ = // Replace the  with the value returned by Optimize.
            new SelfAdaptiveGlobalBestHarmonySearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateSphere(3), // Use the value computed by CreateSphere as an input to Optimize.
                new SelfAdaptiveGlobalBestHarmonySearchParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    HarmonyMemorySize = 4, // Fix the number of retained harmonies in the fixture.
                    MaximumImprovisations = 20, // Set the constructed object's maximum improvisations before using it.
                    LearningPeriod = 5 // Set the constructed object's learning period before using it.
                }, // Keep the completed fixture settings together as one input.
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 451UL }, // Control the input random stream so repeated runs can be compared.
                callback, // Forward the observer for the optimization lifecycle.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.NotEmpty( // Require the returned sequence to contain at least one entry.
            callback.CompletedStates); // Use callback's completed states as an input to NotEmpty.

        Assert.All( // Apply the property being tested to every returned element.
            callback.CompletedStates, // Use callback's completed states as an input to All.
            state => // Use the current algorithm state supplied by the caller.
            { // Keep the callback's work scoped to the current invocation.
                Assert.InRange( // Check that the measured value satisfies the fixture's permitted interval.
                    state.HarmonyMemoryConsiderationRate, // Use state's harmony memory consideration rate as an input to InRange.
                    0.9, // Use this fixed numeric input at argument 2 of InRange.
                    1.0); // Use this fixed numeric input at argument 3 of InRange.

                Assert.InRange( // Check that the measured value satisfies the fixture's permitted interval.
                    state.PitchAdjustmentRate, // Use state's pitch adjustment rate as an input to InRange.
                    0.0, // Use this fixed numeric input at argument 2 of InRange.
                    1.0); // Use this fixed numeric input at argument 3 of InRange.
            }); // Finish supplying the callback before returning from the enclosing call.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void EmptySuccessfulLearningPeriodPreservesMeans() // Verify the scenario for empty successful learning period preserves means.
    { // Set up the input and exercise the contract under test.
        var callback = // Keep the callback local to the operation that uses it below.
            new StateCaptureCallback(); // Construct the value used for the progress observer before invoking its consumers.

        _ = // Replace the  with the value returned by Optimize.
            new SelfAdaptiveGlobalBestHarmonySearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateConstantProblem(2), // Use the value computed by CreateConstantProblem as an input to Optimize.
                new SelfAdaptiveGlobalBestHarmonySearchParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    HarmonyMemorySize = 3, // Fix the number of retained harmonies in the fixture.
                    MaximumImprovisations = 2, // Set the constructed object's maximum improvisations before using it.
                    LearningPeriod = 2 // Set the constructed object's learning period before using it.
                }, // Keep the completed fixture settings together as one input.
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 77UL }, // Control the input random stream so repeated runs can be compared.
                callback, // Forward the observer for the optimization lifecycle.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            2, // Supply the expected value from the fixture's contract.
            callback.CompletedStates.Count); // Read the observed result to compare against the expectation.

        SelfAdaptiveGlobalBestHarmonySearchState finalState = // Keep the final state local to the operation that uses it below.
            callback.CompletedStates[^1]; // Provide the initial value for the final state.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            2, // Supply the expected value from the fixture's contract.
            finalState.Iteration); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            1, // Supply the expected value from the fixture's contract.
            finalState.LearningUpdates); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0, // Supply the expected value from the fixture's contract.
            finalState.LastCompletedLearningPeriodSuccessfulSamples); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.98, // Supply the expected value from the fixture's contract.
            finalState.MeanHarmonyMemoryConsiderationRate, // Read the observed result to compare against the expectation.
            12); // Use this fixed numeric input at argument 3 of Equal.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.9, // Supply the expected value from the fixture's contract.
            finalState.MeanPitchAdjustmentRate, // Read the observed result to compare against the expectation.
            12); // Use this fixed numeric input at argument 3 of Equal.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OneImprovisationUsesOneEvaluationAfterHarmonyMemoryInitialization() // Verify the scenario for one improvisation uses one evaluation after harmony memory initialization.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            new SelfAdaptiveGlobalBestHarmonySearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateSphere(3), // Use the value computed by CreateSphere as an input to Optimize.
                new SelfAdaptiveGlobalBestHarmonySearchParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    HarmonyMemorySize = 4, // Fix the number of retained harmonies in the fixture.
                    MaximumImprovisations = 1, // Set the constructed object's maximum improvisations before using it.
                    LearningPeriod = 10 // Set the constructed object's learning period before using it.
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
            "MaximumSelfAdaptiveGlobalBestHarmonySearchImprovisations", // Supply the expected value from the fixture's contract.
            result.StopDecision.Criterion); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void EvaluationBudgetMayStopDuringHarmonyMemoryInitialization() // Verify the scenario for evaluation budget may stop during harmony memory initialization.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            new SelfAdaptiveGlobalBestHarmonySearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateSphere(2), // Use the value computed by CreateSphere as an input to Optimize.
                new SelfAdaptiveGlobalBestHarmonySearchParameters // Construct the value consumed as input 2 to Optimize.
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
    public void FactoryCreatesFourDistinctHarmonySearchIdentities() // Verify the scenario for factory creates four distinct harmony search identities.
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

        SelfAdaptiveGlobalBestHarmonySearchOptimizer selfAdaptive = // Keep the self adaptive local to the operation that uses it below.
            MetaheuristicFactory.Create<SelfAdaptiveGlobalBestHarmonySearchOptimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.SelfAdaptiveGlobalBestHarmonySearch); // Use MetaheuristicAlgorithmIds's self adaptive global best harmony search as an input to Create.

        string[] ids = // Keep the ids local to the operation that uses it below.
        [ // Provide the following sequence in the order expected by its consumer.
            canonical.Descriptor.Id, // Include this entry in the order expected by the collection's consumer.
            improved.Descriptor.Id, // Include this entry in the order expected by the collection's consumer.
            globalBest.Descriptor.Id, // Include this entry in the order expected by the collection's consumer.
            selfAdaptive.Descriptor.Id // Include this entry in the order expected by the collection's consumer.
        ]; // Complete the sequence of values supplied as this input.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            4, // Supply the expected value from the fixture's contract.
            ids.Distinct(StringComparer.Ordinal).Count()); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationResult<double[]> RunDeterministic() => // Run the fixed-input scenario used to verify reproducibility.
        new SelfAdaptiveGlobalBestHarmonySearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
            CreateSphere(5), // Use the sphere objective over five decision coordinates.
            new SelfAdaptiveGlobalBestHarmonySearchParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                HarmonyMemorySize = 5, // Fix the number of retained harmonies in the fixture.
                MaximumImprovisations = 20, // Set the constructed object's maximum improvisations before using it.
                LearningPeriod = 5 // Set the constructed object's learning period before using it.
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

    private static ContinuousOptimizationProblem CreateConstantProblem( // Construct the constant problem consumed by the caller.
        int dimension) => // Size the constructed representation for this many coordinates.
        new( // Assemble the target-typed result using the ordered inputs below.
            BoundedContinuousSearchSpace.Uniform( // Use the same lower and upper bounds for every decision coordinate.
                dimension, // Pass the number of decision coordinates to Uniform.
                -5.0, // Apply the same lower endpoint to every decision coordinate.
                5.0), // Apply the same upper endpoint to every decision coordinate.
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            static _ => 0.0); // Provide the callback that supplies this argument's behavior when invoked.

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

    private sealed class StateCaptureCallback : // Keep the fixture inputs and operations supplied by StateCaptureCallback together.
        IOptimizationCallback<double[]> // Provide the IOptimizationCallback<double[]> contract through this implementation.
    { // Keep scenario setup and checks for StateCaptureCallback together.
        public OptimizationCallbackEvents Events => // Expose the events through this member.
            OptimizationCallbackEvents.IterationCompleted; // Resolve the value returned as the events.

        public List<SelfAdaptiveGlobalBestHarmonySearchState> // Expose the completed states through this member.
            CompletedStates { get; } = // Supply the initializer used before this value is subsequently accessed.
            []; // Expose the completed states through the property's declared accessors.

        public void OnEvent( // Perform on event using the supplied inputs.
            in OptimizationEvent<double[]> optimizationEvent) // Receive the optimization event through the OptimizationEvent<double[]> contract.
        { // Limit intermediate state for OnEvent to the current operation.
            if (optimizationEvent.AlgorithmData is // Require all the stated predicates before taking this branch.
                SelfAdaptiveGlobalBestHarmonySearchState state && // Require this check together with the preceding predicate.
                state.Phase == // Evaluate the comparison used by this decision.
                    HarmonySearchPhase.CompletedImprovisation) // Compare the preceding value against this reference.
            { // Keep the work that depends on this condition within the guarded path.
                CompletedStates.Add( // Retain the supplied entry in the destination collection.
                    state); // Pass the current algorithm state to Add.
            } // Rejoin the enclosing operation after handling this condition.
        } // Return control to the caller after OnEvent completes.
    } // End the fixture scope for StateCaptureCallback.
} // End the fixture scope for SelfAdaptiveGlobalBestHarmonySearchTests.
