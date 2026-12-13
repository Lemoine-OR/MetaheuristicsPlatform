using MetaheuristicsPlatform.Algorithms.AdaptiveLargeNeighborhoodSearch; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.LargeNeighborhoodSearch; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class AdvancedAdaptiveLargeNeighborhoodSearchTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for AdvancedAdaptiveLargeNeighborhoodSearchTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void PairCoupledSegmentedRouletteLearnsJointPairWeight() // Verify the scenario for pair coupled segmented roulette learns joint pair weight.
    { // Set up the input and exercise the contract under test.
        var parameters = // Collect the settings used to define this fixture's search behavior.
            new AdaptiveLargeNeighborhoodSearchParameters // Construct the value used for the method-specific settings before invoking its consumers.
            { // Supply the configuration values before the constructed object is used.
                SegmentLength = 1, // Set the constructed object's segment length before using it.
                ReactionFactor = 1.0, // Set the constructed object's reaction factor before using it.
                InitialOperatorWeight = 1.0 // Set the constructed object's initial operator weight before using it.
            }; // Keep the completed fixture settings together as one input.

        IAdaptiveLargeNeighborhoodOperatorSelectionSession session = // Keep the session local to the operation that uses it below.
            new PairCoupledSegmentedRouletteOperatorSelectionStrategy() // Use the result of CreateSession as the session for subsequent work.
                .CreateSession( // Read or invoke the create session member on the value produced above.
                    2, // Use this fixed numeric input at argument 1 of CreateSession.
                    2, // Use this fixed numeric input at argument 2 of CreateSession.
                    parameters); // Use the method-specific settings when building the requested state or component.

        var firstRandom = // Keep the first random local to the operation that uses it below.
            new SequenceRandomSource( // Construct the value used for first random before invoking its consumers.
                doubles: new[] { 0.0 }); // Set the doubles input explicitly for SequenceRandomSource.

        AdaptiveLargeNeighborhoodOperatorSelection first = // Keep the first local to the operation that uses it below.
            session.Select( // Compute first from the inputs supplied in the following call.
                firstRandom, // Carry the computed first random into Select.
                1); // Use this fixed numeric input at argument 2 of Select.

        Assert.Equal(0, first.DestroyIndex); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0, first.RepairIndex); // Compare the observed result with the fixture's expectation.

        session.RecordOutcome( // Run RecordOutcome at this point so subsequent work observes the recorded state.
            in first, // Pass first by read-only reference to RecordOutcome.
            20.0); // Use this fixed numeric input at argument 2 of RecordOutcome.

        session.CompleteIteration(1); // Perform the complete iteration operation before continuing with this path.

        var secondRandom = // Keep the second random local to the operation that uses it below.
            new SequenceRandomSource( // Construct the value used for second random before invoking its consumers.
                doubles: new[] { 0.5 }); // Set the doubles input explicitly for SequenceRandomSource.

        AdaptiveLargeNeighborhoodOperatorSelection second = // Keep the second local to the operation that uses it below.
            session.Select( // Compute second from the inputs supplied in the following call.
                secondRandom, // Carry the computed second random into Select.
                2); // Use this fixed numeric input at argument 2 of Select.

        Assert.Equal(0, second.DestroyIndex); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0, second.RepairIndex); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1, session.SegmentUpdateCount); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AlphaUcbExploresAllPairsBeforeExploitation() // Verify the scenario for alpha ucb explores all pairs before exploitation.
    { // Set up the input and exercise the contract under test.
        var strategy = // Keep the strategy local to the operation that uses it below.
            new AlphaUcbOperatorPairSelectionStrategy( // Construct the value used for strategy before invoking its consumers.
                alpha: 0.05, // Set the alpha input explicitly for AlphaUcbOperatorPairSelectionStrategy.
                initialAverageReward: 1.0); // Set the initial average reward input explicitly for AlphaUcbOperatorPairSelectionStrategy.

        IAdaptiveLargeNeighborhoodOperatorSelectionSession session = // Keep the session local to the operation that uses it below.
            strategy.CreateSession( // Compute session from the inputs supplied in the following call.
                2, // Use this fixed numeric input at argument 1 of CreateSession.
                2, // Use this fixed numeric input at argument 2 of CreateSession.
                new AdaptiveLargeNeighborhoodSearchParameters()); // Construct the value consumed as input 3 to CreateSession.

        var random = // Keep the random local to the operation that uses it below.
            new SequenceRandomSource( // Construct the value used for the caller's random stream before invoking its consumers.
                ints: new[] { 0, 0, 0, 0 }); // Set the ints input explicitly for SequenceRandomSource.

        var seen = // Keep the seen local to the operation that uses it below.
            new HashSet<(int Destroy,int Repair)>(); // Construct the value used for seen before invoking its consumers.

        for (int iteration = 1; iteration <= 4; iteration++) // Process the indexed range using iteration to select the current entry.
        { // Process the current item selected by the iteration index.
            AdaptiveLargeNeighborhoodOperatorSelection selection = // Keep the selection local to the operation that uses it below.
                session.Select( // Compute selection from the inputs supplied in the following call.
                    random, // Continue sampling from the stream supplied by the caller.
                    iteration); // Use the current iteration index when determining the next selection.

            seen.Add( // Retain the supplied entry in the destination collection.
                (selection.DestroyIndex, selection.RepairIndex)); // Apply Add at this point before continuing.

            double reward = // Keep the reward local to the operation that uses it below.
                selection.DestroyIndex == 0 && // Resolve reward using the condition that selects the appropriate value.
                selection.RepairIndex == 0 // Supply this fixed value in the condition or expression above.
                    ? 20.0 // Use this value when the preceding condition holds.
                    : 0.0; // Use this alternative when the preceding condition fails.

            session.RecordOutcome( // Run RecordOutcome at this point so subsequent work observes the recorded state.
                in selection, // Pass selection by read-only reference to RecordOutcome.
                reward); // Supply reward as input 2 to RecordOutcome.

            session.CompleteIteration( // Perform the complete iteration operation before continuing with this path.
                iteration); // Carry the current iteration index across the search step boundary.
        } // Finish the current indexed update before advancing iteration.

        Assert.Equal(4, seen.Count); // Compare the observed result with the fixture's expectation.

        AdaptiveLargeNeighborhoodOperatorSelection exploit = // Keep the exploit local to the operation that uses it below.
            session.Select( // Compute exploit from the inputs supplied in the following call.
                random, // Continue sampling from the stream supplied by the caller.
                5); // Use this fixed numeric input at argument 2 of Select.

        Assert.Equal(0, exploit.DestroyIndex); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0, exploit.RepairIndex); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0, session.SegmentUpdateCount); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ThresholdAdapterUsesTrajectoryAcceptanceWithoutRandomDraw() // Verify the scenario for threshold adapter uses trajectory acceptance without random draw.
    { // Set up the input and exercise the contract under test.
        ILargeNeighborhoodAcceptancePolicy acceptance = // Keep the acceptance local to the operation that uses it below.
            AdvancedAdaptiveLargeNeighborhoodAcceptance.Threshold( // Compute acceptance from the inputs supplied in the following call.
                2.0); // Use this fixed numeric input at argument 1 of Threshold.

        var random = // Keep the random local to the operation that uses it below.
            new SequenceRandomSource(); // Construct the value used for the caller's random stream before invoking its consumers.

        var accepted = // Keep the accepted local to the operation that uses it below.
            new LargeNeighborhoodAcceptanceContext( // Construct the value used for accepted before invoking its consumers.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                1, // Supply this fixed value at argument 2 of LargeNeighborhoodAcceptanceContext.
                10.0, // Supply this fixed value at argument 3 of LargeNeighborhoodAcceptanceContext.
                11.5, // Supply this fixed value at argument 4 of LargeNeighborhoodAcceptanceContext.
                9.0); // Supply this fixed value at argument 5 of LargeNeighborhoodAcceptanceContext.

        var rejected = // Keep the rejected local to the operation that uses it below.
            new LargeNeighborhoodAcceptanceContext( // Construct the value used for rejected before invoking its consumers.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                2, // Supply this fixed value at argument 2 of LargeNeighborhoodAcceptanceContext.
                10.0, // Supply this fixed value at argument 3 of LargeNeighborhoodAcceptanceContext.
                13.0, // Supply this fixed value at argument 4 of LargeNeighborhoodAcceptanceContext.
                9.0); // Supply this fixed value at argument 5 of LargeNeighborhoodAcceptanceContext.

        Assert.True( // Require the predicate below to hold for the resulting state.
            acceptance.ShouldAccept( // Use the value computed by ShouldAccept as an input to True.
                in accepted, // Pass accepted by read-only reference to ShouldAccept.
                random)); // Pass the caller's random stream to ShouldAccept.

        Assert.False( // Require the scenario's rejection or negative predicate to hold.
            acceptance.ShouldAccept( // Use the value computed by ShouldAccept as an input to False.
                in rejected, // Pass rejected by read-only reference to ShouldAccept.
                random)); // Pass the caller's random stream to ShouldAccept.

        Assert.Equal(0, random.NextDoubleCalls); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void RecordToRecordAdapterUsesBestRecordDeviation() // Verify the scenario for record to record adapter uses best record deviation.
    { // Set up the input and exercise the contract under test.
        ILargeNeighborhoodAcceptancePolicy acceptance = // Keep the acceptance local to the operation that uses it below.
            AdvancedAdaptiveLargeNeighborhoodAcceptance.RecordToRecordTravel( // Compute acceptance from the inputs supplied in the following call.
                2.0); // Use this fixed numeric input at argument 1 of RecordToRecordTravel.

        var random = // Keep the random local to the operation that uses it below.
            new SequenceRandomSource(); // Construct the value used for the caller's random stream before invoking its consumers.

        var accepted = // Keep the accepted local to the operation that uses it below.
            new LargeNeighborhoodAcceptanceContext( // Construct the value used for accepted before invoking its consumers.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                1, // Supply this fixed value at argument 2 of LargeNeighborhoodAcceptanceContext.
                10.0, // Supply this fixed value at argument 3 of LargeNeighborhoodAcceptanceContext.
                11.0, // Supply this fixed value at argument 4 of LargeNeighborhoodAcceptanceContext.
                9.0); // Supply this fixed value at argument 5 of LargeNeighborhoodAcceptanceContext.

        var rejected = // Keep the rejected local to the operation that uses it below.
            new LargeNeighborhoodAcceptanceContext( // Construct the value used for rejected before invoking its consumers.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                2, // Supply this fixed value at argument 2 of LargeNeighborhoodAcceptanceContext.
                10.0, // Supply this fixed value at argument 3 of LargeNeighborhoodAcceptanceContext.
                12.0, // Supply this fixed value at argument 4 of LargeNeighborhoodAcceptanceContext.
                9.0); // Supply this fixed value at argument 5 of LargeNeighborhoodAcceptanceContext.

        Assert.True( // Require the predicate below to hold for the resulting state.
            acceptance.ShouldAccept( // Use the value computed by ShouldAccept as an input to True.
                in accepted, // Pass accepted by read-only reference to ShouldAccept.
                random)); // Pass the caller's random stream to ShouldAccept.

        Assert.False( // Require the scenario's rejection or negative predicate to hold.
            acceptance.ShouldAccept( // Use the value computed by ShouldAccept as an input to False.
                in rejected, // Pass rejected by read-only reference to ShouldAccept.
                random)); // Pass the caller's random stream to ShouldAccept.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AlphaUcbParameterGuardsAreStrict() // Verify the scenario for alpha ucb parameter guards are strict.
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new AlphaUcbOperatorPairSelectionStrategy(alpha: -0.01)); // Defer the invalid call until the assertion can observe its exception.

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new AlphaUcbOperatorPairSelectionStrategy(alpha: 1.01)); // Defer the invalid call until the assertion can observe its exception.

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new AlphaUcbOperatorPairSelectionStrategy( // Defer the invalid call until the assertion can observe its exception.
                alpha: 0.05, // Set the alpha input explicitly for AlphaUcbOperatorPairSelectionStrategy.
                initialAverageReward: -1.0)); // Set the initial average reward input explicitly for AlphaUcbOperatorPairSelectionStrategy.
    } // End the scenario after all assertions have been evaluated.

    private sealed class SequenceRandomSource : // Keep the fixture inputs and operations supplied by SequenceRandomSource together.
        IRandomSource // Provide the IRandomSource contract through this implementation.
    { // Keep scenario setup and checks for SequenceRandomSource together.
        private readonly Queue<double> _doubles; // Retain the fixture's doubles for use across its operations.
        private readonly Queue<int> _ints; // Retain the fixture's ints for use across its operations.

        public SequenceRandomSource( // Initialize a SequenceRandomSource with the state supplied by its caller.
            IEnumerable<double>? doubles = null, // Receive the doubles through the IEnumerable<double>? contract.
            IEnumerable<int>? ints = null) // Receive the ints through the IEnumerable<int>? contract.
        { // Establish the initial state of SequenceRandomSource.
            _doubles = // Set the doubles for later work on this path.
                new Queue<double>( // Use this value for the doubles update.
                    doubles ?? Array.Empty<double>()); // Store the updated value for later work in this operation.

            _ints = // Set the ints for later work on this path.
                new Queue<int>( // Use this value for the ints update.
                    ints ?? Array.Empty<int>()); // Store the updated value for later work in this operation.
        } // Complete SequenceRandomSource construction after its initialization steps.

        public ulong Seed => // Expose the seed through this member.
            0UL; // Resolve the value returned as the seed.

        public int NextDoubleCalls { get; private set; } // Expose the next double calls through this member.

        public ulong NextUInt64() => // Expose the result of next uint64 through the ulong contract.
            0UL; // Produce the result of NextUInt64 from this expression.

        public double NextDouble() // Supply controlled floating-point draws for the scenario.
        { // Prepare the local state needed to produce the result of NextDouble.
            NextDoubleCalls++; // Advance the next double calls after processing the current value.

            return // Choose the caller-visible result according to the condition below.
                _doubles.Count > 0 // Compute the value returned to the caller at this exit point.
                    ? _doubles.Dequeue() // Use this value when the preceding condition holds.
                    : 0.0; // Use this alternative when the preceding condition fails.
        } // End NextDouble after resolving its result or failure path.

        public int NextInt32( // Implement the integer draw contract used by the controlled random fixture.
            int exclusiveMax) // Receive the exclusive max through the int contract.
        { // Prepare the local state needed to produce the result of NextInt32.
            if (exclusiveMax <= 0) // Reject the invalid input or state before the remaining operation can use it.
                throw new ArgumentOutOfRangeException(nameof(exclusiveMax)); // Stop this path and report the exception instead of returning a partial result.

            int value = // Keep the value local to the operation that uses it below.
                _ints.Count > 0 // Resolve value using the condition that selects the appropriate value.
                    ? _ints.Dequeue() // Use this value when the preceding condition holds.
                    : 0; // Use this alternative when the preceding condition fails.

            return // Return the result of this expression to the caller.
                Math.Abs(value) % // Use the magnitude so the sign does not affect this quantity.
                exclusiveMax; // Use this divisor to determine the remainder.
        } // End NextInt32 after resolving its result or failure path.

        public int NextInt32( // Implement the integer draw contract used by the controlled random fixture.
            int inclusiveMin, // Receive the inclusive min through the int contract.
            int exclusiveMax) // Receive the exclusive max through the int contract.
        { // Prepare the local state needed to produce the result of NextInt32.
            if (inclusiveMin >= exclusiveMax) // Reject the invalid input or state before the remaining operation can use it.
                throw new ArgumentOutOfRangeException(nameof(exclusiveMax)); // Stop this path and report the exception instead of returning a partial result.

            return // Return the computed value without retaining local intermediate state.
                inclusiveMin + // Include the inclusive min in the accumulated sum.
                NextInt32( // Draw an integer from the current random source.
                    exclusiveMax - inclusiveMin); // Set the exclusive upper endpoint of the integer draw.
        } // End NextInt32 after resolving its result or failure path.

        public void Fill( // Perform fill using the supplied inputs.
            Span<byte> buffer) // Use the search workspace supplied by the caller.
        { // Limit intermediate state for Fill to the current operation.
            buffer.Clear(); // Discard the previous contents before this storage is reused.
        } // Return control to the caller after Fill completes.
    } // End the fixture scope for SequenceRandomSource.
} // End the fixture scope for AdvancedAdaptiveLargeNeighborhoodSearchTests.
