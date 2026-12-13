using MetaheuristicsPlatform.Algorithms.DE; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.DE.Execution; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.DE.Random; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class DifferentialEvolutionOptimizerTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for DifferentialEvolutionOptimizerTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void SameSeed_ProducesSameResult() // Verify the scenario for same seed produces same result.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> first = // Capture the first run's objective, solution, and accounting for comparison.
            Run( // Compute first from the inputs supplied in the following call.
                987654321UL, // Seed this independent run with the chosen repeatable starting state.
                DeExecutionMode.Sequential, // Exercise the execution policy that processes differential evolution targets serially.
                EvaluationExecutionMode.Sequential, // Use EvaluationExecutionMode's sequential as an input to Run.
                DeMutationStrategy.Rand1, // Use DeMutationStrategy's rand1 as an input to Run.
                DeCrossoverStrategy.Binomial); // Use DeCrossoverStrategy's binomial as an input to Run.

        OptimizationResult<double[]> second = // Capture the second run separately so it can be compared with the first.
            Run( // Compute second from the inputs supplied in the following call.
                987654321UL, // Seed this independent run with the chosen repeatable starting state.
                DeExecutionMode.Sequential, // Exercise the execution policy that processes differential evolution targets serially.
                EvaluationExecutionMode.Sequential, // Use EvaluationExecutionMode's sequential as an input to Run.
                DeMutationStrategy.Rand1, // Use DeMutationStrategy's rand1 as an input to Run.
                DeCrossoverStrategy.Binomial); // Use DeCrossoverStrategy's binomial as an input to Run.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            first.BestFitness, // Supply the expected value from the fixture's contract.
            second.BestFitness); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            first.BestSolution, // Supply the expected value from the fixture's contract.
            second.BestSolution); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SequentialAndParallelVariation_AreDeterministicallyEquivalent() // Verify the scenario for sequential and parallel variation are deterministically equivalent.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> sequential = // Keep the sequential local to the operation that uses it below.
            Run( // Compute sequential from the inputs supplied in the following call.
                123456UL, // Seed this independent run with the chosen repeatable starting state.
                DeExecutionMode.Sequential, // Exercise the execution policy that processes differential evolution targets serially.
                EvaluationExecutionMode.Sequential, // Use EvaluationExecutionMode's sequential as an input to Run.
                DeMutationStrategy.Rand1, // Use DeMutationStrategy's rand1 as an input to Run.
                DeCrossoverStrategy.Binomial); // Use DeCrossoverStrategy's binomial as an input to Run.

        OptimizationResult<double[]> parallel = // Keep the parallel local to the operation that uses it below.
            Run( // Compute parallel from the inputs supplied in the following call.
                123456UL, // Seed this independent run with the chosen repeatable starting state.
                DeExecutionMode.Parallel, // Use DeExecutionMode's parallel as an input to Run.
                EvaluationExecutionMode.Parallel, // Use EvaluationExecutionMode's parallel as an input to Run.
                DeMutationStrategy.Rand1, // Use DeMutationStrategy's rand1 as an input to Run.
                DeCrossoverStrategy.Binomial); // Use DeCrossoverStrategy's binomial as an input to Run.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            sequential.BestFitness, // Supply the expected value from the fixture's contract.
            parallel.BestFitness); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            sequential.BestSolution, // Supply the expected value from the fixture's contract.
            parallel.BestSolution); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Theory] // Run the scenario for each supplied input case.
    [InlineData( // Supply one fixed input case to the parameterized test.
        DeMutationStrategy.Rand1, // Supply metadata arguments for the attribute applied to this declaration.
        DeCrossoverStrategy.Binomial)] // Provide a fixed case for the parameterized test.
    [InlineData( // Supply one fixed input case to the parameterized test.
        DeMutationStrategy.Best1, // Supply metadata arguments for the attribute applied to this declaration.
        DeCrossoverStrategy.Binomial)] // Provide a fixed case for the parameterized test.
    [InlineData( // Supply one fixed input case to the parameterized test.
        DeMutationStrategy.CurrentToBest1, // Supply metadata arguments for the attribute applied to this declaration.
        DeCrossoverStrategy.Binomial)] // Provide a fixed case for the parameterized test.
    [InlineData( // Supply one fixed input case to the parameterized test.
        DeMutationStrategy.Rand2, // Supply metadata arguments for the attribute applied to this declaration.
        DeCrossoverStrategy.Binomial)] // Provide a fixed case for the parameterized test.
    [InlineData( // Supply one fixed input case to the parameterized test.
        DeMutationStrategy.Rand1, // Supply metadata arguments for the attribute applied to this declaration.
        DeCrossoverStrategy.Exponential)] // Provide a fixed case for the parameterized test.
    [InlineData( // Supply one fixed input case to the parameterized test.
        DeMutationStrategy.Best1, // Supply metadata arguments for the attribute applied to this declaration.
        DeCrossoverStrategy.Exponential)] // Provide a fixed case for the parameterized test.
    public void ClassicalStrategies_RunAndRemainInsideBounds( // Verify the scenario for classical strategies run and remain inside bounds.
        DeMutationStrategy mutation, // Receive the mutation through the DeMutationStrategy contract.
        DeCrossoverStrategy crossover) // Receive the crossover through the DeCrossoverStrategy contract.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            Run( // Compute result from the inputs supplied in the following call.
                42UL, // Seed this independent run with the chosen repeatable starting state.
                DeExecutionMode.Sequential, // Exercise the execution policy that processes differential evolution targets serially.
                EvaluationExecutionMode.Sequential, // Use EvaluationExecutionMode's sequential as an input to Run.
                mutation, // Supply mutation as input 4 to Run.
                crossover); // Supply crossover as input 5 to Run.

        Assert.All( // Apply the property being tested to every returned element.
            result.BestSolution, // Use result's best solution as an input to All.
            value => // Supply a callback that the enclosing operation invokes with its current input.
                Assert.InRange( // Check that the measured value satisfies the fixture's permitted interval.
                    value, // Supply value as input 1 to InRange.
                    -5.12, // Pass the negated value as input 2 to InRange.
                    5.12)); // Use this fixed numeric input at argument 3 of InRange.

        Assert.True( // Require the predicate below to hold for the resulting state.
            double.IsFinite( // Use the value computed by IsFinite as an input to True.
                result.BestFitness)); // Pass the best recorded fitness to IsFinite.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OptimizerImprovesSphereFromInitialPopulationInTypicalRun() // Verify the scenario for optimizer improves sphere from initial population in typical run.
    { // Set up the input and exercise the contract under test.
        const int populationSize = 64; // Keep the population size local to the operation that uses it below.
        const ulong seed = 20260814UL; // Keep the seed local to the operation that uses it below.

        ContinuousOptimizationProblem problem = // Compute the problem definition once for the operations that follow.
            CreateSphereProblem(); // Compute the problem definition using the operation and inputs below.

        double initialBest = // Keep the initial best local to the operation that uses it below.
            ComputeInitialPopulationBest( // Compute initial best from the inputs supplied in the following call.
                problem, // Pass the problem definition to ComputeInitialPopulationBest.
                populationSize, // Pass the active population size to ComputeInitialPopulationBest.
                seed); // Pass the seed controlling the stochastic sequence to ComputeInitialPopulationBest.

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new DifferentialEvolutionOptimizer(); // Construct the value used for optimizer before invoking its consumers.

        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                problem, // Supply the objective, search space, and optimization sense for this run.
                new DifferentialEvolutionParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    PopulationSize = populationSize, // Fix the initial population size for this scenario.
                    DifferentialWeight = 0.7, // Set the constructed object's differential weight before using it.
                    CrossoverProbability = 0.9, // Set the constructed object's crossover probability before using it.
                    MutationStrategy = // Set the constructed object's mutation strategy before using it.
                        DeMutationStrategy.Rand1, // Use this value for the mutation strategy update.
                    CrossoverStrategy = // Set the constructed object's crossover strategy before using it.
                        DeCrossoverStrategy.Binomial, // Use this value for the crossover strategy update.
                    VariationExecution = // Set the constructed object's variation execution before using it.
                        new DeExecutionOptions // Configure how the differential evolution fixture dispatches its work.
                        { // Supply the configuration values before the constructed object is used.
                            Mode = // Select the behavior branch that this fixture is intended to exercise.
                                DeExecutionMode.Sequential // Use this value for the mode update.
                        }, // Finish setting the selected fields before passing the constructed object onward.
                    EvaluationExecution = // Set the constructed object's evaluation execution before using it.
                        new EvaluationExecutionOptions // Configure evaluation scheduling for the scenario.
                        { // Supply the configuration values before the constructed object is used.
                            Mode = // Select the behavior branch that this fixture is intended to exercise.
                                EvaluationExecutionMode.Sequential // Use this value for the mode update.
                        } // Finish setting the selected fields before passing the constructed object onward.
                }, // Keep the completed fixture settings together as one input.
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new MaxIterationsStoppingCriterion(50), // Construct the value consumed as input 4 to Optimize.
                new OptimizationOptions // Configure run-wide controls without changing the optimization method's parameters.
                { // Supply the configuration values before the constructed object is used.
                    Seed = seed, // Fix the random stream for repeatable execution of this fixture.
                    RandomSourceFactory = // Set the constructed object's random source factory before using it.
                        Xoshiro256StarStarRandomSourceFactory.Instance // Use this value for the random source factory update.
                }, // Keep the completed fixture settings together as one input.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.True( // Require the predicate below to hold for the resulting state.
            result.BestFitness < initialBest, // Supply the final input to True before using its outcome.
            $"Expected DE to improve the initial best. " + // Include this value in the accumulated sum.
            $"Initial={initialBest:R}, Final={result.BestFitness:R}."); // Include this value in the accumulated sum.
    } // End the scenario after all assertions have been evaluated.

    private static double ComputeInitialPopulationBest( // Calculate the initial population best from the supplied inputs.
        ContinuousOptimizationProblem problem, // Use the problem definition supplied by the caller.
        int populationSize, // Use the number of active candidates rather than the allocated population capacity.
        ulong seed) // Use the seed controlling the stochastic sequence supplied by the caller.
    { // Perform this calculation using local intermediate values.
        var streams = // Keep the streams local to the operation that uses it below.
            new DeTargetRandomStreams( // Construct the value used for streams before invoking its consumers.
                populationSize, // Pass the active population size to DeTargetRandomStreams.
                seed, // Pass the seed controlling the stochastic sequence to DeTargetRandomStreams.
                Xoshiro256StarStarRandomSourceFactory.Instance); // Read the instance value for DeTargetRandomStreams.

        double best = // Keep the best available while comparing subsequent candidates.
            double.PositiveInfinity; // Read the current positive infinity into the local best.

        double[] candidate = // Allocate storage for the candidate solution before filling its entries.
            new double[ // Allocate the array that will hold the candidate solution.
                problem.SearchSpace.Dimension]; // Use this size when allocating the corresponding dimension of the array.

        for (int target = 0; // Index this pass using the active population size as its boundary.
             target < populationSize; // Keep this pass within the range ending at populationSize.
             target++) // Advance the target candidate index after accounting for the current item.
        { // Process the current item selected by the target index.
            problem.SearchSpace.Sample( // Perform the sample operation before continuing with this path.
                streams.Get(target), // Use the value computed by Get as an input to Sample.
                candidate); // Use the candidate solution when determining the next selection.

            double fitness = // Compute the fitness data once for the operations that follow.
                problem.Evaluate( // Compute the fitness data using the operation and inputs below.
                    candidate); // Supply the candidate solution to the evaluation operation.

            if (fitness < best) // Take the update path when the fitness data is below the best solution retained so far.
            { // Take the update path when the fitness data is below the best solution retained so far.
                best = // Update the best solution retained so far for the current search step.
                    fitness; // Use this value for the best update.
            } // Finish this branch before rejoining the enclosing control flow.
        } // Finish the current indexed update before advancing target.

        return best; // Return the best solution retained so far to the caller.
    } // Complete the calculation before returning to the surrounding algorithm.

    private static OptimizationResult<double[]> Run( // Run the scenario with the fixture inputs and report its observed result.
        ulong seed, // Use the seed controlling the stochastic sequence supplied by the caller.
        DeExecutionMode variationMode, // Receive the variation mode through the DeExecutionMode contract.
        EvaluationExecutionMode evaluationMode, // Receive the evaluation mode through the EvaluationExecutionMode contract.
        DeMutationStrategy mutation, // Receive the mutation through the DeMutationStrategy contract.
        DeCrossoverStrategy crossover) // Receive the crossover through the DeCrossoverStrategy contract.
    { // Prepare the local state needed to produce the result of Run.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new DifferentialEvolutionOptimizer(); // Construct the value used for optimizer before invoking its consumers.

        return optimizer.Optimize( // Return the result of the operation configured by the following arguments.
            CreateSphereProblem(), // Use the value computed by CreateSphereProblem as an input to Optimize.
            new DifferentialEvolutionParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                PopulationSize = // Fix the initial population size for this scenario.
                    mutation == DeMutationStrategy.Rand2 // Select the next population size through the condition below.
                        ? 72 // Use this value when the preceding condition holds.
                        : 64, // Use this alternative when the preceding condition fails.
                DifferentialWeight = 0.7, // Set the constructed object's differential weight before using it.
                CrossoverProbability = 0.9, // Set the constructed object's crossover probability before using it.
                MutationStrategy = mutation, // Set the constructed object's mutation strategy before using it.
                CrossoverStrategy = crossover, // Set the constructed object's crossover strategy before using it.
                BoundaryHandling = // Set the constructed object's boundary handling before using it.
                    DeBoundaryHandling.Reflect, // Use this value for the boundary handling update.
                VariationExecution = // Set the constructed object's variation execution before using it.
                    new DeExecutionOptions // Configure how the differential evolution fixture dispatches its work.
                    { // Supply the configuration values before the constructed object is used.
                        Mode = // Select the behavior branch that this fixture is intended to exercise.
                            variationMode, // Use this value for the mode update.
                        MaxDegreeOfParallelism = 4 // Set the constructed object's max degree of parallelism before using it.
                    }, // Finish setting the selected fields before passing the constructed object onward.
                EvaluationExecution = // Set the constructed object's evaluation execution before using it.
                    new EvaluationExecutionOptions // Configure evaluation scheduling for the scenario.
                    { // Supply the configuration values before the constructed object is used.
                        Mode = // Select the behavior branch that this fixture is intended to exercise.
                            evaluationMode, // Use this value for the mode update.
                        MaxDegreeOfParallelism = 4 // Set the constructed object's max degree of parallelism before using it.
                    } // Finish setting the selected fields before passing the constructed object onward.
            }, // Keep the completed fixture settings together as one input.
            new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
            new MaxIterationsStoppingCriterion(20), // Construct the value consumed as input 4 to Optimize.
            new OptimizationOptions // Configure run-wide controls without changing the optimization method's parameters.
            { // Supply the configuration values before the constructed object is used.
                Seed = seed // Fix the random stream for repeatable execution of this fixture.
            }, // Keep the completed fixture settings together as one input.
            cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.
    } // End Run after resolving its result or failure path.

    private static ContinuousOptimizationProblem // Construct the sphere problem consumed by the caller.
        CreateSphereProblem() => // Expose the result of create sphere problem through the ContinuousOptimizationProblem contract.
        new( // Assemble the target-typed result using the ordered inputs below.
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
            supportsParallelEvaluation: true, // Set the supports parallel evaluation input explicitly for the target-typed constructor.
            evaluationCostHint: // Set the evaluation cost hint input explicitly for the target-typed constructor.
                EvaluationCostHint.Light, // Treat individual objective evaluations as inexpensive for the execution policy.
            evaluationVariabilityHint: // Set the evaluation variability hint input explicitly for the target-typed constructor.
                EvaluationVariabilityHint.Uniform); // Treat the fixture's evaluation times as sufficiently similar for its scheduling policy.
} // End the fixture scope for DifferentialEvolutionOptimizerTests.