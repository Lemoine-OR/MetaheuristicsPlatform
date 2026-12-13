using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Hype; // Keep the citations next to the algorithm or component that uses them.
/// <summary>Provides the bibliographic records associated with Hype.</summary>
public static class HypeReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>HypE: An Algorithm for Fast Hypervolume-Based Many-Objective Optimization</i> (2011).</summary>
    public static ScientificReference BaderZitzler2011 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Bader & Zitzler", // Preserve the author attribution and order used by this catalog record.
            2011, // Store the year as a bibliographic field independently of the title.
            "HypE: An Algorithm for Fast Hypervolume-Based Many-Objective Optimization", // Use the publication title for human-readable provenance.
            "Evolutionary Computation 19(1), 45-76", // Carry the recorded venue or edition details for citation rendering.
            "10.1162/EVCO_A_00009"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
