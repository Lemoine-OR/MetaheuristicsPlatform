using MetaheuristicsPlatform.Algorithms.Multiobjective.Advanced; // Bring the MetaheuristicsPlatform.Algorithms.Multiobjective.Advanced contracts into scope for this file.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Grea; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multiobjective.Grea namespace.

/// <summary>Implements Grid-Based Evolutionary Algorithm for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous native multiobjective Pareto optimization</remarks>
public sealed class GreaOptimizer : // Keep the state and operations for GreaOptimizer together.
    IMultiobjectiveOptimizer<GreaParameters> // Provide the IMultiobjectiveOptimizer<GreaParameters> contract through this implementation.
{ // Keep the implementation and owned state for GreaOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.Grea, // Set the id for later work on this path.
            Name = "Grid-Based Evolutionary Algorithm", // Set the constructed object's name before using it.
            Acronym = "GrEA", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Evolutionary, // Classify the algorithm by its use of evolutionary search mechanisms.
            Mechanisms = MetaheuristicMechanism.Adaptive, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = new[] { GreaReferences.YangLiLiuZheng2013 } // Set the constructed object's references before using it.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
    /// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
    /// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
    /// <returns>The recorded optimization outcome.</returns>
    public MultiobjectiveOptimizationResult Optimize( // Runs this optimizer for the supplied problem and algorithm configuration.
        IContinuousMultiobjectiveOptimizationProblem problem, // Problem that supplies the objective and any domain-specific constraints.
        GreaParameters parameters, // Algorithm-specific configuration for this run.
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

        double mutationProbability = // Resolve how often the mutation step should act on eligible candidates.
            parameters.MutationProbability < 0 // Resolve mutation probability using the condition that selects the appropriate value.
                ? 1.0 / problem.SearchSpace.Dimension // Use this value when the preceding condition holds.
                : parameters.MutationProbability; // Use this alternative when the preceding condition fails.

        for (int generation = 0; // Index this pass using the configured generation limit as its boundary.
             generation < parameters.MaximumGenerations; // Keep this pass within the range ending at parameters.MaximumGenerations.
             generation++) // Advance the current generation index after accounting for the current item.
        { // Process the current item selected by the generation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            AssignGridFitness( // Perform the assign grid fitness operation before continuing with this path.
                population, // Supply the parent population to the evaluation operation.
                parameters.GridDivisions, // Use the configured grid divisions for this operation.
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

            population = // Update the parent population for the current search step.
                EnvironmentalSelection( // Use the result of EnvironmentalSelection to refresh the population.
                    union, // Supply union as input 1 to EnvironmentalSelection.
                    parameters.PopulationSize, // Use the configured population size when determining the next selection.
                    parameters.GridDivisions, // Use the configured grid divisions for this operation.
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

    private static void AssignGridFitness( // Perform assign grid fitness using the supplied inputs.
        IReadOnlyList<MoCandidate> population, // Use the parent population supplied by the caller.
        int divisions, // Receive the divisions through the int contract.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Limit intermediate state for AssignGridFitness to the current operation.
        Dictionary<string, int> density = new(); // Keep the density local to the operation that uses it below.
        string[] cells = new string[population.Count]; // Keep the cells local to the operation that uses it below.
        int[] gridRanks = new int[population.Count]; // Keep the grid ranks local to the operation that uses it below.

        for (int i = 0; i < population.Count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            double[] normalized = // Keep the normalized local to the operation that uses it below.
                MultiobjectiveAdvancedToolkit.NormalizeObjectives( // Compute normalized from the inputs supplied in the following call.
                    population[i], // Pass the selected entry from population to NormalizeObjectives.
                    population, // Pass the parent population to NormalizeObjectives.
                    senses); // Pass the directions for the objective coordinates to NormalizeObjectives.

            int[] coordinates = new int[normalized.Length]; // Allocate storage for the coordinate values before filling its entries.
            int rank = 0; // Keep the rank local to the operation that uses it below.

            for (int objective = 0; // Process the indexed range using objective to select the current entry.
                 objective < normalized.Length; // Keep this pass within the range ending at normalized.Length.
                 objective++) // Advance the objective value after accounting for the current item.
            { // Process the current item selected by the objective index.
                coordinates[objective] = // Write the indexed entry from the coordinate values into its indexed slot.
                    Math.Clamp( // Project the value into the lower and upper limits supplied below.
                        (int)Math.Floor( // Project this proposed value into the permitted interval.
                            normalized[objective] * // Use this value as a factor in the product.
                            divisions), // Use the divisions as a factor in the product.
                        0, // Supply the smallest value admitted by the projection.
                        divisions - 1); // Supply the largest value admitted by the projection.

                rank += coordinates[objective]; // Accumulate this contribution in the rank.
            } // Finish the current indexed update before advancing objective.

            string cell = // Keep the cell local to the operation that uses it below.
                string.Join( // Compute cell from the inputs supplied in the following call.
                    ":", // Supply the literal text used by Join on this path.
                    coordinates); // Pass the coordinate values to Join.

            cells[i] = cell; // Store this step's value in the selected entry of cells.
            gridRanks[i] = rank; // Store this step's value in the selected entry of gridRanks.

            density[cell] = // Store this step's value in the selected entry of density.
                density.TryGetValue( // Look up the requested key and use the success flag before reading its value.
                    cell, // Supply cell as input 1 to TryGetValue.
                    out int count) // Receive the count produced by TryGetValue in this scope.
                    ? count + 1 // Use this value when the preceding condition holds.
                    : 1; // Use this alternative when the preceding condition fails.
        } // Finish the current indexed update before advancing i.

        for (int i = 0; i < population.Count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            double convergence = // Keep the convergence local to the operation that uses it below.
                MultiobjectiveAdvancedToolkit.NormalizeObjectives( // Compute convergence from the inputs supplied in the following call.
                    population[i], // Pass the selected entry from population to NormalizeObjectives.
                    population, // Pass the parent population to NormalizeObjectives.
                    senses) // Pass the directions for the objective coordinates to NormalizeObjectives.
                .Sum(); // Read or invoke the sum member on the value produced above.

            population[i].Fitness = // Update the fitness on the existing instance.
                gridRanks[i] + // Include this value in the accumulated sum.
                density[cells[i]] / // Use this value as the numerator.
                    (double)Math.Max( // Use this denominator to scale the numerator.
                        population.Count, // Use this as the first value in the max comparison.
                        1) + // Compare against this second value before choosing the max.
                1e-6 * convergence; // Add this contribution to the preceding terms.
        } // Finish the current indexed update before advancing i.
    } // Return control to the caller after AssignGridFitness completes.

    private static List<MoCandidate> EnvironmentalSelection( // Expose the result of environmental selection through the List<MoCandidate> contract.
        IReadOnlyList<MoCandidate> union, // Receive the union through the IReadOnlyList<MoCandidate> contract.
        int size, // Receive the size through the int contract.
        int divisions, // Receive the divisions through the int contract.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Prepare the local state needed to produce the result of EnvironmentalSelection.
        List<MoCandidate> working = // Keep the working local to the operation that uses it below.
            union // Use the result of ToList as the working for subsequent work.
                .Select(MultiobjectiveToolkit.Clone) // Project each input entry to the form consumed by the next stage.
                .ToList(); // Materialize the sequence for stable indexed access or local changes.

        MultiobjectiveToolkit.SortFronts( // Perform the sort fronts operation before continuing with this path.
            working, // Supply working as input 1 to SortFronts.
            senses); // Pass the directions for the objective coordinates to SortFronts.

        AssignGridFitness( // Perform the assign grid fitness operation before continuing with this path.
            working, // Supply working as input 1 to AssignGridFitness.
            divisions, // Supply divisions as input 2 to AssignGridFitness.
            senses); // Supply the directions for the objective coordinates to the evaluation operation.

        return working // Return the result produced by ToList directly to the caller.
            .OrderBy(candidate => candidate.Rank) // Apply the stated ordering key to the sequence.
            .ThenBy(candidate => candidate.Fitness) // Apply the stated ordering key to the sequence.
            .Take(size) // Restrict the sequence to the requested number of leading entries.
            .ToList(); // Materialize the sequence for stable indexed access or local changes.
    } // End EnvironmentalSelection after resolving its result or failure path.
} // End the scope of the members that make up GreaOptimizer.
