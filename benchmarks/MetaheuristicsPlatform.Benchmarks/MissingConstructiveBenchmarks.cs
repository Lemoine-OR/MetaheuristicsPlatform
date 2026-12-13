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
    private const int ItemCount = 16; // Retain the fixture's item count for use across its operations.
    private const int SelectionSize = 8; // Retain the fixture's selection size for use across its operations.
    private const int ItemMask = (1 << ItemCount) - 1; // Retain the fixture's item mask for use across its operations.
    private static readonly SubsetProblem Problem = new(); // Retain the fixture's problem for use across its operations.
    private static readonly ImmutableSolutionCloner<int> Cloner = new(); // Retain the fixture's cloner for use across its operations.
    private static readonly OptimizationOptions Options = new() { Seed = 123456UL }; // Retain the fixture's options for use across its operations.
    private static readonly MaxEvaluationsStoppingCriterion Stop = new(8_192); // Retain the fixture's stop for use across its operations.
    private static readonly CanonicalGraspConstructionProcedure<int, int, BitEnumerator> Construction = // Retain the fixture's construction for use across its operations.
        new(new SubsetConstruction()); // Construct the value used for construction before invoking its consumers.
    private static readonly ExchangeNeighborhood Neighborhood = new(); // Retain the fixture's neighborhood for use across its operations.
    private static readonly ExchangeOperator MoveOperator = new(); // Retain the fixture's move operator for use across its operations.
    private static readonly MoveLocalSearchProcedure<int, int, int, ExchangeEnumerator> LocalSearch = // Retain the fixture's local search for use across its operations.
        new(Neighborhood, MoveOperator, LocalSearchSelectionPolicy.BestImprovement, maximumAcceptedMoves: 2); // Construct the value used for local search before invoking its consumers.

    private readonly GraspOptimizer<int> _grasp = new(Construction, LocalSearch); // Retain the fixture's grasp for use across its operations.
    private readonly ReactiveGraspOptimizer<int> _reactive = new(Construction, LocalSearch); // Retain the fixture's reactive for use across its operations.
    private readonly GraspPathRelinkingOptimizer<int> _relinking = new( // Retain the fixture's relinking for use across its operations.
        Construction, // Supply Construction as input 1 to the enclosing constructor.
        LocalSearch, // Supply LocalSearch as input 2 to the enclosing constructor.
        new GreedyForwardPathRelinkingProcedure<int, int, int, ExchangeEnumerator>( // Construct the value consumed as input 3 to the enclosing constructor.
            Neighborhood, Neighborhood, MoveOperator), // Supply Neighborhood as input 1 to GreedyForwardPathRelinkingProcedure<int, int, int, ExchangeEnumerator>.
        Neighborhood); // Supply Neighborhood as input 4 to the enclosing constructor.
    private readonly ScatterSearchOptimizer<int> _scatter = new( // Retain the fixture's scatter for use across its operations.
        new DelegateScatterSearchDiversificationGenerationMethod<int>(static (_, random) => RandomSubset(random)), // Construct the value consumed as input 1 to the enclosing constructor.
        new DelegateScatterSearchSolutionCombinationMethod<int>(static (subset, _, random) => // Construct the value consumed as input 2 to the enclosing constructor.
            [GreedyComplete(subset.Members[0].Solution & subset.Members[1].Solution), // Complete the intersection of the first two reference members into a feasible starting solution.
                CompleteFromMask(subset.Members[0].Solution | subset.Members[1].Solution, random)]), // Include this entry in the order expected by the collection's consumer.
        new DelegateScatterSearchDistance<int>(static (in int left, in int right) => Hamming(left, right))); // Construct the value consumed as input 3 to the enclosing constructor.
    private readonly IteratedGreedyOptimizer<int, int> _iterated = new( // Retain the fixture's iterated for use across its operations.
        new DelegateNeighborhoodSearchInitialSolutionGenerator<int>(static (_, random) => RandomSubset(random)), // Construct the value consumed as input 1 to the enclosing constructor.
        new DelegateIteratedGreedyDestruction<int, int>(DestroySubset), // Construct the value consumed as input 2 to the enclosing constructor.
        new DelegateIteratedGreedyConstruction<int, int>(ReconstructSubset), // Construct the value consumed as input 3 to the enclosing constructor.
        new ConstantTemperatureIteratedGreedyAcceptancePolicy(2.0), // Construct the value consumed as input 4 to the enclosing constructor.
        LocalSearch); // Supply LocalSearch as input 5 to the enclosing constructor.

    private readonly GraspParameters _graspParameters = new() // Retain the fixture's grasp parameters for use across its operations.
    { // Supply the configuration values before the constructed object is used.
        MaximumIterations = 12, // Bound the number of search updates this fixture can run.
        MaximumConstructionSteps = SelectionSize, // Set the constructed object's maximum construction steps before using it.
        Alpha = 0.55 // Set the constructed object's alpha before using it.
    }; // Keep the completed fixture settings together as one input.

    private readonly ReactiveGraspParameters _reactiveParameters = new() // Retain the fixture's reactive parameters for use across its operations.
    { // Supply the configuration values before the constructed object is used.
        MaximumIterations = 32, // Bound the number of search updates this fixture can run.
        MaximumConstructionSteps = SelectionSize, // Set the constructed object's maximum construction steps before using it.
        AlphaValues = [0.2, 0.6, 1.0], // Set the constructed object's alpha values before using it.
        ProbabilityUpdatePeriod = 4 // Set the constructed object's probability update period before using it.
    }; // Keep the completed fixture settings together as one input.

    private readonly GraspPathRelinkingParameters _relinkingParameters = new() // Retain the fixture's relinking parameters for use across its operations.
    { // Supply the configuration values before the constructed object is used.
        MaximumIterations = 12, // Bound the number of search updates this fixture can run.
        MaximumConstructionSteps = SelectionSize, // Set the constructed object's maximum construction steps before using it.
        Alpha = 0.7, // Set the constructed object's alpha before using it.
        ElitePoolSize = 5, // Set the constructed object's elite pool size before using it.
        MinimumEliteDistance = 2, // Set the constructed object's minimum elite distance before using it.
        MaximumPathSteps = SelectionSize // Set the constructed object's maximum path steps before using it.
    }; // Keep the completed fixture settings together as one input.

    private readonly ScatterSearchParameters _scatterParameters = new() // Retain the fixture's scatter parameters for use across its operations.
    { // Supply the configuration values before the constructed object is used.
        DiversificationPopulationSize = 24, // Set the constructed object's diversification population size before using it.
        ReferenceSetSize = 8, // Set the constructed object's reference set size before using it.
        QualityReferenceSetSize = 4, // Set the constructed object's quality reference set size before using it.
        MaximumIterations = 12 // Bound the number of search updates this fixture can run.
    }; // Keep the completed fixture settings together as one input.

    private readonly IteratedGreedyParameters _iteratedParameters = new() // Retain the fixture's iterated parameters for use across its operations.
    { // Supply the configuration values before the constructed object is used.
        DestructionSize = 3, // Set the constructed object's destruction size before using it.
        MaximumIterations = 16 // Bound the number of search updates this fixture can run.
    }; // Keep the completed fixture settings together as one input.

    [Benchmark(Description = "grasp-feo-resende-1995")] // Register this operation as a measured workload.
    public OptimizationResult<int> Grasp() => // Expose the result of grasp through the OptimizationResult<int> contract.
        _grasp.Optimize(Problem, _graspParameters, Cloner, Stop, Options); // Run the configured optimizer against the supplied problem.

    [Benchmark(Description = "reactive-grasp-prais-ribeiro-2000")] // Register this operation as a measured workload.
    public OptimizationResult<int> ReactiveGrasp() => // Expose the result of reactive grasp through the OptimizationResult<int> contract.
        _reactive.Optimize(Problem, _reactiveParameters, Cloner, Stop, Options); // Run the configured optimizer against the supplied problem.

    [Benchmark(Description = "grasp-path-relinking")] // Register this operation as a measured workload.
    public OptimizationResult<int> GraspPathRelinking() => // Expose the result of grasp path relinking through the OptimizationResult<int> contract.
        _relinking.Optimize(Problem, _relinkingParameters, Cloner, Stop, Options); // Run the configured optimizer against the supplied problem.

    [Benchmark(Description = "scatter-search-marti-laguna-glover-2006")] // Register this operation as a measured workload.
    public OptimizationResult<int> ScatterSearch() => // Expose the result of scatter search through the OptimizationResult<int> contract.
        _scatter.Optimize(Problem, _scatterParameters, Cloner, Stop, Options); // Run the configured optimizer against the supplied problem.

    [Benchmark(Description = "iterated-greedy-ruiz-stutzle-2007")] // Register this operation as a measured workload.
    public OptimizationResult<int> IteratedGreedy() => // Expose the result of iterated greedy through the OptimizationResult<int> contract.
        _iterated.Optimize(Problem, _iteratedParameters, Cloner, Stop, Options); // Run the configured optimizer against the supplied problem.

    private static int Hamming(int left, int right) => BitOperations.PopCount((uint)(left ^ right)); // Expose the result of hamming through the int contract.

    private static int RandomSubset(IRandomSource random) => CompleteFromMask(ItemMask, random); // Expose the result of random subset through the int contract.

    private static int CompleteFromMask(int pool, IRandomSource random) // Expose the result of complete from mask through the int contract.
    { // Resolve the final state and accounting for this operation.
        int subset = 0; // Keep the subset local to the operation that uses it below.
        while (BitOperations.PopCount((uint)subset) < SelectionSize) // Recheck the continuation condition before performing another pass.
        { // Perform one pass while the loop condition still permits progress.
            int bit = PickBit(pool, random); // Keep the bit local to the operation that uses it below.
            subset |= bit; // Store the updated value for later work in this operation.
            pool ^= bit; // Store the updated value for later work in this operation.
        } // Return to the condition before attempting another pass.

        return subset; // Pass the resulting subset back to the caller.
    } // Finish publication of this operation's outcome.

    private static int PickBit(int mask, IRandomSource random) // Expose the result of pick bit through the int contract.
    { // Prepare the local state needed to produce the result of PickBit.
        int index = random.NextInt32(BitOperations.PopCount((uint)mask)); // Keep the index local to the operation that uses it below.
        for (int i = 0; i < index; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            mask &= mask - 1; // Store the updated value for later work in this operation.
        } // Finish the current indexed update before advancing i.

        return mask & -mask; // Return the result of this expression to the caller.
    } // End PickBit after resolving its result or failure path.

    private static int GreedyComplete(int partial) // Expose the result of greedy complete through the int contract.
    { // Prepare the local state needed to produce the result of GreedyComplete.
        while (BitOperations.PopCount((uint)partial) < SelectionSize) // Recheck the continuation condition before performing another pass.
        { // Perform one pass while the loop condition still permits progress.
            var candidates = new BitEnumerator(ItemMask ^ partial); // Keep the candidates local to the operation that uses it below.
            int bestBit = 0; // Keep the best bit available while comparing subsequent candidates.
            int bestCost = int.MaxValue; // Keep the best cost available while comparing subsequent candidates.
            while (candidates.MoveNext(out int bit)) // Recheck the continuation condition before performing another pass.
            { // Perform one pass while the loop condition still permits progress.
                int cost = SubsetProblem.Cost(partial | bit); // Keep the cost local to the operation that uses it below.
                if (cost < bestCost) // Enter this case when the value reaches the lower side of the comparison boundary.
                { // Keep the work that depends on this condition within the guarded path.
                    bestCost = cost; // Set the best cost for later work on this path.
                    bestBit = bit; // Set the best bit for later work on this path.
                } // Rejoin the enclosing operation after handling this condition.
            } // Return to the condition before attempting another pass.

            partial |= bestBit; // Store the updated value for later work in this operation.
        } // Return to the condition before attempting another pass.

        return partial; // Pass the resulting partial back to the caller.
    } // End GreedyComplete after resolving its result or failure path.

    private static int DestroySubset( // Expose the result of destroy subset through the int contract.
        ref int subset, int destructionSize, IOptimizationProblem<int> problem, IRandomSource random) // Receive the subset through the int contract.
    { // Prepare the local state needed to produce the result of DestroySubset.
        for (int i = 0; i < destructionSize; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            subset ^= PickBit(subset, random); // Store the updated value for later work in this operation.
        } // Finish the current indexed update before advancing i.

        return destructionSize; // Pass the resulting destruction size back to the caller.
    } // End DestroySubset after resolving its result or failure path.

    private static void ReconstructSubset( // Perform reconstruct subset using the supplied inputs.
        ref int subset, in int removedCount, IOptimizationProblem<int> problem, IRandomSource random) => // Receive the subset through the int contract.
        subset = GreedyComplete(subset); // Replace the subset with the value returned by GreedyComplete.

    private sealed class SubsetProblem : IOptimizationProblem<int> // Provide the IOptimizationProblem<int> contract through SubsetProblem.
    { // Keep scenario setup and checks for SubsetProblem together.
        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.

        public double Evaluate(int subset) // Compute the objective or decision for the state supplied by the caller.
        { // Prepare the local state needed to produce the result of Evaluate.
            if (BitOperations.PopCount((uint)subset) != SelectionSize) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentException("Only complete subsets can be evaluated.", nameof(subset)); // Stop this path and report the exception instead of returning a partial result.
            } // Continue into the operation only when the guard permits it.

            return Cost(subset); // Return the result produced by Cost directly to the caller.
        } // End Evaluate after resolving its result or failure path.

        public static int Cost(int subset) // Expose the result of cost through the int contract.
        { // Prepare the local state needed to produce the result of Cost.
            // Adjacent choices interact, so the greedy scores depend on the partial subset.
            int cost = 1 + 7 * BitOperations.PopCount((uint)(subset & (subset >> 1))); // Keep the cost local to the operation that uses it below.
            var items = new BitEnumerator(subset); // Keep the items local to the operation that uses it below.
            while (items.MoveNext(out int bit)) // Recheck the continuation condition before performing another pass.
            { // Perform one pass while the loop condition still permits progress.
                int index = BitOperations.TrailingZeroCount((uint)bit); // Keep the index local to the operation that uses it below.
                cost += 1 + (11 * index) % 19; // Accumulate this contribution in the cost.
            } // Return to the condition before attempting another pass.

            return cost; // Pass the resulting cost back to the caller.
        } // End Cost after resolving its result or failure path.
    } // End the fixture scope for SubsetProblem.

    private sealed class SubsetConstruction : IGraspConstructionModel<int, int, BitEnumerator> // Provide the IGraspConstructionModel<int, int, BitEnumerator> contract through SubsetConstruction.
    { // Keep scenario setup and checks for SubsetConstruction together.
        public GraspGreedyScoreSense GreedyScoreSense => GraspGreedyScoreSense.Minimize; // Expose the greedy score sense through this member.

        public int CreateInitialSolution(IOptimizationProblem<int> problem, IRandomSource random) => 0; // Construct the initial solution consumed by the caller.

        public bool IsComplete(in int solution, IOptimizationProblem<int> problem) => // Expose the result of is complete through the bool contract.
            BitOperations.PopCount((uint)solution) == SelectionSize; // Produce the result of IsComplete from this expression.

        public BitEnumerator GetCandidateEnumerator(in int solution, IOptimizationProblem<int> problem) => // Expose the result of get candidate enumerator through the BitEnumerator contract.
            new(ItemMask ^ solution); // Produce the result of GetCandidateEnumerator from this expression.

        public double EvaluateGreedyScore(in int solution, in int candidate, IOptimizationProblem<int> problem) => // Expose the result of evaluate greedy score through the double contract.
            SubsetProblem.Cost(solution | candidate); // Produce the result of EvaluateGreedyScore from this expression.

        public void ApplyCandidate(ref int solution, in int candidate, IOptimizationProblem<int> problem) => // Perform apply candidate using the supplied inputs.
            solution |= candidate; // Produce the result of ApplyCandidate from this expression.
    } // End the fixture scope for SubsetConstruction.

    private struct BitEnumerator(int available) : IGraspCandidateEnumerator<int> // Provide the IGraspCandidateEnumerator<int> contract through BitEnumerator.
    { // Keep scenario setup and checks for BitEnumerator together.
        private int _available = available; // Retain the fixture's available for use across its operations.

        public bool MoveNext(out int bit) // Expose the result of move next through the bool contract.
        { // Prepare the local state needed to produce the result of MoveNext.
            bit = _available & -_available; // Set the bit for later work on this path.
            _available ^= bit; // Store the updated value for later work in this operation.
            return bit != 0; // Use the comparison outcome as the method's result.
        } // End MoveNext after resolving its result or failure path.
    } // End the fixture scope for BitEnumerator.

    private struct ExchangeEnumerator(int removals, int additions) : INeighborhoodEnumerator<int> // Provide the INeighborhoodEnumerator<int> contract through ExchangeEnumerator.
    { // Keep scenario setup and checks for ExchangeEnumerator together.
        private BitEnumerator _removals = new(removals); // Retain the fixture's removals for use across its operations.
        private BitEnumerator _additions; // Retain the fixture's additions for use across its operations.
        private int _removed; // Retain the fixture's removed for use across its operations.

        public bool MoveNext(out int move) // Expose the result of move next through the bool contract.
        { // Prepare the local state needed to produce the result of MoveNext.
            int added; // Reserve the local added for the value established below.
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

    private sealed class ExchangeNeighborhood : // Keep the fixture inputs and operations supplied by ExchangeNeighborhood together.
        IEnumeratedNeighborhood<int, int, ExchangeEnumerator>, // Provide the IEnumeratedNeighborhood<int, int, ExchangeEnumerator> contract through this implementation.
        IPathRelinkingNeighborhood<int, int, ExchangeEnumerator>, // Provide the IPathRelinkingNeighborhood<int, int, ExchangeEnumerator> contract through this implementation.
        IPathRelinkingDistance<int> // Provide the IPathRelinkingDistance<int> contract through this implementation.
    { // Keep scenario setup and checks for ExchangeNeighborhood together.
        public ExchangeEnumerator GetEnumerator(in int solution) => // Expose the result of get enumerator through the ExchangeEnumerator contract.
            new(solution, ItemMask ^ solution); // Produce the result of GetEnumerator from this expression.

        public ExchangeEnumerator GetEnumerator(in int current, in int guiding, IOptimizationProblem<int> problem) => // Expose the result of get enumerator through the ExchangeEnumerator contract.
            new(current & ~guiding, guiding & ~current); // Produce the result of GetEnumerator from this expression.

        public int GetDistance(in int first, in int second, IOptimizationProblem<int> problem) => // Expose the result of get distance through the int contract.
            Hamming(first, second); // Produce the result of GetDistance from this expression.
    } // End the fixture scope for ExchangeNeighborhood.

    private sealed class ExchangeOperator : IReversibleMoveOperator<int, int, int> // Provide the IReversibleMoveOperator<int, int, int> contract through ExchangeOperator.
    { // Keep scenario setup and checks for ExchangeOperator together.
        public int CaptureUndo(in int solution, in int move) => solution; // Expose the result of capture undo through the int contract.

        public void Apply(ref int solution, in int move) => solution ^= move; // Apply the selected operation to the supplied candidate or search state.

        public void Undo(ref int solution, in int move, in int undo) => solution = undo; // Restore the state associated with the earlier change using the supplied undo information.
    } // End the fixture scope for ExchangeOperator.
} // End the fixture scope for MissingConstructiveBenchmarks.
