namespace MetaheuristicsPlatform.Parameters;

/// <summary>
/// Parameter object for algorithms that require no algorithm-specific configuration.
/// </summary>
public sealed class NoMetaheuristicParameters : IMetaheuristicParameters
{
    private NoMetaheuristicParameters()
    { // Establish the initial state of NoMetaheuristicParameters.
    } // Complete NoMetaheuristicParameters construction after its initialization steps.

    /// <summary>Gets the shared parameterless configuration.</summary>
    public static NoMetaheuristicParameters Instance { get; } = new(); // Gets the shared parameterless configuration.

    /// <inheritdoc />
    public void Validate()
    { // Check the preconditions handled by Validate.
    } // Return normally once the applicable validation checks have passed.
}