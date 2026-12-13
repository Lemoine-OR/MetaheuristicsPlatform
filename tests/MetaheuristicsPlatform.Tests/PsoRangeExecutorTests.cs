using MetaheuristicsPlatform.Algorithms.PSO.Execution; // Bring the algorithm family under evaluation into scope.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class PsoRangeExecutorTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for PsoRangeExecutorTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void Sequential_VisitsEveryParticleExactlyOnce()
    { // Set up the input and exercise the contract under test.
        int[] visits = new int[100];

        PsoRangeExecutor.ForParticles(
            100,
            10,
            new PsoExecutionOptions
            { // Supply the configuration values before the constructed object is used.
                Mode = PsoExecutionMode.Sequential // Select the behavior branch that this fixture is intended to exercise.
            }, // Keep the completed fixture settings together as one input.
            (start, end) =>
            { // Keep the callback's work scoped to the current invocation.
                for (int i = start; i < end; i++)
                { // Process the current item selected by the i index.
                    visits[i]++;
                } // Finish the current indexed update before advancing i.
            },
            TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.All( // Apply the property being tested to every returned element.
            visits,
            static count => Assert.Equal(1, count));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void Parallel_VisitsEveryParticleExactlyOnce()
    { // Set up the input and exercise the contract under test.
        int[] visits = new int[1_000];

        PsoRangeExecutor.ForParticles(
            1_000,
            100,
            new PsoExecutionOptions
            { // Supply the configuration values before the constructed object is used.
                Mode = PsoExecutionMode.Parallel, // Select the behavior branch that this fixture is intended to exercise.
                MaxDegreeOfParallelism = 4 // Set the constructed object's max degree of parallelism before using it.
            }, // Keep the completed fixture settings together as one input.
            (start, end) =>
            { // Keep the callback's work scoped to the current invocation.
                for (int i = start; i < end; i++)
                { // Process the current item selected by the i index.
                    Interlocked.Increment(
                        ref visits[i]);
                } // Finish the current indexed update before advancing i.
            },
            TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.All( // Apply the property being tested to every returned element.
            visits,
            static count => Assert.Equal(1, count));
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for PsoRangeExecutorTests.