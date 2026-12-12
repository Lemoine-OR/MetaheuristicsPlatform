using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Mopso; // Keep the citations next to the algorithm or component that uses them.
/// <summary>Provides the bibliographic records associated with Mopso.</summary>
public static class MopsoReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Handling Multiple Objectives With Particle Swarm Optimization</i> (2004).</summary>
    public static ScientificReference CoelloPulidoLechuga2004 { get; } = // Expose the shared bibliographic record under a stable member name.
        new("Coello Coello, Pulido & Lechuga", 2004, // Construct a complete citation once for reuse by descriptors.
            "Handling Multiple Objectives With Particle Swarm Optimization", // Use the publication title for human-readable provenance.
            "IEEE Transactions on Evolutionary Computation 8(3), 256-279", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/TEVC.2004.826067"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
