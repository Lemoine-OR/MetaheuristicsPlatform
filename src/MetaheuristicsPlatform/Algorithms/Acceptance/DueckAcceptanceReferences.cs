using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Acceptance; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Dueck Acceptance.</summary>
public static class DueckAcceptanceReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>New Optimization Heuristics: The Great Deluge Algorithm and the Record-to-Record Travel</i> (1993).</summary>
    public static ScientificReference Dueck1993 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Gunter Dueck", // Preserve the author attribution and order used by this catalog record.
        1993, // Store the year as a bibliographic field independently of the title.
        "New Optimization Heuristics: The Great Deluge Algorithm and the Record-to-Record Travel", // Use the publication title for human-readable provenance.
        "Journal of Computational Physics 104(1), 86-92", // Carry the recorded venue or edition details for citation rendering.
        "10.1006/jcph.1993.1010"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>A Time-Predefined Approach to Course Timetabling</i> (2003).</summary>
    public static ScientificReference BurkeBykovNewallPetrovic2003 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Edmund Burke; Yuri Bykov; James Newall; Sanja Petrovic", // Preserve the author attribution and order used by this catalog record.
        2003, // Store the year as a bibliographic field independently of the title.
        "A Time-Predefined Approach to Course Timetabling", // Use the publication title for human-readable provenance.
        "Yugoslav Journal of Operations Research 13(2), 139-151", // Carry the recorded venue or edition details for citation rendering.
        "10.2298/YJOR0302139B"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>An Adaptive Flex-Deluge Approach to University Exam Timetabling</i> (2016).</summary>
    public static ScientificReference BurkeBykov2016 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Edmund K. Burke; Yuri Bykov", // Preserve the author attribution and order used by this catalog record.
        2016, // Store the year as a bibliographic field independently of the title.
        "An Adaptive Flex-Deluge Approach to University Exam Timetabling", // Use the publication title for human-readable provenance.
        "INFORMS Journal on Computing 28(4), 781-794", // Carry the recorded venue or edition details for citation rendering.
        "10.1287/ijoc.2015.0680"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
