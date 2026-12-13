using MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.DE.Execution; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class JadeOptimizerTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for JadeOptimizerTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void SameSeedProducesSameResult() // Exercise reproducibility when both runs use the same seed.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> first = // Capture the first run's objective, solution, and accounting for comparison.
            Run( // Compute first from the inputs supplied in the following call.
                seed: 20260814UL, // Seed this independent run with the chosen repeatable starting state.
                DeExecutionMode.Sequential, // Exercise the execution policy that processes differential evolution targets serially.
                EvaluationExecutionMode.Sequential, // Use EvaluationExecutionMode's sequential as an input to Run.
                useArchive: true); // Set the use archive input explicitly for Run.

        OptimizationResult<double[]> second = // Capture the second run separately so it can be compared with the first.
            Run( // Compute second from the inputs supplied in the following call.
                seed: 20260814UL, // Seed this independent run with the chosen repeatable starting state.
                DeExecutionMode.Sequential, // Exercise the execution policy that processes differential evolution targets serially.
                EvaluationExecutionMode.Sequential, // Use EvaluationExecutionMode's sequential as an input to Run.
                useArchive: true); // Set the use archive input explicitly for Run.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            first.BestFitness, // Supply the expected value from the fixture's contract.
            second.BestFitness); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            first.BestSolution, // Supply the expected value from the fixture's contract.
            second.BestSolution); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SequentialAndParallelAreDeterministicallyEquivalent() // Verify the scenario for sequential and parallel are deterministically equivalent.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> sequential = // Keep the sequential local to the operation that uses it below.
            Run( // Compute sequential from the inputs supplied in the following call.
                seed: 987654321UL, // Seed this independent run with the chosen repeatable starting state.
                DeExecutionMode.Sequential, // Exercise the execution policy that processes differential evolution targets serially.
                EvaluationExecutionMode.Sequential, // Use EvaluationExecutionMode's sequential as an input to Run.
                useArchive: true); // Set the use archive input explicitly for Run.

        OptimizationResult<double[]> parallel = // Keep the parallel local to the operation that uses it below.
            Run( // Compute parallel from the inputs supplied in the following call.
                seed: 987654321UL, // Seed this independent run with the chosen repeatable starting state.
                DeExecutionMode.Parallel, // Use DeExecutionMode's parallel as an input to Run.
                EvaluationExecutionMode.Parallel, // Use EvaluationExecutionMode's parallel as an input to Run.
                useArchive: true); // Set the use archive input explicitly for Run.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            sequential.BestFitness, // Supply the expected value from the fixture's contract.
            parallel.BestFitness); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            sequential.BestSolution, // Supply the expected value from the fixture's contract.
            parallel.BestSolution); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Theory] // Run the scenario for each supplied input case.
    [InlineData(true)] // Supply one fixed input case to the parameterized test.
    [InlineData(false)] // Supply one fixed input case to the parameterized test.
    public void OptionalArchiveModesRunAndImproveInitialPopulation( // Verify the scenario for optional archive modes run and improve initial population.
        bool useArchive) // Receive the use archive through the bool contract.
    { // Set up the input and exercise the contract under test.
        const int populationSize = 64; // Keep the population size local to the operation that uses it below.
        const ulong seed = 123456UL; // Keep the seed local to the operation that uses it below.

        ContinuousOptimizationProblem problem = // Compute the problem definition once for the operations that follow.
            CreateSphereProblem(); // Compute the problem definition using the operation and inputs below.

        double initialBest = // Keep the initial best local to the operation that uses it below.
            ComputeInitialBest( // Compute initial best from the inputs supplied in the following call.
                problem, // Pass the problem definition to ComputeInitialBest.
                populationSize, // Pass the active population size to ComputeInitialBest.
                seed); // Pass the seed controlling the stochastic sequence to ComputeInitialBest.

        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            new JadeOptimizer() // Use the result of Optimize as the result for subsequent work.
                .Optimize( // Measure or verify the production search with the configured fixture.
                    problem, // Supply the objective, search space, and optimization sense for this run.
                    new JadeParameters // Construct the value consumed as input 2 to Optimize.
                    { // Supply the configuration values before the constructed object is used.
                        PopulationSize = populationSize, // Fix the initial population size for this scenario.
                        UseExternalArchive = useArchive, // Set the constructed object's use external archive before using it.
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
            $"Expected JADE to improve its exact initial population. " + // Include this value in the accumulated sum.
            $"Initial={initialBest:R}; Final={result.BestFitness:R}."); // Include this value in the accumulated sum.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DescriptorContainsCanonicalReferenceAndAdaptiveMemoryMechanisms() // Verify the scenario for descriptor contains canonical reference and adaptive memory mechanisms.
    { // Set up the input and exercise the contract under test.
        var descriptor = // Keep the descriptor local to the operation that uses it below.
            new JadeOptimizer() // Read the current descriptor into the local descriptor.
                .Descriptor; // Read or invoke the descriptor member on the value produced above.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "JADE", // Supply the expected value from the fixture's contract.
            descriptor.Acronym); // Read the observed result to compare against the expectation.

        Assert.True( // Require the predicate below to hold for the resulting state.
            descriptor.Mechanisms.HasFlag( // Use the value computed by HasFlag as an input to True.
                MetaheuristicsPlatform.Classification.MetaheuristicMechanism.Adaptive)); // Read the adaptive value for HasFlag.

        Assert.True( // Require the predicate below to hold for the resulting state.
            descriptor.Mechanisms.HasFlag( // Use the value computed by HasFlag as an input to True.
                MetaheuristicsPlatform.Classification.MetaheuristicMechanism.MemoryBased)); // Read the memory based value for HasFlag.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            descriptor.References, // Supply the value or collection used by this containment assertion.
            reference => // Match scientific reference evidence using the predicate that follows.
                reference.Doi == // Compare the recorded DOI against the publication identifier expected by this test.
                "10.1109/TEVC.2009.2014613"); // Compare the preceding value against this reference.
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationResult<double[]> Run( // Run the scenario with the fixture inputs and report its observed result.
        ulong seed, // Use the seed controlling the stochastic sequence supplied by the caller.
        DeExecutionMode variationMode, // Receive the variation mode through the DeExecutionMode contract.
        EvaluationExecutionMode evaluationMode, // Receive the evaluation mode through the EvaluationExecutionMode contract.
        bool useArchive) // Receive the use archive through the bool contract.
    { // Prepare the local state needed to produce the result of Run.
        return new JadeOptimizer() // Include creation of the concrete search object in the measured invocation.
            .Optimize( // Measure or verify the production search with the configured fixture.
                CreateSphereProblem(), // Use the value computed by CreateSphereProblem as an input to Optimize.
                new JadeParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    PopulationSize = 64, // Fix the initial population size for this scenario.
                    UseExternalArchive = useArchive, // Set the constructed object's use external archive before using it.
                    VariationExecution = // Set the constructed object's variation execution before using it.
                        new DeExecutionOptions // Configure how the differential evolution fixture dispatches its work.
                        { // Supply the configuration values before the constructed object is used.
                            Mode = variationMode, // Select the behavior branch that this fixture is intended to exercise.
                            MaxDegreeOfParallelism = 4 // Set the constructed object's max degree of parallelism before using it.
                        }, // Finish setting the selected fields before passing the constructed object onward.
                    EvaluationExecution = // Set the constructed object's evaluation execution before using it.
                        new EvaluationExecutionOptions // Configure evaluation scheduling for the scenario.
                        { // Supply the configuration values before the constructed object is used.
                            Mode = evaluationMode, // Select the behavior branch that this fixture is intended to exercise.
                            MaxDegreeOfParallelism = 4 // Set the constructed object's max degree of parallelism before using it.
                        } // Finish setting the selected fields before passing the constructed object onward.
                }, // Keep the completed fixture settings together as one input.
                new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
                new MaxIterationsStoppingCriterion(30), // Construct the value consumed as input 4 to Optimize.
                new OptimizationOptions // Configure run-wide controls without changing the optimization method's parameters.
                { // Supply the configuration values before the constructed object is used.
                    Seed = seed // Fix the random stream for repeatable execution of this fixture.
                }, // Keep the completed fixture settings together as one input.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.
    } // End Run after resolving its result or failure path.

    private static double ComputeInitialBest( // Calculate the initial best from the supplied inputs.
        ContinuousOptimizationProblem problem, // Use the problem definition supplied by the caller.
        int populationSize, // Use the number of active candidates rather than the allocated population capacity.
        ulong seed) // Use the seed controlling the stochastic sequence supplied by the caller.
    { // Perform this calculation using local intermediate values.
        var streams = // Keep the streams local to the operation that uses it below.
            new MetaheuristicsPlatform.Algorithms.DE.Random.DeTargetRandomStreams( // Construct the value used for streams before invoking its consumers.
                populationSize, // Pass the active population size to MetaheuristicsPlatform.Algorithms.DE.Random.DeTargetRandomStreams.
                seed, // Pass the seed controlling the stochastic sequence to MetaheuristicsPlatform.Algorithms.DE.Random.DeTargetRandomStreams.
                Xoshiro256StarStarRandomSourceFactory.Instance); // Read the instance value for MetaheuristicsPlatform.Algorithms.DE.Random.DeTargetRandomStreams.

        double[] candidate = // Allocate storage for the candidate solution before filling its entries.
            new double[ // Allocate the array that will hold the candidate solution.
                problem.SearchSpace.Dimension]; // Use this size when allocating the corresponding dimension of the array.

        double best = // Keep the best available while comparing subsequent candidates.
            double.PositiveInfinity; // Read the current positive infinity into the local best.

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
                best = fitness; // Update the best solution retained so far for the current search step.
            } // Finish this branch before rejoining the enclosing control flow.
        } // Finish the current indexed update before advancing target.

        return best; // Return the best solution retained so far to the caller.
    } // Complete the calculation before returning to the surrounding algorithm.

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
} // End the fixture scope for JadeOptimizerTests.