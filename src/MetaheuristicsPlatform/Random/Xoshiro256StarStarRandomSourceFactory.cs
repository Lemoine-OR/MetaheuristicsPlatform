namespace MetaheuristicsPlatform.Random; // Keep the following types in the MetaheuristicsPlatform.Random namespace.

/// <summary>
/// Creates Xoshiro256** random sources.
/// </summary>
public sealed class Xoshiro256StarStarRandomSourceFactory : IRandomSourceFactory // Provide the IRandomSourceFactory contract through Xoshiro256StarStarRandomSourceFactory.
{ // Keep the implementation and owned state for Xoshiro256StarStarRandomSourceFactory within this type.
    private Xoshiro256StarStarRandomSourceFactory() // Initialize a Xoshiro256StarStarRandomSourceFactory with the state supplied by its caller.
    { // Establish the initial state of Xoshiro256StarStarRandomSourceFactory.
    } // Complete Xoshiro256StarStarRandomSourceFactory construction after its initialization steps.

    /// <summary>Gets the shared stateless factory.</summary>
    public static Xoshiro256StarStarRandomSourceFactory Instance { get; } = new(); // Gets the shared stateless factory.

    /// <inheritdoc />
    public string Id => "xoshiro256starstar-splitmix64"; // Expose the id through this member.

    /// <inheritdoc />
    public IRandomSource Create(ulong seed) => new Xoshiro256StarStarRandomSource(seed); // Construct the  consumed by the caller.
} // End the scope of the members that make up Xoshiro256StarStarRandomSourceFactory.