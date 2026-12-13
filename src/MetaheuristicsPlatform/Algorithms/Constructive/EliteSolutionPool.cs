using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Constructive;

/// <summary>
/// Fixed-capacity quality/diversity elite pool for GRASP path relinking.
/// Stored solutions are owned clones.
/// </summary>
public sealed class EliteSolutionPool<TSolution>
{ // Keep the implementation and owned state for EliteSolutionPool within this type.
    private readonly TSolution[] _solutions;
    private readonly double[] _fitness;
    private readonly int _minimumDistance;
    private readonly IPathRelinkingDistance<TSolution> _distance;
    private readonly IOptimizationProblem<TSolution> _problem;
    private readonly ISolutionCloner<TSolution> _solutionCloner;
    private int _count;

    /// <summary>Creates a fixed-capacity elite pool.</summary>
    public EliteSolutionPool( // Creates a fixed-capacity elite pool.
        int capacity,
        int minimumDistance,
        IPathRelinkingDistance<TSolution> distance,
        IOptimizationProblem<TSolution> problem,
        ISolutionCloner<TSolution> solutionCloner)
    { // Establish the initial state of EliteSolutionPool.
        if (capacity <= 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(capacity));
        } // Continue into the operation only when the guard permits it.

        if (minimumDistance <= 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(minimumDistance));
        } // Continue into the operation only when the guard permits it.

        _distance = // Update the computed distance for the current search step.
            distance ?? throw new ArgumentNullException(nameof(distance));
        _problem = // Update the problem definition for the current search step.
            problem ?? throw new ArgumentNullException(nameof(problem));
        _solutionCloner = // Update the solution snapshot policy for the current search step.
            solutionCloner ?? throw new ArgumentNullException(nameof(solutionCloner));

        _minimumDistance = minimumDistance;
        _solutions = new TSolution[capacity];
        _fitness = new double[capacity]; // Update the fitness data for the current search step.
    } // Complete EliteSolutionPool construction after its initialization steps.

    /// <summary>Number of entries the storage can hold.</summary>
    public int Capacity => _solutions.Length; // Number of entries the storage can hold.

    /// <summary>Number of entries currently represented by the component.</summary>
    public int Count => _count; // Number of entries currently represented by the component.

    /// <summary>
    /// Ordinary online GRASP elite admission. When full, a better diverse candidate
    /// replaces the current worst retained elite.
    /// </summary>
    public bool TryAdd(
        in TSolution solution, // Inspect the current solution without replacing the caller's value.
        double fitness,
        out bool replaced)
    { // Attempt the operation while keeping an explicit outcome for the caller.
        ValidateFitness(fitness);
        replaced = false;

        int exactDuplicate =
            FindExactDuplicate(in solution);

        if (exactDuplicate >= 0)
        {
            return ReplaceDuplicateIfBetter(
                exactDuplicate,
                in solution, // Pass the solution representation to ReplaceDuplicateIfBetter.
                fitness, // Pass the fitness data to ReplaceDuplicateIfBetter.
                out replaced);
        }

        if (_count < Capacity)
        {
            if (!IsSufficientlyDiverse(
                    in solution, // Pass the solution representation to IsSufficientlyDiverse.
                    excludedIndex: -1))
            {
                return false;
            }

            AddOwned(in solution, fitness);
            return true;
        }

        int worstIndex =
            FindWorstIndex();

        if (!_problem.Sense.IsBetter(
                fitness, // Pass the fitness data to IsBetter.
                _fitness[worstIndex]))
        { // Enter the replacement path only for a better objective under the configured sense.
            return false;
        } // Keep the improvement update within the successful comparison branch.

        if (!IsSufficientlyDiverse(
                in solution, // Pass the solution representation to IsSufficientlyDiverse.
                worstIndex))
        {
            return false;
        }

        ReplaceOwned(
            worstIndex,
            in solution, // Pass the solution representation to ReplaceOwned.
            fitness); // Pass the fitness data to ReplaceOwned.

        replaced = true;
        return true;
    } // Return the outcome after resolving the method's success and failure paths.

    /// <summary>
    /// Evolutionary path-relinking population admission following the
    /// Resende-Werneck quality/diversity replacement policy.
    /// </summary>
    public bool TryAddEvolutionary(
        in TSolution solution, // Inspect the current solution without replacing the caller's value.
        double fitness,
        out bool replaced)
    { // Attempt the operation while keeping an explicit outcome for the caller.
        ValidateFitness(fitness);
        replaced = false;

        int exactDuplicate =
            FindExactDuplicate(in solution);

        if (exactDuplicate >= 0)
        {
            return ReplaceDuplicateIfBetter(
                exactDuplicate,
                in solution, // Pass the solution representation to ReplaceDuplicateIfBetter.
                fitness, // Pass the fitness data to ReplaceDuplicateIfBetter.
                out replaced);
        }

        if (_count < Capacity)
        {
            if (!IsSufficientlyDiverse(
                    in solution, // Pass the solution representation to IsSufficientlyDiverse.
                    excludedIndex: -1))
            {
                return false;
            }

            AddOwned(in solution, fitness);
            return true;
        }

        int bestIndex =
            FindBestIndex();
        int worstIndex =
            FindWorstIndex();

        bool improvesBest =
            _problem.Sense.IsBetter(
                fitness, // Pass the fitness data to IsBetter.
                _fitness[bestIndex]);

        bool improvesWorst =
            _problem.Sense.IsBetter(
                fitness, // Pass the fitness data to IsBetter.
                _fitness[worstIndex]);

        if (!improvesBest && !improvesWorst)
        {
            return false;
        }

        if (!improvesBest &&
            !IsSufficientlyDiverse(
                in solution, // Pass the solution representation to IsSufficientlyDiverse.
                excludedIndex: -1))
        {
            return false;
        }

        int replacementIndex = -1;
        int closestDistance = int.MaxValue;

        for (int i = 0; i < _count; i++)
        { // Process the current item selected by the i index.
            if (_problem.Sense.IsBetter(
                    _fitness[i],
                    fitness)) // Pass the fitness data to IsBetter.
            { // Enter the replacement path only for a better objective under the configured sense.
                continue;
            } // Keep the improvement update within the successful comparison branch.

            int distance = // Compute the computed distance once for the operations that follow.
                GetValidatedDistance( // Compute the computed distance using the operation and inputs below.
                    in solution, // Use the solution representation as an input to the comparison.
                    in _solutions[i]);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                replacementIndex = i;
            }
        } // Finish the current indexed update before advancing i.

        if (replacementIndex < 0)
        {
            return false;
        }

        ReplaceOwned(
            replacementIndex,
            in solution, // Pass the solution representation to ReplaceOwned.
            fitness); // Pass the fitness data to ReplaceOwned.

        replaced = true;
        return true;
    } // Return the outcome after resolving the method's success and failure paths.

    /// <summary>Returns the best retained elite and its stored objective value.</summary>
    public bool TryGetBest( // Returns the best retained elite and its stored objective value.
        out TSolution solution,
        out double fitness)
    { // Attempt the operation while keeping an explicit outcome for the caller.
        if (_count == 0)
        {
            solution = default!; // Update the solution representation for the current search step.
            fitness = double.NaN; // Update the fitness data for the current search step.
            return false;
        }

        int index =
            FindBestIndex();

        solution = _solutions[index]; // Load the solution representation from the selected buffer position.
        fitness = _fitness[index]; // Load the fitness data from the selected buffer position.
        return true;
    } // Return the outcome after resolving the method's success and failure paths.

    /// <summary>
    /// Returns one retained elite by slot index. Treat the returned solution as read-only.
    /// </summary>
    public void GetAt( // Returns one retained elite by slot index. Treat the returned solution as read-only.
        int index,
        out TSolution solution,
        out double fitness)
    { // Resolve the requested value from the available inputs and state.
        if ((uint)index >= (uint)_count)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(index));
        } // Continue into the operation only when the guard permits it.

        solution = _solutions[index]; // Load the solution representation from the selected buffer position.
        fitness = _fitness[index]; // Load the fitness data from the selected buffer position.
    } // End the lookup after resolving the requested value or its failure path.

    /// <summary>
    /// Selects uniformly among elite solutions distinct from the initiating solution.
    /// Reservoir sampling avoids a temporary candidate list.
    /// </summary>
    public bool TrySelectGuide(
        in TSolution initiatingSolution,
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        out TSolution guidingSolution) =>
        TrySelectGuide(
            in initiatingSolution,
            random, // Continue sampling from the stream supplied by the caller.
            out guidingSolution,
            out _);

    /// <summary>
    /// Selects a distinct guide and returns the objective value already stored with it.
    /// </summary>
    public bool TrySelectGuide( // Selects a distinct guide and returns the objective value already stored with it.
        in TSolution initiatingSolution,
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        out TSolution guidingSolution,
        out double guidingFitness)
    { // Attempt the operation while keeping an explicit outcome for the caller.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        int eligible = 0;
        int selectedIndex = -1;

        for (int i = 0; i < _count; i++)
        { // Process the current item selected by the i index.
            if (GetValidatedDistance(
                    in initiatingSolution,
                    in _solutions[i]) == 0)
            {
                continue;
            }

            eligible++;

            if (random.NextInt32(eligible) == 0)
            {
                selectedIndex = i;
            }
        } // Finish the current indexed update before advancing i.

        if (selectedIndex < 0)
        {
            guidingSolution = default!;
            guidingFitness = double.NaN;
            return false;
        }

        guidingSolution = _solutions[selectedIndex];
        guidingFitness = _fitness[selectedIndex];
        return true;
    } // Return the outcome after resolving the method's success and failure paths.

    internal EliteSolutionPool<TSolution> CreateEmptySibling() =>
        new(
            Capacity,
            _minimumDistance,
            _distance,
            _problem,
            _solutionCloner);

    private int FindExactDuplicate(
        in TSolution solution) // Inspect the current solution without replacing the caller's value.
    {
        for (int i = 0; i < _count; i++)
        { // Process the current item selected by the i index.
            if (GetValidatedDistance(
                    in solution, // Use the solution representation as an input to the comparison.
                    in _solutions[i]) == 0)
            {
                return i;
            }
        } // Finish the current indexed update before advancing i.

        return -1;
    }

    private int FindBestIndex()
    {
        int bestIndex = 0;

        for (int i = 1; i < _count; i++)
        { // Process the current item selected by the i index.
            if (_problem.Sense.IsBetter(
                    _fitness[i],
                    _fitness[bestIndex]))
            { // Enter the replacement path only for a better objective under the configured sense.
                bestIndex = i;
            } // Keep the improvement update within the successful comparison branch.
        } // Finish the current indexed update before advancing i.

        return bestIndex;
    }

    private int FindWorstIndex()
    {
        int worstIndex = 0;

        for (int i = 1; i < _count; i++)
        { // Process the current item selected by the i index.
            if (_problem.Sense.IsBetter(
                    _fitness[worstIndex],
                    _fitness[i]))
            { // Enter the replacement path only for a better objective under the configured sense.
                worstIndex = i;
            } // Keep the improvement update within the successful comparison branch.
        } // Finish the current indexed update before advancing i.

        return worstIndex;
    }

    private bool IsSufficientlyDiverse(
        in TSolution solution, // Inspect the current solution without replacing the caller's value.
        int excludedIndex)
    {
        for (int i = 0; i < _count; i++)
        { // Process the current item selected by the i index.
            if (i == excludedIndex)
            {
                continue;
            }

            if (GetValidatedDistance(
                    in solution, // Use the solution representation as an input to the comparison.
                    in _solutions[i]) < _minimumDistance)
            {
                return false;
            }
        } // Finish the current indexed update before advancing i.

        return true;
    }

    private bool ReplaceDuplicateIfBetter(
        int duplicateIndex,
        in TSolution solution, // Inspect the current solution without replacing the caller's value.
        double fitness,
        out bool replaced)
    {
        replaced = false;

        if (!_problem.Sense.IsBetter(
                fitness, // Pass the fitness data to IsBetter.
                _fitness[duplicateIndex]))
        { // Enter the replacement path only for a better objective under the configured sense.
            return false;
        } // Keep the improvement update within the successful comparison branch.

        ReplaceOwned(
            duplicateIndex,
            in solution, // Pass the solution representation to ReplaceOwned.
            fitness); // Pass the fitness data to ReplaceOwned.

        replaced = true;
        return true;
    }

    private void AddOwned(
        in TSolution solution, // Inspect the current solution without replacing the caller's value.
        double fitness)
    {
        _solutions[_count] =
            _solutionCloner.Clone(solution);
        _fitness[_count] = fitness; // Write the indexed entry from the fitness data into its indexed slot.
        _count++;
    }

    private void ReplaceOwned(
        int index,
        in TSolution solution, // Inspect the current solution without replacing the caller's value.
        double fitness)
    {
        _solutions[index] =
            _solutionCloner.Clone(solution);
        _fitness[index] = fitness; // Write the indexed entry from the fitness data into its indexed slot.
    }

    private static void ValidateFitness(
        double fitness)
    { // Check the preconditions handled by ValidateFitness.
        if (double.IsNaN(fitness))
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(fitness));
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.

    private int GetValidatedDistance(
        in TSolution first,
        in TSolution second)
    { // Resolve the requested value from the available inputs and state.
        int distance = // Compute the computed distance once for the operations that follow.
            _distance.GetDistance( // Compute the computed distance using the operation and inputs below.
                in first,
                in second,
                _problem); // Use the problem definition as an input to the comparison.

        if (distance < 0) // Handle a negative value for the computed distance.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Elite-pool distance must be non-negative.");
        } // Continue into the operation only when the guard permits it.

        return distance; // Return the distance after accumulating the contributions from the compared inputs.
    } // End the lookup after resolving the requested value or its failure path.
} // End the scope of the members that make up EliteSolutionPool.