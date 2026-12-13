using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multimodal; // Use the shared result contract for searches reporting multiple optima.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Multimodal.VectorNichePso; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multimodal.VectorNichePso namespace.

/// <summary>Implements Vector-Niche Particle Swarm Optimization for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous multimodal optimization</remarks>
public sealed class VectorNichePsoOptimizer : // Keep the state and operations for VectorNichePsoOptimizer together.
    IMultimodalOptimizer<VectorNichePsoParameters> // Provide the IMultimodalOptimizer<VectorNichePsoParameters> contract through this implementation.
{ // Keep the implementation and owned state for VectorNichePsoOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.VectorNichePso, // Set the id for later work on this path.
            Name = "Vector-Niche Particle Swarm Optimization", // Set the constructed object's name before using it.
            Acronym = "VNPSO", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.SwarmIntelligence, // Classify the implementation as a swarm intelligence method.
            Mechanisms = MetaheuristicMechanism.Swarm | MetaheuristicMechanism.Adaptive, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
                new[] // Build the sequence from the typed elements supplied below.
                { // List the values in the order expected by the receiving operation.
                    VectorNichePsoOptimizerReferences.Primary // Set entry 0 in the ordered data supplied by this initializer.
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
    VectorNichePsoParameters parameters, // Algorithm-specific configuration for this run.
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



        for (int i = 0; i < swarm.Count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            double[] leaderPosition = // Keep the leader position local to the operation that uses it below.
                swarm[VectorNicheBest(swarm, i, parameters.NicheRadius, problem.Sense)].PersonalBest; // Read the current personal best into the local leader position.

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

    private static int VectorNicheBest( // Expose the result of vector niche best through the int contract.
        IReadOnlyList<MultimodalCandidate> swarm, // Receive the swarm through the IReadOnlyList<MultimodalCandidate> contract.
        int index, // Receive the index through the int contract.
        double radius, // Receive the radius through the double contract.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of VectorNicheBest.
        int best = index; // Keep the best available while comparing subsequent candidates.
        double bestKey = // Keep the best key available while comparing subsequent candidates.
            MultimodalToolkit.Key( // Compute best key from the inputs supplied in the following call.
                swarm[index].PersonalBestObjective, // Read the personal best objective value for Key.
                sense); // Pass the objective direction to Key.

        for (int j = 0; j < swarm.Count; j++) // Process the indexed range using j to select the current entry.
        { // Process the current item selected by the j index.
            if (j == index) // Apply the case that requires these values to match.
                continue; // Leave this entry out of the remaining work for the current pass.

            double distance = // Compute the computed distance once for the operations that follow.
                MultimodalToolkit.Distance( // Compute the computed distance using the operation and inputs below.
                    swarm[index].Position, // Read the position value for Distance.
                    swarm[j].Position); // Read the position value for Distance.

            if (distance > radius) // Enter this case when the value reaches the upper side of the comparison boundary.
                continue; // Leave this entry out of the remaining work for the current pass.

            double dot = 0.0; // Keep the dot local to the operation that uses it below.
            double normA = 0.0; // Keep the norm a local to the operation that uses it below.
            double normB = 0.0; // Keep the norm b local to the operation that uses it below.

            for (int d = 0; // Process the indexed range using d to select the current entry.
                 d < swarm[index].Position.Length; // Keep this pass within the range ending at swarm[index].Position.Length.
                 d++) // Advance the traversal index only after processing the current entry.
            { // Process the current item selected by the d index.
                double a = // Keep the a local to the operation that uses it below.
                    swarm[index].PersonalBest[d] - // Use this value as the starting value of the difference.
                    swarm[index].Position[d]; // Subtract this value from the first term.

                double b = // Keep the b local to the operation that uses it below.
                    swarm[j].PersonalBest[d] - // Use this value as the starting value of the difference.
                    swarm[index].Position[d]; // Subtract this value from the first term.

                dot += a * b; // Accumulate this contribution in the dot.
                normA += a * a; // Accumulate this contribution in the norm a.
                normB += b * b; // Accumulate this contribution in the norm b.
            } // Finish the current indexed update before advancing d.

            double cosine = // Keep the cosine local to the operation that uses it below.
                normA <= 1e-30 || // Resolve cosine using the condition that selects the appropriate value.
                normB <= 1e-30 // Supply this fixed value in the condition or expression above.
                    ? 1.0 // Use this value when the preceding condition holds.
                    : dot / // Use this alternative when the preceding condition fails.
                      Math.Sqrt( // Take the square root of the expression assembled below.
                          normA * normB); // Use the scaled result as input 1 to Sqrt.

            if (cosine < 0.0) // Enter this case when the value reaches the lower side of the comparison boundary.
                continue; // Leave this entry out of the remaining work for the current pass.

            double key = // Keep the key local to the operation that uses it below.
                MultimodalToolkit.Key( // Compute key from the inputs supplied in the following call.
                    swarm[j].PersonalBestObjective, // Read the personal best objective value for Key.
                    sense); // Pass the objective direction to Key.

            if (key < bestKey) // Enter this case when the value reaches the lower side of the comparison boundary.
            { // Keep the work that depends on this condition within the guarded path.
                bestKey = key; // Set the best key for later work on this path.
                best = j; // Update the best solution retained so far for the current search step.
            } // Rejoin the enclosing operation after handling this condition.
        } // Finish the current indexed update before advancing j.

        return best; // Return the best solution retained so far to the caller.
    } // End VectorNicheBest after resolving its result or failure path.

} // End the scope of the members that make up VectorNichePsoOptimizer.
