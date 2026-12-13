using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.Constraints.EnsembleConstraintHandling; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Constraints; // Use the constraint evaluation contracts shared by optimization methods.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.
[MemoryDiagnoser] public class EnsembleConstraintHandlingOptimizerBenchmarks // Keep the fixture inputs and operations supplied by EnsembleConstraintHandlingOptimizerBenchmarks together.
{ // Keep scenario setup and checks for EnsembleConstraintHandlingOptimizerBenchmarks together.
 private readonly ContinuousConstrainedOptimizationProblem _problem=new(BoundedContinuousSearchSpace.Uniform(4,0.0,1.0),OptimizationSense.Minimize,1,0,static x=>x[0]*x[0]+x[1]*x[1]+x[2]*x[2]+x[3]*x[3],static(ReadOnlySpan<double> x,Span<double> inequalities,Span<double> equalities)=>{inequalities[0]=1.0-x[0]-x[1];}); // Retain the fixture's problem for use across its operations.
 [Benchmark] public double Optimize()=>new EnsembleConstraintHandlingOptimizer().Optimize(_problem,new EnsembleConstraintHandlingParameters { MaximumGenerations = 2, SubpopulationSize = 6, ExchangePeriod = 1 },new OptimizationOptions{Seed=123456UL}).Best.Objective; // Run the configured search using the objective, representation, and controls provided by the caller.
} // End the fixture scope for EnsembleConstraintHandlingOptimizerBenchmarks.
