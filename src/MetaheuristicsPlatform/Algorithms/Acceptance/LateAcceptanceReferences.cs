using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Acceptance; // Keep the citations next to the algorithm or component that uses them.

/// <summary>
/// Scientific references for Late Acceptance Hill Climbing and reviewed Demon methods.
/// </summary>
public static class LateAcceptanceReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>The late acceptance Hill-Climbing heuristic</i> (2017).</summary>
    public static ScientificReference BurkeBykov2017 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Edmund K. Burke; Yuri Bykov", // Preserve the author attribution and order used by this catalog record.
        2017, // Store the year as a bibliographic field independently of the title.
        "The late acceptance Hill-Climbing heuristic", // Use the publication title for human-readable provenance.
        "European Journal of Operational Research 258(1), 70-78", // Carry the recorded venue or edition details for citation rendering.
        "10.1016/j.ejor.2016.07.012"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>The demon algorithm</i> (1992).</summary>
    public static ScientificReference ZimmermannSalamon1992 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Theo Zimmermann; Peter Salamon", // Preserve the author attribution and order used by this catalog record.
        1992, // Store the year as a bibliographic field independently of the title.
        "The demon algorithm", // Use the publication title for human-readable provenance.
        "International Journal of Computer Mathematics 42(1-2), 21-31", // Carry the recorded venue or edition details for citation rendering.
        "10.1080/00207169208804047"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
