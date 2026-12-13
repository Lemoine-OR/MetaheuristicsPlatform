using System.Buffers; // Bring the System.Buffers contracts into scope for this file.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Ibea; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multiobjective.Ibea namespace.
/// <summary>Implements Indicator-Based Evolutionary Algorithm for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous native multiobjective Pareto optimization</remarks>
public sealed class IbeaOptimizer : IMultiobjectiveOptimizer<IbeaParameters> // Provide the IMultiobjectiveOptimizer<IbeaParameters> contract through IbeaOptimizer.
{ // Keep the implementation and owned state for IbeaOptimizer within this type.
    private const int MaximumCachedPopulation = 256; // Keep the maximum cached population as state owned by this type.

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id = MetaheuristicAlgorithmIds.Ibea, // Set the id for later work on this path.
        Name = "Indicator-Based Evolutionary Algorithm", // Set the constructed object's name before using it.
        Acronym = "IBEA", // Set the constructed object's acronym before using it.
        SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
        Families = MetaheuristicFamily.Evolutionary, // Classify the algorithm by its use of evolutionary search mechanisms.
        Mechanisms = MetaheuristicMechanism.Adaptive, // Set the constructed object's mechanisms before using it.
        SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
        IsStochastic = true, // Indicate that the algorithm consumes a random stream.
        References = new[] { IbeaReferences.ZitzlerKunzli2004 } // Set the constructed object's references before using it.
    }; // Complete the initialized value before exposing it to subsequent work.
    /// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
    /// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
    /// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
    /// <returns>The recorded optimization outcome.</returns>
    public MultiobjectiveOptimizationResult Optimize( // Runs this optimizer for the supplied problem and algorithm configuration.
        IContinuousMultiobjectiveOptimizationProblem problem, // Problem that supplies the objective and any domain-specific constraints.
        IbeaParameters parameters, // Algorithm-specific configuration for this run.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        parameters.Validate(); // Reject inconsistent search settings before using them.
        IRandomSource random = MultiobjectiveToolkit.CreateRandom(options, out ulong seed); // Compute the caller's random stream once for the operations that follow.
        int evaluations = 0; // Start local evaluation accounting before this operation makes any objective calls.
        List<MoCandidate> population = MultiobjectiveToolkit.Initialize(problem, parameters.PopulationSize, random, ref evaluations); // Compute the parent population once for the operations that follow.
        double pm = parameters.MutationProbability < 0 ? 1.0 / problem.SearchSpace.Dimension : parameters.MutationProbability; // Keep the pm local to the operation that uses it below.
        for (int generation = 0; generation < parameters.MaximumGenerations; generation++) // Index this pass using the configured generation limit as its boundary.
        { // Process the current item selected by the generation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.
            AssignFitness(population, problem.ObjectiveSenses, parameters.Kappa); // Perform the assign fitness operation before continuing with this path.
            List<MoCandidate> children = new(parameters.PopulationSize); // Keep the children local to the operation that uses it below.
            while (children.Count < parameters.PopulationSize) // Recheck the continuation condition before performing another pass.
            { // Perform one pass while the loop condition still permits progress.
                MoCandidate a = IndicatorTournament(population, random); // Keep the a local to the operation that uses it below.
                MoCandidate b = IndicatorTournament(population, random); // Keep the b local to the operation that uses it below.
                double[] child = MultiobjectiveToolkit.SbxChild(a.Position, b.Position, problem.SearchSpace, random, parameters.CrossoverProbability, parameters.DistributionIndex); // Keep the child local to the operation that uses it below.
                MultiobjectiveToolkit.PolynomialMutate(child, problem.SearchSpace, random, pm, parameters.DistributionIndex); // Perform the polynomial mutate operation before continuing with this path.
                problem.SearchSpace.Clamp(child); // Project the offspring coordinates back into the allowed representation.
                children.Add(MultiobjectiveToolkit.Evaluate(problem, child, ref evaluations)); // Retain the supplied entry in the destination collection.
            } // Return to the condition before attempting another pass.
            population.AddRange(children); // Append the supplied group of entries in one operation.
            if (problem is ContinuousMultiobjectiveOptimizationProblem standardProblem && // Require all the stated predicates before taking this branch.
                population.Count <= MaximumCachedPopulation) // Require this additional predicate before entering the guarded branch.
            { // Apply the case selected by the size of the inputs or current state.
                TrimWithCachedContributions( // Perform the trim with cached contributions operation before continuing with this path.
                    population, parameters.PopulationSize, standardProblem.ObjectiveSenses, parameters.Kappa); // Pass the parent population to TrimWithCachedContributions.
                continue; // Leave this entry out of the remaining work for the current pass.
            } // Finish processing the size-dependent case.

            while (population.Count > parameters.PopulationSize) // Recheck the continuation condition before performing another pass.
            { // Perform one pass while the loop condition still permits progress.
                AssignFitness(population, problem.ObjectiveSenses, parameters.Kappa); // Perform the assign fitness operation before continuing with this path.
                int worst = Enumerable.Range(0, population.Count) // Keep the worst local to the operation that uses it below.
                    .OrderByDescending(index => population[index].Fitness) // Read or invoke the order by descending member on the value produced above.
                    .First(); // Read or invoke the first member on the value produced above.
                population.RemoveAt(worst); // Exclude the selected entry from the collection before later consumers inspect it.
            } // Return to the condition before attempting another pass.
        } // Finish the current indexed update before advancing generation.
        return new MultiobjectiveOptimizationResult( // Package this path's result using MultiobjectiveOptimizationResult.
            MultiobjectiveToolkit.ResultFront(population, problem.ObjectiveSenses), // Use the value computed by ResultFront as an input to MultiobjectiveOptimizationResult.
            evaluations, parameters.MaximumGenerations, seed); // Pass the objective-evaluation count to MultiobjectiveOptimizationResult.
    } // End the run after its result or stopping path has been resolved.
    private static void AssignFitness( // Perform assign fitness using the supplied inputs.
        IReadOnlyList<MoCandidate> population, // Use the parent population supplied by the caller.
        IReadOnlyList<OptimizationSense> senses, // Carry one optimization direction per objective coordinate.
        double kappa) // Receive the kappa through the double contract.
    { // Limit intermediate state for AssignFitness to the current operation.
        for (int i = 0; i < population.Count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            double sum = 0.0; // Initialize the running sum before accumulating contributions.
            for (int j = 0; j < population.Count; j++) // Process the indexed range using j to select the current entry.
            { // Process the current item selected by the j index.
                if (i == j) continue; // Apply the case that requires these values to match.
                sum += ComputeContribution(population[i], population[j], senses, kappa); // Accumulate this contribution in the running sum.
            } // Finish the current indexed update before advancing j.
            population[i].Fitness = sum; // Update the fitness on the existing instance.
        } // Finish the current indexed update before advancing i.
    } // Return control to the caller after AssignFitness completes.
    private static void TrimWithCachedContributions( // Perform trim with cached contributions using the supplied inputs.
        List<MoCandidate> population, // Use the parent population supplied by the caller.
        int targetCount, // Use the caller's target count to scope this operation.
        IReadOnlyList<OptimizationSense> senses, // Carry one optimization direction per objective coordinate.
        double kappa) // Receive the kappa through the double contract.
    { // Limit intermediate state for TrimWithCachedContributions to the current operation.
        int count = population.Count; // Keep the count local to the operation that uses it below.
        double[] contributions = ArrayPool<double>.Shared.Rent(count * count); // Keep the contributions local to the operation that uses it below.
        try // Run the operation under its associated recovery or cleanup policy.
        { // Protect this work with the cleanup that follows.
            Span<int> survivors = stackalloc int[count]; // Keep the survivors local to the operation that uses it below.
            for (int i = 0; i < count; i++) // Process the indexed range using i to select the current entry.
            { // Process the current item selected by the i index.
                survivors[i] = i; // Store this step's value in the selected entry of survivors.
                int row = i * count; // Keep the row local to the operation that uses it below.
                for (int j = 0; j < count; j++) // Process the indexed range using j to select the current entry.
                { // Process the current item selected by the j index.
                    if (i != j) // Handle the case where the compared values differ.
                        contributions[row + j] = ComputeContribution(population[i], population[j], senses, kappa); // Store this step's value in the selected entry of contributions.
                } // Finish the current indexed update before advancing j.
            } // Finish the current indexed update before advancing i.

            while (survivors.Length > targetCount) // Recheck the continuation condition before performing another pass.
            { // Perform one pass while the loop condition still permits progress.
                int worst = 0; // Keep the worst local to the operation that uses it below.
                double worstFitness = double.NaN; // Keep the worst fitness local to the operation that uses it below.
                for (int i = 0; i < survivors.Length; i++) // Visit each element of survivors in index order.
                { // Process the current item selected by the i index.
                    int row = survivors[i] * count; // Keep the row local to the operation that uses it below.
                    double sum = 0.0; // Initialize the running sum before accumulating contributions.

                    // Re-sum in population order to preserve floating-point rounding.
                    for (int j = 0; j < i; j++) // Process the indexed range using j to select the current entry.
                        sum += contributions[row + survivors[j]]; // Accumulate this contribution in the running sum.
                    for (int j = i + 1; j < survivors.Length; j++) // Process the indexed range using j to select the current entry.
                        sum += contributions[row + survivors[j]]; // Accumulate this contribution in the running sum.

                    population[i].Fitness = sum; // Update the fitness on the existing instance.
                    if (sum.CompareTo(worstFitness) > 0) // Enter this case when the value reaches the upper side of the comparison boundary.
                    { // Keep the work that depends on this condition within the guarded path.
                        worst = i; // Set the worst for later work on this path.
                        worstFitness = sum; // Set the worst fitness for later work on this path.
                    } // Rejoin the enclosing operation after handling this condition.
                } // Finish the current indexed update before advancing i.

                population.RemoveAt(worst); // Exclude the selected entry from the collection before later consumers inspect it.
                survivors[(worst + 1)..].CopyTo(survivors[worst..]); // Transfer the values in source order into the selected destination.
                survivors = survivors[..^1]; // Refresh the survivors from the selected indexed value.
            } // Return to the condition before attempting another pass.
        } // Leave the protected operation through its cleanup path.
        finally // Run this cleanup on both normal exit and exceptional exit.
        { // Enter the cleanup path on both normal and exceptional exit.
            ArrayPool<double>.Shared.Return(contributions); // Perform the return operation before continuing with this path.
        } // Complete cleanup before control leaves the protected operation.
    } // Return control to the caller after TrimWithCachedContributions completes.

    private static double ComputeContribution( // Calculate the contribution from the supplied inputs.
        MoCandidate candidate, // Use the candidate solution supplied by the caller.
        MoCandidate other, // Receive the other through the MoCandidate contract.
        IReadOnlyList<OptimizationSense> senses, // Carry one optimization direction per objective coordinate.
        double kappa) // Receive the kappa through the double contract.
    { // Perform this calculation using local intermediate values.
        double indicator = double.NegativeInfinity; // Keep the indicator local to the operation that uses it below.
        for (int objective = 0; objective < senses.Count; objective++) // Process the indexed range using objective to select the current entry.
        { // Process the current item selected by the objective index.
            double value = // Keep the value local to the operation that uses it below.
                MultiobjectiveToolkit.Normalize(other.Objectives[objective], senses[objective]) - // Use this value as the starting value of the difference.
                MultiobjectiveToolkit.Normalize(candidate.Objectives[objective], senses[objective]); // Subtract this value from the first term.
            indicator = Math.Max(indicator, value); // Replace the indicator with the value returned by Max.
        } // Finish the current indexed update before advancing objective.

        return Math.Exp(-indicator / kappa); // Return the result produced by Exp directly to the caller.
    } // Complete the calculation before returning to the surrounding algorithm.

    private static MoCandidate IndicatorTournament(IReadOnlyList<MoCandidate> population, IRandomSource random) // Expose the result of indicator tournament through the MoCandidate contract.
    { // Prepare the local state needed to produce the result of IndicatorTournament.
        MoCandidate a = population[random.NextInt32(population.Count)]; // Keep the a local to the operation that uses it below.
        MoCandidate b = population[random.NextInt32(population.Count)]; // Keep the b local to the operation that uses it below.
        return a.Fitness <= b.Fitness ? a : b; // Choose the caller-visible result according to the condition below.
    } // End IndicatorTournament after resolving its result or failure path.
} // End the scope of the members that make up IbeaOptimizer.
