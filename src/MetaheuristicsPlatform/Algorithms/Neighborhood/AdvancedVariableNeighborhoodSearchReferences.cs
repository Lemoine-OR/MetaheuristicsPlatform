using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Neighborhood; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Scientific references for advanced Variable Neighborhood Search variants.</summary>
public static class AdvancedVariableNeighborhoodSearchReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Canonical tutorial covering RVNS, GVNS, SVNS and advanced VNS variants.</summary>
    public static ScientificReference HansenMladenovicTodosijevicHanafi2017 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Pierre Hansen; Nenad Mladenovic; Raca Todosijevic; Said Hanafi", // Preserve the author attribution and order used by this catalog record.
        2017, // Store the year as a bibliographic field independently of the title.
        "Variable neighborhood search: basics and variants", // Use the publication title for human-readable provenance.
        "EURO Journal on Computational Optimization 5(3), 423-454", // Carry the recorded venue or edition details for citation rendering.
        "10.1007/s13675-016-0075-x"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
