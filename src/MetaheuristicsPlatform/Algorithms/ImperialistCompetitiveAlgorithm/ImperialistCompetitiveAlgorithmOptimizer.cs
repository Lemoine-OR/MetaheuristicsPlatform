using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.ImperialistCompetitiveAlgorithm; // Keep the following types in the MetaheuristicsPlatform.Algorithms.ImperialistCompetitiveAlgorithm namespace.

/// <summary>Implements Imperialist Competitive Algorithm for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous derivative-free optimization using countries, empires, assimilation, revolution and imperialistic competition</remarks>
public sealed class ImperialistCompetitiveAlgorithmOptimizer : // Keep the state and operations for ImperialistCompetitiveAlgorithmOptimizer together.
    IMetaheuristic<double[], ImperialistCompetitiveAlgorithmParameters> // Provide the IMetaheuristic<double[], ImperialistCompetitiveAlgorithmParameters> contract through this implementation.
{ // Keep the implementation and owned state for ImperialistCompetitiveAlgorithmOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id = MetaheuristicAlgorithmIds.ImperialistCompetitiveAlgorithm, // Set the id for later work on this path.
        Name = "Imperialist Competitive Algorithm", // Set the constructed object's name before using it.
        Acronym = "ICA", // Set the constructed object's acronym before using it.
        SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
        Families = MetaheuristicFamily.Other, // Set the constructed object's families before using it.
        Mechanisms = MetaheuristicMechanism.EvolutionaryOperators | MetaheuristicMechanism.Adaptive, // Set the constructed object's mechanisms before using it.
        SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
        IsStochastic = true, // Indicate that the algorithm consumes a random stream.
        References = [ImperialistCompetitiveAlgorithmReferences.AtashpazGargariLucas2007] // Set the constructed object's references before using it.
    }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public ImperialistCompetitiveAlgorithmParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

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
        ImperialistCompetitiveAlgorithmParameters parameters, // Algorithm-specific configuration for this run.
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
            throw new NotSupportedException("ICA requires ISpanContinuousOptimizationProblem."); // Stop this path and report the exception instead of returning a partial result.

        IBoundedContinuousSearchSpace searchSpace = continuousProblem.SearchSpace; // Use the checked continuous problem's search space for coordinate operations.
        int dimension = searchSpace.Dimension; // Use the representation's dimension to keep candidate storage aligned with the bounds.
        if (dimension <= 0) throw new InvalidOperationException("ICA requires a positive dimension."); // Handle the case where the number of decision coordinates has no positive value.

        int n = parameters.PopulationSize; // Keep the n local to the operation that uses it below.
        double[][] countries = CreatePopulation(n, dimension); // Keep the countries local to the operation that uses it below.
        double[] objectives = new double[n]; // Allocate storage for the objective coordinates before filling its entries.

        var context = new OptimizationContext<double[]>(Descriptor, problem, solutionCloner, stoppingCriterion, options, callback, cancellationToken); // Keep the context local to the operation that uses it below.
        var state = new ImperialistCompetitiveAlgorithmState(0, ImperialistCompetitiveAlgorithmPhase.Initialization, parameters.InitialImperialistCount, null); // Keep the state local to the operation that uses it below.
        context.Start(state); // Publish the initial state before advancing the search.

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            searchSpace.Sample(context.Random, countries[i]); // Perform the sample operation before continuing with this path.
            objectives[i] = context.Evaluate(countries[i], state); // Write the indexed entry from the objective coordinates into its indexed slot.
            RequireFinite(objectives[i]); // Validate the current objective before it can affect ranking or selection.
            StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
            if (stop.ShouldStop) return context.Complete(stop, state); // Finalize with the last search state as soon as the checkpoint requires stopping.
        } // Finish the current indexed update before advancing i.

        List<Empire> empires = CreateInitialEmpires(objectives, problem.Sense, parameters.InitialImperialistCount, context.Random); // Keep the empires local to the operation that uses it below.
        double[] candidate = new double[dimension]; // Allocate storage for the candidate solution before filling its entries.
        double[] direction = new double[dimension]; // Keep the direction local to the operation that uses it below.
        double[] orthogonal = new double[dimension]; // Keep the orthogonal local to the operation that uses it below.

        for (int iteration = 1; iteration <= parameters.MaximumIterations; iteration++) // Index this pass using the configured iteration limit as its boundary.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.
            state = new ImperialistCompetitiveAlgorithmState(iteration - 1, ImperialistCompetitiveAlgorithmPhase.Assimilation, empires.Count, null); // Update the current algorithm state for the current search step.

            foreach (Empire empire in empires) // Process each empire from the supplied sequence.
            { // Handle the current empire from the input sequence.
                foreach (int colony in empire.Colonies.ToArray()) // Process each colony from the supplied sequence.
                { // Handle the current colony from the input sequence.
                    Assimilate(countries[colony], countries[empire.ImperialistIndex], candidate, direction, orthogonal, parameters, context.Random); // Perform the assimilate operation before continuing with this path.
                    searchSpace.Clamp(candidate); // Project the proposed coordinates into the search space before using them.
                    double value = context.Evaluate(candidate, state); // Keep the value local to the operation that uses it below.
                    RequireFinite(value); // Enforce the constraint checked by RequireFinite before using the value below.
                    Array.Copy(candidate, countries[colony], dimension); // Perform the copy operation before continuing with this path.
                    objectives[colony] = value; // Write the indexed entry from the objective coordinates into its indexed slot.
                    if (problem.Sense.IsBetter(objectives[colony], objectives[empire.ImperialistIndex])) // Use the predicate's outcome to decide whether to enter the guarded work.
                        SwapCountries(countries, objectives, colony, empire.ImperialistIndex); // Perform the swap countries operation before continuing with this path.
                    StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
                    if (stop.ShouldStop) return context.Complete(stop, state); // Finalize with the last search state as soon as the checkpoint requires stopping.
                } // Finish the current colony before advancing the sequence.
            } // Finish the current empire before advancing the sequence.

            state = new ImperialistCompetitiveAlgorithmState(iteration - 1, ImperialistCompetitiveAlgorithmPhase.Revolution, empires.Count, null); // Update the current algorithm state for the current search step.
            foreach (Empire empire in empires) // Process each empire from the supplied sequence.
            { // Handle the current empire from the input sequence.
                foreach (int colony in empire.Colonies.ToArray()) // Process each colony from the supplied sequence.
                { // Handle the current colony from the input sequence.
                    if (context.Random.NextDouble() >= parameters.RevolutionRate) continue; // Enter this case when the value reaches the upper side of the comparison boundary.
                    searchSpace.Sample(context.Random, countries[colony]); // Perform the sample operation before continuing with this path.
                    objectives[colony] = context.Evaluate(countries[colony], state); // Write the indexed entry from the objective coordinates into its indexed slot.
                    RequireFinite(objectives[colony]); // Enforce the constraint checked by RequireFinite before using the value below.
                    if (problem.Sense.IsBetter(objectives[colony], objectives[empire.ImperialistIndex])) // Use the predicate's outcome to decide whether to enter the guarded work.
                        SwapCountries(countries, objectives, colony, empire.ImperialistIndex); // Perform the swap countries operation before continuing with this path.
                    StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
                    if (stop.ShouldStop) return context.Complete(stop, state); // Finalize with the last search state as soon as the checkpoint requires stopping.
                } // Finish the current colony before advancing the sequence.
            } // Finish the current empire before advancing the sequence.

            state = new ImperialistCompetitiveAlgorithmState(iteration - 1, ImperialistCompetitiveAlgorithmPhase.Competition, empires.Count, null); // Update the current algorithm state for the current search step.
            if (empires.Count > 1) // Enter this case when the value reaches the upper side of the comparison boundary.
                ImperialisticCompetition(empires, objectives, problem.Sense, parameters.ColonyCostWeight, context.Random); // Perform the imperialistic competition operation before continuing with this path.

            int bestIndex = BestIndex(objectives, problem.Sense); // Keep the best index available while comparing subsequent candidates.
            state = new ImperialistCompetitiveAlgorithmState(iteration, ImperialistCompetitiveAlgorithmPhase.CompletedIteration, empires.Count, objectives[bestIndex]); // Update the current algorithm state for the current search step.
            context.CompleteIteration(state.BestFitness, state); // Perform the complete iteration operation before continuing with this path.
            StoppingDecision iterationStop = context.EvaluateStopping(state); // Check the stopping policy against the state reached at this iteration boundary.
            if (iterationStop.ShouldStop) return context.Complete(iterationStop, state); // Finalize immediately with the current state when the iteration checkpoint requires it.
        } // Finish the current indexed update before advancing iteration.

        return context.Complete(StoppingDecision.Stop("MaximumICAIterations", "The configured ICA iteration limit was reached."), state); // Finalize optimization through the shared context so its accounting is retained.
    } // End the run after its result or stopping path has been resolved.

    private static void Assimilate(double[] colony, double[] imperialist, double[] candidate, double[] direction, double[] orthogonal, ImperialistCompetitiveAlgorithmParameters parameters, IRandomSource random) // Perform assimilate using the supplied inputs.
    { // Limit intermediate state for Assimilate to the current operation.
        double distanceSquared = 0.0; // Keep the distance squared local to the operation that uses it below.
        for (int d = 0; d < colony.Length; d++) { direction[d] = imperialist[d] - colony[d]; distanceSquared += direction[d] * direction[d]; } // Process the indexed range using d to select the current entry.
        double distance = Math.Sqrt(distanceSquared); // Compute the computed distance once for the operations that follow.
        if (distance == 0.0) { Array.Copy(colony, candidate, colony.Length); return; } // Special-case a zero value for the computed distance.
        for (int d = 0; d < colony.Length; d++) direction[d] /= distance; // Process the indexed range using d to select the current entry.
        double step = parameters.AssimilationCoefficient * distance * random.NextDouble(); // Keep the step local to the operation that uses it below.
        double angle = parameters.AssimilationAngleCoefficient * (2.0 * random.NextDouble() - 1.0); // Keep the angle local to the operation that uses it below.
        if (colony.Length == 1) { candidate[0] = colony[0] + step * direction[0]; return; } // Apply the case that requires these values to match.
        double dot = 0.0; // Keep the dot local to the operation that uses it below.
        double normSquared = 0.0; // Keep the norm squared local to the operation that uses it below.
        for (int d = 0; d < colony.Length; d++) { orthogonal[d] = 2.0 * random.NextDouble() - 1.0; dot += orthogonal[d] * direction[d]; } // Process the indexed range using d to select the current entry.
        for (int d = 0; d < colony.Length; d++) { orthogonal[d] -= dot * direction[d]; normSquared += orthogonal[d] * orthogonal[d]; } // Process the indexed range using d to select the current entry.
        if (normSquared <= double.Epsilon) { Array.Clear(orthogonal, 0, orthogonal.Length); orthogonal[0] = -direction[1]; orthogonal[1] = direction[0]; normSquared = orthogonal[0]*orthogonal[0] + orthogonal[1]*orthogonal[1]; } // Enter this case when the value reaches the lower side of the comparison boundary.
        double invNorm = 1.0 / Math.Sqrt(normSquared); // Keep the inv norm local to the operation that uses it below.
        double ca = Math.Cos(angle), sa = Math.Sin(angle); // Finish establishing the local ca before using it below.
        for (int d = 0; d < colony.Length; d++) candidate[d] = colony[d] + step * (ca * direction[d] + sa * orthogonal[d] * invNorm); // Process the indexed range using d to select the current entry.
    } // Return control to the caller after Assimilate completes.

    private static List<Empire> CreateInitialEmpires(double[] objectives, OptimizationSense sense, int imperialistCount, IRandomSource random) // Construct the initial empires consumed by the caller.
    { // Prepare the inputs and configuration assembled by CreateInitialEmpires.
        int[] order = Enumerable.Range(0, objectives.Length).OrderBy(i => OrientedCost(objectives[i], sense)).ToArray(); // Keep the order local to the operation that uses it below.
        var empires = new List<Empire>(imperialistCount); // Keep the empires local to the operation that uses it below.
        for (int i = 0; i < imperialistCount; i++) empires.Add(new Empire(order[i])); // Process the indexed range using i to select the current entry.
        double[] power = new double[imperialistCount]; // Keep the power local to the operation that uses it below.
        double worst = Enumerable.Range(0, imperialistCount).Max(i => OrientedCost(objectives[order[i]], sense)); // Keep the worst local to the operation that uses it below.
        double total = 0.0; // Initialize the running sum before accumulating contributions.
        for (int i = 0; i < imperialistCount; i++) { power[i] = worst - OrientedCost(objectives[order[i]], sense) + 1e-12; total += power[i]; } // Process the indexed range using i to select the current entry.
        for (int k = imperialistCount; k < order.Length; k++) empires[Roulette(power, total, random)].Colonies.Add(order[k]); // Process the indexed range using k to select the current entry.
        return empires; // Pass the resulting empires back to the caller.
    } // Finish construction before returning the requested component or value.

    private static void ImperialisticCompetition(List<Empire> empires, double[] objectives, OptimizationSense sense, double colonyWeight, IRandomSource random) // Perform imperialistic competition using the supplied inputs.
    { // Limit intermediate state for ImperialisticCompetition to the current operation.
        double[] totalCosts = empires.Select(e => TotalCost(e, objectives, sense, colonyWeight)).ToArray(); // Keep the total costs local to the operation that uses it below.
        int weakest = 0; // Keep the weakest local to the operation that uses it below.
        for (int i = 1; i < totalCosts.Length; i++) if (totalCosts[i] > totalCosts[weakest]) weakest = i; // Process the indexed range using i to select the current entry.
        Empire weak = empires[weakest]; // Keep the weak local to the operation that uses it below.
        int transferable = weak.Colonies.Count > 0 ? weak.Colonies.OrderByDescending(i => OrientedCost(objectives[i], sense)).First() : weak.ImperialistIndex; // Keep the transferable local to the operation that uses it below.
        double maxCost = totalCosts.Max(); // Keep the max cost local to the operation that uses it below.
        double[] power = new double[empires.Count]; // Keep the power local to the operation that uses it below.
        double totalPower = 0.0; // Keep the total power local to the operation that uses it below.
        for (int i = 0; i < empires.Count; i++) { if (i == weakest) continue; power[i] = maxCost - totalCosts[i] + 1e-12; totalPower += power[i]; } // Process the indexed range using i to select the current entry.
        int winner = Roulette(power, totalPower, random); // Keep the winner local to the operation that uses it below.
        if (winner == weakest) winner = Enumerable.Range(0, empires.Count).First(i => i != weakest); // Apply the case that requires these values to match.
        if (weak.Colonies.Count > 0) weak.Colonies.Remove(transferable); // Enter this case when the value reaches the upper side of the comparison boundary.
        empires[winner].Colonies.Add(transferable); // Retain the supplied entry in the destination collection.
        if (weak.Colonies.Count == 0) // Apply the case that requires these values to match.
        { // Apply the case selected by the size of the inputs or current state.
            if (transferable != weak.ImperialistIndex) empires[winner].Colonies.Add(weak.ImperialistIndex); // Handle the case where the compared values differ.
            empires.RemoveAt(weakest); // Exclude the selected entry from the collection before later consumers inspect it.
        } // Finish processing the size-dependent case.
    } // Return control to the caller after ImperialisticCompetition completes.

    private static double TotalCost(Empire e, double[] objectives, OptimizationSense sense, double weight) // Expose the result of total cost through the double contract.
    { // Prepare the local state needed to produce the result of TotalCost.
        double result = OrientedCost(objectives[e.ImperialistIndex], sense); // Keep the result local to the operation that uses it below.
        if (e.Colonies.Count == 0) return result; // Apply the case that requires these values to match.
        double mean = e.Colonies.Average(i => OrientedCost(objectives[i], sense)); // Compute the current mean once for the operations that follow.
        return result + weight * mean; // Return the computed value without retaining local intermediate state.
    } // End TotalCost after resolving its result or failure path.

    private static int Roulette(double[] weights, double total, IRandomSource random) // Expose the result of roulette through the int contract.
    { // Prepare the local state needed to produce the result of Roulette.
        if (!(total > 0.0) || !double.IsFinite(total)) return 0; // Take this branch when any of the stated alternatives holds.
        double threshold = random.NextDouble() * total, cumulative = 0.0; // Finish establishing the local threshold before using it below.
        for (int i = 0; i < weights.Length; i++) { cumulative += weights[i]; if (threshold < cumulative) return i; } // Process the indexed range using i to select the current entry.
        return weights.Length - 1; // Return the computed value without retaining local intermediate state.
    } // End Roulette after resolving its result or failure path.

    private static double OrientedCost(double value, OptimizationSense sense) => sense == OptimizationSense.Minimize ? value : -value; // Expose the result of oriented cost through the double contract.
    private static void SwapCountries(double[][] x, double[] f, int a, int b) { (x[a], x[b]) = (x[b], x[a]); (f[a], f[b]) = (f[b], f[a]); } // Keep this compact implementation of SwapCountries within its method scope.
    private static int BestIndex(ReadOnlySpan<double> values, OptimizationSense sense) { int b=0; for(int i=1;i<values.Length;i++) if(sense.IsBetter(values[i],values[b])) b=i; return b; } // Locate the candidate with the best score under the requested objective direction.
    private static double[][] CreatePopulation(int count, int dimension) { var x=new double[count][]; for(int i=0;i<count;i++) x[i]=new double[dimension]; return x; } // Construct the population consumed by the caller.
    private static void RequireFinite(double value) { if (!double.IsFinite(value)) throw new InvalidOperationException("ICA requires finite objective values."); } // Keep this compact implementation of RequireFinite within its method scope.
    private sealed class Empire(int imperialistIndex) { public int ImperialistIndex { get; } = imperialistIndex; public List<int> Colonies { get; } = []; } // Keep the state and operations for Empire together.
} // End the scope of the members that make up ImperialistCompetitiveAlgorithmOptimizer.
