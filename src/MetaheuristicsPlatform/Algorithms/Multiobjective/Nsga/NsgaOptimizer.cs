using MetaheuristicsPlatform.Algorithms.Multiobjective.Advanced; // Bring the MetaheuristicsPlatform.Algorithms.Multiobjective.Advanced contracts into scope for this file.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Nsga; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multiobjective.Nsga namespace.

/// <summary>Implements Nondominated Sorting Genetic Algorithm for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous native multiobjective Pareto optimization</remarks>
public sealed class NsgaOptimizer : // Keep the state and operations for NsgaOptimizer together.
    IMultiobjectiveOptimizer<NsgaParameters> // Provide the IMultiobjectiveOptimizer<NsgaParameters> contract through this implementation.
{ // Keep the implementation and owned state for NsgaOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.Nsga, // Set the id for later work on this path.
            Name = "Nondominated Sorting Genetic Algorithm", // Set the constructed object's name before using it.
            Acronym = "NSGA", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Evolutionary, // Classify the algorithm by its use of evolutionary search mechanisms.
            Mechanisms = MetaheuristicMechanism.Adaptive, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = new[] { NsgaReferences.SrinivasDeb1994 } // Set the constructed object's references before using it.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
    /// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
    /// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
    /// <returns>The recorded optimization outcome.</returns>
    public MultiobjectiveOptimizationResult Optimize( // Runs this optimizer for the supplied problem and algorithm configuration.
        IContinuousMultiobjectiveOptimizationProblem problem, // Problem that supplies the objective and any domain-specific constraints.
        NsgaParameters parameters, // Algorithm-specific configuration for this run.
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

            AssignSharedRankFitness( // Perform the assign shared rank fitness operation before continuing with this path.
                population, // Supply the parent population to the evaluation operation.
                problem.ObjectiveSenses, // Use problem's objective senses as an input to AssignSharedRankFitness.
                parameters.SharingRadius, // Use the configured sharing radius for this operation.
                parameters.SharingAlpha); // Use the configured sharing alpha for this operation.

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

            population = offspring; // Update the parent population for the current search step.
        } // Finish the current indexed update before advancing generation.

        return new MultiobjectiveOptimizationResult( // Package this path's result using MultiobjectiveOptimizationResult.
            MultiobjectiveToolkit.ResultFront( // Use the value computed by ResultFront as an input to MultiobjectiveOptimizationResult.
                population, // Pass the parent population to ResultFront.
                problem.ObjectiveSenses), // Use problem's objective senses as an input to ResultFront.
            evaluations, // Pass the objective-evaluation count to MultiobjectiveOptimizationResult.
            parameters.MaximumGenerations, // Pass the configured generation limit to MultiobjectiveOptimizationResult.
            seed); // Pass the seed controlling the stochastic sequence to MultiobjectiveOptimizationResult.
    } // End the run after its result or stopping path has been resolved.

    private static void AssignSharedRankFitness( // Perform assign shared rank fitness using the supplied inputs.
        IReadOnlyList<MoCandidate> population, // Use the parent population supplied by the caller.
        IReadOnlyList<OptimizationSense> senses, // Carry one optimization direction per objective coordinate.
        double radius, // Receive the radius through the double contract.
        double alpha) // Receive the alpha through the double contract.
    { // Limit intermediate state for AssignSharedRankFitness to the current operation.
        List<List<MoCandidate>> fronts = // Keep the fronts local to the operation that uses it below.
            MultiobjectiveToolkit.SortFronts( // Compute fronts from the inputs supplied in the following call.
                population, // Pass the parent population to SortFronts.
                senses); // Pass the directions for the objective coordinates to SortFronts.

        double baseFitness = population.Count; // Keep the base fitness local to the operation that uses it below.

        for (int rank = 0; rank < fronts.Count; rank++) // Process the indexed range using rank to select the current entry.
        { // Process the current item selected by the rank index.
            List<MoCandidate> front = fronts[rank]; // Keep the front local to the operation that uses it below.

            foreach (MoCandidate candidate in front) // Process each candidate from the supplied sequence.
            { // Handle the current candidate from the input sequence.
                double nicheCount = 0.0; // Track the niche count separately from the candidate data.

                foreach (MoCandidate other in front) // Process each other from the supplied sequence.
                { // Handle the current other from the input sequence.
                    double distance = // Compute the computed distance once for the operations that follow.
                        MultiobjectiveAdvancedToolkit.ObjectiveDistance( // Compute the computed distance using the operation and inputs below.
                            candidate, // Use the candidate solution as an input to the comparison.
                            other, // Supply other as input 2 to ObjectiveDistance.
                            population, // Use the parent population as an input to the comparison.
                            senses); // Use the directions for the objective coordinates as an input to the comparison.

                    if (distance < radius) // Enter this case when the value reaches the lower side of the comparison boundary.
                        nicheCount += // Accumulate this contribution in the niche count.
                            1.0 - // Use this value as the starting value of the difference.
                            Math.Pow( // Apply the specified exponent to the supplied base.
                                distance / radius, // Use the normalized result as input 1 to Pow.
                                alpha); // Supply alpha as input 2 to Pow.
                } // Finish the current other before advancing the sequence.

                double raw = // Keep the raw local to the operation that uses it below.
                    Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                        1.0, // Use this as the first value in the max comparison.
                        baseFitness - rank); // Compare against this second value before choosing the max.

                candidate.Fitness = // Update the fitness on the existing instance.
                    -raw / // Use this value as the numerator.
                    Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                        nicheCount, // Use this as the first value in the max comparison.
                        1e-12); // Compare against this second value before choosing the max.
            } // Finish the current candidate before advancing the sequence.
        } // Finish the current indexed update before advancing rank.
    } // Return control to the caller after AssignSharedRankFitness completes.
} // End the scope of the members that make up NsgaOptimizer.
