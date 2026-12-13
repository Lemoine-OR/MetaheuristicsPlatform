using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Multimodal.NeighborhoodMutationDe; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Neighborhood Mutation De.</summary>
public static class NeighborhoodMutationDeOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Differential Evolution With Neighborhood Mutation for Multimodal Optimization</i> (2012).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Qu, Suganthan & Liang", // Preserve the author attribution and order used by this catalog record.
            2012, // Store the year as a bibliographic field independently of the title.
            "Differential Evolution With Neighborhood Mutation for Multimodal Optimization", // Use the publication title for human-readable provenance.
            "IEEE Transactions on Evolutionary Computation 16(5), 601-614", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/TEVC.2011.2161873"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
