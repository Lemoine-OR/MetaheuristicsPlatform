using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.LargeNeighborhoodSearch; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Scientific references for Large Neighborhood Search.</summary>
public static class LargeNeighborhoodSearchReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Using Constraint Programming and Local Search Methods to Solve Vehicle Routing Problems</i> (1998).</summary>
    public static ScientificReference Shaw1998 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Shaw", // Preserve the author attribution and order used by this catalog record.
            1998, // Store the year as a bibliographic field independently of the title.
            "Using Constraint Programming and Local Search Methods to Solve Vehicle Routing Problems", // Use the publication title for human-readable provenance.
            "Principles and Practice of Constraint Programming - CP98, LNCS 1520, 417-431", // Carry the recorded venue or edition details for citation rendering.
            "10.1007/3-540-49481-2_30"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Large Neighborhood Search</i> (2010).</summary>
    public static ScientificReference PisingerRopke2010 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Pisinger & Ropke", // Preserve the author attribution and order used by this catalog record.
            2010, // Store the year as a bibliographic field independently of the title.
            "Large Neighborhood Search", // Use the publication title for human-readable provenance.
            "Handbook of Metaheuristics, 2nd ed., 399-419", // Carry the recorded venue or edition details for citation rendering.
            "10.1007/978-1-4419-1665-5_13"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
