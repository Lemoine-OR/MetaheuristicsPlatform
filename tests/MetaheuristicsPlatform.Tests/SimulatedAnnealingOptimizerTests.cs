using MetaheuristicsPlatform.Algorithms.SA; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Neighborhoods; // Use the shared neighborhood definition and candidate enumeration contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using MetaheuristicsPlatform.Trajectory.Moves; // Use the platform contracts for proposing, evaluating, and applying moves.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class SimulatedAnnealingOptimizerTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for SimulatedAnnealingOptimizerTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void GenericValueTypeSaFindsZeroOnSimpleQuadratic() // Verify the scenario for generic value type sa finds zero on simple quadratic.
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            CreateOptimizer(); // Use the result of CreateOptimizer as the optimizer for subsequent work.

        OptimizationResult<IntSolution> result = // Keep the result local to the operation that uses it below.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new QuadraticProblem(), // Construct the value consumed as input 1 to Optimize.
                new SimulatedAnnealingParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    InitialTemperature = 10.0, // Set the constructed object's initial temperature before using it.
                    MinimumTemperature = 1e-12, // Set the constructed object's minimum temperature before using it.
                    TransitionsPerTemperatureLevel = 100, // Set the constructed object's transitions per temperature level before using it.
                    StopAtMinimumTemperature = false // Set the constructed object's stop at minimum temperature before using it.
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<IntSolution>(), // Construct the value consumed as input 3 to Optimize.
                new MaxIterationsStoppingCriterion(20), // Construct the value consumed as input 4 to Optimize.
                new OptimizationOptions // Configure run-wide controls without changing the optimization method's parameters.
                { // Supply the configuration values before the constructed object is used.
                    Seed = 20260814UL // Fix the random stream for repeatable execution of this fixture.
                }, // Keep the completed fixture settings together as one input.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.0, // Supply the expected value from the fixture's contract.
            result.BestFitness); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0, // Supply the expected value from the fixture's contract.
            result.BestSolution.Value); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SameSeedProducesSameResult() // Exercise reproducibility when both runs use the same seed.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<IntSolution> first = // Keep the first local to the operation that uses it below.
            Run(123456UL); // Use the result of Run as the first for subsequent work.

        OptimizationResult<IntSolution> second = // Keep the second local to the operation that uses it below.
            Run(123456UL); // Use the result of Run as the second for subsequent work.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            first.BestFitness, // Supply the expected value from the fixture's contract.
            second.BestFitness); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            first.BestSolution, // Supply the expected value from the fixture's contract.
            second.BestSolution); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            first.Statistics.Iterations, // Supply the expected value from the fixture's contract.
            second.Statistics.Iterations); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            first.Statistics.Evaluations, // Supply the expected value from the fixture's contract.
            second.Statistics.Evaluations); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DescriptorIsGenericSingleSolutionTrajectoryAlgorithm() // Verify the scenario for descriptor is generic single solution trajectory algorithm.
    { // Set up the input and exercise the contract under test.
        var descriptor = // Keep the descriptor local to the operation that uses it below.
            CreateOptimizer() // Compute the implementation descriptor using the operation and inputs below.
                .Descriptor; // Read or invoke the descriptor member on the value produced above.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "SA", // Supply the expected value from the fixture's contract.
            descriptor.Acronym); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            MetaheuristicsPlatform.Classification.MetaheuristicSolutionModel.SingleSolution, // Supply the expected value from the fixture's contract.
            descriptor.SolutionModel); // Read the observed result to compare against the expectation.

        Assert.True( // Require the predicate below to hold for the resulting state.
            descriptor.Families.HasFlag( // Use the value computed by HasFlag as an input to True.
                MetaheuristicsPlatform.Classification.MetaheuristicFamily.TrajectoryBased)); // Read the trajectory based value for HasFlag.

        Assert.True( // Require the predicate below to hold for the resulting state.
            descriptor.Mechanisms.HasFlag( // Use the value computed by HasFlag as an input to True.
                MetaheuristicsPlatform.Classification.MetaheuristicMechanism.Neighborhood)); // Read the neighborhood value for HasFlag.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            descriptor.References, // Supply the value or collection used by this containment assertion.
            reference => // Match scientific reference evidence using the predicate that follows.
                reference.Doi == // Compare the recorded DOI against the publication identifier expected by this test.
                "10.1126/science.220.4598.671"); // Compare the preceding value against this reference.
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationResult<IntSolution> // Run the scenario with the fixture inputs and report its observed result.
        Run(ulong seed) => // Expose the result of run through the OptimizationResult<IntSolution> contract.
        CreateOptimizer() // Produce the result of Run from this expression.
            .Optimize( // Measure or verify the production search with the configured fixture.
                new QuadraticProblem(), // Construct the value consumed as input 1 to Optimize.
                new SimulatedAnnealingParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    InitialTemperature = 5.0, // Set the constructed object's initial temperature before using it.
                    MinimumTemperature = 1e-12, // Set the constructed object's minimum temperature before using it.
                    TransitionsPerTemperatureLevel = 10, // Set the constructed object's transitions per temperature level before using it.
                    StopAtMinimumTemperature = false // Set the constructed object's stop at minimum temperature before using it.
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<IntSolution>(), // Construct the value consumed as input 3 to Optimize.
                new MaxIterationsStoppingCriterion(30), // Construct the value consumed as input 4 to Optimize.
                new OptimizationOptions // Configure run-wide controls without changing the optimization method's parameters.
                { // Supply the configuration values before the constructed object is used.
                    Seed = seed // Fix the random stream for repeatable execution of this fixture.
                }, // Keep the completed fixture settings together as one input.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

    private static SimulatedAnnealingOptimizer< // Construct the optimizer consumed by the caller.
        IntSolution, // Bind SimulatedAnnealingOptimizer's generic slot 1 to IntSolution.
        AddMove, // Bind SimulatedAnnealingOptimizer's generic slot 2 to AddMove.
        int> CreateOptimizer() => // Bind SimulatedAnnealingOptimizer's generic slot 3 to int.
        new( // Assemble the target-typed result using the ordered inputs below.
            new DelegateSimulatedAnnealingInitialSolutionGenerator<IntSolution>( // Construct the value consumed as input 1 to the enclosing constructor.
                static (_, _) => // Supply a callback that the enclosing operation invokes with its current input.
                    new IntSolution(10)), // Complete the nested call or constructor before passing its value to the enclosing operation.
            new TowardZeroNeighborhood(), // Construct the value consumed as input 2 to the enclosing constructor.
            new AddMoveOperator(), // Construct the value consumed as input 3 to the enclosing constructor.
            new QuadraticDeltaEvaluator()); // Construct the value consumed as input 4 to the enclosing constructor.

    private readonly record struct IntSolution( // Keep the supplied values together in the IntSolution record.
        int Value); // Receive the value through the int contract.

    private readonly record struct AddMove( // Keep the supplied values together in the AddMove record.
        int Delta); // Receive the delta through the int contract.

    private sealed class QuadraticProblem : // Keep the fixture inputs and operations supplied by QuadraticProblem together.
        IOptimizationProblem<IntSolution> // Provide the IOptimizationProblem<IntSolution> contract through this implementation.
    { // Keep scenario setup and checks for QuadraticProblem together.
        public OptimizationSense Sense => // Expose the sense through this member.
            OptimizationSense.Minimize; // Resolve the value returned as the sense.

        public double Evaluate( // Compute the objective or decision for the state supplied by the caller.
            IntSolution solution) => // Use the solution representation supplied by the caller.
            (double)solution.Value * // Use this value as a factor in the product.
            solution.Value; // Use this value as a factor in the product.
    } // End the fixture scope for QuadraticProblem.

    private sealed class TowardZeroNeighborhood : // Keep the fixture inputs and operations supplied by TowardZeroNeighborhood together.
        IStochasticNeighborhood< // Supply the type arguments used by IStochasticNeighborhood.
            IntSolution, // Bind IStochasticNeighborhood's generic slot 1 to IntSolution.
            AddMove> // Bind IStochasticNeighborhood's generic slot 2 to AddMove.
    { // Keep scenario setup and checks for TowardZeroNeighborhood together.
        public bool TrySampleMove( // Attempt sample move and expose the outcome to the caller.
            in IntSolution solution, // Use the solution representation supplied by the caller.
            IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            out AddMove move) // Return the move through this output parameter.
        { // Attempt the operation while keeping an explicit outcome for the caller.
            ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

            move = // Set the move for later work on this path.
                solution.Value > 0 // Select the next move through the condition below.
                    ? new AddMove(-1) // Use this value when the preceding condition holds.
                    : new AddMove(+1); // Use this alternative when the preceding condition fails.

            return true; // Report that the attempted operation succeeded.
        } // Return the outcome after resolving the method's success and failure paths.
    } // End the fixture scope for TowardZeroNeighborhood.

    private sealed class AddMoveOperator : // Keep the fixture inputs and operations supplied by AddMoveOperator together.
        IReversibleMoveOperator< // Supply the type arguments used by IReversibleMoveOperator.
            IntSolution, // Bind IReversibleMoveOperator's generic slot 1 to IntSolution.
            AddMove, // Bind IReversibleMoveOperator's generic slot 2 to AddMove.
            int> // Bind IReversibleMoveOperator's generic slot 3 to int.
    { // Keep scenario setup and checks for AddMoveOperator together.
        public int CaptureUndo( // Capture the fixture's undo information before the proposed mutation can change the solution.
            in IntSolution solution, // Use the solution representation supplied by the caller.
            in AddMove move) => // Receive the move through the AddMove contract.
            solution.Value; // Produce the result of CaptureUndo from this expression.

        public void Apply( // Apply the selected operation to the supplied candidate or search state.
            ref IntSolution solution, // Allow this operation to update the solution representation in the caller.
            in AddMove move) // Receive the move through the AddMove contract.
        { // Apply the proposed operation to the supplied candidate or state.
            solution = // Update the solution representation for the current search step.
                new IntSolution( // Use this value for the solution update.
                    solution.Value + // Include this value in the accumulated sum.
                    move.Delta); // Include this value in the accumulated sum.
        } // End the update before the surrounding search consumes the resulting state.

        public void Undo( // Restore fixture state using the information captured before the update.
            ref IntSolution solution, // Allow this operation to update the solution representation in the caller.
            in AddMove move, // Receive the move through the AddMove contract.
            in int undo) // Receive the undo through the int contract.
        { // Limit intermediate state for Undo to the current operation.
            solution = // Update the solution representation for the current search step.
                new IntSolution( // Use this value for the solution update.
                    undo); // Supply undo as input 1 to IntSolution.
        } // Return control to the caller after Undo completes.
    } // End the fixture scope for AddMoveOperator.

    private sealed class QuadraticDeltaEvaluator : // Keep the fixture inputs and operations supplied by QuadraticDeltaEvaluator together.
        IMoveObjectiveDeltaEvaluator< // Supply the type arguments used by IMoveObjectiveDeltaEvaluator.
            IntSolution, // Bind IMoveObjectiveDeltaEvaluator's generic slot 1 to IntSolution.
            AddMove> // Bind IMoveObjectiveDeltaEvaluator's generic slot 2 to AddMove.
    { // Keep scenario setup and checks for QuadraticDeltaEvaluator together.
        public bool TryEvaluateCandidateObjective( // Attempt a candidate evaluation and use the success flag to indicate whether an objective is available.
            in IntSolution solution, // Use the solution representation supplied by the caller.
            double currentObjective, // Receive the objective already associated with the incumbent solution.
            in AddMove move, // Receive the move through the AddMove contract.
            out double candidateObjective) // Use the proposed candidate objective supplied by the caller.
        { // Attempt the operation while keeping an explicit outcome for the caller.
            int value = // Keep the value local to the operation that uses it below.
                solution.Value + // Include this value in the accumulated sum.
                move.Delta; // Include this value in the accumulated sum.

            candidateObjective = // Update the proposed candidate objective for the current search step.
                (double)value * // Use this value as a factor in the product.
                value; // Use the value as a factor in the product.

            return true; // Report that the attempted operation succeeded.
        } // Return the outcome after resolving the method's success and failure paths.
    } // End the fixture scope for QuadraticDeltaEvaluator.
} // End the fixture scope for SimulatedAnnealingOptimizerTests.