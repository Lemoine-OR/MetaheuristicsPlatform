using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.ScatterSearch; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Scientific references for Scatter Search.</summary>
public static class ScatterSearchReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Principles of scatter search</i> (2006).</summary>
    public static ScientificReference MartiLagunaGlover2006 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Rafael Martí; Manuel Laguna; Fred Glover", // Preserve the author attribution and order used by this catalog record.
        2006, // Store the year as a bibliographic field independently of the title.
        "Principles of scatter search", // Use the publication title for human-readable provenance.
        "European Journal of Operational Research 169(2), 359-372", // Carry the recorded venue or edition details for citation rendering.
        "10.1016/j.ejor.2004.08.004"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Scatter Search: Methodology and Implementations in C</i> (2003).</summary>
    public static ScientificReference LagunaMarti2003 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Manuel Laguna; Rafael Martí", // Preserve the author attribution and order used by this catalog record.
        2003, // Store the year as a bibliographic field independently of the title.
        "Scatter Search: Methodology and Implementations in C", // Use the publication title for human-readable provenance.
        "Operations Research/Computer Science Interfaces Series 24, Springer", // Carry the recorded venue or edition details for citation rendering.
        "10.1007/978-1-4615-0337-8"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Scatter Search and Path Relinking: Foundations and Advanced Designs</i> (2004).</summary>
    public static ScientificReference GloverLagunaMarti2004 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Fred Glover; Manuel Laguna; Rafael Martí", // Preserve the author attribution and order used by this catalog record.
        2004, // Store the year as a bibliographic field independently of the title.
        "Scatter Search and Path Relinking: Foundations and Advanced Designs", // Use the publication title for human-readable provenance.
        "New Optimization Techniques in Engineering, 87-99", // Carry the recorded venue or edition details for citation rendering.
        "10.1007/978-3-540-39930-8_4"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
