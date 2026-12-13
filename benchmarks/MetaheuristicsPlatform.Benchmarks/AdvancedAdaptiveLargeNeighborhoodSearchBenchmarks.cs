using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.AdaptiveLargeNeighborhoodSearch; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.

[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class AdvancedAdaptiveLargeNeighborhoodSearchBenchmarks // Keep the benchmark operation with the reusable inputs that define its workload.
{ // Keep scenario setup and checks for AdvancedAdaptiveLargeNeighborhoodSearchBenchmarks together.
    private readonly AdaptiveLargeNeighborhoodSearchParameters _parameters = // Retain the fixture's parameters for use across its operations.
        new() // Construct the value that holds the method-specific settings.
        { // Supply the configuration values before the constructed object is used.
            SegmentLength = 100, // Set the constructed object's segment length before using it.
            ReactionFactor = 0.1, // Set the constructed object's reaction factor before using it.
            InitialOperatorWeight = 1.0 // Set the constructed object's initial operator weight before using it.
        }; // Keep the completed fixture settings together as one input.

    [Benchmark] // Include this operation in the benchmark workload.
    public int AlphaUcbPairSelection() // Expose the result of alpha ucb pair selection through the int contract.
    { // Enter the measured operation after fixture setup.
        IAdaptiveLargeNeighborhoodOperatorSelectionSession session = // Keep the session local to the operation that uses it below.
            new AlphaUcbOperatorPairSelectionStrategy( // Compute session from the inputs supplied in the following call.
                alpha: 0.05) // Set the alpha input explicitly for AlphaUcbOperatorPairSelectionStrategy.
                .CreateSession( // Read or invoke the create session member on the value produced above.
                    8, // Use this fixed numeric input at argument 1 of CreateSession.
                    6, // Use this fixed numeric input at argument 2 of CreateSession.
                    _parameters); // Use the method-specific settings when building the requested state or component.

        var random = // Keep the random local to the operation that uses it below.
            new Xoshiro256StarStarRandomSource( // Construct the value used for the caller's random stream before invoking its consumers.
                123456UL); // Supply this fixed value at argument 1 of Xoshiro256StarStarRandomSource.

        int checksum = // Keep the checksum local to the operation that uses it below.
            0; // Provide the initial value for the checksum.

        for (int iteration = 1; iteration <= 1000; iteration++) // Process the indexed range using iteration to select the current entry.
        { // Process the current item selected by the iteration index.
            AdaptiveLargeNeighborhoodOperatorSelection selection = // Keep the selection local to the operation that uses it below.
                session.Select( // Compute selection from the inputs supplied in the following call.
                    random, // Continue sampling from the stream supplied by the caller.
                    iteration); // Use the current iteration index when determining the next selection.

            checksum += // Accumulate this contribution in the checksum.
                selection.DestroyIndex + // Include this value in the accumulated sum.
                selection.RepairIndex; // Include this value in the accumulated sum.

            session.RecordOutcome( // Run RecordOutcome at this point so subsequent work observes the recorded state.
                in selection, // Pass selection by read-only reference to RecordOutcome.
                (iteration % 17) + 1.0); // Pass the sum of these contributions to RecordOutcome.

            session.CompleteIteration( // Perform the complete iteration operation before continuing with this path.
                iteration); // Carry the current iteration index across the search step boundary.
        } // Finish the current indexed update before advancing iteration.

        return checksum; // Pass the resulting checksum back to the caller.
    } // Finish the measurement workload after returning its observable result.

    [Benchmark] // Include this operation in the benchmark workload.
    public int PairCoupledSegmentedRouletteSelection() // Expose the result of pair coupled segmented roulette selection through the int contract.
    { // Enter the measured operation after fixture setup.
        IAdaptiveLargeNeighborhoodOperatorSelectionSession session = // Keep the session local to the operation that uses it below.
            new PairCoupledSegmentedRouletteOperatorSelectionStrategy() // Use the result of CreateSession as the session for subsequent work.
                .CreateSession( // Read or invoke the create session member on the value produced above.
                    8, // Use this fixed numeric input at argument 1 of CreateSession.
                    6, // Use this fixed numeric input at argument 2 of CreateSession.
                    _parameters); // Use the method-specific settings when building the requested state or component.

        var random = // Keep the random local to the operation that uses it below.
            new Xoshiro256StarStarRandomSource( // Construct the value used for the caller's random stream before invoking its consumers.
                123456UL); // Supply this fixed value at argument 1 of Xoshiro256StarStarRandomSource.

        int checksum = // Keep the checksum local to the operation that uses it below.
            0; // Provide the initial value for the checksum.

        for (int iteration = 1; iteration <= 1000; iteration++) // Process the indexed range using iteration to select the current entry.
        { // Process the current item selected by the iteration index.
            AdaptiveLargeNeighborhoodOperatorSelection selection = // Keep the selection local to the operation that uses it below.
                session.Select( // Compute selection from the inputs supplied in the following call.
                    random, // Continue sampling from the stream supplied by the caller.
                    iteration); // Use the current iteration index when determining the next selection.

            checksum += // Accumulate this contribution in the checksum.
                selection.DestroyIndex + // Include this value in the accumulated sum.
                selection.RepairIndex; // Include this value in the accumulated sum.

            session.RecordOutcome( // Run RecordOutcome at this point so subsequent work observes the recorded state.
                in selection, // Pass selection by read-only reference to RecordOutcome.
                (iteration % 17) + 1.0); // Pass the sum of these contributions to RecordOutcome.

            session.CompleteIteration( // Perform the complete iteration operation before continuing with this path.
                iteration); // Carry the current iteration index across the search step boundary.
        } // Finish the current indexed update before advancing iteration.

        return checksum; // Pass the resulting checksum back to the caller.
    } // Finish the measurement workload after returning its observable result.
} // End the fixture scope for AdvancedAdaptiveLargeNeighborhoodSearchBenchmarks.
