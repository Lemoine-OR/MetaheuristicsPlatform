using MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.DE.Random; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class DeAdaptiveArchitectureTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for DeAdaptiveArchitectureTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void ParameterBuffers_AcceptTrialCopiesTrialToParent() // Verify the scenario for parameter buffers accept trial copies trial to parent.
    { // Set up the input and exercise the contract under test.
        var buffers = // Keep the buffers local to the operation that uses it below.
            new DeParameterBuffers(4); // Construct the value used for the search workspace before invoking its consumers.

        var parent = // Keep the parent local to the operation that uses it below.
            new DeControlParameters(0.5, 0.2); // Construct the value used for parent before invoking its consumers.

        var trial = // Keep the trial local to the operation that uses it below.
            new DeControlParameters(0.8, 0.9); // Construct the value used for the proposed trial representation before invoking its consumers.

        buffers.SetParent( // Perform the set parent operation before continuing with this path.
            1, // Use this fixed numeric input at argument 1 of SetParent.
            in parent); // Pass parent by read-only reference to SetParent.

        buffers.SetTrial( // Write the proposed candidate into trial storage before comparing it with its parent.
            1, // Use this fixed numeric input at argument 1 of SetTrial.
            in trial); // Pass the proposed trial representation to SetTrial.

        buffers.AcceptTrial(1); // Perform the accept trial operation before continuing with this path.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            trial, // Supply the expected value from the fixture's contract.
            buffers.GetParent(1)); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void FixedPolicy_FillsParentAndTrialParameters() // Verify the scenario for fixed policy fills parent and trial parameters.
    { // Set up the input and exercise the contract under test.
        var buffers = // Keep the buffers local to the operation that uses it below.
            new DeParameterBuffers(8); // Construct the value used for the search workspace before invoking its consumers.

        var policy = // Keep the policy local to the operation that uses it below.
            new FixedDeParameterAdaptationPolicy( // Construct the value used for policy before invoking its consumers.
                0.7, // Supply this fixed value at argument 1 of FixedDeParameterAdaptationPolicy.
                0.9); // Supply this fixed value at argument 2 of FixedDeParameterAdaptationPolicy.

        policy.Initialize( // Prepare state through Initialize before consuming it.
            buffers, // Use the search workspace when building the requested state or component.
            activePopulationSize: 8); // Set the active population size input explicitly for Initialize.

        for (int target = 0; // Process one target candidate per pass of this generation loop.
             target < 8; // Keep this pass within the range ending at 8.
             target++) // Advance the target candidate index after accounting for the current item.
        { // Process the current item selected by the target index.
            Assert.Equal( // Compare the observed result with the value required by this scenario.
                new DeControlParameters(0.7, 0.9), // Supply the expected value from the fixture's contract.
                buffers.GetParent(target)); // Read the observed result to compare against the expectation.

            Assert.Equal( // Compare the observed result with the value required by this scenario.
                new DeControlParameters(0.7, 0.9), // Supply the expected value from the fixture's contract.
                buffers.GetTrial(target)); // Read the observed result to compare against the expectation.
        } // Finish the current indexed update before advancing target.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void FixedPolicy_IsGenerationStable() // Verify the scenario for fixed policy is generation stable.
    { // Set up the input and exercise the contract under test.
        var buffers = // Keep the buffers local to the operation that uses it below.
            new DeParameterBuffers(4); // Construct the value used for the search workspace before invoking its consumers.

        var policy = // Keep the policy local to the operation that uses it below.
            new FixedDeParameterAdaptationPolicy( // Construct the value used for policy before invoking its consumers.
                0.6, // Supply this fixed value at argument 1 of FixedDeParameterAdaptationPolicy.
                0.4); // Supply this fixed value at argument 2 of FixedDeParameterAdaptationPolicy.

        policy.Initialize( // Prepare state through Initialize before consuming it.
            buffers, // Use the search workspace when building the requested state or component.
            activePopulationSize: 4); // Set the active population size input explicitly for Initialize.

        var changed = // Keep the changed local to the operation that uses it below.
            new DeControlParameters(1.5, 0.1); // Construct the value used for changed before invoking its consumers.

        buffers.SetTrial( // Write the proposed candidate into trial storage before comparing it with its parent.
            0, // Use this fixed numeric input at argument 1 of SetTrial.
            in changed); // Pass changed by read-only reference to SetTrial.

        var streams = // Keep the streams local to the operation that uses it below.
            new DeTargetRandomStreams( // Construct the value used for streams before invoking its consumers.
                4, // Supply this fixed value at argument 1 of DeTargetRandomStreams.
                123UL, // Supply this fixed value at argument 2 of DeTargetRandomStreams.
                Xoshiro256StarStarRandomSourceFactory.Instance); // Read the instance value for DeTargetRandomStreams.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new DeGenerationAdaptationContext( // Construct the value used for the context carrying run state and services before invoking its consumers.
                Generation: 1, // Set the generation input explicitly for DeGenerationAdaptationContext.
                ActivePopulationSize: 4, // Set the active population size input explicitly for DeGenerationAdaptationContext.
                FunctionEvaluations: 8, // Supply the objective-call accounting for this operation or result.
                MaximumFunctionEvaluations: 100); // Supply the objective-call accounting for this operation or result.

        policy.PrepareGeneration( // Perform the prepare generation operation before continuing with this path.
            in context, // Carry the context carrying run state and services across the search step boundary.
            buffers, // Pass the storage that separates current candidates from generation work.
            streams); // Supply streams as input 3 to PrepareGeneration.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            new DeControlParameters(0.6, 0.4), // Supply the expected value from the fixture's contract.
            buffers.GetTrial(0)); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void LinearPopulationReduction_HitsEndpointsAndMidpoint() // Verify the scenario for linear population reduction hits endpoints and midpoint.
    { // Set up the input and exercise the contract under test.
        var policy = // Keep the policy local to the operation that uses it below.
            new LinearDePopulationSizeReductionPolicy(); // Construct the value used for policy before invoking its consumers.

        var start = // Keep the start local to the operation that uses it below.
            new DePopulationSizeContext( // Construct the value used for start before invoking its consumers.
                InitialPopulationSize: 100, // Set the initial population size input explicitly for DePopulationSizeContext.
                CurrentPopulationSize: 100, // Set the current population size input explicitly for DePopulationSizeContext.
                MinimumPopulationSize: 4, // Set the minimum population size input explicitly for DePopulationSizeContext.
                FunctionEvaluations: 0, // Supply the objective-call accounting for this operation or result.
                MaximumFunctionEvaluations: 1000); // Supply the objective-call accounting for this operation or result.

        var middle = // Keep the middle local to the operation that uses it below.
            start with // Provide the initial value for the middle.
            { // Select the fields overridden in the next snapshot.
                FunctionEvaluations = 500 // Set the constructed object's function evaluations before using it.
            }; // Complete the initialized value before exposing it to subsequent work.

        var end = // Keep the end local to the operation that uses it below.
            start with // Provide the initial value for the end.
            { // Select the fields overridden in the next snapshot.
                FunctionEvaluations = 1000 // Set the constructed object's function evaluations before using it.
            }; // Complete the initialized value before exposing it to subsequent work.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            100, // Supply the expected value from the fixture's contract.
            policy.GetTargetPopulationSize( // Read the observed result to compare against the expectation.
                in start)); // Pass start by read-only reference to GetTargetPopulationSize.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            52, // Supply the expected value from the fixture's contract.
            policy.GetTargetPopulationSize( // Read the observed result to compare against the expectation.
                in middle)); // Pass middle by read-only reference to GetTargetPopulationSize.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            4, // Supply the expected value from the fixture's contract.
            policy.GetTargetPopulationSize( // Read the observed result to compare against the expectation.
                in end)); // Pass end by read-only reference to GetTargetPopulationSize.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ExternalArchive_CopiesVectorsAndDoesNotAliasCaller() // Verify the scenario for external archive copies vectors and does not alias caller.
    { // Set up the input and exercise the contract under test.
        var archive = // Keep the archive local to the operation that uses it below.
            new DeExternalArchive( // Construct the value used for the donor or solution archive before invoking its consumers.
                capacity: 3, // Set the capacity input explicitly for DeExternalArchive.
                dimension: 2); // Set the dimension input explicitly for DeExternalArchive.

        IRandomSource random = // Resolve the random source used by the operations that follow.
            Xoshiro256StarStarRandomSourceFactory // Compute the caller's random stream using the operation and inputs below.
                .Instance // Read or invoke the instance member on the value produced above.
                .Create(99UL); // Read or invoke the create member on the value produced above.

        double[] source = // Keep the source local to the operation that uses it below.
            new[] { 1.0, 2.0 }; // Reserve the ordered storage for source before its entries are used.

        archive.Add( // Retain the supplied entry in the destination collection.
            source, // Supply source as input 1 to Add.
            random); // Pass the caller's random stream to Add.

        source[0] = 999.0; // Store this step's value in the selected entry of source.

        double[] sampled = // Keep the sampled local to the operation that uses it below.
            new double[2]; // Reserve the ordered storage for sampled before its entries are used.

        archive.CopyRandomTo( // Perform the copy random to operation before continuing with this path.
            random, // Pass the caller's random stream to CopyRandomTo.
            sampled); // Supply sampled as input 2 to CopyRandomTo.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            new[] { 1.0, 2.0 }, // Supply the expected value from the fixture's contract.
            sampled); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ExternalArchive_NeverExceedsCapacity() // Verify the scenario for external archive never exceeds capacity.
    { // Set up the input and exercise the contract under test.
        var archive = // Keep the archive local to the operation that uses it below.
            new DeExternalArchive( // Construct the value used for the donor or solution archive before invoking its consumers.
                capacity: 4, // Set the capacity input explicitly for DeExternalArchive.
                dimension: 3); // Set the dimension input explicitly for DeExternalArchive.

        IRandomSource random = // Resolve the random source used by the operations that follow.
            Xoshiro256StarStarRandomSourceFactory // Compute the caller's random stream using the operation and inputs below.
                .Instance // Read or invoke the instance member on the value produced above.
                .Create(1234UL); // Read or invoke the create member on the value produced above.

        for (int i = 0; // Process the indexed range using i to select the current entry.
             i < 100; // Keep this pass within the range ending at 100.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            double[] vector = // Keep the vector local to the operation that uses it below.
                new[] // Build the sequence from the typed elements supplied below.
                { // List the values in the order expected by the receiving operation.
                    (double)i, // Set entry 0 in the ordered data supplied by this initializer.
                    i + 1.0, // Set entry 1 in the ordered data supplied by this initializer.
                    i + 2.0 // Set entry 2 in the ordered data supplied by this initializer.
                }; // Complete the ordered fixture data before the next operation.

            archive.Add( // Retain the supplied entry in the destination collection.
                vector, // Supply vector as input 1 to Add.
                random); // Pass the caller's random stream to Add.

            Assert.InRange( // Check that the measured value satisfies the fixture's permitted interval.
                archive.Count, // Use archive's count as an input to InRange.
                1, // Use this fixed numeric input at argument 2 of InRange.
                archive.Capacity); // Use archive's capacity as an input to InRange.
        } // Finish the current indexed update before advancing i.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            4, // Supply the expected value from the fixture's contract.
            archive.Count); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AdaptiveReferences_ContainCanonicalDois() // Verify the scenario for adaptive references contain canonical dois.
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "10.1109/TEVC.2006.872133", // Supply the expected value from the fixture's contract.
            DeAdaptiveReferences.BrestEtAl2006.Doi); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "10.1109/TEVC.2009.2014613", // Supply the expected value from the fixture's contract.
            DeAdaptiveReferences.ZhangSanderson2009.Doi); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "10.1109/CEC.2013.6557555", // Supply the expected value from the fixture's contract.
            DeAdaptiveReferences.TanabeFukunaga2013.Doi); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "10.1109/CEC.2014.6900380", // Supply the expected value from the fixture's contract.
            DeAdaptiveReferences.TanabeFukunaga2014.Doi); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for DeAdaptiveArchitectureTests.