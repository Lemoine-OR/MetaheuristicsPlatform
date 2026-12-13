using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.BatAlgorithm; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Bat Algorithm.</summary>
public static class BatAlgorithmReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>A New Metaheuristic Bat-Inspired Algorithm</i> (2010).</summary>
    public static ScientificReference Yang2010 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Yang", // Preserve the author attribution and order used by this catalog record.
            2010, // Store the year as a bibliographic field independently of the title.
            "A New Metaheuristic Bat-Inspired Algorithm", // Use the publication title for human-readable provenance.
            "Nature Inspired Cooperative Strategies for Optimization (NICSO 2010), Studies in Computational Intelligence 284, 65-74", // Carry the recorded venue or edition details for citation rendering.
            "10.1007/978-3-642-12538-6_6"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
