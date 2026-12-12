using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Constraints.GenocopIII; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Genocop III.</summary>
public static class GenocopIIIOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>GENOCOP III: A co-evolutionary algorithm for numerical optimization problems with nonlinear constraints</i> (1995).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Michalewicz & Nazhiyath", // Preserve the author attribution and order used by this catalog record.
            1995, // Store the year as a bibliographic field independently of the title.
            "GENOCOP III: A co-evolutionary algorithm for numerical optimization problems with nonlinear constraints", // Use the publication title for human-readable provenance.
            "Proceedings of the 2nd IEEE International Conference on Evolutionary Computation", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/ICEC.1995.487460"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
