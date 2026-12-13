using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.AntColony; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Scientific references for the ACO foundation and reviewed descendants.</summary>
public static class AntSystemReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Ant System: Optimization by a Colony of Cooperating Agents</i> (1996).</summary>
    public static ScientificReference DorigoManiezzoColorni1996 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Dorigo, Maniezzo & Colorni", // Preserve the author attribution and order used by this catalog record.
            1996, // Store the year as a bibliographic field independently of the title.
            "Ant System: Optimization by a Colony of Cooperating Agents", // Use the publication title for human-readable provenance.
            "IEEE Transactions on Systems, Man, and Cybernetics, Part B 26(1), 29-41", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/3477.484436"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Ant Colony System: A Cooperative Learning Approach to the Traveling Salesman Problem</i> (1997).</summary>
    public static ScientificReference DorigoGambardella1997 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Dorigo & Gambardella", // Preserve the author attribution and order used by this catalog record.
            1997, // Store the year as a bibliographic field independently of the title.
            "Ant Colony System: A Cooperative Learning Approach to the Traveling Salesman Problem", // Use the publication title for human-readable provenance.
            "IEEE Transactions on Evolutionary Computation 1(1), 53-66", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/4235.585892"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>MAX-MIN Ant System</i> (2000).</summary>
    public static ScientificReference StutzleHoos2000 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Stutzle & Hoos", // Preserve the author attribution and order used by this catalog record.
            2000, // Store the year as a bibliographic field independently of the title.
            "MAX-MIN Ant System", // Use the publication title for human-readable provenance.
            "Future Generation Computer Systems 16(8), 889-914", // Carry the recorded venue or edition details for citation rendering.
            "10.1016/S0167-739X(00)00043-1"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
