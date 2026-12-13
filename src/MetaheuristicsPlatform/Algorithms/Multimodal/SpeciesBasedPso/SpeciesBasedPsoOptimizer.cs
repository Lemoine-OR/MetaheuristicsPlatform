using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multimodal; // Use the shared result contract for searches reporting multiple optima.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Multimodal.SpeciesBasedPso; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multimodal.SpeciesBasedPso namespace.

/// <summary>Implements Species-Based Particle Swarm Optimization for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous multimodal optimization</remarks>
public sealed class SpeciesBasedPsoOptimizer : // Keep the state and operations for SpeciesBasedPsoOptimizer together.
    IMultimodalOptimizer<SpeciesBasedPsoParameters> // Provide the IMultimodalOptimizer<SpeciesBasedPsoParameters> contract through this implementation.
{ // Keep the implementation and owned state for SpeciesBasedPsoOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.SpeciesBasedPso, // Set the id for later work on this path.
            Name = "Species-Based Particle Swarm Optimization", // Set the constructed object's name before using it.
            Acronym = "SPSO", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.SwarmIntelligence, // Classify the implementation as a swarm intelligence method.
            Mechanisms = MetaheuristicMechanism.Swarm | MetaheuristicMechanism.Adaptive, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
                new[] // Build the sequence from the typed elements supplied below.
                { // List the values in the order expected by the receiving operation.
                    SpeciesBasedPsoOptimizerReferences.Primary // Set entry 0 in the ordered data supplied by this initializer.
                } // Keep the array entries together as one ordered input.
        }; // Complete the initialized value before exposing it to subsequent work.

/// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
/// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
/// <param name="parameters">Algorithm-specific configuration for this run.</param>
/// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
/// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
/// <returns>The recorded optimization outcome.</returns>
public MultimodalOptimizationResult Optimize( // Runs this optimizer for the supplied problem and algorithm configuration.
    IContinuousMultimodalOptimizationProblem problem, // Problem that supplies the objective and any domain-specific constraints.
    SpeciesBasedPsoParameters parameters, // Algorithm-specific configuration for this run.
    OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
    CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
{ // Enter the optimization pipeline for the supplied problem and controls.
    ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
    ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
    parameters.Validate(); // Reject inconsistent search settings before using them.

    IRandomSource random = // Resolve the random source used by the operations that follow.
        MultimodalToolkit.CreateRandom( // Compute the caller's random stream using the operation and inputs below.
            options, // Use the configured execution controls when building the requested state or component.
            out ulong seed); // Receive the seed produced by CreateRandom in this scope.

    int evaluations = 0; // Start local evaluation accounting before this operation makes any objective calls.
    List<MultimodalCandidate> swarm = // Keep the swarm local to the operation that uses it below.
        MultimodalToolkit.Initialize( // Compute swarm from the inputs supplied in the following call.
            problem, // Provide the objective and representation used to prepare the algorithm state.
            parameters.SwarmSize, // Use the configured swarm size for this operation.
            random, // Use the caller's random stream when building the requested state or component.
            ref evaluations); // Use the objective-evaluation count when building the requested state or component.

    ReadOnlySpan<double> lower = // Read the lower endpoints through a non-owning view of the configured bounds.
        problem.SearchSpace.LowerBounds; // Read the current lower bounds into the local lower.

    ReadOnlySpan<double> upper = // Read the upper endpoints through a non-owning view of the configured bounds.
        problem.SearchSpace.UpperBounds; // Read the current upper bounds into the local upper.

    for (int iteration = 0; // Index this pass using the configured iteration limit as its boundary.
         iteration < parameters.MaximumIterations; // Keep this pass within the range ending at parameters.MaximumIterations.
         iteration++) // Advance the current iteration index after accounting for the current item.
    { // Process the current item selected by the iteration index.
        cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

        int[] leader = // Keep the leader local to the operation that uses it below.
        BuildSpecies( // Compute leader from the inputs supplied in the following call.
            swarm, // Supply swarm as input 1 to BuildSpecies.
            parameters.NicheRadius, // Use the configured niche radius for this operation.
            problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

        for (int i = 0; i < swarm.Count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            double[] leaderPosition = // Keep the leader position local to the operation that uses it below.
                swarm[leader[i]].PersonalBest; // Read the current personal best into the local leader position.

            for (int d = 0; // Process the indexed range using d to select the current entry.
                 d < swarm[i].Position.Length; // Keep this pass within the range ending at swarm[i].Position.Length.
                 d++) // Advance the traversal index only after processing the current entry.
            { // Process the current item selected by the d index.
                swarm[i].Velocity[d] = // Store this step's value in the selected entry of swarm[i].Velocity.
                    parameters.Inertia * // Use this value as a factor in the product.
                    swarm[i].Velocity[d] + // Use this value as a factor in the product.
                    parameters.Cognitive * // Use this value as a factor in the product.
                    random.NextDouble() * // Draw the stochastic input from the current random source.
                    (swarm[i].PersonalBest[d] - // Use this value as a factor in the product.
                     swarm[i].Position[d]) + // Subtract this value from the first term.
                    parameters.Social * // Use this value as a factor in the product.
                    random.NextDouble() * // Draw the stochastic input from the current random source.
                    (leaderPosition[d] - // Use this value as a factor in the product.
                     swarm[i].Position[d]); // Subtract this value from the first term.

                swarm[i].Position[d] = // Store this step's value in the selected entry of swarm[i].Position.
                    Math.Clamp( // Project the value into the lower and upper limits supplied below.
                        swarm[i].Position[d] + // Project this proposed value into the permitted interval.
                        swarm[i].Velocity[d], // Include this value in the accumulated sum.
                        lower[d], // Supply the smallest value admitted by the projection.
                        upper[d]); // Supply the largest value admitted by the projection.
            } // Finish the current indexed update before advancing d.

            swarm[i].Objective = // Update the objective on the existing instance.
                problem.Evaluate( // Use the result of Evaluate to refresh the objective.
                    swarm[i].Position); // Read the position value for Evaluate.

            evaluations++; // Advance the objective-evaluation count after accounting for the current item.

            if (MultimodalToolkit.Better( // Use the predicate's outcome to decide whether to enter the guarded work.
                    swarm[i].Objective, // Read the objective value for Better.
                    swarm[i].PersonalBestObjective, // Read the personal best objective value for Better.
                    problem.Sense)) // Carry the problem's minimize or maximize direction into this operation.
            { // Keep the work that depends on this condition within the guarded path.
                swarm[i].PersonalBestObjective = // Update the personal best objective on the existing instance.
                    swarm[i].Objective; // Use this value for the personal best objective update.

                Array.Copy( // Perform the copy operation before continuing with this path.
                    swarm[i].Position, // Read the position value for Copy.
                    swarm[i].PersonalBest, // Read the personal best value for Copy.
                    swarm[i].Position.Length); // Read the length value for Copy.
            } // Rejoin the enclosing operation after handling this condition.
        } // Finish the current indexed update before advancing i.
    } // Finish the current indexed update before advancing iteration.

    List<MultimodalCandidate> archive = // Compute the donor or solution archive once for the operations that follow.
        swarm // Compute the donor or solution archive using the operation and inputs below.
            .Select(candidate => // Project each input entry to the form consumed by the next stage.
                new MultimodalCandidate( // Construct the MultimodalCandidate value consumed at this point.
                    (double[])candidate.PersonalBest.Clone(), // Pass the value using the double[] representation expected at this point.
                    candidate.PersonalBestObjective)) // Read the personal best objective value for MultimodalCandidate.
            .ToList(); // Materialize the sequence for stable indexed access or local changes.

    double resultRadius = // Keep the result radius local to the operation that uses it below.
        parameters.NicheRadius; // Read the current niche radius into the local result radius.

    return new MultimodalOptimizationResult( // Package this path's result using MultimodalOptimizationResult.
        MultimodalToolkit.ExtractDistinctOptima( // Use the value computed by ExtractDistinctOptima as an input to MultimodalOptimizationResult.
            archive, // Pass the donor or solution archive to ExtractDistinctOptima.
            problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
            resultRadius, // Supply resultRadius as input 3 to ExtractDistinctOptima.
            parameters.MaximumOptima), // Use the configured maximum optima for this operation.
        evaluations, // Pass the objective-evaluation count to MultimodalOptimizationResult.
        parameters.MaximumIterations, // Pass the configured iteration limit to MultimodalOptimizationResult.
        seed); // Pass the seed controlling the stochastic sequence to MultimodalOptimizationResult.
} // End the run after its result or stopping path has been resolved.

    private static int[] BuildSpecies( // Expose the result of build species through the int[] contract.
        IReadOnlyList<MultimodalCandidate> swarm, // Receive the swarm through the IReadOnlyList<MultimodalCandidate> contract.
        double radius, // Receive the radius through the double contract.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of BuildSpecies.
        int[] leader = // Keep the leader local to the operation that uses it below.
            Enumerable.Repeat(-1, swarm.Count) // Use the result of ToArray as the leader for subsequent work.
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        int[] order = // Keep the order local to the operation that uses it below.
            Enumerable.Range(0, swarm.Count) // Use the result of ToArray as the order for subsequent work.
                .OrderBy(index => // Apply the stated ordering key to the sequence.
                    MultimodalToolkit.Key( // Supply the final input to Key before using its outcome.
                        swarm[index].Objective, // Read the objective value for Key.
                        sense)) // Pass the objective direction to Key.
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        List<int> seeds = new(); // Keep the seeds local to the operation that uses it below.

        foreach (int index in order) // Process each index from the supplied sequence.
        { // Handle the current index from the input sequence.
            int chosenSeed = -1; // Keep the chosen seed local to the operation that uses it below.

            foreach (int seed in seeds) // Process each seed from the supplied sequence.
            { // Handle the current seed from the input sequence.
                if (MultimodalToolkit.Distance( // Enter this case when the value reaches the lower side of the comparison boundary.
                        swarm[seed].Position, // Read the position value for Distance.
                        swarm[index].Position) <= radius) // Read the position value for Distance.
                { // Keep the work that depends on this condition within the guarded path.
                    chosenSeed = seed; // Set the chosen seed for later work on this path.
                    break; // End the current traversal once this branch establishes its outcome.
                } // Rejoin the enclosing operation after handling this condition.
            } // Finish the current seed before advancing the sequence.

            if (chosenSeed < 0) // Enter this case when the value reaches the lower side of the comparison boundary.
            { // Keep the work that depends on this condition within the guarded path.
                seeds.Add(index); // Retain the supplied entry in the destination collection.
                chosenSeed = index; // Set the chosen seed for later work on this path.
            } // Rejoin the enclosing operation after handling this condition.

            leader[index] = chosenSeed; // Store this step's value in the selected entry of leader.
        } // Finish the current index before advancing the sequence.

        return leader; // Pass the resulting leader back to the caller.
    } // End BuildSpecies after resolving its result or failure path.

} // End the scope of the members that make up SpeciesBasedPsoOptimizer.
