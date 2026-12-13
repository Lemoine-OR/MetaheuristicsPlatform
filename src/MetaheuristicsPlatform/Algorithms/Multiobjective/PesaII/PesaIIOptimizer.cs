using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.PesaII; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multiobjective.PesaII namespace.
/// <summary>Implements PESA-II for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous native multiobjective Pareto optimization</remarks>
public sealed class PesaIIOptimizer : IMultiobjectiveOptimizer<PesaIIParameters> // Provide the IMultiobjectiveOptimizer<PesaIIParameters> contract through PesaIIOptimizer.
{ // Keep the implementation and owned state for PesaIIOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id = MetaheuristicAlgorithmIds.PesaII, // Set the id for later work on this path.
        Name = "PESA-II", // Set the constructed object's name before using it.
        Acronym = "PESA-II", // Set the constructed object's acronym before using it.
        SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
        Families = MetaheuristicFamily.Evolutionary, // Classify the algorithm by its use of evolutionary search mechanisms.
        Mechanisms = MetaheuristicMechanism.Adaptive, // Set the constructed object's mechanisms before using it.
        SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
        IsStochastic = true, // Indicate that the algorithm consumes a random stream.
        References = new[] { PesaIIReferences.CorneJerramKnowlesOates2001 } // Set the constructed object's references before using it.
    }; // Complete the initialized value before exposing it to subsequent work.
    /// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
    /// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
    /// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
    /// <returns>The recorded optimization outcome.</returns>
    public MultiobjectiveOptimizationResult Optimize( // Runs this optimizer for the supplied problem and algorithm configuration.
        IContinuousMultiobjectiveOptimizationProblem problem, // Problem that supplies the objective and any domain-specific constraints.
        PesaIIParameters parameters, // Algorithm-specific configuration for this run.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        parameters.Validate(); // Reject inconsistent search settings before using them.
        IRandomSource random = MultiobjectiveToolkit.CreateRandom(options, out ulong seed); // Compute the caller's random stream once for the operations that follow.
        int evaluations = 0; // Start local evaluation accounting before this operation makes any objective calls.
        List<MoCandidate> population = MultiobjectiveToolkit.Initialize(problem, parameters.PopulationSize, random, ref evaluations); // Compute the parent population once for the operations that follow.
        List<MoCandidate> archive = new(); // Keep the archive local to the operation that uses it below.
        foreach (MoCandidate candidate in population) // Process each candidate from the supplied sequence.
            MultiobjectiveToolkit.InsertGridArchive(archive, candidate, parameters.ArchiveSize, parameters.GridDivisions, problem.ObjectiveSenses, random); // Perform the insert grid archive operation before continuing with this path.
        double pm = parameters.MutationProbability < 0 ? 1.0 / problem.SearchSpace.Dimension : parameters.MutationProbability; // Keep the pm local to the operation that uses it below.
        for (int generation = 0; generation < parameters.MaximumGenerations; generation++) // Index this pass using the configured generation limit as its boundary.
        { // Process the current item selected by the generation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.
            List<MoCandidate> next = new(parameters.PopulationSize); // Keep the next local to the operation that uses it below.
            while (next.Count < parameters.PopulationSize) // Recheck the continuation condition before performing another pass.
            { // Perform one pass while the loop condition still permits progress.
                MoCandidate first = MultiobjectiveToolkit.SelectAdaptiveGridLeader(archive, parameters.GridDivisions, problem.ObjectiveSenses, random); // Keep the first local to the operation that uses it below.
                MoCandidate second = MultiobjectiveToolkit.SelectAdaptiveGridLeader(archive, parameters.GridDivisions, problem.ObjectiveSenses, random); // Keep the second local to the operation that uses it below.
                double[] child = MultiobjectiveToolkit.SbxChild(first.Position, second.Position, problem.SearchSpace, random, parameters.CrossoverProbability, parameters.DistributionIndex); // Keep the child local to the operation that uses it below.
                MultiobjectiveToolkit.PolynomialMutate(child, problem.SearchSpace, random, pm, parameters.DistributionIndex); // Perform the polynomial mutate operation before continuing with this path.
                problem.SearchSpace.Clamp(child); // Project the offspring coordinates back into the allowed representation.
                MoCandidate evaluated = MultiobjectiveToolkit.Evaluate(problem, child, ref evaluations); // Keep the evaluated local to the operation that uses it below.
                next.Add(evaluated); // Retain the supplied entry in the destination collection.
                MultiobjectiveToolkit.InsertGridArchive(archive, evaluated, parameters.ArchiveSize, parameters.GridDivisions, problem.ObjectiveSenses, random); // Perform the insert grid archive operation before continuing with this path.
            } // Return to the condition before attempting another pass.
            population = next; // Update the parent population for the current search step.
        } // Finish the current indexed update before advancing generation.
        return new MultiobjectiveOptimizationResult( // Package this path's result using MultiobjectiveOptimizationResult.
            MultiobjectiveToolkit.ResultFront(archive, problem.ObjectiveSenses), // Use the value computed by ResultFront as an input to MultiobjectiveOptimizationResult.
            evaluations, parameters.MaximumGenerations, seed); // Pass the objective-evaluation count to MultiobjectiveOptimizationResult.
    } // End the run after its result or stopping path has been resolved.
} // End the scope of the members that make up PesaIIOptimizer.
