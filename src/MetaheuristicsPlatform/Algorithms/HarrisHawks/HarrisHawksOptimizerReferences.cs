using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.
namespace MetaheuristicsPlatform.Algorithms.HarrisHawks; // Keep the citations next to the algorithm or component that uses them.
/// <summary>Provides the bibliographic records associated with Harris Hawks.</summary>
public static class HarrisHawksOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Harris hawks optimization: Algorithm and applications</i> (2019).</summary>
    public static ScientificReference HeidariMirjaliliFarisAljarahMafarjaChen2019 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Heidari, Mirjalili, Faris, Aljarah, Mafarja & Chen", // Preserve the author attribution and order used by this catalog record.
            2019, // Store the year as a bibliographic field independently of the title.
            "Harris hawks optimization: Algorithm and applications", // Use the publication title for human-readable provenance.
            "Future Generation Computer Systems 97, 849-872", // Carry the recorded venue or edition details for citation rendering.
            "10.1016/j.future.2019.02.028"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
