namespace MetaheuristicsPlatform.Random; // Keep the following types in the MetaheuristicsPlatform.Random namespace.

/// <summary>
/// Creates deterministic random sources from explicit seeds.
/// </summary>
public interface IRandomSourceFactory // Define the contract that implementations of IRandomSourceFactory must supply.
{ // Keep the implementation and owned state for IRandomSourceFactory within this type.
    /// <summary>Gets a stable implementation identifier for experiment metadata.</summary>
    string Id { get; } // Gets a stable implementation identifier for experiment metadata.

    /// <summary>Creates a new source initialized with <paramref name="seed"/>.</summary>
    IRandomSource Create(ulong seed); // Construct the  consumed by the caller.
} // End the scope of the members that make up IRandomSourceFactory.