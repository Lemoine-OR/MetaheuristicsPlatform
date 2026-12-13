using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Moead; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multiobjective.Moead namespace.
/// <summary>Implements MOEA/D for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous native multiobjective Pareto optimization</remarks>
public sealed class MoeadOptimizer : IMultiobjectiveOptimizer<MoeadParameters> // Provide the IMultiobjectiveOptimizer<MoeadParameters> contract through MoeadOptimizer.
{ // Keep the implementation and owned state for MoeadOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id = MetaheuristicAlgorithmIds.Moead, // Set the id for later work on this path.
        Name = "MOEA/D", // Set the constructed object's name before using it.
        Acronym = "MOEA/D", // Set the constructed object's acronym before using it.
        SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
        Families = MetaheuristicFamily.Evolutionary | MetaheuristicFamily.DecompositionBased, // Set the constructed object's families before using it.
        Mechanisms = MetaheuristicMechanism.Adaptive, // Set the constructed object's mechanisms before using it.
        SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
        IsStochastic = true, // Indicate that the algorithm consumes a random stream.
        References = new[] { MoeadReferences.ZhangLi2007 } // Set the constructed object's references before using it.
    }; // Complete the initialized value before exposing it to subsequent work.
    /// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
    /// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
    /// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
    /// <returns>The recorded optimization outcome.</returns>
    public MultiobjectiveOptimizationResult Optimize( // Runs this optimizer for the supplied problem and algorithm configuration.
        IContinuousMultiobjectiveOptimizationProblem problem, // Problem that supplies the objective and any domain-specific constraints.
        MoeadParameters parameters, // Algorithm-specific configuration for this run.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        parameters.Validate(); // Reject inconsistent search settings before using them.
        IRandomSource random = MultiobjectiveToolkit.CreateRandom(options, out ulong seed); // Compute the caller's random stream once for the operations that follow.
        int evaluations = 0; // Start local evaluation accounting before this operation makes any objective calls.
        int n = parameters.PopulationSize; // Keep the n local to the operation that uses it below.
        int m = problem.ObjectiveCount; // Keep the m local to the operation that uses it below.
        int d = problem.SearchSpace.Dimension; // Keep the d local to the operation that uses it below.
        List<MoCandidate> population = MultiobjectiveToolkit.Initialize(problem, n, random, ref evaluations); // Compute the parent population once for the operations that follow.
        double[][] weights = CreateWeights(n, m, random); // Compute the configured weight data once for the operations that follow.
        int[][] neighborhoods = CreateNeighborhoods(weights, parameters.NeighborhoodSize); // Keep the neighborhoods local to the operation that uses it below.
        double[] ideal = Enumerable.Repeat(double.PositiveInfinity, m).ToArray(); // Keep the ideal local to the operation that uses it below.
        UpdateIdeal(population, ideal, problem.ObjectiveSenses); // Apply the change through UpdateIdeal before the following search work.
        for (int generation = 0; generation < parameters.MaximumGenerations; generation++) // Index this pass using the configured generation limit as its boundary.
        { // Process the current item selected by the generation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.
            for (int i = 0; i < n; i++) // Process all n indexed items in order.
            { // Process the current item selected by the i index.
                int[] neighbors = neighborhoods[i]; // Keep the neighbors local to the operation that uses it below.
                int r1 = neighbors[random.NextInt32(neighbors.Length)]; // Keep the r1 local to the operation that uses it below.
                int r2 = neighbors[random.NextInt32(neighbors.Length)]; // Keep the r2 local to the operation that uses it below.
                while (r2 == r1) r2 = neighbors[random.NextInt32(neighbors.Length)]; // Recheck the continuation condition before performing another pass.
                int r3 = neighbors[random.NextInt32(neighbors.Length)]; // Keep the r3 local to the operation that uses it below.
                while (r3 == r1 || r3 == r2) r3 = neighbors[random.NextInt32(neighbors.Length)]; // Recheck the continuation condition before performing another pass.
                double[] child = (double[])population[r1].Position.Clone(); // Keep the child local to the operation that uses it below.
                int forced = random.NextInt32(d); // Keep the forced local to the operation that uses it below.
                for (int coordinate = 0; coordinate < d; coordinate++) // Walk the decision coordinates in representation order.
                    if (coordinate == forced || random.NextDouble() < parameters.CrossoverProbability) // Take this branch when any of the stated alternatives holds.
                        child[coordinate] = // Store this step's value in the selected entry of child.
                            population[r1].Position[coordinate] + // Include this value in the accumulated sum.
                            parameters.DifferentialWeight * // Use this value as a factor in the product.
                            (population[r2].Position[coordinate] - population[r3].Position[coordinate]); // Use this value as a factor in the product.
                problem.SearchSpace.Clamp(child); // Project the offspring coordinates back into the allowed representation.
                MoCandidate candidate = MultiobjectiveToolkit.Evaluate(problem, child, ref evaluations); // Compute the candidate solution once for the operations that follow.
                UpdateIdeal(new[] { candidate }, ideal, problem.ObjectiveSenses); // Apply the change through UpdateIdeal before the following search work.
                foreach (int neighbor in neighbors) // Process each neighbor from the supplied sequence.
                    if (MultiobjectiveToolkit.Tchebycheff(candidate.Objectives, weights[neighbor], ideal, problem.ObjectiveSenses) <= // Enter this case when the value reaches the lower side of the comparison boundary.
                        MultiobjectiveToolkit.Tchebycheff(population[neighbor].Objectives, weights[neighbor], ideal, problem.ObjectiveSenses)) // Use this value on the right side of the range comparison.
                        population[neighbor] = MultiobjectiveToolkit.Clone(candidate); // Write the indexed entry from the parent population into its indexed slot.
            } // Finish the current indexed update before advancing i.
        } // Finish the current indexed update before advancing generation.
        return new MultiobjectiveOptimizationResult( // Package this path's result using MultiobjectiveOptimizationResult.
            MultiobjectiveToolkit.ResultFront(population, problem.ObjectiveSenses), // Use the value computed by ResultFront as an input to MultiobjectiveOptimizationResult.
            evaluations, parameters.MaximumGenerations, seed); // Pass the objective-evaluation count to MultiobjectiveOptimizationResult.
    } // End the run after its result or stopping path has been resolved.
    private static double[][] CreateWeights(int n, int m, IRandomSource random) // Construct the weights consumed by the caller.
    { // Prepare the inputs and configuration assembled by CreateWeights.
        double[][] weights = new double[n][]; // Allocate storage for the configured weight data before filling its entries.
        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            weights[i] = new double[m]; // Write the indexed entry from the configured weight data into its indexed slot.
            if (m == 2) // Apply the case that requires these values to match.
            { // Keep the work that requires this condition separate from its alternative.
                weights[i][0] = i / (double)(n - 1); // Write the indexed entry from the indexed entry from the configured weight data into its indexed slot.
                weights[i][1] = 1.0 - weights[i][0]; // Write the indexed entry from the indexed entry from the configured weight data into its indexed slot.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                double sum = 0.0; // Initialize the running sum before accumulating contributions.
                for (int j = 0; j < m; j++) // Process the indexed range using j to select the current entry.
                { // Process the current item selected by the j index.
                    weights[i][j] = -Math.Log(Math.Max(random.NextDouble(), double.Epsilon)); // Write the indexed entry from the indexed entry from the configured weight data into its indexed slot.
                    sum += weights[i][j]; // Accumulate this contribution in the running sum.
                } // Finish the current indexed update before advancing j.
                for (int j = 0; j < m; j++) weights[i][j] /= sum; // Process the indexed range using j to select the current entry.
            } // Finish the alternative path before continuing.
        } // Finish the current indexed update before advancing i.
        return weights; // Return the configured weight data to the caller.
    } // Finish construction before returning the requested component or value.
    private static int[][] CreateNeighborhoods(double[][] weights, int size) // Construct the neighborhoods consumed by the caller.
    { // Prepare the inputs and configuration assembled by CreateNeighborhoods.
        int n = weights.Length; // Keep the n local to the operation that uses it below.
        int[][] result = new int[n][]; // Keep the result local to the operation that uses it below.
        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            int index = i; // Keep the index local to the operation that uses it below.
            result[i] = Enumerable.Range(0, n) // Store this step's value in the selected entry of result.
                .OrderBy(j => SquaredDistance(weights[index], weights[j])) // Apply the stated ordering key to the sequence.
                .Take(size) // Restrict the sequence to the requested number of leading entries.
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.
        } // Finish the current indexed update before advancing i.
        return result; // Pass the resulting result back to the caller.
    } // Finish construction before returning the requested component or value.
    private static double SquaredDistance(double[] first, double[] second) // Expose the result of squared distance through the double contract.
    { // Prepare the local state needed to produce the result of SquaredDistance.
        double sum = 0.0; // Initialize the running sum before accumulating contributions.
        for (int i = 0; i < first.Length; i++) // Visit each element of first in index order.
        { // Process the current item selected by the i index.
            double delta = first[i] - second[i]; // Keep the delta local to the operation that uses it below.
            sum += delta * delta; // Accumulate this contribution in the running sum.
        } // Finish the current indexed update before advancing i.
        return sum; // Return the running sum to the caller.
    } // End SquaredDistance after resolving its result or failure path.
    private static void UpdateIdeal( // Apply the next ideal update within this operation.
        IEnumerable<MoCandidate> candidates, // Receive the candidates through the IEnumerable<MoCandidate> contract.
        double[] ideal, // Receive the ideal through the double[] contract.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Keep the intermediate state for UpdateIdeal local to this update.
        foreach (MoCandidate candidate in candidates) // Process each candidate from the supplied sequence.
            for (int objective = 0; objective < ideal.Length; objective++) // Visit each element of ideal in index order.
                ideal[objective] = Math.Min( // Store this step's value in the selected entry of ideal.
                    ideal[objective], // Use this as the first value in the min comparison.
                    MultiobjectiveToolkit.Normalize(candidate.Objectives[objective], senses[objective])); // Compare against this second value before choosing the min.
    } // Finish the update before the next search step observes the resulting state.
} // End the scope of the members that make up MoeadOptimizer.
