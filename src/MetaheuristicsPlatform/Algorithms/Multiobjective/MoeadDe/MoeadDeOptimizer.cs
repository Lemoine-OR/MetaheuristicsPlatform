using MetaheuristicsPlatform.Algorithms.Multiobjective.Advanced; // Bring the MetaheuristicsPlatform.Algorithms.Multiobjective.Advanced contracts into scope for this file.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Multiobjective.MoeadDe; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multiobjective.MoeadDe namespace.

/// <summary>Implements MOEA/D-DE for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous native multiobjective Pareto optimization</remarks>
public sealed class MoeadDeOptimizer : // Keep the state and operations for MoeadDeOptimizer together.
    IMultiobjectiveOptimizer<MoeadDeParameters> // Provide the IMultiobjectiveOptimizer<MoeadDeParameters> contract through this implementation.
{ // Keep the implementation and owned state for MoeadDeOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.MoeadDe, // Set the id for later work on this path.
            Name = "MOEA/D-DE", // Set the constructed object's name before using it.
            Acronym = "MOEA/D-DE", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Evolutionary, // Classify the algorithm by its use of evolutionary search mechanisms.
            Mechanisms = MetaheuristicMechanism.Adaptive, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = new[] { MoeadDeReferences.LiZhang2009 } // Set the constructed object's references before using it.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
    /// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
    /// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
    /// <returns>The recorded optimization outcome.</returns>
    public MultiobjectiveOptimizationResult Optimize( // Runs this optimizer for the supplied problem and algorithm configuration.
        IContinuousMultiobjectiveOptimizationProblem problem, // Problem that supplies the objective and any domain-specific constraints.
        MoeadDeParameters parameters, // Algorithm-specific configuration for this run.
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
        int n = parameters.PopulationSize; // Keep the n local to the operation that uses it below.
        int d = problem.SearchSpace.Dimension; // Keep the d local to the operation that uses it below.

        List<MoCandidate> population = // Compute the parent population once for the operations that follow.
            MultiobjectiveToolkit.Initialize( // Compute the parent population using the operation and inputs below.
                problem, // Provide the objective and representation used to prepare the algorithm state.
                n, // Supply n as input 2 to Initialize.
                random, // Use the caller's random stream when building the requested state or component.
                ref evaluations); // Use the objective-evaluation count when building the requested state or component.

        double[][] weights = // Compute the configured weight data once for the operations that follow.
            CreateWeights( // Compute the configured weight data using the operation and inputs below.
                n, // Carry the computed n into CreateWeights.
                problem.ObjectiveCount, // Use problem's objective count as an input to CreateWeights.
                random); // Continue sampling from the stream supplied by the caller.

        int[][] neighborhoods = // Keep the neighborhoods local to the operation that uses it below.
            CreateNeighborhoods( // Compute neighborhoods from the inputs supplied in the following call.
                weights, // Use the configured weight data when building the requested state or component.
                parameters.NeighborhoodSize); // Use the configured neighborhood size for this operation.

        double[] ideal = // Keep the ideal local to the operation that uses it below.
            MultiobjectiveAdvancedToolkit.IdealPoint( // Compute ideal from the inputs supplied in the following call.
                population, // Pass the parent population to IdealPoint.
                problem.ObjectiveSenses); // Compare each objective in the direction specified by the problem.

        int[] allIndices = // Keep the all indices local to the operation that uses it below.
            Enumerable.Range(0, n) // Use the result of ToArray as the all indices for subsequent work.
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        for (int generation = 0; // Index this pass using the configured generation limit as its boundary.
             generation < parameters.MaximumGenerations; // Keep this pass within the range ending at parameters.MaximumGenerations.
             generation++) // Advance the current generation index after accounting for the current item.
        { // Process the current item selected by the generation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            for (int subproblem = 0; // Process the indexed range using subproblem to select the current entry.
                 subproblem < n; // Keep this pass within the range ending at n.
                 subproblem++) // Advance the traversal index only after processing the current entry.
            { // Process the current item selected by the subproblem index.
                int[] pool = // Keep the pool local to the operation that uses it below.
                    random.NextDouble() < // Resolve pool using the condition that selects the appropriate value.
                    parameters.NeighborhoodMatingProbability // Use this value on the right side of the range comparison.
                        ? neighborhoods[subproblem] // Use this value when the preceding condition holds.
                        : allIndices; // Use this alternative when the preceding condition fails.

                int first = // Keep the first local to the operation that uses it below.
                    pool[ // Provide the initial value for the first.
                        random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                            pool.Length)]; // Set the exclusive upper endpoint of the integer draw.

                int second = // Keep the second local to the operation that uses it below.
                    pool[ // Provide the initial value for the second.
                        random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                            pool.Length)]; // Set the exclusive upper endpoint of the integer draw.

                while (second == first) // Recheck the continuation condition before performing another pass.
                    second = // Refresh the second from the selected indexed value.
                        pool[ // Read the selected indexed value into the second.
                            random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                                pool.Length)]; // Set the exclusive upper endpoint of the integer draw.

                double[] child = // Keep the child local to the operation that uses it below.
                    (double[])population[subproblem].Position.Clone(); // Provide the initial value for the child.

                int forced = // Keep the forced local to the operation that uses it below.
                    random.NextInt32(d); // Draw an integer from the current random source.

                for (int coordinate = 0; // Walk the decision coordinates in representation order.
                     coordinate < d; // Keep this pass within the range ending at d.
                     coordinate++) // Advance the traversal index only after processing the current entry.
                { // Process the current item selected by the coordinate index.
                    if (coordinate == forced || // Take this branch when any of the stated alternatives holds.
                        random.NextDouble() < // Draw the stochastic input from the current random source.
                        parameters.CrossoverProbability) // Use this value on the right side of the range comparison.
                        child[coordinate] = // Store this step's value in the selected entry of child.
                            population[subproblem].Position[coordinate] + // Include this value in the accumulated sum.
                            parameters.DifferentialWeight * // Use this value as a factor in the product.
                            ( // Use this value as a factor in the product.
                                population[first].Position[coordinate] - // Use this value as the starting value of the difference.
                                population[second].Position[coordinate]); // Subtract this value from the first term.
                } // Finish the current indexed update before advancing coordinate.

                problem.SearchSpace.Clamp(child); // Project the offspring coordinates back into the allowed representation.

                MoCandidate candidate = // Compute the candidate solution once for the operations that follow.
                    MultiobjectiveToolkit.Evaluate( // Compute the candidate solution using the operation and inputs below.
                        problem, // Supply the problem definition to the evaluation operation.
                        child, // Supply child as input 2 to Evaluate.
                        ref evaluations); // Supply the objective-evaluation count to the evaluation operation.

                for (int objective = 0; // Process the indexed range using objective to select the current entry.
                     objective < ideal.Length; // Keep this pass within the range ending at ideal.Length.
                     objective++) // Advance the objective value after accounting for the current item.
                    ideal[objective] = // Store this step's value in the selected entry of ideal.
                        Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                            ideal[objective], // Use this as the first value in the min comparison.
                            MultiobjectiveToolkit.Normalize( // Compare against this second value before choosing the min.
                                candidate.Objectives[objective], // Pass the selected entry from candidate.Objectives to Normalize.
                                problem.ObjectiveSenses[objective])); // Pass the selected entry from problem.ObjectiveSenses to Normalize.

                int replacements = 0; // Keep the replacements local to the operation that uses it below.

                foreach (int neighbor in neighborhoods[subproblem]) // Process each neighbor from the supplied sequence.
                { // Handle the current neighbor from the input sequence.
                    if (replacements >= // Enter this case when the value reaches the upper side of the comparison boundary.
                        parameters.MaximumReplacements) // Use this value on the right side of the range comparison.
                        break; // End the current traversal once this branch establishes its outcome.

                    double candidateValue = // Keep the candidate value local to the operation that uses it below.
                        MultiobjectiveToolkit.Tchebycheff( // Compute candidate value from the inputs supplied in the following call.
                            candidate.Objectives, // Use candidate's objectives as an input to Tchebycheff.
                            weights[neighbor], // Pass the selected entry from weights to Tchebycheff.
                            ideal, // Supply ideal as input 3 to Tchebycheff.
                            problem.ObjectiveSenses); // Compare each objective in the direction specified by the problem.

                    double currentValue = // Keep the current value local to the operation that uses it below.
                        MultiobjectiveToolkit.Tchebycheff( // Compute current value from the inputs supplied in the following call.
                            population[neighbor].Objectives, // Read the objectives value for Tchebycheff.
                            weights[neighbor], // Pass the selected entry from weights to Tchebycheff.
                            ideal, // Supply ideal as input 3 to Tchebycheff.
                            problem.ObjectiveSenses); // Compare each objective in the direction specified by the problem.

                    if (candidateValue <= currentValue) // Enter this case when the value reaches the lower side of the comparison boundary.
                    { // Keep the work that depends on this condition within the guarded path.
                        population[neighbor] = // Write the indexed entry from the parent population into its indexed slot.
                            MultiobjectiveToolkit.Clone( // Capture a copy for use independently of subsequent updates.
                                candidate); // Pass the candidate solution to Clone.

                        replacements++; // Advance the replacements after processing the current value.
                    } // Rejoin the enclosing operation after handling this condition.
                } // Finish the current neighbor before advancing the sequence.
            } // Finish the current indexed update before advancing subproblem.
        } // Finish the current indexed update before advancing generation.

        return new MultiobjectiveOptimizationResult( // Package this path's result using MultiobjectiveOptimizationResult.
            MultiobjectiveToolkit.ResultFront( // Use the value computed by ResultFront as an input to MultiobjectiveOptimizationResult.
                population, // Pass the parent population to ResultFront.
                problem.ObjectiveSenses), // Use problem's objective senses as an input to ResultFront.
            evaluations, // Pass the objective-evaluation count to MultiobjectiveOptimizationResult.
            parameters.MaximumGenerations, // Pass the configured generation limit to MultiobjectiveOptimizationResult.
            seed); // Pass the seed controlling the stochastic sequence to MultiobjectiveOptimizationResult.
    } // End the run after its result or stopping path has been resolved.

    private static double[][] CreateWeights( // Construct the weights consumed by the caller.
        int count, // Receive the count through the int contract.
        int objectives, // Use the objective coordinates supplied by the caller.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Prepare the inputs and configuration assembled by CreateWeights.
        double[][] weights = // Allocate storage for the configured weight data before filling its entries.
            new double[count][]; // Allocate the array that will hold the configured weight data.

        for (int i = 0; i < count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            if (objectives == 2) // Apply the case that requires these values to match.
            { // Keep the work that requires this condition separate from its alternative.
                double first = // Keep the first local to the operation that uses it below.
                    i / // Use this value as the numerator.
                    (double)Math.Max( // Use this denominator to scale the numerator.
                        count - 1, // Use this as the first value in the max comparison.
                        1); // Compare against this second value before choosing the max.

                weights[i] = // Write the indexed entry from the configured weight data into its indexed slot.
                    new[] // Build the sequence from the typed elements supplied below.
                    { // List the values in the order expected by the receiving operation.
                        first, // Set entry 0 in the ordered data supplied by this initializer.
                        1.0 - first // Set entry 1 in the ordered data supplied by this initializer.
                    }; // Complete the initialized value before exposing it to subsequent work.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
                weights[i] = // Write the indexed entry from the configured weight data into its indexed slot.
                    MultiobjectiveAdvancedToolkit.RandomWeights( // Use the result of RandomWeights to refresh the selected buffer entry.
                        objectives, // Pass the objective coordinates to RandomWeights.
                        random); // Pass the caller's random stream to RandomWeights.
        } // Finish the current indexed update before advancing i.

        return weights; // Return the configured weight data to the caller.
    } // Finish construction before returning the requested component or value.

    private static int[][] CreateNeighborhoods( // Construct the neighborhoods consumed by the caller.
        double[][] weights, // Use the configured weight data supplied by the caller.
        int size) // Receive the size through the int contract.
    { // Prepare the inputs and configuration assembled by CreateNeighborhoods.
        int n = weights.Length; // Keep the n local to the operation that uses it below.
        int[][] result = new int[n][]; // Keep the result local to the operation that uses it below.

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            int index = i; // Keep the index local to the operation that uses it below.

            result[i] = // Store this step's value in the selected entry of result.
                Enumerable.Range(0, n) // Use the result of ToArray to refresh the selected buffer entry.
                    .OrderBy( // Apply the stated ordering key to the sequence.
                        other => // Supply a callback that the enclosing operation invokes with its current input.
                            DistanceSquared( // Supply the final input to DistanceSquared before using its outcome.
                                weights[index], // Use the indexed entry from the configured weight data as an input to the comparison.
                                weights[other])) // Use the indexed entry from the configured weight data as an input to the comparison.
                    .Take(size) // Restrict the sequence to the requested number of leading entries.
                    .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.
        } // Finish the current indexed update before advancing i.

        return result; // Pass the resulting result back to the caller.
    } // Finish construction before returning the requested component or value.

    private static double DistanceSquared( // Expose the result of distance squared through the double contract.
        ReadOnlySpan<double> first, // Receive the first through the ReadOnlySpan<double> contract.
        ReadOnlySpan<double> second) // Receive the second through the ReadOnlySpan<double> contract.
    { // Prepare the local state needed to produce the result of DistanceSquared.
        double sum = 0.0; // Initialize the running sum before accumulating contributions.

        for (int i = 0; i < first.Length; i++) // Visit each element of first in index order.
        { // Process the current item selected by the i index.
            double delta = first[i] - second[i]; // Keep the delta local to the operation that uses it below.
            sum += delta * delta; // Accumulate this contribution in the running sum.
        } // Finish the current indexed update before advancing i.

        return sum; // Return the running sum to the caller.
    } // End DistanceSquared after resolving its result or failure path.
} // End the scope of the members that make up MoeadDeOptimizer.
