using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.
namespace MetaheuristicsPlatform.Algorithms.SymbioticOrganismsSearch; // Keep the citations next to the algorithm or component that uses them.
/// <summary>Provides the bibliographic records associated with Symbiotic Organisms Search.</summary>
public static class SymbioticOrganismsSearchReferences // Expose the citation used by the algorithm descriptor.
{ // Retain citation metadata independently of optimizer state.
    /// <summary>Gets the catalog reference for <i>Symbiotic Organisms Search: A new metaheuristic optimization algorithm</i> (2014).</summary>
    public static ScientificReference ChengPrayogo2014 { get; } = new("Cheng and Prayogo",2014,"Symbiotic Organisms Search: A new metaheuristic optimization algorithm","Computers & Structures 139, 98-112","10.1016/j.compstruc.2014.03.007"); // Keep the publication record available for catalog and result metadata.
} // The same reference can be reused across runs.
