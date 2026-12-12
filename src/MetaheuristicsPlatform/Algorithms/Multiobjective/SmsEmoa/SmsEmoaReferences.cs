using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.SmsEmoa; // Keep the citations next to the algorithm or component that uses them.
/// <summary>Provides the bibliographic records associated with Sms Emoa.</summary>
public static class SmsEmoaReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>SMS-EMOA: Multiobjective Selection Based on Dominated Hypervolume</i> (2007).</summary>
    public static ScientificReference BeumeNaujoksEmmerich2007 { get; } = // Expose the shared bibliographic record under a stable member name.
        new("Beume, Naujoks & Emmerich", 2007, // Construct a complete citation once for reuse by descriptors.
            "SMS-EMOA: Multiobjective Selection Based on Dominated Hypervolume", // Use the publication title for human-readable provenance.
            "European Journal of Operational Research 181(3), 1653-1669", // Carry the recorded venue or edition details for citation rendering.
            "10.1016/j.ejor.2006.08.008"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
