using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Multiobjective.NsgaII; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multiobjective.NsgaII namespace.

/// <summary>Implements NSGA-II for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous native multiobjective Pareto optimization</remarks>
public sealed class NsgaIIOptimizer : // Keep the state and operations for NsgaIIOptimizer together.
    IMultiobjectiveOptimizer<NsgaIIParameters> // Provide the IMultiobjectiveOptimizer<NsgaIIParameters> contract through this implementation.
{ // Keep the implementation and owned state for NsgaIIOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.NsgaII, // Set the id for later work on this path.
            Name = "NSGA-II", // Set the constructed object's name before using it.
            Acronym = "NSGA-II", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Evolutionary, // Classify the algorithm by its use of evolutionary search mechanisms.
            Mechanisms = MetaheuristicMechanism.Adaptive, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
                new[] // Build the sequence from the typed elements supplied below.
                { // List the values in the order expected by the receiving operation.
                    NsgaIIReferences.DebPratapAgarwalMeyarivan2002 // Set entry 0 in the ordered data supplied by this initializer.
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
        NsgaIIParameters parameters, // Algorithm-specific configuration for this run.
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

        MultiobjectiveToolkit.SortFronts( // Perform the sort fronts operation before continuing with this path.
            population, // Pass the parent population to SortFronts.
            problem.ObjectiveSenses); // Compare each objective in the direction specified by the problem.

        double mutationProbability = // Resolve how often the mutation step should act on eligible candidates.
            parameters.MutationProbability < 0.0 // Resolve mutation probability using the condition that selects the appropriate value.
                ? 1.0 / problem.SearchSpace.Dimension // Use this value when the preceding condition holds.
                : parameters.MutationProbability; // Use this alternative when the preceding condition fails.

        for (int generation = 0; // Index this pass using the configured generation limit as its boundary.
             generation < parameters.MaximumGenerations; // Keep this pass within the range ending at parameters.MaximumGenerations.
             generation++) // Advance the current generation index after accounting for the current item.
        { // Process the current item selected by the generation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            List<MoCandidate> offspring = // Keep the offspring local to the operation that uses it below.
                new(parameters.PopulationSize); // Construct the value used for offspring before invoking its consumers.

            while (offspring.Count < // Recheck the continuation condition before performing another pass.
                   parameters.PopulationSize) // Use the configured population size on the right side of the range comparison.
            { // Perform one pass while the loop condition still permits progress.
                MoCandidate firstParent = // Keep the first parent local to the operation that uses it below.
                    MultiobjectiveToolkit.Tournament( // Compute first parent from the inputs supplied in the following call.
                        population, // Pass the parent population to Tournament.
                        random); // Pass the caller's random stream to Tournament.

                MoCandidate secondParent = // Keep the second parent local to the operation that uses it below.
                    MultiobjectiveToolkit.Tournament( // Compute second parent from the inputs supplied in the following call.
                        population, // Pass the parent population to Tournament.
                        random); // Pass the caller's random stream to Tournament.

                double[] child = // Keep the child local to the operation that uses it below.
                    MultiobjectiveToolkit.SbxChild( // Compute child from the inputs supplied in the following call.
                        firstParent.Position, // Use firstParent's position as an input to SbxChild.
                        secondParent.Position, // Use secondParent's position as an input to SbxChild.
                        problem.SearchSpace, // Use the representation and bounds attached to this problem instance.
                        random, // Pass the caller's random stream to SbxChild.
                        parameters.CrossoverProbability, // Use the configured crossover probability for this operation.
                        parameters.CrossoverDistributionIndex); // Use the configured crossover distribution index for this operation.

                MultiobjectiveToolkit.PolynomialMutate( // Perturb the offspring using the bounded polynomial mutation operator.
                    child, // Supply child as input 1 to PolynomialMutate.
                    problem.SearchSpace, // Use the representation and bounds attached to this problem instance.
                    random, // Pass the caller's random stream to PolynomialMutate.
                    mutationProbability, // Supply mutationProbability as input 4 to PolynomialMutate.
                    parameters.MutationDistributionIndex); // Use the configured mutation distribution index for this operation.

                problem.SearchSpace.Clamp(child); // Project the offspring coordinates back into the allowed representation.

                offspring.Add( // Retain the supplied entry in the destination collection.
                    MultiobjectiveToolkit.Evaluate( // Use the value computed by Evaluate as an input to Add.
                        problem, // Supply the problem definition to the evaluation operation.
                        child, // Supply child as input 2 to Evaluate.
                        ref evaluations)); // Supply the objective-evaluation count to the evaluation operation.
            } // Return to the condition before attempting another pass.

            List<MoCandidate> combined = // Keep the combined local to the operation that uses it below.
                new( // Construct the value used for combined before invoking its consumers.
                    population.Count + // Include this value in the accumulated sum.
                    offspring.Count); // Include this value in the accumulated sum.

            combined.AddRange(population); // Append the supplied group of entries in one operation.
            combined.AddRange(offspring); // Append the supplied group of entries in one operation.

            population = // Update the parent population for the current search step.
                MultiobjectiveToolkit.NsgaEnvironmentalSelection( // Use the result of NsgaEnvironmentalSelection to refresh the population.
                    combined, // Supply combined as input 1 to NsgaEnvironmentalSelection.
                    parameters.PopulationSize, // Use the configured population size when determining the next selection.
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
} // End the scope of the members that make up NsgaIIOptimizer.
