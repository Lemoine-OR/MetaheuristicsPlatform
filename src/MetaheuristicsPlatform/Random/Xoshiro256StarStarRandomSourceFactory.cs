namespace MetaheuristicsPlatform.Random;

/// <summary>
/// Creates Xoshiro256** random sources.
/// </summary>
public sealed class Xoshiro256StarStarRandomSourceFactory : IRandomSourceFactory
{
    private Xoshiro256StarStarRandomSourceFactory()
    { // Establish the initial state of Xoshiro256StarStarRandomSourceFactory.
    } // Complete Xoshiro256StarStarRandomSourceFactory construction after its initialization steps.

    /// <summary>Gets the shared stateless factory.</summary>
    public static Xoshiro256StarStarRandomSourceFactory Instance { get; } = new(); // Gets the shared stateless factory.

    /// <inheritdoc />
    public string Id => "xoshiro256starstar-splitmix64";

    /// <inheritdoc />
    public IRandomSource Create(ulong seed) => new Xoshiro256StarStarRandomSource(seed);
}