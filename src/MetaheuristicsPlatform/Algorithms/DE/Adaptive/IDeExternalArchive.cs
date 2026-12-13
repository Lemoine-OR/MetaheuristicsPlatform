using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep adaptive differential evolution variants with their parameter policies.

/// <summary>
/// External vector archive contract for JADE/SHADE-family mutation.
/// </summary>
public interface IDeExternalArchive // Define the contract that implementations of IDeExternalArchive must supply.
{ // Keep the implementation and owned state for IDeExternalArchive within this type.
    /// <summary>Gets the current number of vectors in the archive.</summary>
    int Count { get; } // Gets the current number of vectors in the archive.

    /// <summary>Gets the maximum number of vectors the archive can retain.</summary>
    int Capacity { get; } // Gets the maximum number of vectors the archive can retain.

    /// <summary>Gets the number of coordinates in each archived vector.</summary>
    int Dimension { get; } // Gets the number of coordinates in each archived vector.

    /// <summary>Removes the vectors retained by the archive.</summary>
    void Clear(); // Removes the vectors retained by the archive.

    /// <summary>Registers a vector with the bounded archive.</summary>
    /// <param name="vector">Coordinates to retain for future mutation.</param>
    /// <param name="random">Run-owned source available for archive replacement.</param>
    void Add( // Registers a vector with the bounded archive.
        ReadOnlySpan<double> vector, // Coordinates to retain for future mutation.
        IRandomSource random); // Run-owned source available for archive replacement.

    /// <summary>Copies a sampled archive vector into caller-owned storage.</summary>
    /// <param name="random">Run-owned source used to choose an archive entry.</param>
    /// <param name="destination">Storage receiving the sampled coordinates.</param>
    void CopyRandomTo( // Copies a sampled archive vector into caller-owned storage.
        IRandomSource random, // Run-owned source used to choose an archive entry.
        Span<double> destination); // Storage receiving the sampled coordinates.
} // End the scope of the members that make up IDeExternalArchive.