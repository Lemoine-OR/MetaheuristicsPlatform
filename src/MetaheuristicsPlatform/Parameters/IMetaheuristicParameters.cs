namespace MetaheuristicsPlatform.Parameters; // Keep the following types in the MetaheuristicsPlatform.Parameters namespace.

/// <summary>
/// Contract implemented by every strongly typed algorithm-specific parameter object.
/// </summary>
public interface IMetaheuristicParameters // Define the contract that implementations of IMetaheuristicParameters must supply.
{ // Keep the implementation and owned state for IMetaheuristicParameters within this type.
    /// <summary>
    /// Validates the parameter set and throws an argument-related exception when invalid.
    /// </summary>
    void Validate(); // Validates the parameter set and throws an argument-related exception when invalid.
} // End the scope of the members that make up IMetaheuristicParameters.