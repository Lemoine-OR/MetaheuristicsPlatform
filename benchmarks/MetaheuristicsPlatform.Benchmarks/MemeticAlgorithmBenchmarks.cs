using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.GeneticAlgorithm; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.Memetic; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.Neighborhood; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.

[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class MemeticAlgorithmBenchmarks // Keep the benchmark operation with the reusable inputs that define its workload.
{ // Keep scenario setup and checks for MemeticAlgorithmBenchmarks together.
    private readonly RandomInitializer _initializer = new(); // Retain the fixture's initializer for use across its operations.
    private readonly TournamentGeneticParentSelectionMethod<int> _selection = new(2); // Retain the fixture's selection for use across its operations.
    private readonly IdentityCrossover _crossover = new(); // Retain the fixture's crossover for use across its operations.
    private readonly NoOpMutation _mutation = new(); // Retain the fixture's mutation for use across its operations.
    private readonly OneStepLocalSearch _localSearch = new(); // Retain the fixture's local search for use across its operations.
    private readonly LinearProblem _problem = new(); // Retain the fixture's problem for use across its operations.
    private readonly ImmutableSolutionCloner<int> _cloner = new(); // Retain the fixture's cloner for use across its operations.

    private readonly GeneticAlgorithmParameters _gaParameters = // Retain the fixture's ga parameters for use across its operations.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            PopulationSize = 32, // Fix the initial population size for this scenario.
            MaximumGenerations = 5, // Bound the number of generations used by this verification workload.
            CrossoverProbability = 0.9, // Set the constructed object's crossover probability before using it.
            MutationProbability = 0.0, // Set the constructed object's mutation probability before using it.
            EliteCount = 1 // Set the constructed object's elite count before using it.
        }; // Keep the completed fixture settings together as one input.

    private readonly MemeticAlgorithmParameters _memeticParameters = // Retain the fixture's memetic parameters for use across its operations.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            GeneticAlgorithm = // Set the constructed object's genetic algorithm before using it.
                new GeneticAlgorithmParameters // Use this value for the genetic algorithm update.
                { // Supply the configuration values before the constructed object is used.
                    PopulationSize = 32, // Fix the initial population size for this scenario.
                    MaximumGenerations = 5, // Bound the number of generations used by this verification workload.
                    CrossoverProbability = 0.9, // Set the constructed object's crossover probability before using it.
                    MutationProbability = 0.0, // Set the constructed object's mutation probability before using it.
                    EliteCount = 1 // Set the constructed object's elite count before using it.
                } // Finish setting the selected fields before passing the constructed object onward.
        }; // Keep the completed fixture settings together as one input.

    [Benchmark(Baseline = true)] // Use this workload as the benchmark ratio reference.
    public double GenerationalGa() // Expose the result of generational ga through the double contract.
    { // Enter the measured operation after fixture setup.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new GenerationalGeneticAlgorithmOptimizer<int>( // Construct the value used for optimizer before invoking its consumers.
                _initializer, // Supply _initializer as input 1 to GenerationalGeneticAlgorithmOptimizer<int>.
                _selection, // Supply _selection as input 2 to GenerationalGeneticAlgorithmOptimizer<int>.
                _crossover, // Supply _crossover as input 3 to GenerationalGeneticAlgorithmOptimizer<int>.
                _mutation); // Supply _mutation as input 4 to GenerationalGeneticAlgorithmOptimizer<int>.

        return optimizer.Optimize( // Return the best recorded fitness to the caller.
            _problem, // Supply the objective, search space, and optimization sense for this run.
            _gaParameters, // Supply _gaParameters as input 2 to Optimize.
            _cloner, // Use the selected cloning policy when a solution snapshot must be retained.
            new MaxEvaluationsStoppingCriterion(10000), // Construct the value consumed as input 4 to Optimize.
            new OptimizationOptions { Seed = 123456UL }).BestFitness; // Use a fixed input stream and return the final best objective as the benchmark result.
    } // Finish the measurement workload after returning its observable result.

    [Benchmark] // Include this operation in the benchmark workload.
    public double MemeticLayerDisabled() // Expose the result of memetic layer disabled through the double contract.
    { // Enter the measured operation after fixture setup.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new MemeticAlgorithmOptimizer<int>( // Construct the value used for optimizer before invoking its consumers.
                _initializer, // Supply _initializer as input 1 to MemeticAlgorithmOptimizer<int>.
                _selection, // Supply _selection as input 2 to MemeticAlgorithmOptimizer<int>.
                _crossover, // Supply _crossover as input 3 to MemeticAlgorithmOptimizer<int>.
                _mutation, // Supply _mutation as input 4 to MemeticAlgorithmOptimizer<int>.
                _localSearch, // Supply _localSearch as input 5 to MemeticAlgorithmOptimizer<int>.
                new ProbabilisticMemeticLocalSearchPolicy(0.0), // Construct the value consumed as input 6 to MemeticAlgorithmOptimizer<int>.
                new LamarckianMemeticLearningPolicy()); // Construct the value consumed as input 7 to MemeticAlgorithmOptimizer<int>.

        return optimizer.Optimize( // Return the best recorded fitness to the caller.
            _problem, // Supply the objective, search space, and optimization sense for this run.
            _memeticParameters, // Supply _memeticParameters as input 2 to Optimize.
            _cloner, // Use the selected cloning policy when a solution snapshot must be retained.
            new MaxEvaluationsStoppingCriterion(10000), // Construct the value consumed as input 4 to Optimize.
            new OptimizationOptions { Seed = 123456UL }).BestFitness; // Use a fixed input stream and return the final best objective as the benchmark result.
    } // Finish the measurement workload after returning its observable result.

    [Benchmark] // Include this operation in the benchmark workload.
    public double MemeticEveryOffspring() // Expose the result of memetic every offspring through the double contract.
    { // Enter the measured operation after fixture setup.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new MemeticAlgorithmOptimizer<int>( // Construct the value used for optimizer before invoking its consumers.
                _initializer, // Supply _initializer as input 1 to MemeticAlgorithmOptimizer<int>.
                _selection, // Supply _selection as input 2 to MemeticAlgorithmOptimizer<int>.
                _crossover, // Supply _crossover as input 3 to MemeticAlgorithmOptimizer<int>.
                _mutation, // Supply _mutation as input 4 to MemeticAlgorithmOptimizer<int>.
                _localSearch, // Supply _localSearch as input 5 to MemeticAlgorithmOptimizer<int>.
                new EveryOffspringMemeticLocalSearchPolicy(), // Construct the value consumed as input 6 to MemeticAlgorithmOptimizer<int>.
                new LamarckianMemeticLearningPolicy()); // Construct the value consumed as input 7 to MemeticAlgorithmOptimizer<int>.

        return optimizer.Optimize( // Return the best recorded fitness to the caller.
            _problem, // Supply the objective, search space, and optimization sense for this run.
            _memeticParameters, // Supply _memeticParameters as input 2 to Optimize.
            _cloner, // Use the selected cloning policy when a solution snapshot must be retained.
            new MaxEvaluationsStoppingCriterion(10000), // Construct the value consumed as input 4 to Optimize.
            new OptimizationOptions { Seed = 123456UL }).BestFitness; // Use a fixed input stream and return the final best objective as the benchmark result.
    } // Finish the measurement workload after returning its observable result.

    private sealed class LinearProblem : IOptimizationProblem<int> // Provide the IOptimizationProblem<int> contract through LinearProblem.
    { // Keep scenario setup and checks for LinearProblem together.
        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.
        public double Evaluate(int solution) => solution; // Compute the objective or decision for the state supplied by the caller.
    } // End the fixture scope for LinearProblem.

    private sealed class RandomInitializer : IGeneticPopulationInitializer<int> // Provide the IGeneticPopulationInitializer<int> contract through RandomInitializer.
    { // Keep scenario setup and checks for RandomInitializer together.
        public int Create( // Construct the  consumed by the caller.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            random.NextInt32(0, 10000); // Draw an integer from the current random source.
    } // End the fixture scope for RandomInitializer.

    private sealed class IdentityCrossover : IGeneticCrossoverMethod<int> // Provide the IGeneticCrossoverMethod<int> contract through IdentityCrossover.
    { // Keep scenario setup and checks for IdentityCrossover together.
        public GeneticOffspringPair<int> Crossover( // Expose the result of crossover through the GeneticOffspringPair<int> contract.
            int firstParent, // Receive the first parent through the int contract.
            int secondParent, // Receive the second parent through the int contract.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            new(firstParent, secondParent); // Produce the result of Crossover from this expression.
    } // End the fixture scope for IdentityCrossover.

    private sealed class NoOpMutation : IGeneticMutationMethod<int> // Provide the IGeneticMutationMethod<int> contract through NoOpMutation.
    { // Keep scenario setup and checks for NoOpMutation together.
        public int Mutate( // Apply the fixture mutation and return the resulting integer value.
            int solution, // Use the solution representation supplied by the caller.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            solution; // Produce the result of Mutate from this expression.
    } // End the fixture scope for NoOpMutation.

    private sealed class OneStepLocalSearch : ILocalSearchProcedure<int> // Provide the ILocalSearchProcedure<int> contract through OneStepLocalSearch.
    { // Keep scenario setup and checks for OneStepLocalSearch together.
        public LocalSearchProcedureResult Improve( // Run the local improvement and report its result through the shared procedure contract.
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            double currentFitness, // Receive the recorded score of the current candidate before proposing an update.
            OptimizationContext<int> context, // Use the context carrying run state and services supplied by the caller.
            ISolutionCloner<int> solutionCloner, // Use the solution snapshot policy supplied by the caller.
            CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
        { // Prepare the local state needed to produce the result of Improve.
            solution--; // Reduce the solution after the current step.

            double objective = // Keep the candidate's scalar objective for the comparison or update below.
                context.Evaluate(solution); // Compute the objective value using the operation and inputs below.

            return new LocalSearchProcedureResult( // Return the local-search outcome and its accounting through the common result contract.
                objective, // Pass the objective value to LocalSearchProcedureResult.
                acceptedMoves: 1, // Set the accepted moves input explicitly for LocalSearchProcedureResult.
                localOptimum: true, // Supply the fixture's local-optimum flag to the returned procedure result.
                context.EvaluateStopping()); // Use the value computed by EvaluateStopping as an input to LocalSearchProcedureResult.
        } // End Improve after resolving its result or failure path.
    } // End the fixture scope for OneStepLocalSearch.
} // End the fixture scope for MemeticAlgorithmBenchmarks.
