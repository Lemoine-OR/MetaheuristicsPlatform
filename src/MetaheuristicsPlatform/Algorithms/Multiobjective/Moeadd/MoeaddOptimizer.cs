using MetaheuristicsPlatform.Algorithms.Multiobjective.Advanced;
using MetaheuristicsPlatform.Algorithms.Multiobjective.NsgaIII;
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Moeadd;

/// <summary>Implements MOEA/DD for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous native multiobjective Pareto optimization</remarks>
public sealed class MoeaddOptimizer :
    IMultiobjectiveOptimizer<MoeaddParameters>
{ // Keep the implementation and owned state for MoeaddOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.Moeadd,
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
                out ulong seed);

        int evaluations = 0; // Start local evaluation accounting before this operation makes any objective calls.

        List<MoCandidate> population = // Compute the parent population once for the operations that follow.
            MultiobjectiveToolkit.Initialize( // Compute the parent population using the operation and inputs below.
                problem, // Provide the objective and representation used to prepare the algorithm state.
                parameters.PopulationSize, // Use the configured population size when building the requested state or component.
                random, // Use the caller's random stream when building the requested state or component.
                ref evaluations); // Use the objective-evaluation count when building the requested state or component.

        double[][] references =
            ReferenceDirectionUtilities.DasDennis( // Compute references from the inputs supplied in the following call.
                problem.ObjectiveCount,
                parameters.ReferenceDivisions); // Use the configured reference divisions for this operation.

        double mutationProbability =
            parameters.MutationProbability < 0 // Resolve mutation probability using the condition that selects the appropriate value.
                ? 1.0 / problem.SearchSpace.Dimension
                : parameters.MutationProbability;

        for (int generation = 0; // Index this pass using the configured generation limit as its boundary.
             generation < parameters.MaximumGenerations; // Keep this pass within the range ending at parameters.MaximumGenerations.
             generation++) // Advance the current generation index after accounting for the current item.
        { // Process the current item selected by the generation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            MultiobjectiveToolkit.SortFronts(
                population, // Pass the parent population to SortFronts.
                problem.ObjectiveSenses); // Compare each objective in the direction specified by the problem.

            List<MoCandidate> offspring =
                new(parameters.PopulationSize); // Construct the value used for offspring before invoking its consumers.

            while (offspring.Count <
                   parameters.PopulationSize)
            { // Perform one pass while the loop condition still permits progress.
                MoCandidate first =
                    MultiobjectiveToolkit.Tournament( // Compute first from the inputs supplied in the following call.
                        population, // Pass the parent population to Tournament.
                        random); // Pass the caller's random stream to Tournament.

                MoCandidate second =
                    MultiobjectiveToolkit.Tournament( // Compute second from the inputs supplied in the following call.
                        population, // Pass the parent population to Tournament.
                        random); // Pass the caller's random stream to Tournament.

                double[] child =
                    MultiobjectiveToolkit.SbxChild( // Compute child from the inputs supplied in the following call.
                        first.Position,
                        second.Position,
                        problem.SearchSpace, // Use the representation and bounds attached to this problem instance.
                        random, // Pass the caller's random stream to SbxChild.
                        parameters.CrossoverProbability, // Use the configured crossover probability for this operation.
                        parameters.DistributionIndex); // Use the configured distribution index for this operation.

                MultiobjectiveToolkit.PolynomialMutate(
                    child,
                    problem.SearchSpace, // Use the representation and bounds attached to this problem instance.
                    random, // Pass the caller's random stream to PolynomialMutate.
                    mutationProbability,
                    parameters.DistributionIndex); // Use the configured distribution index for this operation.

                problem.SearchSpace.Clamp(child);

                offspring.Add(
                    MultiobjectiveToolkit.Evaluate(
                        problem, // Supply the problem definition to the evaluation operation.
                        child,
                        ref evaluations)); // Supply the objective-evaluation count to the evaluation operation.
            } // Return to the condition before attempting another pass.

            List<MoCandidate> union =
                new(population.Count + offspring.Count); // Construct the value used for union before invoking its consumers.

            union.AddRange(population);
            union.AddRange(offspring);

            population = // Update the parent population for the current search step.
                Select(
                    union, // Carry the computed union into Select.
                    parameters.PopulationSize, // Use the configured population size when determining the next selection.
                    references, // Carry the computed references into Select.
                    parameters.PbiTheta, // Use the configured pbi theta for this operation.
                    problem.ObjectiveSenses); // Compare each objective in the direction specified by the problem.
        } // Finish the current indexed update before advancing generation.

        return new MultiobjectiveOptimizationResult( // Package this path's result using MultiobjectiveOptimizationResult.
            MultiobjectiveToolkit.ResultFront(
                population, // Pass the parent population to ResultFront.
                problem.ObjectiveSenses),
            evaluations, // Pass the objective-evaluation count to MultiobjectiveOptimizationResult.
            parameters.MaximumGenerations, // Pass the configured generation limit to MultiobjectiveOptimizationResult.
            seed); // Pass the seed controlling the stochastic sequence to MultiobjectiveOptimizationResult.
    } // End the run after its result or stopping path has been resolved.

    private static List<MoCandidate> Select(
        IReadOnlyList<MoCandidate> candidates,
        int size,
        double[][] references,
        double theta,
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        List<List<MoCandidate>> fronts =
            MultiobjectiveToolkit.SortFronts( // Compute fronts from the inputs supplied in the following call.
                candidates,
                senses); // Pass the directions for the objective coordinates to SortFronts.

        List<MoCandidate> selected =
            new(size); // Construct the value used for selected before invoking its consumers.

        foreach (List<MoCandidate> front in fronts)
        { // Handle the current front from the input sequence.
            if (selected.Count + front.Count <= size)
            { // Apply the case selected by the size of the inputs or current state.
                selected.AddRange(front);
                continue; // Leave this entry out of the remaining work for the current pass.
            } // Finish processing the size-dependent case.

            int needed =
                size -
                selected.Count;

            selected.AddRange(
                DecompositionPick(
                    front,
                    candidates,
                    references,
                    theta,
                    senses, // Pass the directions for the objective coordinates to DecompositionPick.
                    needed));

            break;
        } // Finish the current front before advancing the sequence.

        return selected
            .Select(MultiobjectiveToolkit.Clone)
            .ToList(); // Materialize the sequence for stable indexed access or local changes.
    } // Return the selected item or outcome before the caller applies the next update.

    private static IEnumerable<MoCandidate> DecompositionPick(
        IReadOnlyList<MoCandidate> front,
        IReadOnlyList<MoCandidate> population, // Use the parent population supplied by the caller.
        double[][] references,
        double theta,
        IReadOnlyList<OptimizationSense> senses, // Carry one optimization direction per objective coordinate.
        int needed)
    { // Prepare the local state needed to produce the result of DecompositionPick.
        Dictionary<int, List<(MoCandidate Candidate, double Value)>> regions =
            new(); // Construct the value used for regions before invoking its consumers.

        foreach (MoCandidate candidate in front)
        { // Handle the current candidate from the input sequence.
            double[] normalized =
                MultiobjectiveAdvancedToolkit.NormalizeObjectives( // Compute normalized from the inputs supplied in the following call.
                    candidate, // Pass the candidate solution to NormalizeObjectives.
                    population, // Pass the parent population to NormalizeObjectives.
                    senses); // Pass the directions for the objective coordinates to NormalizeObjectives.

            var association =
                ReferenceDirectionUtilities.Associate( // Compute association from the inputs supplied in the following call.
                    normalized,
                    references);

            double value =
                MultiobjectiveAdvancedToolkit.Pbi( // Compute value from the inputs supplied in the following call.
                    normalized,
                    references[association.Reference],
                    theta);

            if (!regions.TryGetValue(
                    association.Reference,
                    out List<(MoCandidate Candidate, double Value)>? list))
            {
                list = new();
                regions[association.Reference] = list; // Store this step's value in the selected entry of regions.
            }

            list.Add((candidate, value));
        } // Finish the current candidate before advancing the sequence.

        List<MoCandidate> chosen = new();

        while (chosen.Count < needed &&
               regions.Count > 0)
        { // Perform one pass while the loop condition still permits progress.
            foreach (int region in regions.Keys.ToArray())
            { // Handle the current region from the input sequence.
                if (chosen.Count >= needed)
                    break; // End the current traversal once this branch establishes its outcome.

                List<(MoCandidate Candidate, double Value)> list =
                    regions[region];

                if (list.Count == 0)
                { // Apply the case selected by the size of the inputs or current state.
                    regions.Remove(region);
                    continue; // Leave this entry out of the remaining work for the current pass.
                } // Finish processing the size-dependent case.

                int best = // Compute the best solution retained so far once for the operations that follow.
                    Enumerable.Range(0, list.Count) // Compute the best solution retained so far using the operation and inputs below.
                        .OrderBy(index => list[index].Value)
                        .First();

                chosen.Add(
                    list[best].Candidate);

                list.RemoveAt(best);

                if (list.Count == 0)
                    regions.Remove(region);
            } // Finish the current region before advancing the sequence.
        } // Return to the condition before attempting another pass.

        return chosen; // Pass the resulting chosen back to the caller.
    } // End DecompositionPick after resolving its result or failure path.
} // End the scope of the members that make up MoeaddOptimizer.
