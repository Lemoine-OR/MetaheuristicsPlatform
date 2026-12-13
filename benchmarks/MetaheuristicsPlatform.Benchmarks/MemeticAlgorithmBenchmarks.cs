using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.GeneticAlgorithm; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.Memetic; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.Neighborhood; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.

[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class MemeticAlgorithmBenchmarks
{ // Keep scenario setup and checks for MemeticAlgorithmBenchmarks together.
    private readonly RandomInitializer _initializer = new();
    private readonly TournamentGeneticParentSelectionMethod<int> _selection = new(2);
    private readonly IdentityCrossover _crossover = new();
    private readonly NoOpMutation _mutation = new();
    private readonly OneStepLocalSearch _localSearch = new();
    private readonly LinearProblem _problem = new();
    private readonly ImmutableSolutionCloner<int> _cloner = new();

    private readonly GeneticAlgorithmParameters _gaParameters =
        new()
        { // Supply the configuration values before the constructed object is used.
            PopulationSize = 32,
            MaximumGenerations = 5,
            CrossoverProbability = 0.9,
            MutationProbability = 0.0,
            EliteCount = 1
        };

    private readonly MemeticAlgorithmParameters _memeticParameters =
        new()
        { // Supply the configuration values before the constructed object is used.
            GeneticAlgorithm =
                new GeneticAlgorithmParameters
                { // Supply the configuration values before the constructed object is used.
                    PopulationSize = 32,
                    MaximumGenerations = 5,
                    CrossoverProbability = 0.9,
                    MutationProbability = 0.0,
                    EliteCount = 1
                } // Finish setting the selected fields before passing the constructed object onward.
        };

    [Benchmark(Baseline = true)]
    public double GenerationalGa()
    {
        var optimizer =
            new GenerationalGeneticAlgorithmOptimizer<int>(
                _initializer,
                _selection,
                _crossover,
                _mutation);

        return optimizer.Optimize(
            _problem, // Supply the objective, search space, and optimization sense for this run.
            _gaParameters,
            _cloner, // Use the selected cloning policy when a solution snapshot must be retained.
            new MaxEvaluationsStoppingCriterion(10000),
            new OptimizationOptions { Seed = 123456UL }).BestFitness; // Use a fixed input stream and return the final best objective as the benchmark result.
    }

    [Benchmark] // Include this operation in the benchmark workload.
    public double MemeticLayerDisabled()
    {
        var optimizer =
            new MemeticAlgorithmOptimizer<int>(
                _initializer,
                _selection,
                _crossover,
                _mutation,
                _localSearch,
                new ProbabilisticMemeticLocalSearchPolicy(0.0),
                new LamarckianMemeticLearningPolicy());

        return optimizer.Optimize(
            _problem, // Supply the objective, search space, and optimization sense for this run.
            _memeticParameters,
            _cloner, // Use the selected cloning policy when a solution snapshot must be retained.
            new MaxEvaluationsStoppingCriterion(10000),
            new OptimizationOptions { Seed = 123456UL }).BestFitness; // Use a fixed input stream and return the final best objective as the benchmark result.
    }

    [Benchmark] // Include this operation in the benchmark workload.
    public double MemeticEveryOffspring()
    {
        var optimizer =
            new MemeticAlgorithmOptimizer<int>(
                _initializer,
                _selection,
                _crossover,
                _mutation,
                _localSearch,
                new EveryOffspringMemeticLocalSearchPolicy(),
                new LamarckianMemeticLearningPolicy());

        return optimizer.Optimize(
            _problem, // Supply the objective, search space, and optimization sense for this run.
            _memeticParameters,
            _cloner, // Use the selected cloning policy when a solution snapshot must be retained.
            new MaxEvaluationsStoppingCriterion(10000),
            new OptimizationOptions { Seed = 123456UL }).BestFitness; // Use a fixed input stream and return the final best objective as the benchmark result.
    }

    private sealed class LinearProblem : IOptimizationProblem<int>
    { // Keep scenario setup and checks for LinearProblem together.
        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.
        public double Evaluate(int solution) => solution;
    } // End the fixture scope for LinearProblem.

    private sealed class RandomInitializer : IGeneticPopulationInitializer<int>
    { // Keep scenario setup and checks for RandomInitializer together.
        public int Create(
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            random.NextInt32(0, 10000);
    } // End the fixture scope for RandomInitializer.

    private sealed class IdentityCrossover : IGeneticCrossoverMethod<int>
    { // Keep scenario setup and checks for IdentityCrossover together.
        public GeneticOffspringPair<int> Crossover(
            int firstParent,
            int secondParent,
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            new(firstParent, secondParent);
    } // End the fixture scope for IdentityCrossover.

    private sealed class NoOpMutation : IGeneticMutationMethod<int>
    { // Keep scenario setup and checks for NoOpMutation together.
        public int Mutate(
            int solution,
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            solution;
    } // End the fixture scope for NoOpMutation.

    private sealed class OneStepLocalSearch : ILocalSearchProcedure<int>
    { // Keep scenario setup and checks for OneStepLocalSearch together.
        public LocalSearchProcedureResult Improve(
            ref int solution,
            double currentFitness,
            OptimizationContext<int> context,
            ISolutionCloner<int> solutionCloner,
            CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
        {
            solution--;

            double objective = // Keep the candidate's scalar objective for the comparison or update below.
                context.Evaluate(solution);

            return new LocalSearchProcedureResult(
                objective,
                acceptedMoves: 1,
                localOptimum: true,
                context.EvaluateStopping());
        }
    } // End the fixture scope for OneStepLocalSearch.
} // End the fixture scope for MemeticAlgorithmBenchmarks.
