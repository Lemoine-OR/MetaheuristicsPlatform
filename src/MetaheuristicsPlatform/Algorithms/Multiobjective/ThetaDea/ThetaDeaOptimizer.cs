using MetaheuristicsPlatform.Algorithms.Multiobjective.Advanced; // Bring the MetaheuristicsPlatform.Algorithms.Multiobjective.Advanced contracts into scope for this file.
using MetaheuristicsPlatform.Algorithms.Multiobjective.NsgaIII; // Bring the MetaheuristicsPlatform.Algorithms.Multiobjective.NsgaIII contracts into scope for this file.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Multiobjective.ThetaDea; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multiobjective.ThetaDea namespace.

/// <summary>Implements Theta-Dominance Evolutionary Algorithm for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous native multiobjective Pareto optimization</remarks>
public sealed class ThetaDeaOptimizer : // Keep the state and operations for ThetaDeaOptimizer together.
    IMultiobjectiveOptimizer<ThetaDeaParameters> // Provide the IMultiobjectiveOptimizer<ThetaDeaParameters> contract through this implementation.
{ // Keep the implementation and owned state for ThetaDeaOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.ThetaDea, // Set the id for later work on this path.
            Name = "Theta-Dominance Evolutionary Algorithm", // Set the constructed object's name before using it.
            Acronym = "theta-DEA", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Evolutionary, // Classify the algorithm by its use of evolutionary search mechanisms.
            Mechanisms = MetaheuristicMechanism.Adaptive, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = new[] { ThetaDeaReferences.YuanXuWangYao2016 } // Set the constructed object's references before using it.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
    /// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
    /// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
    /// <returns>The recorded optimization outcome.</returns>
    public MultiobjectiveOptimizationResult Optimize( // Runs this optimizer for the supplied problem and algorithm configuration.
        IContinuousMultiobjectiveOptimizationProblem problem, // Problem that supplies the objective and any domain-specific constraints.
        ThetaDeaParameters parameters, // Algorithm-specific configuration for this run.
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

            AssignThetaFitness( // Perform the assign theta fitness operation before continuing with this path.
                population, // Supply the parent population to the evaluation operation.
                references, // Supply references as input 2 to AssignThetaFitness.
                parameters.Theta, // Use the configured theta for this operation.
                problem.ObjectiveSenses); // Compare each objective in the direction specified by the problem.

            List<MoCandidate> offspring = // Keep the offspring local to the operation that uses it below.
                new(parameters.PopulationSize); // Construct the value used for offspring before invoking its consumers.

            while (offspring.Count < // Recheck the continuation condition before performing another pass.
                   parameters.PopulationSize) // Use the configured population size on the right side of the range comparison.
            { // Perform one pass while the loop condition still permits progress.
                MoCandidate first = // Keep the first local to the operation that uses it below.
                    population[ // Provide the initial value for the first.
                        MultiobjectiveAdvancedToolkit.TournamentByFitness( // Use the value computed by TournamentByFitness as argument 1.
                            population, // Supply the parent population to the evaluation operation.
                            random)]; // Supply the caller's random stream to the evaluation operation.

                MoCandidate second = // Keep the second local to the operation that uses it below.
                    population[ // Provide the initial value for the second.
                        MultiobjectiveAdvancedToolkit.TournamentByFitness( // Use the value computed by TournamentByFitness as argument 1.
                            population, // Supply the parent population to the evaluation operation.
                            random)]; // Supply the caller's random stream to the evaluation operation.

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

            AssignThetaFitness( // Perform the assign theta fitness operation before continuing with this path.
                union, // Supply union as input 1 to AssignThetaFitness.
                references, // Supply references as input 2 to AssignThetaFitness.
                parameters.Theta, // Use the configured theta for this operation.
                problem.ObjectiveSenses); // Compare each objective in the direction specified by the problem.

            population = // Update the parent population for the current search step.
                union // Use the result of ToList to refresh the population.
                    .OrderBy(candidate => candidate.Fitness) // Apply the stated ordering key to the sequence.
                    .Take(parameters.PopulationSize) // Restrict the sequence to the requested number of leading entries.
                    .Select(MultiobjectiveToolkit.Clone) // Project each input entry to the form consumed by the next stage.
                    .ToList(); // Materialize the sequence for stable indexed access or local changes.
        } // Finish the current indexed update before advancing generation.

        return new MultiobjectiveOptimizationResult( // Package this path's result using MultiobjectiveOptimizationResult.
            MultiobjectiveToolkit.ResultFront( // Use the value computed by ResultFront as an input to MultiobjectiveOptimizationResult.
                population, // Pass the parent population to ResultFront.
                problem.ObjectiveSenses), // Use problem's objective senses as an input to ResultFront.
            evaluations, // Pass the objective-evaluation count to MultiobjectiveOptimizationResult.
            parameters.MaximumGenerations, // Pass the configured generation limit to MultiobjectiveOptimizationResult.
            seed); // Pass the seed controlling the stochastic sequence to MultiobjectiveOptimizationResult.
    } // End the run after its result or stopping path has been resolved.

    private static void AssignThetaFitness( // Perform assign theta fitness using the supplied inputs.
        IReadOnlyList<MoCandidate> candidates, // Receive the candidates through the IReadOnlyList<MoCandidate> contract.
        double[][] references, // Receive the references through the double[][] contract.
        double theta, // Receive the theta through the double contract.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Limit intermediate state for AssignThetaFitness to the current operation.
        double[][] normalized = // Keep the normalized local to the operation that uses it below.
            candidates // Use the result of ToArray as the normalized for subsequent work.
                .Select( // Project each input entry to the form consumed by the next stage.
                    candidate => // Use the candidate solution supplied by the caller.
                        MultiobjectiveAdvancedToolkit.NormalizeObjectives( // Supply the final input to NormalizeObjectives before using its outcome.
                            candidate, // Pass the candidate solution to NormalizeObjectives.
                            candidates, // Supply candidates as input 2 to NormalizeObjectives.
                            senses)) // Pass the directions for the objective coordinates to NormalizeObjectives.
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        Dictionary<int, List<int>> clusters = new(); // Keep the clusters local to the operation that uses it below.
        double[] pbi = new double[candidates.Count]; // Keep the pbi local to the operation that uses it below.

        for (int i = 0; i < candidates.Count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            var association = // Keep the association local to the operation that uses it below.
                ReferenceDirectionUtilities.Associate( // Compute association from the inputs supplied in the following call.
                    normalized[i], // Pass the selected entry from normalized to Associate.
                    references); // Supply references as input 2 to Associate.

            pbi[i] = // Store this step's value in the selected entry of pbi.
                MultiobjectiveAdvancedToolkit.Pbi( // Use the result of Pbi to refresh the selected buffer entry.
                    normalized[i], // Pass the selected entry from normalized to Pbi.
                    references[association.Reference], // Pass the selected entry from references to Pbi.
                    theta); // Supply theta as input 3 to Pbi.

            if (!clusters.TryGetValue( // Handle the case rejected by the predicate.
                    association.Reference, // Use association's reference as an input to TryGetValue.
                    out List<int>? indices)) // Receive the indices produced by TryGetValue in this scope.
            { // Keep the work that depends on this condition within the guarded path.
                indices = new(); // Update the selected indices for the current search step.
                clusters[association.Reference] = indices; // Store this step's value in the selected entry of clusters.
            } // Rejoin the enclosing operation after handling this condition.

            indices.Add(i); // Retain the supplied entry in the destination collection.
        } // Finish the current indexed update before advancing i.

        foreach (List<int> cluster in clusters.Values) // Process each cluster from the supplied sequence.
        { // Handle the current cluster from the input sequence.
            int rank = 0; // Keep the rank local to the operation that uses it below.

            foreach (int index in // Process each index from the supplied sequence.
                cluster.OrderBy( // Supply the final input to OrderBy before using its outcome.
                    value => pbi[value])) // Provide the callback that supplies this argument's behavior when invoked.
            { // Handle the current index from the input sequence.
                candidates[index].Fitness = // Update the fitness on the existing instance.
                    rank + // Include the rank in the accumulated sum.
                    pbi[index] / // Use this value as the numerator.
                    (1.0 + pbi[index]); // Use this denominator to scale the numerator.

                rank++; // Advance the rank after processing the current value.
            } // Finish the current index before advancing the sequence.
        } // Finish the current cluster before advancing the sequence.
    } // Return control to the caller after AssignThetaFitness completes.
} // End the scope of the members that make up ThetaDeaOptimizer.
