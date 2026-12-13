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
    private const int BasinWidth = 32;
    private static readonly ImmutableSolutionCloner<int> Cloner = new();
    private static readonly OptimizationOptions Options = new() { Seed = 123456UL };
    private static readonly MaxEvaluationsStoppingCriterion Budget = new(4_096);
    private static readonly StepOperator MoveOperator = new();
    private static readonly StepNeighborhood FineSteps = new(1);

    private MultiBasinProblem _problem = null!;
    private BoundedMoves _bounds = null!;
    private INeighborhoodSearchInitialSolutionGenerator<int> _starts = null!;
    private ILocalSearchProcedure<int> _descent = null!;
    private ILocalSearchProcedure<int>[] _localNeighborhoods = null!;
    private ISolutionPerturbation<int>[] _shakingNeighborhoods = null!;

    [Params(256, 4096)]
    public int Capacity { get; set; }

    [GlobalSetup] // Prepare fixture state outside the timed benchmark iterations.
    public void Setup()
    { // Prepare reusable inputs outside the timed benchmark iterations.
        _problem = new MultiBasinProblem(Capacity * 3 / 4); // Update the problem definition for the current search step.
        _bounds = new BoundedMoves(Capacity); // Update the applicable variable bounds for the current search step.
        _starts = new DelegateNeighborhoodSearchInitialSolutionGenerator<int>(
            (_, random) => random.NextInt32(Capacity));
        _descent = new MoveLocalSearchProcedure<int, int, int, StepEnumerator>(
            FineSteps, MoveOperator, LocalSearchSelectionPolicy.BestImprovement,
            moveApplicability: _bounds); // Pass the applicable variable bounds to MoveLocalSearchProcedure<int, int, int, StepEnumerator>.
        _localNeighborhoods =
        [ // Provide the following sequence in the order expected by its consumer.
            _descent,
            new MoveLocalSearchProcedure<int, int, int, StepEnumerator>(
                new StepNeighborhood(BasinWidth), MoveOperator,
                LocalSearchSelectionPolicy.BestImprovement, moveApplicability: _bounds)
        ];
        _shakingNeighborhoods =
        [ // Provide the following sequence in the order expected by its consumer.
            new BoundedShake(BasinWidth, Capacity),
            new BoundedShake(BasinWidth * 4, Capacity)
        ];
    } // Leave the timed benchmark with its prepared inputs.

    [Benchmark(Description = "local-search-best-improvement")]
    public OptimizationResult<int> BestImprovement() =>
        new BestImprovementLocalSearchOptimizer<int, int, int, StepEnumerator>(
            _starts, FineSteps, MoveOperator, moveApplicability: _bounds)
            .Optimize(_problem, new LocalSearchParameters(), Cloner, Budget, Options);

    [Benchmark(Description = "local-search-first-improvement")]
    public OptimizationResult<int> FirstImprovement() =>
        new FirstImprovementLocalSearchOptimizer<int, int, int, StepEnumerator>(
            _starts, FineSteps, MoveOperator, moveApplicability: _bounds)
            .Optimize(_problem, new LocalSearchParameters(), Cloner, Budget, Options);

    [Benchmark(Description = "multi-start-local-search")]
    public OptimizationResult<int> MultiStart() =>
        new MultiStartLocalSearchOptimizer<int>(_starts, _descent)
            .Optimize(_problem, new MultiStartLocalSearchParameters { MaximumStarts = 32 },
                Cloner, Budget, Options);

    [Benchmark(Description = "iterated-local-search-lourenco-martin-stutzle")]
    public OptimizationResult<int> IteratedLocalSearch() =>
        new IteratedLocalSearchOptimizer<int>(_starts, _descent, _shakingNeighborhoods[1])
            .Optimize(_problem, new IteratedLocalSearchParameters { MaximumIterations = 64 },
                Cloner, Budget, Options);

    [Benchmark(Description = "variable-neighborhood-descent")]
    public OptimizationResult<int> VariableNeighborhoodDescent() =>
        new VariableNeighborhoodDescentOptimizer<int>(_starts, _localNeighborhoods)
            .Optimize(_problem, new VariableNeighborhoodDescentParameters(), Cloner, Budget, Options);

    [Benchmark(Description = "variable-neighborhood-search-mladenovic-hansen")]
    public OptimizationResult<int> VariableNeighborhoodSearch() =>
        new VariableNeighborhoodSearchOptimizer<int>(_starts, _shakingNeighborhoods, _descent)
            .Optimize(_problem, new VariableNeighborhoodSearchParameters { MaximumCycles = 32 },
                Cloner, Budget, Options);

    [Benchmark(Description = "guided-local-search-voudouris-tsang-1999")]
    public OptimizationResult<int> GuidedLocalSearch() =>
        new GuidedLocalSearchOptimizer<int, int, int, StepEnumerator, int, FeatureEnumerator>(
            _starts, FineSteps, MoveOperator, new LocationFeatureModel(_problem),
            moveApplicability: _bounds) // Pass the applicable variable bounds to GuidedLocalSearchOptimizer<int, int, int, StepEnumerator, int, FeatureEnumerator>.
            .Optimize(_problem, new GuidedLocalSearchParameters
            { // Supply the configuration values before the constructed object is used.
                MaximumPenaltyUpdates = 24, // Set the constructed object's maximum penalty updates before using it.
                PenaltyWeight = 2.0 // Set the constructed object's penalty weight before using it.
            }, Cloner, Budget, Options);

    [Benchmark(Description = "reduced-variable-neighborhood-search")]
    public OptimizationResult<int> ReducedVariableNeighborhoodSearch() =>
        new ReducedVariableNeighborhoodSearchOptimizer<int>(_starts, _shakingNeighborhoods)
            .Optimize(_problem, new ReducedVariableNeighborhoodSearchParameters { MaximumCycles = 32 },
                Cloner, Budget, Options);

    [Benchmark(Description = "general-variable-neighborhood-search")]
    public OptimizationResult<int> GeneralVariableNeighborhoodSearch() =>
        new GeneralVariableNeighborhoodSearchOptimizer<int>(
            _starts, _shakingNeighborhoods, _localNeighborhoods)
            .Optimize(_problem, new GeneralVariableNeighborhoodSearchParameters { MaximumCycles = 32 },
                Cloner, Budget, Options);

    [Benchmark(Description = "skewed-variable-neighborhood-search-hansen-mladenovic-2001")]
    public OptimizationResult<int> SkewedVariableNeighborhoodSearch() =>
        new SkewedVariableNeighborhoodSearchOptimizer<int>(
            _starts, _shakingNeighborhoods, _descent, new AbsoluteDistance())
            .Optimize(_problem, new SkewedVariableNeighborhoodSearchParameters
            { // Supply the configuration values before the constructed object is used.
                MaximumCycles = 32, // Set the constructed object's maximum cycles before using it.
                Alpha = 1.5 // Set the constructed object's alpha before using it.
            }, Cloner, Budget, Options);

    private sealed class MultiBasinProblem(int target) : IOptimizationProblem<int>
    { // Keep scenario setup and checks for MultiBasinProblem together.
        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.

        public double Evaluate(int solution)
        { // Prepare the local state needed to produce the result of Evaluate.
            // The periodic term creates local optima; the distance term orders the basins.
            int phase = solution % BasinWidth;
            int distanceToBasin = Math.Min(phase, BasinWidth - phase);
            return 16 * distanceToBasin * distanceToBasin + Math.Abs(solution - target);
        } // End Evaluate after resolving its result or failure path.
    } // End the fixture scope for MultiBasinProblem.

    private sealed class StepNeighborhood(int step) : IEnumeratedNeighborhood<int, int, StepEnumerator>
    { // Keep scenario setup and checks for StepNeighborhood together.
        public StepEnumerator GetEnumerator(in int solution) => new(step);
    } // End the fixture scope for StepNeighborhood.

    private struct StepEnumerator(int step) : INeighborhoodEnumerator<int>
    { // Keep scenario setup and checks for StepEnumerator together.
        private int _index;

        public bool MoveNext(out int move)
        { // Prepare the local state needed to produce the result of MoveNext.
            move = _index == 0 ? -step : step;
            if (_index < 2) // Enter this case when the value reaches the lower side of the comparison boundary.
            { // Keep the work that depends on this condition within the guarded path.
                _index++;
                return true;
            } // Rejoin the enclosing operation after handling this condition.

            return false;
        } // End MoveNext after resolving its result or failure path.
    } // End the fixture scope for StepEnumerator.

    private sealed class StepOperator : IReversibleMoveOperator<int, int, int>
    { // Keep scenario setup and checks for StepOperator together.
        public int CaptureUndo(in int solution, in int move) => solution;
        public void Apply(ref int solution, in int move) => solution += move;
        public void Undo(ref int solution, in int move, in int undo) => solution = undo;
    } // End the fixture scope for StepOperator.

    private sealed class BoundedMoves(int capacity) : IMoveApplicability<int, int>
    { // Keep scenario setup and checks for BoundedMoves together.
        public bool IsApplicable(in int solution, in int move) => (uint)(solution + move) < capacity;
    } // End the fixture scope for BoundedMoves.

    private sealed class BoundedShake(int radius, int capacity) : ISolutionPerturbation<int>
    { // Keep scenario setup and checks for BoundedShake together.
        public void Perturb(ref int solution, IOptimizationProblem<int> problem, IRandomSource random) =>
            solution = Math.Clamp(solution + random.NextInt32(-radius, radius + 1), 0, capacity - 1); // Update the solution representation for the current search step.
    } // End the fixture scope for BoundedShake.

    private sealed class AbsoluteDistance : ISolutionDistance<int>
    { // Keep scenario setup and checks for AbsoluteDistance together.
        public double Distance(in int first, in int second) => Math.Abs(first - second);
    } // End the fixture scope for AbsoluteDistance.

    private sealed class LocationFeatureModel(MultiBasinProblem problem) :
        IGuidedLocalSearchFeatureModel<int, int, FeatureEnumerator>
    { // Keep scenario setup and checks for LocationFeatureModel together.
        public FeatureEnumerator GetEnumerator(in int solution) => new(solution);

        public double GetFeatureCost(in int solution, in int feature) => 1.0 + problem.Evaluate(feature);
    } // End the fixture scope for LocationFeatureModel.

    private struct FeatureEnumerator(int location) : IGuidedLocalSearchFeatureEnumerator<int>
    { // Keep scenario setup and checks for FeatureEnumerator together.
        private bool _emitted;

        public bool MoveNext(out int feature)
        { // Prepare the local state needed to produce the result of MoveNext.
            feature = location;
            if (_emitted)
            { // Resolve this case immediately instead of running the rest of the operation.
                return false;
            } // Continue into the remaining work only when this early-return condition does not hold.

            _emitted = true;
            return true;
        } // End MoveNext after resolving its result or failure path.
    } // End the fixture scope for FeatureEnumerator.
} // End the fixture scope for MissingLocalSearchBenchmarks.
