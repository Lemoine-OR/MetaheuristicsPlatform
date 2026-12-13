using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.TA; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Scientific references for Threshold Accepting.</summary>
public static class ThresholdAcceptingReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Canonical Threshold Accepting paper.</summary>
    public static ScientificReference DueckScheuer1990 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Gunter Dueck; Tobias Scheuer", // Preserve the author attribution and order used by this catalog record.
        1990, // Store the year as a bibliographic field independently of the title.
        "Threshold accepting: A general purpose optimization algorithm appearing superior to simulated annealing", // Use the publication title for human-readable provenance.
        "Journal of Computational Physics 90(1), 161-175", // Carry the recorded venue or edition details for citation rendering.
        "10.1016/0021-9991(90)90201-B"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Peer-reviewed implementation study of Threshold Accepting.</summary>
    public static ScientificReference WinkerFang1997 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Peter Winker; Kai-Tai Fang", // Preserve the author attribution and order used by this catalog record.
        1997, // Store the year as a bibliographic field independently of the title.
        "Application of Threshold-Accepting to the Evaluation of the Discrepancy of a Set of Points", // Use the publication title for human-readable provenance.
        "SIAM Journal on Numerical Analysis 34(5), 2028-2042", // Carry the recorded venue or edition details for citation rendering.
        "10.1137/S0036142995286076"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Non-monotone self-tuning threshold acceptance reviewed for later work.</summary>
    public static ScientificReference HuKahngTsao1995 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "T. C. Hu; Andrew B. Kahng; Chung-Wen Albert Tsao", // Preserve the author attribution and order used by this catalog record.
        1995, // Store the year as a bibliographic field independently of the title.
        "Old Bachelor Acceptance: A New Class of Non-Monotone Threshold Accepting Methods", // Use the publication title for human-readable provenance.
        "ORSA Journal on Computing 7(4), 417-425", // Carry the recorded venue or edition details for citation rendering.
        "10.1287/ijoc.7.4.417"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
