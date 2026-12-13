using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.

namespace MetaheuristicsPlatform.Multimodal; // Keep the following types in the MetaheuristicsPlatform.Multimodal namespace.

/// <summary>Evaluates a bounded candidate during a search for distinct optima.</summary>
/// <param name="solution">Solution passed to the operation.</param>
/// <returns>The objective value of the candidate.</returns>
public delegate double ContinuousMultimodalEvaluator( // Declare the input and result contract for ContinuousMultimodalEvaluator callbacks.
    ReadOnlySpan<double> solution); // Solution passed to the operation.

/// <summary>Supplies objective evaluation and bounds for a search that retains distinct optima.</summary>
public interface IContinuousMultimodalOptimizationProblem // Supplies objective evaluation and bounds for a search that retains distinct optima.
{ // Keep the implementation and owned state for IContinuousMultimodalOptimizationProblem within this type.
    /// <summary>Domain and coordinate dimensions of the problem.</summary>
    IBoundedContinuousSearchSpace SearchSpace { get; } // Domain and coordinate dimensions of the problem.
    /// <summary>Direction in which objective values are compared.</summary>
    OptimizationSense Sense { get; } // Direction in which objective values are compared.
    /// <summary>Evaluates the supplied solution using the configured objective or evaluator.</summary>
    /// <param name="solution">Solution passed to the operation.</param>
    /// <returns>The result of evaluating the solution.</returns>
    double Evaluate(ReadOnlySpan<double> solution); // Evaluates the supplied solution using the configured objective or evaluator.
} // End the scope of the members that make up IContinuousMultimodalOptimizationProblem.

/// <summary>Wraps a continuous bounded objective for multimodal optimization.</summary>
public sealed class ContinuousMultimodalOptimizationProblem : // Keep the state and operations for ContinuousMultimodalOptimizationProblem together.
    IContinuousMultimodalOptimizationProblem // Provide the IContinuousMultimodalOptimizationProblem contract through this implementation.
{ // Keep the implementation and owned state for ContinuousMultimodalOptimizationProblem within this type.
    private readonly ContinuousMultimodalEvaluator _evaluator; // Keep the evaluator as state owned by this type.

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="searchSpace">Bounds and dimensionality of the continuous decision space.</param>
    /// <param name="sense">Direction in which objective values are compared.</param>
    /// <param name="evaluator">Component that computes the problem objective.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public ContinuousMultimodalOptimizationProblem( // Initializes the component with the supplied settings.
        IBoundedContinuousSearchSpace searchSpace, // Bounds and dimensionality of the continuous decision space.
        OptimizationSense sense, // Direction in which objective values are compared.
        ContinuousMultimodalEvaluator evaluator) // Component that computes the problem objective.
    { // Establish the initial state of ContinuousMultimodalOptimizationProblem.
        ArgumentNullException.ThrowIfNull(searchSpace); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(evaluator); // Require the delegate that evaluates candidate quality.
        SearchSpace = searchSpace; // Set the search space for later work on this path.
        Sense = sense; // Set the sense for later work on this path.
        _evaluator = evaluator; // Set the evaluator for later work on this path.
    } // Complete ContinuousMultimodalOptimizationProblem construction after its initialization steps.

    /// <summary>Domain and coordinate dimensions of the problem.</summary>
    public IBoundedContinuousSearchSpace SearchSpace { get; } // Domain and coordinate dimensions of the problem.
    /// <summary>Direction in which objective values are compared.</summary>
    public OptimizationSense Sense { get; } // Direction in which objective values are compared.

    /// <summary>Evaluates the supplied solution using the configured objective or evaluator.</summary>
    /// <param name="solution">Solution passed to the operation.</param>
    /// <returns>The result of evaluating the solution.</returns>
    public double Evaluate(ReadOnlySpan<double> solution) // Evaluates the supplied solution using the configured objective or evaluator.
    { // Keep the evaluation state and temporary results scoped to this call.
        if (solution.Length != SearchSpace.Dimension) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Solution dimension does not match the search space.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(solution)); // Use the value computed by nameof as an input to ArgumentException.

        double value = _evaluator(solution); // Keep the value local to the operation that uses it below.

        if (!double.IsFinite(value)) // Guard against NaN or infinite values before subsequent numerical work.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Multimodal objective evaluation must be finite."); // Supply this fixed value at argument 1 of InvalidOperationException.

        return value; // Pass the resulting value back to the caller.
    } // Finish this evaluation path before returning control to the caller.
} // End the scope of the members that make up ContinuousMultimodalOptimizationProblem.

/// <summary>Pairs a candidate solution with its objective value in a multimodal result.</summary>
public sealed class MultimodalPoint // Pairs a candidate solution with its objective value in a multimodal result.
{ // Keep the implementation and owned state for MultimodalPoint within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="solution">Solution represented by this entry.</param>
    /// <param name="objective">Objective value associated with the solution.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public MultimodalPoint(double[] solution, double objective) // Initializes the component with the supplied settings.
    { // Establish the initial state of MultimodalPoint.
        ArgumentNullException.ThrowIfNull(solution); // Apply the ThrowIfNull guard before using the current inputs.
        Solution = (double[])solution.Clone(); // Set the solution for later work on this path.
        Objective = objective; // Set the objective for later work on this path.
    } // Complete MultimodalPoint construction after its initialization steps.

    /// <summary>Solution represented by this entry.</summary>
    public double[] Solution { get; } // Solution represented by this entry.
    /// <summary>Objective value associated with this entry.</summary>
    public double Objective { get; } // Objective value associated with this entry.
} // End the scope of the members that make up MultimodalPoint.

/// <summary>Stores the optima and run accounting produced by a multimodal search.</summary>
public sealed class MultimodalOptimizationResult // Stores the optima and run accounting produced by a multimodal search.
{ // Keep the implementation and owned state for MultimodalOptimizationResult within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="optima">Collection of distinct optima found by the search.</param>
    /// <param name="evaluations">Number of objective evaluations recorded by the run.</param>
    /// <param name="iterations">Number of completed iterations recorded by the run.</param>
    /// <param name="seed">Random seed recorded for the run.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public MultimodalOptimizationResult( // Initializes the component with the supplied settings.
        IReadOnlyList<MultimodalPoint> optima, // Collection of distinct optima found by the search.
        int evaluations, // Number of objective evaluations recorded by the run.
        int iterations, // Number of completed iterations recorded by the run.
        ulong seed) // Random seed recorded for the run.
    { // Establish the initial state of MultimodalOptimizationResult.
        ArgumentNullException.ThrowIfNull(optima); // Apply the ThrowIfNull guard before using the current inputs.
        Optima = optima; // Set the optima for later work on this path.
        Evaluations = evaluations; // Set the evaluations for later work on this path.
        Iterations = iterations; // Set the iterations for later work on this path.
        Seed = seed; // Set the seed for later work on this path.
    } // Complete MultimodalOptimizationResult construction after its initialization steps.

    /// <summary>Distinct optima reported by the search.</summary>
    public IReadOnlyList<MultimodalPoint> Optima { get; } // Distinct optima reported by the search.
    /// <summary>Number of objective evaluations recorded by the run.</summary>
    public int Evaluations { get; } // Number of objective evaluations recorded by the run.
    /// <summary>Number of iterations recorded by the run.</summary>
    public int Iterations { get; } // Number of iterations recorded by the run.
    /// <summary>Random seed recorded for the run.</summary>
    public ulong Seed { get; } // Random seed recorded for the run.
} // End the scope of the members that make up MultimodalOptimizationResult.

/// <summary>Defines the execution contract for a multimodal optimizer.</summary>
/// <typeparam name="TParameters">Algorithm-specific settings used by the optimizer.</typeparam>
public interface IMultimodalOptimizer<in TParameters> // Define the contract that implementations of IMultimodalOptimizer must supply.
    where TParameters : IMetaheuristicParameters // Require TParameters to satisfy the operations used by this generic implementation.
{ // Keep the implementation and owned state for IMultimodalOptimizer within this type.
    /// <summary>Runs the optimizer for the supplied problem or domain.</summary>
    /// <param name="problem">Bounded objective used to search for distinct optima.</param>
    /// <param name="parameters">Algorithm-specific settings for this run.</param>
    /// <param name="options">Optional common run settings, including the seed where applicable.</param>
    /// <param name="cancellationToken">Token used to observe cancellation during the run.</param>
    /// <returns>The result, including the outcome recorded by the implementation.</returns>
    MultimodalOptimizationResult Optimize( // Runs the optimizer for the supplied problem or domain.
        IContinuousMultimodalOptimizationProblem problem, // Bounded objective used to search for distinct optima.
        TParameters parameters, // Algorithm-specific settings for this run.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        CancellationToken cancellationToken = default); // Token used to observe cancellation during the run.
} // End the scope of the members that make up IMultimodalOptimizer.

internal sealed class MultimodalCandidate // Keep the state and operations for MultimodalCandidate together.
{ // Keep the implementation and owned state for MultimodalCandidate within this type.
    public MultimodalCandidate(double[] position, double objective) // Initialize a MultimodalCandidate with the state supplied by its caller.
    { // Establish the initial state of MultimodalCandidate.
        Position = position; // Set the position for later work on this path.
        Objective = objective; // Set the objective for later work on this path.
        PersonalBest = (double[])position.Clone(); // Set the personal best for later work on this path.
        PersonalBestObjective = objective; // Set the personal best objective for later work on this path.
        Velocity = new double[position.Length]; // Set the velocity for later work on this path.
    } // Complete MultimodalCandidate construction after its initialization steps.

    public double[] Position { get; } // Expose the position through this member.
    public double Objective { get; set; } // Expose the objective through this member.
    public double[] PersonalBest { get; } // Expose the personal best through this member.
    public double PersonalBestObjective { get; set; } // Expose the personal best objective through this member.
    public double[] Velocity { get; } // Expose the velocity through this member.
    public double Score { get; set; } // Expose the score through this member.
    public bool Cleared { get; set; } // Expose the cleared through this member.
} // End the scope of the members that make up MultimodalCandidate.

internal static class MultimodalToolkit // Keep the state and operations for MultimodalToolkit together.
{ // Keep the implementation and owned state for MultimodalToolkit within this type.
    public static IRandomSource CreateRandom( // Construct the random consumed by the caller.
        OptimizationOptions? options, // Use the configured execution controls supplied by the caller.
        out ulong seed) // Use the seed controlling the stochastic sequence supplied by the caller.
    { // Prepare the inputs and configuration assembled by CreateRandom.
        options ??= new OptimizationOptions(); // Store the updated value for later work in this operation.
        options.Validate(); // Check the preconditions enforced by Validate before continuing.
        seed = options.Seed; // Update the seed controlling the stochastic sequence for the current search step.
        return options.RandomSourceFactory.Create(seed); // Return the result produced by Create directly to the caller.
    } // Finish construction before returning the requested component or value.

    public static double Key( // Expose the result of key through the double contract.
        double objective, // Use the objective value supplied by the caller.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of Key.
        return sense == OptimizationSense.Minimize // Choose the caller-visible result according to the condition below.
            ? objective // Use this value when the preceding condition holds.
            : -objective; // Use this alternative when the preceding condition fails.
    } // End Key after resolving its result or failure path.

    public static bool Better( // Expose the result of better through the bool contract.
        double left, // Receive the left through the double contract.
        double right, // Receive the right through the double contract.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of Better.
        return Key(left, sense) < Key(right, sense); // Use the comparison outcome as the method's result.
    } // End Better after resolving its result or failure path.

    public static MultimodalCandidate Evaluate( // Compute the objective or decision for the state supplied by the caller.
        IContinuousMultimodalOptimizationProblem problem, // Use the problem definition supplied by the caller.
        double[] position, // Receive the position through the double[] contract.
        ref int evaluations) // Allow this operation to update the objective-evaluation count in the caller.
    { // Keep the evaluation state and temporary results scoped to this call.
        double objective = problem.Evaluate(position); // Compute the objective value once for the operations that follow.
        evaluations++; // Advance the objective-evaluation count after accounting for the current item.
        return new MultimodalCandidate(position, objective); // Package this path's result using MultimodalCandidate.
    } // Finish this evaluation path before returning control to the caller.

    public static List<MultimodalCandidate> Initialize( // Expose the result of initialize through the List<MultimodalCandidate> contract.
        IContinuousMultimodalOptimizationProblem problem, // Use the problem definition supplied by the caller.
        int size, // Receive the size through the int contract.
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        ref int evaluations) // Allow this operation to update the objective-evaluation count in the caller.
    { // Prepare the state consumed by the first search update.
        List<MultimodalCandidate> population = new(size); // Keep the population local to the operation that uses it below.

        for (int i = 0; i < size; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            double[] position = new double[problem.SearchSpace.Dimension]; // Keep the position local to the operation that uses it below.
            problem.SearchSpace.Sample(random, position); // Perform the sample operation before continuing with this path.
            population.Add(Evaluate(problem, position, ref evaluations)); // Retain the supplied entry in the destination collection.
        } // Finish the current indexed update before advancing i.

        return population; // Return the parent population to the caller.
    } // End initialization after setting up the initial search state.

    public static double Distance( // Expose the result of distance through the double contract.
        ReadOnlySpan<double> left, // Receive the left through the ReadOnlySpan<double> contract.
        ReadOnlySpan<double> right) // Receive the right through the ReadOnlySpan<double> contract.
    { // Prepare the local state needed to produce the result of Distance.
        double sum = 0.0; // Initialize the running sum before accumulating contributions.
        for (int i = 0; i < left.Length; i++) // Visit each element of left in index order.
        { // Process the current item selected by the i index.
            double delta = left[i] - right[i]; // Keep the delta local to the operation that uses it below.
            sum += delta * delta; // Accumulate this contribution in the running sum.
        } // Finish the current indexed update before advancing i.

        return Math.Sqrt(sum); // Return the result produced by Sqrt directly to the caller.
    } // End Distance after resolving its result or failure path.

    public static int ClosestIndex( // Expose the result of closest index through the int contract.
        IReadOnlyList<MultimodalCandidate> population, // Use the parent population supplied by the caller.
        ReadOnlySpan<double> position) // Receive the position through the ReadOnlySpan<double> contract.
    { // Prepare the local state needed to produce the result of ClosestIndex.
        int best = 0; // Initialize the best solution retained so far before accumulating contributions.
        double bestDistance = // Keep the best distance available while comparing subsequent candidates.
            Distance(population[0].Position, position); // Use the result of Distance as the best distance for subsequent work.

        for (int i = 1; i < population.Count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            double distance = // Compute the computed distance once for the operations that follow.
                Distance(population[i].Position, position); // Compute the computed distance using the operation and inputs below.

            if (distance < bestDistance) // Enter this case when the value reaches the lower side of the comparison boundary.
            { // Keep the work that depends on this condition within the guarded path.
                bestDistance = distance; // Set the best distance for later work on this path.
                best = i; // Update the best solution retained so far for the current search step.
            } // Rejoin the enclosing operation after handling this condition.
        } // Finish the current indexed update before advancing i.

        return best; // Return the best solution retained so far to the caller.
    } // End ClosestIndex after resolving its result or failure path.

    public static int[] NearestIndices( // Expose the result of nearest indices through the int[] contract.
        IReadOnlyList<MultimodalCandidate> population, // Use the parent population supplied by the caller.
        int targetIndex, // Use the target candidate index supplied by the caller.
        int count) // Receive the count through the int contract.
    { // Prepare the local state needed to produce the result of NearestIndices.
        return Enumerable.Range(0, population.Count) // Return the result produced by ToArray directly to the caller.
            .Where(index => index != targetIndex) // Keep only entries that satisfy the specified predicate.
            .OrderBy(index => // Apply the stated ordering key to the sequence.
                Distance( // Supply the final input to Distance before using its outcome.
                    population[targetIndex].Position, // Read the position value for Distance.
                    population[index].Position)) // Read the position value for Distance.
            .Take(Math.Min(count, population.Count - 1)) // Restrict the sequence to the requested number of leading entries.
            .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.
    } // End NearestIndices after resolving its result or failure path.

    public static double MedianNearestNeighborDistance( // Expose the result of median nearest neighbor distance through the double contract.
        IReadOnlyList<MultimodalCandidate> population) // Use the parent population supplied by the caller.
    { // Prepare the local state needed to produce the result of MedianNearestNeighborDistance.
        if (population.Count < 2) // Enter this case when the value reaches the lower side of the comparison boundary.
            return 0.0; // Report the fixed numeric outcome for this case.

        double[] nearest = new double[population.Count]; // Keep the nearest local to the operation that uses it below.

        for (int i = 0; i < population.Count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            double best = double.PositiveInfinity; // Keep the best available while comparing subsequent candidates.

            for (int j = 0; j < population.Count; j++) // Process the indexed range using j to select the current entry.
            { // Process the current item selected by the j index.
                if (i == j) // Apply the case that requires these values to match.
                    continue; // Leave this entry out of the remaining work for the current pass.

                best = Math.Min( // Update the best solution retained so far for the current search step.
                    best, // Pass the best solution retained so far to Min.
                    Distance( // Compare against this second value before choosing the min.
                        population[i].Position, // Read the position value for Distance.
                        population[j].Position)); // Read the position value for Distance.
            } // Finish the current indexed update before advancing j.

            nearest[i] = best; // Store this step's value in the selected entry of nearest.
        } // Finish the current indexed update before advancing i.

        Array.Sort(nearest); // Order the supplied entries before the next selection or lookup.
        return nearest[nearest.Length / 2]; // Return the result of this expression to the caller.
    } // End MedianNearestNeighborDistance after resolving its result or failure path.

    public static double[] SbxChild( // Expose the result of sbx child through the double[] contract.
        ReadOnlySpan<double> first, // Receive the first through the ReadOnlySpan<double> contract.
        ReadOnlySpan<double> second, // Receive the second through the ReadOnlySpan<double> contract.
        IBoundedContinuousSearchSpace space, // Receive the space through the IBoundedContinuousSearchSpace contract.
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        double crossoverProbability, // Receive the crossover probability through the double contract.
        double distributionIndex) // Use the caller's distribution index to scope this operation.
    { // Prepare the local state needed to produce the result of SbxChild.
        double[] child = first.ToArray(); // Keep the child local to the operation that uses it below.

        if (random.NextDouble() > crossoverProbability) // Enter this case when the value reaches the upper side of the comparison boundary.
            return child; // Pass the resulting child back to the caller.

        ReadOnlySpan<double> lower = space.LowerBounds; // Keep the lower local to the operation that uses it below.
        ReadOnlySpan<double> upper = space.UpperBounds; // Keep the upper local to the operation that uses it below.

        for (int i = 0; i < child.Length; i++) // Visit each element of child in index order.
        { // Process the current item selected by the i index.
            if (random.NextDouble() > 0.5) // Enter this case when the value reaches the upper side of the comparison boundary.
                continue; // Leave this entry out of the remaining work for the current pass.

            double u = random.NextDouble(); // Keep the u local to the operation that uses it below.
            double beta = // Keep the beta local to the operation that uses it below.
                u <= 0.5 // Resolve beta using the condition that selects the appropriate value.
                    ? Math.Pow( // Use this value when the preceding condition holds.
                        2.0 * u, // Use the scaled result as input 1 to Pow.
                        1.0 / (distributionIndex + 1.0)) // Use the normalized result as input 2 to Pow.
                    : Math.Pow( // Use this alternative when the preceding condition fails.
                        1.0 / (2.0 * (1.0 - u)), // Use the normalized result as input 1 to Pow.
                        1.0 / (distributionIndex + 1.0)); // Use the normalized result as input 2 to Pow.

            child[i] = // Store this step's value in the selected entry of child.
                Math.Clamp( // Project the value into the lower and upper limits supplied below.
                    0.5 * // Project this proposed value into the permitted interval.
                    ((1.0 + beta) * first[i] + // Use this value as a factor in the product.
                     (1.0 - beta) * second[i]), // Add this contribution to the preceding terms.
                    lower[i], // Supply the smallest value admitted by the projection.
                    upper[i]); // Supply the largest value admitted by the projection.
        } // Finish the current indexed update before advancing i.

        return child; // Pass the resulting child back to the caller.
    } // End SbxChild after resolving its result or failure path.

    public static void PolynomialMutate( // Perform polynomial mutate using the supplied inputs.
        Span<double> position, // Receive the position through the Span<double> contract.
        IBoundedContinuousSearchSpace space, // Receive the space through the IBoundedContinuousSearchSpace contract.
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        double probability, // Receive the probability through the double contract.
        double distributionIndex) // Use the caller's distribution index to scope this operation.
    { // Limit intermediate state for PolynomialMutate to the current operation.
        ReadOnlySpan<double> lower = space.LowerBounds; // Keep the lower local to the operation that uses it below.
        ReadOnlySpan<double> upper = space.UpperBounds; // Keep the upper local to the operation that uses it below.

        for (int i = 0; i < position.Length; i++) // Visit each element of position in index order.
        { // Process the current item selected by the i index.
            if (random.NextDouble() > probability) // Enter this case when the value reaches the upper side of the comparison boundary.
                continue; // Leave this entry out of the remaining work for the current pass.

            double width = upper[i] - lower[i]; // Keep the width local to the operation that uses it below.
            if (width <= 0.0) // Enter this case when the value reaches the lower side of the comparison boundary.
                continue; // Leave this entry out of the remaining work for the current pass.

            double u = random.NextDouble(); // Keep the u local to the operation that uses it below.
            double delta = // Keep the delta local to the operation that uses it below.
                u < 0.5 // Resolve delta using the condition that selects the appropriate value.
                    ? Math.Pow( // Use this value when the preceding condition holds.
                        2.0 * u, // Use the scaled result as input 1 to Pow.
                        1.0 / (distributionIndex + 1.0)) - 1.0 // Use the normalized result as input 2 to Pow.
                    : 1.0 - // Use this alternative when the preceding condition fails.
                      Math.Pow( // Apply the specified exponent to the supplied base.
                        2.0 * (1.0 - u), // Use the scaled result as input 1 to Pow.
                        1.0 / (distributionIndex + 1.0)); // Use the normalized result as input 2 to Pow.

            position[i] = // Store this step's value in the selected entry of position.
                Math.Clamp( // Project the value into the lower and upper limits supplied below.
                    position[i] + delta * width, // Project this proposed value into the permitted interval.
                    lower[i], // Supply the smallest value admitted by the projection.
                    upper[i]); // Supply the largest value admitted by the projection.
        } // Finish the current indexed update before advancing i.
    } // Return control to the caller after PolynomialMutate completes.

    public static double[] DifferentialTrial( // Expose the result of differential trial through the double[] contract.
        IReadOnlyList<MultimodalCandidate> population, // Use the parent population supplied by the caller.
        int targetIndex, // Use the target candidate index supplied by the caller.
        IReadOnlyList<int> pool, // Receive the pool through the IReadOnlyList<int> contract.
        IBoundedContinuousSearchSpace space, // Receive the space through the IBoundedContinuousSearchSpace contract.
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        double differentialWeight, // Receive the differential weight through the double contract.
        double crossoverProbability) // Receive the crossover probability through the double contract.
    { // Prepare the local state needed to produce the result of DifferentialTrial.
        int[] available = // Keep the available local to the operation that uses it below.
            pool // Use the result of ToArray as the available for subsequent work.
                .Where(index => index != targetIndex) // Keep only entries that satisfy the specified predicate.
                .Distinct() // Read or invoke the distinct member on the value produced above.
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        if (available.Length < 3) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Differential mutation requires at least three donor indices distinct from the target.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(pool)); // Use the value computed by nameof as an input to ArgumentException.

        int a = // Keep the a local to the operation that uses it below.
            available[ // Provide the initial value for the a.
                random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                    available.Length)]; // Set the exclusive upper endpoint of the integer draw.

        int b; // Reserve the local b for the value established below.
        int c; // Reserve the local c for the value established below.

        do // Run the search or sampling step once before checking whether it must repeat.
        { // Attempt the work before checking whether another pass is needed.
            b = // Set the b for later work on this path.
                available[ // Read the selected indexed value into the b.
                    random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                        available.Length)]; // Set the exclusive upper endpoint of the integer draw.
        } // Evaluate the continuation rule after completing this attempt.
        while (b == a); // Use the condition to decide whether to repeat after the completed pass.

        do // Run the search or sampling step once before checking whether it must repeat.
        { // Attempt the work before checking whether another pass is needed.
            c = // Set the c for later work on this path.
                available[ // Read the selected indexed value into the c.
                    random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                        available.Length)]; // Set the exclusive upper endpoint of the integer draw.
        } // Evaluate the continuation rule after completing this attempt.
        while (c == a || c == b); // Use the condition to decide whether to repeat after the completed pass.

        double[] trial = // Keep the trial local to the operation that uses it below.
            (double[])population[targetIndex].Position.Clone(); // Provide the initial value for the trial.

        int forced = random.NextInt32(trial.Length); // Keep the forced local to the operation that uses it below.
        ReadOnlySpan<double> lower = space.LowerBounds; // Keep the lower local to the operation that uses it below.
        ReadOnlySpan<double> upper = space.UpperBounds; // Keep the upper local to the operation that uses it below.

        for (int d = 0; d < trial.Length; d++) // Visit each element of trial in index order.
        { // Process the current item selected by the d index.
            if (d != forced && // Require all the stated predicates before taking this branch.
                random.NextDouble() > crossoverProbability) // Draw the stochastic input from the current random source.
                continue; // Leave this entry out of the remaining work for the current pass.

            trial[d] = // Write the indexed entry from the proposed trial representation into its indexed slot.
                population[a].Position[d] + // Include this value in the accumulated sum.
                differentialWeight * // Use the differential weight as a factor in the product.
                (population[b].Position[d] - // Use this value as a factor in the product.
                 population[c].Position[d]); // Subtract this value from the first term.

            trial[d] = // Write the indexed entry from the proposed trial representation into its indexed slot.
                Math.Clamp(trial[d], lower[d], upper[d]); // Use the result of Clamp to refresh the selected buffer entry.
        } // Finish the current indexed update before advancing d.

        return trial; // Return the proposed trial representation to the caller.
    } // End DifferentialTrial after resolving its result or failure path.

    public static List<MultimodalPoint> ExtractDistinctOptima( // Expose the result of extract distinct optima through the List<MultimodalPoint> contract.
        IReadOnlyList<MultimodalCandidate> population, // Use the parent population supplied by the caller.
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        double nicheRadius, // Receive the niche radius through the double contract.
        int maximumOptima) // Receive the maximum optima through the int contract.
    { // Prepare the local state needed to produce the result of ExtractDistinctOptima.
        List<MultimodalPoint> optima = new(); // Keep the optima local to the operation that uses it below.

        foreach (MultimodalCandidate candidate in // Process each candidate from the supplied sequence.
            population.OrderBy(c => Key(c.Objective, sense))) // Finish specifying the input sequence before processing its entries.
        { // Handle the current candidate from the input sequence.
            bool distinct = // Keep the distinct local to the operation that uses it below.
                optima.All(point => // Use the result of All as the distinct for subsequent work.
                    Distance( // Use this value on the left side of the range comparison.
                        point.Solution, // Use point's solution as an input to Distance.
                        candidate.Position) > nicheRadius); // Use candidate's position as an input to Distance.

            if (!distinct) // Handle the case rejected by the predicate.
                continue; // Leave this entry out of the remaining work for the current pass.

            optima.Add( // Retain the supplied entry in the destination collection.
                new MultimodalPoint( // Construct the value consumed as input 1 to Add.
                    candidate.Position, // Read the position value for MultimodalPoint.
                    candidate.Objective)); // Read the objective value for MultimodalPoint.

            if (optima.Count >= maximumOptima) // Enter this case when the value reaches the upper side of the comparison boundary.
                break; // End the current traversal once this branch establishes its outcome.
        } // Finish the current candidate before advancing the sequence.

        return optima; // Pass the resulting optima back to the caller.
    } // End ExtractDistinctOptima after resolving its result or failure path.
} // End the scope of the members that make up MultimodalToolkit.
