using MetaheuristicsPlatform.Algorithms.Multiobjective.Advanced; // Bring the MetaheuristicsPlatform.Algorithms.Multiobjective.Advanced contracts into scope for this file.
using MetaheuristicsPlatform.Algorithms.Multiobjective.NsgaIII; // Bring the MetaheuristicsPlatform.Algorithms.Multiobjective.NsgaIII contracts into scope for this file.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Moeadd; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multiobjective.Moeadd namespace.

/// <summary>Implements MOEA/DD for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous native multiobjective Pareto optimization</remarks>
public sealed class MoeaddOptimizer : // Keep the state and operations for MoeaddOptimizer together.
    IMultiobjectiveOptimizer<MoeaddParameters> // Provide the IMultiobjectiveOptimizer<MoeaddParameters> contract through this implementation.
{ // Keep the implementation and owned state for MoeaddOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.Moeadd, // Set the id for later work on this path.
            Name = "MOEA/DD", // Set the constructed object's name before using it.
            Acronym = "MOEA/DD", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Evolutionary, // Classify the algorithm by its use of evolutionary search mechanisms.
            Mechanisms = MetaheuristicMechanism.Adaptive, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = new[] { MoeaddReferences.LiDebZhangKwong2015 } // Set the constructed object's references before using it.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
    /// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
    /// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
    /// <returns>The recorded optimization outcome.</returns>
    public MultiobjectiveOptimizationResult Optimize( // Runs this optimizer for the supplied problem and algorithm configuration.
        IContinuousMultiobjectiveOptimizationProblem problem, // Problem that supplies the objective and any domain-specific constraints.
        MoeaddParameters parameters, // Algorithm-specific configuration for this run.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        parameters.Validate(); // Reject inconsistent search settings before using them.

        IRandomSource random = // Resolve the random source used by the operations that follow.
            MultiobjectiveToolkit.CreateRandom( // Compute the caller's random stream using the operation and inputs below.
                options, // Use the configured execution controls when building the requested state or component.
                out ulong seed); // Receive the seed produced by CreateRandom in this scope.

        int evaluations = 0; // Start local evaluation accounting before this operation makes any objective calls.

        List<MoCandidate> population = // Compute the parent population once for the operations that follow.
            MultiobjectiveToolkit.Initialize( // Compute the parent population using the operation and inputs below.
                problem, // Provide the objective and representation used to prepare the algorithm state.
                parameters.PopulationSize, // Use the configured population size when building the requested state or component.
                random, // Use the caller's random stream when building the requested state or component.
                ref evaluations); // Use the objective-evaluation count when building the requested state or component.

        double[][] references = // Keep the references local to the operation that uses it below.
            ReferenceDirectionUtilities.DasDennis( // Compute references from the inputs supplied in the following call.
                problem.ObjectiveCount, // Use problem's objective count as an input to DasDennis.
                parameters.ReferenceDivisions); // Use the configured reference divisions for this operation.

        double mutationProbability = // Resolve how often the mutation step should act on eligible candidates.
            parameters.MutationProbability < 0 // Resolve mutation probability using the condition that selects the appropriate value.
                ? 1.0 / problem.SearchSpace.Dimension // Use this value when the preceding condition holds.
                : parameters.MutationProbability; // Use this alternative when the preceding condition fails.

        for (int generation = 0; // Index this pass using the configured generation limit as its boundary.
             generation < parameters.MaximumGenerations; // Keep this pass within the range ending at parameters.MaximumGenerations.
             generation++) // Advance the current generation index after accounting for the current item.
        { // Process the current item selected by the generation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            MultiobjectiveToolkit.SortFronts( // Perform the sort fronts operation before continuing with this path.
                population, // Pass the parent population to SortFronts.
                problem.ObjectiveSenses); // Compare each objective in the direction specified by the problem.

            List<MoCandidate> offspring = // Keep the offspring local to the operation that uses it below.
                new(parameters.PopulationSize); // Construct the value used for offspring before invoking its consumers.

            while (offspring.Count < // Recheck the continuation condition before performing another pass.
                   parameters.PopulationSize) // Use the configured population size on the right side of the range comparison.
            { // Perform one pass while the loop condition still permits progress.
                MoCandidate first = // Keep the first local to the operation that uses it below.
                    MultiobjectiveToolkit.Tournament( // Compute first from the inputs supplied in the following call.
                        population, // Pass the parent population to Tournament.
                        random); // Pass the caller's random stream to Tournament.

                MoCandidate second = // Keep the second local to the operation that uses it below.
                    MultiobjectiveToolkit.Tournament( // Compute second from the inputs supplied in the following call.
                        population, // Pass the parent population to Tournament.
                        random); // Pass the caller's random stream to Tournament.

                double[] child = // Keep the child local to the operation that uses it below.
                    MultiobjectiveToolkit.SbxChild( // Compute child from the inputs supplied in the following call.
                        first.Position, // Use first's position as an input to SbxChild.
                        second.Position, // Use second's position as an input to SbxChild.
                        problem.SearchSpace, // Use the representation and bounds attached to this problem instance.
                        random, // Pass the caller's random stream to SbxChild.
                        parameters.CrossoverProbability, // Use the configured crossover probability for this operation.
                        parameters.DistributionIndex); // Use the configured distribution index for this operation.

                MultiobjectiveToolkit.PolynomialMutate( // Perturb the offspring using the bounded polynomial mutation operator.
                    child, // Supply child as input 1 to PolynomialMutate.
                    problem.SearchSpace, // Use the representation and bounds attached to this problem instance.
                    random, // Pass the caller's random stream to PolynomialMutate.
                    mutationProbability, // Supply mutationProbability as input 4 to PolynomialMutate.
                    parameters.DistributionIndex); // Use the configured distribution index for this operation.

                problem.SearchSpace.Clamp(child); // Project the offspring coordinates back into the allowed representation.

                offspring.Add( // Retain the supplied entry in the destination collection.
                    MultiobjectiveToolkit.Evaluate( // Use the value computed by Evaluate as an input to Add.
                        problem, // Supply the problem definition to the evaluation operation.
                        child, // Supply child as input 2 to Evaluate.
                        ref evaluations)); // Supply the objective-evaluation count to the evaluation operation.
            } // Return to the condition before attempting another pass.

            List<MoCandidate> union = // Keep the union local to the operation that uses it below.
                new(population.Count + offspring.Count); // Construct the value used for union before invoking its consumers.

            union.AddRange(population); // Append the supplied group of entries in one operation.
            union.AddRange(offspring); // Append the supplied group of entries in one operation.

            population = // Update the parent population for the current search step.
                Select( // Use the result of Select to refresh the population.
                    union, // Carry the computed union into Select.
                    parameters.PopulationSize, // Use the configured population size when determining the next selection.
                    references, // Carry the computed references into Select.
                    parameters.PbiTheta, // Use the configured pbi theta for this operation.
                    problem.ObjectiveSenses); // Compare each objective in the direction specified by the problem.
        } // Finish the current indexed update before advancing generation.

        return new MultiobjectiveOptimizationResult( // Package this path's result using MultiobjectiveOptimizationResult.
            MultiobjectiveToolkit.ResultFront( // Use the value computed by ResultFront as an input to MultiobjectiveOptimizationResult.
                population, // Pass the parent population to ResultFront.
                problem.ObjectiveSenses), // Use problem's objective senses as an input to ResultFront.
            evaluations, // Pass the objective-evaluation count to MultiobjectiveOptimizationResult.
            parameters.MaximumGenerations, // Pass the configured generation limit to MultiobjectiveOptimizationResult.
            seed); // Pass the seed controlling the stochastic sequence to MultiobjectiveOptimizationResult.
    } // End the run after its result or stopping path has been resolved.

    private static List<MoCandidate> Select( // Expose the result of select through the List<MoCandidate> contract.
        IReadOnlyList<MoCandidate> candidates, // Receive the candidates through the IReadOnlyList<MoCandidate> contract.
        int size, // Receive the size through the int contract.
        double[][] references, // Receive the references through the double[][] contract.
        double theta, // Receive the theta through the double contract.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        List<List<MoCandidate>> fronts = // Keep the fronts local to the operation that uses it below.
            MultiobjectiveToolkit.SortFronts( // Compute fronts from the inputs supplied in the following call.
                candidates, // Supply candidates as input 1 to SortFronts.
                senses); // Pass the directions for the objective coordinates to SortFronts.

        List<MoCandidate> selected = // Keep the selected local to the operation that uses it below.
            new(size); // Construct the value used for selected before invoking its consumers.

        foreach (List<MoCandidate> front in fronts) // Process each front from the supplied sequence.
        { // Handle the current front from the input sequence.
            if (selected.Count + front.Count <= size) // Enter this case when the value reaches the lower side of the comparison boundary.
            { // Apply the case selected by the size of the inputs or current state.
                selected.AddRange(front); // Append the supplied group of entries in one operation.
                continue; // Leave this entry out of the remaining work for the current pass.
            } // Finish processing the size-dependent case.

            int needed = // Keep the needed local to the operation that uses it below.
                size - // Use the size as the starting value of the difference.
                selected.Count; // Subtract this value from the first term.

            selected.AddRange( // Append the supplied group of entries in one operation.
                DecompositionPick( // Use the value computed by DecompositionPick as an input to AddRange.
                    front, // Supply front as input 1 to DecompositionPick.
                    candidates, // Supply candidates as input 2 to DecompositionPick.
                    references, // Supply references as input 3 to DecompositionPick.
                    theta, // Supply theta as input 4 to DecompositionPick.
                    senses, // Pass the directions for the objective coordinates to DecompositionPick.
                    needed)); // Supply needed as input 6 to DecompositionPick.

            break; // Leave the current loop or selector after resolving this case.
        } // Finish the current front before advancing the sequence.

        return selected // Return the result produced by ToList directly to the caller.
            .Select(MultiobjectiveToolkit.Clone) // Project each input entry to the form consumed by the next stage.
            .ToList(); // Materialize the sequence for stable indexed access or local changes.
    } // Return the selected item or outcome before the caller applies the next update.

    private static IEnumerable<MoCandidate> DecompositionPick( // Expose the result of decomposition pick through the IEnumerable<MoCandidate> contract.
        IReadOnlyList<MoCandidate> front, // Receive the front through the IReadOnlyList<MoCandidate> contract.
        IReadOnlyList<MoCandidate> population, // Use the parent population supplied by the caller.
        double[][] references, // Receive the references through the double[][] contract.
        double theta, // Receive the theta through the double contract.
        IReadOnlyList<OptimizationSense> senses, // Carry one optimization direction per objective coordinate.
        int needed) // Receive the needed through the int contract.
    { // Prepare the local state needed to produce the result of DecompositionPick.
        Dictionary<int, List<(MoCandidate Candidate, double Value)>> regions = // Keep the regions local to the operation that uses it below.
            new(); // Construct the value used for regions before invoking its consumers.

        foreach (MoCandidate candidate in front) // Process each candidate from the supplied sequence.
        { // Handle the current candidate from the input sequence.
            double[] normalized = // Keep the normalized local to the operation that uses it below.
                MultiobjectiveAdvancedToolkit.NormalizeObjectives( // Compute normalized from the inputs supplied in the following call.
                    candidate, // Pass the candidate solution to NormalizeObjectives.
                    population, // Pass the parent population to NormalizeObjectives.
                    senses); // Pass the directions for the objective coordinates to NormalizeObjectives.

            var association = // Keep the association local to the operation that uses it below.
                ReferenceDirectionUtilities.Associate( // Compute association from the inputs supplied in the following call.
                    normalized, // Supply normalized as input 1 to Associate.
                    references); // Supply references as input 2 to Associate.

            double value = // Keep the value local to the operation that uses it below.
                MultiobjectiveAdvancedToolkit.Pbi( // Compute value from the inputs supplied in the following call.
                    normalized, // Supply normalized as input 1 to Pbi.
                    references[association.Reference], // Pass the selected entry from references to Pbi.
                    theta); // Supply theta as input 3 to Pbi.

            if (!regions.TryGetValue( // Handle the case rejected by the predicate.
                    association.Reference, // Use association's reference as an input to TryGetValue.
                    out List<(MoCandidate Candidate, double Value)>? list)) // Receive the list produced by TryGetValue in this scope.
            { // Keep the work that depends on this condition within the guarded path.
                list = new(); // Set the list for later work on this path.
                regions[association.Reference] = list; // Store this step's value in the selected entry of regions.
            } // Rejoin the enclosing operation after handling this condition.

            list.Add((candidate, value)); // Retain the supplied entry in the destination collection.
        } // Finish the current candidate before advancing the sequence.

        List<MoCandidate> chosen = new(); // Keep the chosen local to the operation that uses it below.

        while (chosen.Count < needed && // Recheck the continuation condition before performing another pass.
               regions.Count > 0) // Finish the continuation test before attempting the next pass.
        { // Perform one pass while the loop condition still permits progress.
            foreach (int region in regions.Keys.ToArray()) // Process each region from the supplied sequence.
            { // Handle the current region from the input sequence.
                if (chosen.Count >= needed) // Enter this case when the value reaches the upper side of the comparison boundary.
                    break; // End the current traversal once this branch establishes its outcome.

                List<(MoCandidate Candidate, double Value)> list = // Keep the list local to the operation that uses it below.
                    regions[region]; // Provide the initial value for the list.

                if (list.Count == 0) // Apply the case that requires these values to match.
                { // Apply the case selected by the size of the inputs or current state.
                    regions.Remove(region); // Exclude the selected entry from the collection before later consumers inspect it.
                    continue; // Leave this entry out of the remaining work for the current pass.
                } // Finish processing the size-dependent case.

                int best = // Compute the best solution retained so far once for the operations that follow.
                    Enumerable.Range(0, list.Count) // Compute the best solution retained so far using the operation and inputs below.
                        .OrderBy(index => list[index].Value) // Apply the stated ordering key to the sequence.
                        .First(); // Read or invoke the first member on the value produced above.

                chosen.Add( // Retain the supplied entry in the destination collection.
                    list[best].Candidate); // Read the candidate value for Add.

                list.RemoveAt(best); // Exclude the selected entry from the collection before later consumers inspect it.

                if (list.Count == 0) // Apply the case that requires these values to match.
                    regions.Remove(region); // Exclude the selected entry from the collection before later consumers inspect it.
            } // Finish the current region before advancing the sequence.
        } // Return to the condition before attempting another pass.

        return chosen; // Pass the resulting chosen back to the caller.
    } // End DecompositionPick after resolving its result or failure path.
} // End the scope of the members that make up MoeaddOptimizer.
