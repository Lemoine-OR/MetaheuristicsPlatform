using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.GravitationalSearch; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Gravitational Search.</summary>
public static class GravitationalSearchReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>GSA: A Gravitational Search Algorithm</i> (2009).</summary>
    public static ScientificReference RashediNezamabadiPourSaryazdi2009 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Rashedi, Nezamabadi-pour & Saryazdi", // Preserve the author attribution and order used by this catalog record.
            2009, // Store the year as a bibliographic field independently of the title.
            "GSA: A Gravitational Search Algorithm", // Use the publication title for human-readable provenance.
            "Information Sciences 179(13), 2232-2248", // Carry the recorded venue or edition details for citation rendering.
            "10.1016/j.ins.2009.03.004"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
