using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Keep the citations next to the algorithm or component that uses them.

/// <summary>
/// Canonical scientific references used by the PSO topology catalog.
/// </summary>
public static class PsoTopologyReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Particle Swarm Optimization</i> (1995).</summary>
    public static ScientificReference KennedyEberhart1995 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "James Kennedy; Russell Eberhart", // Preserve the author attribution and order used by this catalog record.
        1995, // Store the year as a bibliographic field independently of the title.
        "Particle Swarm Optimization", // Use the publication title for human-readable provenance.
        "Proceedings of ICNN'95 - International Conference on Neural Networks", // Carry the recorded venue or edition details for citation rendering.
        "10.1109/ICNN.1995.488968"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Particle swarm optimiser with neighbourhood operator</i> (1999).</summary>
    public static ScientificReference Suganthan1999 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "P. N. Suganthan", // Preserve the author attribution and order used by this catalog record.
        1999, // Store the year as a bibliographic field independently of the title.
        "Particle swarm optimiser with neighbourhood operator", // Use the publication title for human-readable provenance.
        "Congress on Evolutionary Computation (CEC 1999)", // Carry the recorded venue or edition details for citation rendering.
        "10.1109/CEC.1999.785514"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Population Structure and Particle Swarm Performance</i> (2002).</summary>
    public static ScientificReference KennedyMendes2002 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "James Kennedy; Rui Mendes", // Preserve the author attribution and order used by this catalog record.
        2002, // Store the year as a bibliographic field independently of the title.
        "Population Structure and Particle Swarm Performance", // Use the publication title for human-readable provenance.
        "Congress on Evolutionary Computation (CEC 2002)", // Carry the recorded venue or edition details for citation rendering.
        "10.1109/CEC.2002.1004493"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>A hierarchical particle swarm optimizer</i> (2003).</summary>
    public static ScientificReference JansonMiddendorf2003 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Stefan Janson; Martin Middendorf", // Preserve the author attribution and order used by this catalog record.
        2003, // Store the year as a bibliographic field independently of the title.
        "A hierarchical particle swarm optimizer", // Use the publication title for human-readable provenance.
        "Congress on Evolutionary Computation (CEC 2003)", // Carry the recorded venue or edition details for citation rendering.
        "10.1109/CEC.2003.1299745"); // Carry the DOI field used to identify the publication when supplied.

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

    /// <summary>Gets the catalog reference for <i>Small-world particle swarm optimization with topology adaptation</i> (2013).</summary>
    public static ScientificReference GongZhang2013 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Yue-Jiao Gong; Jun Zhang", // Preserve the author attribution and order used by this catalog record.
        2013, // Store the year as a bibliographic field independently of the title.
        "Small-world particle swarm optimization with topology adaptation", // Use the publication title for human-readable provenance.
        "Genetic and Evolutionary Computation Conference (GECCO 2013)", // Carry the recorded venue or edition details for citation rendering.
        "10.1145/2463372.2463381"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Dynamic cluster in particle swarm optimization algorithm</i> (2015).</summary>
    public static ScientificReference ElDorEtAl2015 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Abbas El Dor; David Lemoine; Maurice Clerc; Patrick Siarry; Laurent Deroussi; Michel Gourgand", // Preserve the author attribution and order used by this catalog record.
        2015, // Store the year as a bibliographic field independently of the title.
        "Dynamic cluster in particle swarm optimization algorithm", // Use the publication title for human-readable provenance.
        "Natural Computing 14(4), 655-672", // Carry the recorded venue or edition details for citation rendering.
        "10.1007/s11047-014-9465-2"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
