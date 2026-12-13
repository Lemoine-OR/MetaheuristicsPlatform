using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Smpso; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multiobjective.Smpso namespace.
/// <summary>Implements SMPSO for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous native multiobjective Pareto optimization</remarks>
public sealed class SmpsoOptimizer : IMultiobjectiveOptimizer<SmpsoParameters> // Provide the IMultiobjectiveOptimizer<SmpsoParameters> contract through SmpsoOptimizer.
{ // Keep the implementation and owned state for SmpsoOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id = MetaheuristicAlgorithmIds.Smpso, // Set the id for later work on this path.
        Name = "Speed-Constrained Multiobjective PSO", // Set the constructed object's name before using it.
        Acronym = "SMPSO", // Set the constructed object's acronym before using it.
        SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
        Families = MetaheuristicFamily.SwarmIntelligence, // Classify the implementation as a swarm intelligence method.
        Mechanisms = MetaheuristicMechanism.Adaptive, // Set the constructed object's mechanisms before using it.
        SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
        IsStochastic = true, // Indicate that the algorithm consumes a random stream.
        References = new[] { SmpsoReferences.NebroEtAl2009 } // Set the constructed object's references before using it.
    }; // Complete the initialized value before exposing it to subsequent work.
    /// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
    /// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
    /// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
    /// <returns>The recorded optimization outcome.</returns>
    public MultiobjectiveOptimizationResult Optimize( // Runs this optimizer for the supplied problem and algorithm configuration.
        IContinuousMultiobjectiveOptimizationProblem problem, // Problem that supplies the objective and any domain-specific constraints.
        SmpsoParameters parameters, // Algorithm-specific configuration for this run.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        parameters.Validate(); // Reject inconsistent search settings before using them.
        IRandomSource random = MultiobjectiveToolkit.CreateRandom(options, out ulong seed); // Compute the caller's random stream once for the operations that follow.
        int evaluations = 0; // Start local evaluation accounting before this operation makes any objective calls.
        int dimension = problem.SearchSpace.Dimension; // Read the representation dimension from the configured search space.
        List<MoCandidate> swarm = MultiobjectiveToolkit.Initialize(problem, parameters.SwarmSize, random, ref evaluations); // Keep the swarm local to the operation that uses it below.
        List<MoCandidate> personalBest = swarm.Select(MultiobjectiveToolkit.Clone).ToList(); // Compute the particle's historical best state once for the operations that follow.
        List<MoCandidate> archive = new(); // Keep the archive local to the operation that uses it below.
        foreach (MoCandidate candidate in swarm) // Process each candidate from the supplied sequence.
            MultiobjectiveToolkit.InsertArchive(archive, candidate, parameters.ArchiveSize, problem.ObjectiveSenses); // Perform the insert archive operation before continuing with this path.
        foreach (MoCandidate candidate in swarm) candidate.Velocity = new double[dimension]; // Process each candidate from the supplied sequence.
        ReadOnlySpan<double> lower = problem.SearchSpace.LowerBounds; // Keep the lower local to the operation that uses it below.
        ReadOnlySpan<double> upper = problem.SearchSpace.UpperBounds; // Keep the upper local to the operation that uses it below.
        for (int iteration = 0; iteration < parameters.MaximumIterations; iteration++) // Index this pass using the configured iteration limit as its boundary.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.
            MultiobjectiveToolkit.AssignCrowding(archive, problem.ObjectiveSenses); // Perform the assign crowding operation before continuing with this path.
            for (int i = 0; i < swarm.Count; i++) // Process the indexed range using i to select the current entry.
            { // Process the current item selected by the i index.
                MoCandidate leader = SelectLeader(archive, random); // Keep the leader local to the operation that uses it below.
                double c1 = parameters.MinAcceleration + // Keep the c1 local to the operation that uses it below.
                    (parameters.MaxAcceleration - parameters.MinAcceleration) * random.NextDouble(); // Add this contribution to the preceding terms.
                double c2 = parameters.MinAcceleration + // Keep the c2 local to the operation that uses it below.
                    (parameters.MaxAcceleration - parameters.MinAcceleration) * random.NextDouble(); // Add this contribution to the preceding terms.
                double phi = c1 + c2; // Keep the phi local to the operation that uses it below.
                double chi = phi > 4.0 // Keep the chi local to the operation that uses it below.
                    ? 2.0 / Math.Abs(2.0 - phi - Math.Sqrt(phi * phi - 4.0 * phi)) // Use this value when the preceding condition holds.
                    : 1.0; // Use this alternative when the preceding condition fails.
                double[] velocity = swarm[i].Velocity!; // Keep the velocity local to the operation that uses it below.
                for (int coordinate = 0; coordinate < dimension; coordinate++) // Index this pass using the number of decision coordinates as its boundary.
                { // Process the current item selected by the coordinate index.
                    double delta = 0.5 * (upper[coordinate] - lower[coordinate]); // Keep the delta local to the operation that uses it below.
                    velocity[coordinate] = chi * ( // Write the indexed entry from the particle velocity data into its indexed slot.
                        parameters.InertiaWeight * velocity[coordinate] + // Include this term in the result computed by the surrounding expression.
                        c1 * random.NextDouble() * (personalBest[i].Position[coordinate] - swarm[i].Position[coordinate]) + // Add this contribution to the preceding terms.
                        c2 * random.NextDouble() * (leader.Position[coordinate] - swarm[i].Position[coordinate])); // Add this contribution to the preceding terms.
                    velocity[coordinate] = Math.Clamp(velocity[coordinate], -delta, delta); // Write the indexed entry from the particle velocity data into its indexed slot.
                    swarm[i].Position[coordinate] += velocity[coordinate]; // Accumulate the contribution in the selected entry of swarm[i].Position.
                } // Finish the current indexed update before advancing coordinate.
                if (i % 3 == 0) // Apply the case that requires these values to match.
                    MultiobjectiveToolkit.PolynomialMutate( // Perturb the offspring using the bounded polynomial mutation operator.
                        swarm[i].Position, problem.SearchSpace, random, // Read the position value for PolynomialMutate.
                        1.0 / dimension, parameters.MutationDistributionIndex); // Use the normalized result as input 4 to PolynomialMutate.
                problem.SearchSpace.Clamp(swarm[i].Position); // Perform the clamp operation before continuing with this path.
                MoCandidate evaluated = MultiobjectiveToolkit.Evaluate( // Keep the evaluated local to the operation that uses it below.
                    problem, (double[])swarm[i].Position.Clone(), ref evaluations); // Supply the problem definition to the evaluation operation.
                evaluated.Velocity = velocity; // Update the velocity on the existing instance.
                swarm[i] = evaluated; // Store this step's value in the selected entry of swarm.
                int comparison = ParetoDominance.Compare( // Keep the comparison local to the operation that uses it below.
                    evaluated.Objectives, personalBest[i].Objectives, problem.ObjectiveSenses); // Use evaluated's objectives as an input to Compare.
                if (comparison < 0 || (comparison == 0 && random.NextDouble() < 0.5)) // Take this branch when any of the stated alternatives holds.
                    personalBest[i] = MultiobjectiveToolkit.Clone(evaluated); // Write the indexed entry from the particle's historical best state into its indexed slot.
                MultiobjectiveToolkit.InsertArchive(archive, evaluated, parameters.ArchiveSize, problem.ObjectiveSenses); // Perform the insert archive operation before continuing with this path.
            } // Finish the current indexed update before advancing i.
        } // Finish the current indexed update before advancing iteration.
        return new MultiobjectiveOptimizationResult( // Package this path's result using MultiobjectiveOptimizationResult.
            MultiobjectiveToolkit.ResultFront(archive, problem.ObjectiveSenses), // Use the value computed by ResultFront as an input to MultiobjectiveOptimizationResult.
            evaluations, parameters.MaximumIterations, seed); // Pass the objective-evaluation count to MultiobjectiveOptimizationResult.
    } // End the run after its result or stopping path has been resolved.
    private static MoCandidate SelectLeader(IReadOnlyList<MoCandidate> archive, IRandomSource random) // Expose the result of select leader through the MoCandidate contract.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        int first = random.NextInt32(archive.Count); // Keep the first local to the operation that uses it below.
        int second = random.NextInt32(archive.Count); // Keep the second local to the operation that uses it below.
        return archive[first].Crowding >= archive[second].Crowding // Choose the caller-visible result according to the condition below.
            ? archive[first] // Use this value when the preceding condition holds.
            : archive[second]; // Use this alternative when the preceding condition fails.
    } // Return the selected item or outcome before the caller applies the next update.
} // End the scope of the members that make up SmpsoOptimizer.
