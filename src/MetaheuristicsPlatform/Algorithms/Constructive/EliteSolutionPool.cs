using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Constructive; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Constructive namespace.

/// <summary>
/// Fixed-capacity quality/diversity elite pool for GRASP path relinking.
/// Stored solutions are owned clones.
/// </summary>
public sealed class EliteSolutionPool<TSolution> // Keep the state and operations for EliteSolutionPool together.
{ // Keep the implementation and owned state for EliteSolutionPool within this type.
    private readonly TSolution[] _solutions; // Keep the solutions as state owned by this type.
    private readonly double[] _fitness; // Keep the fitness as state owned by this type.
    private readonly int _minimumDistance; // Keep the minimum distance as state owned by this type.
    private readonly IPathRelinkingDistance<TSolution> _distance; // Keep the distance as state owned by this type.
    private readonly IOptimizationProblem<TSolution> _problem; // Keep the problem as state owned by this type.
    private readonly ISolutionCloner<TSolution> _solutionCloner; // Keep the solution cloner as state owned by this type.
    private int _count; // Keep the count as state owned by this type.

    /// <summary>Creates a fixed-capacity elite pool.</summary>
    public EliteSolutionPool( // Creates a fixed-capacity elite pool.
        int capacity, // Receive the capacity through the int contract.
        int minimumDistance, // Receive the minimum distance through the int contract.
        IPathRelinkingDistance<TSolution> distance, // Use the computed distance supplied by the caller.
        IOptimizationProblem<TSolution> problem, // Use the problem definition supplied by the caller.
        ISolutionCloner<TSolution> solutionCloner) // Use the solution snapshot policy supplied by the caller.
    { // Establish the initial state of EliteSolutionPool.
        if (capacity <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(capacity)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (minimumDistance <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(minimumDistance)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        _distance = // Update the computed distance for the current search step.
            distance ?? throw new ArgumentNullException(nameof(distance)); // Compute the next distance from the following expression.
        _problem = // Update the problem definition for the current search step.
            problem ?? throw new ArgumentNullException(nameof(problem)); // Compute the next problem from the following expression.
        _solutionCloner = // Update the solution snapshot policy for the current search step.
            solutionCloner ?? throw new ArgumentNullException(nameof(solutionCloner)); // Compute the next solution cloner from the following expression.

        _minimumDistance = minimumDistance; // Set the minimum distance for later work on this path.
        _solutions = new TSolution[capacity]; // Set the solutions for later work on this path.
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
    public bool TryAdd( // Attempt add and expose the outcome to the caller.
        in TSolution solution, // Inspect the current solution without replacing the caller's value.
        double fitness, // Use the fitness data supplied by the caller.
        out bool replaced) // Return the replaced through this output parameter.
    { // Attempt the operation while keeping an explicit outcome for the caller.
        ValidateFitness(fitness); // Check the preconditions enforced by ValidateFitness before continuing.
        replaced = false; // Set the replaced for later work on this path.

        int exactDuplicate = // Keep the exact duplicate local to the operation that uses it below.
            FindExactDuplicate(in solution); // Use the result of FindExactDuplicate as the exact duplicate for subsequent work.

        if (exactDuplicate >= 0) // Enter this case when the value reaches the upper side of the comparison boundary.
        { // Resolve this case immediately instead of running the rest of the operation.
            return ReplaceDuplicateIfBetter( // Return the result of the operation configured by the following arguments.
                exactDuplicate, // Supply exactDuplicate as input 1 to ReplaceDuplicateIfBetter.
                in solution, // Pass the solution representation to ReplaceDuplicateIfBetter.
                fitness, // Pass the fitness data to ReplaceDuplicateIfBetter.
                out replaced); // Receive replaced as an output of ReplaceDuplicateIfBetter.
        } // Continue into the remaining work only when this early-return condition does not hold.

        if (_count < Capacity) // Enter this case when the value reaches the lower side of the comparison boundary.
        { // Keep the work that depends on this condition within the guarded path.
            if (!IsSufficientlyDiverse( // Handle the case rejected by the predicate.
                    in solution, // Pass the solution representation to IsSufficientlyDiverse.
                    excludedIndex: -1)) // Set the excluded index input explicitly for IsSufficientlyDiverse.
            { // Resolve this case immediately instead of running the rest of the operation.
                return false; // Report that this attempt could not produce a usable result.
            } // Continue into the remaining work only when this early-return condition does not hold.

            AddOwned(in solution, fitness); // Perform the add owned operation before continuing with this path.
            return true; // Report that the attempted operation succeeded.
        } // Rejoin the enclosing operation after handling this condition.

        int worstIndex = // Record the worst index for later lookup or update.
            FindWorstIndex(); // Use the result of FindWorstIndex as the worst index for subsequent work.

        if (!_problem.Sense.IsBetter( // Handle the case rejected by the predicate.
                fitness, // Pass the fitness data to IsBetter.
                _fitness[worstIndex])) // Interpret the indexed entry from the fitness data in the comparison without recomputing it.
        { // Enter the replacement path only for a better objective under the configured sense.
            return false; // Report that this attempt could not produce a usable result.
        } // Keep the improvement update within the successful comparison branch.

        if (!IsSufficientlyDiverse( // Handle the case rejected by the predicate.
                in solution, // Pass the solution representation to IsSufficientlyDiverse.
                worstIndex)) // Use the current worst index for IsSufficientlyDiverse.
        { // Resolve this case immediately instead of running the rest of the operation.
            return false; // Report that this attempt could not produce a usable result.
        } // Continue into the remaining work only when this early-return condition does not hold.

        ReplaceOwned( // Perform the replace owned operation before continuing with this path.
            worstIndex, // Use the current worst index for ReplaceOwned.
            in solution, // Pass the solution representation to ReplaceOwned.
            fitness); // Pass the fitness data to ReplaceOwned.

        replaced = true; // Set the replaced for later work on this path.
        return true; // Report that the attempted operation succeeded.
    } // Return the outcome after resolving the method's success and failure paths.

    /// <summary>
    /// Evolutionary path-relinking population admission following the
    /// Resende-Werneck quality/diversity replacement policy.
    /// </summary>
    public bool TryAddEvolutionary( // Attempt add evolutionary and expose the outcome to the caller.
        in TSolution solution, // Inspect the current solution without replacing the caller's value.
        double fitness, // Use the fitness data supplied by the caller.
        out bool replaced) // Return the replaced through this output parameter.
    { // Attempt the operation while keeping an explicit outcome for the caller.
        ValidateFitness(fitness); // Check the preconditions enforced by ValidateFitness before continuing.
        replaced = false; // Set the replaced for later work on this path.

        int exactDuplicate = // Keep the exact duplicate local to the operation that uses it below.
            FindExactDuplicate(in solution); // Use the result of FindExactDuplicate as the exact duplicate for subsequent work.

        if (exactDuplicate >= 0) // Enter this case when the value reaches the upper side of the comparison boundary.
        { // Resolve this case immediately instead of running the rest of the operation.
            return ReplaceDuplicateIfBetter( // Return the result of the operation configured by the following arguments.
                exactDuplicate, // Supply exactDuplicate as input 1 to ReplaceDuplicateIfBetter.
                in solution, // Pass the solution representation to ReplaceDuplicateIfBetter.
                fitness, // Pass the fitness data to ReplaceDuplicateIfBetter.
                out replaced); // Receive replaced as an output of ReplaceDuplicateIfBetter.
        } // Continue into the remaining work only when this early-return condition does not hold.

        if (_count < Capacity) // Enter this case when the value reaches the lower side of the comparison boundary.
        { // Keep the work that depends on this condition within the guarded path.
            if (!IsSufficientlyDiverse( // Handle the case rejected by the predicate.
                    in solution, // Pass the solution representation to IsSufficientlyDiverse.
                    excludedIndex: -1)) // Set the excluded index input explicitly for IsSufficientlyDiverse.
            { // Resolve this case immediately instead of running the rest of the operation.
                return false; // Report that this attempt could not produce a usable result.
            } // Continue into the remaining work only when this early-return condition does not hold.

            AddOwned(in solution, fitness); // Perform the add owned operation before continuing with this path.
            return true; // Report that the attempted operation succeeded.
        } // Rejoin the enclosing operation after handling this condition.

        int bestIndex = // Keep the best index available while comparing subsequent candidates.
            FindBestIndex(); // Use the result of FindBestIndex as the best index for subsequent work.
        int worstIndex = // Record the worst index for later lookup or update.
            FindWorstIndex(); // Use the result of FindWorstIndex as the worst index for subsequent work.

        bool improvesBest = // Keep the improves best local to the operation that uses it below.
            _problem.Sense.IsBetter( // Compute improves best from the inputs supplied in the following call.
                fitness, // Pass the fitness data to IsBetter.
                _fitness[bestIndex]); // Interpret the indexed entry from the fitness data in the comparison without recomputing it.

        bool improvesWorst = // Keep the improves worst local to the operation that uses it below.
            _problem.Sense.IsBetter( // Compute improves worst from the inputs supplied in the following call.
                fitness, // Pass the fitness data to IsBetter.
                _fitness[worstIndex]); // Interpret the indexed entry from the fitness data in the comparison without recomputing it.

        if (!improvesBest && !improvesWorst) // Require all the stated predicates before taking this branch.
        { // Resolve this case immediately instead of running the rest of the operation.
            return false; // Report that this attempt could not produce a usable result.
        } // Continue into the remaining work only when this early-return condition does not hold.

        if (!improvesBest && // Require all the stated predicates before taking this branch.
            !IsSufficientlyDiverse( // Require this additional condition before taking the guarded path.
                in solution, // Pass the solution representation to IsSufficientlyDiverse.
                excludedIndex: -1)) // Set the excluded index input explicitly for IsSufficientlyDiverse.
        { // Resolve this case immediately instead of running the rest of the operation.
            return false; // Report that this attempt could not produce a usable result.
        } // Continue into the remaining work only when this early-return condition does not hold.

        int replacementIndex = -1; // Record the replacement index for later lookup or update.
        int closestDistance = int.MaxValue; // Retain the closest distance for the comparison or update below.

        for (int i = 0; i < _count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            if (_problem.Sense.IsBetter( // Use the predicate's outcome to decide whether to enter the guarded work.
                    _fitness[i], // Interpret the indexed entry from the fitness data in the comparison without recomputing it.
                    fitness)) // Pass the fitness data to IsBetter.
            { // Enter the replacement path only for a better objective under the configured sense.
                continue; // Leave this entry out of the remaining work for the current pass.
            } // Keep the improvement update within the successful comparison branch.

            int distance = // Compute the computed distance once for the operations that follow.
                GetValidatedDistance( // Compute the computed distance using the operation and inputs below.
                    in solution, // Use the solution representation as an input to the comparison.
                    in _solutions[i]); // Pass the selected entry from _solutions to GetValidatedDistance.

            if (distance < closestDistance) // Enter this case when the value reaches the lower side of the comparison boundary.
            { // Keep the work that depends on this condition within the guarded path.
                closestDistance = distance; // Set the closest distance for later work on this path.
                replacementIndex = i; // Set the replacement index for later work on this path.
            } // Rejoin the enclosing operation after handling this condition.
        } // Finish the current indexed update before advancing i.

        if (replacementIndex < 0) // Enter this case when the value reaches the lower side of the comparison boundary.
        { // Resolve this case immediately instead of running the rest of the operation.
            return false; // Report that this attempt could not produce a usable result.
        } // Continue into the remaining work only when this early-return condition does not hold.

        ReplaceOwned( // Perform the replace owned operation before continuing with this path.
            replacementIndex, // Use the current replacement index for ReplaceOwned.
            in solution, // Pass the solution representation to ReplaceOwned.
            fitness); // Pass the fitness data to ReplaceOwned.

        replaced = true; // Set the replaced for later work on this path.
        return true; // Report that the attempted operation succeeded.
    } // Return the outcome after resolving the method's success and failure paths.

    /// <summary>Returns the best retained elite and its stored objective value.</summary>
    public bool TryGetBest( // Returns the best retained elite and its stored objective value.
        out TSolution solution, // Use the solution representation supplied by the caller.
        out double fitness) // Use the fitness data supplied by the caller.
    { // Attempt the operation while keeping an explicit outcome for the caller.
        if (_count == 0) // Apply the case that requires these values to match.
        { // Keep the work that depends on this condition within the guarded path.
            solution = default!; // Update the solution representation for the current search step.
            fitness = double.NaN; // Update the fitness data for the current search step.
            return false; // Report that this attempt could not produce a usable result.
        } // Rejoin the enclosing operation after handling this condition.

        int index = // Keep the index local to the operation that uses it below.
            FindBestIndex(); // Use the result of FindBestIndex as the index for subsequent work.

        solution = _solutions[index]; // Load the solution representation from the selected buffer position.
        fitness = _fitness[index]; // Load the fitness data from the selected buffer position.
        return true; // Report that the attempted operation succeeded.
    } // Return the outcome after resolving the method's success and failure paths.

    /// <summary>
    /// Returns one retained elite by slot index. Treat the returned solution as read-only.
    /// </summary>
    public void GetAt( // Returns one retained elite by slot index. Treat the returned solution as read-only.
        int index, // Receive the index through the int contract.
        out TSolution solution, // Use the solution representation supplied by the caller.
        out double fitness) // Use the fitness data supplied by the caller.
    { // Resolve the requested value from the available inputs and state.
        if ((uint)index >= (uint)_count) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(index)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        solution = _solutions[index]; // Load the solution representation from the selected buffer position.
        fitness = _fitness[index]; // Load the fitness data from the selected buffer position.
    } // End the lookup after resolving the requested value or its failure path.

    /// <summary>
    /// Selects uniformly among elite solutions distinct from the initiating solution.
    /// Reservoir sampling avoids a temporary candidate list.
    /// </summary>
    public bool TrySelectGuide( // Attempt select guide and expose the outcome to the caller.
        in TSolution initiatingSolution, // Receive the initiating solution through the TSolution contract.
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        out TSolution guidingSolution) => // Return the guiding solution through this output parameter.
        TrySelectGuide( // Produce the result of TrySelectGuide from this expression.
            in initiatingSolution, // Pass initiatingSolution by read-only reference to TrySelectGuide.
            random, // Continue sampling from the stream supplied by the caller.
            out guidingSolution, // Receive guidingSolution as an output of TrySelectGuide.
            out _); // Supply _ as input 4 to TrySelectGuide.

    /// <summary>
    /// Selects a distinct guide and returns the objective value already stored with it.
    /// </summary>
    public bool TrySelectGuide( // Selects a distinct guide and returns the objective value already stored with it.
        in TSolution initiatingSolution, // Receive the initiating solution through the TSolution contract.
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        out TSolution guidingSolution, // Return the guiding solution through this output parameter.
        out double guidingFitness) // Return the guiding fitness through this output parameter.
    { // Attempt the operation while keeping an explicit outcome for the caller.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        int eligible = 0; // Keep the eligible local to the operation that uses it below.
        int selectedIndex = -1; // Record the selected index for later lookup or update.

        for (int i = 0; i < _count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            if (GetValidatedDistance( // Apply the case that requires these values to match.
                    in initiatingSolution, // Pass initiatingSolution by read-only reference to GetValidatedDistance.
                    in _solutions[i]) == 0) // Pass the selected entry from _solutions to GetValidatedDistance.
            { // Exclude the current entry from the rest of this iteration.
                continue; // Leave this entry out of the remaining work for the current pass.
            } // Process only entries that survive this filter.

            eligible++; // Advance the eligible after processing the current value.

            if (random.NextInt32(eligible) == 0) // Apply the case that requires these values to match.
            { // Keep the work that depends on this condition within the guarded path.
                selectedIndex = i; // Set the selected index for later work on this path.
            } // Rejoin the enclosing operation after handling this condition.
        } // Finish the current indexed update before advancing i.

        if (selectedIndex < 0) // Enter this case when the value reaches the lower side of the comparison boundary.
        { // Keep the work that depends on this condition within the guarded path.
            guidingSolution = default!; // Set the guiding solution for later work on this path.
            guidingFitness = double.NaN; // Set the guiding fitness for later work on this path.
            return false; // Report that this attempt could not produce a usable result.
        } // Rejoin the enclosing operation after handling this condition.

        guidingSolution = _solutions[selectedIndex]; // Refresh the guiding solution from the selected indexed value.
        guidingFitness = _fitness[selectedIndex]; // Refresh the guiding fitness from the selected indexed value.
        return true; // Report that the attempted operation succeeded.
    } // Return the outcome after resolving the method's success and failure paths.

    internal EliteSolutionPool<TSolution> CreateEmptySibling() => // Construct the empty sibling consumed by the caller.
        new( // Assemble the target-typed result using the ordered inputs below.
            Capacity, // Supply Capacity as input 1 to the enclosing constructor.
            _minimumDistance, // Supply _minimumDistance as input 2 to the enclosing constructor.
            _distance, // Initialize the constructed value using the computed distance.
            _problem, // Initialize the constructed value using the problem definition.
            _solutionCloner); // Initialize the constructed value using the solution snapshot policy.

    private int FindExactDuplicate( // Expose the result of find exact duplicate through the int contract.
        in TSolution solution) // Inspect the current solution without replacing the caller's value.
    { // Prepare the local state needed to produce the result of FindExactDuplicate.
        for (int i = 0; i < _count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            if (GetValidatedDistance( // Apply the case that requires these values to match.
                    in solution, // Use the solution representation as an input to the comparison.
                    in _solutions[i]) == 0) // Pass the selected entry from _solutions to GetValidatedDistance.
            { // Resolve this case immediately instead of running the rest of the operation.
                return i; // Return the i established by this path.
            } // Continue into the remaining work only when this early-return condition does not hold.
        } // Finish the current indexed update before advancing i.

        return -1; // Return the signed result selected by this branch.
    } // End FindExactDuplicate after resolving its result or failure path.

    private int FindBestIndex() // Locate the candidate with the best score under the requested objective direction.
    { // Prepare the local state needed to produce the result of FindBestIndex.
        int bestIndex = 0; // Keep the best index available while comparing subsequent candidates.

        for (int i = 1; i < _count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            if (_problem.Sense.IsBetter( // Use the predicate's outcome to decide whether to enter the guarded work.
                    _fitness[i], // Interpret the indexed entry from the fitness data in the comparison without recomputing it.
                    _fitness[bestIndex])) // Interpret the indexed entry from the fitness data in the comparison without recomputing it.
            { // Enter the replacement path only for a better objective under the configured sense.
                bestIndex = i; // Set the best index for later work on this path.
            } // Keep the improvement update within the successful comparison branch.
        } // Finish the current indexed update before advancing i.

        return bestIndex; // Pass the resulting best index back to the caller.
    } // End FindBestIndex after resolving its result or failure path.

    private int FindWorstIndex() // Locate the candidate with the worst score under the requested objective direction.
    { // Prepare the local state needed to produce the result of FindWorstIndex.
        int worstIndex = 0; // Record the worst index for later lookup or update.

        for (int i = 1; i < _count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            if (_problem.Sense.IsBetter( // Use the predicate's outcome to decide whether to enter the guarded work.
                    _fitness[worstIndex], // Interpret the indexed entry from the fitness data in the comparison without recomputing it.
                    _fitness[i])) // Interpret the indexed entry from the fitness data in the comparison without recomputing it.
            { // Enter the replacement path only for a better objective under the configured sense.
                worstIndex = i; // Set the worst index for later work on this path.
            } // Keep the improvement update within the successful comparison branch.
        } // Finish the current indexed update before advancing i.

        return worstIndex; // Pass the resulting worst index back to the caller.
    } // End FindWorstIndex after resolving its result or failure path.

    private bool IsSufficientlyDiverse( // Expose the result of is sufficiently diverse through the bool contract.
        in TSolution solution, // Inspect the current solution without replacing the caller's value.
        int excludedIndex) // Use the caller's excluded index to scope this operation.
    { // Prepare the local state needed to produce the result of IsSufficientlyDiverse.
        for (int i = 0; i < _count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            if (i == excludedIndex) // Apply the case that requires these values to match.
            { // Exclude the current entry from the rest of this iteration.
                continue; // Leave this entry out of the remaining work for the current pass.
            } // Process only entries that survive this filter.

            if (GetValidatedDistance( // Enter this case when the value reaches the lower side of the comparison boundary.
                    in solution, // Use the solution representation as an input to the comparison.
                    in _solutions[i]) < _minimumDistance) // Pass the selected entry from _solutions to GetValidatedDistance.
            { // Resolve this case immediately instead of running the rest of the operation.
                return false; // Report that the tested condition fails on this path.
            } // Continue into the remaining work only when this early-return condition does not hold.
        } // Finish the current indexed update before advancing i.

        return true; // Report that the tested condition holds on this path.
    } // End IsSufficientlyDiverse after resolving its result or failure path.

    private bool ReplaceDuplicateIfBetter( // Expose the result of replace duplicate if better through the bool contract.
        int duplicateIndex, // Use the caller's duplicate index to scope this operation.
        in TSolution solution, // Inspect the current solution without replacing the caller's value.
        double fitness, // Use the fitness data supplied by the caller.
        out bool replaced) // Return the replaced through this output parameter.
    { // Prepare the local state needed to produce the result of ReplaceDuplicateIfBetter.
        replaced = false; // Set the replaced for later work on this path.

        if (!_problem.Sense.IsBetter( // Handle the case rejected by the predicate.
                fitness, // Pass the fitness data to IsBetter.
                _fitness[duplicateIndex])) // Interpret the indexed entry from the fitness data in the comparison without recomputing it.
        { // Enter the replacement path only for a better objective under the configured sense.
            return false; // Report the negative outcome for this path.
        } // Keep the improvement update within the successful comparison branch.

        ReplaceOwned( // Perform the replace owned operation before continuing with this path.
            duplicateIndex, // Use the current duplicate index for ReplaceOwned.
            in solution, // Pass the solution representation to ReplaceOwned.
            fitness); // Pass the fitness data to ReplaceOwned.

        replaced = true; // Set the replaced for later work on this path.
        return true; // Report the affirmative outcome for this path.
    } // End ReplaceDuplicateIfBetter after resolving its result or failure path.

    private void AddOwned( // Perform add owned using the supplied inputs.
        in TSolution solution, // Inspect the current solution without replacing the caller's value.
        double fitness) // Use the fitness data supplied by the caller.
    { // Limit intermediate state for AddOwned to the current operation.
        _solutions[_count] = // Store this step's value in the selected entry of _solutions.
            _solutionCloner.Clone(solution); // Capture a copy for use independently of subsequent updates.
        _fitness[_count] = fitness; // Write the indexed entry from the fitness data into its indexed slot.
        _count++; // Advance the count after processing the current value.
    } // Return control to the caller after AddOwned completes.

    private void ReplaceOwned( // Perform replace owned using the supplied inputs.
        int index, // Receive the index through the int contract.
        in TSolution solution, // Inspect the current solution without replacing the caller's value.
        double fitness) // Use the fitness data supplied by the caller.
    { // Limit intermediate state for ReplaceOwned to the current operation.
        _solutions[index] = // Store this step's value in the selected entry of _solutions.
            _solutionCloner.Clone(solution); // Capture a copy for use independently of subsequent updates.
        _fitness[index] = fitness; // Write the indexed entry from the fitness data into its indexed slot.
    } // Return control to the caller after ReplaceOwned completes.

    private static void ValidateFitness( // Check the supplied state or options before letting downstream operations use them.
        double fitness) // Use the fitness data supplied by the caller.
    { // Check the preconditions handled by ValidateFitness.
        if (double.IsNaN(fitness)) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(fitness)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.

    private int GetValidatedDistance( // Expose the result of get validated distance through the int contract.
        in TSolution first, // Receive the first through the TSolution contract.
        in TSolution second) // Receive the second through the TSolution contract.
    { // Resolve the requested value from the available inputs and state.
        int distance = // Compute the computed distance once for the operations that follow.
            _distance.GetDistance( // Compute the computed distance using the operation and inputs below.
                in first, // Pass first by read-only reference to GetDistance.
                in second, // Pass second by read-only reference to GetDistance.
                _problem); // Use the problem definition as an input to the comparison.

        if (distance < 0) // Handle a negative value for the computed distance.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Elite-pool distance must be non-negative."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Continue into the operation only when the guard permits it.

        return distance; // Return the distance after accumulating the contributions from the compared inputs.
    } // End the lookup after resolving the requested value or its failure path.
} // End the scope of the members that make up EliteSolutionPool.