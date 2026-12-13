namespace MetaheuristicsPlatform.Random;

/// <summary>
/// Creates deterministic random sources from explicit seeds.
/// </summary>
public interface IRandomSourceFactory
{ // Keep the implementation and owned state for IRandomSourceFactory within this type.
    /// <summary>Gets a stable implementation identifier for experiment metadata.</summary>
    string Id { get; } // Gets a stable implementation identifier for experiment metadata.

    /// <summary>Creates a new source initialized with <paramref name="seed"/>.</summary>
    IRandomSource Create(ulong seed);
} // End the scope of the members that make up IRandomSourceFactory.