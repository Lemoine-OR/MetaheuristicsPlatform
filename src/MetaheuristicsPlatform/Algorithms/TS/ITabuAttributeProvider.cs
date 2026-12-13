namespace MetaheuristicsPlatform.Algorithms.TS; // Keep tabu search policies and trajectory implementations in the same family.

/// <summary>
/// Maps domain moves to solution attributes used by short-term tabu memory.
/// </summary>
/// <remarks>
/// Candidate and registered attributes are deliberately distinct. For an assignment move,
/// the candidate attribute can represent the value being entered while the registered
/// attribute can represent the value just left, thereby forbidding an immediate reversal.
/// </remarks>
public interface ITabuAttributeProvider<TSolution, TMove, TAttribute> // Define the contract that implementations of ITabuAttributeProvider must supply.
    where TAttribute : notnull // Require TAttribute to satisfy the operations used by this generic implementation.
{ // Keep the implementation and owned state for ITabuAttributeProvider within this type.
    /// <summary>Obtains the attribute to test against tabu memory.</summary>
    /// <param name="solution">Solution before applying the move.</param>
    /// <param name="move">Proposed move whose tabu attributes are queried.</param>
    /// <returns>The attribute used for the candidate's tabu check.</returns>
    TAttribute GetCandidateAttribute( // Obtains the attribute to test against tabu memory.
        in TSolution solution, // Solution before applying the move.
        in TMove move); // Proposed move whose tabu attributes are queried.

    /// <summary>Obtains the attribute to register after selecting the move.</summary>
    /// <param name="solution">Solution before applying the move.</param>
    /// <param name="move">Selected move whose associated attribute is registered.</param>
    /// <returns>The attribute to forbid in subsequent iterations.</returns>
    TAttribute GetAttributeToForbid( // Obtains the attribute to register after selecting the move.
        in TSolution solution, // Solution before applying the move.
        in TMove move); // Selected move whose associated attribute is registered.
} // End the scope of the members that make up ITabuAttributeProvider.
