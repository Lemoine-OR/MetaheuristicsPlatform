using MetaheuristicsPlatform.Algorithms.AdaptiveLargeNeighborhoodSearch; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.LargeNeighborhoodSearch; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class AdvancedAdaptiveLargeNeighborhoodSearchTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for AdvancedAdaptiveLargeNeighborhoodSearchTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void PairCoupledSegmentedRouletteLearnsJointPairWeight()
    { // Set up the input and exercise the contract under test.
        var parameters = // Collect the settings used to define this fixture's search behavior.
            new AdaptiveLargeNeighborhoodSearchParameters // Construct the value used for the method-specific settings before invoking its consumers.
            { // Supply the configuration values before the constructed object is used.
                SegmentLength = 1, // Set the constructed object's segment length before using it.
                ReactionFactor = 1.0, // Set the constructed object's reaction factor before using it.
                InitialOperatorWeight = 1.0 // Set the constructed object's initial operator weight before using it.
            }; // Keep the completed fixture settings together as one input.

        IAdaptiveLargeNeighborhoodOperatorSelectionSession session =
            new PairCoupledSegmentedRouletteOperatorSelectionStrategy()
                .CreateSession(
                    2,
                    2,
                    parameters); // Use the method-specific settings when building the requested state or component.

        var firstRandom =
            new SequenceRandomSource( // Construct the value used for first random before invoking its consumers.
                doubles: new[] { 0.0 }); // Set the doubles input explicitly for SequenceRandomSource.

        AdaptiveLargeNeighborhoodOperatorSelection first =
            session.Select( // Compute first from the inputs supplied in the following call.
                firstRandom, // Carry the computed first random into Select.
                1);

        Assert.Equal(0, first.DestroyIndex);
        Assert.Equal(0, first.RepairIndex);

        session.RecordOutcome(
            in first, // Pass first by read-only reference to RecordOutcome.
            20.0);

        session.CompleteIteration(1);

        var secondRandom =
            new SequenceRandomSource( // Construct the value used for second random before invoking its consumers.
                doubles: new[] { 0.5 }); // Set the doubles input explicitly for SequenceRandomSource.

        AdaptiveLargeNeighborhoodOperatorSelection second =
            session.Select( // Compute second from the inputs supplied in the following call.
                secondRandom, // Carry the computed second random into Select.
                2);

        Assert.Equal(0, second.DestroyIndex);
        Assert.Equal(0, second.RepairIndex);
        Assert.Equal(1, session.SegmentUpdateCount);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AlphaUcbExploresAllPairsBeforeExploitation()
    { // Set up the input and exercise the contract under test.
        var strategy =
            new AlphaUcbOperatorPairSelectionStrategy( // Construct the value used for strategy before invoking its consumers.
                alpha: 0.05, // Set the alpha input explicitly for AlphaUcbOperatorPairSelectionStrategy.
                initialAverageReward: 1.0); // Set the initial average reward input explicitly for AlphaUcbOperatorPairSelectionStrategy.

        IAdaptiveLargeNeighborhoodOperatorSelectionSession session =
            strategy.CreateSession( // Compute session from the inputs supplied in the following call.
                2,
                2,
                new AdaptiveLargeNeighborhoodSearchParameters());

        var random =
            new SequenceRandomSource( // Construct the value used for the caller's random stream before invoking its consumers.
                ints: new[] { 0, 0, 0, 0 }); // Set the ints input explicitly for SequenceRandomSource.

        var seen =
            new HashSet<(int Destroy,int Repair)>(); // Construct the value used for seen before invoking its consumers.

        for (int iteration = 1; iteration <= 4; iteration++)
        { // Process the current item selected by the iteration index.
            AdaptiveLargeNeighborhoodOperatorSelection selection =
                session.Select( // Compute selection from the inputs supplied in the following call.
                    random, // Continue sampling from the stream supplied by the caller.
                    iteration); // Use the current iteration index when determining the next selection.

            seen.Add(
                (selection.DestroyIndex, selection.RepairIndex));

            double reward =
                selection.DestroyIndex == 0 && // Resolve reward using the condition that selects the appropriate value.
                selection.RepairIndex == 0
                    ? 20.0
                    : 0.0;

            session.RecordOutcome(
                in selection, // Pass selection by read-only reference to RecordOutcome.
                reward);

            session.CompleteIteration(
                iteration); // Carry the current iteration index across the search step boundary.
        } // Finish the current indexed update before advancing iteration.

        Assert.Equal(4, seen.Count);

        AdaptiveLargeNeighborhoodOperatorSelection exploit =
            session.Select( // Compute exploit from the inputs supplied in the following call.
                random, // Continue sampling from the stream supplied by the caller.
                5);

        Assert.Equal(0, exploit.DestroyIndex);
        Assert.Equal(0, exploit.RepairIndex);
        Assert.Equal(0, session.SegmentUpdateCount);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ThresholdAdapterUsesTrajectoryAcceptanceWithoutRandomDraw()
    { // Set up the input and exercise the contract under test.
        ILargeNeighborhoodAcceptancePolicy acceptance =
            AdvancedAdaptiveLargeNeighborhoodAcceptance.Threshold( // Compute acceptance from the inputs supplied in the following call.
                2.0);

        var random =
            new SequenceRandomSource(); // Construct the value used for the caller's random stream before invoking its consumers.

        var accepted =
            new LargeNeighborhoodAcceptanceContext( // Construct the value used for accepted before invoking its consumers.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                1,
                10.0,
                11.5,
                9.0);

        var rejected =
            new LargeNeighborhoodAcceptanceContext( // Construct the value used for rejected before invoking its consumers.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                2,
                10.0,
                13.0,
                9.0);

        Assert.True( // Require the predicate below to hold for the resulting state.
            acceptance.ShouldAccept(
                in accepted, // Pass accepted by read-only reference to ShouldAccept.
                random)); // Pass the caller's random stream to ShouldAccept.

        Assert.False( // Require the scenario's rejection or negative predicate to hold.
            acceptance.ShouldAccept(
                in rejected, // Pass rejected by read-only reference to ShouldAccept.
                random)); // Pass the caller's random stream to ShouldAccept.

        Assert.Equal(0, random.NextDoubleCalls);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void RecordToRecordAdapterUsesBestRecordDeviation()
    { // Set up the input and exercise the contract under test.
        ILargeNeighborhoodAcceptancePolicy acceptance =
            AdvancedAdaptiveLargeNeighborhoodAcceptance.RecordToRecordTravel( // Compute acceptance from the inputs supplied in the following call.
                2.0);

        var random =
            new SequenceRandomSource(); // Construct the value used for the caller's random stream before invoking its consumers.

        var accepted =
            new LargeNeighborhoodAcceptanceContext( // Construct the value used for accepted before invoking its consumers.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                1,
                10.0,
                11.0,
                9.0);

        var rejected =
            new LargeNeighborhoodAcceptanceContext( // Construct the value used for rejected before invoking its consumers.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                2,
                10.0,
                12.0,
                9.0);

        Assert.True( // Require the predicate below to hold for the resulting state.
            acceptance.ShouldAccept(
                in accepted, // Pass accepted by read-only reference to ShouldAccept.
                random)); // Pass the caller's random stream to ShouldAccept.

        Assert.False( // Require the scenario's rejection or negative predicate to hold.
            acceptance.ShouldAccept(
                in rejected, // Pass rejected by read-only reference to ShouldAccept.
                random)); // Pass the caller's random stream to ShouldAccept.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AlphaUcbParameterGuardsAreStrict()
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

    private sealed class SequenceRandomSource :
        IRandomSource
    { // Keep scenario setup and checks for SequenceRandomSource together.
        private readonly Queue<double> _doubles;
        private readonly Queue<int> _ints;

        public SequenceRandomSource(
            IEnumerable<double>? doubles = null,
            IEnumerable<int>? ints = null)
        { // Establish the initial state of SequenceRandomSource.
            _doubles =
                new Queue<double>(
                    doubles ?? Array.Empty<double>());

            _ints =
                new Queue<int>(
                    ints ?? Array.Empty<int>());
        } // Complete SequenceRandomSource construction after its initialization steps.

        public ulong Seed =>
            0UL;

        public int NextDoubleCalls { get; private set; }

        public ulong NextUInt64() =>
            0UL;

        public double NextDouble()
        { // Prepare the local state needed to produce the result of NextDouble.
            NextDoubleCalls++;

            return // Choose the caller-visible result according to the condition below.
                _doubles.Count > 0
                    ? _doubles.Dequeue()
                    : 0.0;
        } // End NextDouble after resolving its result or failure path.

        public int NextInt32(
            int exclusiveMax)
        { // Prepare the local state needed to produce the result of NextInt32.
            if (exclusiveMax <= 0)
                throw new ArgumentOutOfRangeException(nameof(exclusiveMax));

            int value =
                _ints.Count > 0 // Resolve value using the condition that selects the appropriate value.
                    ? _ints.Dequeue()
                    : 0;

            return
                Math.Abs(value) %
                exclusiveMax;
        } // End NextInt32 after resolving its result or failure path.

        public int NextInt32(
            int inclusiveMin,
            int exclusiveMax)
        { // Prepare the local state needed to produce the result of NextInt32.
            if (inclusiveMin >= exclusiveMax)
                throw new ArgumentOutOfRangeException(nameof(exclusiveMax));

            return
                inclusiveMin +
                NextInt32(
                    exclusiveMax - inclusiveMin); // Set the exclusive upper endpoint of the integer draw.
        } // End NextInt32 after resolving its result or failure path.

        public void Fill(
            Span<byte> buffer) // Use the search workspace supplied by the caller.
        { // Limit intermediate state for Fill to the current operation.
            buffer.Clear();
        } // Return control to the caller after Fill completes.
    } // End the fixture scope for SequenceRandomSource.
} // End the fixture scope for AdvancedAdaptiveLargeNeighborhoodSearchTests.
