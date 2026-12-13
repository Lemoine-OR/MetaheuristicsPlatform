using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Constraints.AdaptivePenaltyGa; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Adaptive Penalty Ga.</summary>
public static class AdaptivePenaltyGaOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>An adaptive penalty scheme for genetic algorithms in structural optimization</i> (2004).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Lemonge & Barbosa", // Preserve the author attribution and order used by this catalog record.
            2004, // Store the year as a bibliographic field independently of the title.
            "An adaptive penalty scheme for genetic algorithms in structural optimization", // Use the publication title for human-readable provenance.
            "International Journal for Numerical Methods in Engineering 59, 703-736", // Carry the recorded venue or edition details for citation rendering.
            "10.1002/nme.899"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
