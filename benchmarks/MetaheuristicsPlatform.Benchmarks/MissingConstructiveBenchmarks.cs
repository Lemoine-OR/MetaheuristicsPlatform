using System.Numerics; // Bring the System.Numerics contracts into scope for this file.
using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.Constructive; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.IteratedGreedy; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.Neighborhood; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.ScatterSearch; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Neighborhoods; // Use the shared neighborhood definition and candidate enumeration contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using MetaheuristicsPlatform.Trajectory.Moves; // Use the platform contracts for proposing, evaluating, and applying moves.

namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.

/// <summary>End-to-end constructive and population searches on a fixed weighted subset problem.</summary>
[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class MissingConstructiveBenchmarks // Keep the benchmark operation with the reusable inputs that define its workload.
{ // Keep scenario setup and checks for MissingConstructiveBenchmarks together.
    private const int ItemCount = 16;
    private const int SelectionSize = 8;
    private const int ItemMask = (1 << ItemCount) - 1;
    private static readonly SubsetProblem Problem = new();
    private static readonly ImmutableSolutionCloner<int> Cloner = new();
    private static readonly OptimizationOptions Options = new() { Seed = 123456UL };
    private static readonly MaxEvaluationsStoppingCriterion Stop = new(8_192);
    private static readonly CanonicalGraspConstructionProcedure<int, int, BitEnumerator> Construction =
        new(new SubsetConstruction()); // Construct the value used for construction before invoking its consumers.
    private static readonly ExchangeNeighborhood Neighborhood = new();
    private static readonly ExchangeOperator MoveOperator = new();
    private static readonly MoveLocalSearchProcedure<int, int, int, ExchangeEnumerator> LocalSearch =
        new(Neighborhood, MoveOperator, LocalSearchSelectionPolicy.BestImprovement, maximumAcceptedMoves: 2); // Construct the value used for local search before invoking its consumers.

    private readonly GraspOptimizer<int> _grasp = new(Construction, LocalSearch);
    private readonly ReactiveGraspOptimizer<int> _reactive = new(Construction, LocalSearch);
    private readonly GraspPathRelinkingOptimizer<int> _relinking = new(
        Construction, // Supply Construction as input 1 to the enclosing constructor.
        LocalSearch, // Supply LocalSearch as input 2 to the enclosing constructor.
        new GreedyForwardPathRelinkingProcedure<int, int, int, ExchangeEnumerator>( // Construct the value consumed as input 3 to the enclosing constructor.
            Neighborhood, Neighborhood, MoveOperator), // Supply Neighborhood as input 1 to GreedyForwardPathRelinkingProcedure<int, int, int, ExchangeEnumerator>.
        Neighborhood); // Supply Neighborhood as input 4 to the enclosing constructor.
    private readonly ScatterSearchOptimizer<int> _scatter = new(
        new DelegateScatterSearchDiversificationGenerationMethod<int>(static (_, random) => RandomSubset(random)), // Construct the value consumed as input 1 to the enclosing constructor.
        new DelegateScatterSearchSolutionCombinationMethod<int>(static (subset, _, random) => // Construct the value consumed as input 2 to the enclosing constructor.
            [GreedyComplete(subset.Members[0].Solution & subset.Members[1].Solution),
                CompleteFromMask(subset.Members[0].Solution | subset.Members[1].Solution, random)]),
        new DelegateScatterSearchDistance<int>(static (in int left, in int right) => Hamming(left, right))); // Construct the value consumed as input 3 to the enclosing constructor.
    private readonly IteratedGreedyOptimizer<int, int> _iterated = new(
        new DelegateNeighborhoodSearchInitialSolutionGenerator<int>(static (_, random) => RandomSubset(random)), // Construct the value consumed as input 1 to the enclosing constructor.
        new DelegateIteratedGreedyDestruction<int, int>(DestroySubset), // Construct the value consumed as input 2 to the enclosing constructor.
        new DelegateIteratedGreedyConstruction<int, int>(ReconstructSubset), // Construct the value consumed as input 3 to the enclosing constructor.
        new ConstantTemperatureIteratedGreedyAcceptancePolicy(2.0), // Construct the value consumed as input 4 to the enclosing constructor.
        LocalSearch); // Supply LocalSearch as input 5 to the enclosing constructor.

    private readonly GraspParameters _graspParameters = new()
    { // Supply the configuration values before the constructed object is used.
        MaximumIterations = 12, // Bound the number of search updates this fixture can run.
        MaximumConstructionSteps = SelectionSize, // Set the constructed object's maximum construction steps before using it.
        Alpha = 0.55 // Set the constructed object's alpha before using it.
    }; // Keep the completed fixture settings together as one input.

    private readonly ReactiveGraspParameters _reactiveParameters = new()
    { // Supply the configuration values before the constructed object is used.
        MaximumIterations = 32, // Bound the number of search updates this fixture can run.
        MaximumConstructionSteps = SelectionSize, // Set the constructed object's maximum construction steps before using it.
        AlphaValues = [0.2, 0.6, 1.0], // Set the constructed object's alpha values before using it.
        ProbabilityUpdatePeriod = 4 // Set the constructed object's probability update period before using it.
    }; // Keep the completed fixture settings together as one input.

    private readonly GraspPathRelinkingParameters _relinkingParameters = new()
    { // Supply the configuration values before the constructed object is used.
        MaximumIterations = 12, // Bound the number of search updates this fixture can run.
        MaximumConstructionSteps = SelectionSize, // Set the constructed object's maximum construction steps before using it.
        Alpha = 0.7, // Set the constructed object's alpha before using it.
        ElitePoolSize = 5, // Set the constructed object's elite pool size before using it.
        MinimumEliteDistance = 2, // Set the constructed object's minimum elite distance before using it.
        MaximumPathSteps = SelectionSize // Set the constructed object's maximum path steps before using it.
    }; // Keep the completed fixture settings together as one input.

    private readonly ScatterSearchParameters _scatterParameters = new()
    { // Supply the configuration values before the constructed object is used.
        DiversificationPopulationSize = 24, // Set the constructed object's diversification population size before using it.
        ReferenceSetSize = 8, // Set the constructed object's reference set size before using it.
        QualityReferenceSetSize = 4, // Set the constructed object's quality reference set size before using it.
        MaximumIterations = 12 // Bound the number of search updates this fixture can run.
    }; // Keep the completed fixture settings together as one input.

    private readonly IteratedGreedyParameters _iteratedParameters = new()
    { // Supply the configuration values before the constructed object is used.
        DestructionSize = 3, // Set the constructed object's destruction size before using it.
        MaximumIterations = 16 // Bound the number of search updates this fixture can run.
    }; // Keep the completed fixture settings together as one input.

    [Benchmark(Description = "grasp-feo-resende-1995")]
    public OptimizationResult<int> Grasp() =>
        _grasp.Optimize(Problem, _graspParameters, Cloner, Stop, Options);

    [Benchmark(Description = "reactive-grasp-prais-ribeiro-2000")]
    public OptimizationResult<int> ReactiveGrasp() =>
        _reactive.Optimize(Problem, _reactiveParameters, Cloner, Stop, Options);

    [Benchmark(Description = "grasp-path-relinking")]
    public OptimizationResult<int> GraspPathRelinking() =>
        _relinking.Optimize(Problem, _relinkingParameters, Cloner, Stop, Options);

    [Benchmark(Description = "scatter-search-marti-laguna-glover-2006")]
    public OptimizationResult<int> ScatterSearch() =>
        _scatter.Optimize(Problem, _scatterParameters, Cloner, Stop, Options);

    [Benchmark(Description = "iterated-greedy-ruiz-stutzle-2007")]
    public OptimizationResult<int> IteratedGreedy() =>
        _iterated.Optimize(Problem, _iteratedParameters, Cloner, Stop, Options);

    private static int Hamming(int left, int right) => BitOperations.PopCount((uint)(left ^ right));

    private static int RandomSubset(IRandomSource random) => CompleteFromMask(ItemMask, random);

    private static int CompleteFromMask(int pool, IRandomSource random)
    { // Resolve the final state and accounting for this operation.
        int subset = 0;
        while (BitOperations.PopCount((uint)subset) < SelectionSize) // Recheck the continuation condition before performing another pass.
        { // Perform one pass while the loop condition still permits progress.
            int bit = PickBit(pool, random);
            subset |= bit;
            pool ^= bit;
        } // Return to the condition before attempting another pass.

        return subset; // Pass the resulting subset back to the caller.
    } // Finish publication of this operation's outcome.

    private static int PickBit(int mask, IRandomSource random)
    { // Prepare the local state needed to produce the result of PickBit.
        int index = random.NextInt32(BitOperations.PopCount((uint)mask));
        for (int i = 0; i < index; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            mask &= mask - 1;
        } // Finish the current indexed update before advancing i.

        return mask & -mask;
    } // End PickBit after resolving its result or failure path.

    private static int GreedyComplete(int partial)
    { // Prepare the local state needed to produce the result of GreedyComplete.
        while (BitOperations.PopCount((uint)partial) < SelectionSize) // Recheck the continuation condition before performing another pass.
        { // Perform one pass while the loop condition still permits progress.
            var candidates = new BitEnumerator(ItemMask ^ partial);
            int bestBit = 0; // Keep the best bit available while comparing subsequent candidates.
            int bestCost = int.MaxValue; // Keep the best cost available while comparing subsequent candidates.
            while (candidates.MoveNext(out int bit)) // Recheck the continuation condition before performing another pass.
            { // Perform one pass while the loop condition still permits progress.
                int cost = SubsetProblem.Cost(partial | bit);
                if (cost < bestCost) // Enter this case when the value reaches the lower side of the comparison boundary.
                { // Keep the work that depends on this condition within the guarded path.
                    bestCost = cost; // Set the best cost for later work on this path.
                    bestBit = bit; // Set the best bit for later work on this path.
                } // Rejoin the enclosing operation after handling this condition.
            } // Return to the condition before attempting another pass.

            partial |= bestBit;
        } // Return to the condition before attempting another pass.

        return partial; // Pass the resulting partial back to the caller.
    } // End GreedyComplete after resolving its result or failure path.

    private static int DestroySubset(
        ref int subset, int destructionSize, IOptimizationProblem<int> problem, IRandomSource random) // Receive the subset through the int contract.
    { // Prepare the local state needed to produce the result of DestroySubset.
        for (int i = 0; i < destructionSize; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            subset ^= PickBit(subset, random);
        } // Finish the current indexed update before advancing i.

        return destructionSize; // Pass the resulting destruction size back to the caller.
    } // End DestroySubset after resolving its result or failure path.

    private static void ReconstructSubset(
        ref int subset, in int removedCount, IOptimizationProblem<int> problem, IRandomSource random) => // Receive the subset through the int contract.
        subset = GreedyComplete(subset); // Replace the subset with the value returned by GreedyComplete.

    private sealed class SubsetProblem : IOptimizationProblem<int>
    { // Keep scenario setup and checks for SubsetProblem together.
        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.

        public double Evaluate(int subset)
        { // Prepare the local state needed to produce the result of Evaluate.
            if (BitOperations.PopCount((uint)subset) != SelectionSize) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentException("Only complete subsets can be evaluated.", nameof(subset)); // Stop this path and report the exception instead of returning a partial result.
            } // Continue into the operation only when the guard permits it.

            return Cost(subset); // Return the result produced by Cost directly to the caller.
        } // End Evaluate after resolving its result or failure path.

        public static int Cost(int subset)
        { // Prepare the local state needed to produce the result of Cost.
            // Adjacent choices interact, so the greedy scores depend on the partial subset.
            int cost = 1 + 7 * BitOperations.PopCount((uint)(subset & (subset >> 1)));
            var items = new BitEnumerator(subset);
            while (items.MoveNext(out int bit)) // Recheck the continuation condition before performing another pass.
            { // Perform one pass while the loop condition still permits progress.
                int index = BitOperations.TrailingZeroCount((uint)bit);
                cost += 1 + (11 * index) % 19; // Accumulate this contribution in the cost.
            } // Return to the condition before attempting another pass.

            return cost; // Pass the resulting cost back to the caller.
        } // End Cost after resolving its result or failure path.
    } // End the fixture scope for SubsetProblem.

    private sealed class SubsetConstruction : IGraspConstructionModel<int, int, BitEnumerator>
    { // Keep scenario setup and checks for SubsetConstruction together.
        public GraspGreedyScoreSense GreedyScoreSense => GraspGreedyScoreSense.Minimize;

        public int CreateInitialSolution(IOptimizationProblem<int> problem, IRandomSource random) => 0;

        public bool IsComplete(in int solution, IOptimizationProblem<int> problem) =>
            BitOperations.PopCount((uint)solution) == SelectionSize;

        public BitEnumerator GetCandidateEnumerator(in int solution, IOptimizationProblem<int> problem) =>
            new(ItemMask ^ solution);

        public double EvaluateGreedyScore(in int solution, in int candidate, IOptimizationProblem<int> problem) =>
            SubsetProblem.Cost(solution | candidate);

        public void ApplyCandidate(ref int solution, in int candidate, IOptimizationProblem<int> problem) =>
            solution |= candidate;
    } // End the fixture scope for SubsetConstruction.

    private struct BitEnumerator(int available) : IGraspCandidateEnumerator<int>
    { // Keep scenario setup and checks for BitEnumerator together.
        private int _available = available;

        public bool MoveNext(out int bit)
        { // Prepare the local state needed to produce the result of MoveNext.
            bit = _available & -_available; // Set the bit for later work on this path.
            _available ^= bit;
            return bit != 0; // Use the comparison outcome as the method's result.
        } // End MoveNext after resolving its result or failure path.
    } // End the fixture scope for BitEnumerator.

    private struct ExchangeEnumerator(int removals, int additions) : INeighborhoodEnumerator<int>
    { // Keep scenario setup and checks for ExchangeEnumerator together.
        private BitEnumerator _removals = new(removals);
        private BitEnumerator _additions;
        private int _removed;

        public bool MoveNext(out int move)
        { // Prepare the local state needed to produce the result of MoveNext.
            int added;
            while (!_additions.MoveNext(out added)) // Recheck the continuation condition before performing another pass.
            { // Perform one pass while the loop condition still permits progress.
                if (!_removals.MoveNext(out _removed)) // Handle the case rejected by the predicate.
                { // Keep the work that depends on this condition within the guarded path.
                    move = 0; // Set the move for later work on this path.
                    return false; // Report the negative outcome for this path.
                } // Rejoin the enclosing operation after handling this condition.

                _additions = new BitEnumerator(additions); // Set the additions for later work on this path.
            } // Return to the condition before attempting another pass.

            move = _removed | added; // Set the move for later work on this path.
            return true; // Report the affirmative outcome for this path.
        } // End MoveNext after resolving its result or failure path.
    } // End the fixture scope for ExchangeEnumerator.

    private sealed class ExchangeNeighborhood :
        IEnumeratedNeighborhood<int, int, ExchangeEnumerator>,
        IPathRelinkingNeighborhood<int, int, ExchangeEnumerator>,
        IPathRelinkingDistance<int>
    { // Keep scenario setup and checks for ExchangeNeighborhood together.
        public ExchangeEnumerator GetEnumerator(in int solution) =>
            new(solution, ItemMask ^ solution);

        public ExchangeEnumerator GetEnumerator(in int current, in int guiding, IOptimizationProblem<int> problem) =>
            new(current & ~guiding, guiding & ~current);

        public int GetDistance(in int first, in int second, IOptimizationProblem<int> problem) =>
            Hamming(first, second);
    } // End the fixture scope for ExchangeNeighborhood.

    private sealed class ExchangeOperator : IReversibleMoveOperator<int, int, int>
    { // Keep scenario setup and checks for ExchangeOperator together.
        public int CaptureUndo(in int solution, in int move) => solution;

        public void Apply(ref int solution, in int move) => solution ^= move;

        public void Undo(ref int solution, in int move, in int undo) => solution = undo;
    } // End the fixture scope for ExchangeOperator.
} // End the fixture scope for MissingConstructiveBenchmarks.
