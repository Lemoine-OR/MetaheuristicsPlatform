using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.HyperHeuristics.IlsBanditHyperHeuristic; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Ils Bandit Hyper Heuristic.</summary>
public static class IlsBanditHyperHeuristicOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>A methodology for determining an effective subset of heuristics in selection hyper-heuristics</i> (2017).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Soria-Alcaraz, Ochoa, Sotelo-Figeroa & Burke", // Preserve the author attribution and order used by this catalog record.
            2017, // Store the year as a bibliographic field independently of the title.
            "A methodology for determining an effective subset of heuristics in selection hyper-heuristics", // Use the publication title for human-readable provenance.
            "European Journal of Operational Research 260(3), 972-983", // Carry the recorded venue or edition details for citation rendering.
            "10.1016/j.ejor.2017.01.042"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
