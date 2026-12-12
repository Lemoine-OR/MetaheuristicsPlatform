using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.
namespace MetaheuristicsPlatform.Algorithms.SalpSwarm; // Keep the citations next to the algorithm or component that uses them.
/// <summary>Provides the bibliographic records associated with Salp Swarm Algorithm.</summary>
public static class SalpSwarmAlgorithmReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Salp Swarm Algorithm: A bio-inspired optimizer for engineering design problems</i> (2017).</summary>
    public static ScientificReference MirjaliliGandomiMirjaliliSaremiFarisMirjalili2017 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Mirjalili, Gandomi, Mirjalili, Saremi, Faris & Mirjalili", // Preserve the author attribution and order used by this catalog record.
            2017, // Store the year as a bibliographic field independently of the title.
            "Salp Swarm Algorithm: A bio-inspired optimizer for engineering design problems", // Use the publication title for human-readable provenance.
            "Advances in Engineering Software 114, 163-191", // Carry the recorded venue or edition details for citation rendering.
            "10.1016/j.advengsoft.2017.07.002"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
