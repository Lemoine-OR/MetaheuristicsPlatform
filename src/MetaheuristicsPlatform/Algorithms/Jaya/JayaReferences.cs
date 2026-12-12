using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Jaya; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Jaya.</summary>
public static class JayaReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Jaya: A simple and new optimization algorithm for solving constrained and unconstrained optimization problems</i> (2016).</summary>
    public static ScientificReference Rao2016 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Rao", // Preserve the author attribution and order used by this catalog record.
            2016, // Store the year as a bibliographic field independently of the title.
            "Jaya: A simple and new optimization algorithm for solving constrained and unconstrained optimization problems", // Use the publication title for human-readable provenance.
            "International Journal of Industrial Engineering Computations 7(1), 19-34", // Carry the recorded venue or edition details for citation rendering.
            "10.5267/j.ijiec.2015.8.004"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
