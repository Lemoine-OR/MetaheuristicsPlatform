using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Multimodal.BiobjectiveMultimodalEa; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Biobjective Multimodal Ea.</summary>
public static class BiobjectiveMultimodalEaOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Multimodal optimization using a bi-objective evolutionary algorithm</i> (2012).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Deb & Saha", // Preserve the author attribution and order used by this catalog record.
            2012, // Store the year as a bibliographic field independently of the title.
            "Multimodal optimization using a bi-objective evolutionary algorithm", // Use the publication title for human-readable provenance.
            "Evolutionary Computation 20(1), 27-62", // Carry the recorded venue or edition details for citation rendering.
            "10.1162/EVCO_a_00042"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
