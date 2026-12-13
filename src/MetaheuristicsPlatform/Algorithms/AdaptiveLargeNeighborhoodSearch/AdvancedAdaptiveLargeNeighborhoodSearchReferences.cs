using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.AdaptiveLargeNeighborhoodSearch; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Advanced Adaptive Large Neighborhood Search.</summary>
public static class AdvancedAdaptiveLargeNeighborhoodSearchReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Adaptive large neighborhood search for the vehicle routing problem with synchronization constraints at the delivery location</i> (2020).</summary>
    public static ScientificReference SarasolaEtAl2020 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Sarasola et al.", // Preserve the author attribution and order used by this catalog record.
            2020, // Store the year as a bibliographic field independently of the title.
            "Adaptive large neighborhood search for the vehicle routing problem with synchronization constraints at the delivery location", // Use the publication title for human-readable provenance.
            "Networks 76(3), 355-376", // Carry the recorded venue or edition details for citation rendering.
            "10.1002/net.21905"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Adaptive large neighborhood search for mixed integer programming</i> (2022).</summary>
    public static ScientificReference Hendel2022 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Hendel", // Preserve the author attribution and order used by this catalog record.
            2022, // Store the year as a bibliographic field independently of the title.
            "Adaptive large neighborhood search for mixed integer programming", // Use the publication title for human-readable provenance.
            "Mathematical Programming Computation 14, 185-221", // Carry the recorded venue or edition details for citation rendering.
            "10.1007/s12532-021-00209-7"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>A comparison of acceptance criteria for the adaptive large neighbourhood search metaheuristic</i> (2018).</summary>
    public static ScientificReference SantiniRopkeHvattum2018 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Santini, Ropke & Hvattum", // Preserve the author attribution and order used by this catalog record.
            2018, // Store the year as a bibliographic field independently of the title.
            "A comparison of acceptance criteria for the adaptive large neighbourhood search metaheuristic", // Use the publication title for human-readable provenance.
            "Journal of Heuristics 24(5), 783-815", // Carry the recorded venue or edition details for citation rendering.
            "10.1007/s10732-018-9377-x"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
