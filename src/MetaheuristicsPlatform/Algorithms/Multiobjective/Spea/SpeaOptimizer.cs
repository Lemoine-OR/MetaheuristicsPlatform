using MetaheuristicsPlatform.Algorithms.Multiobjective.Advanced;
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Spea;

/// <summary>Implements Strength Pareto Evolutionary Algorithm for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous native multiobjective Pareto optimization</remarks>
public sealed class SpeaOptimizer :
    IMultiobjectiveOptimizer<SpeaParameters>
{ // Keep the implementation and owned state for SpeaOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.Spea,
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
                    SpeaReferences.ZitzlerThiele1999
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
                out ulong seed);

        int evaluations = 0; // Start local evaluation accounting before this operation makes any objective calls.

        List<MoCandidate> population = // Compute the parent population once for the operations that follow.
            MultiobjectiveToolkit.Initialize( // Compute the parent population using the operation and inputs below.
                problem, // Provide the objective and representation used to prepare the algorithm state.
                parameters.PopulationSize, // Use the configured population size when building the requested state or component.
                random, // Use the caller's random stream when building the requested state or component.
                ref evaluations); // Use the objective-evaluation count when building the requested state or component.

        List<MoCandidate> archive = new();

        double mutationProbability =
            parameters.MutationProbability < 0.0 // Resolve mutation probability using the condition that selects the appropriate value.
                ? 1.0 / problem.SearchSpace.Dimension
                : parameters.MutationProbability;

        for (int generation = 0; // Index this pass using the configured generation limit as its boundary.
             generation < parameters.MaximumGenerations; // Keep this pass within the range ending at parameters.MaximumGenerations.
             generation++) // Advance the current generation index after accounting for the current item.
        { // Process the current item selected by the generation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            List<MoCandidate> union =
                new( // Construct the value used for union before invoking its consumers.
                    population.Count +
                    archive.Count);

            union.AddRange(population);
            union.AddRange(archive);

            archive = // Update the donor or solution archive for the current search step.
                EnvironmentalSelection(
                    union,
                    parameters.ArchiveSize, // Use the configured archive size for this operation.
                    problem.ObjectiveSenses); // Compare each objective in the direction specified by the problem.

            AssignStrengthFitness(
                union,
                archive, // Supply the donor or solution archive to the evaluation operation.
                problem.ObjectiveSenses); // Compare each objective in the direction specified by the problem.

            IReadOnlyList<MoCandidate> mating =
                archive.Count >= 2 // Resolve mating using the condition that selects the appropriate value.
                    ? archive
                    : population;

            List<MoCandidate> offspring =
                new(parameters.PopulationSize); // Construct the value used for offspring before invoking its consumers.

            while (offspring.Count <
                   parameters.PopulationSize)
            { // Perform one pass while the loop condition still permits progress.
                MoCandidate first =
                    mating[
                        MultiobjectiveAdvancedToolkit.TournamentByFitness(
                            mating,
                            random)]; // Supply the caller's random stream to the evaluation operation.

                MoCandidate second =
                    mating[
                        MultiobjectiveAdvancedToolkit.TournamentByFitness(
                            mating,
                            random)]; // Supply the caller's random stream to the evaluation operation.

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

            population = offspring; // Update the parent population for the current search step.
        } // Finish the current indexed update before advancing generation.

        List<MoCandidate> finalUnion =
            new( // Construct the value used for final union before invoking its consumers.
                population.Count +
                archive.Count);

        finalUnion.AddRange(population);
        finalUnion.AddRange(archive);

        return new MultiobjectiveOptimizationResult( // Package this path's result using MultiobjectiveOptimizationResult.
            MultiobjectiveToolkit.ResultFront(
                finalUnion,
                problem.ObjectiveSenses),
            evaluations, // Pass the objective-evaluation count to MultiobjectiveOptimizationResult.
            parameters.MaximumGenerations, // Pass the configured generation limit to MultiobjectiveOptimizationResult.
            seed); // Pass the seed controlling the stochastic sequence to MultiobjectiveOptimizationResult.
    } // End the run after its result or stopping path has been resolved.

    private static void AssignStrengthFitness(
        IReadOnlyList<MoCandidate> union,
        IReadOnlyList<MoCandidate> archive, // Use the donor or solution archive supplied by the caller.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Limit intermediate state for AssignStrengthFitness to the current operation.
        Dictionary<MoCandidate, double> strength = new();

        foreach (MoCandidate elite in archive)
        { // Handle the current elite from the input sequence.
            int dominated = 0;

            foreach (MoCandidate candidate in union)
                if (!ReferenceEquals(elite, candidate) &&
                    ParetoDominance.Compare(
                        elite.Objectives,
                        candidate.Objectives,
                        senses) < 0) // Interpret each objective coordinate in its own optimization direction.
                    dominated++;

            strength[elite] = // Store this step's value in the selected entry of strength.
                dominated /
                (double)Math.Max(
                    union.Count, // Use this as the first value in the max comparison.
                    1); // Compare against this second value before choosing the max.
        } // Finish the current elite before advancing the sequence.

        foreach (MoCandidate candidate in union)
        { // Handle the current candidate from the input sequence.
            double fitness = 1.0;

            foreach (MoCandidate elite in archive)
                if (ParetoDominance.Compare(
                        elite.Objectives,
                        candidate.Objectives,
                        senses) < 0) // Interpret each objective coordinate in its own optimization direction.
                    fitness += strength[elite]; // Accumulate this contribution in the fitness data.

            candidate.Fitness = fitness;
        } // Finish the current candidate before advancing the sequence.

        foreach (MoCandidate elite in archive)
            elite.Fitness =
                strength.TryGetValue(
                    elite,
                    out double value)
                    ? value
                    : 0.0;
    } // Return control to the caller after AssignStrengthFitness completes.

    private static List<MoCandidate> EnvironmentalSelection(
        IReadOnlyList<MoCandidate> union,
        int archiveSize, // Use the caller's archive size to scope this operation.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Prepare the local state needed to produce the result of EnvironmentalSelection.
        List<MoCandidate> nondominated =
            MultiobjectiveAdvancedToolkit.Nondominated( // Compute nondominated from the inputs supplied in the following call.
                union,
                senses); // Pass the directions for the objective coordinates to Nondominated.

        if (nondominated.Count <= archiveSize)
            return nondominated
                .Select(MultiobjectiveToolkit.Clone)
                .ToList(); // Materialize the sequence for stable indexed access or local changes.

        return MultiobjectiveAdvancedToolkit.TruncateByClustering( // Return the result of the operation configured by the following arguments.
            nondominated,
            archiveSize, // Use the current archive size for TruncateByClustering.
            senses); // Pass the directions for the objective coordinates to TruncateByClustering.
    } // End EnvironmentalSelection after resolving its result or failure path.
} // End the scope of the members that make up SpeaOptimizer.
