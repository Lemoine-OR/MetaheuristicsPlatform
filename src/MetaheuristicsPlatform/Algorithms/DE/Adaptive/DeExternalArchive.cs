using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep adaptive differential evolution variants with their parameter policies.

/// <summary>
/// Flat deterministic external archive.
///
/// When full, adding a vector is equivalent to appending it to Capacity+1
/// candidates and uniformly removing one candidate. If the removed candidate is
/// the newly added vector, the archive remains unchanged; otherwise the selected
/// existing slot is replaced.
/// </summary>
public sealed class DeExternalArchive : // Keep the state and operations for DeExternalArchive together.
    IDeExternalArchive // Provide the IDeExternalArchive contract through this implementation.
{ // Keep the implementation and owned state for DeExternalArchive within this type.
    private readonly double[] _storage; // Keep the storage as state owned by this type.
    private int _count; // Keep the count as state owned by this type.

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="capacity">Number of entries that the storage can hold.</param>
    /// <param name="dimension">Number of coordinates per solution or archived vector.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public DeExternalArchive( // Initializes the component with the supplied settings.
        int capacity, // Number of entries that the storage can hold.
        int dimension) // Number of coordinates per solution or archived vector.
    { // Establish the initial state of DeExternalArchive.
        if (capacity <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(capacity)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(dimension)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        Capacity = capacity; // Set the capacity for later work on this path.
        Dimension = dimension; // Set the dimension for later work on this path.

        _storage = // Replace the storage with the value returned by AllocateUninitializedArray.
            GC.AllocateUninitializedArray<double>( // Use the result of AllocateUninitializedArray to refresh the storage.
                checked( // Require overflow to be detected during the following calculation.
                    capacity * // Use the capacity as a factor in the product.
                    dimension)); // Use the number of decision coordinates in the multiplicative term.
    } // Complete DeExternalArchive construction after its initialization steps.

    /// <summary>Gets the current number of vectors in the archive.</summary>
    public int Count => // Expose the count through this member.
        _count; // Resolve the value returned as the count.

    /// <summary>Gets the maximum number of vectors the archive can retain.</summary>
    public int Capacity { get; } // Gets the maximum number of vectors the archive can retain.

    /// <summary>Gets the number of coordinates in each archived vector.</summary>
    public int Dimension { get; } // Gets the number of coordinates in each archived vector.

    /// <summary>Removes the vectors retained by the archive.</summary>
    public void Clear() => // Removes the vectors retained by the archive.
        _count = 0; // Set the count for later work on this path.

    /// <summary>Registers a vector with the bounded archive.</summary>
    /// <param name="vector">Coordinates to retain for future mutation.</param>
    /// <param name="random">Run-owned source available for archive replacement.</param>
    public void Add( // Registers a vector with the bounded archive.
        ReadOnlySpan<double> vector, // Coordinates to retain for future mutation.
        IRandomSource random) // Run-owned source available for archive replacement.
    { // Limit intermediate state for Add to the current operation.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (vector.Length != Dimension) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Archive vector dimension mismatch.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(vector)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        if (_count < Capacity) // Enter this case when the value reaches the lower side of the comparison boundary.
        { // Keep the work that depends on this condition within the guarded path.
            vector.CopyTo( // Transfer the values in source order into the selected destination.
                GetSlot(_count)); // Write the copied values into this destination while preserving source order.

            _count++; // Advance the count after processing the current value.
            return; // Exit this path before performing the remaining work of the operation.
        } // Rejoin the enclosing operation after handling this condition.

        int removedIndex = // Record the removed index for later lookup or update.
            random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                Capacity + 1); // Set the exclusive upper endpoint of the integer draw.

        if (removedIndex == Capacity) // Apply the case that requires these values to match.
        { // Resolve this case immediately instead of running the rest of the operation.
            // The newly appended vector is the one removed.
            return; // Exit this path before performing the remaining work of the operation.
        } // Continue into the remaining work only when this early-return condition does not hold.

        vector.CopyTo( // Transfer the values in source order into the selected destination.
            GetSlot(removedIndex)); // Write the copied values into this destination while preserving source order.
    } // Return control to the caller after Add completes.

    /// <summary>
    /// Zero-allocation indexed read access used by archive-aware DE mutation.
    /// </summary>
    public ReadOnlySpan<double> GetVectorReadOnly( // Zero-allocation indexed read access used by archive-aware DE mutation.
        int index) // Receive the index through the int contract.
    { // Resolve the requested value from the available inputs and state.
        if ((uint)index >= (uint)_count) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(index)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        return GetSlotReadOnly(index); // Return the result produced by GetSlotReadOnly directly to the caller.
    } // End the lookup after resolving the requested value or its failure path.

    /// <summary>
    /// Randomly removes owned archive vectors until Count is at most maxCount.
    /// Storage capacity is unchanged.
    /// </summary>
    public void TrimToCount( // Perform trim to count using the supplied inputs.
        int maxCount, // Use the caller's max count to scope this operation.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Limit intermediate state for TrimToCount to the current operation.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (maxCount < 0 || // Reject the invalid input or state before the remaining operation can use it.
            maxCount > Capacity) // Allow this final alternative to satisfy the branch condition.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(maxCount)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        while (_count > maxCount) // Recheck the continuation condition before performing another pass.
        { // Perform one pass while the loop condition still permits progress.
            int removedIndex = // Record the removed index for later lookup or update.
                random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                    _count); // Set the exclusive upper endpoint of the integer draw.

            int lastIndex = // Record the last index for later lookup or update.
                _count - 1; // Provide the initial value for the last index.

            if (removedIndex != lastIndex) // Handle the case where the compared values differ.
            { // Keep the work that depends on this condition within the guarded path.
                GetSlotReadOnly(lastIndex) // Supply the final input to GetSlotReadOnly before using its outcome.
                    .CopyTo( // Read or invoke the copy to member on the value produced above.
                        GetSlot(removedIndex)); // Write the copied values into this destination while preserving source order.
            } // Rejoin the enclosing operation after handling this condition.

            _count--; // Reduce the count after the current step.
        } // Return to the condition before attempting another pass.
    } // Return control to the caller after TrimToCount completes.

    /// <summary>Copies a sampled archive vector into caller-owned storage.</summary>
    /// <param name="random">Run-owned source used to choose an archive entry.</param>
    /// <param name="destination">Storage receiving the sampled coordinates.</param>
    public void CopyRandomTo( // Copies a sampled archive vector into caller-owned storage.
        IRandomSource random, // Run-owned source used to choose an archive entry.
        Span<double> destination) // Storage receiving the sampled coordinates.
    { // Perform this transfer without exposing intermediate buffer state.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (_count == 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Cannot sample an empty DE archive."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Continue into the operation only when the guard permits it.

        if (destination.Length != Dimension) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Destination dimension mismatch.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(destination)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        int index = // Keep the index local to the operation that uses it below.
            random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                _count); // Set the exclusive upper endpoint of the integer draw.

        GetSlotReadOnly(index) // Supply the final input to GetSlotReadOnly before using its outcome.
            .CopyTo(destination); // Read or invoke the copy to member on the value produced above.
    } // Finish the transfer before its destination is used by subsequent operations.

    private Span<double> GetSlot(int index) => // Expose the result of get slot through the Span<double> contract.
        _storage.AsSpan( // Produce the result of GetSlot from this expression.
            index * Dimension, // Use the scaled result as input 1 to AsSpan.
            Dimension); // Supply Dimension as input 2 to AsSpan.

    private ReadOnlySpan<double> GetSlotReadOnly(int index) => // Expose the result of get slot read only through the ReadOnlySpan<double> contract.
        _storage.AsSpan( // Produce the result of GetSlotReadOnly from this expression.
            index * Dimension, // Use the scaled result as input 1 to AsSpan.
            Dimension); // Supply Dimension as input 2 to AsSpan.
} // End the scope of the members that make up DeExternalArchive.