using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.BiogeographyBasedOptimization; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Biogeography Based Optimization.</summary>
public static class BiogeographyBasedOptimizationReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Biogeography-Based Optimization</i> (2008).</summary>
    public static ScientificReference Simon2008 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Simon", // Preserve the author attribution and order used by this catalog record.
            2008, // Store the year as a bibliographic field independently of the title.
            "Biogeography-Based Optimization", // Use the publication title for human-readable provenance.
            "IEEE Transactions on Evolutionary Computation 12(6), 702-713", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/TEVC.2008.919004"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
