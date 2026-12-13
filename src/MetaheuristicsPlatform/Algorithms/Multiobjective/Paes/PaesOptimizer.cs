using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Paes; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multiobjective.Paes namespace.
/// <summary>Implements Pareto Archived Evolution Strategy for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous native multiobjective Pareto optimization</remarks>
public sealed class PaesOptimizer : IMultiobjectiveOptimizer<PaesParameters> // Provide the IMultiobjectiveOptimizer<PaesParameters> contract through PaesOptimizer.
{ // Keep the implementation and owned state for PaesOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id = MetaheuristicAlgorithmIds.Paes, // Set the id for later work on this path.
        Name = "Pareto Archived Evolution Strategy", // Set the constructed object's name before using it.
        Acronym = "PAES", // Set the constructed object's acronym before using it.
        SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
        Families = MetaheuristicFamily.Evolutionary | MetaheuristicFamily.LocalSearch, // Set the constructed object's families before using it.
        Mechanisms = MetaheuristicMechanism.Adaptive, // Set the constructed object's mechanisms before using it.
        SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
        IsStochastic = true, // Indicate that the algorithm consumes a random stream.
        References = new[] { PaesReferences.KnowlesCorne2000 } // Set the constructed object's references before using it.
    }; // Complete the initialized value before exposing it to subsequent work.
    /// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
    /// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
    /// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
    /// <returns>The recorded optimization outcome.</returns>
    public MultiobjectiveOptimizationResult Optimize( // Runs this optimizer for the supplied problem and algorithm configuration.
        IContinuousMultiobjectiveOptimizationProblem problem, // Problem that supplies the objective and any domain-specific constraints.
        PaesParameters parameters, // Algorithm-specific configuration for this run.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        parameters.Validate(); // Reject inconsistent search settings before using them.
        IRandomSource random = MultiobjectiveToolkit.CreateRandom(options, out ulong seed); // Compute the caller's random stream once for the operations that follow.
        int evaluations = 0; // Start local evaluation accounting before this operation makes any objective calls.
        int d = problem.SearchSpace.Dimension; // Keep the d local to the operation that uses it below.
        double[] x = new double[d]; // Keep the x local to the operation that uses it below.
        problem.SearchSpace.Sample(random, x); // Perform the sample operation before continuing with this path.
        MoCandidate current = MultiobjectiveToolkit.Evaluate(problem, x, ref evaluations); // Compute the incumbent solution once for the operations that follow.
        List<MoCandidate> archive = new(); // Keep the archive local to the operation that uses it below.
        MultiobjectiveToolkit.InsertGridArchive(archive, current, parameters.ArchiveSize, parameters.GridDivisions, problem.ObjectiveSenses, random); // Perform the insert grid archive operation before continuing with this path.
        double pm = parameters.MutationProbability < 0.0 ? 1.0 / d : parameters.MutationProbability; // Keep the pm local to the operation that uses it below.
        for (int iteration = 0; iteration < parameters.MaximumIterations; iteration++) // Index this pass using the configured iteration limit as its boundary.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.
            double[] y = (double[])current.Position.Clone(); // Keep the y local to the operation that uses it below.
            MultiobjectiveToolkit.PolynomialMutate(y, problem.SearchSpace, random, pm, parameters.MutationDistributionIndex); // Perform the polynomial mutate operation before continuing with this path.
            problem.SearchSpace.Clamp(y); // Perform the clamp operation before continuing with this path.
            MoCandidate candidate = MultiobjectiveToolkit.Evaluate(problem, y, ref evaluations); // Compute the candidate solution once for the operations that follow.
            int cmp = ParetoDominance.Compare(candidate.Objectives, current.Objectives, problem.ObjectiveSenses); // Keep the cmp local to the operation that uses it below.
            if (cmp < 0) // Enter this case when the value reaches the lower side of the comparison boundary.
                current = candidate; // Update the incumbent solution for the current search step.
            else if (cmp == 0) // Finish evaluating the condition before choosing the permitted path.
            { // Keep the work that depends on this condition within the guarded path.
                MultiobjectiveToolkit.InsertGridArchive(archive, candidate, parameters.ArchiveSize, parameters.GridDivisions, problem.ObjectiveSenses, random); // Perform the insert grid archive operation before continuing with this path.
                int currentDensity = MultiobjectiveToolkit.GridDensity(archive, current, parameters.GridDivisions, problem.ObjectiveSenses); // Keep the current density local to the operation that uses it below.
                int candidateDensity = MultiobjectiveToolkit.GridDensity(archive, candidate, parameters.GridDivisions, problem.ObjectiveSenses); // Keep the candidate density local to the operation that uses it below.
                if (candidateDensity <= currentDensity) current = candidate; // Enter this case when the value reaches the lower side of the comparison boundary.
            } // Rejoin the enclosing operation after handling this condition.
            MultiobjectiveToolkit.InsertGridArchive(archive, current, parameters.ArchiveSize, parameters.GridDivisions, problem.ObjectiveSenses, random); // Perform the insert grid archive operation before continuing with this path.
        } // Finish the current indexed update before advancing iteration.
        return new MultiobjectiveOptimizationResult( // Package this path's result using MultiobjectiveOptimizationResult.
            MultiobjectiveToolkit.ResultFront(archive, problem.ObjectiveSenses), // Use the value computed by ResultFront as an input to MultiobjectiveOptimizationResult.
            evaluations, parameters.MaximumIterations, seed); // Pass the objective-evaluation count to MultiobjectiveOptimizationResult.
    } // End the run after its result or stopping path has been resolved.
} // End the scope of the members that make up PaesOptimizer.
