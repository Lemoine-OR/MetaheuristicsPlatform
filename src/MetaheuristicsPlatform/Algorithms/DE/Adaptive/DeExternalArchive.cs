using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive;

/// <summary>
/// Flat deterministic external archive.
///
/// When full, adding a vector is equivalent to appending it to Capacity+1
/// candidates and uniformly removing one candidate. If the removed candidate is
/// the newly added vector, the archive remains unchanged; otherwise the selected
/// existing slot is replaced.
/// </summary>
public sealed class DeExternalArchive :
    IDeExternalArchive
{ // Keep the implementation and owned state for DeExternalArchive within this type.
    private readonly double[] _storage;
    private int _count;

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="capacity">Number of entries that the storage can hold.</param>
    /// <param name="dimension">Number of coordinates per solution or archived vector.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public DeExternalArchive( // Initializes the component with the supplied settings.
        int capacity, // Number of entries that the storage can hold.
        int dimension) // Number of coordinates per solution or archived vector.
    { // Establish the initial state of DeExternalArchive.
        if (capacity <= 0)
        {
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(capacity));
        }

        if (dimension <= 0)
        {
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(dimension));
        }

        Capacity = capacity;
        Dimension = dimension;

        _storage =
            GC.AllocateUninitializedArray<double>(
                checked(
                    capacity *
                    dimension));
    } // Complete DeExternalArchive construction after its initialization steps.

    /// <summary>Gets the current number of vectors in the archive.</summary>
    public int Count =>
        _count;

    /// <summary>Gets the maximum number of vectors the archive can retain.</summary>
    public int Capacity { get; } // Gets the maximum number of vectors the archive can retain.

    /// <summary>Gets the number of coordinates in each archived vector.</summary>
    public int Dimension { get; } // Gets the number of coordinates in each archived vector.

    /// <summary>Removes the vectors retained by the archive.</summary>
    public void Clear() => // Removes the vectors retained by the archive.
        _count = 0;

    /// <summary>Registers a vector with the bounded archive.</summary>
    /// <param name="vector">Coordinates to retain for future mutation.</param>
    /// <param name="random">Run-owned source available for archive replacement.</param>
    public void Add( // Registers a vector with the bounded archive.
        ReadOnlySpan<double> vector, // Coordinates to retain for future mutation.
        IRandomSource random) // Run-owned source available for archive replacement.
    {
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (vector.Length != Dimension)
        {
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Archive vector dimension mismatch.",
                nameof(vector));
        }

        if (_count < Capacity)
        {
            vector.CopyTo(
                GetSlot(_count));

            _count++;
            return;
        }

        int removedIndex =
            random.NextInt32(
                Capacity + 1);

        if (removedIndex == Capacity)
        {
            // The newly appended vector is the one removed.
            return;
        }

        vector.CopyTo(
            GetSlot(removedIndex));
    }

    /// <summary>
    /// Zero-allocation indexed read access used by archive-aware DE mutation.
    /// </summary>
    public ReadOnlySpan<double> GetVectorReadOnly( // Zero-allocation indexed read access used by archive-aware DE mutation.
        int index)
    {
        if ((uint)index >= (uint)_count)
        {
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(index));
        }

        return GetSlotReadOnly(index);
    }

    /// <summary>
    /// Randomly removes owned archive vectors until Count is at most maxCount.
    /// Storage capacity is unchanged.
    /// </summary>
    public void TrimToCount(
        int maxCount,
        IRandomSource random)
    {
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (maxCount < 0 ||
            maxCount > Capacity)
        {
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(maxCount));
        }

        while (_count > maxCount)
        { // Perform one pass while the loop condition still permits progress.
            int removedIndex =
                random.NextInt32(
                    _count);

            int lastIndex =
                _count - 1;

            if (removedIndex != lastIndex)
            {
                GetSlotReadOnly(lastIndex)
                    .CopyTo(
                        GetSlot(removedIndex));
            }

            _count--;
        } // Return to the condition before attempting another pass.
    }

    /// <summary>Copies a sampled archive vector into caller-owned storage.</summary>
    /// <param name="random">Run-owned source used to choose an archive entry.</param>
    /// <param name="destination">Storage receiving the sampled coordinates.</param>
    public void CopyRandomTo( // Copies a sampled archive vector into caller-owned storage.
        IRandomSource random, // Run-owned source used to choose an archive entry.
        Span<double> destination) // Storage receiving the sampled coordinates.
    {
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (_count == 0)
        {
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Cannot sample an empty DE archive.");
        }

        if (destination.Length != Dimension)
        {
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Destination dimension mismatch.",
                nameof(destination));
        }

        int index =
            random.NextInt32(
                _count);

        GetSlotReadOnly(index)
            .CopyTo(destination);
    }

    private Span<double> GetSlot(int index) =>
        _storage.AsSpan(
            index * Dimension,
            Dimension);

    private ReadOnlySpan<double> GetSlotReadOnly(int index) =>
        _storage.AsSpan(
            index * Dimension,
            Dimension);
} // End the scope of the members that make up DeExternalArchive.