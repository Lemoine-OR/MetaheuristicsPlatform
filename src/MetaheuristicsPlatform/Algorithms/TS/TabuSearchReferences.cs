using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.TS; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Primary scientific references for Tabu Search.</summary>
public static class TabuSearchReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Future paths for integer programming and links to artificial intelligence</i> (1986).</summary>
    public static ScientificReference Glover1986 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Fred Glover", // Preserve the author attribution and order used by this catalog record.
            1986, // Store the year as a bibliographic field independently of the title.
            "Future paths for integer programming and links to artificial intelligence", // Use the publication title for human-readable provenance.
            "Computers & Operations Research 13(5), 533-549", // Carry the recorded venue or edition details for citation rendering.
            "10.1016/0305-0548(86)90048-1"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Tabu Search-Part I</i> (1989).</summary>
    public static ScientificReference Glover1989 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Fred Glover", // Preserve the author attribution and order used by this catalog record.
            1989, // Store the year as a bibliographic field independently of the title.
            "Tabu Search-Part I", // Use the publication title for human-readable provenance.
            "ORSA Journal on Computing 1(3), 190-206", // Carry the recorded venue or edition details for citation rendering.
            "10.1287/ijoc.1.3.190"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Tabu Search-Part II</i> (1990).</summary>
    public static ScientificReference Glover1990 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Fred Glover", // Preserve the author attribution and order used by this catalog record.
            1990, // Store the year as a bibliographic field independently of the title.
            "Tabu Search-Part II", // Use the publication title for human-readable provenance.
            "ORSA Journal on Computing 2(1), 4-32", // Carry the recorded venue or edition details for citation rendering.
            "10.1287/ijoc.2.1.4"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Tabu Search</i> (1997).</summary>
    public static ScientificReference GloverLaguna1997 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Fred Glover and Manuel Laguna", // Preserve the author attribution and order used by this catalog record.
            1997, // Store the year as a bibliographic field independently of the title.
            "Tabu Search", // Use the publication title for human-readable provenance.
            "Kluwer/Springer", // Carry the recorded venue or edition details for citation rendering.
            "10.1007/978-1-4615-6089-0"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>The Reactive Tabu Search</i> (1994).</summary>
    public static ScientificReference BattitiTecchiolli1994 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Roberto Battiti and Giampietro Tecchiolli", // Preserve the author attribution and order used by this catalog record.
            1994, // Store the year as a bibliographic field independently of the title.
            "The Reactive Tabu Search", // Use the publication title for human-readable provenance.
            "ORSA Journal on Computing 6(2), 126-140", // Carry the recorded venue or edition details for citation rendering.
            "10.1287/ijoc.6.2.126"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
