namespace MetaheuristicsPlatform.Classification; // Keep this catalog contract with its consumers.

/// <summary>
/// Independent mechanisms used by a metaheuristic.
/// </summary>
[Flags] // Allow combinations of the independently defined bits.
public enum MetaheuristicMechanism // Describe mechanisms that may coexist in one implementation.
{ // Keep the serialized values explicit for callers.
    /// <summary>No search mechanism is recorded.</summary>
    None = 0, // Zero acts as the empty mechanism mask.
    /// <summary>Uses a neighborhood to propose related candidates.</summary>
    Neighborhood = 1 << 0, // Separate neighborhood proposal from the rule that accepts proposed moves.
    /// <summary>Maintains a sequence of visited search states.</summary>
    Trajectory = 1 << 1, // Record progression through visited states independently of the proposal rule.
    /// <summary>Uses variation operators such as mutation or recombination.</summary>
    EvolutionaryOperators = 1 << 2, // Identify variation operators independently of whether selection is adaptive.
    /// <summary>Uses information from interacting search agents.</summary>
    Swarm = 1 << 3, // Record agent-to-agent guidance separately from the family classification.
    /// <summary>Builds a solution incrementally from components.</summary>
    Constructive = 1 << 4, // Identify incremental candidate building as a search operator.
    /// <summary>Uses stored search history to guide future decisions.</summary>
    MemoryBased = 1 << 5, // Expose retained history as a distinct source of search decisions.
    /// <summary>Uses subproblems to organize search.</summary>
    Decomposition = 1 << 6, // Identify subproblem organization separately from candidate representation.
    /// <summary>Updates search controls using information obtained during the run.</summary>
    Adaptive = 1 << 7, // Identify controls driven by run observations.
    /// <summary>Combines multiple search mechanisms as part of a hybrid method.</summary>
    Hybrid = 1 << 8 // Mark composite search without losing the individual mechanism flags.
} // The values above describe the supported choices.
