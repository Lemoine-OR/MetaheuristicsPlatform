namespace MetaheuristicsPlatform.Algorithms.TS;

/// <summary>
/// Short-term tabu memory indexed by domain attributes.
/// </summary>
public interface ITabuMemory<TAttribute>
    where TAttribute : notnull
{
    /// <summary>Gets the number of attributes currently retained in memory.</summary>
    int Count { get; }

    /// <summary>Advances memory to the supplied search iteration.</summary>
    /// <param name="iteration">Current iteration used to expire obsolete restrictions.</param>
    void Advance(long iteration);

    /// <summary>Checks whether an attribute is forbidden at a search iteration.</summary>
    /// <param name="attribute">Domain attribute to look up.</param>
    /// <param name="iteration">Search iteration at which to test the restriction.</param>
    /// <returns>True when the attribute remains tabu.</returns>
    bool IsTabu(
        in TAttribute attribute,
        long iteration);

    /// <summary>Registers a tabu restriction for one domain attribute.</summary>
    /// <param name="attribute">Domain attribute to forbid.</param>
    /// <param name="tabuUntilIteration">Iteration boundary stored for the restriction.</param>
    void Register(
        in TAttribute attribute,
        long tabuUntilIteration);
}
