using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.ImperialistCompetitiveAlgorithm; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.
[MemoryDiagnoser] public class ICAScientificBenchmarks { private readonly ContinuousOptimizationProblem _problem=new(BoundedContinuousSearchSpace.Uniform(30,-5.0,5.0),OptimizationSense.Minimize,Sphere); private readonly ArraySolutionCloner<double> _cloner=new(); private readonly ImperialistCompetitiveAlgorithmParameters _parameters=new(){PopulationSize=20,MaximumIterations=10}; [Benchmark] public double Optimize()=>new ImperialistCompetitiveAlgorithmOptimizer().Optimize(_problem,_parameters,_cloner,new MaxEvaluationsStoppingCriterion(10000),new OptimizationOptions{Seed=123456UL}).BestFitness; // Expose the result of optimize through the double contract.
    private static double Sphere(ReadOnlySpan<double> x) { double sum=0.0; for(int i=0;i<x.Length;i++)sum+=x[i]*x[i]; return sum; } // Keep this compact implementation of Sphere within its method scope.
} // End the fixture scope for ICAScientificBenchmarks.
