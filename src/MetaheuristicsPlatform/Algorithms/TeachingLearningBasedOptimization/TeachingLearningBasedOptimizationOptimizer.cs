using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.TeachingLearningBasedOptimization; // Keep the following types in the MetaheuristicsPlatform.Algorithms.TeachingLearningBasedOptimization namespace.

/// <summary>Implements Teaching-Learning-Based Optimization for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous derivative-free optimization using teacher-phase mean displacement and learner-to-learner interaction without algorithm-specific tuning parameters</remarks>
public sealed class TeachingLearningBasedOptimizationOptimizer : // Keep the state and operations for TeachingLearningBasedOptimizationOptimizer together.
    IMetaheuristic<double[], TeachingLearningBasedOptimizationParameters> // Provide the IMetaheuristic<double[], TeachingLearningBasedOptimizationParameters> contract through this implementation.
{ // Keep the implementation and owned state for TeachingLearningBasedOptimizationOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.TeachingLearningBasedOptimization, // Set the id for later work on this path.
            Name = "Teaching-Learning-Based Optimization", // Set the constructed object's name before using it.
            Acronym = "TLBO", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Other, // Set the constructed object's families before using it.
            Mechanisms = MetaheuristicMechanism.Swarm, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = [TeachingLearningBasedOptimizationReferences.RaoSavsaniVakharia2011] // Set the constructed object's references before using it.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public TeachingLearningBasedOptimizationParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

    /// <summary>Runs this optimizer against the supplied problem using the configured search and stopping policies.</summary>
    /// <param name="problem">Problem that supplies the objective and its optimization direction.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="solutionCloner">Cloner used to capture independent solution snapshots.</param>
    /// <param name="stoppingCriterion">Criterion evaluated at the checkpoints defined by the implementation.</param>
    /// <param name="options">Optional run-wide settings such as the random seed.</param>
    /// <param name="callback">Optional observer of the optimization lifecycle.</param>
    /// <param name="cancellationToken">Token the run can observe when cancellation is requested.</param>
    /// <returns>The optimization result, including the best solution tracked by the run.</returns>
    public OptimizationResult<double[]> Optimize( // Start the platform lifecycle with the problem and policies chosen by the caller.
        IOptimizationProblem<double[]> problem, // Problem that supplies the objective and its optimization direction.
        TeachingLearningBasedOptimizationParameters parameters, // Algorithm-specific configuration for this run.
        ISolutionCloner<double[]> solutionCloner, // Cloner used to capture independent solution snapshots.
        IStoppingCriterion stoppingCriterion, // Receive the policy that decides when to stop at a checkpoint.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        IOptimizationCallback<double[]>? callback = null, // Optional observer of the optimization lifecycle.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.
        ArgumentNullException.ThrowIfNull(stoppingCriterion); // Require the policy that controls termination at search checkpoints.
        parameters.Validate(); // Reject inconsistent search settings before using them.

        if (problem is not ISpanContinuousOptimizationProblem continuousProblem) // Require the bounded continuous span contract before using its representation-specific path.
            throw new NotSupportedException("TLBO requires ISpanContinuousOptimizationProblem."); // Stop this path and report the exception instead of returning a partial result.

        IBoundedContinuousSearchSpace searchSpace = continuousProblem.SearchSpace; // Use the checked continuous problem's search space for coordinate operations.
        int dimension = searchSpace.Dimension; // Use the representation's dimension to keep candidate storage aligned with the bounds.
        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
            throw new InvalidOperationException("TLBO requires a positive dimension."); // Stop this path and report the exception instead of returning a partial result.

        int n = parameters.PopulationSize; // Keep the n local to the operation that uses it below.
        double[][] learners = CreatePopulation(n, dimension); // Keep the learners local to the operation that uses it below.
        double[] objectives = new double[n]; // Allocate storage for the objective coordinates before filling its entries.
        double[] teacher = new double[dimension]; // Keep the teacher local to the operation that uses it below.
        double[] mean = new double[dimension]; // Allocate storage for the current mean before filling its entries.
        double[] candidate = new double[dimension]; // Allocate storage for the candidate solution before filling its entries.

        var context = new OptimizationContext<double[]>( // Keep the context local to the operation that uses it below.
            Descriptor, problem, solutionCloner, stoppingCriterion, // Supply Descriptor as input 1 to OptimizationContext<double[]>.
            options, callback, cancellationToken); // Pass the configured execution controls to OptimizationContext<double[]>.

        var state = new TeachingLearningBasedOptimizationState( // Keep the state local to the operation that uses it below.
            0, TeachingLearningBasedOptimizationPhase.Initialization, n, null); // Supply this fixed value at argument 1 of TeachingLearningBasedOptimizationState.
        context.Start(state); // Publish the initial state before advancing the search.

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            searchSpace.Sample(context.Random, learners[i]); // Perform the sample operation before continuing with this path.
            objectives[i] = context.Evaluate(learners[i], state); // Write the indexed entry from the objective coordinates into its indexed slot.
            RequireFinite(objectives[i]); // Validate the current objective before it can affect ranking or selection.
            StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
        } // Finish the current indexed update before advancing i.

        for (int iteration = 1; iteration <= parameters.MaximumIterations; iteration++) // Index this pass using the configured iteration limit as its boundary.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            ComputeMean(learners, mean); // Perform the compute mean operation before continuing with this path.
            int teacherIndex = BestIndex(objectives, problem.Sense); // Record the teacher index for later lookup or update.
            Array.Copy(learners[teacherIndex], teacher, dimension); // Perform the copy operation before continuing with this path.

            state = new TeachingLearningBasedOptimizationState( // Update the current algorithm state for the current search step.
                iteration - 1, // Pass the difference of these values to TeachingLearningBasedOptimizationState.
                TeachingLearningBasedOptimizationPhase.Teacher, // Read the teacher value for TeachingLearningBasedOptimizationState.
                n, // Carry the computed n into TeachingLearningBasedOptimizationState.
                objectives[teacherIndex]); // Capture the indexed entry from the objective coordinates in the state snapshot.

            for (int i = 0; i < n; i++) // Process all n indexed items in order.
            { // Process the current item selected by the i index.
                int teachingFactor = context.Random.NextDouble() < 0.5 ? 1 : 2; // Keep the teaching factor local to the operation that uses it below.
                double r = context.Random.NextDouble(); // Keep the r local to the operation that uses it below.
                for (int d = 0; d < dimension; d++) // Visit each decision coordinate in representation order.
                    candidate[d] = learners[i][d] + r * (teacher[d] - teachingFactor * mean[d]); // Write the indexed entry from the candidate solution into its indexed slot.

                searchSpace.Clamp(candidate); // Project the proposed coordinates into the search space before using them.
                double candidateObjective = context.Evaluate(candidate, state); // Compute the proposed candidate objective once for the operations that follow.
                RequireFinite(candidateObjective); // Exclude nonfinite scores before they enter selection and accounting.

                if (problem.Sense.IsBetter(candidateObjective, objectives[i])) // Use the predicate's outcome to decide whether to enter the guarded work.
                { // Enter the replacement path only for a better objective under the configured sense.
                    Array.Copy(candidate, learners[i], dimension); // Perform the copy operation before continuing with this path.
                    objectives[i] = candidateObjective; // Write the indexed entry from the objective coordinates into its indexed slot.
                } // Keep the improvement update within the successful comparison branch.

                StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
            } // Finish the current indexed update before advancing i.

            state = state with { Phase = TeachingLearningBasedOptimizationPhase.Learner }; // Update the current algorithm state for the current search step.

            for (int i = 0; i < n; i++) // Process all n indexed items in order.
            { // Process the current item selected by the i index.
                int partner; // Reserve the local partner for the value established below.
                do { partner = context.Random.NextInt32(n); } while (partner == i); // Finish the current pass before deciding whether it must repeat.

                double r = context.Random.NextDouble(); // Keep the r local to the operation that uses it below.
                bool iIsBetter = problem.Sense.IsBetter(objectives[i], objectives[partner]); // Keep the i is better local to the operation that uses it below.
                for (int d = 0; d < dimension; d++) // Visit each decision coordinate in representation order.
                { // Process the current item selected by the d index.
                    double direction = iIsBetter // Keep the direction local to the operation that uses it below.
                        ? learners[i][d] - learners[partner][d] // Use this value when the preceding condition holds.
                        : learners[partner][d] - learners[i][d]; // Use this alternative when the preceding condition fails.
                    candidate[d] = learners[i][d] + r * direction; // Write the indexed entry from the candidate solution into its indexed slot.
                } // Finish the current indexed update before advancing d.

                searchSpace.Clamp(candidate); // Project the proposed coordinates into the search space before using them.
                double candidateObjective = context.Evaluate(candidate, state); // Compute the proposed candidate objective once for the operations that follow.
                RequireFinite(candidateObjective); // Exclude nonfinite scores before they enter selection and accounting.

                if (problem.Sense.IsBetter(candidateObjective, objectives[i])) // Use the predicate's outcome to decide whether to enter the guarded work.
                { // Enter the replacement path only for a better objective under the configured sense.
                    Array.Copy(candidate, learners[i], dimension); // Perform the copy operation before continuing with this path.
                    objectives[i] = candidateObjective; // Write the indexed entry from the objective coordinates into its indexed slot.
                } // Keep the improvement update within the successful comparison branch.

                StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
            } // Finish the current indexed update before advancing i.

            double best = BestObjective(objectives, problem.Sense); // Compute the best solution retained so far once for the operations that follow.
            state = new TeachingLearningBasedOptimizationState( // Update the current algorithm state for the current search step.
                iteration, // Capture the current iteration index in the state snapshot.
                TeachingLearningBasedOptimizationPhase.CompletedIteration, // Read the completed iteration value for TeachingLearningBasedOptimizationState.
                n, // Carry the computed n into TeachingLearningBasedOptimizationState.
                best); // Capture the best solution retained so far in the state snapshot.

            context.CompleteIteration(best, state); // Perform the complete iteration operation before continuing with this path.
            StoppingDecision iterationStop = context.EvaluateStopping(state); // Check the stopping policy against the state reached at this iteration boundary.
            if (iterationStop.ShouldStop) // Honor the stopping decision before starting another iteration.
                return context.Complete(iterationStop, state); // Finalize optimization through the shared context so its accounting is retained.
        } // Finish the current indexed update before advancing iteration.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                "MaximumTeachingLearningBasedOptimizationIterations", // Supply the literal text used by Stop on this path.
                "The configured TLBO iteration limit was reached."), // Supply the literal text used by Stop on this path.
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static double[][] CreatePopulation(int count, int dimension) // Construct the population consumed by the caller.
    { // Prepare the inputs and configuration assembled by CreatePopulation.
        double[][] result = new double[count][]; // Keep the result local to the operation that uses it below.
        for (int i = 0; i < count; i++) result[i] = new double[dimension]; // Process the indexed range using i to select the current entry.
        return result; // Pass the resulting result back to the caller.
    } // Finish construction before returning the requested component or value.

    private static void ComputeMean(double[][] population, Span<double> mean) // Calculate the mean from the supplied inputs.
    { // Perform this calculation using local intermediate values.
        mean.Clear(); // Discard the previous contents before this storage is reused.
        for (int i = 0; i < population.Length; i++) // Visit each element of population in index order.
            for (int d = 0; d < mean.Length; d++) // Visit each element of mean in index order.
                mean[d] += population[i][d]; // Accumulate this contribution in the indexed entry from the current mean.
        for (int d = 0; d < mean.Length; d++) mean[d] /= population.Length; // Process the indexed range using d to select the current entry.
    } // Complete the calculation before returning to the surrounding algorithm.

    private static int BestIndex(ReadOnlySpan<double> values, OptimizationSense sense) // Locate the candidate with the best score under the requested objective direction.
    { // Prepare the local state needed to produce the result of BestIndex.
        int best = 0; // Initialize the best solution retained so far before accumulating contributions.
        for (int i = 1; i < values.Length; i++) // Process the indexed range using i to select the current entry.
            if (sense.IsBetter(values[i], values[best])) best = i; // Use the predicate's outcome to decide whether to enter the guarded work.
        return best; // Return the best solution retained so far to the caller.
    } // End BestIndex after resolving its result or failure path.

    private static double BestObjective(ReadOnlySpan<double> values, OptimizationSense sense) // Expose the result of best objective through the double contract.
    { // Prepare the local state needed to produce the result of BestObjective.
        return values[BestIndex(values, sense)]; // Return the indexed entry from the coordinate values to the caller.
    } // End BestObjective after resolving its result or failure path.

    private static void RequireFinite(double value) // Guard this numerical path against NaN and infinite input.
    { // Limit intermediate state for RequireFinite to the current operation.
        if (!double.IsFinite(value)) // Guard against NaN or infinite values before subsequent numerical work.
            throw new InvalidOperationException("TLBO requires finite objective values."); // Stop this path and report the exception instead of returning a partial result.
    } // Return control to the caller after RequireFinite completes.
} // End the scope of the members that make up TeachingLearningBasedOptimizationOptimizer.
