namespace MetaheuristicsPlatform.Evaluation; // Keep the following types in the MetaheuristicsPlatform.Evaluation namespace.

/// <summary>
/// Repairs a decoded solution and may replace the solution value itself.
/// </summary>
/// <remarks>
/// The solution is passed by ref so the contract is correct for both mutable
/// reference types and value-type solution representations.
/// </remarks>
public interface ISolutionRepair<TSolution> // Define the contract that implementations of ISolutionRepair must supply.
{ // Keep the implementation and owned state for ISolutionRepair within this type.
    /// <returns>True when the repair changed or replaced the solution.</returns>
    bool Repair( // Project or adjust the proposed candidate to the supported representation.
        ref TSolution solution, // Allow this operation to update the caller's incumbent solution reference or value.
        CancellationToken cancellationToken = default); // Receive the cancellation signal owned by the caller.
} // End the scope of the members that make up ISolutionRepair.