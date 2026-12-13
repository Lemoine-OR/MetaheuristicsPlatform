using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.AntColony; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.

[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class AntSystemBenchmarks // Keep the benchmark operation with the reusable inputs that define its workload.
{ // Keep scenario setup and checks for AntSystemBenchmarks together.
    private readonly AntSystemOptimizer<int, int, int, CandidateEnumerator> // Retain the fixture's optimizer for use across its operations.
        _optimizer = // Supply the initializer used before this value is subsequently accessed.
        new( // Construct the value used for optimizer before invoking its consumers.
            new ConstructionModel(), // Construct the value consumed as input 1 to the enclosing constructor.
            new ConstantAntSystemDepositPolicy<int>()); // Construct the value consumed as input 2 to the enclosing constructor.

    private readonly Problem _problem = new(); // Retain the fixture's problem for use across its operations.
    private readonly ImmutableSolutionCloner<int> _cloner = new(); // Retain the fixture's cloner for use across its operations.

    [Benchmark] // Include this operation in the benchmark workload.
    public double CanonicalAntSystem() // Expose the result of canonical ant system through the double contract.
    { // Enter the measured operation after fixture setup.
        return _optimizer.Optimize( // Return the best recorded fitness to the caller.
            _problem, // Supply the objective, search space, and optimization sense for this run.
            new AntSystemParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                AntCount = 32, // Set the constructed object's ant count before using it.
                MaximumIterations = 10, // Bound the number of search updates this fixture can run.
                Alpha = 1.0, // Set the constructed object's alpha before using it.
                Beta = 2.0, // Set the constructed object's beta before using it.
                EvaporationRate = 0.5 // Set the constructed object's evaporation rate before using it.
            }, // Keep the completed fixture settings together as one input.
            _cloner, // Use the selected cloning policy when a solution snapshot must be retained.
            new MaxEvaluationsStoppingCriterion(10000), // Construct the value consumed as input 4 to Optimize.
            new OptimizationOptions { Seed = 123456UL }).BestFitness; // Use a fixed input stream and return the final best objective as the benchmark result.
    } // Finish the measurement workload after returning its observable result.

    private sealed class Problem : IOptimizationProblem<int> // Provide the IOptimizationProblem<int> contract through Problem.
    { // Keep scenario setup and checks for Problem together.
        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.

        public double Evaluate(int solution) => // Score the fixture's integer representation through its objective contract.
            Math.Abs(100 - solution) + 1.0; // Use the magnitude so the sign does not affect this quantity.
    } // End the fixture scope for Problem.

    private struct CandidateEnumerator : // Keep the fixture inputs and operations supplied by CandidateEnumerator together.
        IAntColonyCandidateEnumerator<int> // Provide the IAntColonyCandidateEnumerator<int> contract through this implementation.
    { // Keep scenario setup and checks for CandidateEnumerator together.
        private int _index; // Retain the fixture's index for use across its operations.

        public bool MoveNext(out int component) // Expose the result of move next through the bool contract.
        { // Prepare the local state needed to produce the result of MoveNext.
            _index++; // Advance the index after processing the current value.

            if (_index <= 4) // Enter this case when the value reaches the lower side of the comparison boundary.
            { // Keep the work that depends on this condition within the guarded path.
                component = _index; // Set the component for later work on this path.
                return true; // Report the affirmative outcome for this path.
            } // Rejoin the enclosing operation after handling this condition.

            component = default; // Set the component for later work on this path.
            return false; // Report the negative outcome for this path.
        } // End MoveNext after resolving its result or failure path.
    } // End the fixture scope for CandidateEnumerator.

    private sealed class ConstructionModel : // Keep the fixture inputs and operations supplied by ConstructionModel together.
        IAntColonyConstructionModel<int, int, int, CandidateEnumerator> // Provide the IAntColonyConstructionModel<int, int, int, CandidateEnumerator> contract through this implementation.
    { // Keep scenario setup and checks for ConstructionModel together.
        public int CreateInitialSolution( // Construct the initial solution consumed by the caller.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => 0; // Use the supplied random stream so this operation participates in the caller's stochastic sequence.

        public bool IsComplete( // Expose the predicate used to decide whether the current operation has finished.
            in int solution, // Read the integer fixture state without replacing it.
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            solution >= 100; // Produce the result of IsComplete from this expression.

        public CandidateEnumerator GetCandidateEnumerator( // Expose the result of get candidate enumerator through the CandidateEnumerator contract.
            in int solution, // Read the integer fixture state without replacing it.
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            new(); // Start with a freshly constructed value using its default configuration.

        public int GetPheromoneKey( // Expose the result of get pheromone key through the int contract.
            in int solution, // Read the integer fixture state without replacing it.
            in int component, // Receive the component through the int contract.
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            ((solution % 32) * 10) + component; // Produce the result of GetPheromoneKey from this expression.

        public double EvaluateHeuristic( // Expose the result of evaluate heuristic through the double contract.
            in int solution, // Read the integer fixture state without replacing it.
            in int component, // Receive the component through the int contract.
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            component; // Produce the result of EvaluateHeuristic from this expression.

        public void ApplyComponent( // Perform apply component using the supplied inputs.
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            in int component, // Receive the component through the int contract.
            IOptimizationProblem<int> problem) => // Receive the objective and direction contract for the integer fixture.
            solution += component; // Accumulate this contribution in the solution representation.
    } // End the fixture scope for ConstructionModel.
} // End the fixture scope for AntSystemBenchmarks.
