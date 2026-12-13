using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multimodal; // Use the shared result contract for searches reporting multiple optima.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Multimodal.LocallyInformedPso; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multimodal.LocallyInformedPso namespace.

/// <summary>Implements Distance-Based Locally Informed Particle Swarm for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous multimodal optimization</remarks>
public sealed class LocallyInformedPsoOptimizer : // Keep the state and operations for LocallyInformedPsoOptimizer together.
    IMultimodalOptimizer<LocallyInformedPsoParameters> // Provide the IMultimodalOptimizer<LocallyInformedPsoParameters> contract through this implementation.
{ // Keep the implementation and owned state for LocallyInformedPsoOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.LocallyInformedPso, // Set the id for later work on this path.
            Name = "Distance-Based Locally Informed Particle Swarm", // Set the constructed object's name before using it.
            Acronym = "LIPS", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.SwarmIntelligence, // Classify the implementation as a swarm intelligence method.
            Mechanisms = MetaheuristicMechanism.Swarm | MetaheuristicMechanism.Adaptive, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
                new[] // Build the sequence from the typed elements supplied below.
                { // List the values in the order expected by the receiving operation.
                    LocallyInformedPsoOptimizerReferences.Primary // Set entry 0 in the ordered data supplied by this initializer.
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
    LocallyInformedPsoParameters parameters, // Algorithm-specific configuration for this run.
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
                LocallyInformedBest(swarm, i, parameters.NeighborhoodSize, problem.Sense, random); // Use the result of LocallyInformedBest as the leader position for subsequent work.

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

    private static double[] LocallyInformedBest( // Expose the result of locally informed best through the double[] contract.
        IReadOnlyList<MultimodalCandidate> swarm, // Receive the swarm through the IReadOnlyList<MultimodalCandidate> contract.
        int index, // Receive the index through the int contract.
        int neighborhoodSize, // Use the caller's neighborhood size to scope this operation.
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Prepare the local state needed to produce the result of LocallyInformedBest.
        int[] nearest = // Keep the nearest local to the operation that uses it below.
            MultimodalToolkit.NearestIndices( // Compute nearest from the inputs supplied in the following call.
                swarm, // Supply swarm as input 1 to NearestIndices.
                index, // Supply index as input 2 to NearestIndices.
                neighborhoodSize); // Use the current neighborhood size for NearestIndices.

        double[] informed = // Keep the informed local to the operation that uses it below.
            new double[ // Reserve the ordered storage for informed before its entries are used.
                swarm[index].Position.Length]; // Use this size when allocating the corresponding dimension of the array.

        double weightSum = 0.0; // Keep the weight sum local to the operation that uses it below.

        foreach (int neighbor in nearest) // Process each neighbor from the supplied sequence.
        { // Handle the current neighbor from the input sequence.
            double quality = // Keep the quality local to the operation that uses it below.
                1.0 / // Use this value as the numerator.
                (1.0 + // Use this denominator to scale the numerator.
                 Math.Abs( // Use the magnitude so the sign does not affect this quantity.
                     MultimodalToolkit.Key( // Use the value computed by Key as an input to Abs.
                         swarm[neighbor].PersonalBestObjective, // Read the personal best objective value for Key.
                         sense))); // Pass the objective direction to Key.

            double weight = // Keep the weight local to the operation that uses it below.
                quality * // Use the quality as a factor in the product.
                (0.5 + random.NextDouble()); // Use this value as a factor in the product.

            weightSum += weight; // Accumulate this contribution in the weight sum.

            for (int d = 0; d < informed.Length; d++) // Visit each element of informed in index order.
                informed[d] += // Accumulate the contribution in the selected entry of informed.
                    weight * // Use the configured weight data in the multiplicative term.
                    swarm[neighbor].PersonalBest[d]; // Use this value as a factor in the product.
        } // Finish the current neighbor before advancing the sequence.

        if (weightSum <= 0.0) // Enter this case when the value reaches the lower side of the comparison boundary.
            return // Return the result of this expression to the caller.
                (double[])swarm[index].PersonalBest.Clone(); // Compute the value returned to the caller at this exit point.

        for (int d = 0; d < informed.Length; d++) // Visit each element of informed in index order.
            informed[d] /= weightSum; // Normalize the selected buffer entry by this divisor.

        return informed; // Pass the resulting informed back to the caller.
    } // End LocallyInformedBest after resolving its result or failure path.

} // End the scope of the members that make up LocallyInformedPsoOptimizer.
