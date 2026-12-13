using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive;

/// <summary>
/// External vector archive contract for JADE/SHADE-family mutation.
/// </summary>
public interface IDeExternalArchive
{
    /// <summary>Gets the current number of vectors in the archive.</summary>
    int Count { get; }

    /// <summary>Gets the maximum number of vectors the archive can retain.</summary>
    int Capacity { get; }

    /// <summary>Gets the number of coordinates in each archived vector.</summary>
    int Dimension { get; }

    /// <summary>Removes the vectors retained by the archive.</summary>
    void Clear();

    /// <summary>Registers a vector with the bounded archive.</summary>
    /// <param name="vector">Coordinates to retain for future mutation.</param>
    /// <param name="random">Run-owned source available for archive replacement.</param>
    void Add(
        ReadOnlySpan<double> vector,
        IRandomSource random);

    /// <summary>Copies a sampled archive vector into caller-owned storage.</summary>
    /// <param name="random">Run-owned source used to choose an archive entry.</param>
    /// <param name="destination">Storage receiving the sampled coordinates.</param>
    void CopyRandomTo(
        IRandomSource random,
        Span<double> destination);
}