using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Constraints.HomomorphousMappingEa; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Homomorphous Mapping Ea.</summary>
public static class HomomorphousMappingEaOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Evolutionary algorithms, homomorphous mappings, and constrained parameter optimization</i> (1999).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Koziel & Michalewicz", // Preserve the author attribution and order used by this catalog record.
            1999, // Store the year as a bibliographic field independently of the title.
            "Evolutionary algorithms, homomorphous mappings, and constrained parameter optimization", // Use the publication title for human-readable provenance.
            "Evolutionary Computation 7(1), 19-44", // Carry the recorded venue or edition details for citation rendering.
            "10.1162/evco.1999.7.1.19"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
