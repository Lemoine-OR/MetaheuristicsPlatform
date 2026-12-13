namespace MetaheuristicsPlatform.Classification; // Keep this catalog contract with its consumers.

/// <summary>
/// High-level scientific families. Flags allow hybrid and cross-family methods.
/// </summary>
[Flags] // Allow combinations of the independently defined bits.
public enum MetaheuristicFamily // Describe scientific families independently of representation or execution mode.
{ // Keep the serialized values explicit for callers.
    /// <summary>No scientific family is recorded.</summary>
    None = 0, // Zero acts as the empty family mask.
    /// <summary>The method advances through successive search states.</summary>
    TrajectoryBased = 1 << 0, // Use this flag when the method advances one trajectory.
    /// <summary>The method exploits a neighborhood around a current solution.</summary>
    LocalSearch = 1 << 1, // Use this flag when neighborhood exploitation is a defining feature.
    /// <summary>The method evolves candidates through selection and variation.</summary>
    Evolutionary = 1 << 2, // Use this flag for methods based on evolution across candidates.
    /// <summary>The method uses interacting agents to guide search.</summary>
    SwarmIntelligence = 1 << 3, // Use this flag when collaboration among agents defines the family.
    /// <summary>The method builds solutions from partial assignments or components.</summary>
    Constructive = 1 << 4, // Use this flag when incremental construction defines the method.
    /// <summary>The method organizes the search into subproblems.</summary>
    DecompositionBased = 1 << 5, // Use this flag when the optimization is organized around subproblems.
    /// <summary>The method combines distinct search methodologies.</summary>
    Hybrid = 1 << 6, // Combine this flag with the contributing families when appropriate.
    /// <summary>The method belongs to a family outside the named categories.</summary>
    Other = 1 << 7 // Use this category for classifications outside the enumerated families.
} // The values above describe the supported choices.
