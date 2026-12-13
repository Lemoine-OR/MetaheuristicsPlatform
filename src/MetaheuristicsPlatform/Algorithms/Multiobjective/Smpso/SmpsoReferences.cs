using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Smpso; // Keep the citations next to the algorithm or component that uses them.
/// <summary>Provides the bibliographic records associated with Smpso.</summary>
public static class SmpsoReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>SMPSO: A New PSO-Based Metaheuristic for Multi-objective Optimization</i> (2009).</summary>
    public static ScientificReference NebroEtAl2009 { get; } = // Expose the shared bibliographic record under a stable member name.
        new("Nebro, Durillo, Garcia-Nieto, Coello Coello, Luna & Alba", 2009, // Construct a complete citation once for reuse by descriptors.
            "SMPSO: A New PSO-Based Metaheuristic for Multi-objective Optimization", // Use the publication title for human-readable provenance.
            "IEEE MCDM 2009, 66-73", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/MCDM.2009.4938830"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
