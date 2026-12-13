using MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.DE.Execution; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class LShadeOptimizerTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for LShadeOptimizerTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void SameSeedProducesSameResult() // Exercise reproducibility when both runs use the same seed.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> first = // Capture the first run's objective, solution, and accounting for comparison.
            Run( // Compute first from the inputs supplied in the following call.
                seed: 20260814UL, // Seed this independent run with the chosen repeatable starting state.
                DeExecutionMode.Sequential, // Exercise the execution policy that processes differential evolution targets serially.
                EvaluationExecutionMode.Sequential); // Use EvaluationExecutionMode's sequential as an input to Run.

        OptimizationResult<double[]> second = // Capture the second run separately so it can be compared with the first.
            Run( // Compute second from the inputs supplied in the following call.
                seed: 20260814UL, // Seed this independent run with the chosen repeatable starting state.
                DeExecutionMode.Sequential, // Exercise the execution policy that processes differential evolution targets serially.
                EvaluationExecutionMode.Sequential); // Use EvaluationExecutionMode's sequential as an input to Run.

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
                EvaluationExecutionMode.Sequential); // Use EvaluationExecutionMode's sequential as an input to Run.

        OptimizationResult<double[]> parallel = // Keep the parallel local to the operation that uses it below.
            Run( // Compute parallel from the inputs supplied in the following call.
                seed: 987654321UL, // Seed this independent run with the chosen repeatable starting state.
                DeExecutionMode.Parallel, // Use DeExecutionMode's parallel as an input to Run.
                EvaluationExecutionMode.Parallel); // Use EvaluationExecutionMode's parallel as an input to Run.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            sequential.BestFitness, // Supply the expected value from the fixture's contract.
            parallel.BestFitness); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            sequential.BestSolution, // Supply the expected value from the fixture's contract.
            parallel.BestSolution); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void LShadeImprovesSphereInDeterministicRun() // Verify the scenario for lshade improves sphere in deterministic run.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<double[]> result = // Capture the returned optimization result for the assertions that follow.
            new LShadeOptimizer() // Use the result of Optimize as the result for subsequent work.
                .Optimize( // Measure or verify the production search with the configured fixture.
                    CreateSphereProblem(), // Use the value computed by CreateSphereProblem as an input to Optimize.
                    new LShadeParameters // Construct the value consumed as input 2 to Optimize.
                    { // Supply the configuration values before the constructed object is used.
                        InitialPopulationSize = 64, // Set the constructed object's initial population size before using it.
                        MaximumFunctionEvaluations = 10_000, // Set the constructed object's maximum function evaluations before using it.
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
                        Seed = 20260814UL // Fix the random stream for repeatable execution of this fixture.
                    }, // Keep the completed fixture settings together as one input.
                    cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                        TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.True( // Require the predicate below to hold for the resulting state.
            result.BestFitness < 1.0, // Supply the final input to True before using its outcome.
            $"Expected L-SHADE to make substantial progress on Sphere; " + // Include this value in the accumulated sum.
            $"final={result.BestFitness:R}."); // Include this value in the accumulated sum.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DescriptorContainsCanonicalReferenceAndVariablePopulationModel() // Verify the scenario for descriptor contains canonical reference and variable population model.
    { // Set up the input and exercise the contract under test.
        var descriptor = // Keep the descriptor local to the operation that uses it below.
            new LShadeOptimizer() // Read the current descriptor into the local descriptor.
                .Descriptor; // Read or invoke the descriptor member on the value produced above.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "L-SHADE", // Supply the expected value from the fixture's contract.
            descriptor.Acronym); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            MetaheuristicsPlatform.Classification.MetaheuristicSolutionModel.VariablePopulation, // Supply the expected value from the fixture's contract.
            descriptor.SolutionModel); // Read the observed result to compare against the expectation.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            descriptor.References, // Supply the value or collection used by this containment assertion.
            reference => // Match scientific reference evidence using the predicate that follows.
                reference.Doi == // Compare the recorded DOI against the publication identifier expected by this test.
                "10.1109/CEC.2014.6900380"); // Compare the preceding value against this reference.
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationResult<double[]> Run( // Run the scenario with the fixture inputs and report its observed result.
        ulong seed, // Use the seed controlling the stochastic sequence supplied by the caller.
        DeExecutionMode variationMode, // Receive the variation mode through the DeExecutionMode contract.
        EvaluationExecutionMode evaluationMode) // Receive the evaluation mode through the EvaluationExecutionMode contract.
    { // Prepare the local state needed to produce the result of Run.
        return new LShadeOptimizer() // Include creation of the concrete search object in the measured invocation.
            .Optimize( // Measure or verify the production search with the configured fixture.
                CreateSphereProblem(), // Use the value computed by CreateSphereProblem as an input to Optimize.
                new LShadeParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    InitialPopulationSize = 64, // Set the constructed object's initial population size before using it.
                    MaximumFunctionEvaluations = 10_000, // Set the constructed object's maximum function evaluations before using it.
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
} // End the fixture scope for LShadeOptimizerTests.