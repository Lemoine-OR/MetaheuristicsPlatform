using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.GeneticAlgorithm; // Keep the following types in the MetaheuristicsPlatform.Algorithms.GeneticAlgorithm namespace.

/// <summary>Partially mapped crossover (PMX) for permutation arrays.</summary>
public sealed class PartiallyMappedGeneticCrossoverMethod<T> : // Keep the state and operations for PartiallyMappedGeneticCrossoverMethod together.
    IGeneticCrossoverMethod<T[]> // Provide the IGeneticCrossoverMethod<T[]> contract through this implementation.
    where T : notnull // Require T to satisfy the operations used by this generic implementation.
{ // Keep the implementation and owned state for PartiallyMappedGeneticCrossoverMethod within this type.
    private readonly IEqualityComparer<T> _comparer; // Keep the comparer as state owned by this type.

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="comparer">Equality comparer used by the component.</param>
    public PartiallyMappedGeneticCrossoverMethod( // Initializes the component with the supplied settings.
        IEqualityComparer<T>? comparer = null) // Equality comparer used by the component.
    { // Establish the initial state of PartiallyMappedGeneticCrossoverMethod.
        _comparer = // Set the comparer for later work on this path.
            comparer ?? EqualityComparer<T>.Default; // Compute the next comparer from the following expression.
    } // Complete PartiallyMappedGeneticCrossoverMethod construction after its initialization steps.

    /// <summary>Combines two parent representations using the configured crossover.</summary>
    /// <param name="firstParent">First parent supplied to crossover.</param>
    /// <param name="secondParent">Second parent supplied to crossover.</param>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The offspring produced by crossover.</returns>
    public GeneticOffspringPair<T[]> Crossover( // Combines two parent representations using the configured crossover.
        T[] firstParent, // First parent supplied to crossover.
        T[] secondParent, // Second parent supplied to crossover.
        IOptimizationProblem<T[]> problem, // Problem supplying the objective and any domain-specific constraints.
        IRandomSource random) // Run-owned random source available to the operation.
    { // Prepare the local state needed to produce the result of Crossover.
        PermutationGeneticCrossoverUtilities.ValidateParents( // Check the preconditions enforced by ValidateParents before continuing.
            firstParent, // Supply firstParent as input 1 to ValidateParents.
            secondParent, // Supply secondParent as input 2 to ValidateParents.
            random, // Pass the caller's random stream to ValidateParents.
            _comparer); // Supply _comparer as input 4 to ValidateParents.

        if (firstParent.Length < 2) // Enter this case when the value reaches the lower side of the comparison boundary.
        { // Apply the case selected by the size of the inputs or current state.
            return new( // Package the values below in the result type declared by this method.
                (T[])firstParent.Clone(), // Pass the value using the T[] representation expected at this point.
                (T[])secondParent.Clone()); // Pass the value using the T[] representation expected at this point.
        } // Finish processing the size-dependent case.

        int left = // Keep the left local to the operation that uses it below.
            random.NextInt32(firstParent.Length - 1); // Draw an integer from the current random source.

        int right = // Keep the right local to the operation that uses it below.
            random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                left + 1, // Set the inclusive lower endpoint of the integer draw.
                firstParent.Length + 1); // Set the exclusive upper endpoint of the integer draw.

        T[] firstChild = new T[firstParent.Length]; // Keep the first child local to the operation that uses it below.
        T[] secondChild = new T[firstParent.Length]; // Keep the second child local to the operation that uses it below.

        Array.Copy(firstParent, left, firstChild, left, right - left); // Perform the copy operation before continuing with this path.
        Array.Copy(secondParent, left, secondChild, left, right - left); // Perform the copy operation before continuing with this path.

        var firstSegment = // Keep the first segment local to the operation that uses it below.
            new HashSet<T>( // Construct the value used for first segment before invoking its consumers.
                firstParent[left..right], // Read the selected entry for input 1 to HashSet<T>.
                _comparer); // Supply _comparer as input 2 to HashSet<T>.

        var secondSegment = // Keep the second segment local to the operation that uses it below.
            new HashSet<T>( // Construct the value used for second segment before invoking its consumers.
                secondParent[left..right], // Read the selected entry for input 1 to HashSet<T>.
                _comparer); // Supply _comparer as input 2 to HashSet<T>.

        var firstToSecond = // Keep the first to second local to the operation that uses it below.
            new Dictionary<T,T>(_comparer); // Construct the value used for first to second before invoking its consumers.

        var secondToFirst = // Keep the second to first local to the operation that uses it below.
            new Dictionary<T,T>(_comparer); // Construct the value used for second to first before invoking its consumers.

        for (int index = left; // Process the indexed range using index to select the current entry.
             index < right; // Keep this pass within the range ending at right.
             index++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the index index.
            firstToSecond[firstParent[index]] = secondParent[index]; // Store this step's value in the selected entry of firstToSecond.
            secondToFirst[secondParent[index]] = firstParent[index]; // Store this step's value in the selected entry of secondToFirst.
        } // Finish the current indexed update before advancing index.

        for (int index = 0; // Process the indexed range using index to select the current entry.
             index < firstParent.Length; // Keep this pass within the range ending at firstParent.Length.
             index++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the index index.
            if (index >= left && index < right) // Require all the stated predicates before taking this branch.
                continue; // Leave this entry out of the remaining work for the current pass.

            T firstCandidate = secondParent[index]; // Keep the first candidate local to the operation that uses it below.
            int firstGuard = 0; // Keep the first guard local to the operation that uses it below.

            while (firstSegment.Contains(firstCandidate)) // Recheck the continuation condition before performing another pass.
            { // Perform one pass while the loop condition still permits progress.
                firstCandidate = firstToSecond[firstCandidate]; // Refresh the first candidate from the selected indexed value.

                if (++firstGuard > firstParent.Length) // Reject the invalid input or state before the remaining operation can use it.
                { // Stop at the input or state boundary when the preceding guard fails.
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "PMX mapping did not leave the copied segment."); // Supply this fixed value at argument 1 of InvalidOperationException.
                } // Continue into the operation only when the guard permits it.
            } // Return to the condition before attempting another pass.

            firstChild[index] = firstCandidate; // Store this step's value in the selected entry of firstChild.

            T secondCandidate = firstParent[index]; // Keep the second candidate local to the operation that uses it below.
            int secondGuard = 0; // Keep the second guard local to the operation that uses it below.

            while (secondSegment.Contains(secondCandidate)) // Recheck the continuation condition before performing another pass.
            { // Perform one pass while the loop condition still permits progress.
                secondCandidate = secondToFirst[secondCandidate]; // Refresh the second candidate from the selected indexed value.

                if (++secondGuard > firstParent.Length) // Reject the invalid input or state before the remaining operation can use it.
                { // Stop at the input or state boundary when the preceding guard fails.
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "PMX mapping did not leave the copied segment."); // Supply this fixed value at argument 1 of InvalidOperationException.
                } // Continue into the operation only when the guard permits it.
            } // Return to the condition before attempting another pass.

            secondChild[index] = secondCandidate; // Store this step's value in the selected entry of secondChild.
        } // Finish the current indexed update before advancing index.

        return new(firstChild, secondChild); // Package the values below in the result type declared by this method.
    } // End Crossover after resolving its result or failure path.
} // End the scope of the members that make up PartiallyMappedGeneticCrossoverMethod.

/// <summary>Order crossover OX1 for permutation arrays.</summary>
public sealed class OrderGeneticCrossoverMethod<T> : // Keep the state and operations for OrderGeneticCrossoverMethod together.
    IGeneticCrossoverMethod<T[]> // Provide the IGeneticCrossoverMethod<T[]> contract through this implementation.
    where T : notnull // Require T to satisfy the operations used by this generic implementation.
{ // Keep the implementation and owned state for OrderGeneticCrossoverMethod within this type.
    private readonly IEqualityComparer<T> _comparer; // Keep the comparer as state owned by this type.

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="comparer">Equality comparer used by the component.</param>
    public OrderGeneticCrossoverMethod( // Initializes the component with the supplied settings.
        IEqualityComparer<T>? comparer = null) // Equality comparer used by the component.
    { // Establish the initial state of OrderGeneticCrossoverMethod.
        _comparer = // Set the comparer for later work on this path.
            comparer ?? EqualityComparer<T>.Default; // Compute the next comparer from the following expression.
    } // Complete OrderGeneticCrossoverMethod construction after its initialization steps.

    /// <summary>Combines two parent representations using the configured crossover.</summary>
    /// <param name="firstParent">First parent supplied to crossover.</param>
    /// <param name="secondParent">Second parent supplied to crossover.</param>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The offspring produced by crossover.</returns>
    public GeneticOffspringPair<T[]> Crossover( // Combines two parent representations using the configured crossover.
        T[] firstParent, // First parent supplied to crossover.
        T[] secondParent, // Second parent supplied to crossover.
        IOptimizationProblem<T[]> problem, // Problem supplying the objective and any domain-specific constraints.
        IRandomSource random) // Run-owned random source available to the operation.
    { // Prepare the local state needed to produce the result of Crossover.
        PermutationGeneticCrossoverUtilities.ValidateParents( // Check the preconditions enforced by ValidateParents before continuing.
            firstParent, // Supply firstParent as input 1 to ValidateParents.
            secondParent, // Supply secondParent as input 2 to ValidateParents.
            random, // Pass the caller's random stream to ValidateParents.
            _comparer); // Supply _comparer as input 4 to ValidateParents.

        if (firstParent.Length < 2) // Enter this case when the value reaches the lower side of the comparison boundary.
        { // Apply the case selected by the size of the inputs or current state.
            return new( // Package the values below in the result type declared by this method.
                (T[])firstParent.Clone(), // Pass the value using the T[] representation expected at this point.
                (T[])secondParent.Clone()); // Pass the value using the T[] representation expected at this point.
        } // Finish processing the size-dependent case.

        int left = // Keep the left local to the operation that uses it below.
            random.NextInt32(firstParent.Length - 1); // Draw an integer from the current random source.

        int right = // Keep the right local to the operation that uses it below.
            random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                left + 1, // Set the inclusive lower endpoint of the integer draw.
                firstParent.Length + 1); // Set the exclusive upper endpoint of the integer draw.

        T[] firstChild = // Keep the first child local to the operation that uses it below.
            CreateChild( // Compute first child from the inputs supplied in the following call.
                firstParent, // Carry the computed first parent into CreateChild.
                secondParent, // Carry the computed second parent into CreateChild.
                left, // Carry the computed left into CreateChild.
                right); // Carry the computed right into CreateChild.

        T[] secondChild = // Keep the second child local to the operation that uses it below.
            CreateChild( // Compute second child from the inputs supplied in the following call.
                secondParent, // Carry the computed second parent into CreateChild.
                firstParent, // Carry the computed first parent into CreateChild.
                left, // Carry the computed left into CreateChild.
                right); // Carry the computed right into CreateChild.

        return new(firstChild, secondChild); // Package the values below in the result type declared by this method.
    } // End Crossover after resolving its result or failure path.

    private T[] CreateChild( // Construct the child consumed by the caller.
        T[] segmentParent, // Receive the segment parent through the T[] contract.
        T[] orderParent, // Receive the order parent through the T[] contract.
        int left, // Receive the left through the int contract.
        int right) // Receive the right through the int contract.
    { // Prepare the inputs and configuration assembled by CreateChild.
        int length = segmentParent.Length; // Keep the length local to the operation that uses it below.
        T[] child = new T[length]; // Keep the child local to the operation that uses it below.
        bool[] assigned = new bool[length]; // Keep the assigned local to the operation that uses it below.

        var used = // Keep the used local to the operation that uses it below.
            new HashSet<T>(_comparer); // Construct the value used for used before invoking its consumers.

        for (int index = left; // Process the indexed range using index to select the current entry.
             index < right; // Keep this pass within the range ending at right.
             index++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the index index.
            child[index] = segmentParent[index]; // Store this step's value in the selected entry of child.
            assigned[index] = true; // Store this step's value in the selected entry of assigned.
            used.Add(segmentParent[index]); // Retain the supplied entry in the destination collection.
        } // Finish the current indexed update before advancing index.

        int write = right % length; // Keep the write local to the operation that uses it below.

        for (int offset = 0; // Process the indexed range using offset to select the current entry.
             offset < length; // Keep this pass within the range ending at length.
             offset++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the offset index.
            T candidate = // Read the candidate solution from the relevant indexed position.
                orderParent[(right + offset) % length]; // Provide the initial value for the candidate.

            if (used.Contains(candidate)) // Use the predicate's outcome to decide whether to enter the guarded work.
                continue; // Leave this item out when it fails the membership criterion above.

            while (assigned[write]) // Recheck the continuation condition before performing another pass.
                write = (write + 1) % length; // Set the write for later work on this path.

            child[write] = candidate; // Store this step's value in the selected entry of child.
            assigned[write] = true; // Store this step's value in the selected entry of assigned.
            used.Add(candidate); // Retain the supplied entry in the destination collection.
            write = (write + 1) % length; // Set the write for later work on this path.
        } // Finish the current indexed update before advancing offset.

        return child; // Pass the resulting child back to the caller.
    } // Finish construction before returning the requested component or value.
} // End the scope of the members that make up OrderGeneticCrossoverMethod.

internal static class PermutationGeneticCrossoverUtilities // Keep the state and operations for PermutationGeneticCrossoverUtilities together.
{ // Keep the implementation and owned state for PermutationGeneticCrossoverUtilities within this type.
    public static void ValidateParents<T>( // Check the supplied state or options before letting downstream operations use them.
        T[] firstParent, // Receive the first parent through the T[] contract.
        T[] secondParent, // Receive the second parent through the T[] contract.
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        IEqualityComparer<T> comparer) // Receive the comparer through the IEqualityComparer<T> contract.
        where T : notnull // Require T to satisfy the operations used by this generic implementation.
    { // Check the preconditions handled by ValidateParents.
        ArgumentNullException.ThrowIfNull(firstParent); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(secondParent); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.
        ArgumentNullException.ThrowIfNull(comparer); // Apply the ThrowIfNull guard before using the current inputs.

        if (firstParent.Length != secondParent.Length) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Permutation crossover requires parents with equal lengths."); // Supply this fixed value at argument 1 of ArgumentException.
        } // Continue into the operation only when the guard permits it.

        var firstSet = // Keep the first set local to the operation that uses it below.
            new HashSet<T>(firstParent, comparer); // Construct the value used for first set before invoking its consumers.

        var secondSet = // Keep the second set local to the operation that uses it below.
            new HashSet<T>(secondParent, comparer); // Construct the value used for second set before invoking its consumers.

        if (firstSet.Count != firstParent.Length || // Reject the invalid input or state before the remaining operation can use it.
            secondSet.Count != secondParent.Length) // Allow this final alternative to satisfy the branch condition.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Permutation crossover requires unique alleles in each parent."); // Supply this fixed value at argument 1 of ArgumentException.
        } // Continue into the operation only when the guard permits it.

        if (!firstSet.SetEquals(secondSet)) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Permutation crossover requires parents containing the same allele set."); // Supply this fixed value at argument 1 of ArgumentException.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up PermutationGeneticCrossoverUtilities.
