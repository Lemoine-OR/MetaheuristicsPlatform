using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Constraints.EpsilonConstrainedDe; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Epsilon Constrained De.</summary>
public static class EpsilonConstrainedDeOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Solving Nonlinear Constrained Optimization Problems by the epsilon Constrained Differential Evolution</i> (2006).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Takahama, Sakai & Iwane", // Preserve the author attribution and order used by this catalog record.
            2006, // Store the year as a bibliographic field independently of the title.
            "Solving Nonlinear Constrained Optimization Problems by the epsilon Constrained Differential Evolution", // Use the publication title for human-readable provenance.
            "2006 IEEE International Conference on Systems, Man and Cybernetics", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/ICSMC.2006.385209"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
