using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.PSO.BareBones; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Bare Bones Pso.</summary>
public static class BareBonesPsoReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Bare bones particle swarms</i> (2003).</summary>
    public static ScientificReference Kennedy2003 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Kennedy", // Preserve the author attribution and order used by this catalog record.
            2003, // Store the year as a bibliographic field independently of the title.
            "Bare bones particle swarms", // Use the publication title for human-readable provenance.
            "Proceedings of the 2003 IEEE Swarm Intelligence Symposium, 80-87", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/SIS.2003.1202251"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
