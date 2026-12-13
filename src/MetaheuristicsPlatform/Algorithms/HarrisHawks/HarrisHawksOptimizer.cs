using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.HarrisHawks; // Keep the following types in the MetaheuristicsPlatform.Algorithms.HarrisHawks namespace.

/// <summary>Implements Harris Hawks Optimization for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous derivative-free optimization using surprise-pounce exploration, besiege modes and Levy rapid dives</remarks>
public sealed class HarrisHawksOptimizer : // Keep the state and operations for HarrisHawksOptimizer together.
    IMetaheuristic<double[], HarrisHawksOptimizerParameters> // Provide the IMetaheuristic<double[], HarrisHawksOptimizerParameters> contract through this implementation.
{ // Keep the implementation and owned state for HarrisHawksOptimizer within this type.
    private const double MantegnaSigmaBeta15 = // Keep the mantegna sigma beta15 as state owned by this type.
        0.6965745025576968; // Provide the initial value for the mantegna sigma beta15.

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.HarrisHawksOptimization, // Set the id for later work on this path.
            Name = "Harris Hawks Optimization", // Set the constructed object's name before using it.
            Acronym = "HHO", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.SwarmIntelligence, // Classify the implementation as a swarm intelligence method.
            Mechanisms = MetaheuristicMechanism.Swarm, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = [HarrisHawksOptimizerReferences.HeidariMirjaliliFarisAljarahMafarjaChen2019] // Set the constructed object's references before using it.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public HarrisHawksOptimizerParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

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
        HarrisHawksOptimizerParameters parameters, // Algorithm-specific configuration for this run.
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
            throw new NotSupportedException("HHO requires ISpanContinuousOptimizationProblem."); // Stop this path and report the exception instead of returning a partial result.

        IBoundedContinuousSearchSpace searchSpace = continuousProblem.SearchSpace; // Use the checked continuous problem's search space for coordinate operations.
        ReadOnlySpan<double> lowerBounds = searchSpace.LowerBounds; // Keep the lower bounds local to the operation that uses it below.
        ReadOnlySpan<double> upperBounds = searchSpace.UpperBounds; // Keep the upper bounds local to the operation that uses it below.
        int dimension = searchSpace.Dimension; // Use the representation's dimension to keep candidate storage aligned with the bounds.
        int n = parameters.PopulationSize; // Keep the n local to the operation that uses it below.

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
            throw new InvalidOperationException("HHO requires a positive dimension."); // Stop this path and report the exception instead of returning a partial result.

        double[][] hawks = CreatePopulation(n, dimension); // Keep the hawks local to the operation that uses it below.
        double[] objectives = new double[n]; // Allocate storage for the objective coordinates before filling its entries.

        var context = new OptimizationContext<double[]>( // Keep the context local to the operation that uses it below.
            Descriptor, // Supply Descriptor as input 1 to OptimizationContext<double[]>.
            problem, // Pass the problem definition to OptimizationContext<double[]>.
            solutionCloner, // Pass the solution snapshot policy to OptimizationContext<double[]>.
            stoppingCriterion, // Pass the configured stopping policy to OptimizationContext<double[]>.
            options, // Pass the configured execution controls to OptimizationContext<double[]>.
            callback, // Pass the progress observer to OptimizationContext<double[]>.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        var state = new HarrisHawksOptimizerState( // Keep the state local to the operation that uses it below.
            0, // Supply this fixed value at argument 1 of HarrisHawksOptimizerState.
            HarrisHawksOptimizerPhase.Initialization, // Read the initialization value for HarrisHawksOptimizerState.
            n, // Carry the computed n into HarrisHawksOptimizerState.
            2.0, // Supply this fixed value at argument 4 of HarrisHawksOptimizerState.
            0, // Supply this fixed value at argument 5 of HarrisHawksOptimizerState.
            null); // Supply this fixed value at argument 6 of HarrisHawksOptimizerState.

        context.Start(state); // Publish the initial state before advancing the search.

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            searchSpace.Sample(context.Random, hawks[i]); // Perform the sample operation before continuing with this path.
            objectives[i] = context.Evaluate(hawks[i], state); // Write the indexed entry from the objective coordinates into its indexed slot.
            RequireFinite(objectives[i]); // Validate the current objective before it can affect ranking or selection.

            StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
        } // Finish the current indexed update before advancing i.

        int rapidDiveEvaluations = 0; // Keep the rapid dive evaluations local to the operation that uses it below.
        double[] candidate = new double[dimension]; // Allocate storage for the candidate solution before filling its entries.
        double[] secondCandidate = new double[dimension]; // Keep the second candidate local to the operation that uses it below.
        double[] mean = new double[dimension]; // Allocate storage for the current mean before filling its entries.

        for (int iteration = 1; // Index this pass using the configured iteration limit as its boundary.
             iteration <= parameters.MaximumIterations; // Keep this pass within the range ending at parameters.MaximumIterations.
             iteration++) // Advance the current iteration index after accounting for the current item.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            int rabbitIndex = BestIndex(objectives, problem.Sense); // Record the rabbit index for later lookup or update.
            double[] rabbit = (double[])hawks[rabbitIndex].Clone(); // Keep the rabbit local to the operation that uses it below.
            double rabbitFitness = objectives[rabbitIndex]; // Keep the rabbit fitness local to the operation that uses it below.

            double sourceTime = iteration - 1.0; // Keep the source time local to the operation that uses it below.
            double e1 = // Keep the e1 local to the operation that uses it below.
                2.0 * // Use this value as a factor in the product.
                (1.0 - sourceTime / parameters.MaximumIterations); // Use this value as a factor in the product.

            state = new HarrisHawksOptimizerState( // Update the current algorithm state for the current search step.
                iteration - 1, // Pass the difference of these values to HarrisHawksOptimizerState.
                HarrisHawksOptimizerPhase.Search, // Read the search value for HarrisHawksOptimizerState.
                n, // Carry the computed n into HarrisHawksOptimizerState.
                e1, // Supply e1 as input 4 to HarrisHawksOptimizerState.
                rapidDiveEvaluations, // Carry the computed rapid dive evaluations into HarrisHawksOptimizerState.
                rabbitFitness); // Carry the computed rabbit fitness into HarrisHawksOptimizerState.

            for (int i = 0; i < n; i++) // Process all n indexed items in order.
            { // Process the current item selected by the i index.
                double e0 = 2.0 * context.Random.NextDouble() - 1.0; // Keep the e0 local to the operation that uses it below.
                double escapingEnergy = e1 * e0; // Keep the escaping energy local to the operation that uses it below.
                double absoluteEnergy = Math.Abs(escapingEnergy); // Keep the absolute energy local to the operation that uses it below.
                double candidateObjective; // Reserve the local candidate objective for the value established below.

                if (absoluteEnergy >= 1.0) // Enter this case when the value reaches the upper side of the comparison boundary.
                { // Keep the work that requires this condition separate from its alternative.
                    double q = context.Random.NextDouble(); // Keep the q local to the operation that uses it below.
                    int randomIndex = context.Random.NextInt32(n); // Record the random index for later lookup or update.

                    if (q < 0.5) // Enter this case when the value reaches the lower side of the comparison boundary.
                    { // Keep the work that requires this condition separate from its alternative.
                        double r1 = context.Random.NextDouble(); // Keep the r1 local to the operation that uses it below.
                        double r2 = context.Random.NextDouble(); // Keep the r2 local to the operation that uses it below.

                        for (int d = 0; d < dimension; d++) // Visit each decision coordinate in representation order.
                        { // Process the current item selected by the d index.
                            candidate[d] = // Write the indexed entry from the candidate solution into its indexed slot.
                                hawks[randomIndex][d] - // Use this value as the starting value of the difference.
                                r1 * // Use this value as a factor in the product.
                                Math.Abs( // Use the magnitude so the sign does not affect this quantity.
                                    hawks[randomIndex][d] - // Use this value as the starting value of the difference.
                                    2.0 * r2 * hawks[i][d]); // Deduct this term from the preceding value.
                        } // Finish the current indexed update before advancing d.
                    } // Finish the selected case before the common continuation.
                    else // Select the alternative path when the preceding guard does not hold.
                    { // Handle the complementary case after the preceding condition failed.
                        MeanPosition(hawks, mean); // Perform the mean position operation before continuing with this path.
                        double r3 = context.Random.NextDouble(); // Keep the r3 local to the operation that uses it below.
                        double r4 = context.Random.NextDouble(); // Keep the r4 local to the operation that uses it below.

                        for (int d = 0; d < dimension; d++) // Visit each decision coordinate in representation order.
                        { // Process the current item selected by the d index.
                            double homeRangeSample = // Keep the home range sample local to the operation that uses it below.
                                (upperBounds[d] - lowerBounds[d]) * r4 + // Provide the initial value for the home range sample.
                                lowerBounds[d]; // Include this value in the accumulated sum.

                            candidate[d] = // Write the indexed entry from the candidate solution into its indexed slot.
                                (rabbit[d] - mean[d]) - // Use this value as the starting value of the difference.
                                r3 * homeRangeSample; // Deduct this term from the preceding value.
                        } // Finish the current indexed update before advancing d.
                    } // Finish the alternative path before continuing.

                    searchSpace.Clamp(candidate); // Project the proposed coordinates into the search space before using them.
                    candidateObjective = context.Evaluate(candidate, state); // Update the proposed candidate objective for the current search step.
                    RequireFinite(candidateObjective); // Exclude nonfinite scores before they enter selection and accounting.
                    Array.Copy(candidate, hawks[i], dimension); // Perform the copy operation before continuing with this path.
                    objectives[i] = candidateObjective; // Write the indexed entry from the objective coordinates into its indexed slot.
                } // Finish the selected case before the common continuation.
                else // Select the alternative path when the preceding guard does not hold.
                { // Handle the complementary case after the preceding condition failed.
                    double r = context.Random.NextDouble(); // Keep the r local to the operation that uses it below.

                    if (r >= 0.5 && absoluteEnergy < 0.5) // Require all the stated predicates before taking this branch.
                    { // Keep the work that requires this condition separate from its alternative.
                        for (int d = 0; d < dimension; d++) // Visit each decision coordinate in representation order.
                        { // Process the current item selected by the d index.
                            candidate[d] = // Write the indexed entry from the candidate solution into its indexed slot.
                                rabbit[d] - // Use this value as the starting value of the difference.
                                escapingEnergy * // Use the escaping energy as a factor in the product.
                                Math.Abs(rabbit[d] - hawks[i][d]); // Use the magnitude so the sign does not affect this quantity.
                        } // Finish the current indexed update before advancing d.

                        searchSpace.Clamp(candidate); // Project the proposed coordinates into the search space before using them.
                        candidateObjective = context.Evaluate(candidate, state); // Update the proposed candidate objective for the current search step.
                        RequireFinite(candidateObjective); // Exclude nonfinite scores before they enter selection and accounting.
                        Array.Copy(candidate, hawks[i], dimension); // Perform the copy operation before continuing with this path.
                        objectives[i] = candidateObjective; // Write the indexed entry from the objective coordinates into its indexed slot.
                    } // Finish the selected case before the common continuation.
                    else if (r >= 0.5) // Complete the comparison against the applicable boundary before choosing the branch.
                    { // Keep the work that requires this condition separate from its alternative.
                        double jumpStrength = // Keep the jump strength local to the operation that uses it below.
                            2.0 * // Use this value as a factor in the product.
                            (1.0 - context.Random.NextDouble()); // Use this value as a factor in the product.

                        for (int d = 0; d < dimension; d++) // Visit each decision coordinate in representation order.
                        { // Process the current item selected by the d index.
                            candidate[d] = // Write the indexed entry from the candidate solution into its indexed slot.
                                (rabbit[d] - hawks[i][d]) - // Use this value as the starting value of the difference.
                                escapingEnergy * // Use the escaping energy as a factor in the product.
                                Math.Abs( // Use the magnitude so the sign does not affect this quantity.
                                    jumpStrength * rabbit[d] - // Pass the difference of these values to Abs.
                                    hawks[i][d]); // Subtract this value from the first term.
                        } // Finish the current indexed update before advancing d.

                        searchSpace.Clamp(candidate); // Project the proposed coordinates into the search space before using them.
                        candidateObjective = context.Evaluate(candidate, state); // Update the proposed candidate objective for the current search step.
                        RequireFinite(candidateObjective); // Exclude nonfinite scores before they enter selection and accounting.
                        Array.Copy(candidate, hawks[i], dimension); // Perform the copy operation before continuing with this path.
                        objectives[i] = candidateObjective; // Write the indexed entry from the objective coordinates into its indexed slot.
                    } // Finish the selected case before the common continuation.
                    else // Select the alternative path when the preceding guard does not hold.
                    { // Handle the complementary case after the preceding condition failed.
                        double jumpStrength = // Keep the jump strength local to the operation that uses it below.
                            2.0 * // Use this value as a factor in the product.
                            (1.0 - context.Random.NextDouble()); // Use this value as a factor in the product.

                        if (absoluteEnergy >= 0.5) // Enter this case when the value reaches the upper side of the comparison boundary.
                        { // Keep the work that requires this condition separate from its alternative.
                            for (int d = 0; d < dimension; d++) // Visit each decision coordinate in representation order.
                            { // Process the current item selected by the d index.
                                candidate[d] = // Write the indexed entry from the candidate solution into its indexed slot.
                                    rabbit[d] - // Use this value as the starting value of the difference.
                                    escapingEnergy * // Use the escaping energy as a factor in the product.
                                    Math.Abs( // Use the magnitude so the sign does not affect this quantity.
                                        jumpStrength * rabbit[d] - // Pass the difference of these values to Abs.
                                        hawks[i][d]); // Subtract this value from the first term.
                            } // Finish the current indexed update before advancing d.
                        } // Finish the selected case before the common continuation.
                        else // Select the alternative path when the preceding guard does not hold.
                        { // Handle the complementary case after the preceding condition failed.
                            MeanPosition(hawks, mean); // Perform the mean position operation before continuing with this path.

                            for (int d = 0; d < dimension; d++) // Visit each decision coordinate in representation order.
                            { // Process the current item selected by the d index.
                                candidate[d] = // Write the indexed entry from the candidate solution into its indexed slot.
                                    rabbit[d] - // Use this value as the starting value of the difference.
                                    escapingEnergy * // Use the escaping energy as a factor in the product.
                                    Math.Abs( // Use the magnitude so the sign does not affect this quantity.
                                        jumpStrength * rabbit[d] - // Pass the difference of these values to Abs.
                                        mean[d]); // Use the indexed entry from the current mean as the reference being subtracted.
                            } // Finish the current indexed update before advancing d.
                        } // Finish the alternative path before continuing.

                        searchSpace.Clamp(candidate); // Project the proposed coordinates into the search space before using them.
                        candidateObjective = context.Evaluate(candidate, state); // Update the proposed candidate objective for the current search step.
                        RequireFinite(candidateObjective); // Exclude nonfinite scores before they enter selection and accounting.
                        rapidDiveEvaluations++; // Advance the rapid dive evaluations after processing the current value.

                        StoppingDecision firstDiveStop = context.EvaluateStopping( // Keep the first dive stop local to the operation that uses it below.
                            state with { RapidDiveEvaluations = rapidDiveEvaluations }); // Finish establishing the local first dive stop before using it below.

                        if (firstDiveStop.ShouldStop) // Use the configured stopping decision before performing more search work.
                            return context.Complete(firstDiveStop, state); // Finalize optimization through the shared context so its accounting is retained.

                        if (problem.Sense.IsBetter(candidateObjective, objectives[i])) // Use the predicate's outcome to decide whether to enter the guarded work.
                        { // Enter the replacement path only for a better objective under the configured sense.
                            Array.Copy(candidate, hawks[i], dimension); // Perform the copy operation before continuing with this path.
                            objectives[i] = candidateObjective; // Write the indexed entry from the objective coordinates into its indexed slot.
                        } // Keep the improvement update within the successful comparison branch.
                        else // Select the alternative path when the preceding guard does not hold.
                        { // Handle the complementary case after the preceding condition failed.
                            for (int d = 0; d < dimension; d++) // Visit each decision coordinate in representation order.
                            { // Process the current item selected by the d index.
                                secondCandidate[d] = // Store this step's value in the selected entry of secondCandidate.
                                    candidate[d] + // Include the indexed entry from the candidate solution as an additive contribution.
                                    context.Random.NextDouble() * // Draw the stochastic input from the current random source.
                                    LevyStep(context.Random); // Use this value as a factor in the product.
                            } // Finish the current indexed update before advancing d.

                            searchSpace.Clamp(secondCandidate); // Perform the clamp operation before continuing with this path.
                            double secondObjective = // Keep the second objective local to the operation that uses it below.
                                context.Evaluate(secondCandidate, state); // Use the result of Evaluate as the second objective for subsequent work.
                            RequireFinite(secondObjective); // Enforce the constraint checked by RequireFinite before using the value below.
                            rapidDiveEvaluations++; // Advance the rapid dive evaluations after processing the current value.

                            if (problem.Sense.IsBetter(secondObjective, objectives[i])) // Use the predicate's outcome to decide whether to enter the guarded work.
                            { // Enter the replacement path only for a better objective under the configured sense.
                                Array.Copy(secondCandidate, hawks[i], dimension); // Perform the copy operation before continuing with this path.
                                objectives[i] = secondObjective; // Write the indexed entry from the objective coordinates into its indexed slot.
                            } // Keep the improvement update within the successful comparison branch.
                        } // Finish the alternative path before continuing.
                    } // Finish the alternative path before continuing.
                } // Finish the alternative path before continuing.

                state = state with // Update the current algorithm state for the current search step.
                { // Select the fields overridden in the next snapshot.
                    RapidDiveEvaluations = rapidDiveEvaluations // Set the constructed object's rapid dive evaluations before using it.
                }; // Complete the initialized value before exposing it to subsequent work.

                StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
            } // Finish the current indexed update before advancing i.

            rabbitIndex = BestIndex(objectives, problem.Sense); // Refresh the rabbit index before downstream comparisons or updates.

            state = new HarrisHawksOptimizerState( // Update the current algorithm state for the current search step.
                iteration, // Capture the current iteration index in the state snapshot.
                HarrisHawksOptimizerPhase.CompletedIteration, // Read the completed iteration value for HarrisHawksOptimizerState.
                n, // Carry the computed n into HarrisHawksOptimizerState.
                e1, // Supply e1 as input 4 to HarrisHawksOptimizerState.
                rapidDiveEvaluations, // Carry the computed rapid dive evaluations into HarrisHawksOptimizerState.
                objectives[rabbitIndex]); // Capture the indexed entry from the objective coordinates in the state snapshot.

            context.CompleteIteration(state.RabbitFitness, state); // Perform the complete iteration operation before continuing with this path.

            StoppingDecision iterationStop = context.EvaluateStopping(state); // Check the stopping policy against the state reached at this iteration boundary.
            if (iterationStop.ShouldStop) // Honor the stopping decision before starting another iteration.
                return context.Complete(iterationStop, state); // Finalize optimization through the shared context so its accounting is retained.
        } // Finish the current indexed update before advancing iteration.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                "MaximumHarrisHawksIterations", // Supply the literal text used by Stop on this path.
                "The configured HHO iteration limit was reached."), // Supply the literal text used by Stop on this path.
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static double LevyStep(IRandomSource random) // Expose the result of levy step through the double contract.
    { // Prepare the local state needed to produce the result of LevyStep.
        double u = MantegnaSigmaBeta15 * StandardNormal(random); // Keep the u local to the operation that uses it below.
        double v = StandardNormal(random); // Keep the v local to the operation that uses it below.
        double denominator = Math.Pow(Math.Max(Math.Abs(v), 1e-15), 2.0 / 3.0); // Keep the denominator local to the operation that uses it below.
        return u / denominator; // Return the computed value without retaining local intermediate state.
    } // End LevyStep after resolving its result or failure path.

    private static double StandardNormal(IRandomSource random) // Expose the result of standard normal through the double contract.
    { // Prepare the local state needed to produce the result of StandardNormal.
        double u1 = Math.Max(random.NextDouble(), 1e-15); // Keep the u1 local to the operation that uses it below.
        double u2 = random.NextDouble(); // Keep the u2 local to the operation that uses it below.
        return Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2); // Return the computed value without retaining local intermediate state.
    } // End StandardNormal after resolving its result or failure path.

    private static void MeanPosition(double[][] population, double[] destination) // Perform mean position using the supplied inputs.
    { // Limit intermediate state for MeanPosition to the current operation.
        Array.Clear(destination, 0, destination.Length); // Discard the previous contents before this storage is reused.

        for (int i = 0; i < population.Length; i++) // Visit each element of population in index order.
        { // Process the current item selected by the i index.
            for (int d = 0; d < destination.Length; d++) // Visit each element of destination in index order.
                destination[d] += population[i][d]; // Accumulate the contribution in the selected entry of destination.
        } // Finish the current indexed update before advancing i.

        for (int d = 0; d < destination.Length; d++) // Visit each element of destination in index order.
            destination[d] /= population.Length; // Normalize the selected buffer entry by this divisor.
    } // Return control to the caller after MeanPosition completes.

    private static double[][] CreatePopulation(int count, int dimension) // Construct the population consumed by the caller.
    { // Prepare the inputs and configuration assembled by CreatePopulation.
        double[][] population = new double[count][]; // Allocate storage for the parent population before filling its entries.
        for (int i = 0; i < count; i++) // Process the indexed range using i to select the current entry.
            population[i] = new double[dimension]; // Write the indexed entry from the parent population into its indexed slot.
        return population; // Return the parent population to the caller.
    } // Finish construction before returning the requested component or value.

    private static int BestIndex(ReadOnlySpan<double> values, OptimizationSense sense) // Locate the candidate with the best score under the requested objective direction.
    { // Prepare the local state needed to produce the result of BestIndex.
        int best = 0; // Initialize the best solution retained so far before accumulating contributions.
        for (int i = 1; i < values.Length; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            if (sense.IsBetter(values[i], values[best])) // Use the predicate's outcome to decide whether to enter the guarded work.
                best = i; // Update the best solution retained so far for the current search step.
        } // Finish the current indexed update before advancing i.
        return best; // Return the best solution retained so far to the caller.
    } // End BestIndex after resolving its result or failure path.

    private static void RequireFinite(double value) // Guard this numerical path against NaN and infinite input.
    { // Limit intermediate state for RequireFinite to the current operation.
        if (!double.IsFinite(value)) // Guard against NaN or infinite values before subsequent numerical work.
            throw new InvalidOperationException("HHO requires finite objective values."); // Stop this path and report the exception instead of returning a partial result.
    } // Return control to the caller after RequireFinite completes.
} // End the scope of the members that make up HarrisHawksOptimizer.
