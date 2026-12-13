using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.AdaptiveLargeNeighborhoodSearch; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.

[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class AdvancedAdaptiveLargeNeighborhoodSearchBenchmarks // Keep the benchmark operation with the reusable inputs that define its workload.
{ // Keep scenario setup and checks for AdvancedAdaptiveLargeNeighborhoodSearchBenchmarks together.
    private readonly AdaptiveLargeNeighborhoodSearchParameters _parameters =
        new() // Construct the value that holds the method-specific settings.
        { // Supply the configuration values before the constructed object is used.
            SegmentLength = 100,
            ReactionFactor = 0.1,
            InitialOperatorWeight = 1.0
        }; // Keep the completed fixture settings together as one input.

    [Benchmark] // Include this operation in the benchmark workload.
    public int AlphaUcbPairSelection()
    { // Enter the measured operation after fixture setup.
        IAdaptiveLargeNeighborhoodOperatorSelectionSession session =
            new AlphaUcbOperatorPairSelectionStrategy(
                alpha: 0.05)
                .CreateSession(
                    8,
                    6,
                    _parameters); // Use the method-specific settings when building the requested state or component.

        var random =
            new Xoshiro256StarStarRandomSource(
                123456UL);

        int checksum =
            0;

        for (int iteration = 1; iteration <= 1000; iteration++)
        { // Process the current item selected by the iteration index.
            AdaptiveLargeNeighborhoodOperatorSelection selection =
                session.Select(
                    random, // Continue sampling from the stream supplied by the caller.
                    iteration); // Use the current iteration index when determining the next selection.

            checksum +=
                selection.DestroyIndex +
                selection.RepairIndex;

            session.RecordOutcome(
                in selection,
                (iteration % 17) + 1.0);

            session.CompleteIteration(
                iteration); // Carry the current iteration index across the search step boundary.
        } // Finish the current indexed update before advancing iteration.

        return checksum;
    } // Finish the measurement workload after returning its observable result.

    [Benchmark] // Include this operation in the benchmark workload.
    public int PairCoupledSegmentedRouletteSelection()
    { // Enter the measured operation after fixture setup.
        IAdaptiveLargeNeighborhoodOperatorSelectionSession session =
            new PairCoupledSegmentedRouletteOperatorSelectionStrategy()
                .CreateSession(
                    8,
                    6,
                    _parameters); // Use the method-specific settings when building the requested state or component.

        var random =
            new Xoshiro256StarStarRandomSource(
                123456UL);

        int checksum =
            0;

        for (int iteration = 1; iteration <= 1000; iteration++)
        { // Process the current item selected by the iteration index.
            AdaptiveLargeNeighborhoodOperatorSelection selection =
                session.Select(
                    random, // Continue sampling from the stream supplied by the caller.
                    iteration); // Use the current iteration index when determining the next selection.

            checksum +=
                selection.DestroyIndex +
                selection.RepairIndex;

            session.RecordOutcome(
                in selection,
                (iteration % 17) + 1.0);

            session.CompleteIteration(
                iteration); // Carry the current iteration index across the search step boundary.
        } // Finish the current indexed update before advancing iteration.

        return checksum;
    } // Finish the measurement workload after returning its observable result.
} // End the fixture scope for AdvancedAdaptiveLargeNeighborhoodSearchBenchmarks.
