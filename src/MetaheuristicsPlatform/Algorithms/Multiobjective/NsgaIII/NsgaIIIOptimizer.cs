using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.NsgaIII; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multiobjective.NsgaIII namespace.
/// <summary>Implements NSGA-III for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous native multiobjective Pareto optimization</remarks>
public sealed class NsgaIIIOptimizer : IMultiobjectiveOptimizer<NsgaIIIParameters> // Provide the IMultiobjectiveOptimizer<NsgaIIIParameters> contract through NsgaIIIOptimizer.
{ // Keep the implementation and owned state for NsgaIIIOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id = MetaheuristicAlgorithmIds.NsgaIII, // Set the id for later work on this path.
        Name = "NSGA-III", // Set the constructed object's name before using it.
        Acronym = "NSGA-III", // Set the constructed object's acronym before using it.
        SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
        Families = MetaheuristicFamily.Evolutionary, // Classify the algorithm by its use of evolutionary search mechanisms.
        Mechanisms = MetaheuristicMechanism.Adaptive, // Set the constructed object's mechanisms before using it.
        SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
        IsStochastic = true, // Indicate that the algorithm consumes a random stream.
        References = new[] { NsgaIIIReferences.DebJain2014 } // Set the constructed object's references before using it.
    }; // Complete the initialized value before exposing it to subsequent work.
    /// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
    /// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
    /// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
    /// <returns>The recorded optimization outcome.</returns>
    public MultiobjectiveOptimizationResult Optimize( // Runs this optimizer for the supplied problem and algorithm configuration.
        IContinuousMultiobjectiveOptimizationProblem problem, // Problem that supplies the objective and any domain-specific constraints.
        NsgaIIIParameters parameters, // Algorithm-specific configuration for this run.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        parameters.Validate(); // Reject inconsistent search settings before using them.
        IRandomSource random = MultiobjectiveToolkit.CreateRandom(options, out ulong seed); // Compute the caller's random stream once for the operations that follow.
        int evaluations = 0; // Start local evaluation accounting before this operation makes any objective calls.
        List<MoCandidate> population = MultiobjectiveToolkit.Initialize(problem, parameters.PopulationSize, random, ref evaluations); // Compute the parent population once for the operations that follow.
        double[][] references = ReferenceDirectionUtilities.DasDennis(problem.ObjectiveCount, parameters.ReferenceDivisions); // Keep the references local to the operation that uses it below.
        double pm = parameters.MutationProbability < 0 ? 1.0 / problem.SearchSpace.Dimension : parameters.MutationProbability; // Keep the pm local to the operation that uses it below.
        for (int generation = 0; generation < parameters.MaximumGenerations; generation++) // Index this pass using the configured generation limit as its boundary.
        { // Process the current item selected by the generation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.
            MultiobjectiveToolkit.SortFronts(population, problem.ObjectiveSenses); // Perform the sort fronts operation before continuing with this path.
            List<MoCandidate> children = new(parameters.PopulationSize); // Keep the children local to the operation that uses it below.
            while (children.Count < parameters.PopulationSize) // Recheck the continuation condition before performing another pass.
            { // Perform one pass while the loop condition still permits progress.
                MoCandidate a = MultiobjectiveToolkit.Tournament(population, random); // Keep the a local to the operation that uses it below.
                MoCandidate b = MultiobjectiveToolkit.Tournament(population, random); // Keep the b local to the operation that uses it below.
                double[] child = MultiobjectiveToolkit.SbxChild(a.Position, b.Position, problem.SearchSpace, random, parameters.CrossoverProbability, parameters.DistributionIndex); // Keep the child local to the operation that uses it below.
                MultiobjectiveToolkit.PolynomialMutate(child, problem.SearchSpace, random, pm, parameters.DistributionIndex); // Perform the polynomial mutate operation before continuing with this path.
                problem.SearchSpace.Clamp(child); // Project the offspring coordinates back into the allowed representation.
                children.Add(MultiobjectiveToolkit.Evaluate(problem, child, ref evaluations)); // Retain the supplied entry in the destination collection.
            } // Return to the condition before attempting another pass.
            List<MoCandidate> combined = new(population.Count + children.Count); // Keep the combined local to the operation that uses it below.
            combined.AddRange(population); // Append the supplied group of entries in one operation.
            combined.AddRange(children); // Append the supplied group of entries in one operation.
            population = Select(combined, parameters.PopulationSize, problem.ObjectiveSenses, references, random); // Update the parent population for the current search step.
        } // Finish the current indexed update before advancing generation.
        return new MultiobjectiveOptimizationResult( // Package this path's result using MultiobjectiveOptimizationResult.
            MultiobjectiveToolkit.ResultFront(population, problem.ObjectiveSenses), // Use the value computed by ResultFront as an input to MultiobjectiveOptimizationResult.
            evaluations, parameters.MaximumGenerations, seed); // Pass the objective-evaluation count to MultiobjectiveOptimizationResult.
    } // End the run after its result or stopping path has been resolved.
    private static List<MoCandidate> Select( // Expose the result of select through the List<MoCandidate> contract.
        IReadOnlyList<MoCandidate> candidates, // Receive the candidates through the IReadOnlyList<MoCandidate> contract.
        int size, // Receive the size through the int contract.
        IReadOnlyList<OptimizationSense> senses, // Carry one optimization direction per objective coordinate.
        double[][] references, // Receive the references through the double[][] contract.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        List<List<MoCandidate>> fronts = MultiobjectiveToolkit.SortFronts(candidates, senses); // Keep the fronts local to the operation that uses it below.
        List<MoCandidate> selected = new(size); // Keep the selected local to the operation that uses it below.
        List<MoCandidate>? lastFront = null; // Keep the last front local to the operation that uses it below.
        foreach (List<MoCandidate> front in fronts) // Process each front from the supplied sequence.
        { // Handle the current front from the input sequence.
            if (selected.Count + front.Count <= size) // Enter this case when the value reaches the lower side of the comparison boundary.
                selected.AddRange(front); // Append the supplied group of entries in one operation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                lastFront = front; // Set the last front for later work on this path.
                break; // End the current traversal once this branch establishes its outcome.
            } // Finish the alternative path before continuing.
        } // Finish the current front before advancing the sequence.
        if (lastFront is null || selected.Count == size) // Take this branch when any of the stated alternatives holds.
            return selected.Take(size).ToList(); // Return the result produced by ToList directly to the caller.
        List<MoCandidate> pool = new(selected.Count + lastFront.Count); // Keep the pool local to the operation that uses it below.
        pool.AddRange(selected); // Append the supplied group of entries in one operation.
        pool.AddRange(lastFront); // Append the supplied group of entries in one operation.
        double[][] normalized = ReferenceDirectionUtilities.NormalizeObjectives(pool, senses); // Keep the normalized local to the operation that uses it below.
        Dictionary<MoCandidate, (int Reference, double Distance)> association = new(); // Keep the association local to the operation that uses it below.
        for (int i = 0; i < pool.Count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            var item = ReferenceDirectionUtilities.Associate(normalized[i], references); // Keep the item local to the operation that uses it below.
            association[pool[i]] = item; // Store this step's value in the selected entry of association.
        } // Finish the current indexed update before advancing i.
        int[] nicheCount = new int[references.Length]; // Track the niche count separately from the candidate data.
        foreach (MoCandidate candidate in selected) // Process each candidate from the supplied sequence.
            nicheCount[association[candidate].Reference]++; // Advance the count or index after processing the current entry.
        List<MoCandidate> remaining = new(lastFront); // Keep the remaining local to the operation that uses it below.
        while (selected.Count < size && remaining.Count > 0) // Recheck the continuation condition before performing another pass.
        { // Perform one pass while the loop condition still permits progress.
            int minimum = remaining.Min(candidate => nicheCount[association[candidate].Reference]); // Keep the minimum local to the operation that uses it below.
            int[] eligibleReferences = remaining // Keep the eligible references local to the operation that uses it below.
                .Select(candidate => association[candidate].Reference) // Project each input entry to the form consumed by the next stage.
                .Distinct() // Read or invoke the distinct member on the value produced above.
                .Where(reference => nicheCount[reference] == minimum) // Keep only entries that satisfy the specified predicate.
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.
            int reference = eligibleReferences[random.NextInt32(eligibleReferences.Length)]; // Keep the reference local to the operation that uses it below.
            List<MoCandidate> niche = remaining // Keep the niche local to the operation that uses it below.
                .Where(candidate => association[candidate].Reference == reference) // Keep only entries that satisfy the specified predicate.
                .ToList(); // Materialize the sequence for stable indexed access or local changes.
            MoCandidate chosen = nicheCount[reference] == 0 // Keep the chosen local to the operation that uses it below.
                ? niche.OrderBy(candidate => association[candidate].Distance).First() // Use this value when the preceding condition holds.
                : niche[random.NextInt32(niche.Count)]; // Use this alternative when the preceding condition fails.
            selected.Add(chosen); // Retain the supplied entry in the destination collection.
            remaining.Remove(chosen); // Exclude the selected entry from the collection before later consumers inspect it.
            nicheCount[reference]++; // Advance the count or index after processing the current entry.
        } // Return to the condition before attempting another pass.
        return selected; // Pass the resulting selected back to the caller.
    } // Return the selected item or outcome before the caller applies the next update.
} // End the scope of the members that make up NsgaIIIOptimizer.
