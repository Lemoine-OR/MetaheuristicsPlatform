using MetaheuristicsPlatform.Algorithms.HarmonySearch; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using Xunit; // Use xUnit's test discovery and assertion APIs.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ParameterSettingFreeHarmonySearchTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for ParameterSettingFreeHarmonySearchTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void DescriptorUsesGeemSimStableIdAndPrimaryDoi() // Verify the scenario for descriptor uses geem sim stable id and primary doi.
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new ParameterSettingFreeHarmonySearchOptimizer(); // Construct the value used for optimizer before invoking its consumers.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "parameter-setting-free-harmony-search-geem-sim-2010", // Supply the expected value from the fixture's contract.
            optimizer.Descriptor.Id); // Read the stable identifier advertised by the implementation.

        Assert.True( // Require the predicate below to hold for the resulting state.
            optimizer.Descriptor.Families.HasFlag( // Use the value computed by HasFlag as an input to True.
                MetaheuristicFamily.Other)); // Use MetaheuristicFamily's other as an input to HasFlag.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference => // Match scientific reference evidence using the predicate that follows.
                reference.Doi == // Compare the recorded DOI against the publication identifier expected by this test.
                "10.1016/j.amc.2010.09.049"); // Compare the preceding value against this reference.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DefaultsPreserveConventionalRehearsalSettings() // Verify the scenario for defaults preserve conventional rehearsal settings.
    { // Set up the input and exercise the contract under test.
        var parameters = // Collect the settings used to define this fixture's search behavior.
            new ParameterSettingFreeHarmonySearchParameters(); // Construct the value used for the method-specific settings before invoking its consumers.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            30, // Supply the expected value from the fixture's contract.
            parameters.HarmonyMemorySize); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            3, // Supply the expected value from the fixture's contract.
            parameters.RehearsalMemoryCycles); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.5, // Supply the expected value from the fixture's contract.
            ParameterSettingFreeHarmonySearchParameters // Read the observed result to compare against the expectation.
                .RehearsalHarmonyMemoryConsiderationRate, // Read or invoke the rehearsal harmony memory consideration rate member on the value produced above.
            12); // Use this fixed numeric input at argument 3 of Equal.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.5, // Supply the expected value from the fixture's contract.
            ParameterSettingFreeHarmonySearchParameters // Read the observed result to compare against the expectation.
                .RehearsalPitchAdjustmentRate, // Read or invoke the rehearsal pitch adjustment rate member on the value produced above.
            12); // Use this fixed numeric input at argument 3 of Equal.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void RehearsalCountIsMemoryCyclesTimesHmsCappedByNi() // Verify the scenario for rehearsal count is memory cycles times hms capped by ni.
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            12, // Supply the expected value from the fixture's contract.
            new ParameterSettingFreeHarmonySearchParameters // Read the observed result to compare against the expectation.
            { // Supply the configuration values before the constructed object is used.
                HarmonyMemorySize = 4, // Fix the number of retained harmonies in the fixture.
                RehearsalMemoryCycles = 3, // Set the constructed object's rehearsal memory cycles before using it.
                MaximumImprovisations = 20 // Set the constructed object's maximum improvisations before using it.
            }.GetRehearsalImprovisations()); // Apply Equal at this point before continuing.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            5, // Supply the expected value from the fixture's contract.
            new ParameterSettingFreeHarmonySearchParameters // Read the observed result to compare against the expectation.
            { // Supply the configuration values before the constructed object is used.
                HarmonyMemorySize = 4, // Fix the number of retained harmonies in the fixture.
                RehearsalMemoryCycles = 3, // Set the constructed object's rehearsal memory cycles before using it.
                MaximumImprovisations = 5 // Set the constructed object's maximum improvisations before using it.
            }.GetRehearsalImprovisations()); // Apply Equal at this point before continuing.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ConstantProblemLeavesInitialRandomOtmAndYieldsZeroAdaptiveRates() // Verify the scenario for constant problem leaves initial random otm and yields zero adaptive rates.
    { // Set up the input and exercise the contract under test.
        var callback = // Keep the callback local to the operation that uses it below.
            new StateCaptureCallback(); // Construct the value used for the progress observer before invoking its consumers.

        _ = // Replace the  with the value returned by Optimize.
            new ParameterSettingFreeHarmonySearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateConstantProblem(2), // Use the value computed by CreateConstantProblem as an input to Optimize.
                new ParameterSettingFreeHarmonySearchParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    HarmonyMemorySize = 3, // Fix the number of retained harmonies in the fixture.
                    MaximumImprovisations = 4, // Set the constructed object's maximum improvisations before using it.
                    RehearsalMemoryCycles = 1, // Set the constructed object's rehearsal memory cycles before using it.
                    PitchAdjustmentBandwidthFractionOfRange = 0.001 // Set the constructed object's pitch adjustment bandwidth fraction of range before using it.
                }, // Keep the completed fixture settings together as one input.
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 404UL }, // Control the input random stream so repeated runs can be compared.
                callback, // Forward the observer for the optimization lifecycle.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            4, // Supply the expected value from the fixture's contract.
            callback.CompletedStates.Count); // Read the observed result to compare against the expectation.

        ParameterSettingFreeHarmonySearchState performanceState = // Keep the performance state local to the operation that uses it below.
            callback.CompletedStates[^1]; // Provide the initial value for the performance state.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            ParameterSettingFreeHarmonySearchStage.Performance, // Supply the expected value from the fixture's contract.
            performanceState.Stage); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            6, // Supply the expected value from the fixture's contract.
            performanceState.RandomOperationCount); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0, // Supply the expected value from the fixture's contract.
            performanceState.MemoryOperationCount); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0, // Supply the expected value from the fixture's contract.
            performanceState.PitchOperationCount); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.0, // Supply the expected value from the fixture's contract.
            performanceState.MinimumHarmonyMemoryConsiderationRate, // Read the observed result to compare against the expectation.
            12); // Use this fixed numeric input at argument 3 of Equal.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.0, // Supply the expected value from the fixture's contract.
            performanceState.MaximumHarmonyMemoryConsiderationRate, // Read the observed result to compare against the expectation.
            12); // Use this fixed numeric input at argument 3 of Equal.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.0, // Supply the expected value from the fixture's contract.
            performanceState.MinimumPitchAdjustmentRate, // Read the observed result to compare against the expectation.
            12); // Use this fixed numeric input at argument 3 of Equal.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.0, // Supply the expected value from the fixture's contract.
            performanceState.MaximumPitchAdjustmentRate, // Read the observed result to compare against the expectation.
            12); // Use this fixed numeric input at argument 3 of Equal.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OneImprovisationUsesOneEvaluationAfterHarmonyMemoryInitialization() // Verify the scenario for one improvisation uses one evaluation after harmony memory initialization.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            new ParameterSettingFreeHarmonySearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateSphere(3), // Use the value computed by CreateSphere as an input to Optimize.
                new ParameterSettingFreeHarmonySearchParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    HarmonyMemorySize = 4, // Fix the number of retained harmonies in the fixture.
                    MaximumImprovisations = 1, // Set the constructed object's maximum improvisations before using it.
                    RehearsalMemoryCycles = 1 // Set the constructed object's rehearsal memory cycles before using it.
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
            "MaximumParameterSettingFreeHarmonySearchImprovisations", // Supply the expected value from the fixture's contract.
            result.StopDecision.Criterion); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void EvaluationBudgetMayStopDuringHarmonyMemoryInitialization() // Verify the scenario for evaluation budget may stop during harmony memory initialization.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            new ParameterSettingFreeHarmonySearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateSphere(2), // Use the value computed by CreateSphere as an input to Optimize.
                new ParameterSettingFreeHarmonySearchParameters // Construct the value consumed as input 2 to Optimize.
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
            new ParameterSettingFreeHarmonySearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                CreateLinearProblem( // Use the value computed by CreateLinearProblem as an input to Optimize.
                    OptimizationSense.Maximize), // Use OptimizationSense's maximize as an input to CreateLinearProblem.
                new ParameterSettingFreeHarmonySearchParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    HarmonyMemorySize = 3, // Fix the number of retained harmonies in the fixture.
                    MaximumImprovisations = 4, // Set the constructed object's maximum improvisations before using it.
                    RehearsalMemoryCycles = 1 // Set the constructed object's rehearsal memory cycles before using it.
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
    public void InvalidParametersAreRejected() // Verify the scenario for invalid parameters are rejected.
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => // Defer the invalid call until the assertion can observe its exception.
                new ParameterSettingFreeHarmonySearchParameters // Check the preconditions enforced by Validate before continuing.
                { // Supply the configuration values before the constructed object is used.
                    RehearsalMemoryCycles = 0 // Set the constructed object's rehearsal memory cycles before using it.
                }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => // Defer the invalid call until the assertion can observe its exception.
                new ParameterSettingFreeHarmonySearchParameters // Check the preconditions enforced by Validate before continuing.
                { // Supply the configuration values before the constructed object is used.
                    PitchAdjustmentBandwidthFractionOfRange = // Set the constructed object's pitch adjustment bandwidth fraction of range before using it.
                        double.NaN // Use this value for the pitch adjustment bandwidth fraction of range update.
                }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void FactoryCreatesSixDistinctHarmonySearchIdentities() // Verify the scenario for factory creates six distinct harmony search identities.
    { // Set up the input and exercise the contract under test.
        string[] ids = // Keep the ids local to the operation that uses it below.
        [ // Provide the following sequence in the order expected by its consumer.
            MetaheuristicFactory // Include this entry in the order expected by the collection's consumer.
                .Create<HarmonySearchOptimizer>( // Read or invoke the create member on the value produced above.
                    MetaheuristicAlgorithmIds.HarmonySearch) // Use MetaheuristicAlgorithmIds's harmony search as an input to Create.
                .Descriptor.Id, // Read or invoke the descriptor member on the value produced above.
            MetaheuristicFactory // Include this entry in the order expected by the collection's consumer.
                .Create<ImprovedHarmonySearchOptimizer>( // Read or invoke the create member on the value produced above.
                    MetaheuristicAlgorithmIds.ImprovedHarmonySearch) // Use MetaheuristicAlgorithmIds's improved harmony search as an input to Create.
                .Descriptor.Id, // Read or invoke the descriptor member on the value produced above.
            MetaheuristicFactory // Include this entry in the order expected by the collection's consumer.
                .Create<GlobalBestHarmonySearchOptimizer>( // Read or invoke the create member on the value produced above.
                    MetaheuristicAlgorithmIds.GlobalBestHarmonySearch) // Use MetaheuristicAlgorithmIds's global best harmony search as an input to Create.
                .Descriptor.Id, // Read or invoke the descriptor member on the value produced above.
            MetaheuristicFactory // Include this entry in the order expected by the collection's consumer.
                .Create<SelfAdaptiveGlobalBestHarmonySearchOptimizer>( // Read or invoke the create member on the value produced above.
                    MetaheuristicAlgorithmIds.SelfAdaptiveGlobalBestHarmonySearch) // Use MetaheuristicAlgorithmIds's self adaptive global best harmony search as an input to Create.
                .Descriptor.Id, // Read or invoke the descriptor member on the value produced above.
            MetaheuristicFactory // Include this entry in the order expected by the collection's consumer.
                .Create<NovelGlobalHarmonySearchOptimizer>( // Read or invoke the create member on the value produced above.
                    MetaheuristicAlgorithmIds.NovelGlobalHarmonySearch) // Use MetaheuristicAlgorithmIds's novel global harmony search as an input to Create.
                .Descriptor.Id, // Read or invoke the descriptor member on the value produced above.
            MetaheuristicFactory // Include this entry in the order expected by the collection's consumer.
                .Create<ParameterSettingFreeHarmonySearchOptimizer>( // Read or invoke the create member on the value produced above.
                    MetaheuristicAlgorithmIds.ParameterSettingFreeHarmonySearch) // Use MetaheuristicAlgorithmIds's parameter setting free harmony search as an input to Create.
                .Descriptor.Id // Read or invoke the descriptor member on the value produced above.
        ]; // Complete the sequence of values supplied as this input.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            6, // Supply the expected value from the fixture's contract.
            ids.Distinct( // Read the observed result to compare against the expectation.
                StringComparer.Ordinal).Count()); // Use StringComparer's ordinal as an input to Distinct.
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationResult<double[]> RunDeterministic() => // Run the fixed-input scenario used to verify reproducibility.
        new ParameterSettingFreeHarmonySearchOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
            CreateSphere(5), // Use the sphere objective over five decision coordinates.
            new ParameterSettingFreeHarmonySearchParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                HarmonyMemorySize = 10, // Fix the number of retained harmonies in the fixture.
                MaximumImprovisations = 40, // Set the constructed object's maximum improvisations before using it.
                RehearsalMemoryCycles = 1, // Set the constructed object's rehearsal memory cycles before using it.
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

    private static ContinuousOptimizationProblem CreateConstantProblem( // Construct the constant problem consumed by the caller.
        int dimension) => // Size the constructed representation for this many coordinates.
        new( // Assemble the target-typed result using the ordered inputs below.
            BoundedContinuousSearchSpace.Uniform( // Use the same lower and upper bounds for every decision coordinate.
                dimension, // Pass the number of decision coordinates to Uniform.
                -5.0, // Apply the same lower endpoint to every decision coordinate.
                5.0), // Apply the same upper endpoint to every decision coordinate.
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            static _ => 0.0); // Provide the callback that supplies this argument's behavior when invoked.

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

    private sealed class StateCaptureCallback : // Keep the fixture inputs and operations supplied by StateCaptureCallback together.
        IOptimizationCallback<double[]> // Provide the IOptimizationCallback<double[]> contract through this implementation.
    { // Keep scenario setup and checks for StateCaptureCallback together.
        public OptimizationCallbackEvents Events => // Expose the events through this member.
            OptimizationCallbackEvents.IterationCompleted; // Resolve the value returned as the events.

        public List<ParameterSettingFreeHarmonySearchState> // Expose the completed states through this member.
            CompletedStates { get; } = // Supply the initializer used before this value is subsequently accessed.
            []; // Expose the completed states through the property's declared accessors.

        public void OnEvent( // Perform on event using the supplied inputs.
            in OptimizationEvent<double[]> optimizationEvent) // Receive the optimization event through the OptimizationEvent<double[]> contract.
        { // Limit intermediate state for OnEvent to the current operation.
            if (optimizationEvent.AlgorithmData is // Require all the stated predicates before taking this branch.
                ParameterSettingFreeHarmonySearchState state && // Require this check together with the preceding predicate.
                state.Phase == // Evaluate the comparison used by this decision.
                    HarmonySearchPhase.CompletedImprovisation) // Compare the preceding value against this reference.
            { // Keep the work that depends on this condition within the guarded path.
                CompletedStates.Add( // Retain the supplied entry in the destination collection.
                    state); // Pass the current algorithm state to Add.
            } // Rejoin the enclosing operation after handling this condition.
        } // Return control to the caller after OnEvent completes.
    } // End the fixture scope for StateCaptureCallback.
} // End the fixture scope for ParameterSettingFreeHarmonySearchTests.
