using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.SmsEmoa; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multiobjective.SmsEmoa namespace.
/// <summary>Implements SMS-EMOA for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous native multiobjective Pareto optimization</remarks>
public sealed class SmsEmoaOptimizer : IMultiobjectiveOptimizer<SmsEmoaParameters> // Provide the IMultiobjectiveOptimizer<SmsEmoaParameters> contract through SmsEmoaOptimizer.
{ // Keep the implementation and owned state for SmsEmoaOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id = MetaheuristicAlgorithmIds.SmsEmoa, // Set the id for later work on this path.
        Name = "SMS-EMOA", // Set the constructed object's name before using it.
        Acronym = "SMS-EMOA", // Set the constructed object's acronym before using it.
        SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
        Families = MetaheuristicFamily.Evolutionary, // Classify the algorithm by its use of evolutionary search mechanisms.
        Mechanisms = MetaheuristicMechanism.Adaptive, // Set the constructed object's mechanisms before using it.
        SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
        IsStochastic = true, // Indicate that the algorithm consumes a random stream.
        References = new[] { SmsEmoaReferences.BeumeNaujoksEmmerich2007 } // Set the constructed object's references before using it.
    }; // Complete the initialized value before exposing it to subsequent work.
    /// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
    /// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
    /// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
    /// <returns>The recorded optimization outcome.</returns>
    public MultiobjectiveOptimizationResult Optimize( // Runs this optimizer for the supplied problem and algorithm configuration.
        IContinuousMultiobjectiveOptimizationProblem problem, // Problem that supplies the objective and any domain-specific constraints.
        SmsEmoaParameters parameters, // Algorithm-specific configuration for this run.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        parameters.Validate(); // Reject inconsistent search settings before using them.
        IRandomSource random = MultiobjectiveToolkit.CreateRandom(options, out ulong seed); // Compute the caller's random stream once for the operations that follow.
        int evaluations = 0; // Start local evaluation accounting before this operation makes any objective calls.
        List<MoCandidate> population = MultiobjectiveToolkit.Initialize(problem, parameters.PopulationSize, random, ref evaluations); // Compute the parent population once for the operations that follow.
        double pm = parameters.MutationProbability < 0 ? 1.0 / problem.SearchSpace.Dimension : parameters.MutationProbability; // Keep the pm local to the operation that uses it below.
        for (int iteration = 0; iteration < parameters.MaximumIterations; iteration++) // Index this pass using the configured iteration limit as its boundary.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.
            MultiobjectiveToolkit.SortFronts(population, problem.ObjectiveSenses); // Perform the sort fronts operation before continuing with this path.
            MoCandidate first = MultiobjectiveToolkit.Tournament(population, random); // Keep the first local to the operation that uses it below.
            MoCandidate second = MultiobjectiveToolkit.Tournament(population, random); // Keep the second local to the operation that uses it below.
            double[] child = MultiobjectiveToolkit.SbxChild(first.Position, second.Position, problem.SearchSpace, random, parameters.CrossoverProbability, parameters.DistributionIndex); // Keep the child local to the operation that uses it below.
            MultiobjectiveToolkit.PolynomialMutate(child, problem.SearchSpace, random, pm, parameters.DistributionIndex); // Perform the polynomial mutate operation before continuing with this path.
            problem.SearchSpace.Clamp(child); // Project the offspring coordinates back into the allowed representation.
            population.Add(MultiobjectiveToolkit.Evaluate(problem, child, ref evaluations)); // Retain the supplied entry in the destination collection.
            List<List<MoCandidate>> fronts = MultiobjectiveToolkit.SortFronts(population, problem.ObjectiveSenses); // Keep the fronts local to the operation that uses it below.
            List<MoCandidate> worstFront = fronts[^1]; // Keep the worst front local to the operation that uses it below.
            int removeIndex; // Reserve the local remove index for the value established below.
            if (worstFront.Count == 1) // Apply the case that requires these values to match.
                removeIndex = population.IndexOf(worstFront[0]); // Refresh the remove index before downstream comparisons or updates.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                int local = Enumerable.Range(0, worstFront.Count) // Keep the local local to the operation that uses it below.
                    .OrderBy(index => HypervolumeUtilities.Contribution(worstFront, index, problem.ObjectiveSenses)) // Apply the stated ordering key to the sequence.
                    .First(); // Read or invoke the first member on the value produced above.
                removeIndex = population.IndexOf(worstFront[local]); // Refresh the remove index before downstream comparisons or updates.
            } // Finish the alternative path before continuing.
            population.RemoveAt(removeIndex); // Exclude the selected entry from the collection before later consumers inspect it.
        } // Finish the current indexed update before advancing iteration.
        return new MultiobjectiveOptimizationResult( // Package this path's result using MultiobjectiveOptimizationResult.
            MultiobjectiveToolkit.ResultFront(population, problem.ObjectiveSenses), // Use the value computed by ResultFront as an input to MultiobjectiveOptimizationResult.
            evaluations, parameters.MaximumIterations, seed); // Pass the objective-evaluation count to MultiobjectiveOptimizationResult.
    } // End the run after its result or stopping path has been resolved.
} // End the scope of the members that make up SmsEmoaOptimizer.
