namespace MetaheuristicsPlatform.Classification; // Keep the following types in the MetaheuristicsPlatform.Classification namespace.

/// <summary>
/// Bibliographic reference attached to an algorithm implementation or variant.
/// </summary>
public sealed record ScientificReference( // Keep the supplied values together in the ScientificReference record.
    string Authors, // Receive the authors through the string contract.
    int Year, // Receive the year through the int contract.
    string Title, // Receive the title through the string contract.
    string? Venue = null, // Receive the venue through the string? contract.
    string? Doi = null); // Receive the doi through the string? contract.