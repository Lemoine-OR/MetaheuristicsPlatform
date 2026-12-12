using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.PSO.Social; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Canonical scientific references for PSO influence models.</summary>
public static class PsoSocialReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Particle Swarm Optimization</i> (1995).</summary>
    public static ScientificReference KennedyEberhart1995 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "James Kennedy; Russell Eberhart", // Preserve the author attribution and order used by this catalog record.
        1995, // Store the year as a bibliographic field independently of the title.
        "Particle Swarm Optimization", // Use the publication title for human-readable provenance.
        "Proceedings of ICNN'95 - International Conference on Neural Networks", // Carry the recorded venue or edition details for citation rendering.
        "10.1109/ICNN.1995.488968"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>The particle swarm - explosion, stability, and convergence in a multidimensional complex space</i> (2002).</summary>
    public static ScientificReference ClercKennedy2002 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Maurice Clerc; James Kennedy", // Preserve the author attribution and order used by this catalog record.
        2002, // Store the year as a bibliographic field independently of the title.
        "The particle swarm - explosion, stability, and convergence in a multidimensional complex space", // Use the publication title for human-readable provenance.
        "IEEE Transactions on Evolutionary Computation 6(1), 58-73", // Carry the recorded venue or edition details for citation rendering.
        "10.1109/4235.985692"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>The Fully Informed Particle Swarm: Simpler, Maybe Better</i> (2004).</summary>
    public static ScientificReference MendesKennedyNeves2004 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Rui Mendes; James Kennedy; José Neves", // Preserve the author attribution and order used by this catalog record.
        2004, // Store the year as a bibliographic field independently of the title.
        "The Fully Informed Particle Swarm: Simpler, Maybe Better", // Use the publication title for human-readable provenance.
        "IEEE Transactions on Evolutionary Computation 8(3), 204-210", // Carry the recorded venue or edition details for citation rendering.
        "10.1109/TEVC.2004.826074"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Scale-free fully informed particle swarm optimization algorithm</i> (2011).</summary>
    public static ScientificReference ZhangYi2011 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Chenggong Zhang; Zhang Yi", // Preserve the author attribution and order used by this catalog record.
        2011, // Store the year as a bibliographic field independently of the title.
        "Scale-free fully informed particle swarm optimization algorithm", // Use the publication title for human-readable provenance.
        "Information Sciences 181(20), 4550-4568", // Carry the recorded venue or edition details for citation rendering.
        "10.1016/j.ins.2011.02.026"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
