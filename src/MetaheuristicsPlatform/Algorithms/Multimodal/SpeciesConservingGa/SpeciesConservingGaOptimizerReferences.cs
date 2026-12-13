using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Multimodal.SpeciesConservingGa; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Species Conserving Ga.</summary>
public static class SpeciesConservingGaOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>A species conserving genetic algorithm for multimodal function optimization</i> (2002).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Li, Balazs, Parks & Clarkson", // Preserve the author attribution and order used by this catalog record.
            2002, // Store the year as a bibliographic field independently of the title.
            "A species conserving genetic algorithm for multimodal function optimization", // Use the publication title for human-readable provenance.
            "Evolutionary Computation 10(3), 207-234", // Carry the recorded venue or edition details for citation rendering.
            "10.1162/106365602760234081"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
