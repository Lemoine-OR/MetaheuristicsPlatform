namespace MetaheuristicsPlatform.Algorithms.TS; // Keep tabu search policies and trajectory implementations in the same family.

/// <summary>
/// Short-term tabu memory indexed by domain attributes.
/// </summary>
public interface ITabuMemory<TAttribute> // Define the contract that implementations of ITabuMemory must supply.
    where TAttribute : notnull // Require TAttribute to satisfy the operations used by this generic implementation.
{ // Keep the implementation and owned state for ITabuMemory within this type.
    /// <summary>Gets the number of attributes currently retained in memory.</summary>
    int Count { get; } // Gets the number of attributes currently retained in memory.

    /// <summary>Advances memory to the supplied search iteration.</summary>
    /// <param name="iteration">Current iteration used to expire obsolete restrictions.</param>
    void Advance(long iteration); // Advances memory to the supplied search iteration.

    /// <summary>Checks whether an attribute is forbidden at a search iteration.</summary>
    /// <param name="attribute">Domain attribute to look up.</param>
    /// <param name="iteration">Search iteration at which to test the restriction.</param>
    /// <returns>True when the attribute remains tabu.</returns>
    bool IsTabu( // Checks whether an attribute is forbidden at a search iteration.
        in TAttribute attribute, // Domain attribute to look up.
        long iteration); // Search iteration at which to test the restriction.

    /// <summary>Registers a tabu restriction for one domain attribute.</summary>
    /// <param name="attribute">Domain attribute to forbid.</param>
    /// <param name="tabuUntilIteration">Iteration boundary stored for the restriction.</param>
    void Register( // Registers a tabu restriction for one domain attribute.
        in TAttribute attribute, // Domain attribute to forbid.
        long tabuUntilIteration); // Iteration boundary stored for the restriction.
} // End the scope of the members that make up ITabuMemory.
