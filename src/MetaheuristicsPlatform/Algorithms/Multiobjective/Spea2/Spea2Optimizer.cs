using MetaheuristicsPlatform.Algorithms.Multiobjective.Advanced; // Bring the MetaheuristicsPlatform.Algorithms.Multiobjective.Advanced contracts into scope for this file.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Spea2; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multiobjective.Spea2 namespace.

/// <summary>Implements SPEA2 for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous native multiobjective Pareto optimization</remarks>
public sealed class Spea2Optimizer : // Keep the state and operations for Spea2Optimizer together.
    IMultiobjectiveOptimizer<Spea2Parameters> // Provide the IMultiobjectiveOptimizer<Spea2Parameters> contract through this implementation.
{ // Keep the implementation and owned state for Spea2Optimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.Spea2, // Set the id for later work on this path.
            Name = "Strength Pareto Evolutionary Algorithm 2", // Set the constructed object's name before using it.
            Acronym = "SPEA2", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Evolutionary, // Classify the algorithm by its use of evolutionary search mechanisms.
            Mechanisms = MetaheuristicMechanism.Adaptive, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = new[] { Spea2References.ZitzlerLaumannsThiele2001 } // Set the constructed object's references before using it.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
    /// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
    /// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
    /// <returns>The recorded optimization outcome.</returns>
    public MultiobjectiveOptimizationResult Optimize( // Runs this optimizer for the supplied problem and algorithm configuration.
        IContinuousMultiobjectiveOptimizationProblem problem, // Problem that supplies the objective and any domain-specific constraints.
        Spea2Parameters parameters, // Algorithm-specific configuration for this run.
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

        List<MoCandidate> archive = new(); // Keep the archive local to the operation that uses it below.

        double mutationProbability = // Resolve how often the mutation step should act on eligible candidates.
            parameters.MutationProbability < 0 // Resolve mutation probability using the condition that selects the appropriate value.
                ? 1.0 / problem.SearchSpace.Dimension // Use this value when the preceding condition holds.
                : parameters.MutationProbability; // Use this alternative when the preceding condition fails.

        for (int generation = 0; // Index this pass using the configured generation limit as its boundary.
             generation < parameters.MaximumGenerations; // Keep this pass within the range ending at parameters.MaximumGenerations.
             generation++) // Advance the current generation index after accounting for the current item.
        { // Process the current item selected by the generation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            List<MoCandidate> union = // Keep the union local to the operation that uses it below.
                new(population.Count + archive.Count); // Construct the value used for union before invoking its consumers.

            union.AddRange(population); // Append the supplied group of entries in one operation.
            union.AddRange(archive); // Append the supplied group of entries in one operation.

            AssignFitness( // Perform the assign fitness operation before continuing with this path.
                union, // Supply union as input 1 to AssignFitness.
                problem.ObjectiveSenses); // Compare each objective in the direction specified by the problem.

            archive = // Update the donor or solution archive for the current search step.
                EnvironmentalSelection( // Use the result of EnvironmentalSelection to refresh the archive.
                    union, // Supply union as input 1 to EnvironmentalSelection.
                    parameters.ArchiveSize, // Use the configured archive size for this operation.
                    problem.ObjectiveSenses); // Compare each objective in the direction specified by the problem.

            AssignFitness( // Perform the assign fitness operation before continuing with this path.
                archive, // Supply the donor or solution archive to the evaluation operation.
                problem.ObjectiveSenses); // Compare each objective in the direction specified by the problem.

            List<MoCandidate> offspring = // Keep the offspring local to the operation that uses it below.
                new(parameters.PopulationSize); // Construct the value used for offspring before invoking its consumers.

            while (offspring.Count < // Recheck the continuation condition before performing another pass.
                   parameters.PopulationSize) // Use the configured population size on the right side of the range comparison.
            { // Perform one pass while the loop condition still permits progress.
                MoCandidate first = // Keep the first local to the operation that uses it below.
                    archive[ // Provide the initial value for the first.
                        MultiobjectiveAdvancedToolkit.TournamentByFitness( // Use the value computed by TournamentByFitness as argument 1.
                            archive, // Supply the donor or solution archive to the evaluation operation.
                            random)]; // Supply the caller's random stream to the evaluation operation.

                MoCandidate second = // Keep the second local to the operation that uses it below.
                    archive[ // Provide the initial value for the second.
                        MultiobjectiveAdvancedToolkit.TournamentByFitness( // Use the value computed by TournamentByFitness as argument 1.
                            archive, // Supply the donor or solution archive to the evaluation operation.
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

            population = offspring; // Update the parent population for the current search step.
        } // Finish the current indexed update before advancing generation.

        return new MultiobjectiveOptimizationResult( // Package this path's result using MultiobjectiveOptimizationResult.
            MultiobjectiveToolkit.ResultFront( // Use the value computed by ResultFront as an input to MultiobjectiveOptimizationResult.
                archive, // Pass the donor or solution archive to ResultFront.
                problem.ObjectiveSenses), // Use problem's objective senses as an input to ResultFront.
            evaluations, // Pass the objective-evaluation count to MultiobjectiveOptimizationResult.
            parameters.MaximumGenerations, // Pass the configured generation limit to MultiobjectiveOptimizationResult.
            seed); // Pass the seed controlling the stochastic sequence to MultiobjectiveOptimizationResult.
    } // End the run after its result or stopping path has been resolved.

    private static void AssignFitness( // Perform assign fitness using the supplied inputs.
        IReadOnlyList<MoCandidate> candidates, // Receive the candidates through the IReadOnlyList<MoCandidate> contract.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Limit intermediate state for AssignFitness to the current operation.
        int n = candidates.Count; // Keep the n local to the operation that uses it below.
        int[] strength = new int[n]; // Keep the strength local to the operation that uses it below.

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
            for (int j = 0; j < n; j++) // Process the indexed range using j to select the current entry.
                if (i != j && // Require all the stated predicates before taking this branch.
                    ParetoDominance.Compare( // Use this value on the left side of the range comparison.
                        candidates[i].Objectives, // Read the objectives value for Compare.
                        candidates[j].Objectives, // Read the objectives value for Compare.
                        senses) < 0) // Interpret each objective coordinate in its own optimization direction.
                    strength[i]++; // Advance the count or index after processing the current entry.

        // Array-backed senses have no user-defined indexer. Keep the original
        // distance path for custom collections.
        double[][]? normalized = null; // Keep the normalized local to the operation that uses it below.
        if (n > 1 && senses is OptimizationSense[]) // Require all the stated predicates before taking this branch.
        { // Keep the work that depends on this condition within the guarded path.
            normalized = new double[n][]; // Set the normalized for later work on this path.
            for (int i = 0; i < n; i++) // Process all n indexed items in order.
                normalized[i] = MultiobjectiveAdvancedToolkit.NormalizeObjectives( // Store this step's value in the selected entry of normalized.
                    candidates[i], candidates, senses); // Pass the selected entry from candidates to NormalizeObjectives.
        } // Rejoin the enclosing operation after handling this condition.


        int k = // Keep the k local to the operation that uses it below.
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                1, // Use this as the first value in the max comparison.
                (int)Math.Sqrt(n)); // Compare against this second value before choosing the max.

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            double raw = 0.0; // Keep the raw local to the operation that uses it below.

            for (int j = 0; j < n; j++) // Process the indexed range using j to select the current entry.
                if (i != j && // Require all the stated predicates before taking this branch.
                    ParetoDominance.Compare( // Use this value on the left side of the range comparison.
                        candidates[j].Objectives, // Read the objectives value for Compare.
                        candidates[i].Objectives, // Read the objectives value for Compare.
                        senses) < 0) // Interpret each objective coordinate in its own optimization direction.
                    raw += strength[j]; // Accumulate this contribution in the raw.

            List<double> distances = new(); // Keep the distances local to the operation that uses it below.

            for (int j = 0; j < n; j++) // Process the indexed range using j to select the current entry.
            { // Process the current item selected by the j index.
                if (i == j) // Apply the case that requires these values to match.
                    continue; // Leave this entry out of the remaining work for the current pass.

                distances.Add( // Retain the supplied entry in the destination collection.
                    normalized is null // Select the argument value according to the condition of this call path.
                        ? MultiobjectiveAdvancedToolkit.ObjectiveDistance( // Use this value when the preceding condition holds.
                            candidates[i], candidates[j], candidates, senses) // Pass the selected entry from candidates to ObjectiveDistance.
                        : MultiobjectiveAdvancedToolkit.DecisionDistance( // Use this alternative when the preceding condition fails.
                            normalized[i], normalized[j])); // Pass the selected entry from normalized to DecisionDistance.
            } // Finish the current indexed update before advancing j.

            distances.Sort(); // Order the supplied entries before the next selection or lookup.

            double sigma = // Keep the sigma local to the operation that uses it below.
                distances.Count == 0 // Resolve sigma using the condition that selects the appropriate value.
                    ? double.PositiveInfinity // Use this value when the preceding condition holds.
                    : distances[ // Use this alternative when the preceding condition fails.
                        Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                            k - 1, // Use this as the first value in the min comparison.
                            distances.Count - 1)]; // Compare against this second value before choosing the min.

            double density = // Keep the density local to the operation that uses it below.
                1.0 / // Use this value as the numerator.
                (sigma + 2.0); // Use this denominator to scale the numerator.

            candidates[i].Fitness = // Update the fitness on the existing instance.
                raw + density; // Compute the next fitness from the following expression.
        } // Finish the current indexed update before advancing i.
    } // Return control to the caller after AssignFitness completes.

    private static List<MoCandidate> EnvironmentalSelection( // Expose the result of environmental selection through the List<MoCandidate> contract.
        IReadOnlyList<MoCandidate> union, // Receive the union through the IReadOnlyList<MoCandidate> contract.
        int archiveSize, // Use the caller's archive size to scope this operation.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Prepare the local state needed to produce the result of EnvironmentalSelection.
        List<MoCandidate> selected = // Keep the selected local to the operation that uses it below.
            union // Use the result of ToList as the selected for subsequent work.
                .Where(candidate => candidate.Fitness < 1.0) // Keep only entries that satisfy the specified predicate.
                .Select(MultiobjectiveToolkit.Clone) // Project each input entry to the form consumed by the next stage.
                .ToList(); // Materialize the sequence for stable indexed access or local changes.

        if (selected.Count > archiveSize) // Enter this case when the value reaches the upper side of the comparison boundary.
            return MultiobjectiveAdvancedToolkit.TruncateByNearestNeighbor( // Return the result of the operation configured by the following arguments.
                selected, // Supply selected as input 1 to TruncateByNearestNeighbor.
                archiveSize, // Use the current archive size for TruncateByNearestNeighbor.
                senses); // Pass the directions for the objective coordinates to TruncateByNearestNeighbor.

        if (selected.Count < archiveSize) // Enter this case when the value reaches the lower side of the comparison boundary.
        { // Apply the case selected by the size of the inputs or current state.
            IEnumerable<MoCandidate> remaining = // Keep the remaining local to the operation that uses it below.
                union // Use the result of OrderBy as the remaining for subsequent work.
                    .Where(candidate => candidate.Fitness >= 1.0) // Keep only entries that satisfy the specified predicate.
                    .OrderBy(candidate => candidate.Fitness); // Apply the stated ordering key to the sequence.

            foreach (MoCandidate candidate in remaining) // Process each candidate from the supplied sequence.
            { // Handle the current candidate from the input sequence.
                if (selected.Count >= archiveSize) // Enter this case when the value reaches the upper side of the comparison boundary.
                    break; // End the current traversal once this branch establishes its outcome.

                selected.Add( // Retain the supplied entry in the destination collection.
                    MultiobjectiveToolkit.Clone( // Capture a copy for use independently of subsequent updates.
                        candidate)); // Pass the candidate solution to Clone.
            } // Finish the current candidate before advancing the sequence.
        } // Finish processing the size-dependent case.

        return selected; // Pass the resulting selected back to the caller.
    } // End EnvironmentalSelection after resolving its result or failure path.
} // End the scope of the members that make up Spea2Optimizer.
