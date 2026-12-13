namespace MetaheuristicsPlatform.Evaluation; // Keep the following types in the MetaheuristicsPlatform.Evaluation namespace.

/// <summary>
/// Improves a decoded solution, for example with local search, and may replace
/// the solution value itself.
/// </summary>
/// <remarks>
/// The solution is passed by ref so the contract is correct for both mutable
/// reference types and value-type solution representations.
/// </remarks>
public interface ISolutionImprover<TSolution> // Define the contract that implementations of ISolutionImprover must supply.
{ // Keep the implementation and owned state for ISolutionImprover within this type.
    /// <returns>True when the improvement stage changed or replaced the solution.</returns>
    bool Improve( // Expose the result of improve through the bool contract.
        ref TSolution solution, // Allow this operation to update the caller's incumbent solution reference or value.
        CancellationToken cancellationToken = default); // Receive the cancellation signal owned by the caller.
} // End the scope of the members that make up ISolutionImprover.