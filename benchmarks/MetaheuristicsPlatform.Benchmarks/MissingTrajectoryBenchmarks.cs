using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.Acceptance; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.SA; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.TA; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.TS; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Neighborhoods; // Use the shared neighborhood definition and candidate enumeration contracts.
using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using MetaheuristicsPlatform.Trajectory.Moves; // Use the platform contracts for proposing, evaluating, and applying moves.

namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.

/// <summary>
/// Compares each optimizer against its own reference on a seeded integer landscape
/// with a bounded evaluation budget and the same exact candidate objective for all methods.
/// </summary>
[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class MissingTrajectoryBenchmarks // Keep the benchmark operation with the reusable inputs that define its workload.
{ // Keep scenario setup and checks for MissingTrajectoryBenchmarks together.
    private const int DomainSize = 4096; // Retain the fixture's domain size for use across its operations.
    private const int MoveCount = 16; // Retain the fixture's move count for use across its operations.
    private const int InitialSolution = 3500; // Retain the fixture's initial solution for use across its operations.

    private readonly RuggedRingProblem _problem = new(); // Retain the fixture's problem for use across its operations.
    private readonly ImmutableSolutionCloner<int> _cloner = new(); // Retain the fixture's cloner for use across its operations.
    private readonly OptimizationOptions _options = new() { Seed = 123456UL }; // Retain the fixture's options for use across its operations.
    private readonly RingNeighborhood _neighborhood = new(); // Retain the fixture's neighborhood for use across its operations.
    private readonly RingMoves _moves = new(); // Retain the fixture's moves for use across its operations.
    private readonly RingTabuAttributes _attributes = new(); // Retain the fixture's attributes for use across its operations.
    private readonly SimulatedAnnealingParameters _annealing = new() // Retain the fixture's annealing for use across its operations.
    { // Supply the configuration values before the constructed object is used.
        InitialTemperature = 100, // Set the constructed object's initial temperature before using it.
        StopAtMinimumTemperature = false // Set the constructed object's stop at minimum temperature before using it.
    }; // Keep the completed fixture settings together as one input.
    private readonly ThresholdAcceptingParameters _threshold = new() // Retain the fixture's threshold for use across its operations.
    { // Supply the configuration values before the constructed object is used.
        InitialThreshold = 80, // Set the constructed object's initial threshold before using it.
        StopAtMinimumThreshold = false // Set the constructed object's stop at minimum threshold before using it.
    }; // Keep the completed fixture settings together as one input.
    private readonly GreatDelugeParameters _deluge = new(); // Retain the fixture's deluge for use across its operations.
    private readonly RecordToRecordTravelParameters _record = new() { Deviation = 80 }; // Retain the fixture's record for use across its operations.
    private readonly LateAcceptanceParameters _late = new() { HistoryLength = 32 }; // Retain the fixture's late for use across its operations.
    private readonly DemonAcceptanceParameters _demon = new() { InitialCredit = 80 }; // Retain the fixture's demon for use across its operations.
    private readonly TabuSearchParameters _tabu = new(); // Retain the fixture's tabu for use across its operations.
    private readonly ReactiveTabuSearchParameters _reactive = new() { MaximumTabuTenure = 12 }; // Retain the fixture's reactive for use across its operations.
    private MaxEvaluationsStoppingCriterion _stopping = null!; // Retain the fixture's stopping for use across its operations.

    [Params(1024, 8192)] // Measure separate cases for the supplied parameter values.
    public int EvaluationBudget { get; set; } // Expose the evaluation budget through the declared property accessors.

    [GlobalSetup] // Prepare fixture state outside the timed benchmark iterations.
    public void Setup() => _stopping = new MaxEvaluationsStoppingCriterion(EvaluationBudget); // Perform setup using the supplied inputs.

    [Benchmark(Description = "simulated-annealing-metropolis")] // Register this operation as a measured workload.
    public OptimizationResult<int> SimulatedAnnealing() => // Expose the result of simulated annealing through the OptimizationResult<int> contract.
        Run(new SimulatedAnnealingOptimizer<int, int, int>( // Execute the configured operation with the inputs provided here.
            new DelegateSimulatedAnnealingInitialSolutionGenerator<int>(Initial), // Construct the value consumed as input 1 to SimulatedAnnealingOptimizer<int, int, int>.
            _neighborhood, _moves, _moves), _annealing); // Supply _neighborhood as input 2 to SimulatedAnnealingOptimizer<int, int, int>.

    [Benchmark(Description = "threshold-accepting-dueck-scheuer-1990")] // Register this operation as a measured workload.
    public OptimizationResult<int> ThresholdAccepting() => // Expose the result of threshold accepting through the OptimizationResult<int> contract.
        Run(new ThresholdAcceptingOptimizer<int, int, int>( // Execute the configured operation with the inputs provided here.
            new DelegateThresholdAcceptingInitialSolutionGenerator<int>(Initial), // Construct the value consumed as input 1 to ThresholdAcceptingOptimizer<int, int, int>.
            _neighborhood, _moves, _moves), _threshold); // Supply _neighborhood as input 2 to ThresholdAcceptingOptimizer<int, int, int>.

    [Benchmark(Description = "great-deluge-dueck-1993")] // Register this operation as a measured workload.
    public OptimizationResult<int> GreatDeluge() => // Expose the result of great deluge through the OptimizationResult<int> contract.
        Run(new GreatDelugeOptimizer<int, int, int>( // Execute the configured operation with the inputs provided here.
            new DelegateAcceptanceTrajectoryInitialSolutionGenerator<int>(Initial), // Construct the value consumed as input 1 to GreatDelugeOptimizer<int, int, int>.
            _neighborhood, _moves, _moves), _deluge); // Supply _neighborhood as input 2 to GreatDelugeOptimizer<int, int, int>.

    [Benchmark(Description = "record-to-record-travel-dueck-1993")] // Register this operation as a measured workload.
    public OptimizationResult<int> RecordToRecordTravel() => // Expose the result of record to record travel through the OptimizationResult<int> contract.
        Run(new RecordToRecordTravelOptimizer<int, int, int>( // Execute the configured operation with the inputs provided here.
            new DelegateAcceptanceTrajectoryInitialSolutionGenerator<int>(Initial), // Construct the value consumed as input 1 to RecordToRecordTravelOptimizer<int, int, int>.
            _neighborhood, _moves, _moves), _record); // Supply _neighborhood as input 2 to RecordToRecordTravelOptimizer<int, int, int>.

    [Benchmark(Description = "late-acceptance-hill-climbing-burke-bykov-2017")] // Register this operation as a measured workload.
    public OptimizationResult<int> LateAcceptanceHillClimbing() => // Expose the result of late acceptance hill climbing through the OptimizationResult<int> contract.
        Run(new LateAcceptanceHillClimbingOptimizer<int, int, int>( // Execute the configured operation with the inputs provided here.
            new DelegateAcceptanceTrajectoryInitialSolutionGenerator<int>(Initial), // Construct the value consumed as input 1 to LateAcceptanceHillClimbingOptimizer<int, int, int>.
            _neighborhood, _moves, _moves), _late); // Supply _neighborhood as input 2 to LateAcceptanceHillClimbingOptimizer<int, int, int>.

    [Benchmark(Description = "demon-based-acceptance-talbi-2009")] // Register this operation as a measured workload.
    public OptimizationResult<int> DemonBasedAcceptance() => // Expose the result of demon based acceptance through the OptimizationResult<int> contract.
        Run(new DemonBasedAcceptanceOptimizer<int, int, int>( // Execute the configured operation with the inputs provided here.
            new DelegateAcceptanceTrajectoryInitialSolutionGenerator<int>(Initial), // Construct the value consumed as input 1 to DemonBasedAcceptanceOptimizer<int, int, int>.
            _neighborhood, _moves, _moves), _demon); // Supply _neighborhood as input 2 to DemonBasedAcceptanceOptimizer<int, int, int>.

    [Benchmark(Description = "tabu-search-glover")] // Register this operation as a measured workload.
    public OptimizationResult<int> TabuSearch() => // Expose the result of tabu search through the OptimizationResult<int> contract.
        Run(new TabuSearchOptimizer<int, int, int, int, RingEnumerator>( // Execute the configured operation with the inputs provided here.
            new DelegateTabuSearchInitialSolutionGenerator<int>(Initial), // Construct the value consumed as input 1 to TabuSearchOptimizer<int, int, int, int, RingEnumerator>.
            _neighborhood, _moves, _attributes, _moves), _tabu); // Supply _neighborhood as input 2 to TabuSearchOptimizer<int, int, int, int, RingEnumerator>.

    [Benchmark(Description = "reactive-tabu-search-battiti-tecchiolli-1994")] // Register this operation as a measured workload.
    public OptimizationResult<int> ReactiveTabuSearch() => // Expose the result of reactive tabu search through the OptimizationResult<int> contract.
        Run(new ReactiveTabuSearchOptimizer<int, int, int, int, RingEnumerator>( // Execute the configured operation with the inputs provided here.
            new DelegateTabuSearchInitialSolutionGenerator<int>(Initial), // Construct the value consumed as input 1 to ReactiveTabuSearchOptimizer<int, int, int, int, RingEnumerator>.
            _neighborhood, _moves, _attributes, // Supply _neighborhood as input 2 to ReactiveTabuSearchOptimizer<int, int, int, int, RingEnumerator>.
            new DelegateTabuSearchSolutionSignatureProvider<int>(static (in int position) => (ulong)position), // Construct the value consumed as input 5 to ReactiveTabuSearchOptimizer<int, int, int, int, RingEnumerator>.
            _moves), _reactive); // Supply _moves as input 6 to ReactiveTabuSearchOptimizer<int, int, int, int, RingEnumerator>.

    private OptimizationResult<int> Run<TParameters>( // Run the scenario with the fixture inputs and report its observed result.
        IMetaheuristic<int, TParameters> optimizer, // Receive the optimizer through the IMetaheuristic<int, TParameters> contract.
        TParameters parameters) // Use the method-specific settings supplied by the caller.
        where TParameters : IMetaheuristicParameters // Require TParameters to satisfy the operations used by this generic implementation.
    { // Prepare the local state needed to produce the result of Run.
        return optimizer.Optimize(_problem, parameters, _cloner, _stopping, _options); // Return the result produced by Optimize directly to the caller.
    } // End Run after resolving its result or failure path.

    private static int Initial(IOptimizationProblem<int> problem, IRandomSource random) => InitialSolution; // Expose the result of initial through the int contract.

    private static int Candidate(int solution, int move) => (solution + move) & (DomainSize - 1); // Expose the result of candidate through the int contract.

    private static int Step(int index) => (index & 1) == 0 ? (index / 2) + 1 : -((index / 2) + 1); // Expose the result of step through the int contract.

    private sealed class RuggedRingProblem : IOptimizationProblem<int> // Provide the IOptimizationProblem<int> contract through RuggedRingProblem.
    { // Keep scenario setup and checks for RuggedRingProblem together.
        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.

        public double Evaluate(int solution) => Objective(solution); // Compute the objective or decision for the state supplied by the caller.

        public static double Objective(int solution) // Expose the result of objective through the double contract.
        { // Prepare the local state needed to produce the result of Objective.
            // The ring wraps both moves and distance. The bounded ripple creates local minima near the target.
            int distance = Math.Abs(solution - 777); // Compute the computed distance once for the operations that follow.
            distance = Math.Min(distance, DomainSize - distance); // Update the computed distance for the current search step.
            int ripple = ((1031 * solution) % 257) * 32; // Keep the ripple local to the operation that uses it below.
            return (distance * distance) + ripple; // Return the computed value without retaining local intermediate state.
        } // End Objective after resolving its result or failure path.
    } // End the fixture scope for RuggedRingProblem.

    private sealed class RingNeighborhood : // Keep the fixture inputs and operations supplied by RingNeighborhood together.
        IStochasticNeighborhood<int, int>, // Provide the IStochasticNeighborhood<int, int> contract through this implementation.
        IEnumeratedNeighborhood<int, int, RingEnumerator> // Provide the IEnumeratedNeighborhood<int, int, RingEnumerator> contract through this implementation.
    { // Keep scenario setup and checks for RingNeighborhood together.
        public bool TrySampleMove(in int solution, IRandomSource random, out int move) // Attempt sample move and expose the outcome to the caller.
        { // Attempt the operation while keeping an explicit outcome for the caller.
            move = Step(random.NextInt32(MoveCount)); // Replace the move with the value returned by Step.
            return true; // Report that the attempted operation succeeded.
        } // Return the outcome after resolving the method's success and failure paths.

        public RingEnumerator GetEnumerator(in int solution) => new(); // Expose the result of get enumerator through the RingEnumerator contract.
    } // End the fixture scope for RingNeighborhood.

    private struct RingEnumerator : INeighborhoodEnumerator<int> // Provide the INeighborhoodEnumerator<int> contract through RingEnumerator.
    { // Keep scenario setup and checks for RingEnumerator together.
        private int _index; // Retain the fixture's index for use across its operations.

        public bool MoveNext(out int move) // Expose the result of move next through the bool contract.
        { // Prepare the local state needed to produce the result of MoveNext.
            if (_index == MoveCount) // Apply the case that requires these values to match.
            { // Apply the case selected by the size of the inputs or current state.
                move = default; // Set the move for later work on this path.
                return false; // Report the negative outcome for this path.
            } // Finish processing the size-dependent case.

            move = Step(_index++); // Replace the move with the value returned by Step.
            return true; // Report the affirmative outcome for this path.
        } // End MoveNext after resolving its result or failure path.
    } // End the fixture scope for RingEnumerator.

    private sealed class RingMoves : IReversibleMoveOperator<int, int, int>, IMoveObjectiveDeltaEvaluator<int, int> // Provide the IReversibleMoveOperator<int, int, int> contract through RingMoves.
    { // Keep scenario setup and checks for RingMoves together.
        public int CaptureUndo(in int solution, in int move) => solution; // Expose the result of capture undo through the int contract.

        public void Apply(ref int solution, in int move) => solution = Candidate(solution, move); // Apply the selected operation to the supplied candidate or search state.

        public void Undo(ref int solution, in int move, in int undo) => solution = undo; // Restore the state associated with the earlier change using the supplied undo information.

        public bool TryEvaluateCandidateObjective(in int solution, double currentObjective, in int move, // Attempt evaluate candidate objective and expose the outcome to the caller.
            out double candidateObjective) // Use the proposed candidate objective supplied by the caller.
        { // Attempt the operation while keeping an explicit outcome for the caller.
            candidateObjective = RuggedRingProblem.Objective(Candidate(solution, move)); // Update the proposed candidate objective for the current search step.
            return true; // Report that the attempted operation succeeded.
        } // Return the outcome after resolving the method's success and failure paths.
    } // End the fixture scope for RingMoves.

    private sealed class RingTabuAttributes : ITabuAttributeProvider<int, int, int> // Provide the ITabuAttributeProvider<int, int, int> contract through RingTabuAttributes.
    { // Keep scenario setup and checks for RingTabuAttributes together.
        public int GetCandidateAttribute(in int solution, in int move) => Candidate(solution, move); // Expose the result of get candidate attribute through the int contract.

        public int GetAttributeToForbid(in int solution, in int move) => solution; // Expose the result of get attribute to forbid through the int contract.
    } // End the fixture scope for RingTabuAttributes.
} // End the fixture scope for MissingTrajectoryBenchmarks.
