using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.SalpSwarm; // Keep the following types in the MetaheuristicsPlatform.Algorithms.SalpSwarm namespace.

/// <summary>Implements Salp Swarm Algorithm for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous derivative-free optimization with food-directed leaders and chain-following salps</remarks>
public sealed class SalpSwarmAlgorithmOptimizer : // Keep the state and operations for SalpSwarmAlgorithmOptimizer together.
    IMetaheuristic<double[], SalpSwarmAlgorithmParameters> // Provide the IMetaheuristic<double[], SalpSwarmAlgorithmParameters> contract through this implementation.
{ // Keep the implementation and owned state for SalpSwarmAlgorithmOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.SalpSwarmAlgorithm, // Set the id for later work on this path.
            Name = "Salp Swarm Algorithm", // Set the constructed object's name before using it.
            Acronym = "SSA", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.SwarmIntelligence, // Classify the implementation as a swarm intelligence method.
            Mechanisms = MetaheuristicMechanism.Swarm, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = [SalpSwarmAlgorithmReferences.MirjaliliGandomiMirjaliliSaremiFarisMirjalili2017] // Set the constructed object's references before using it.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public SalpSwarmAlgorithmParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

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
        SalpSwarmAlgorithmParameters parameters, // Algorithm-specific configuration for this run.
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
            throw new NotSupportedException("SSA requires ISpanContinuousOptimizationProblem."); // Stop this path and report the exception instead of returning a partial result.

        IBoundedContinuousSearchSpace searchSpace = continuousProblem.SearchSpace; // Use the checked continuous problem's search space for coordinate operations.
        ReadOnlySpan<double> lowerBounds = searchSpace.LowerBounds; // Keep the lower bounds local to the operation that uses it below.
        ReadOnlySpan<double> upperBounds = searchSpace.UpperBounds; // Keep the upper bounds local to the operation that uses it below.
        int dimension = searchSpace.Dimension; // Use the representation's dimension to keep candidate storage aligned with the bounds.
        int n = parameters.PopulationSize; // Keep the n local to the operation that uses it below.

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
            throw new InvalidOperationException("SSA requires a positive dimension."); // Stop this path and report the exception instead of returning a partial result.

        double[][] salps = CreatePopulation(n, dimension); // Keep the salps local to the operation that uses it below.
        double[] objectives = new double[n]; // Allocate storage for the objective coordinates before filling its entries.

        var context = new OptimizationContext<double[]>( // Keep the context local to the operation that uses it below.
            Descriptor, // Supply Descriptor as input 1 to OptimizationContext<double[]>.
            problem, // Pass the problem definition to OptimizationContext<double[]>.
            solutionCloner, // Pass the solution snapshot policy to OptimizationContext<double[]>.
            stoppingCriterion, // Pass the configured stopping policy to OptimizationContext<double[]>.
            options, // Pass the configured execution controls to OptimizationContext<double[]>.
            callback, // Pass the progress observer to OptimizationContext<double[]>.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        var state = new SalpSwarmAlgorithmState( // Keep the state local to the operation that uses it below.
            0, // Supply this fixed value at argument 1 of SalpSwarmAlgorithmState.
            SalpSwarmAlgorithmPhase.Initialization, // Read the initialization value for SalpSwarmAlgorithmState.
            n, // Carry the computed n into SalpSwarmAlgorithmState.
            2.0, // Supply this fixed value at argument 4 of SalpSwarmAlgorithmState.
            null); // Supply this fixed value at argument 5 of SalpSwarmAlgorithmState.

        context.Start(state); // Publish the initial state before advancing the search.

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            searchSpace.Sample(context.Random, salps[i]); // Perform the sample operation before continuing with this path.
            objectives[i] = context.Evaluate(salps[i], state); // Write the indexed entry from the objective coordinates into its indexed slot.
            RequireFinite(objectives[i]); // Validate the current objective before it can affect ranking or selection.

            StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
        } // Finish the current indexed update before advancing i.

        int foodIndex = BestIndex(objectives, problem.Sense); // Record the food index for later lookup or update.
        double[] food = (double[])salps[foodIndex].Clone(); // Keep the food local to the operation that uses it below.
        double foodFitness = objectives[foodIndex]; // Keep the food fitness local to the operation that uses it below.

        for (int iteration = 1; // Index this pass using the configured iteration limit as its boundary.
             iteration <= parameters.MaximumIterations; // Keep this pass within the range ending at parameters.MaximumIterations.
             iteration++) // Advance the current iteration index after accounting for the current item.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            double sourceIteration = iteration + 1.0; // Keep the source iteration local to the operation that uses it below.
            double sourceMaximumIterations = // Keep the source maximum iterations local to the operation that uses it below.
                parameters.MaximumIterations + 1.0; // Include the configured iteration limit as an additive contribution.

            double c1 = // Keep the c1 local to the operation that uses it below.
                2.0 * // Use this value as a factor in the product.
                Math.Exp( // Use this value as a factor in the product.
                    -Math.Pow( // Pass the negated value as input 1 to Exp.
                        4.0 * sourceIteration / // Use the normalized result as input 1 to Pow.
                        sourceMaximumIterations, // Use this denominator to scale the numerator.
                        2.0)); // Use this fixed numeric input at argument 2 of Pow.

            state = new SalpSwarmAlgorithmState( // Update the current algorithm state for the current search step.
                iteration - 1, // Pass the difference of these values to SalpSwarmAlgorithmState.
                SalpSwarmAlgorithmPhase.Search, // Read the search value for SalpSwarmAlgorithmState.
                n, // Carry the computed n into SalpSwarmAlgorithmState.
                c1, // Supply c1 as input 4 to SalpSwarmAlgorithmState.
                foodFitness); // Carry the computed food fitness into SalpSwarmAlgorithmState.

            int leaderCount = n / 2; // Track the leader count separately from the candidate data.

            // The authors' MATLAB code updates the complete chain first.
            // Food is therefore frozen throughout this position-update loop.
            for (int i = 0; i < n; i++) // Process all n indexed items in order.
            { // Process the current item selected by the i index.
                if (i < leaderCount) // Enter this case when the value reaches the lower side of the comparison boundary.
                { // Apply the case selected by the size of the inputs or current state.
                    for (int d = 0; d < dimension; d++) // Visit each decision coordinate in representation order.
                    { // Process the current item selected by the d index.
                        double c2 = context.Random.NextDouble(); // Keep the c2 local to the operation that uses it below.
                        double c3 = context.Random.NextDouble(); // Keep the c3 local to the operation that uses it below.
                        double displacement = // Keep the displacement local to the operation that uses it below.
                            c1 * // Use this value as a factor in the product.
                            ( // Use this value as a factor in the product.
                                (upperBounds[d] - lowerBounds[d]) * c2 + // Include this term in the result computed by the surrounding expression.
                                lowerBounds[d] // Include this value in the accumulated sum.
                            ); // Finish establishing the local displacement before using it below.

                        salps[i][d] = // Store this step's value in the selected entry of salps[i].
                            c3 < 0.5 // Select the next selected buffer entry through the condition below.
                                ? food[d] + displacement // Use this value when the preceding condition holds.
                                : food[d] - displacement; // Use this alternative when the preceding condition fails.
                    } // Finish the current indexed update before advancing d.
                } // Finish processing the size-dependent case.
                else // Select the alternative path when the preceding guard does not hold.
                { // Handle the complementary case after the preceding condition failed.
                    for (int d = 0; d < dimension; d++) // Visit each decision coordinate in representation order.
                    { // Process the current item selected by the d index.
                        salps[i][d] = // Store this step's value in the selected entry of salps[i].
                            0.5 * // Use this value as a factor in the product.
                            ( // Use this value as a factor in the product.
                                salps[i][d] + // Include this value in the accumulated sum.
                                salps[i - 1][d] // Include this value in the accumulated sum.
                            ); // Store the updated value for later work in this operation.
                    } // Finish the current indexed update before advancing d.
                } // Finish the alternative path before continuing.
            } // Finish the current indexed update before advancing i.

            // Boundary repair, fitness evaluation and Food update are a
            // distinct second pass in the canonical source.
            for (int i = 0; i < n; i++) // Process all n indexed items in order.
            { // Process the current item selected by the i index.
                searchSpace.Clamp(salps[i]); // Perform the clamp operation before continuing with this path.
                objectives[i] = context.Evaluate(salps[i], state); // Write the indexed entry from the objective coordinates into its indexed slot.
                RequireFinite(objectives[i]); // Validate the current objective before it can affect ranking or selection.

                if (problem.Sense.IsBetter(objectives[i], foodFitness)) // Use the predicate's outcome to decide whether to enter the guarded work.
                { // Enter the replacement path only for a better objective under the configured sense.
                    foodFitness = objectives[i]; // Refresh the food fitness from the selected indexed value.
                    Array.Copy(salps[i], food, dimension); // Perform the copy operation before continuing with this path.
                } // Keep the improvement update within the successful comparison branch.

                StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
            } // Finish the current indexed update before advancing i.

            state = new SalpSwarmAlgorithmState( // Update the current algorithm state for the current search step.
                iteration, // Capture the current iteration index in the state snapshot.
                SalpSwarmAlgorithmPhase.CompletedIteration, // Read the completed iteration value for SalpSwarmAlgorithmState.
                n, // Carry the computed n into SalpSwarmAlgorithmState.
                c1, // Supply c1 as input 4 to SalpSwarmAlgorithmState.
                foodFitness); // Carry the computed food fitness into SalpSwarmAlgorithmState.

            context.CompleteIteration(state.FoodFitness, state); // Perform the complete iteration operation before continuing with this path.

            StoppingDecision iterationStop = context.EvaluateStopping(state); // Check the stopping policy against the state reached at this iteration boundary.
            if (iterationStop.ShouldStop) // Honor the stopping decision before starting another iteration.
                return context.Complete(iterationStop, state); // Finalize optimization through the shared context so its accounting is retained.
        } // Finish the current indexed update before advancing iteration.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop( // Use the value computed by Stop as an input to Complete.
                "MaximumSalpSwarmIterations", // Supply the literal text used by Stop on this path.
                "The configured SSA iteration limit was reached."), // Supply the literal text used by Stop on this path.
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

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
            throw new InvalidOperationException("SSA requires finite objective values."); // Stop this path and report the exception instead of returning a partial result.
    } // Return control to the caller after RequireFinite completes.
} // End the scope of the members that make up SalpSwarmAlgorithmOptimizer.
