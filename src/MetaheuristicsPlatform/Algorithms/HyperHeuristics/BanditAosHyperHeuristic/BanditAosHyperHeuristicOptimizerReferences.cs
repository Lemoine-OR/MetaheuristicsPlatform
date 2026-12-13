using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.HyperHeuristics.BanditAosHyperHeuristic; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Bandit Aos Hyper Heuristic.</summary>
public static class BanditAosHyperHeuristicOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Analyzing bandit-based adaptive operator selection mechanisms</i> (2010).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Fialho, Da Costa, Schoenauer & Sebag", // Preserve the author attribution and order used by this catalog record.
            2010, // Store the year as a bibliographic field independently of the title.
            "Analyzing bandit-based adaptive operator selection mechanisms", // Use the publication title for human-readable provenance.
            "Annals of Mathematics and Artificial Intelligence 60, 25-64", // Carry the recorded venue or edition details for citation rendering.
            "10.1007/s10472-010-9213-y"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
