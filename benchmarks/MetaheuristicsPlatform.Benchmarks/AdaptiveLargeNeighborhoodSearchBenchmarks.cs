using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.AdaptiveLargeNeighborhoodSearch; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.LargeNeighborhoodSearch; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.Neighborhood; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.

[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class AdaptiveLargeNeighborhoodSearchBenchmarks // Keep the benchmark operation with the reusable inputs that define its workload.
{ // Keep scenario setup and checks for AdaptiveLargeNeighborhoodSearchBenchmarks together.
    private readonly AdaptiveLargeNeighborhoodSearchOptimizer<int,int> _optimizer = // Retain the fixture's optimizer for use across its operations.
        new( // Construct the value used for optimizer before invoking its consumers.
            new ConstantInitial(), // Construct the value consumed as input 1 to the enclosing constructor.
            new[] // Build the sequence from the typed elements supplied below.
            { // List the values in the order expected by the receiving operation.
                new AdaptiveLargeNeighborhoodDestroyOperator<int,int>( // Set entry 0 in the ordered data supplied by this initializer.
                    "destroy-a", // Supply this fixed value at argument 1 of AdaptiveLargeNeighborhoodDestroyOperator<int,int>.
                    new SyntheticDestroy(0)), // Construct the value consumed as input 2 to AdaptiveLargeNeighborhoodDestroyOperator<int,int>.
                new AdaptiveLargeNeighborhoodDestroyOperator<int,int>( // Set entry 1 in the ordered data supplied by this initializer.
                    "destroy-b", // Supply this fixed value at argument 1 of AdaptiveLargeNeighborhoodDestroyOperator<int,int>.
                    new SyntheticDestroy(2)) // Construct the value consumed as input 2 to AdaptiveLargeNeighborhoodDestroyOperator<int,int>.
            }, // Complete the ordered fixture data before the next operation.
            new[] // Build the sequence from the typed elements supplied below.
            { // List the values in the order expected by the receiving operation.
                new AdaptiveLargeNeighborhoodRepairOperator<int,int>( // Set entry 0 in the ordered data supplied by this initializer.
                    "repair-a", // Supply this fixed value at argument 1 of AdaptiveLargeNeighborhoodRepairOperator<int,int>.
                    new SyntheticRepair(0)), // Construct the value consumed as input 2 to AdaptiveLargeNeighborhoodRepairOperator<int,int>.
                new AdaptiveLargeNeighborhoodRepairOperator<int,int>( // Set entry 1 in the ordered data supplied by this initializer.
                    "repair-b", // Supply this fixed value at argument 1 of AdaptiveLargeNeighborhoodRepairOperator<int,int>.
                    new SyntheticRepair(1)) // Construct the value consumed as input 2 to AdaptiveLargeNeighborhoodRepairOperator<int,int>.
            }, // Complete the ordered fixture data before the next operation.
            EqualityComparer<int>.Default); // Read the default value for the enclosing constructor.

    private readonly AdaptiveLargeNeighborhoodSearchParameters _parameters = // Retain the fixture's parameters for use across its operations.
        new() // Construct the value that holds the method-specific settings.
        { // Supply the configuration values before the constructed object is used.
            DestructionSize = 16, // Set the constructed object's destruction size before using it.
            MaximumIterations = 500, // Bound the number of search updates this fixture can run.
            SegmentLength = 50, // Set the constructed object's segment length before using it.
            InitialTemperature = 25.0, // Set the constructed object's initial temperature before using it.
            CoolingRate = 0.995 // Set the constructed object's cooling rate before using it.
        }; // Keep the completed fixture settings together as one input.

    [Benchmark] // Include this operation in the benchmark workload.
    public double AdaptiveLargeNeighborhoodSearch() => // Expose the result of adaptive large neighborhood search through the double contract.
        _optimizer.Optimize( // Run the configured optimizer against the supplied problem.
            new SyntheticProblem(), // Construct the value consumed as input 1 to Optimize.
            _parameters, // Pass the method-specific settings to Optimize.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(501), // Construct the value consumed as input 4 to Optimize.
            new OptimizationOptions { Seed = 123456UL }).BestFitness; // Use a fixed input stream and return the final best objective as the benchmark result.

    private sealed class SyntheticProblem : IOptimizationProblem<int> // Provide the IOptimizationProblem<int> contract through SyntheticProblem.
    { // Keep scenario setup and checks for SyntheticProblem together.
        public OptimizationSense Sense => // Expose the sense through this member.
            OptimizationSense.Minimize; // Resolve the value returned as the sense.

        public double Evaluate(int solution) => // Score the fixture's integer representation through its objective contract.
            Math.Abs(solution); // Use the magnitude so the sign does not affect this quantity.
    } // End the fixture scope for SyntheticProblem.

    private sealed class ConstantInitial : // Keep the fixture inputs and operations supplied by ConstantInitial together.
        INeighborhoodSearchInitialSolutionGenerator<int> // Provide the INeighborhoodSearchInitialSolutionGenerator<int> contract through this implementation.
    { // Keep scenario setup and checks for ConstantInitial together.
        public int Create( // Construct the  consumed by the caller.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            1000; // Produce the result of Create from this expression.
    } // End the fixture scope for ConstantInitial.

    private sealed class SyntheticDestroy : // Keep the fixture inputs and operations supplied by SyntheticDestroy together.
        ILargeNeighborhoodDestroyOperator<int,int> // Provide the ILargeNeighborhoodDestroyOperator<int,int> contract through this implementation.
    { // Keep scenario setup and checks for SyntheticDestroy together.
        private readonly int _bias; // Retain the fixture's bias for use across its operations.

        public SyntheticDestroy(int bias) // Initialize a SyntheticDestroy with the state supplied by its caller.
        { // Establish the initial state of SyntheticDestroy.
            _bias = bias; // Set the bias for later work on this path.
        } // Complete SyntheticDestroy construction after its initialization steps.

        public int Destroy( // Apply the fixture's destruction operation and return the information removed.
            ref int partialSolution, // Permit the fixture to mutate the partial integer candidate during construction.
            int destructionSize, // Use the caller's destruction size to scope this operation.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Prepare the local state needed to produce the result of Destroy.
            int removed = // Keep the removed local to the operation that uses it below.
                destructionSize + // Include the destruction size in the accumulated sum.
                _bias + // Include the bias in the accumulated sum.
                random.NextInt32(0, 5); // Draw an integer from the current random source.

            partialSolution -= removed; // Remove this contribution from the partial solution.
            return removed; // Pass the resulting removed back to the caller.
        } // End Destroy after resolving its result or failure path.
    } // End the fixture scope for SyntheticDestroy.

    private sealed class SyntheticRepair : // Keep the fixture inputs and operations supplied by SyntheticRepair together.
        ILargeNeighborhoodRepairOperator<int,int> // Provide the ILargeNeighborhoodRepairOperator<int,int> contract through this implementation.
    { // Keep scenario setup and checks for SyntheticRepair together.
        private readonly int _bias; // Retain the fixture's bias for use across its operations.

        public SyntheticRepair(int bias) // Initialize a SyntheticRepair with the state supplied by its caller.
        { // Establish the initial state of SyntheticRepair.
            _bias = bias; // Set the bias for later work on this path.
        } // Complete SyntheticRepair construction after its initialization steps.

        public void Repair( // Apply the fixture repair that enforces the representation's required state.
            ref int partialSolution, // Permit the fixture to mutate the partial integer candidate during construction.
            in int removedComponents, // Receive the removed components through the int contract.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Apply the proposed operation to the supplied candidate or state.
            partialSolution += // Accumulate this contribution in the partial solution.
                removedComponents - // Use the removed components as the starting value of the difference.
                1 - // Subtract this value from the first term.
                _bias - // Subtract the bias from the first term.
                random.NextInt32(0, 2); // Draw an integer from the current random source.
        } // End the update before the surrounding search consumes the resulting state.
    } // End the fixture scope for SyntheticRepair.
} // End the fixture scope for AdaptiveLargeNeighborhoodSearchBenchmarks.
