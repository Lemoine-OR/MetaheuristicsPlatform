using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Mopso; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multiobjective.Mopso namespace.
/// <summary>Implements Multiobjective Particle Swarm Optimizer for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous native multiobjective Pareto optimization</remarks>
public sealed class MopsoOptimizer : IMultiobjectiveOptimizer<MopsoParameters> // Provide the IMultiobjectiveOptimizer<MopsoParameters> contract through MopsoOptimizer.
{ // Keep the implementation and owned state for MopsoOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id = MetaheuristicAlgorithmIds.Mopso, // Set the id for later work on this path.
        Name = "Multiobjective Particle Swarm Optimizer", // Set the constructed object's name before using it.
        Acronym = "MOPSO", // Set the constructed object's acronym before using it.
        SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
        Families = MetaheuristicFamily.SwarmIntelligence, // Classify the implementation as a swarm intelligence method.
        Mechanisms = MetaheuristicMechanism.Adaptive, // Set the constructed object's mechanisms before using it.
        SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
        IsStochastic = true, // Indicate that the algorithm consumes a random stream.
        References = new[] { MopsoReferences.CoelloPulidoLechuga2004 } // Set the constructed object's references before using it.
    }; // Complete the initialized value before exposing it to subsequent work.
    /// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
    /// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
    /// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
    /// <returns>The recorded optimization outcome.</returns>
    public MultiobjectiveOptimizationResult Optimize( // Runs this optimizer for the supplied problem and algorithm configuration.
        IContinuousMultiobjectiveOptimizationProblem problem, // Problem that supplies the objective and any domain-specific constraints.
        MopsoParameters parameters, // Algorithm-specific configuration for this run.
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
            MultiobjectiveToolkit.InsertGridArchive(archive, candidate, parameters.ArchiveSize, parameters.GridDivisions, problem.ObjectiveSenses, random); // Perform the insert grid archive operation before continuing with this path.
        foreach (MoCandidate candidate in swarm) candidate.Velocity = new double[dimension]; // Process each candidate from the supplied sequence.
        for (int iteration = 0; iteration < parameters.MaximumIterations; iteration++) // Index this pass using the configured iteration limit as its boundary.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.
            for (int i = 0; i < swarm.Count; i++) // Process the indexed range using i to select the current entry.
            { // Process the current item selected by the i index.
                MoCandidate leader = MultiobjectiveToolkit.SelectAdaptiveGridLeader( // Keep the leader local to the operation that uses it below.
                    archive, parameters.GridDivisions, problem.ObjectiveSenses, random); // Use the donor or solution archive when determining the next selection.
                double[] velocity = swarm[i].Velocity!; // Keep the velocity local to the operation that uses it below.
                for (int coordinate = 0; coordinate < dimension; coordinate++) // Index this pass using the number of decision coordinates as its boundary.
                { // Process the current item selected by the coordinate index.
                    velocity[coordinate] = // Write the indexed entry from the particle velocity data into its indexed slot.
                        parameters.InertiaWeight * velocity[coordinate] + // Compute the next selected buffer entry from the following expression.
                        random.NextDouble() * (personalBest[i].Position[coordinate] - swarm[i].Position[coordinate]) + // Draw the stochastic input from the current random source.
                        random.NextDouble() * (leader.Position[coordinate] - swarm[i].Position[coordinate]); // Draw the stochastic input from the current random source.
                    swarm[i].Position[coordinate] += velocity[coordinate]; // Accumulate the contribution in the selected entry of swarm[i].Position.
                } // Finish the current indexed update before advancing coordinate.
                Mutate(swarm[i].Position, problem.SearchSpace, random, iteration, parameters.MaximumIterations, parameters.MutationRate); // Perform the mutate operation before continuing with this path.
                ReflectBounds(swarm[i].Position, velocity, problem.SearchSpace); // Perform the reflect bounds operation before continuing with this path.
                MoCandidate evaluated = MultiobjectiveToolkit.Evaluate( // Keep the evaluated local to the operation that uses it below.
                    problem, (double[])swarm[i].Position.Clone(), ref evaluations); // Supply the problem definition to the evaluation operation.
                evaluated.Velocity = velocity; // Update the velocity on the existing instance.
                swarm[i] = evaluated; // Store this step's value in the selected entry of swarm.
                int comparison = ParetoDominance.Compare( // Keep the comparison local to the operation that uses it below.
                    evaluated.Objectives, personalBest[i].Objectives, problem.ObjectiveSenses); // Use evaluated's objectives as an input to Compare.
                if (comparison < 0 || (comparison == 0 && random.NextDouble() < 0.5)) // Take this branch when any of the stated alternatives holds.
                    personalBest[i] = MultiobjectiveToolkit.Clone(evaluated); // Write the indexed entry from the particle's historical best state into its indexed slot.
                MultiobjectiveToolkit.InsertGridArchive( // Perform the insert grid archive operation before continuing with this path.
                    archive, evaluated, parameters.ArchiveSize, parameters.GridDivisions, problem.ObjectiveSenses, random); // Pass the donor or solution archive to InsertGridArchive.
            } // Finish the current indexed update before advancing i.
        } // Finish the current indexed update before advancing iteration.
        return new MultiobjectiveOptimizationResult( // Package this path's result using MultiobjectiveOptimizationResult.
            MultiobjectiveToolkit.ResultFront(archive, problem.ObjectiveSenses), // Use the value computed by ResultFront as an input to MultiobjectiveOptimizationResult.
            evaluations, parameters.MaximumIterations, seed); // Pass the objective-evaluation count to MultiobjectiveOptimizationResult.
    } // End the run after its result or stopping path has been resolved.
    private static void Mutate( // Perform mutate using the supplied inputs.
        double[] position, // Receive the position through the double[] contract.
        IBoundedContinuousSearchSpace space, // Receive the space through the IBoundedContinuousSearchSpace contract.
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        int iteration, // Use the current iteration index supplied by the caller.
        int maximumIterations, // Use the iteration limit supplied by the caller.
        double mutationRate) // Receive the mutation rate through the double contract.
    { // Limit intermediate state for Mutate to the current operation.
        double progress = iteration / (double)maximumIterations; // Keep the progress local to the operation that uses it below.
        double probability = Math.Pow(Math.Max(0.0, 1.0 - progress), 5.0 / mutationRate); // Keep the probability local to the operation that uses it below.
        if (random.NextDouble() > probability) return; // Enter this case when the value reaches the upper side of the comparison boundary.
        int coordinate = random.NextInt32(position.Length); // Keep the coordinate local to the operation that uses it below.
        ReadOnlySpan<double> lower = space.LowerBounds; // Keep the lower local to the operation that uses it below.
        ReadOnlySpan<double> upper = space.UpperBounds; // Keep the upper local to the operation that uses it below.
        double radius = (upper[coordinate] - lower[coordinate]) * probability; // Keep the radius local to the operation that uses it below.
        double left = Math.Max(lower[coordinate], position[coordinate] - radius); // Keep the left local to the operation that uses it below.
        double right = Math.Min(upper[coordinate], position[coordinate] + radius); // Keep the right local to the operation that uses it below.
        position[coordinate] = left + (right - left) * random.NextDouble(); // Store this step's value in the selected entry of position.
    } // Return control to the caller after Mutate completes.
    private static void ReflectBounds( // Perform reflect bounds using the supplied inputs.
        double[] position, // Receive the position through the double[] contract.
        double[] velocity, // Use the particle velocity data supplied by the caller.
        IBoundedContinuousSearchSpace space) // Receive the space through the IBoundedContinuousSearchSpace contract.
    { // Limit intermediate state for ReflectBounds to the current operation.
        ReadOnlySpan<double> lower = space.LowerBounds; // Keep the lower local to the operation that uses it below.
        ReadOnlySpan<double> upper = space.UpperBounds; // Keep the upper local to the operation that uses it below.
        for (int coordinate = 0; coordinate < position.Length; coordinate++) // Visit each element of position in index order.
        { // Process the current item selected by the coordinate index.
            if (position[coordinate] < lower[coordinate]) // Enter this case when the value reaches the lower side of the comparison boundary.
            { // Keep the work that requires this condition separate from its alternative.
                position[coordinate] = lower[coordinate]; // Store this step's value in the selected entry of position.
                velocity[coordinate] = -velocity[coordinate]; // Write the indexed entry from the particle velocity data into its indexed slot.
            } // Finish the selected case before the common continuation.
            else if (position[coordinate] > upper[coordinate]) // Complete the comparison against the applicable boundary before choosing the branch.
            { // Keep the work that depends on this condition within the guarded path.
                position[coordinate] = upper[coordinate]; // Store this step's value in the selected entry of position.
                velocity[coordinate] = -velocity[coordinate]; // Write the indexed entry from the particle velocity data into its indexed slot.
            } // Rejoin the enclosing operation after handling this condition.
        } // Finish the current indexed update before advancing coordinate.
    } // Return control to the caller after ReflectBounds completes.
} // End the scope of the members that make up MopsoOptimizer.
