using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.

namespace MetaheuristicsPlatform.Multiobjective; // Keep the following types in the MetaheuristicsPlatform.Multiobjective namespace.

/// <summary>Writes the objective vector of a continuous candidate.</summary>
/// <param name="solution">Solution passed to the operation.</param>
/// <param name="objectives">Caller-owned buffer receiving the objective values.</param>
public delegate void ContinuousMultiobjectiveEvaluator( // Declare the input and result contract for ContinuousMultiobjectiveEvaluator callbacks.
    ReadOnlySpan<double> solution, // Solution passed to the operation.
    Span<double> objectives); // Caller-owned buffer receiving the objective values.

/// <summary>Supplies the bounded search space and objective vector for continuous multiobjective search.</summary>
public interface IContinuousMultiobjectiveOptimizationProblem // Supplies the bounded search space and objective vector for continuous multiobjective search.
{ // Keep the implementation and owned state for IContinuousMultiobjectiveOptimizationProblem within this type.
    /// <summary>Domain and coordinate dimensions of the problem.</summary>
    IBoundedContinuousSearchSpace SearchSpace { get; } // Domain and coordinate dimensions of the problem.
    /// <summary>Number of objectives evaluated per candidate.</summary>
    int ObjectiveCount { get; } // Number of objectives evaluated per candidate.
    /// <summary>Direction in which each objective is compared.</summary>
    IReadOnlyList<OptimizationSense> ObjectiveSenses { get; } // Direction in which each objective is compared.
    /// <summary>Evaluates the candidate and writes its objective values into caller-supplied storage.</summary>
    /// <param name="solution">Solution passed to the operation.</param>
    /// <param name="objectives">Caller-owned buffer receiving the objective values.</param>
    void Evaluate(ReadOnlySpan<double> solution, Span<double> objectives); // Evaluates the candidate and writes its objective values into caller-supplied storage.
} // End the scope of the members that make up IContinuousMultiobjectiveOptimizationProblem.

/// <summary>Wraps the objective-vector evaluator and bounds of a continuous multiobjective problem.</summary>
public sealed class ContinuousMultiobjectiveOptimizationProblem : // Keep the state and operations for ContinuousMultiobjectiveOptimizationProblem together.
    IContinuousMultiobjectiveOptimizationProblem // Provide the IContinuousMultiobjectiveOptimizationProblem contract through this implementation.
{ // Keep the implementation and owned state for ContinuousMultiobjectiveOptimizationProblem within this type.
    private readonly OptimizationSense[] _senses; // Keep the senses as state owned by this type.
    private readonly ContinuousMultiobjectiveEvaluator _evaluator; // Keep the evaluator as state owned by this type.

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="searchSpace">Bounds and dimensionality of the continuous decision space.</param>
    /// <param name="objectiveSenses">Direction in which each objective is compared.</param>
    /// <param name="evaluator">Component that computes the problem objective.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public ContinuousMultiobjectiveOptimizationProblem( // Initializes the component with the supplied settings.
        IBoundedContinuousSearchSpace searchSpace, // Bounds and dimensionality of the continuous decision space.
        IReadOnlyList<OptimizationSense> objectiveSenses, // Direction in which each objective is compared.
        ContinuousMultiobjectiveEvaluator evaluator) // Component that computes the problem objective.
    { // Establish the initial state of ContinuousMultiobjectiveOptimizationProblem.
        ArgumentNullException.ThrowIfNull(searchSpace); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(objectiveSenses); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(evaluator); // Require the delegate that evaluates candidate quality.

        if (objectiveSenses.Count < 2) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "A multiobjective problem requires at least two objectives.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(objectiveSenses)); // Use the value computed by nameof as an input to ArgumentException.

        SearchSpace = searchSpace; // Set the search space for later work on this path.
        _senses = objectiveSenses.ToArray(); // Update the directions for the objective coordinates for the current search step.
        _evaluator = evaluator; // Set the evaluator for later work on this path.
    } // Complete ContinuousMultiobjectiveOptimizationProblem construction after its initialization steps.

    /// <summary>Domain and coordinate dimensions of the problem.</summary>
    public IBoundedContinuousSearchSpace SearchSpace { get; } // Domain and coordinate dimensions of the problem.
    /// <summary>Number of objectives evaluated per candidate.</summary>
    public int ObjectiveCount => _senses.Length; // Number of objectives evaluated per candidate.
    /// <summary>Direction in which each objective is compared.</summary>
    public IReadOnlyList<OptimizationSense> ObjectiveSenses => _senses; // Direction in which each objective is compared.

    /// <summary>Evaluates the candidate and writes its objective values into caller-supplied storage.</summary>
    /// <param name="solution">Solution passed to the operation.</param>
    /// <param name="objectives">Caller-owned buffer receiving the objective values.</param>
    public void Evaluate(ReadOnlySpan<double> solution, Span<double> objectives) // Evaluates the candidate and writes its objective values into caller-supplied storage.
    { // Keep the evaluation state and temporary results scoped to this call.
        if (solution.Length != SearchSpace.Dimension) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Solution dimension does not match the search space.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(solution)); // Use the value computed by nameof as an input to ArgumentException.

        if (objectives.Length != ObjectiveCount) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Objective vector has the wrong dimension.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(objectives)); // Use the value computed by nameof as an input to ArgumentException.

        _evaluator(solution, objectives); // Perform the evaluator operation before continuing with this path.

        for (int i = 0; i < objectives.Length; i++) // Visit each element of objectives in index order.
            if (!double.IsFinite(objectives[i])) // Reject the invalid input or state before the remaining operation can use it.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Multiobjective evaluation must return finite objective values."); // Supply this fixed value at argument 1 of InvalidOperationException.
    } // Finish this evaluation path before returning control to the caller.
} // End the scope of the members that make up ContinuousMultiobjectiveOptimizationProblem.

/// <summary>Stores the decision coordinates and objective vector of a multiobjective candidate.</summary>
public sealed class MultiobjectivePoint // Stores the decision coordinates and objective vector of a multiobjective candidate.
{ // Keep the implementation and owned state for MultiobjectivePoint within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="solution">Solution represented by this entry.</param>
    /// <param name="objectives">Objective values associated with the candidate.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public MultiobjectivePoint(double[] solution, double[] objectives) // Initializes the component with the supplied settings.
    { // Establish the initial state of MultiobjectivePoint.
        ArgumentNullException.ThrowIfNull(solution); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(objectives); // Apply the ThrowIfNull guard before using the current inputs.
        Solution = (double[])solution.Clone(); // Set the solution for later work on this path.
        Objectives = (double[])objectives.Clone(); // Set the objectives for later work on this path.
    } // Complete MultiobjectivePoint construction after its initialization steps.

    /// <summary>Solution represented by this entry.</summary>
    public double[] Solution { get; } // Solution represented by this entry.
    /// <summary>Objective values associated with the candidate.</summary>
    public double[] Objectives { get; } // Objective values associated with the candidate.
} // End the scope of the members that make up MultiobjectivePoint.

/// <summary>Stores the reported Pareto front and run accounting.</summary>
public sealed class MultiobjectiveOptimizationResult // Stores the reported Pareto front and run accounting.
{ // Keep the implementation and owned state for MultiobjectiveOptimizationResult within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="paretoFront">Collection of solutions reported on the resulting Pareto front.</param>
    /// <param name="evaluations">Number of objective evaluations recorded by the run.</param>
    /// <param name="iterations">Number of completed iterations recorded by the run.</param>
    /// <param name="seed">Random seed recorded for the run.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public MultiobjectiveOptimizationResult( // Initializes the component with the supplied settings.
        IReadOnlyList<MultiobjectivePoint> paretoFront, // Collection of solutions reported on the resulting Pareto front.
        int evaluations, // Number of objective evaluations recorded by the run.
        int iterations, // Number of completed iterations recorded by the run.
        ulong seed) // Random seed recorded for the run.
    { // Establish the initial state of MultiobjectiveOptimizationResult.
        ArgumentNullException.ThrowIfNull(paretoFront); // Apply the ThrowIfNull guard before using the current inputs.
        ParetoFront = paretoFront; // Set the pareto front for later work on this path.
        Evaluations = evaluations; // Set the evaluations for later work on this path.
        Iterations = iterations; // Set the iterations for later work on this path.
        Seed = seed; // Set the seed for later work on this path.
    } // Complete MultiobjectiveOptimizationResult construction after its initialization steps.

    /// <summary>Set of objective vectors or solutions reported on the resulting Pareto front.</summary>
    public IReadOnlyList<MultiobjectivePoint> ParetoFront { get; } // Set of objective vectors or solutions reported on the resulting Pareto front.
    /// <summary>Number of objective evaluations recorded by the run.</summary>
    public int Evaluations { get; } // Number of objective evaluations recorded by the run.
    /// <summary>Number of iterations recorded by the run.</summary>
    public int Iterations { get; } // Number of iterations recorded by the run.
    /// <summary>Random seed recorded for the run.</summary>
    public ulong Seed { get; } // Random seed recorded for the run.
} // End the scope of the members that make up MultiobjectiveOptimizationResult.

/// <summary>Defines the execution contract for a multiobjective optimizer.</summary>
/// <typeparam name="TParameters">Algorithm-specific settings used by the optimizer.</typeparam>
public interface IMultiobjectiveOptimizer<in TParameters> // Define the contract that implementations of IMultiobjectiveOptimizer must supply.
    where TParameters : IMetaheuristicParameters // Require TParameters to satisfy the operations used by this generic implementation.
{ // Keep the implementation and owned state for IMultiobjectiveOptimizer within this type.
    /// <summary>Runs the optimizer for the supplied problem or domain.</summary>
    /// <param name="problem">Bounded problem and its objective directions used for multiobjective search.</param>
    /// <param name="parameters">Algorithm-specific settings for this run.</param>
    /// <param name="options">Optional common run settings, including the seed where applicable.</param>
    /// <param name="cancellationToken">Token used to observe cancellation during the run.</param>
    /// <returns>The result, including the outcome recorded by the implementation.</returns>
    MultiobjectiveOptimizationResult Optimize( // Runs the optimizer for the supplied problem or domain.
        IContinuousMultiobjectiveOptimizationProblem problem, // Bounded problem and its objective directions used for multiobjective search.
        TParameters parameters, // Algorithm-specific settings for this run.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        CancellationToken cancellationToken = default); // Token used to observe cancellation during the run.
} // End the scope of the members that make up IMultiobjectiveOptimizer.

/// <summary>Compares objective vectors using their configured optimization directions.</summary>
public static class ParetoDominance // Compares objective vectors using their configured optimization directions.
{ // Keep the implementation and owned state for ParetoDominance within this type.
    /// <summary>Compares objective vectors using the sense of each objective.</summary>
    /// <param name="left">The first objective vector in the comparison.</param>
    /// <param name="right">The second objective vector in the comparison.</param>
    /// <param name="senses">The optimization direction of each objective coordinate.</param>
    /// <returns>The Pareto dominance relationship.</returns>
    public static int Compare( // Compares objective vectors using the sense of each objective.
        ReadOnlySpan<double> left, // The first objective vector in the comparison.
        ReadOnlySpan<double> right, // The second objective vector in the comparison.
        IReadOnlyList<OptimizationSense> senses) // The optimization direction of each objective coordinate.
    { // Prepare the local state needed to produce the result of Compare.
        ArgumentNullException.ThrowIfNull(senses); // Apply the ThrowIfNull guard before using the current inputs.

        if (left.Length != right.Length || // Reject the invalid input or state before the remaining operation can use it.
            left.Length != senses.Count) // Allow this final alternative to satisfy the branch condition.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Objective dimensions must agree."); // Supply this fixed value at argument 1 of ArgumentException.

        bool leftBetter = false; // Keep the left better local to the operation that uses it below.
        bool rightBetter = false; // Keep the right better local to the operation that uses it below.

        for (int i = 0; i < left.Length; i++) // Visit each element of left in index order.
        { // Process the current item selected by the i index.
            if (senses[i] == OptimizationSense.Minimize) // Apply the case that requires these values to match.
            { // Keep the work that requires this condition separate from its alternative.
                if (left[i] < right[i]) leftBetter = true; // Enter this case when the value reaches the lower side of the comparison boundary.
                else if (right[i] < left[i]) rightBetter = true; // Store the updated value for later work in this operation.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                if (left[i] > right[i]) leftBetter = true; // Enter this case when the value reaches the upper side of the comparison boundary.
                else if (right[i] > left[i]) rightBetter = true; // Store the updated value for later work in this operation.
            } // Finish the alternative path before continuing.

            if (leftBetter && rightBetter) // Require all the stated predicates before taking this branch.
                return 0; // Return the ordering result selected by the comparison above.
        } // Finish the current indexed update before advancing i.

        if (leftBetter == rightBetter) return 0; // Apply the case that requires these values to match.
        return leftBetter ? -1 : 1; // Choose the caller-visible result according to the condition below.
    } // End Compare after resolving its result or failure path.
} // End the scope of the members that make up ParetoDominance.

internal sealed class MoCandidate // Keep the state and operations for MoCandidate together.
{ // Keep the implementation and owned state for MoCandidate within this type.
    public MoCandidate(double[] position, double[] objectives) // Initialize a MoCandidate with the state supplied by its caller.
    { // Establish the initial state of MoCandidate.
        Position = position; // Set the position for later work on this path.
        Objectives = objectives; // Set the objectives for later work on this path.
    } // Complete MoCandidate construction after its initialization steps.

    public double[] Position { get; } // Expose the position through this member.
    public double[] Objectives { get; } // Expose the objectives through this member.
    public int Rank { get; set; } // Expose the rank through this member.
    public double Crowding { get; set; } // Expose the crowding through this member.
    public double Fitness { get; set; } // Expose the fitness through this member.
    public double[]? Velocity { get; set; } // Expose the velocity through this member.
} // End the scope of the members that make up MoCandidate.

internal static class MultiobjectiveToolkit // Keep the state and operations for MultiobjectiveToolkit together.
{ // Keep the implementation and owned state for MultiobjectiveToolkit within this type.
    public static IRandomSource CreateRandom( // Construct the random consumed by the caller.
        OptimizationOptions? options, // Use the configured execution controls supplied by the caller.
        out ulong seed) // Use the seed controlling the stochastic sequence supplied by the caller.
    { // Prepare the inputs and configuration assembled by CreateRandom.
        options ??= new OptimizationOptions(); // Store the updated value for later work in this operation.
        options.Validate(); // Check the preconditions enforced by Validate before continuing.
        seed = options.Seed; // Update the seed controlling the stochastic sequence for the current search step.
        return options.RandomSourceFactory.Create(seed); // Return the result produced by Create directly to the caller.
    } // Finish construction before returning the requested component or value.

    public static MoCandidate Evaluate( // Compute the objective or decision for the state supplied by the caller.
        IContinuousMultiobjectiveOptimizationProblem problem, // Use the problem definition supplied by the caller.
        double[] position, // Receive the position through the double[] contract.
        ref int evaluations) // Allow this operation to update the objective-evaluation count in the caller.
    { // Keep the evaluation state and temporary results scoped to this call.
        double[] objectives = new double[problem.ObjectiveCount]; // Allocate storage for the objective coordinates before filling its entries.
        problem.Evaluate(position, objectives); // Evaluate this input using the supplied objective contract.
        evaluations++; // Advance the objective-evaluation count after accounting for the current item.
        return new MoCandidate(position, objectives); // Package this path's result using MoCandidate.
    } // Finish this evaluation path before returning control to the caller.

    public static List<MoCandidate> Initialize( // Expose the result of initialize through the List<MoCandidate> contract.
        IContinuousMultiobjectiveOptimizationProblem problem, // Use the problem definition supplied by the caller.
        int size, // Receive the size through the int contract.
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        ref int evaluations) // Allow this operation to update the objective-evaluation count in the caller.
    { // Prepare the state consumed by the first search update.
        List<MoCandidate> population = new(size); // Keep the population local to the operation that uses it below.
        int dimension = problem.SearchSpace.Dimension; // Read the representation dimension from the configured search space.

        for (int i = 0; i < size; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            double[] x = new double[dimension]; // Keep the x local to the operation that uses it below.
            problem.SearchSpace.Sample(random, x); // Perform the sample operation before continuing with this path.
            population.Add(Evaluate(problem, x, ref evaluations)); // Retain the supplied entry in the destination collection.
        } // Finish the current indexed update before advancing i.

        return population; // Return the parent population to the caller.
    } // End initialization after setting up the initial search state.

    public static List<List<MoCandidate>> SortFronts( // Expose the result of sort fronts through the List<List<MoCandidate>> contract.
        IReadOnlyList<MoCandidate> population, // Use the parent population supplied by the caller.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Prepare the local state needed to produce the result of SortFronts.
        int n = population.Count; // Keep the n local to the operation that uses it below.
        List<int>[] dominates = new List<int>[n]; // Keep the dominates local to the operation that uses it below.
        int[] dominatedBy = new int[n]; // Keep the dominated by local to the operation that uses it below.

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
            dominates[i] = new List<int>(); // Store this step's value in the selected entry of dominates.

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            for (int j = i + 1; j < n; j++) // Process the indexed range using j to select the current entry.
            { // Process the current item selected by the j index.
                int comparison = ParetoDominance.Compare( // Keep the comparison local to the operation that uses it below.
                    population[i].Objectives, // Read the objectives value for Compare.
                    population[j].Objectives, // Read the objectives value for Compare.
                    senses); // Interpret each objective coordinate in its own optimization direction.

                if (comparison < 0) // Enter this case when the value reaches the lower side of the comparison boundary.
                { // Keep the work that requires this condition separate from its alternative.
                    dominates[i].Add(j); // Retain the supplied entry in the destination collection.
                    dominatedBy[j]++; // Advance the count or index after processing the current entry.
                } // Finish the selected case before the common continuation.
                else if (comparison > 0) // Complete the comparison against the applicable boundary before choosing the branch.
                { // Keep the work that depends on this condition within the guarded path.
                    dominates[j].Add(i); // Retain the supplied entry in the destination collection.
                    dominatedBy[i]++; // Advance the count or index after processing the current entry.
                } // Rejoin the enclosing operation after handling this condition.
            } // Finish the current indexed update before advancing j.
        } // Finish the current indexed update before advancing i.

        List<List<MoCandidate>> fronts = new(); // Keep the fronts local to the operation that uses it below.
        List<int> current = new(); // Keep the current local to the operation that uses it below.

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
            if (dominatedBy[i] == 0) // Apply the case that requires these values to match.
                current.Add(i); // Retain the supplied entry in the destination collection.

        int rank = 0; // Keep the rank local to the operation that uses it below.

        while (current.Count > 0) // Recheck the continuation condition before performing another pass.
        { // Perform one pass while the loop condition still permits progress.
            List<MoCandidate> front = new(current.Count); // Keep the front local to the operation that uses it below.
            List<int> next = new(); // Keep the next local to the operation that uses it below.

            foreach (int index in current) // Process each index from the supplied sequence.
            { // Handle the current index from the input sequence.
                population[index].Rank = rank; // Update the rank on the existing instance.
                front.Add(population[index]); // Retain the supplied entry in the destination collection.

                foreach (int dominated in dominates[index]) // Process each dominated from the supplied sequence.
                { // Handle the current dominated from the input sequence.
                    dominatedBy[dominated]--; // Reduce the count or index after processing the current entry.
                    if (dominatedBy[dominated] == 0) // Apply the case that requires these values to match.
                        next.Add(dominated); // Retain the supplied entry in the destination collection.
                } // Finish the current dominated before advancing the sequence.
            } // Finish the current index before advancing the sequence.

            AssignCrowding(front, senses); // Perform the assign crowding operation before continuing with this path.
            fronts.Add(front); // Retain the supplied entry in the destination collection.
            current = next; // Update the incumbent solution for the current search step.
            rank++; // Advance the rank after processing the current value.
        } // Return to the condition before attempting another pass.

        return fronts; // Pass the resulting fronts back to the caller.
    } // End SortFronts after resolving its result or failure path.

    public static void AssignCrowding( // Perform assign crowding using the supplied inputs.
        IList<MoCandidate> front, // Receive the front through the IList<MoCandidate> contract.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Limit intermediate state for AssignCrowding to the current operation.
        if (front.Count == 0) // Apply the case that requires these values to match.
            return; // Leave the operation without executing the remaining statements.

        foreach (MoCandidate candidate in front) // Process each candidate from the supplied sequence.
            candidate.Crowding = 0.0; // Update the crowding on the existing instance.

        if (front.Count <= 2) // Enter this case when the value reaches the lower side of the comparison boundary.
        { // Apply the case selected by the size of the inputs or current state.
            foreach (MoCandidate candidate in front) // Process each candidate from the supplied sequence.
                candidate.Crowding = double.PositiveInfinity; // Update the crowding on the existing instance.
            return; // Exit this path before performing the remaining work of the operation.
        } // Finish processing the size-dependent case.

        int objectiveCount = front[0].Objectives.Length; // Track the objective count separately from the candidate data.

        for (int objective = 0; objective < objectiveCount; objective++) // Process the indexed range using objective to select the current entry.
        { // Process the current item selected by the objective index.
            int index = objective; // Keep the index local to the operation that uses it below.
            List<MoCandidate> ordered = // Keep the ordered local to the operation that uses it below.
                front.OrderBy( // Compute ordered from the inputs supplied in the following call.
                    candidate => Normalize( // Use the candidate solution supplied by the caller.
                        candidate.Objectives[index], // Pass the selected entry from candidate.Objectives to Normalize.
                        senses[index])) // Pass the selected entry from senses to Normalize.
                    .ToList(); // Materialize the sequence for stable indexed access or local changes.

            ordered[0].Crowding = double.PositiveInfinity; // Update the crowding on the existing instance.
            ordered[^1].Crowding = double.PositiveInfinity; // Update the crowding on the existing instance.

            double minimum = Normalize( // Keep the minimum local to the operation that uses it below.
                ordered[0].Objectives[index], // Pass the selected entry from ordered[0].Objectives to Normalize.
                senses[index]); // Pass the selected entry from senses to Normalize.

            double maximum = Normalize( // Keep the maximum local to the operation that uses it below.
                ordered[^1].Objectives[index], // Pass the selected entry from ordered[^1].Objectives to Normalize.
                senses[index]); // Pass the selected entry from senses to Normalize.

            double span = maximum - minimum; // Keep the span local to the operation that uses it below.
            if (span <= 0.0) // Enter this case when the value reaches the lower side of the comparison boundary.
                continue; // Leave this entry out of the remaining work for the current pass.

            for (int i = 1; i < ordered.Count - 1; i++) // Process the indexed range using i to select the current entry.
            { // Process the current item selected by the i index.
                if (double.IsPositiveInfinity(ordered[i].Crowding)) // Use the predicate's outcome to decide whether to enter the guarded work.
                    continue; // Leave this entry out of the remaining work for the current pass.

                double previous = Normalize( // Keep the previous local to the operation that uses it below.
                    ordered[i - 1].Objectives[index], // Pass the selected entry from ordered[i - 1].Objectives to Normalize.
                    senses[index]); // Pass the selected entry from senses to Normalize.

                double next = Normalize( // Keep the next local to the operation that uses it below.
                    ordered[i + 1].Objectives[index], // Pass the selected entry from ordered[i + 1].Objectives to Normalize.
                    senses[index]); // Pass the selected entry from senses to Normalize.

                ordered[i].Crowding += (next - previous) / span; // Store the updated value for later work in this operation.
            } // Finish the current indexed update before advancing i.
        } // Finish the current indexed update before advancing objective.
    } // Return control to the caller after AssignCrowding completes.

    public static List<MoCandidate> NsgaEnvironmentalSelection( // Expose the result of nsga environmental selection through the List<MoCandidate> contract.
        IReadOnlyList<MoCandidate> candidates, // Receive the candidates through the IReadOnlyList<MoCandidate> contract.
        int size, // Receive the size through the int contract.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Prepare the local state needed to produce the result of NsgaEnvironmentalSelection.
        List<MoCandidate> selected = new(size); // Keep the selected local to the operation that uses it below.

        foreach (List<MoCandidate> front in SortFronts(candidates, senses)) // Process each front from the supplied sequence.
        { // Handle the current front from the input sequence.
            if (selected.Count + front.Count <= size) // Enter this case when the value reaches the lower side of the comparison boundary.
            { // Apply the case selected by the size of the inputs or current state.
                selected.AddRange(front); // Append the supplied group of entries in one operation.
                continue; // Leave this entry out of the remaining work for the current pass.
            } // Finish processing the size-dependent case.

            selected.AddRange( // Append the supplied group of entries in one operation.
                front.OrderByDescending(candidate => candidate.Crowding) // Use the value computed by Take as an input to AddRange.
                    .Take(size - selected.Count)); // Restrict the sequence to the requested number of leading entries.

            break; // Leave the current loop or selector after resolving this case.
        } // Finish the current front before advancing the sequence.

        SortFronts(selected, senses); // Perform the sort fronts operation before continuing with this path.
        return selected; // Pass the resulting selected back to the caller.
    } // End NsgaEnvironmentalSelection after resolving its result or failure path.

    public static MoCandidate Tournament( // Expose the result of tournament through the MoCandidate contract.
        IReadOnlyList<MoCandidate> population, // Use the parent population supplied by the caller.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Prepare the local state needed to produce the result of Tournament.
        MoCandidate first = // Keep the first local to the operation that uses it below.
            population[random.NextInt32(population.Count)]; // Provide the initial value for the first.

        MoCandidate second = // Keep the second local to the operation that uses it below.
            population[random.NextInt32(population.Count)]; // Provide the initial value for the second.

        if (first.Rank != second.Rank) // Handle the case where the compared values differ.
            return first.Rank < second.Rank ? first : second; // Choose the caller-visible result according to the condition below.

        if (first.Crowding != second.Crowding) // Handle the case where the compared values differ.
            return first.Crowding > second.Crowding ? first : second; // Choose the caller-visible result according to the condition below.

        return random.NextDouble() < 0.5 ? first : second; // Choose the caller-visible result according to the condition below.
    } // End Tournament after resolving its result or failure path.

    public static double[] SbxChild( // Expose the result of sbx child through the double[] contract.
        ReadOnlySpan<double> firstParent, // Receive the first parent through the ReadOnlySpan<double> contract.
        ReadOnlySpan<double> secondParent, // Receive the second parent through the ReadOnlySpan<double> contract.
        IBoundedContinuousSearchSpace space, // Receive the space through the IBoundedContinuousSearchSpace contract.
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        double crossoverProbability, // Receive the crossover probability through the double contract.
        double distributionIndex) // Use the caller's distribution index to scope this operation.
    { // Prepare the local state needed to produce the result of SbxChild.
        double[] child = firstParent.ToArray(); // Keep the child local to the operation that uses it below.

        if (random.NextDouble() > crossoverProbability) // Enter this case when the value reaches the upper side of the comparison boundary.
            return child; // Pass the resulting child back to the caller.

        ReadOnlySpan<double> lower = space.LowerBounds; // Keep the lower local to the operation that uses it below.
        ReadOnlySpan<double> upper = space.UpperBounds; // Keep the upper local to the operation that uses it below.

        for (int coordinate = 0; // Walk the decision coordinates in representation order.
             coordinate < child.Length; // Keep this pass within the range ending at child.Length.
             coordinate++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the coordinate index.
            if (random.NextDouble() > 0.5 || // Take this branch when any of the stated alternatives holds.
                Math.Abs( // Use the magnitude so the sign does not affect this quantity.
                    firstParent[coordinate] - // Use this value as the starting value of the difference.
                    secondParent[coordinate]) <= 1e-14) // Subtract this value from the first term.
                continue; // Leave this entry out of the remaining work for the current pass.

            double y1 = Math.Min( // Keep the y1 local to the operation that uses it below.
                firstParent[coordinate], // Use this as the first value in the min comparison.
                secondParent[coordinate]); // Compare against this second value before choosing the min.

            double y2 = Math.Max( // Keep the y2 local to the operation that uses it below.
                firstParent[coordinate], // Use this as the first value in the max comparison.
                secondParent[coordinate]); // Compare against this second value before choosing the max.

            double draw = random.NextDouble(); // Keep the draw local to the operation that uses it below.

            double beta = // Keep the beta local to the operation that uses it below.
                1.0 + // Include this value in the accumulated sum.
                2.0 * // Use this value as a factor in the product.
                (y1 - lower[coordinate]) / // Use this value as a factor in the product.
                (y2 - y1); // Use this denominator to scale the numerator.

            double alpha = // Keep the alpha local to the operation that uses it below.
                2.0 - // Use this value as the starting value of the difference.
                Math.Pow( // Apply the specified exponent to the supplied base.
                    beta, // Supply beta as input 1 to Pow.
                    -(distributionIndex + 1.0)); // Pass the negated value as input 2 to Pow.

            double betaQ = // Keep the beta q local to the operation that uses it below.
                draw <= 1.0 / alpha // Resolve beta q using the condition that selects the appropriate value.
                    ? Math.Pow( // Use this value when the preceding condition holds.
                        draw * alpha, // Use the scaled result as input 1 to Pow.
                        1.0 / (distributionIndex + 1.0)) // Use the normalized result as input 2 to Pow.
                    : Math.Pow( // Use this alternative when the preceding condition fails.
                        1.0 / (2.0 - draw * alpha), // Use the normalized result as input 1 to Pow.
                        1.0 / (distributionIndex + 1.0)); // Use the normalized result as input 2 to Pow.

            double firstChild = // Keep the first child local to the operation that uses it below.
                0.5 * // Use this value as a factor in the product.
                ((y1 + y2) - // Use this value as a factor in the product.
                 betaQ * (y2 - y1)); // Deduct this term from the preceding value.

            beta = // Set the beta for later work on this path.
                1.0 + // Include this value in the accumulated sum.
                2.0 * // Use this value as a factor in the product.
                (upper[coordinate] - y2) / // Use this value as a factor in the product.
                (y2 - y1); // Use this denominator to scale the numerator.

            alpha = // Set the alpha for later work on this path.
                2.0 - // Use this value as the starting value of the difference.
                Math.Pow( // Apply the specified exponent to the supplied base.
                    beta, // Supply beta as input 1 to Pow.
                    -(distributionIndex + 1.0)); // Pass the negated value as input 2 to Pow.

            betaQ = // Set the beta q for later work on this path.
                draw <= 1.0 / alpha // Select the next beta q through the condition below.
                    ? Math.Pow( // Use this value when the preceding condition holds.
                        draw * alpha, // Use the scaled result as input 1 to Pow.
                        1.0 / (distributionIndex + 1.0)) // Use the normalized result as input 2 to Pow.
                    : Math.Pow( // Use this alternative when the preceding condition fails.
                        1.0 / (2.0 - draw * alpha), // Use the normalized result as input 1 to Pow.
                        1.0 / (distributionIndex + 1.0)); // Use the normalized result as input 2 to Pow.

            double secondChild = // Keep the second child local to the operation that uses it below.
                0.5 * // Use this value as a factor in the product.
                ((y1 + y2) + // Use this value as a factor in the product.
                 betaQ * (y2 - y1)); // Add this contribution to the preceding terms.

            firstChild = // Replace the first child with the value returned by Clamp.
                Math.Clamp( // Project the value into the lower and upper limits supplied below.
                    firstChild, // Project this proposed value into the permitted interval.
                    lower[coordinate], // Supply the smallest value admitted by the projection.
                    upper[coordinate]); // Supply the largest value admitted by the projection.

            secondChild = // Replace the second child with the value returned by Clamp.
                Math.Clamp( // Project the value into the lower and upper limits supplied below.
                    secondChild, // Project this proposed value into the permitted interval.
                    lower[coordinate], // Supply the smallest value admitted by the projection.
                    upper[coordinate]); // Supply the largest value admitted by the projection.

            child[coordinate] = // Store this step's value in the selected entry of child.
                random.NextDouble() < 0.5 // Draw the stochastic input from the current random source.
                    ? firstChild // Use this value when the preceding condition holds.
                    : secondChild; // Use this alternative when the preceding condition fails.
        } // Finish the current indexed update before advancing coordinate.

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

        for (int coordinate = 0; // Walk the decision coordinates in representation order.
             coordinate < position.Length; // Keep this pass within the range ending at position.Length.
             coordinate++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the coordinate index.
            if (random.NextDouble() > probability) // Enter this case when the value reaches the upper side of the comparison boundary.
                continue; // Leave this entry out of the remaining work for the current pass.

            double width = // Keep the width local to the operation that uses it below.
                upper[coordinate] - // Use the indexed entry from the upper bound as the starting value of the difference.
                lower[coordinate]; // Use the indexed entry from the lower bound as the reference being subtracted.

            if (width <= 0.0) // Enter this case when the value reaches the lower side of the comparison boundary.
                continue; // Leave this entry out of the remaining work for the current pass.

            double delta1 = // Keep the delta1 local to the operation that uses it below.
                (position[coordinate] - // Use this value as the numerator.
                 lower[coordinate]) / // Use the indexed entry from the lower bound as the reference being subtracted.
                width; // Use this denominator to scale the numerator.

            double delta2 = // Keep the delta2 local to the operation that uses it below.
                (upper[coordinate] - // Use this value as the numerator.
                 position[coordinate]) / // Subtract this value from the first term.
                width; // Use this denominator to scale the numerator.

            double draw = random.NextDouble(); // Keep the draw local to the operation that uses it below.
            double mutationPower = // Keep the mutation power local to the operation that uses it below.
                1.0 / // Use this value as the numerator.
                (distributionIndex + 1.0); // Use this denominator to scale the numerator.

            double delta; // Reserve the local delta for the value established below.

            if (draw <= 0.5) // Enter this case when the value reaches the lower side of the comparison boundary.
            { // Keep the work that requires this condition separate from its alternative.
                double xy = 1.0 - delta1; // Keep the xy local to the operation that uses it below.
                double value = // Keep the value local to the operation that uses it below.
                    2.0 * draw + // Provide the initial value for the value.
                    (1.0 - 2.0 * draw) * // Use this value as a factor in the product.
                    Math.Pow( // Apply the specified exponent to the supplied base.
                        xy, // Supply xy as input 1 to Pow.
                        distributionIndex + 1.0); // Pass the sum of these contributions to Pow.

                delta = // Set the delta for later work on this path.
                    Math.Pow( // Apply the specified exponent to the supplied base.
                        value, // Supply value as input 1 to Pow.
                        mutationPower) - // Supply mutationPower as input 2 to Pow.
                    1.0; // Subtract this value from the first term.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                double xy = 1.0 - delta2; // Keep the xy local to the operation that uses it below.
                double value = // Keep the value local to the operation that uses it below.
                    2.0 * (1.0 - draw) + // Provide the initial value for the value.
                    2.0 * (draw - 0.5) * // Add this contribution to the preceding terms.
                    Math.Pow( // Apply the specified exponent to the supplied base.
                        xy, // Supply xy as input 1 to Pow.
                        distributionIndex + 1.0); // Pass the sum of these contributions to Pow.

                delta = // Set the delta for later work on this path.
                    1.0 - // Use this value as the starting value of the difference.
                    Math.Pow( // Apply the specified exponent to the supplied base.
                        value, // Supply value as input 1 to Pow.
                        mutationPower); // Supply mutationPower as input 2 to Pow.
            } // Finish the alternative path before continuing.

            position[coordinate] = // Store this step's value in the selected entry of position.
                Math.Clamp( // Project the value into the lower and upper limits supplied below.
                    position[coordinate] + // Project this proposed value into the permitted interval.
                    delta * width, // Add this contribution to the preceding terms.
                    lower[coordinate], // Supply the smallest value admitted by the projection.
                    upper[coordinate]); // Supply the largest value admitted by the projection.
        } // Finish the current indexed update before advancing coordinate.
    } // Return control to the caller after PolynomialMutate completes.

    public static bool InsertArchive( // Expose the result of insert archive through the bool contract.
        List<MoCandidate> archive, // Use the donor or solution archive supplied by the caller.
        MoCandidate candidate, // Use the candidate solution supplied by the caller.
        int capacity, // Receive the capacity through the int contract.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Prepare the local state needed to produce the result of InsertArchive.
        for (int i = archive.Count - 1; i >= 0; i--) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            int comparison = // Keep the comparison local to the operation that uses it below.
                ParetoDominance.Compare( // Compute comparison from the inputs supplied in the following call.
                    candidate.Objectives, // Use candidate's objectives as an input to Compare.
                    archive[i].Objectives, // Read the objectives value for Compare.
                    senses); // Interpret each objective coordinate in its own optimization direction.

            if (comparison > 0) // Enter this case when the value reaches the upper side of the comparison boundary.
                return false; // Report the negative outcome for this path.

            if (comparison < 0) // Enter this case when the value reaches the lower side of the comparison boundary.
                archive.RemoveAt(i); // Exclude the selected entry from the collection before later consumers inspect it.
            else if (SameObjectives( // Supply the final input to SameObjectives before using its outcome.
                         candidate.Objectives, // Use candidate's objectives as an input to SameObjectives.
                         archive[i].Objectives)) // Read the objectives value for SameObjectives.
                return false; // Report the negative outcome for this path.
        } // Finish the current indexed update before advancing i.

        archive.Add(Clone(candidate)); // Retain the supplied entry in the destination collection.

        if (archive.Count > capacity) // Enter this case when the value reaches the upper side of the comparison boundary.
        { // Apply the case selected by the size of the inputs or current state.
            AssignCrowding(archive, senses); // Perform the assign crowding operation before continuing with this path.

            int removeIndex = // Record the remove index for later lookup or update.
                Enumerable.Range(0, archive.Count) // Use the result of First as the remove index for subsequent work.
                    .OrderBy( // Apply the stated ordering key to the sequence.
                        index => // Supply a callback that the enclosing operation invokes with its current input.
                            archive[index].Crowding) // Finish passing the inputs required by this operation.
                    .First(); // Read or invoke the first member on the value produced above.

            archive.RemoveAt(removeIndex); // Exclude the selected entry from the collection before later consumers inspect it.
        } // Finish processing the size-dependent case.

        return true; // Report the affirmative outcome for this path.
    } // End InsertArchive after resolving its result or failure path.

    public static bool InsertGridArchive( // Expose the result of insert grid archive through the bool contract.
        List<MoCandidate> archive, // Use the donor or solution archive supplied by the caller.
        MoCandidate candidate, // Use the candidate solution supplied by the caller.
        int capacity, // Receive the capacity through the int contract.
        int divisions, // Receive the divisions through the int contract.
        IReadOnlyList<OptimizationSense> senses, // Carry one optimization direction per objective coordinate.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Prepare the local state needed to produce the result of InsertGridArchive.
        for (int i = archive.Count - 1; i >= 0; i--) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            int comparison = // Keep the comparison local to the operation that uses it below.
                ParetoDominance.Compare( // Compute comparison from the inputs supplied in the following call.
                    candidate.Objectives, // Use candidate's objectives as an input to Compare.
                    archive[i].Objectives, // Read the objectives value for Compare.
                    senses); // Interpret each objective coordinate in its own optimization direction.

            if (comparison > 0) // Enter this case when the value reaches the upper side of the comparison boundary.
                return false; // Report the negative outcome for this path.

            if (comparison < 0) // Enter this case when the value reaches the lower side of the comparison boundary.
                archive.RemoveAt(i); // Exclude the selected entry from the collection before later consumers inspect it.
            else if (SameObjectives( // Supply the final input to SameObjectives before using its outcome.
                         candidate.Objectives, // Use candidate's objectives as an input to SameObjectives.
                         archive[i].Objectives)) // Read the objectives value for SameObjectives.
                return false; // Report the negative outcome for this path.
        } // Finish the current indexed update before advancing i.

        archive.Add(Clone(candidate)); // Retain the supplied entry in the destination collection.

        while (archive.Count > capacity) // Recheck the continuation condition before performing another pass.
        { // Perform one pass while the loop condition still permits progress.
            GridSnapshot grid = // Keep the grid local to the operation that uses it below.
                BuildGrid( // Compute grid from the inputs supplied in the following call.
                    archive, // Pass the donor or solution archive to BuildGrid.
                    divisions, // Supply divisions as input 2 to BuildGrid.
                    senses); // Pass the directions for the objective coordinates to BuildGrid.

            int maximumDensity = // Keep the maximum density local to the operation that uses it below.
                grid.Densities.Values.Max(); // Use the result of Max as the maximum density for subsequent work.

            int[] crowdedCells = // Keep the crowded cells local to the operation that uses it below.
                grid.Densities // Use the result of ToArray as the crowded cells for subsequent work.
                    .Where( // Keep only entries that satisfy the specified predicate.
                        pair => // Supply a callback that the enclosing operation invokes with its current input.
                            pair.Value == // Evaluate the comparison used by this decision.
                            maximumDensity) // Compare the preceding value against this reference.
                    .Select(pair => pair.Key) // Project each input entry to the form consumed by the next stage.
                    .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

            int chosenCell = // Keep the chosen cell local to the operation that uses it below.
                crowdedCells[ // Provide the initial value for the chosen cell.
                    random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                        crowdedCells.Length)]; // Set the exclusive upper endpoint of the integer draw.

            int[] occupants = // Keep the occupants local to the operation that uses it below.
                Enumerable.Range( // Compute occupants from the inputs supplied in the following call.
                        0, // Use this fixed numeric input at argument 1 of Range.
                        archive.Count) // Use archive's count as an input to Range.
                    .Where( // Keep only entries that satisfy the specified predicate.
                        index => // Supply a callback that the enclosing operation invokes with its current input.
                            grid.CellIds[index] == // Evaluate the comparison used by this decision.
                            chosenCell) // Compare the preceding value against this reference.
                    .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

            archive.RemoveAt( // Exclude the selected entry from the collection before later consumers inspect it.
                occupants[ // Pass the selected entry from occupants to RemoveAt.
                    random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                        occupants.Length)]); // Set the exclusive upper endpoint of the integer draw.
        } // Return to the condition before attempting another pass.

        return true; // Report the affirmative outcome for this path.
    } // End InsertGridArchive after resolving its result or failure path.

    public static MoCandidate SelectAdaptiveGridLeader( // Expose the result of select adaptive grid leader through the MoCandidate contract.
        IReadOnlyList<MoCandidate> archive, // Use the donor or solution archive supplied by the caller.
        int divisions, // Receive the divisions through the int contract.
        IReadOnlyList<OptimizationSense> senses, // Carry one optimization direction per objective coordinate.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        if (archive.Count == 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Adaptive-grid archive cannot be empty."); // Supply this fixed value at argument 1 of InvalidOperationException.

        GridSnapshot grid = // Keep the grid local to the operation that uses it below.
            BuildGrid( // Compute grid from the inputs supplied in the following call.
                archive, // Pass the donor or solution archive to BuildGrid.
                divisions, // Supply divisions as input 2 to BuildGrid.
                senses); // Pass the directions for the objective coordinates to BuildGrid.

        int[] occupiedCells = // Keep the occupied cells local to the operation that uses it below.
            grid.Densities.Keys // Use the result of ToArray as the occupied cells for subsequent work.
                .OrderBy(value => value) // Apply the stated ordering key to the sequence.
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        double[] weights = // Allocate storage for the configured weight data before filling its entries.
            new double[occupiedCells.Length]; // Allocate the array that will hold the configured weight data.

        double total = 0.0; // Initialize the running sum before accumulating contributions.

        for (int i = 0; // Process the indexed range using i to select the current entry.
             i < occupiedCells.Length; // Keep this pass within the range ending at occupiedCells.Length.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            weights[i] = // Write the indexed entry from the configured weight data into its indexed slot.
                1.0 / // Use this value as the numerator.
                grid.Densities[ // Use this denominator to scale the numerator.
                    occupiedCells[i]]; // Store the updated value for later work in this operation.

            total += weights[i]; // Accumulate this contribution in the running sum.
        } // Finish the current indexed update before advancing i.

        double draw = // Keep the draw local to the operation that uses it below.
            random.NextDouble() * // Draw the stochastic input from the current random source.
            total; // Use the running sum in the multiplicative term.

        int selectedCell = // Keep the selected cell local to the operation that uses it below.
            occupiedCells[^1]; // Provide the initial value for the selected cell.

        for (int i = 0; // Process the indexed range using i to select the current entry.
             i < occupiedCells.Length; // Keep this pass within the range ending at occupiedCells.Length.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            draw -= weights[i]; // Remove this contribution from the draw.

            if (draw <= 0.0) // Enter this case when the value reaches the lower side of the comparison boundary.
            { // Keep the work that depends on this condition within the guarded path.
                selectedCell = // Refresh the selected cell from the selected indexed value.
                    occupiedCells[i]; // Read the selected indexed value into the selected cell.
                break; // End the current traversal once this branch establishes its outcome.
            } // Rejoin the enclosing operation after handling this condition.
        } // Finish the current indexed update before advancing i.

        int[] members = // Keep the members local to the operation that uses it below.
            Enumerable.Range( // Compute members from the inputs supplied in the following call.
                    0, // Use this fixed numeric input at argument 1 of Range.
                    archive.Count) // Use archive's count as an input to Range.
                .Where( // Keep only entries that satisfy the specified predicate.
                    index => // Supply a callback that the enclosing operation invokes with its current input.
                        grid.CellIds[index] == // Evaluate the comparison used by this decision.
                        selectedCell) // Compare the preceding value against this reference.
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        return archive[ // Return the indexed entry from the donor or solution archive to the caller.
            members[ // Resolve the indexed position before reading or writing this collection entry.
                random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                    members.Length)]]; // Set the exclusive upper endpoint of the integer draw.
    } // Return the selected item or outcome before the caller applies the next update.

    public static MoCandidate Clone(MoCandidate source) // Expose the result of clone through the MoCandidate contract.
    { // Prepare the local state needed to produce the result of Clone.
        return new MoCandidate( // Package this path's result using MoCandidate.
            (double[])source.Position.Clone(), // Pass the value using the double[] representation expected at this point.
            (double[])source.Objectives.Clone()) // Pass the value using the double[] representation expected at this point.
        { // Supply the configuration values before the constructed object is used.
            Rank = source.Rank, // Set the constructed object's rank before using it.
            Crowding = source.Crowding, // Set the constructed object's crowding before using it.
            Fitness = source.Fitness, // Set the constructed object's fitness before using it.
            Velocity = // Set the constructed object's velocity before using it.
                source.Velocity is null // Select the next velocity through the condition below.
                    ? null // Use this value when the preceding condition holds.
                    : (double[])source.Velocity.Clone() // Use this alternative when the preceding condition fails.
        }; // Complete the initialized value before exposing it to subsequent work.
    } // End Clone after resolving its result or failure path.

    public static List<MultiobjectivePoint> ResultFront( // Expose the result of result front through the List<MultiobjectivePoint> contract.
        IReadOnlyList<MoCandidate> population, // Use the parent population supplied by the caller.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Prepare the local state needed to produce the result of ResultFront.
        List<List<MoCandidate>> fronts = // Keep the fronts local to the operation that uses it below.
            SortFronts( // Compute fronts from the inputs supplied in the following call.
                population, // Pass the parent population to SortFronts.
                senses); // Pass the directions for the objective coordinates to SortFronts.

        if (fronts.Count == 0) // Apply the case that requires these values to match.
            return new List<MultiobjectivePoint>(); // Package this path's result using List<MultiobjectivePoint>.

        return fronts[0] // Return the result produced by ToList directly to the caller.
            .Select( // Project each input entry to the form consumed by the next stage.
                candidate => // Use the candidate solution supplied by the caller.
                    new MultiobjectivePoint( // Construct the MultiobjectivePoint value consumed at this point.
                        candidate.Position, // Read the position value for MultiobjectivePoint.
                        candidate.Objectives)) // Read the objectives value for MultiobjectivePoint.
            .ToList(); // Materialize the sequence for stable indexed access or local changes.
    } // End ResultFront after resolving its result or failure path.

    public static double Normalize( // Expose the result of normalize through the double contract.
        double value, // Receive the value through the double contract.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of Normalize.
        return sense == OptimizationSense.Minimize // Choose the caller-visible result according to the condition below.
            ? value // Use this value when the preceding condition holds.
            : -value; // Use this alternative when the preceding condition fails.
    } // End Normalize after resolving its result or failure path.

    public static double Tchebycheff( // Expose the result of tchebycheff through the double contract.
        ReadOnlySpan<double> objectives, // Use the objective coordinates supplied by the caller.
        ReadOnlySpan<double> weights, // Use the configured weight data supplied by the caller.
        ReadOnlySpan<double> ideal, // Receive the ideal through the ReadOnlySpan<double> contract.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Prepare the local state needed to produce the result of Tchebycheff.
        double worst = // Keep the worst local to the operation that uses it below.
            double.NegativeInfinity; // Read the current negative infinity into the local worst.

        for (int i = 0; // Process the indexed range using i to select the current entry.
             i < objectives.Length; // Keep this pass within the range ending at objectives.Length.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            double normalized = // Keep the normalized local to the operation that uses it below.
                Normalize( // Compute normalized from the inputs supplied in the following call.
                    objectives[i], // Pass the selected entry from objectives to Normalize.
                    senses[i]); // Pass the selected entry from senses to Normalize.

            double weight = // Keep the weight local to the operation that uses it below.
                weights[i] <= 1e-12 // Resolve the configured weight data using the condition that selects the appropriate value.
                    ? 1e-6 // Use this value when the preceding condition holds.
                    : weights[i]; // Use this alternative when the preceding condition fails.

            worst = // Replace the worst with the value returned by Max.
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    worst, // Use this as the first value in the max comparison.
                    weight * // Use the configured weight data in the multiplicative term.
                    Math.Abs( // Use the magnitude so the sign does not affect this quantity.
                        normalized - // Use the normalized as the starting value of the difference.
                        ideal[i])); // Subtract this value from the first term.
        } // Finish the current indexed update before advancing i.

        return worst; // Pass the resulting worst back to the caller.
    } // End Tchebycheff after resolving its result or failure path.

    public static int GridDensity( // Expose the result of grid density through the int contract.
        IReadOnlyList<MoCandidate> archive, // Use the donor or solution archive supplied by the caller.
        MoCandidate candidate, // Use the candidate solution supplied by the caller.
        int divisions, // Receive the divisions through the int contract.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Prepare the local state needed to produce the result of GridDensity.
        GridSnapshot grid = // Keep the grid local to the operation that uses it below.
            BuildGrid( // Compute grid from the inputs supplied in the following call.
                archive, // Pass the donor or solution archive to BuildGrid.
                divisions, // Supply divisions as input 2 to BuildGrid.
                senses); // Pass the directions for the objective coordinates to BuildGrid.

        int candidateIndex = -1; // Record the candidate index for later lookup or update.

        for (int i = 0; i < archive.Count; i++) // Process the indexed range using i to select the current entry.
            if (ReferenceEquals( // Use the predicate's outcome to decide whether to enter the guarded work.
                    archive[i], // Pass the selected entry from archive to ReferenceEquals.
                    candidate)) // Pass the candidate solution to ReferenceEquals.
            { // Keep the work that depends on this condition within the guarded path.
                candidateIndex = i; // Set the candidate index for later work on this path.
                break; // End the current traversal once this branch establishes its outcome.
            } // Rejoin the enclosing operation after handling this condition.

        if (candidateIndex < 0) // Enter this case when the value reaches the lower side of the comparison boundary.
            return 0; // Report the fixed numeric outcome for this case.

        return grid.Densities[ // Select the indexed entry using the supplied position.
            grid.CellIds[ // Resolve the indexed position before reading or writing this collection entry.
                candidateIndex]]; // Return the result of this expression to the caller.
    } // End GridDensity after resolving its result or failure path.

    private sealed class GridSnapshot // Keep the state and operations for GridSnapshot together.
    { // Keep the implementation and owned state for GridSnapshot within this type.
        public int[] CellIds { get; init; } = // Expose the cell ids through this member.
            Array.Empty<int>(); // Expose the cell ids through the property's declared accessors.

        public Dictionary<int, int> Densities { get; init; } = // Expose the densities through this member.
            new(); // Start with a freshly constructed value using its default configuration.
    } // End the scope of the members that make up GridSnapshot.

    private static GridSnapshot BuildGrid( // Expose the result of build grid through the GridSnapshot contract.
        IReadOnlyList<MoCandidate> archive, // Use the donor or solution archive supplied by the caller.
        int divisions, // Receive the divisions through the int contract.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Prepare the local state needed to produce the result of BuildGrid.
        if (archive.Count == 0) // Apply the case that requires these values to match.
            return new GridSnapshot(); // Package this path's result using GridSnapshot.

        int objectives = senses.Count; // Keep the objectives local to the operation that uses it below.
        double[] minimum = new double[objectives]; // Keep the minimum local to the operation that uses it below.
        double[] maximum = new double[objectives]; // Keep the maximum local to the operation that uses it below.

        for (int objective = 0; // Index this pass using the objective coordinates as its boundary.
             objective < objectives; // Keep this pass within the range ending at objectives.
             objective++) // Advance the objective value after accounting for the current item.
        { // Process the current item selected by the objective index.
            double min = double.PositiveInfinity; // Keep the min local to the operation that uses it below.
            double max = double.NegativeInfinity; // Keep the max local to the operation that uses it below.

            for (int i = 0; // Process the indexed range using i to select the current entry.
                 i < archive.Count; // Keep this pass within the range ending at archive.Count.
                 i++) // Advance the traversal index only after processing the current entry.
            { // Process the current item selected by the i index.
                double value = // Keep the value local to the operation that uses it below.
                    Normalize( // Compute value from the inputs supplied in the following call.
                        archive[i].Objectives[objective], // Pass the selected entry from archive[i].Objectives to Normalize.
                        senses[objective]); // Pass the selected entry from senses to Normalize.

                if (value < min) min = value; // Enter this case when the value reaches the lower side of the comparison boundary.
                if (value > max) max = value; // Enter this case when the value reaches the upper side of the comparison boundary.
            } // Finish the current indexed update before advancing i.

            double span = max - min; // Keep the span local to the operation that uses it below.
            double margin = // Keep the margin local to the operation that uses it below.
                span <= 1e-12 // Resolve margin using the condition that selects the appropriate value.
                    ? 1.0 // Use this value when the preceding condition holds.
                    : 0.1 * span; // Use this alternative when the preceding condition fails.

            minimum[objective] = // Store this step's value in the selected entry of minimum.
                min - margin; // Compute the next selected buffer entry from the following expression.

            maximum[objective] = // Store this step's value in the selected entry of maximum.
                max + margin; // Compute the next selected buffer entry from the following expression.
        } // Finish the current indexed update before advancing objective.

        int[] ids = // Keep the ids local to the operation that uses it below.
            new int[archive.Count]; // Reserve the ordered storage for ids before its entries are used.

        Dictionary<int, int> densities = // Keep the densities local to the operation that uses it below.
            new(); // Construct the value used for densities before invoking its consumers.

        for (int i = 0; // Process the indexed range using i to select the current entry.
             i < archive.Count; // Keep this pass within the range ending at archive.Count.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            int id = 0; // Keep the id local to the operation that uses it below.
            int multiplier = 1; // Keep the multiplier local to the operation that uses it below.

            for (int objective = 0; // Index this pass using the objective coordinates as its boundary.
                 objective < objectives; // Keep this pass within the range ending at objectives.
                 objective++) // Advance the objective value after accounting for the current item.
            { // Process the current item selected by the objective index.
                int cell = // Keep the cell local to the operation that uses it below.
                    Cell( // Compute cell from the inputs supplied in the following call.
                        Normalize( // Use the value computed by Normalize as an input to Cell.
                            archive[i].Objectives[objective], // Pass the selected entry from archive[i].Objectives to Normalize.
                            senses[objective]), // Pass the selected entry from senses to Normalize.
                        minimum[objective], // Pass the selected entry from minimum to Cell.
                        maximum[objective], // Pass the selected entry from maximum to Cell.
                        divisions); // Supply divisions as input 4 to Cell.

                id += // Accumulate this contribution in the id.
                    multiplier * // Use the multiplier as a factor in the product.
                    cell; // Use the cell as a factor in the product.

                multiplier *= divisions; // Scale the multiplier before using it again.
            } // Finish the current indexed update before advancing objective.

            ids[i] = id; // Store this step's value in the selected entry of ids.

            if (densities.TryGetValue( // Use the predicate's outcome to decide whether to enter the guarded work.
                    id, // Supply id as input 1 to TryGetValue.
                    out int count)) // Receive the count produced by TryGetValue in this scope.
                densities[id] = // Store this step's value in the selected entry of densities.
                    count + 1; // Compute the next selected buffer entry from the following expression.
            else // Select the alternative path when the preceding guard does not hold.
                densities[id] = 1; // Store this step's value in the selected entry of densities.
        } // Finish the current indexed update before advancing i.

        return new GridSnapshot // Package this path's result using GridSnapshot.
        { // Supply the configuration values before the constructed object is used.
            CellIds = ids, // Set the constructed object's cell ids before using it.
            Densities = densities // Set the constructed object's densities before using it.
        }; // Complete the initialized value before exposing it to subsequent work.
    } // End BuildGrid after resolving its result or failure path.

    private static int Cell( // Expose the result of cell through the int contract.
        double value, // Receive the value through the double contract.
        double minimum, // Receive the minimum through the double contract.
        double maximum, // Receive the maximum through the double contract.
        int divisions) // Receive the divisions through the int contract.
    { // Prepare the local state needed to produce the result of Cell.
        if (maximum <= minimum) // Enter this case when the value reaches the lower side of the comparison boundary.
            return 0; // Report the fixed numeric outcome for this case.

        double scaled = // Keep the scaled local to the operation that uses it below.
            (value - minimum) / // Use this value as the numerator.
            (maximum - minimum); // Use this denominator to scale the numerator.

        return Math.Clamp( // Return the result of the operation configured by the following arguments.
            (int)Math.Floor( // Project this proposed value into the permitted interval.
                scaled * divisions), // Use the scaled result as input 1 to Floor.
            0, // Supply the smallest value admitted by the projection.
            divisions - 1); // Supply the largest value admitted by the projection.
    } // End Cell after resolving its result or failure path.

    private static bool SameObjectives( // Expose the result of same objectives through the bool contract.
        ReadOnlySpan<double> first, // Receive the first through the ReadOnlySpan<double> contract.
        ReadOnlySpan<double> second) // Receive the second through the ReadOnlySpan<double> contract.
    { // Prepare the local state needed to produce the result of SameObjectives.
        if (first.Length != second.Length) // Handle the case where the compared values differ.
            return false; // Report that the tested input shape does not satisfy this predicate.

        for (int i = 0; // Process the indexed range using i to select the current entry.
             i < first.Length; // Keep this pass within the range ending at first.Length.
             i++) // Advance the traversal index only after processing the current entry.
            if (Math.Abs( // Enter this case when the value reaches the upper side of the comparison boundary.
                    first[i] - // Use this value as the starting value of the difference.
                    second[i]) > 1e-12) // Subtract this value from the first term.
                return false; // Report the negative outcome for this path.

        return true; // Report the affirmative outcome for this path.
    } // End SameObjectives after resolving its result or failure path.
} // End the scope of the members that make up MultiobjectiveToolkit.
