using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.MultiVerseOptimizer; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.
[MemoryDiagnoser] public class MVOScientificBenchmarks { private readonly ContinuousOptimizationProblem _problem=new(BoundedContinuousSearchSpace.Uniform(30,-5.0,5.0),OptimizationSense.Minimize,ShiftedSphere); private readonly ArraySolutionCloner<double> _cloner=new(); private readonly MultiVerseOptimizerParameters _parameters=new(){PopulationSize=20,MaximumIterations=10}; [Benchmark] public double Optimize()=>new MultiVerseOptimizer().Optimize(_problem,_parameters,_cloner,new MaxEvaluationsStoppingCriterion(10000),new OptimizationOptions{Seed=123456UL}).BestFitness; // Expose the result of optimize through the double contract.
    private static double ShiftedSphere(ReadOnlySpan<double> x) { double sum=0.0; for(int i=0;i<x.Length;i++)sum+=x[i]*x[i]; return 1.0+sum; } // Evaluate the shifted sphere fixture by adding one to the sum of squared coordinates.
} // End the fixture scope for MVOScientificBenchmarks.
