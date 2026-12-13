using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Constructive; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Canonical scientific references for GRASP.</summary>
public static class GraspReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>A probabilistic heuristic for a computationally difficult set covering problem</i> (1989).</summary>
    public static ScientificReference FeoResende1989 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Thomas A. Feo; Mauricio G. C. Resende", // Preserve the author attribution and order used by this catalog record.
        1989, // Store the year as a bibliographic field independently of the title.
        "A probabilistic heuristic for a computationally difficult set covering problem", // Use the publication title for human-readable provenance.
        "Operations Research Letters 8(2), 67-71", // Carry the recorded venue or edition details for citation rendering.
        "10.1016/0167-6377(89)90002-3"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Greedy Randomized Adaptive Search Procedures</i> (1995).</summary>
    public static ScientificReference FeoResende1995 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Thomas A. Feo; Mauricio G. C. Resende", // Preserve the author attribution and order used by this catalog record.
        1995, // Store the year as a bibliographic field independently of the title.
        "Greedy Randomized Adaptive Search Procedures", // Use the publication title for human-readable provenance.
        "Journal of Global Optimization 6(2), 109-133", // Carry the recorded venue or edition details for citation rendering.
        "10.1007/BF01096763"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Reactive GRASP: An Application to a Matrix Decomposition Problem in TDMA Traffic Assignment</i> (2000).</summary>
    public static ScientificReference PraisRibeiro2000 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Marcelo Prais; Celso C. Ribeiro", // Preserve the author attribution and order used by this catalog record.
        2000, // Store the year as a bibliographic field independently of the title.
        "Reactive GRASP: An Application to a Matrix Decomposition Problem in TDMA Traffic Assignment", // Use the publication title for human-readable provenance.
        "INFORMS Journal on Computing 12(3), 164-176", // Carry the recorded venue or edition details for citation rendering.
        "10.1287/ijoc.12.3.164.12639"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>GRASP and path-relinking: Recent advances and applications</i> (2003).</summary>
    public static ScientificReference ResendeRibeiro2003 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Mauricio G. C. Resende; Celso C. Ribeiro", // Preserve the author attribution and order used by this catalog record.
        2003, // Store the year as a bibliographic field independently of the title.
        "GRASP and path-relinking: Recent advances and applications", // Use the publication title for human-readable provenance.
        "AT&T Labs Research Technical Report / MIC 2003 tutorial"); // Carry the recorded venue or edition details for citation rendering.

    /// <summary>Original peer-reviewed generational evolutionary path-relinking scheme.</summary>
    public static ScientificReference ResendeWerneck2004 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Mauricio G. C. Resende; Renato F. Werneck", // Preserve the author attribution and order used by this catalog record.
        2004, // Store the year as a bibliographic field independently of the title.
        "A Hybrid Heuristic for the p-Median Problem", // Use the publication title for human-readable provenance.
        "Journal of Heuristics 10(1), 59-88", // Carry the recorded venue or edition details for citation rendering.
        "10.1023/B:HEUR.0000019986.96257.50"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>GRASP with Path Relinking for Three-Index Assignment</i> (2005).</summary>
    public static ScientificReference AiexResendePardalosToraldo2005 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Renata M. Aiex; Mauricio G. C. Resende; Panos M. Pardalos; Gerardo Toraldo", // Preserve the author attribution and order used by this catalog record.
        2005, // Store the year as a bibliographic field independently of the title.
        "GRASP with Path Relinking for Three-Index Assignment", // Use the publication title for human-readable provenance.
        "INFORMS Journal on Computing 17(2), 224-247", // Carry the recorded venue or edition details for citation rendering.
        "10.1287/ijoc.1030.0059"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Evolutionary GRASP/path-relinking implementation and comparative study.</summary>
    public static ScientificReference ResendeMartiGallegoDuarte2010 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Mauricio G. C. Resende; Rafael Marti; Micael Gallego; Abraham Duarte", // Preserve the author attribution and order used by this catalog record.
        2010, // Store the year as a bibliographic field independently of the title.
        "GRASP and path relinking for the max-min diversity problem", // Use the publication title for human-readable provenance.
        "Computers & Operations Research 37(3), 498-508", // Carry the recorded venue or edition details for citation rendering.
        "10.1016/j.cor.2008.05.011"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Path-relinking intensification methods for stochastic local search algorithms</i> (2012).</summary>
    public static ScientificReference RibeiroResende2012 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Celso C. Ribeiro; Mauricio G. C. Resende", // Preserve the author attribution and order used by this catalog record.
        2012, // Store the year as a bibliographic field independently of the title.
        "Path-relinking intensification methods for stochastic local search algorithms", // Use the publication title for human-readable provenance.
        "Journal of Heuristics 18(2), 193-214", // Carry the recorded venue or edition details for citation rendering.
        "10.1007/s10732-011-9167-1"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
