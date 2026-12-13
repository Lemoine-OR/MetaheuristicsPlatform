using MetaheuristicsPlatform.Algorithms.PSO.Execution; // Bring the algorithm family under evaluation into scope.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class PsoRangeExecutorTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for PsoRangeExecutorTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void Sequential_VisitsEveryParticleExactlyOnce()
    { // Set up the input and exercise the contract under test.
        int[] visits = new int[100];

        PsoRangeExecutor.ForParticles(
            100, // Use this fixed numeric input at argument 1 of ForParticles.
            10, // Use this fixed numeric input at argument 2 of ForParticles.
            new PsoExecutionOptions // Construct the value consumed as input 3 to ForParticles.
            { // Supply the configuration values before the constructed object is used.
                Mode = PsoExecutionMode.Sequential // Select the behavior branch that this fixture is intended to exercise.
            }, // Keep the completed fixture settings together as one input.
            (start, end) => // Supply a callback that the enclosing operation invokes with its current input.
            { // Keep the callback's work scoped to the current invocation.
                for (int i = start; i < end; i++) // Process the indexed range using i to select the current entry.
                { // Process the current item selected by the i index.
                    visits[i]++;
                } // Finish the current indexed update before advancing i.
            },
            TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.All( // Apply the property being tested to every returned element.
            visits, // Supply visits as input 1 to All.
            static count => Assert.Equal(1, count)); // Provide the callback that supplies this argument's behavior when invoked.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void Parallel_VisitsEveryParticleExactlyOnce()
    { // Set up the input and exercise the contract under test.
        int[] visits = new int[1_000];

        PsoRangeExecutor.ForParticles(
            1_000, // Use this fixed numeric input at argument 1 of ForParticles.
            100, // Use this fixed numeric input at argument 2 of ForParticles.
            new PsoExecutionOptions // Construct the value consumed as input 3 to ForParticles.
            { // Supply the configuration values before the constructed object is used.
                Mode = PsoExecutionMode.Parallel, // Select the behavior branch that this fixture is intended to exercise.
                MaxDegreeOfParallelism = 4 // Set the constructed object's max degree of parallelism before using it.
            }, // Keep the completed fixture settings together as one input.
            (start, end) => // Supply a callback that the enclosing operation invokes with its current input.
            { // Keep the callback's work scoped to the current invocation.
                for (int i = start; i < end; i++) // Process the indexed range using i to select the current entry.
                { // Process the current item selected by the i index.
                    Interlocked.Increment(
                        ref visits[i]); // Pass the selected entry from visits to Increment.
                } // Finish the current indexed update before advancing i.
            },
            TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.All( // Apply the property being tested to every returned element.
            visits, // Supply visits as input 1 to All.
            static count => Assert.Equal(1, count)); // Provide the callback that supplies this argument's behavior when invoked.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for PsoRangeExecutorTests.