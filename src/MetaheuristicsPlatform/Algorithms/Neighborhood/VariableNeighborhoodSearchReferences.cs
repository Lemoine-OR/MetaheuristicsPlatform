using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Neighborhood; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Canonical scientific references for Variable Neighborhood Search.</summary>
public static class VariableNeighborhoodSearchReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Original Variable Neighborhood Search paper.</summary>
    public static ScientificReference MladenovicHansen1997 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Nenad Mladenovic; Pierre Hansen", // Preserve the author attribution and order used by this catalog record.
        1997, // Store the year as a bibliographic field independently of the title.
        "Variable neighborhood search", // Use the publication title for human-readable provenance.
        "Computers & Operations Research 24(11), 1097-1100", // Carry the recorded venue or edition details for citation rendering.
        "10.1016/S0305-0548(97)00031-2"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Principles, basic schemes and applications of VNS.</summary>
    public static ScientificReference HansenMladenovic2001 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Pierre Hansen; Nenad Mladenovic", // Preserve the author attribution and order used by this catalog record.
        2001, // Store the year as a bibliographic field independently of the title.
        "Variable neighborhood search: Principles and applications", // Use the publication title for human-readable provenance.
        "European Journal of Operational Research 130(3), 449-467", // Carry the recorded venue or edition details for citation rendering.
        "10.1016/S0377-2217(00)00100-4"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
