using MetaheuristicsPlatform.Algorithms.PSO.Execution; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class PsoParallelDeterminismTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for PsoParallelDeterminismTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void ParticleOwnedRandomStreams_MakeSchedulingIrrelevant() // Verify the scenario for particle owned random streams make scheduling irrelevant.
    { // Set up the input and exercise the contract under test.
        const int swarmSize = 256; // Keep the swarm size local to the operation that uses it below.
        const int dimension = 32; // Keep the dimension local to the operation that uses it below.

        double[] sequential = // Keep the sequential local to the operation that uses it below.
            Run( // Compute sequential from the inputs supplied in the following call.
                PsoExecutionMode.Sequential, // Use PsoExecutionMode's sequential as an input to Run.
                swarmSize, // Pass the number of particles in the swarm to Run.
                dimension); // Pass the number of decision coordinates to Run.

        double[] parallel = // Keep the parallel local to the operation that uses it below.
            Run( // Compute parallel from the inputs supplied in the following call.
                PsoExecutionMode.Parallel, // Use PsoExecutionMode's parallel as an input to Run.
                swarmSize, // Pass the number of particles in the swarm to Run.
                dimension); // Pass the number of decision coordinates to Run.

        Assert.Equal(sequential, parallel); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    private static double[] Run( // Run the scenario with the fixture inputs and report its observed result.
        PsoExecutionMode mode, // Receive the mode through the PsoExecutionMode contract.
        int swarmSize, // Use the number of particles in the swarm supplied by the caller.
        int dimension) // Use the coordinate count of the representation processed by this operation.
    { // Prepare the local state needed to produce the result of Run.
        var streams = // Keep the streams local to the operation that uses it below.
            new PsoParticleRandomStreams( // Construct the value used for streams before invoking its consumers.
                swarmSize, // Pass the number of particles in the swarm to PsoParticleRandomStreams.
                20260814UL, // Supply this fixed value at argument 2 of PsoParticleRandomStreams.
                Xoshiro256StarStarRandomSourceFactory.Instance); // Read the instance value for PsoParticleRandomStreams.

        double[] result = // Keep the result local to the operation that uses it below.
            new double[swarmSize]; // Reserve the ordered storage for result before its entries are used.

        PsoRangeExecutor.ForParticles( // Perform the for particles operation before continuing with this path.
            swarmSize, // Pass the number of particles in the swarm to ForParticles.
            dimension, // Pass the number of decision coordinates to ForParticles.
            new PsoExecutionOptions // Construct the value consumed as input 3 to ForParticles.
            { // Supply the configuration values before the constructed object is used.
                Mode = mode, // Select the behavior branch that this fixture is intended to exercise.
                MaxDegreeOfParallelism = 4 // Set the constructed object's max degree of parallelism before using it.
            }, // Keep the completed fixture settings together as one input.
            (start, end) => // Supply a callback that the enclosing operation invokes with its current input.
            { // Keep the callback's work scoped to the current invocation.
                for (int particle = start; // Process the particle at the current swarm index.
                     particle < end; // Keep this pass within the range ending at end.
                     particle++) // Advance the index of the particle being processed after accounting for the current item.
                { // Process the current item selected by the particle index.
                    IRandomSource random = // Resolve the random source used by the operations that follow.
                        streams.Get(particle); // Compute the caller's random stream using the operation and inputs below.

                    double sum = 0.0; // Initialize the running sum before accumulating contributions.

                    for (int d = 0; // Index this pass using the number of decision coordinates as its boundary.
                         d < dimension; // Keep this pass within the range ending at dimension.
                         d++) // Advance the traversal index only after processing the current entry.
                    { // Process the current item selected by the d index.
                        sum += random.NextDouble(); // Accumulate this contribution in the running sum.
                    } // Finish the current indexed update before advancing d.

                    result[particle] = sum; // Store this step's value in the selected entry of result.
                } // Finish the current indexed update before advancing particle.
            }, // Finish the fixture input before running or checking the operation.
            TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        return result; // Pass the resulting result back to the caller.
    } // End Run after resolving its result or failure path.
} // End the fixture scope for PsoParallelDeterminismTests.