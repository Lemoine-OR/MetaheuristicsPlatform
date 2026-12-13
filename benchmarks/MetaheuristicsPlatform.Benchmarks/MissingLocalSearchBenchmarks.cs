using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.Neighborhood; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Neighborhoods; // Use the shared neighborhood definition and candidate enumeration contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using MetaheuristicsPlatform.Trajectory.Moves; // Use the platform contracts for proposing, evaluating, and applying moves.

namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.

/// <summary>
/// Composed local search on a bounded landscape with multiple basins.
/// End-to-end cases include the optimizer, stopping and ownership used by production runs.
/// </summary>
[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class MissingLocalSearchBenchmarks // Keep the benchmark operation with the reusable inputs that define its workload.
{ // Keep scenario setup and checks for MissingLocalSearchBenchmarks together.
    private const int BasinWidth = 32; // Retain the fixture's basin width for use across its operations.
    private static readonly ImmutableSolutionCloner<int> Cloner = new(); // Retain the fixture's cloner for use across its operations.
    private static readonly OptimizationOptions Options = new() { Seed = 123456UL }; // Retain the fixture's options for use across its operations.
    private static readonly MaxEvaluationsStoppingCriterion Budget = new(4_096); // Retain the fixture's budget for use across its operations.
    private static readonly StepOperator MoveOperator = new(); // Retain the fixture's move operator for use across its operations.
    private static readonly StepNeighborhood FineSteps = new(1); // Retain the fixture's fine steps for use across its operations.

    private MultiBasinProblem _problem = null!; // Retain the fixture's problem for use across its operations.
    private BoundedMoves _bounds = null!; // Retain the fixture's bounds for use across its operations.
    private INeighborhoodSearchInitialSolutionGenerator<int> _starts = null!; // Retain the fixture's starts for use across its operations.
    private ILocalSearchProcedure<int> _descent = null!; // Retain the fixture's descent for use across its operations.
    private ILocalSearchProcedure<int>[] _localNeighborhoods = null!; // Retain the fixture's local neighborhoods for use across its operations.
    private ISolutionPerturbation<int>[] _shakingNeighborhoods = null!; // Retain the fixture's shaking neighborhoods for use across its operations.

    [Params(256, 4096)] // Measure separate cases for the supplied parameter values.
    public int Capacity { get; set; } // Expose the capacity through the declared property accessors.

    [GlobalSetup] // Prepare fixture state outside the timed benchmark iterations.
    public void Setup() // Prepare reusable input outside the measured workload.
    { // Prepare reusable inputs outside the timed benchmark iterations.
        _problem = new MultiBasinProblem(Capacity * 3 / 4); // Update the problem definition for the current search step.
        _bounds = new BoundedMoves(Capacity); // Update the applicable variable bounds for the current search step.
        _starts = new DelegateNeighborhoodSearchInitialSolutionGenerator<int>( // Set the starts for later work on this path.
            (_, random) => random.NextInt32(Capacity)); // Provide the callback that supplies this argument's behavior when invoked.
        _descent = new MoveLocalSearchProcedure<int, int, int, StepEnumerator>( // Set the descent for later work on this path.
            FineSteps, MoveOperator, LocalSearchSelectionPolicy.BestImprovement, // Supply FineSteps as input 1 to MoveLocalSearchProcedure<int, int, int, StepEnumerator>.
            moveApplicability: _bounds); // Pass the applicable variable bounds to MoveLocalSearchProcedure<int, int, int, StepEnumerator>.
        _localNeighborhoods = // Set the local neighborhoods for later work on this path.
        [ // Provide the following sequence in the order expected by its consumer.
            _descent, // Include this entry in the order expected by the collection's consumer.
            new MoveLocalSearchProcedure<int, int, int, StepEnumerator>( // Include this entry in the order expected by the collection's consumer.
                new StepNeighborhood(BasinWidth), MoveOperator, // Construct the value consumed as input 1 to MoveLocalSearchProcedure<int, int, int, StepEnumerator>.
                LocalSearchSelectionPolicy.BestImprovement, moveApplicability: _bounds) // Read the best improvement value for MoveLocalSearchProcedure<int, int, int, StepEnumerator>.
        ]; // Complete the sequence of values supplied as this input.
        _shakingNeighborhoods = // Set the shaking neighborhoods for later work on this path.
        [ // Provide the following sequence in the order expected by its consumer.
            new BoundedShake(BasinWidth, Capacity), // Include this entry in the order expected by the collection's consumer.
            new BoundedShake(BasinWidth * 4, Capacity) // Include this entry in the order expected by the collection's consumer.
        ]; // Complete the sequence of values supplied as this input.
    } // Leave the timed benchmark with its prepared inputs.

    [Benchmark(Description = "local-search-best-improvement")] // Register this operation as a measured workload.
    public OptimizationResult<int> BestImprovement() => // Expose the result of best improvement through the OptimizationResult<int> contract.
        new BestImprovementLocalSearchOptimizer<int, int, int, StepEnumerator>( // Run the configured optimizer against the supplied problem.
            _starts, FineSteps, MoveOperator, moveApplicability: _bounds) // Supply _starts as input 1 to BestImprovementLocalSearchOptimizer<int, int, int, StepEnumerator>.
            .Optimize(_problem, new LocalSearchParameters(), Cloner, Budget, Options); // Run the configured optimizer against the supplied problem.

    [Benchmark(Description = "local-search-first-improvement")] // Register this operation as a measured workload.
    public OptimizationResult<int> FirstImprovement() => // Expose the result of first improvement through the OptimizationResult<int> contract.
        new FirstImprovementLocalSearchOptimizer<int, int, int, StepEnumerator>( // Run the configured optimizer against the supplied problem.
            _starts, FineSteps, MoveOperator, moveApplicability: _bounds) // Supply _starts as input 1 to FirstImprovementLocalSearchOptimizer<int, int, int, StepEnumerator>.
            .Optimize(_problem, new LocalSearchParameters(), Cloner, Budget, Options); // Run the configured optimizer against the supplied problem.

    [Benchmark(Description = "multi-start-local-search")] // Register this operation as a measured workload.
    public OptimizationResult<int> MultiStart() => // Expose the result of multi start through the OptimizationResult<int> contract.
        new MultiStartLocalSearchOptimizer<int>(_starts, _descent) // Run the configured optimizer against the supplied problem.
            .Optimize(_problem, new MultiStartLocalSearchParameters { MaximumStarts = 32 }, // Run the configured optimizer against the supplied problem.
                Cloner, Budget, Options); // Supply Cloner as input 3 to Optimize.

    [Benchmark(Description = "iterated-local-search-lourenco-martin-stutzle")] // Register this operation as a measured workload.
    public OptimizationResult<int> IteratedLocalSearch() => // Expose the result of iterated local search through the OptimizationResult<int> contract.
        new IteratedLocalSearchOptimizer<int>(_starts, _descent, _shakingNeighborhoods[1]) // Run the configured optimizer against the supplied problem.
            .Optimize(_problem, new IteratedLocalSearchParameters { MaximumIterations = 64 }, // Run the configured optimizer against the supplied problem.
                Cloner, Budget, Options); // Supply Cloner as input 3 to Optimize.

    [Benchmark(Description = "variable-neighborhood-descent")] // Register this operation as a measured workload.
    public OptimizationResult<int> VariableNeighborhoodDescent() => // Expose the result of variable neighborhood descent through the OptimizationResult<int> contract.
        new VariableNeighborhoodDescentOptimizer<int>(_starts, _localNeighborhoods) // Run the configured optimizer against the supplied problem.
            .Optimize(_problem, new VariableNeighborhoodDescentParameters(), Cloner, Budget, Options); // Run the configured optimizer against the supplied problem.

    [Benchmark(Description = "variable-neighborhood-search-mladenovic-hansen")] // Register this operation as a measured workload.
    public OptimizationResult<int> VariableNeighborhoodSearch() => // Expose the result of variable neighborhood search through the OptimizationResult<int> contract.
        new VariableNeighborhoodSearchOptimizer<int>(_starts, _shakingNeighborhoods, _descent) // Run the configured optimizer against the supplied problem.
            .Optimize(_problem, new VariableNeighborhoodSearchParameters { MaximumCycles = 32 }, // Run the configured optimizer against the supplied problem.
                Cloner, Budget, Options); // Supply Cloner as input 3 to Optimize.

    [Benchmark(Description = "guided-local-search-voudouris-tsang-1999")] // Register this operation as a measured workload.
    public OptimizationResult<int> GuidedLocalSearch() => // Expose the result of guided local search through the OptimizationResult<int> contract.
        new GuidedLocalSearchOptimizer<int, int, int, StepEnumerator, int, FeatureEnumerator>( // Run the configured optimizer against the supplied problem.
            _starts, FineSteps, MoveOperator, new LocationFeatureModel(_problem), // Supply _starts as input 1 to GuidedLocalSearchOptimizer<int, int, int, StepEnumerator, int, FeatureEnumerator>.
            moveApplicability: _bounds) // Pass the applicable variable bounds to GuidedLocalSearchOptimizer<int, int, int, StepEnumerator, int, FeatureEnumerator>.
            .Optimize(_problem, new GuidedLocalSearchParameters // Run the configured optimizer against the supplied problem.
            { // Supply the configuration values before the constructed object is used.
                MaximumPenaltyUpdates = 24, // Set the constructed object's maximum penalty updates before using it.
                PenaltyWeight = 2.0 // Set the constructed object's penalty weight before using it.
            }, Cloner, Budget, Options); // Expose the result of guided local search through the OptimizationResult<int> contract.

    [Benchmark(Description = "reduced-variable-neighborhood-search")] // Register this operation as a measured workload.
    public OptimizationResult<int> ReducedVariableNeighborhoodSearch() => // Expose the result of reduced variable neighborhood search through the OptimizationResult<int> contract.
        new ReducedVariableNeighborhoodSearchOptimizer<int>(_starts, _shakingNeighborhoods) // Run the configured optimizer against the supplied problem.
            .Optimize(_problem, new ReducedVariableNeighborhoodSearchParameters { MaximumCycles = 32 }, // Run the configured optimizer against the supplied problem.
                Cloner, Budget, Options); // Supply Cloner as input 3 to Optimize.

    [Benchmark(Description = "general-variable-neighborhood-search")] // Register this operation as a measured workload.
    public OptimizationResult<int> GeneralVariableNeighborhoodSearch() => // Expose the result of general variable neighborhood search through the OptimizationResult<int> contract.
        new GeneralVariableNeighborhoodSearchOptimizer<int>( // Run the configured optimizer against the supplied problem.
            _starts, _shakingNeighborhoods, _localNeighborhoods) // Supply _starts as input 1 to GeneralVariableNeighborhoodSearchOptimizer<int>.
            .Optimize(_problem, new GeneralVariableNeighborhoodSearchParameters { MaximumCycles = 32 }, // Run the configured optimizer against the supplied problem.
                Cloner, Budget, Options); // Supply Cloner as input 3 to Optimize.

    [Benchmark(Description = "skewed-variable-neighborhood-search-hansen-mladenovic-2001")] // Register this operation as a measured workload.
    public OptimizationResult<int> SkewedVariableNeighborhoodSearch() => // Expose the result of skewed variable neighborhood search through the OptimizationResult<int> contract.
        new SkewedVariableNeighborhoodSearchOptimizer<int>( // Run the configured optimizer against the supplied problem.
            _starts, _shakingNeighborhoods, _descent, new AbsoluteDistance()) // Supply _starts as input 1 to SkewedVariableNeighborhoodSearchOptimizer<int>.
            .Optimize(_problem, new SkewedVariableNeighborhoodSearchParameters // Run the configured optimizer against the supplied problem.
            { // Supply the configuration values before the constructed object is used.
                MaximumCycles = 32, // Set the constructed object's maximum cycles before using it.
                Alpha = 1.5 // Set the constructed object's alpha before using it.
            }, Cloner, Budget, Options); // Expose the result of skewed variable neighborhood search through the OptimizationResult<int> contract.

    private sealed class MultiBasinProblem(int target) : IOptimizationProblem<int> // Provide the IOptimizationProblem<int> contract through MultiBasinProblem.
    { // Keep scenario setup and checks for MultiBasinProblem together.
        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.

        public double Evaluate(int solution) // Compute the objective or decision for the state supplied by the caller.
        { // Prepare the local state needed to produce the result of Evaluate.
            // The periodic term creates local optima; the distance term orders the basins.
            int phase = solution % BasinWidth; // Keep the phase local to the operation that uses it below.
            int distanceToBasin = Math.Min(phase, BasinWidth - phase); // Keep the distance to basin local to the operation that uses it below.
            return 16 * distanceToBasin * distanceToBasin + Math.Abs(solution - target); // Return the computed value without retaining local intermediate state.
        } // End Evaluate after resolving its result or failure path.
    } // End the fixture scope for MultiBasinProblem.

    private sealed class StepNeighborhood(int step) : IEnumeratedNeighborhood<int, int, StepEnumerator> // Provide the IEnumeratedNeighborhood<int, int, StepEnumerator> contract through StepNeighborhood.
    { // Keep scenario setup and checks for StepNeighborhood together.
        public StepEnumerator GetEnumerator(in int solution) => new(step); // Expose the result of get enumerator through the StepEnumerator contract.
    } // End the fixture scope for StepNeighborhood.

    private struct StepEnumerator(int step) : INeighborhoodEnumerator<int> // Provide the INeighborhoodEnumerator<int> contract through StepEnumerator.
    { // Keep scenario setup and checks for StepEnumerator together.
        private int _index; // Retain the fixture's index for use across its operations.

        public bool MoveNext(out int move) // Expose the result of move next through the bool contract.
        { // Prepare the local state needed to produce the result of MoveNext.
            move = _index == 0 ? -step : step; // Set the move for later work on this path.
            if (_index < 2) // Enter this case when the value reaches the lower side of the comparison boundary.
            { // Keep the work that depends on this condition within the guarded path.
                _index++; // Advance the index after processing the current value.
                return true; // Report the affirmative outcome for this path.
            } // Rejoin the enclosing operation after handling this condition.

            return false; // Report the negative outcome for this path.
        } // End MoveNext after resolving its result or failure path.
    } // End the fixture scope for StepEnumerator.

    private sealed class StepOperator : IReversibleMoveOperator<int, int, int> // Provide the IReversibleMoveOperator<int, int, int> contract through StepOperator.
    { // Keep scenario setup and checks for StepOperator together.
        public int CaptureUndo(in int solution, in int move) => solution; // Expose the result of capture undo through the int contract.
        public void Apply(ref int solution, in int move) => solution += move; // Apply the selected operation to the supplied candidate or search state.
        public void Undo(ref int solution, in int move, in int undo) => solution = undo; // Restore the state associated with the earlier change using the supplied undo information.
    } // End the fixture scope for StepOperator.

    private sealed class BoundedMoves(int capacity) : IMoveApplicability<int, int> // Provide the IMoveApplicability<int, int> contract through BoundedMoves.
    { // Keep scenario setup and checks for BoundedMoves together.
        public bool IsApplicable(in int solution, in int move) => (uint)(solution + move) < capacity; // Expose the result of is applicable through the bool contract.
    } // End the fixture scope for BoundedMoves.

    private sealed class BoundedShake(int radius, int capacity) : ISolutionPerturbation<int> // Provide the ISolutionPerturbation<int> contract through BoundedShake.
    { // Keep scenario setup and checks for BoundedShake together.
        public void Perturb(ref int solution, IOptimizationProblem<int> problem, IRandomSource random) => // Perform perturb using the supplied inputs.
            solution = Math.Clamp(solution + random.NextInt32(-radius, radius + 1), 0, capacity - 1); // Update the solution representation for the current search step.
    } // End the fixture scope for BoundedShake.

    private sealed class AbsoluteDistance : ISolutionDistance<int> // Provide the ISolutionDistance<int> contract through AbsoluteDistance.
    { // Keep scenario setup and checks for AbsoluteDistance together.
        public double Distance(in int first, in int second) => Math.Abs(first - second); // Expose the result of distance through the double contract.
    } // End the fixture scope for AbsoluteDistance.

    private sealed class LocationFeatureModel(MultiBasinProblem problem) : // Keep the fixture inputs and operations supplied by LocationFeatureModel together.
        IGuidedLocalSearchFeatureModel<int, int, FeatureEnumerator> // Provide the IGuidedLocalSearchFeatureModel<int, int, FeatureEnumerator> contract through this implementation.
    { // Keep scenario setup and checks for LocationFeatureModel together.
        public FeatureEnumerator GetEnumerator(in int solution) => new(solution); // Expose the result of get enumerator through the FeatureEnumerator contract.

        public double GetFeatureCost(in int solution, in int feature) => 1.0 + problem.Evaluate(feature); // Expose the result of get feature cost through the double contract.
    } // End the fixture scope for LocationFeatureModel.

    private struct FeatureEnumerator(int location) : IGuidedLocalSearchFeatureEnumerator<int> // Provide the IGuidedLocalSearchFeatureEnumerator<int> contract through FeatureEnumerator.
    { // Keep scenario setup and checks for FeatureEnumerator together.
        private bool _emitted; // Retain the fixture's emitted for use across its operations.

        public bool MoveNext(out int feature) // Expose the result of move next through the bool contract.
        { // Prepare the local state needed to produce the result of MoveNext.
            feature = location; // Set the feature for later work on this path.
            if (_emitted) // Use the emitted flag to select this path.
            { // Resolve this case immediately instead of running the rest of the operation.
                return false; // Report the negative outcome for this path.
            } // Continue into the remaining work only when this early-return condition does not hold.

            _emitted = true; // Set the emitted for later work on this path.
            return true; // Report the affirmative outcome for this path.
        } // End MoveNext after resolving its result or failure path.
    } // End the fixture scope for FeatureEnumerator.
} // End the fixture scope for MissingLocalSearchBenchmarks.
