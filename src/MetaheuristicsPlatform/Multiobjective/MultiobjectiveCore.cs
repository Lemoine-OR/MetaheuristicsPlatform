using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.

namespace MetaheuristicsPlatform.Multiobjective;

/// <summary>Writes the objective vector of a continuous candidate.</summary>
/// <param name="solution">Solution passed to the operation.</param>
/// <param name="objectives">Caller-owned buffer receiving the objective values.</param>
public delegate void ContinuousMultiobjectiveEvaluator(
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
public sealed class ContinuousMultiobjectiveOptimizationProblem :
    IContinuousMultiobjectiveOptimizationProblem
{ // Keep the implementation and owned state for ContinuousMultiobjectiveOptimizationProblem within this type.
    private readonly OptimizationSense[] _senses;
    private readonly ContinuousMultiobjectiveEvaluator _evaluator;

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
        ArgumentNullException.ThrowIfNull(searchSpace);
        ArgumentNullException.ThrowIfNull(objectiveSenses);
        ArgumentNullException.ThrowIfNull(evaluator); // Require the delegate that evaluates candidate quality.

        if (objectiveSenses.Count < 2)
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "A multiobjective problem requires at least two objectives.",
                nameof(objectiveSenses));

        SearchSpace = searchSpace;
        _senses = objectiveSenses.ToArray(); // Update the directions for the objective coordinates for the current search step.
        _evaluator = evaluator;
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
        if (solution.Length != SearchSpace.Dimension)
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Solution dimension does not match the search space.",
                nameof(solution));

        if (objectives.Length != ObjectiveCount)
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Objective vector has the wrong dimension.",
                nameof(objectives));

        _evaluator(solution, objectives);

        for (int i = 0; i < objectives.Length; i++) // Visit each element of objectives in index order.
            if (!double.IsFinite(objectives[i]))
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Multiobjective evaluation must return finite objective values.");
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
        ArgumentNullException.ThrowIfNull(solution);
        ArgumentNullException.ThrowIfNull(objectives);
        Solution = (double[])solution.Clone();
        Objectives = (double[])objectives.Clone();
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
        ArgumentNullException.ThrowIfNull(paretoFront);
        ParetoFront = paretoFront;
        Evaluations = evaluations;
        Iterations = iterations;
        Seed = seed;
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
public interface IMultiobjectiveOptimizer<in TParameters>
    where TParameters : IMetaheuristicParameters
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
        ArgumentNullException.ThrowIfNull(senses);

        if (left.Length != right.Length ||
            left.Length != senses.Count)
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Objective dimensions must agree.");

        bool leftBetter = false;
        bool rightBetter = false;

        for (int i = 0; i < left.Length; i++) // Visit each element of left in index order.
        { // Process the current item selected by the i index.
            if (senses[i] == OptimizationSense.Minimize)
            { // Keep the work that requires this condition separate from its alternative.
                if (left[i] < right[i]) leftBetter = true;
                else if (right[i] < left[i]) rightBetter = true;
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                if (left[i] > right[i]) leftBetter = true;
                else if (right[i] > left[i]) rightBetter = true;
            } // Finish the alternative path before continuing.

            if (leftBetter && rightBetter)
                return 0;
        } // Finish the current indexed update before advancing i.

        if (leftBetter == rightBetter) return 0;
        return leftBetter ? -1 : 1; // Choose the caller-visible result according to the condition below.
    } // End Compare after resolving its result or failure path.
} // End the scope of the members that make up ParetoDominance.

internal sealed class MoCandidate
{ // Keep the implementation and owned state for MoCandidate within this type.
    public MoCandidate(double[] position, double[] objectives)
    { // Establish the initial state of MoCandidate.
        Position = position;
        Objectives = objectives;
    } // Complete MoCandidate construction after its initialization steps.

    public double[] Position { get; }
    public double[] Objectives { get; }
    public int Rank { get; set; }
    public double Crowding { get; set; }
    public double Fitness { get; set; }
    public double[]? Velocity { get; set; }
} // End the scope of the members that make up MoCandidate.

internal static class MultiobjectiveToolkit
{ // Keep the implementation and owned state for MultiobjectiveToolkit within this type.
    public static IRandomSource CreateRandom(
        OptimizationOptions? options, // Use the configured execution controls supplied by the caller.
        out ulong seed) // Use the seed controlling the stochastic sequence supplied by the caller.
    { // Prepare the inputs and configuration assembled by CreateRandom.
        options ??= new OptimizationOptions();
        options.Validate();
        seed = options.Seed; // Update the seed controlling the stochastic sequence for the current search step.
        return options.RandomSourceFactory.Create(seed);
    } // Finish construction before returning the requested component or value.

    public static MoCandidate Evaluate(
        IContinuousMultiobjectiveOptimizationProblem problem, // Use the problem definition supplied by the caller.
        double[] position,
        ref int evaluations) // Allow this operation to update the objective-evaluation count in the caller.
    { // Keep the evaluation state and temporary results scoped to this call.
        double[] objectives = new double[problem.ObjectiveCount]; // Allocate storage for the objective coordinates before filling its entries.
        problem.Evaluate(position, objectives);
        evaluations++; // Advance the objective-evaluation count after accounting for the current item.
        return new MoCandidate(position, objectives); // Package this path's result using MoCandidate.
    } // Finish this evaluation path before returning control to the caller.

    public static List<MoCandidate> Initialize(
        IContinuousMultiobjectiveOptimizationProblem problem, // Use the problem definition supplied by the caller.
        int size,
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        ref int evaluations) // Allow this operation to update the objective-evaluation count in the caller.
    { // Prepare the state consumed by the first search update.
        List<MoCandidate> population = new(size);
        int dimension = problem.SearchSpace.Dimension; // Read the representation dimension from the configured search space.

        for (int i = 0; i < size; i++)
        { // Process the current item selected by the i index.
            double[] x = new double[dimension];
            problem.SearchSpace.Sample(random, x);
            population.Add(Evaluate(problem, x, ref evaluations));
        } // Finish the current indexed update before advancing i.

        return population; // Return the parent population to the caller.
    } // End initialization after setting up the initial search state.

    public static List<List<MoCandidate>> SortFronts(
        IReadOnlyList<MoCandidate> population, // Use the parent population supplied by the caller.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Prepare the local state needed to produce the result of SortFronts.
        int n = population.Count;
        List<int>[] dominates = new List<int>[n];
        int[] dominatedBy = new int[n];

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
            dominates[i] = new List<int>(); // Store this step's value in the selected entry of dominates.

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            for (int j = i + 1; j < n; j++)
            { // Process the current item selected by the j index.
                int comparison = ParetoDominance.Compare(
                    population[i].Objectives,
                    population[j].Objectives,
                    senses); // Interpret each objective coordinate in its own optimization direction.

                if (comparison < 0)
                { // Keep the work that requires this condition separate from its alternative.
                    dominates[i].Add(j);
                    dominatedBy[j]++;
                } // Finish the selected case before the common continuation.
                else if (comparison > 0)
                {
                    dominates[j].Add(i);
                    dominatedBy[i]++;
                }
            } // Finish the current indexed update before advancing j.
        } // Finish the current indexed update before advancing i.

        List<List<MoCandidate>> fronts = new();
        List<int> current = new();

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
            if (dominatedBy[i] == 0)
                current.Add(i);

        int rank = 0;

        while (current.Count > 0)
        { // Perform one pass while the loop condition still permits progress.
            List<MoCandidate> front = new(current.Count);
            List<int> next = new();

            foreach (int index in current)
            { // Handle the current index from the input sequence.
                population[index].Rank = rank;
                front.Add(population[index]);

                foreach (int dominated in dominates[index])
                { // Handle the current dominated from the input sequence.
                    dominatedBy[dominated]--;
                    if (dominatedBy[dominated] == 0)
                        next.Add(dominated);
                } // Finish the current dominated before advancing the sequence.
            } // Finish the current index before advancing the sequence.

            AssignCrowding(front, senses);
            fronts.Add(front);
            current = next; // Update the incumbent solution for the current search step.
            rank++;
        } // Return to the condition before attempting another pass.

        return fronts; // Pass the resulting fronts back to the caller.
    } // End SortFronts after resolving its result or failure path.

    public static void AssignCrowding(
        IList<MoCandidate> front,
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Limit intermediate state for AssignCrowding to the current operation.
        if (front.Count == 0)
            return;

        foreach (MoCandidate candidate in front)
            candidate.Crowding = 0.0;

        if (front.Count <= 2)
        { // Apply the case selected by the size of the inputs or current state.
            foreach (MoCandidate candidate in front)
                candidate.Crowding = double.PositiveInfinity;
            return; // Exit this path before performing the remaining work of the operation.
        } // Finish processing the size-dependent case.

        int objectiveCount = front[0].Objectives.Length; // Track the objective count separately from the candidate data.

        for (int objective = 0; objective < objectiveCount; objective++)
        { // Process the current item selected by the objective index.
            int index = objective;
            List<MoCandidate> ordered =
                front.OrderBy( // Compute ordered from the inputs supplied in the following call.
                    candidate => Normalize( // Use the candidate solution supplied by the caller.
                        candidate.Objectives[index],
                        senses[index]))
                    .ToList(); // Materialize the sequence for stable indexed access or local changes.

            ordered[0].Crowding = double.PositiveInfinity;
            ordered[^1].Crowding = double.PositiveInfinity;

            double minimum = Normalize(
                ordered[0].Objectives[index],
                senses[index]);

            double maximum = Normalize(
                ordered[^1].Objectives[index],
                senses[index]);

            double span = maximum - minimum;
            if (span <= 0.0)
                continue; // Leave this entry out of the remaining work for the current pass.

            for (int i = 1; i < ordered.Count - 1; i++)
            { // Process the current item selected by the i index.
                if (double.IsPositiveInfinity(ordered[i].Crowding))
                    continue; // Leave this entry out of the remaining work for the current pass.

                double previous = Normalize(
                    ordered[i - 1].Objectives[index],
                    senses[index]);

                double next = Normalize(
                    ordered[i + 1].Objectives[index],
                    senses[index]);

                ordered[i].Crowding += (next - previous) / span;
            } // Finish the current indexed update before advancing i.
        } // Finish the current indexed update before advancing objective.
    } // Return control to the caller after AssignCrowding completes.

    public static List<MoCandidate> NsgaEnvironmentalSelection(
        IReadOnlyList<MoCandidate> candidates,
        int size,
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Prepare the local state needed to produce the result of NsgaEnvironmentalSelection.
        List<MoCandidate> selected = new(size);

        foreach (List<MoCandidate> front in SortFronts(candidates, senses))
        { // Handle the current front from the input sequence.
            if (selected.Count + front.Count <= size)
            { // Apply the case selected by the size of the inputs or current state.
                selected.AddRange(front);
                continue; // Leave this entry out of the remaining work for the current pass.
            } // Finish processing the size-dependent case.

            selected.AddRange(
                front.OrderByDescending(candidate => candidate.Crowding)
                    .Take(size - selected.Count));

            break;
        } // Finish the current front before advancing the sequence.

        SortFronts(selected, senses);
        return selected; // Pass the resulting selected back to the caller.
    } // End NsgaEnvironmentalSelection after resolving its result or failure path.

    public static MoCandidate Tournament(
        IReadOnlyList<MoCandidate> population, // Use the parent population supplied by the caller.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Prepare the local state needed to produce the result of Tournament.
        MoCandidate first =
            population[random.NextInt32(population.Count)];

        MoCandidate second =
            population[random.NextInt32(population.Count)];

        if (first.Rank != second.Rank)
            return first.Rank < second.Rank ? first : second; // Choose the caller-visible result according to the condition below.

        if (first.Crowding != second.Crowding)
            return first.Crowding > second.Crowding ? first : second; // Choose the caller-visible result according to the condition below.

        return random.NextDouble() < 0.5 ? first : second; // Choose the caller-visible result according to the condition below.
    } // End Tournament after resolving its result or failure path.

    public static double[] SbxChild(
        ReadOnlySpan<double> firstParent,
        ReadOnlySpan<double> secondParent,
        IBoundedContinuousSearchSpace space,
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        double crossoverProbability,
        double distributionIndex) // Use the caller's distribution index to scope this operation.
    { // Prepare the local state needed to produce the result of SbxChild.
        double[] child = firstParent.ToArray();

        if (random.NextDouble() > crossoverProbability)
            return child; // Pass the resulting child back to the caller.

        ReadOnlySpan<double> lower = space.LowerBounds;
        ReadOnlySpan<double> upper = space.UpperBounds;

        for (int coordinate = 0; // Walk the decision coordinates in representation order.
             coordinate < child.Length; // Keep this pass within the range ending at child.Length.
             coordinate++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the coordinate index.
            if (random.NextDouble() > 0.5 ||
                Math.Abs(
                    firstParent[coordinate] -
                    secondParent[coordinate]) <= 1e-14)
                continue; // Leave this entry out of the remaining work for the current pass.

            double y1 = Math.Min(
                firstParent[coordinate], // Use this as the first value in the min comparison.
                secondParent[coordinate]); // Compare against this second value before choosing the min.

            double y2 = Math.Max(
                firstParent[coordinate], // Use this as the first value in the max comparison.
                secondParent[coordinate]); // Compare against this second value before choosing the max.

            double draw = random.NextDouble();

            double beta =
                1.0 +
                2.0 *
                (y1 - lower[coordinate]) /
                (y2 - y1);

            double alpha =
                2.0 -
                Math.Pow( // Apply the specified exponent to the supplied base.
                    beta,
                    -(distributionIndex + 1.0));

            double betaQ =
                draw <= 1.0 / alpha // Resolve beta q using the condition that selects the appropriate value.
                    ? Math.Pow(
                        draw * alpha,
                        1.0 / (distributionIndex + 1.0))
                    : Math.Pow(
                        1.0 / (2.0 - draw * alpha),
                        1.0 / (distributionIndex + 1.0));

            double firstChild =
                0.5 *
                ((y1 + y2) -
                 betaQ * (y2 - y1));

            beta =
                1.0 +
                2.0 *
                (upper[coordinate] - y2) /
                (y2 - y1);

            alpha =
                2.0 -
                Math.Pow( // Apply the specified exponent to the supplied base.
                    beta,
                    -(distributionIndex + 1.0));

            betaQ =
                draw <= 1.0 / alpha
                    ? Math.Pow(
                        draw * alpha,
                        1.0 / (distributionIndex + 1.0))
                    : Math.Pow(
                        1.0 / (2.0 - draw * alpha),
                        1.0 / (distributionIndex + 1.0));

            double secondChild =
                0.5 *
                ((y1 + y2) +
                 betaQ * (y2 - y1));

            firstChild =
                Math.Clamp( // Project the value into the lower and upper limits supplied below.
                    firstChild, // Project this proposed value into the permitted interval.
                    lower[coordinate], // Supply the smallest value admitted by the projection.
                    upper[coordinate]); // Supply the largest value admitted by the projection.

            secondChild =
                Math.Clamp( // Project the value into the lower and upper limits supplied below.
                    secondChild, // Project this proposed value into the permitted interval.
                    lower[coordinate], // Supply the smallest value admitted by the projection.
                    upper[coordinate]); // Supply the largest value admitted by the projection.

            child[coordinate] = // Store this step's value in the selected entry of child.
                random.NextDouble() < 0.5
                    ? firstChild
                    : secondChild;
        } // Finish the current indexed update before advancing coordinate.

        return child; // Pass the resulting child back to the caller.
    } // End SbxChild after resolving its result or failure path.

    public static void PolynomialMutate(
        Span<double> position,
        IBoundedContinuousSearchSpace space,
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        double probability,
        double distributionIndex) // Use the caller's distribution index to scope this operation.
    { // Limit intermediate state for PolynomialMutate to the current operation.
        ReadOnlySpan<double> lower = space.LowerBounds;
        ReadOnlySpan<double> upper = space.UpperBounds;

        for (int coordinate = 0; // Walk the decision coordinates in representation order.
             coordinate < position.Length; // Keep this pass within the range ending at position.Length.
             coordinate++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the coordinate index.
            if (random.NextDouble() > probability)
                continue; // Leave this entry out of the remaining work for the current pass.

            double width =
                upper[coordinate] -
                lower[coordinate]; // Use the indexed entry from the lower bound as the reference being subtracted.

            if (width <= 0.0)
                continue; // Leave this entry out of the remaining work for the current pass.

            double delta1 =
                (position[coordinate] -
                 lower[coordinate]) / // Use the indexed entry from the lower bound as the reference being subtracted.
                width;

            double delta2 =
                (upper[coordinate] -
                 position[coordinate]) /
                width;

            double draw = random.NextDouble();
            double mutationPower =
                1.0 /
                (distributionIndex + 1.0);

            double delta;

            if (draw <= 0.5)
            { // Keep the work that requires this condition separate from its alternative.
                double xy = 1.0 - delta1;
                double value =
                    2.0 * draw +
                    (1.0 - 2.0 * draw) *
                    Math.Pow( // Apply the specified exponent to the supplied base.
                        xy,
                        distributionIndex + 1.0);

                delta =
                    Math.Pow( // Apply the specified exponent to the supplied base.
                        value,
                        mutationPower) -
                    1.0;
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                double xy = 1.0 - delta2;
                double value =
                    2.0 * (1.0 - draw) +
                    2.0 * (draw - 0.5) *
                    Math.Pow( // Apply the specified exponent to the supplied base.
                        xy,
                        distributionIndex + 1.0);

                delta =
                    1.0 -
                    Math.Pow( // Apply the specified exponent to the supplied base.
                        value,
                        mutationPower);
            } // Finish the alternative path before continuing.

            position[coordinate] = // Store this step's value in the selected entry of position.
                Math.Clamp( // Project the value into the lower and upper limits supplied below.
                    position[coordinate] + // Project this proposed value into the permitted interval.
                    delta * width,
                    lower[coordinate], // Supply the smallest value admitted by the projection.
                    upper[coordinate]); // Supply the largest value admitted by the projection.
        } // Finish the current indexed update before advancing coordinate.
    } // Return control to the caller after PolynomialMutate completes.

    public static bool InsertArchive(
        List<MoCandidate> archive, // Use the donor or solution archive supplied by the caller.
        MoCandidate candidate, // Use the candidate solution supplied by the caller.
        int capacity,
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Prepare the local state needed to produce the result of InsertArchive.
        for (int i = archive.Count - 1; i >= 0; i--)
        { // Process the current item selected by the i index.
            int comparison =
                ParetoDominance.Compare( // Compute comparison from the inputs supplied in the following call.
                    candidate.Objectives,
                    archive[i].Objectives,
                    senses); // Interpret each objective coordinate in its own optimization direction.

            if (comparison > 0)
                return false;

            if (comparison < 0)
                archive.RemoveAt(i);
            else if (SameObjectives(
                         candidate.Objectives,
                         archive[i].Objectives))
                return false;
        } // Finish the current indexed update before advancing i.

        archive.Add(Clone(candidate));

        if (archive.Count > capacity)
        { // Apply the case selected by the size of the inputs or current state.
            AssignCrowding(archive, senses);

            int removeIndex = // Record the remove index for later lookup or update.
                Enumerable.Range(0, archive.Count)
                    .OrderBy(
                        index =>
                            archive[index].Crowding)
                    .First();

            archive.RemoveAt(removeIndex);
        } // Finish processing the size-dependent case.

        return true;
    } // End InsertArchive after resolving its result or failure path.

    public static bool InsertGridArchive(
        List<MoCandidate> archive, // Use the donor or solution archive supplied by the caller.
        MoCandidate candidate, // Use the candidate solution supplied by the caller.
        int capacity,
        int divisions,
        IReadOnlyList<OptimizationSense> senses, // Carry one optimization direction per objective coordinate.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Prepare the local state needed to produce the result of InsertGridArchive.
        for (int i = archive.Count - 1; i >= 0; i--)
        { // Process the current item selected by the i index.
            int comparison =
                ParetoDominance.Compare( // Compute comparison from the inputs supplied in the following call.
                    candidate.Objectives,
                    archive[i].Objectives,
                    senses); // Interpret each objective coordinate in its own optimization direction.

            if (comparison > 0)
                return false;

            if (comparison < 0)
                archive.RemoveAt(i);
            else if (SameObjectives(
                         candidate.Objectives,
                         archive[i].Objectives))
                return false;
        } // Finish the current indexed update before advancing i.

        archive.Add(Clone(candidate));

        while (archive.Count > capacity)
        { // Perform one pass while the loop condition still permits progress.
            GridSnapshot grid =
                BuildGrid( // Compute grid from the inputs supplied in the following call.
                    archive, // Pass the donor or solution archive to BuildGrid.
                    divisions,
                    senses); // Pass the directions for the objective coordinates to BuildGrid.

            int maximumDensity =
                grid.Densities.Values.Max();

            int[] crowdedCells =
                grid.Densities
                    .Where(
                        pair =>
                            pair.Value ==
                            maximumDensity)
                    .Select(pair => pair.Key)
                    .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

            int chosenCell =
                crowdedCells[
                    random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                        crowdedCells.Length)]; // Set the exclusive upper endpoint of the integer draw.

            int[] occupants =
                Enumerable.Range( // Compute occupants from the inputs supplied in the following call.
                        0,
                        archive.Count)
                    .Where(
                        index =>
                            grid.CellIds[index] ==
                            chosenCell)
                    .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

            archive.RemoveAt(
                occupants[
                    random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                        occupants.Length)]); // Set the exclusive upper endpoint of the integer draw.
        } // Return to the condition before attempting another pass.

        return true;
    } // End InsertGridArchive after resolving its result or failure path.

    public static MoCandidate SelectAdaptiveGridLeader(
        IReadOnlyList<MoCandidate> archive, // Use the donor or solution archive supplied by the caller.
        int divisions,
        IReadOnlyList<OptimizationSense> senses, // Carry one optimization direction per objective coordinate.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        if (archive.Count == 0)
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Adaptive-grid archive cannot be empty.");

        GridSnapshot grid =
            BuildGrid( // Compute grid from the inputs supplied in the following call.
                archive, // Pass the donor or solution archive to BuildGrid.
                divisions,
                senses); // Pass the directions for the objective coordinates to BuildGrid.

        int[] occupiedCells =
            grid.Densities.Keys
                .OrderBy(value => value)
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        double[] weights = // Allocate storage for the configured weight data before filling its entries.
            new double[occupiedCells.Length]; // Allocate the array that will hold the configured weight data.

        double total = 0.0; // Initialize the running sum before accumulating contributions.

        for (int i = 0;
             i < occupiedCells.Length; // Keep this pass within the range ending at occupiedCells.Length.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            weights[i] = // Write the indexed entry from the configured weight data into its indexed slot.
                1.0 /
                grid.Densities[
                    occupiedCells[i]];

            total += weights[i]; // Accumulate this contribution in the running sum.
        } // Finish the current indexed update before advancing i.

        double draw =
            random.NextDouble() *
            total; // Use the running sum in the multiplicative term.

        int selectedCell =
            occupiedCells[^1];

        for (int i = 0;
             i < occupiedCells.Length; // Keep this pass within the range ending at occupiedCells.Length.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            draw -= weights[i];

            if (draw <= 0.0)
            {
                selectedCell =
                    occupiedCells[i];
                break; // End the current traversal once this branch establishes its outcome.
            }
        } // Finish the current indexed update before advancing i.

        int[] members =
            Enumerable.Range( // Compute members from the inputs supplied in the following call.
                    0,
                    archive.Count)
                .Where(
                    index =>
                        grid.CellIds[index] ==
                        selectedCell)
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        return archive[ // Return the indexed entry from the donor or solution archive to the caller.
            members[
                random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                    members.Length)]]; // Set the exclusive upper endpoint of the integer draw.
    } // Return the selected item or outcome before the caller applies the next update.

    public static MoCandidate Clone(MoCandidate source)
    { // Prepare the local state needed to produce the result of Clone.
        return new MoCandidate( // Package this path's result using MoCandidate.
            (double[])source.Position.Clone(),
            (double[])source.Objectives.Clone())
        { // Supply the configuration values before the constructed object is used.
            Rank = source.Rank, // Set the constructed object's rank before using it.
            Crowding = source.Crowding, // Set the constructed object's crowding before using it.
            Fitness = source.Fitness, // Set the constructed object's fitness before using it.
            Velocity = // Set the constructed object's velocity before using it.
                source.Velocity is null
                    ? null
                    : (double[])source.Velocity.Clone()
        }; // Complete the initialized value before exposing it to subsequent work.
    } // End Clone after resolving its result or failure path.

    public static List<MultiobjectivePoint> ResultFront(
        IReadOnlyList<MoCandidate> population, // Use the parent population supplied by the caller.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Prepare the local state needed to produce the result of ResultFront.
        List<List<MoCandidate>> fronts =
            SortFronts( // Compute fronts from the inputs supplied in the following call.
                population, // Pass the parent population to SortFronts.
                senses); // Pass the directions for the objective coordinates to SortFronts.

        if (fronts.Count == 0)
            return new List<MultiobjectivePoint>(); // Package this path's result using List<MultiobjectivePoint>.

        return fronts[0]
            .Select(
                candidate => // Use the candidate solution supplied by the caller.
                    new MultiobjectivePoint(
                        candidate.Position,
                        candidate.Objectives))
            .ToList(); // Materialize the sequence for stable indexed access or local changes.
    } // End ResultFront after resolving its result or failure path.

    public static double Normalize(
        double value,
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of Normalize.
        return sense == OptimizationSense.Minimize // Choose the caller-visible result according to the condition below.
            ? value
            : -value;
    } // End Normalize after resolving its result or failure path.

    public static double Tchebycheff(
        ReadOnlySpan<double> objectives, // Use the objective coordinates supplied by the caller.
        ReadOnlySpan<double> weights, // Use the configured weight data supplied by the caller.
        ReadOnlySpan<double> ideal,
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Prepare the local state needed to produce the result of Tchebycheff.
        double worst =
            double.NegativeInfinity;

        for (int i = 0;
             i < objectives.Length; // Keep this pass within the range ending at objectives.Length.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            double normalized =
                Normalize( // Compute normalized from the inputs supplied in the following call.
                    objectives[i],
                    senses[i]);

            double weight =
                weights[i] <= 1e-12 // Resolve the configured weight data using the condition that selects the appropriate value.
                    ? 1e-6
                    : weights[i];

            worst =
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    worst, // Use this as the first value in the max comparison.
                    weight * // Use the configured weight data in the multiplicative term.
                    Math.Abs(
                        normalized -
                        ideal[i]));
        } // Finish the current indexed update before advancing i.

        return worst; // Pass the resulting worst back to the caller.
    } // End Tchebycheff after resolving its result or failure path.

    public static int GridDensity(
        IReadOnlyList<MoCandidate> archive, // Use the donor or solution archive supplied by the caller.
        MoCandidate candidate, // Use the candidate solution supplied by the caller.
        int divisions,
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Prepare the local state needed to produce the result of GridDensity.
        GridSnapshot grid =
            BuildGrid( // Compute grid from the inputs supplied in the following call.
                archive, // Pass the donor or solution archive to BuildGrid.
                divisions,
                senses); // Pass the directions for the objective coordinates to BuildGrid.

        int candidateIndex = -1; // Record the candidate index for later lookup or update.

        for (int i = 0; i < archive.Count; i++)
            if (ReferenceEquals(
                    archive[i],
                    candidate)) // Pass the candidate solution to ReferenceEquals.
            {
                candidateIndex = i;
                break; // End the current traversal once this branch establishes its outcome.
            }

        if (candidateIndex < 0)
            return 0;

        return grid.Densities[
            grid.CellIds[
                candidateIndex]];
    } // End GridDensity after resolving its result or failure path.

    private sealed class GridSnapshot
    { // Keep the implementation and owned state for GridSnapshot within this type.
        public int[] CellIds { get; init; } =
            Array.Empty<int>();

        public Dictionary<int, int> Densities { get; init; } =
            new(); // Start with a freshly constructed value using its default configuration.
    } // End the scope of the members that make up GridSnapshot.

    private static GridSnapshot BuildGrid(
        IReadOnlyList<MoCandidate> archive, // Use the donor or solution archive supplied by the caller.
        int divisions,
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Prepare the local state needed to produce the result of BuildGrid.
        if (archive.Count == 0)
            return new GridSnapshot(); // Package this path's result using GridSnapshot.

        int objectives = senses.Count;
        double[] minimum = new double[objectives];
        double[] maximum = new double[objectives];

        for (int objective = 0; // Index this pass using the objective coordinates as its boundary.
             objective < objectives; // Keep this pass within the range ending at objectives.
             objective++) // Advance the objective value after accounting for the current item.
        { // Process the current item selected by the objective index.
            double min = double.PositiveInfinity;
            double max = double.NegativeInfinity;

            for (int i = 0;
                 i < archive.Count; // Keep this pass within the range ending at archive.Count.
                 i++) // Advance the traversal index only after processing the current entry.
            { // Process the current item selected by the i index.
                double value =
                    Normalize( // Compute value from the inputs supplied in the following call.
                        archive[i].Objectives[objective],
                        senses[objective]);

                if (value < min) min = value;
                if (value > max) max = value;
            } // Finish the current indexed update before advancing i.

            double span = max - min;
            double margin =
                span <= 1e-12 // Resolve margin using the condition that selects the appropriate value.
                    ? 1.0
                    : 0.1 * span;

            minimum[objective] = // Store this step's value in the selected entry of minimum.
                min - margin;

            maximum[objective] = // Store this step's value in the selected entry of maximum.
                max + margin;
        } // Finish the current indexed update before advancing objective.

        int[] ids =
            new int[archive.Count]; // Reserve the ordered storage for ids before its entries are used.

        Dictionary<int, int> densities =
            new(); // Construct the value used for densities before invoking its consumers.

        for (int i = 0;
             i < archive.Count; // Keep this pass within the range ending at archive.Count.
             i++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the i index.
            int id = 0;
            int multiplier = 1;

            for (int objective = 0; // Index this pass using the objective coordinates as its boundary.
                 objective < objectives; // Keep this pass within the range ending at objectives.
                 objective++) // Advance the objective value after accounting for the current item.
            { // Process the current item selected by the objective index.
                int cell =
                    Cell( // Compute cell from the inputs supplied in the following call.
                        Normalize(
                            archive[i].Objectives[objective],
                            senses[objective]),
                        minimum[objective],
                        maximum[objective],
                        divisions);

                id +=
                    multiplier *
                    cell;

                multiplier *= divisions;
            } // Finish the current indexed update before advancing objective.

            ids[i] = id; // Store this step's value in the selected entry of ids.

            if (densities.TryGetValue(
                    id,
                    out int count))
                densities[id] = // Store this step's value in the selected entry of densities.
                    count + 1;
            else // Select the alternative path when the preceding guard does not hold.
                densities[id] = 1; // Store this step's value in the selected entry of densities.
        } // Finish the current indexed update before advancing i.

        return new GridSnapshot // Package this path's result using GridSnapshot.
        { // Supply the configuration values before the constructed object is used.
            CellIds = ids, // Set the constructed object's cell ids before using it.
            Densities = densities // Set the constructed object's densities before using it.
        }; // Complete the initialized value before exposing it to subsequent work.
    } // End BuildGrid after resolving its result or failure path.

    private static int Cell(
        double value,
        double minimum,
        double maximum,
        int divisions)
    { // Prepare the local state needed to produce the result of Cell.
        if (maximum <= minimum)
            return 0;

        double scaled =
            (value - minimum) /
            (maximum - minimum);

        return Math.Clamp( // Return the result of the operation configured by the following arguments.
            (int)Math.Floor( // Project this proposed value into the permitted interval.
                scaled * divisions),
            0, // Supply the smallest value admitted by the projection.
            divisions - 1); // Supply the largest value admitted by the projection.
    } // End Cell after resolving its result or failure path.

    private static bool SameObjectives(
        ReadOnlySpan<double> first,
        ReadOnlySpan<double> second)
    { // Prepare the local state needed to produce the result of SameObjectives.
        if (first.Length != second.Length)
            return false; // Report that the tested input shape does not satisfy this predicate.

        for (int i = 0;
             i < first.Length; // Keep this pass within the range ending at first.Length.
             i++) // Advance the traversal index only after processing the current entry.
            if (Math.Abs(
                    first[i] -
                    second[i]) > 1e-12)
                return false;

        return true;
    } // End SameObjectives after resolving its result or failure path.
} // End the scope of the members that make up MultiobjectiveToolkit.
