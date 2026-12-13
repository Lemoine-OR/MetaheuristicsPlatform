using MetaheuristicsPlatform.Algorithms.Constraints.HomaifarPenaltyGa; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Constraints; // Use the constraint evaluation contracts shared by optimization methods.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.
public sealed class HomaifarPenaltyGaOptimizerTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for HomaifarPenaltyGaOptimizerTests together.
 [Fact] public void Optimize_UsesNativeConstraintContract_AndFactoryCreatesCanonicalType() // Exercise the optimize uses native constraint contract and factory creates canonical type scenario with the fixture below.
 { // Set up the input and exercise the contract under test.
   var problem=CreateProblem(); // Compute the problem definition once for the operations that follow.
   ConstrainedOptimizationResult result=new HomaifarPenaltyGaOptimizer().Optimize(problem,new HomaifarPenaltyGaParameters { MaximumGenerations = 4, ViolationLevelUpperBounds = new IReadOnlyList<double>[] { new[] { 0.1, 1.0, 10.0 } }, PenaltyCoefficients = new IReadOnlyList<double>[] { new[] { 10.0, 100.0, 1000.0 } } },new OptimizationOptions{Seed=11223344UL},cancellationToken: TestContext.Current.CancellationToken); // Keep the result local to the operation that uses it below.
   Assert.True(result.Evaluations>0);Assert.True(double.IsFinite(result.Best.Objective));Assert.True(result.Best.Constraints.TotalViolation>=0.0); // Require the predicate for this scenario to hold.
   Assert.IsType<HomaifarPenaltyGaOptimizer>(MetaheuristicFactory.Create<HomaifarPenaltyGaOptimizer>(MetaheuristicAlgorithmIds.HomaifarPenaltyGa)); // Verify that the returned instance has the expected concrete implementation type.
 } // End the scenario after all assertions have been evaluated.
 private static ContinuousConstrainedOptimizationProblem CreateProblem()=>new(BoundedContinuousSearchSpace.Uniform(2,0.0,1.0),OptimizationSense.Minimize,1,0,static x=>x[0]*x[0]+x[1]*x[1],static(ReadOnlySpan<double> x,Span<double> inequalities,Span<double> equalities)=>{inequalities[0]=1.0-x[0]-x[1];}); // Construct the problem consumed by the caller.
} // End the fixture scope for HomaifarPenaltyGaOptimizerTests.
