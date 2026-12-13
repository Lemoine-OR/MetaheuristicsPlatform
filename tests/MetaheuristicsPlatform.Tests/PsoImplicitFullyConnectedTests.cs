using MetaheuristicsPlatform.Algorithms.PSO; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Dynamics; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Execution; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Social; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class PsoImplicitFullyConnectedTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for PsoImplicitFullyConnectedTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void GraphlessSocialContext_RejectsExplicitGraphAccess() // Verify the scenario for graphless social context rejects explicit graph access.
    { // Set up the input and exercise the contract under test.
        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new PsoSocialContext( // Construct the value used for the context carrying run state and services before invoking its consumers.
                new double[8], // Allocate the array that will hold the context carrying run state and services.
                new double[8], // Allocate the array that will hold the context carrying run state and services.
                new double[2], // Allocate the array that will hold the context carrying run state and services.
                swarmSize: 2, // Set the swarm size input explicitly for PsoSocialContext.
                dimension: 4, // Set the dimension input explicitly for PsoSocialContext.
                OptimizationSense.Minimize); // Read the minimize value for PsoSocialContext.

        Assert.False(context.HasGraph); // Require the predicate for this rejection case to be false.

        Assert.Throws<InvalidOperationException>( // Check how the operation rejects this invalid input or state.
            () => _ = context.Graph); // Defer the invalid call until the assertion can observe its exception.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void FullyConnectedCanonical_SequentialAndParallelRemainEquivalent() // Verify the scenario for fully connected canonical sequential and parallel remain equivalent.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> sequential = // Keep the sequential local to the operation that uses it below.
            Run(PsoExecutionMode.Sequential); // Use the result of Run as the sequential for subsequent work.

        OptimizationResult<double[]> parallel = // Keep the parallel local to the operation that uses it below.
            Run(PsoExecutionMode.Parallel); // Use the result of Run as the parallel for subsequent work.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            sequential.BestFitness, // Supply the expected value from the fixture's contract.
            parallel.BestFitness); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            sequential.BestSolution, // Supply the expected value from the fixture's contract.
            parallel.BestSolution); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationResult<double[]> Run( // Run the scenario with the fixture inputs and report its observed result.
        PsoExecutionMode mode) // Receive the mode through the PsoExecutionMode contract.
    { // Prepare the local state needed to produce the result of Run.
        var problem = // Keep the problem local to the operation that uses it below.
            new ContinuousOptimizationProblem( // Construct the value used for the problem definition before invoking its consumers.
                BoundedContinuousSearchSpace.Uniform( // Use the same lower and upper bounds for every decision coordinate.
                    16, // Size this bounded fixture to the required number of coordinates.
                    -5.12, // Apply the same lower endpoint to every decision coordinate.
                    5.12), // Apply the same upper endpoint to every decision coordinate.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                static position => // Supply a callback that the enclosing operation invokes with its current input.
                { // Keep the callback's work scoped to the current invocation.
                    double sum = 0.0; // Initialize the running sum before accumulating contributions.

                    for (int i = 0; // Process the indexed range using i to select the current entry.
                         i < position.Length; // Keep this pass within the range ending at position.Length.
                         i++) // Advance the traversal index only after processing the current entry.
                    { // Process the current item selected by the i index.
                        sum += // Accumulate this contribution in the running sum.
                            position[i] * // Use this value as a factor in the product.
                            position[i]; // Use this value as a factor in the product.
                    } // Finish the current indexed update before advancing i.

                    return sum; // Return the running sum to the caller.
                }, // Finish the fixture input before running or checking the operation.
                supportsParallelEvaluation: true); // Set the supports parallel evaluation input explicitly for ContinuousOptimizationProblem.

        return new ParticleSwarmOptimizer().Optimize( // Return the result of the operation configured by the following arguments.
            problem, // Supply the objective, search space, and optimization sense for this run.
            new PsoParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                SwarmSize = 64, // Set the constructed object's swarm size before using it.
                Topology = // Set the constructed object's topology before using it.
                    new FullyConnectedTopology(), // Use this value for the topology update.
                InfluencePolicy = // Set the constructed object's influence policy before using it.
                    new CanonicalBestInfluencePolicy( // Use this value for the influence policy update.
                        2.05, // Supply this fixed value at argument 1 of CanonicalBestInfluencePolicy.
                        2.05), // Supply this fixed value at argument 2 of CanonicalBestInfluencePolicy.
                VelocityDynamics = // Set the constructed object's velocity dynamics before using it.
                    new ClercKennedyConstrictionDynamics( // Use this value for the velocity dynamics update.
                        4.10), // Supply this fixed value at argument 1 of ClercKennedyConstrictionDynamics.
                Execution = // Select the execution policy used by this test or benchmark.
                    new PsoExecutionOptions // Use this value for the execution update.
                    { // Supply the configuration values before the constructed object is used.
                        Mode = mode, // Select the behavior branch that this fixture is intended to exercise.
                        MaxDegreeOfParallelism = 4, // Set the constructed object's max degree of parallelism before using it.
                        MinimumParallelWork = 0 // Set the constructed object's minimum parallel work before using it.
                    } // Finish setting the selected fields before passing the constructed object onward.
            }, // Keep the completed fixture settings together as one input.
            new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
            new MaxIterationsStoppingCriterion(15), // Construct the value consumed as input 4 to Optimize.
            new OptimizationOptions // Configure run-wide controls without changing the optimization method's parameters.
            { // Supply the configuration values before the constructed object is used.
                Seed = 20260814UL // Fix the random stream for repeatable execution of this fixture.
            }, // Keep the completed fixture settings together as one input.
            cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.
    } // End Run after resolving its result or failure path.
} // End the fixture scope for PsoImplicitFullyConnectedTests.