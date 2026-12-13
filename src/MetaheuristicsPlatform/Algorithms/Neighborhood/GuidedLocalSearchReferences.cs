using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Neighborhood; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Canonical scientific references for Guided Local Search.</summary>
public static class GuidedLocalSearchReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Early peer-reviewed GLS/FLS paper on workforce scheduling.</summary>
    public static ScientificReference TsangVoudouris1997 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Edward Tsang; Chris Voudouris", // Preserve the author attribution and order used by this catalog record.
        1997, // Store the year as a bibliographic field independently of the title.
        "Fast local search and guided local search and their application to British Telecom's workforce scheduling problem", // Use the publication title for human-readable provenance.
        "Operations Research Letters 20(3), 119-127", // Carry the recorded venue or edition details for citation rendering.
        "10.1016/S0167-6377(96)00042-9"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Canonical detailed GLS paper and TSP study.</summary>
    public static ScientificReference VoudourisTsang1999 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Christos Voudouris; Edward Tsang", // Preserve the author attribution and order used by this catalog record.
        1999, // Store the year as a bibliographic field independently of the title.
        "Guided local search and its application to the traveling salesman problem", // Use the publication title for human-readable provenance.
        "European Journal of Operational Research 113(2), 469-499", // Carry the recorded venue or edition details for citation rendering.
        "10.1016/S0377-2217(98)00099-X"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
