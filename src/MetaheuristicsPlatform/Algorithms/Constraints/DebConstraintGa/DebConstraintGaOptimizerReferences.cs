using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Constraints.DebConstraintGa; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Deb Constraint Ga.</summary>
public static class DebConstraintGaOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>An efficient constraint handling method for genetic algorithms</i> (2000).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Deb", // Preserve the author attribution and order used by this catalog record.
            2000, // Store the year as a bibliographic field independently of the title.
            "An efficient constraint handling method for genetic algorithms", // Use the publication title for human-readable provenance.
            "Computer Methods in Applied Mechanics and Engineering 186, 311-338", // Carry the recorded venue or edition details for citation rendering.
            "10.1016/S0045-7825(99)00389-8"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
