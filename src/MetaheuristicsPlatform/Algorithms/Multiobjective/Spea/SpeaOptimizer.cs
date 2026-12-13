using MetaheuristicsPlatform.Algorithms.Multiobjective.Advanced; // Bring the MetaheuristicsPlatform.Algorithms.Multiobjective.Advanced contracts into scope for this file.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Spea; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multiobjective.Spea namespace.

/// <summary>Implements Strength Pareto Evolutionary Algorithm for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous native multiobjective Pareto optimization</remarks>
public sealed class SpeaOptimizer : // Keep the state and operations for SpeaOptimizer together.
    IMultiobjectiveOptimizer<SpeaParameters> // Provide the IMultiobjectiveOptimizer<SpeaParameters> contract through this implementation.
{ // Keep the implementation and owned state for SpeaOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.Spea, // Set the id for later work on this path.
            Name = "Strength Pareto Evolutionary Algorithm", // Set the constructed object's name before using it.
            Acronym = "SPEA", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Evolutionary, // Classify the algorithm by its use of evolutionary search mechanisms.
            Mechanisms = MetaheuristicMechanism.Adaptive, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
                new[] // Build the sequence from the typed elements supplied below.
                { // List the values in the order expected by the receiving operation.
                    SpeaReferences.ZitzlerThiele1999 // Set entry 0 in the ordered data supplied by this initializer.
                } // Keep the array entries together as one ordered input.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
    /// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
    /// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
    /// <returns>The recorded optimization outcome.</returns>
    public MultiobjectiveOptimizationResult Optimize( // Runs this optimizer for the supplied problem and algorithm configuration.
        IContinuousMultiobjectiveOptimizationProblem problem, // Problem that supplies the objective and any domain-specific constraints.
        SpeaParameters parameters, // Algorithm-specific configuration for this run.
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
            parameters.MutationProbability < 0.0 // Resolve mutation probability using the condition that selects the appropriate value.
                ? 1.0 / problem.SearchSpace.Dimension // Use this value when the preceding condition holds.
                : parameters.MutationProbability; // Use this alternative when the preceding condition fails.

        for (int generation = 0; // Index this pass using the configured generation limit as its boundary.
             generation < parameters.MaximumGenerations; // Keep this pass within the range ending at parameters.MaximumGenerations.
             generation++) // Advance the current generation index after accounting for the current item.
        { // Process the current item selected by the generation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            List<MoCandidate> union = // Keep the union local to the operation that uses it below.
                new( // Construct the value used for union before invoking its consumers.
                    population.Count + // Include this value in the accumulated sum.
                    archive.Count); // Include this value in the accumulated sum.

            union.AddRange(population); // Append the supplied group of entries in one operation.
            union.AddRange(archive); // Append the supplied group of entries in one operation.

            archive = // Update the donor or solution archive for the current search step.
                EnvironmentalSelection( // Use the result of EnvironmentalSelection to refresh the archive.
                    union, // Supply union as input 1 to EnvironmentalSelection.
                    parameters.ArchiveSize, // Use the configured archive size for this operation.
                    problem.ObjectiveSenses); // Compare each objective in the direction specified by the problem.

            AssignStrengthFitness( // Perform the assign strength fitness operation before continuing with this path.
                union, // Supply union as input 1 to AssignStrengthFitness.
                archive, // Supply the donor or solution archive to the evaluation operation.
                problem.ObjectiveSenses); // Compare each objective in the direction specified by the problem.

            IReadOnlyList<MoCandidate> mating = // Keep the mating local to the operation that uses it below.
                archive.Count >= 2 // Resolve mating using the condition that selects the appropriate value.
                    ? archive // Use this value when the preceding condition holds.
                    : population; // Use this alternative when the preceding condition fails.

            List<MoCandidate> offspring = // Keep the offspring local to the operation that uses it below.
                new(parameters.PopulationSize); // Construct the value used for offspring before invoking its consumers.

            while (offspring.Count < // Recheck the continuation condition before performing another pass.
                   parameters.PopulationSize) // Use the configured population size on the right side of the range comparison.
            { // Perform one pass while the loop condition still permits progress.
                MoCandidate first = // Keep the first local to the operation that uses it below.
                    mating[ // Provide the initial value for the first.
                        MultiobjectiveAdvancedToolkit.TournamentByFitness( // Use the value computed by TournamentByFitness as argument 1.
                            mating, // Supply mating as input 1 to TournamentByFitness.
                            random)]; // Supply the caller's random stream to the evaluation operation.

                MoCandidate second = // Keep the second local to the operation that uses it below.
                    mating[ // Provide the initial value for the second.
                        MultiobjectiveAdvancedToolkit.TournamentByFitness( // Use the value computed by TournamentByFitness as argument 1.
                            mating, // Supply mating as input 1 to TournamentByFitness.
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

        List<MoCandidate> finalUnion = // Keep the final union local to the operation that uses it below.
            new( // Construct the value used for final union before invoking its consumers.
                population.Count + // Include this value in the accumulated sum.
                archive.Count); // Include this value in the accumulated sum.

        finalUnion.AddRange(population); // Append the supplied group of entries in one operation.
        finalUnion.AddRange(archive); // Append the supplied group of entries in one operation.

        return new MultiobjectiveOptimizationResult( // Package this path's result using MultiobjectiveOptimizationResult.
            MultiobjectiveToolkit.ResultFront( // Use the value computed by ResultFront as an input to MultiobjectiveOptimizationResult.
                finalUnion, // Supply finalUnion as input 1 to ResultFront.
                problem.ObjectiveSenses), // Use problem's objective senses as an input to ResultFront.
            evaluations, // Pass the objective-evaluation count to MultiobjectiveOptimizationResult.
            parameters.MaximumGenerations, // Pass the configured generation limit to MultiobjectiveOptimizationResult.
            seed); // Pass the seed controlling the stochastic sequence to MultiobjectiveOptimizationResult.
    } // End the run after its result or stopping path has been resolved.

    private static void AssignStrengthFitness( // Perform assign strength fitness using the supplied inputs.
        IReadOnlyList<MoCandidate> union, // Receive the union through the IReadOnlyList<MoCandidate> contract.
        IReadOnlyList<MoCandidate> archive, // Use the donor or solution archive supplied by the caller.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Limit intermediate state for AssignStrengthFitness to the current operation.
        Dictionary<MoCandidate, double> strength = new(); // Keep the strength local to the operation that uses it below.

        foreach (MoCandidate elite in archive) // Process each elite from the supplied sequence.
        { // Handle the current elite from the input sequence.
            int dominated = 0; // Keep the dominated local to the operation that uses it below.

            foreach (MoCandidate candidate in union) // Process each candidate from the supplied sequence.
                if (!ReferenceEquals(elite, candidate) && // Require all the stated predicates before taking this branch.
                    ParetoDominance.Compare( // Use this value on the left side of the range comparison.
                        elite.Objectives, // Use elite's objectives as an input to Compare.
                        candidate.Objectives, // Use candidate's objectives as an input to Compare.
                        senses) < 0) // Interpret each objective coordinate in its own optimization direction.
                    dominated++; // Advance the dominated after processing the current value.

            strength[elite] = // Store this step's value in the selected entry of strength.
                dominated / // Use the dominated as the numerator.
                (double)Math.Max( // Use this denominator to scale the numerator.
                    union.Count, // Use this as the first value in the max comparison.
                    1); // Compare against this second value before choosing the max.
        } // Finish the current elite before advancing the sequence.

        foreach (MoCandidate candidate in union) // Process each candidate from the supplied sequence.
        { // Handle the current candidate from the input sequence.
            double fitness = 1.0; // Keep the fitness local to the operation that uses it below.

            foreach (MoCandidate elite in archive) // Process each elite from the supplied sequence.
                if (ParetoDominance.Compare( // Enter this case when the value reaches the lower side of the comparison boundary.
                        elite.Objectives, // Use elite's objectives as an input to Compare.
                        candidate.Objectives, // Use candidate's objectives as an input to Compare.
                        senses) < 0) // Interpret each objective coordinate in its own optimization direction.
                    fitness += strength[elite]; // Accumulate this contribution in the fitness data.

            candidate.Fitness = fitness; // Update the fitness on the existing instance.
        } // Finish the current candidate before advancing the sequence.

        foreach (MoCandidate elite in archive) // Process each elite from the supplied sequence.
            elite.Fitness = // Update the fitness on the existing instance.
                strength.TryGetValue( // Look up the requested key and use the success flag before reading its value.
                    elite, // Supply elite as input 1 to TryGetValue.
                    out double value) // Receive the value produced by TryGetValue in this scope.
                    ? value // Use this value when the preceding condition holds.
                    : 0.0; // Use this alternative when the preceding condition fails.
    } // Return control to the caller after AssignStrengthFitness completes.

    private static List<MoCandidate> EnvironmentalSelection( // Expose the result of environmental selection through the List<MoCandidate> contract.
        IReadOnlyList<MoCandidate> union, // Receive the union through the IReadOnlyList<MoCandidate> contract.
        int archiveSize, // Use the caller's archive size to scope this operation.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Prepare the local state needed to produce the result of EnvironmentalSelection.
        List<MoCandidate> nondominated = // Keep the nondominated local to the operation that uses it below.
            MultiobjectiveAdvancedToolkit.Nondominated( // Compute nondominated from the inputs supplied in the following call.
                union, // Supply union as input 1 to Nondominated.
                senses); // Pass the directions for the objective coordinates to Nondominated.

        if (nondominated.Count <= archiveSize) // Enter this case when the value reaches the lower side of the comparison boundary.
            return nondominated // Return the result produced by ToList directly to the caller.
                .Select(MultiobjectiveToolkit.Clone) // Project each input entry to the form consumed by the next stage.
                .ToList(); // Materialize the sequence for stable indexed access or local changes.

        return MultiobjectiveAdvancedToolkit.TruncateByClustering( // Return the result of the operation configured by the following arguments.
            nondominated, // Supply nondominated as input 1 to TruncateByClustering.
            archiveSize, // Use the current archive size for TruncateByClustering.
            senses); // Pass the directions for the objective coordinates to TruncateByClustering.
    } // End EnvironmentalSelection after resolving its result or failure path.
} // End the scope of the members that make up SpeaOptimizer.
