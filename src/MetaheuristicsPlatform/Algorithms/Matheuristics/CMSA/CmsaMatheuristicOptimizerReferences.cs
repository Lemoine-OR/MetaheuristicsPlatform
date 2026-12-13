using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.CMSA; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Cmsa Matheuristic.</summary>
public static class CmsaMatheuristicOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Construct, Merge, Solve &amp; Adapt A new general algorithm for combinatorial optimization</i> (2016).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Blum, Pinacho, Lopez-Ibanez & Lozano", // Preserve the author attribution and order used by this catalog record.
            2016, // Store the year as a bibliographic field independently of the title.
            "Construct, Merge, Solve & Adapt A new general algorithm for combinatorial optimization", // Use the publication title for human-readable provenance.
            "Computers & Operations Research 68, 75-88", // Carry the recorded venue or edition details for citation rendering.
            "10.1016/j.cor.2015.10.014"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
