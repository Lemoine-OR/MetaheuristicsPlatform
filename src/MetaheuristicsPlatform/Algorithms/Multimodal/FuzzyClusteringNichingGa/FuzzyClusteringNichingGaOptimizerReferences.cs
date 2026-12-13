using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Multimodal.FuzzyClusteringNichingGa; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Fuzzy Clustering Niching Ga.</summary>
public static class FuzzyClusteringNichingGaOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>A fuzzy clustering-based niching approach to multimodal function optimization</i> (2000).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Imrani, Bouroumi, Zine & Limouri", // Preserve the author attribution and order used by this catalog record.
            2000, // Store the year as a bibliographic field independently of the title.
            "A fuzzy clustering-based niching approach to multimodal function optimization", // Use the publication title for human-readable provenance.
            "Cognitive Systems Research 1(2), 119-133", // Carry the recorded venue or edition details for citation rendering.
            "10.1016/S1389-0417(99)00013-3"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
