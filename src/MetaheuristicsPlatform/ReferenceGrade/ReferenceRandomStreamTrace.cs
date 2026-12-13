using System.Buffers.Binary; // Bring the System.Buffers.Binary contracts into scope for this file.
using System.Security.Cryptography; // Bring the System.Security.Cryptography contracts into scope for this file.
using System.Text; // Bring the System.Text contracts into scope for this file.

namespace MetaheuristicsPlatform.ReferenceGrade; // Keep the following types in the MetaheuristicsPlatform.ReferenceGrade namespace.

/// <summary>Records how one named random stream was identified and seeded.</summary>
/// <param name="StreamName">Name used to identify the random substream.</param>
/// <param name="Ordinal">Ordinal used to distinguish streams carrying the same name.</param>
/// <param name="DerivedSeed">Seed derived for the named stream and ordinal.</param>
public sealed record ReferenceRandomStreamEntry( // Keep the supplied values together in the ReferenceRandomStreamEntry record.
    string StreamName, // Name used to identify the random substream.
    int Ordinal, // Ordinal used to distinguish streams carrying the same name.
    ulong DerivedSeed); // Seed derived for the named stream and ordinal.

/// <summary>Records the derivation of named random streams from a common seed.</summary>
public sealed class ReferenceRandomStreamTrace // Records the derivation of named random streams from a common seed.
{ // Keep the implementation and owned state for ReferenceRandomStreamTrace within this type.
    private readonly List<ReferenceRandomStreamEntry> _entries = new(); // Keep the entries as state owned by this type.

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="masterSeed">Seed from which the named random streams are derived.</param>
    public ReferenceRandomStreamTrace(ulong masterSeed) // Initializes the component with the supplied settings.
    { // Establish the initial state of ReferenceRandomStreamTrace.
        MasterSeed = masterSeed; // Set the master seed for later work on this path.
    } // Complete ReferenceRandomStreamTrace construction after its initialization steps.

    /// <summary>The root seed used to derive named random streams.</summary>
    public ulong MasterSeed { get; } // The root seed used to derive named random streams.
    /// <summary>The stream entries recorded in the reproducibility trace.</summary>
    public IReadOnlyList<ReferenceRandomStreamEntry> Entries => _entries; // The stream entries recorded in the reproducibility trace.

    /// <summary>Derives a reproducible seed from the master seed, stream name and ordinal.</summary>
    /// <param name="streamName">The name of the logical random stream.</param>
    /// <param name="ordinal">The occurrence or slot index within that stream.</param>
    /// <returns>The seed for the identified stream.</returns>
    public ulong DeriveSeed( // Derives a reproducible seed from the master seed, stream name and ordinal.
        string streamName, // The name of the logical random stream.
        int ordinal = 0) // The occurrence or slot index within that stream.
    { // Prepare the local state needed to produce the result of DeriveSeed.
        if (string.IsNullOrWhiteSpace(streamName)) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Random stream name must not be empty.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(streamName)); // Use the value computed by nameof as an input to ArgumentException.
        if (ordinal < 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(ordinal)); // Stop this path and report the exception instead of returning a partial result.
        if (_entries.Any(x => x.StreamName == streamName && x.Ordinal == ordinal)) // Reject the invalid input or state before the remaining operation can use it.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "The same named random stream ordinal cannot be registered twice."); // Supply this fixed value at argument 1 of InvalidOperationException.

        byte[] nameBytes = Encoding.UTF8.GetBytes(streamName.Trim()); // Keep the name bytes local to the operation that uses it below.
        byte[] payload = new byte[12 + nameBytes.Length]; // Keep the payload local to the operation that uses it below.
        BinaryPrimitives.WriteUInt64LittleEndian(payload.AsSpan(0, 8), MasterSeed); // Perform the write uint64 little endian operation before continuing with this path.
        BinaryPrimitives.WriteInt32LittleEndian(payload.AsSpan(8, 4), ordinal); // Perform the write int32 little endian operation before continuing with this path.
        nameBytes.AsSpan().CopyTo(payload.AsSpan(12)); // Apply CopyTo at this point before continuing.

        byte[] hash = SHA256.HashData(payload); // Keep the hash local to the operation that uses it below.
        ulong seed = BinaryPrimitives.ReadUInt64LittleEndian(hash.AsSpan(0, 8)); // Compute the seed controlling the stochastic sequence once for the operations that follow.
        _entries.Add(new ReferenceRandomStreamEntry(streamName.Trim(), ordinal, seed)); // Retain the supplied entry in the destination collection.
        return seed; // Return the seed controlling the stochastic sequence to the caller.
    } // End DeriveSeed after resolving its result or failure path.
} // End the scope of the members that make up ReferenceRandomStreamTrace.
