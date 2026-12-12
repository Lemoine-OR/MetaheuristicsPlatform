using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.
namespace MetaheuristicsPlatform.Algorithms.BlackHole; // Keep the citations next to the algorithm or component that uses them.
/// <summary>Provides the bibliographic records associated with Black Hole.</summary>
public static class BlackHoleReferences // Expose the citation used by the algorithm descriptor.
{ // Retain citation metadata independently of optimizer state.
    /// <summary>Gets the catalog reference for <i>Black hole: A new heuristic optimization approach for data clustering</i> (2013).</summary>
    public static ScientificReference Hatamlou2013 { get; } = new("Hatamlou",2013,"Black hole: A new heuristic optimization approach for data clustering","Information Sciences 222, 175-184","10.1016/j.ins.2012.08.023"); // Keep the publication record available for catalog and result metadata.
} // The same reference can be reused across runs.
