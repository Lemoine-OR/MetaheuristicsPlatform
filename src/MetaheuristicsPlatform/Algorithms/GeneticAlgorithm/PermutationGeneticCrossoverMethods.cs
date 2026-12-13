using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.GeneticAlgorithm;

/// <summary>Partially mapped crossover (PMX) for permutation arrays.</summary>
public sealed class PartiallyMappedGeneticCrossoverMethod<T> :
    IGeneticCrossoverMethod<T[]>
    where T : notnull
{ // Keep the implementation and owned state for PartiallyMappedGeneticCrossoverMethod within this type.
    private readonly IEqualityComparer<T> _comparer;

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="comparer">Equality comparer used by the component.</param>
    public PartiallyMappedGeneticCrossoverMethod( // Initializes the component with the supplied settings.
        IEqualityComparer<T>? comparer = null) // Equality comparer used by the component.
    { // Establish the initial state of PartiallyMappedGeneticCrossoverMethod.
        _comparer =
            comparer ?? EqualityComparer<T>.Default;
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
        PermutationGeneticCrossoverUtilities.ValidateParents(
            firstParent,
            secondParent,
            random, // Pass the caller's random stream to ValidateParents.
            _comparer);

        if (firstParent.Length < 2)
        { // Apply the case selected by the size of the inputs or current state.
            return new( // Package the values below in the result type declared by this method.
                (T[])firstParent.Clone(),
                (T[])secondParent.Clone());
        } // Finish processing the size-dependent case.

        int left =
            random.NextInt32(firstParent.Length - 1);

        int right =
            random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                left + 1,
                firstParent.Length + 1);

        T[] firstChild = new T[firstParent.Length];
        T[] secondChild = new T[firstParent.Length];

        Array.Copy(firstParent, left, firstChild, left, right - left);
        Array.Copy(secondParent, left, secondChild, left, right - left);

        var firstSegment =
            new HashSet<T>(
                firstParent[left..right],
                _comparer);

        var secondSegment =
            new HashSet<T>(
                secondParent[left..right],
                _comparer);

        var firstToSecond =
            new Dictionary<T,T>(_comparer);

        var secondToFirst =
            new Dictionary<T,T>(_comparer);

        for (int index = left;
             index < right;
             index++)
        { // Process the current item selected by the index index.
            firstToSecond[firstParent[index]] = secondParent[index];
            secondToFirst[secondParent[index]] = firstParent[index];
        } // Finish the current indexed update before advancing index.

        for (int index = 0;
             index < firstParent.Length;
             index++)
        { // Process the current item selected by the index index.
            if (index >= left && index < right)
                continue;

            T firstCandidate = secondParent[index];
            int firstGuard = 0;

            while (firstSegment.Contains(firstCandidate))
            { // Perform one pass while the loop condition still permits progress.
                firstCandidate = firstToSecond[firstCandidate];

                if (++firstGuard > firstParent.Length)
                { // Stop at the input or state boundary when the preceding guard fails.
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "PMX mapping did not leave the copied segment.");
                } // Continue into the operation only when the guard permits it.
            } // Return to the condition before attempting another pass.

            firstChild[index] = firstCandidate;

            T secondCandidate = firstParent[index];
            int secondGuard = 0;

            while (secondSegment.Contains(secondCandidate))
            { // Perform one pass while the loop condition still permits progress.
                secondCandidate = secondToFirst[secondCandidate];

                if (++secondGuard > firstParent.Length)
                { // Stop at the input or state boundary when the preceding guard fails.
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "PMX mapping did not leave the copied segment.");
                } // Continue into the operation only when the guard permits it.
            } // Return to the condition before attempting another pass.

            secondChild[index] = secondCandidate;
        } // Finish the current indexed update before advancing index.

        return new(firstChild, secondChild); // Package the values below in the result type declared by this method.
    } // End Crossover after resolving its result or failure path.
} // End the scope of the members that make up PartiallyMappedGeneticCrossoverMethod.

/// <summary>Order crossover OX1 for permutation arrays.</summary>
public sealed class OrderGeneticCrossoverMethod<T> :
    IGeneticCrossoverMethod<T[]>
    where T : notnull
{ // Keep the implementation and owned state for OrderGeneticCrossoverMethod within this type.
    private readonly IEqualityComparer<T> _comparer;

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="comparer">Equality comparer used by the component.</param>
    public OrderGeneticCrossoverMethod( // Initializes the component with the supplied settings.
        IEqualityComparer<T>? comparer = null) // Equality comparer used by the component.
    { // Establish the initial state of OrderGeneticCrossoverMethod.
        _comparer =
            comparer ?? EqualityComparer<T>.Default;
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
        PermutationGeneticCrossoverUtilities.ValidateParents(
            firstParent,
            secondParent,
            random, // Pass the caller's random stream to ValidateParents.
            _comparer);

        if (firstParent.Length < 2)
        { // Apply the case selected by the size of the inputs or current state.
            return new( // Package the values below in the result type declared by this method.
                (T[])firstParent.Clone(),
                (T[])secondParent.Clone());
        } // Finish processing the size-dependent case.

        int left =
            random.NextInt32(firstParent.Length - 1);

        int right =
            random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                left + 1,
                firstParent.Length + 1);

        T[] firstChild =
            CreateChild(
                firstParent,
                secondParent,
                left,
                right);

        T[] secondChild =
            CreateChild(
                secondParent,
                firstParent,
                left,
                right);

        return new(firstChild, secondChild); // Package the values below in the result type declared by this method.
    } // End Crossover after resolving its result or failure path.

    private T[] CreateChild(
        T[] segmentParent,
        T[] orderParent,
        int left,
        int right)
    { // Prepare the inputs and configuration assembled by CreateChild.
        int length = segmentParent.Length;
        T[] child = new T[length];
        bool[] assigned = new bool[length];

        var used =
            new HashSet<T>(_comparer);

        for (int index = left;
             index < right;
             index++)
        { // Process the current item selected by the index index.
            child[index] = segmentParent[index];
            assigned[index] = true;
            used.Add(segmentParent[index]);
        } // Finish the current indexed update before advancing index.

        int write = right % length;

        for (int offset = 0;
             offset < length;
             offset++)
        { // Process the current item selected by the offset index.
            T candidate = // Read the candidate solution from the relevant indexed position.
                orderParent[(right + offset) % length];

            if (used.Contains(candidate))
                continue; // Leave this item out when it fails the membership criterion above.

            while (assigned[write])
                write = (write + 1) % length;

            child[write] = candidate;
            assigned[write] = true;
            used.Add(candidate);
            write = (write + 1) % length;
        } // Finish the current indexed update before advancing offset.

        return child;
    } // Finish construction before returning the requested component or value.
} // End the scope of the members that make up OrderGeneticCrossoverMethod.

internal static class PermutationGeneticCrossoverUtilities
{ // Keep the implementation and owned state for PermutationGeneticCrossoverUtilities within this type.
    public static void ValidateParents<T>(
        T[] firstParent,
        T[] secondParent,
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        IEqualityComparer<T> comparer)
        where T : notnull
    { // Check the preconditions handled by ValidateParents.
        ArgumentNullException.ThrowIfNull(firstParent);
        ArgumentNullException.ThrowIfNull(secondParent);
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.
        ArgumentNullException.ThrowIfNull(comparer);

        if (firstParent.Length != secondParent.Length)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Permutation crossover requires parents with equal lengths.");
        } // Continue into the operation only when the guard permits it.

        var firstSet =
            new HashSet<T>(firstParent, comparer);

        var secondSet =
            new HashSet<T>(secondParent, comparer);

        if (firstSet.Count != firstParent.Length ||
            secondSet.Count != secondParent.Length)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Permutation crossover requires unique alleles in each parent.");
        } // Continue into the operation only when the guard permits it.

        if (!firstSet.SetEquals(secondSet))
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Permutation crossover requires parents containing the same allele set.");
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up PermutationGeneticCrossoverUtilities.
