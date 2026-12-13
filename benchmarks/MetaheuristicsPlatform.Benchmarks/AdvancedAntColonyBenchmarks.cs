using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.AntColony; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.

[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class AdvancedAntColonyBenchmarks // Keep the benchmark operation with the reusable inputs that define its workload.
{ // Keep scenario setup and checks for AdvancedAntColonyBenchmarks together.
    private readonly Model _model = new(); // Retain the fixture's model for use across its operations.
    private readonly Problem _problem = new(); // Retain the fixture's problem for use across its operations.
    private readonly ImmutableSolutionCloner<int> _cloner = new(); // Retain the fixture's cloner for use across its operations.
    private readonly ConstantAntSystemDepositPolicy<int> _deposit = new(0.1); // Retain the fixture's deposit for use across its operations.

    [Benchmark] // Include this operation in the benchmark workload.
    public double AntColonySystem() // Expose the result of ant colony system through the double contract.
    { // Enter the measured operation after fixture setup.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new AntColonySystemOptimizer<int,int,int,Enumerator>( // Construct the value used for optimizer before invoking its consumers.
                _model, // Supply _model as input 1 to AntColonySystemOptimizer<int,int,int,Enumerator>.
                _deposit); // Supply _deposit as input 2 to AntColonySystemOptimizer<int,int,int,Enumerator>.

        return optimizer.Optimize( // Return the best recorded fitness to the caller.
            _problem, // Supply the objective, search space, and optimization sense for this run.
            new AntColonySystemParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                AntCount = 32, // Set the constructed object's ant count before using it.
                MaximumIterations = 5 // Bound the number of search updates this fixture can run.
            }, // Keep the completed fixture settings together as one input.
            _cloner, // Use the selected cloning policy when a solution snapshot must be retained.
            new MaxEvaluationsStoppingCriterion(10000), // Construct the value consumed as input 4 to Optimize.
            new OptimizationOptions { Seed = 123456UL }).BestFitness; // Use a fixed input stream and return the final best objective as the benchmark result.
    } // Finish the measurement workload after returning its observable result.

    [Benchmark] // Include this operation in the benchmark workload.
    public double MaxMinAntSystem() // Expose the result of max min ant system through the double contract.
    { // Enter the measured operation after fixture setup.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new MaxMinAntSystemOptimizer<int,int,int,Enumerator>( // Construct the value used for optimizer before invoking its consumers.
                _model, // Supply _model as input 1 to MaxMinAntSystemOptimizer<int,int,int,Enumerator>.
                _deposit); // Supply _deposit as input 2 to MaxMinAntSystemOptimizer<int,int,int,Enumerator>.

        return optimizer.Optimize( // Return the best recorded fitness to the caller.
            _problem, // Supply the objective, search space, and optimization sense for this run.
            new MaxMinAntSystemParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                AntCount = 32, // Set the constructed object's ant count before using it.
                MaximumIterations = 5 // Bound the number of search updates this fixture can run.
            }, // Keep the completed fixture settings together as one input.
            _cloner, // Use the selected cloning policy when a solution snapshot must be retained.
            new MaxEvaluationsStoppingCriterion(10000), // Construct the value consumed as input 4 to Optimize.
            new OptimizationOptions { Seed = 123456UL }).BestFitness; // Use a fixed input stream and return the final best objective as the benchmark result.
    } // Finish the measurement workload after returning its observable result.

    private sealed class Problem : IOptimizationProblem<int> // Provide the IOptimizationProblem<int> contract through Problem.
    { // Keep scenario setup and checks for Problem together.
        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.
        public double Evaluate(int solution) => Math.Abs(100 - solution) + 1.0; // Compute the objective or decision for the state supplied by the caller.
    } // End the fixture scope for Problem.

    private struct Enumerator : IAntColonyCandidateEnumerator<int> // Provide the IAntColonyCandidateEnumerator<int> contract through Enumerator.
    { // Keep scenario setup and checks for Enumerator together.
        private int _i; // Keep the i as state owned by this type.
        public bool MoveNext(out int component) // Expose the result of move next through the bool contract.
        { // Prepare the local state needed to produce the result of MoveNext.
            _i++; // Advance the i after processing the current value.
            if (_i <= 4) // Enter this case when the value reaches the lower side of the comparison boundary.
            { // Keep the work that depends on this condition within the guarded path.
                component = _i; // Set the component for later work on this path.
                return true; // Report the affirmative outcome for this path.
            } // Rejoin the enclosing operation after handling this condition.
            component = 0; // Set the component for later work on this path.
            return false; // Report the negative outcome for this path.
        } // End MoveNext after resolving its result or failure path.
    } // End the fixture scope for Enumerator.

    private sealed class Model : // Keep the fixture inputs and operations supplied by Model together.
        IAntColonyConstructionModel<int,int,int,Enumerator> // Provide the IAntColonyConstructionModel<int,int,int,Enumerator> contract through this implementation.
    { // Keep scenario setup and checks for Model together.
        public int CreateInitialSolution(IOptimizationProblem<int> problem, IRandomSource random) => 0; // Construct the initial solution consumed by the caller.
        public bool IsComplete(in int solution, IOptimizationProblem<int> problem) => solution >= 100; // Expose the result of is complete through the bool contract.
        public Enumerator GetCandidateEnumerator(in int solution, IOptimizationProblem<int> problem) => new(); // Expose the result of get candidate enumerator through the Enumerator contract.
        public int GetPheromoneKey(in int solution, in int component, IOptimizationProblem<int> problem) => (solution * 10) + component; // Expose the result of get pheromone key through the int contract.
        public double EvaluateHeuristic(in int solution, in int component, IOptimizationProblem<int> problem) => 1.0 / (1.0 + Math.Abs(100 - (solution + component))); // Expose the result of evaluate heuristic through the double contract.
        public void ApplyComponent(ref int solution, in int component, IOptimizationProblem<int> problem) => solution += component; // Perform apply component using the supplied inputs.
    } // End the fixture scope for Model.
} // End the fixture scope for AdvancedAntColonyBenchmarks.
