using System.Security.Cryptography; // Bring the System.Security.Cryptography contracts into scope for this file.
using System.Text; // Bring the System.Text contracts into scope for this file.
using System.Text.RegularExpressions; // Bring the System.Text.RegularExpressions contracts into scope for this file.

namespace MetaheuristicsPlatform.ReferenceGrade; // Keep the following types in the MetaheuristicsPlatform.ReferenceGrade namespace.

/// <summary>Stores the citation and scientific identifier locked for an algorithm.</summary>
/// <param name="StableId">Stable catalog identifier associated with the entry.</param>
/// <param name="PrimaryIdentifier">Primary scientific identifier recorded for the entry.</param>
/// <param name="Citation">Bibliographic citation stored in the locked entry.</param>
public sealed record LockedScientificReference( // Keep the supplied values together in the LockedScientificReference record.
    string StableId, // Stable catalog identifier associated with the entry.
    string PrimaryIdentifier, // Primary scientific identifier recorded for the entry.
    string Citation); // Bibliographic citation stored in the locked entry.

/// <summary>Normalizes and checks the identifiers used by locked scientific references.</summary>
public static class ScientificReferenceIntegrity // Normalizes and checks the identifiers used by locked scientific references.
{ // Keep the implementation and owned state for ScientificReferenceIntegrity within this type.
    private static readonly Regex DoiPattern = // Keep the doi pattern as state owned by this type.
        new( // Construct the value used for doi pattern before invoking its consumers.
            @"^10\.\d{4,9}/\S+$", // Use this fixed value in constructor argument 1.
            RegexOptions.CultureInvariant | RegexOptions.Compiled); // Retain the doi pattern within the owning type.

    /// <summary>Normalizes a DOI for comparison and reference validation.</summary>
    /// <param name="value">Value supplied to the operation.</param>
    /// <returns>The normalized DOI.</returns>
    public static string NormalizeDoi(string value) // Normalizes a DOI for comparison and reference validation.
    { // Prepare the local state needed to produce the result of NormalizeDoi.
        if (string.IsNullOrWhiteSpace(value)) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "DOI must not be empty.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(value)); // Use the value computed by nameof as an input to ArgumentException.

        string normalized = value.Trim(); // Keep the normalized local to the operation that uses it below.
        normalized = Regex.Replace( // Replace the normalized with the value returned by Replace.
            normalized, // Supply normalized as input 1 to Replace.
            @"^(https?://(dx\.)?doi\.org/|doi:\s*)", // Supply the literal text used by Replace on this path.
            string.Empty, // Read the empty value for Replace.
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant); // Store the updated value for later work in this operation.

        normalized = normalized.ToLowerInvariant(); // Replace the normalized with the value returned by ToLowerInvariant.
        if (!DoiPattern.IsMatch(normalized)) // Reject the invalid input or state before the remaining operation can use it.
            throw new FormatException( // Stop this path and report the exception instead of returning a partial result.
                "Primary identifier is not a valid DOI."); // Supply this fixed value at argument 1 of FormatException.

        return normalized; // Pass the resulting normalized back to the caller.
    } // End NormalizeDoi after resolving its result or failure path.

    /// <summary>Derives a fingerprint from the scientific reference set.</summary>
    /// <param name="references">The scientific references included in the fingerprint.</param>
    /// <returns>The fingerprint of the reference set.</returns>
    public static string ComputeReferenceSetFingerprint( // Derives a fingerprint from the scientific reference set.
        IEnumerable<LockedScientificReference> references) // The scientific references included in the fingerprint.
    { // Perform this calculation using local intermediate values.
        ArgumentNullException.ThrowIfNull(references); // Apply the ThrowIfNull guard before using the current inputs.
        LockedScientificReference[] items = references.ToArray(); // Keep the items local to the operation that uses it below.
        if (items.Length == 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Reference set must not be empty.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(references)); // Use the value computed by nameof as an input to ArgumentException.

        if (items.Any(x => // Reject the invalid input or state before the remaining operation can use it.
                string.IsNullOrWhiteSpace(x.StableId) || // Allow this condition as an alternative to the preceding predicate.
                string.IsNullOrWhiteSpace(x.Citation))) // Allow this alternative condition to satisfy the check.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Scientific reference identity fields must not be empty."); // Supply this fixed value at argument 1 of ArgumentException.

        string[] canonical = items // Keep the canonical local to the operation that uses it below.
            .Select(x => new // Project each input entry to the form consumed by the next stage.
            { // Collect the related values in one object for the operation that consumes them.
                x.StableId, // Collect the related values in one object for the operation that consumes them.
                Doi = NormalizeDoi(x.PrimaryIdentifier), // Collect the related values in one object for the operation that consumes them.
                x.Citation // Include the recorded citation in the scientific reference data being compared.
            }) // Finish supplying this expression's values before proceeding to its consumer.
            .OrderBy(x => x.StableId, StringComparer.Ordinal) // Apply the stated ordering key to the sequence.
            .Select(x => $"{x.StableId}|{x.Doi}|{x.Citation.Trim()}") // Project each input entry to the form consumed by the next stage.
            .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        if (canonical.Select(x => x.Split('|')[0]).Distinct(StringComparer.Ordinal).Count() != canonical.Length) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Stable IDs must be unique in a scientific reference set."); // Supply this fixed value at argument 1 of ArgumentException.
        if (items.Select(x => NormalizeDoi(x.PrimaryIdentifier)).Distinct(StringComparer.Ordinal).Count() != items.Length) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Primary identifiers must be unique in a scientific reference set."); // Supply this fixed value at argument 1 of ArgumentException.

        return Convert.ToHexString( // Return the result of the operation configured by the following arguments.
                SHA256.HashData( // Use the value computed by HashData as an input to ToHexString.
                    Encoding.UTF8.GetBytes( // Use the value computed by GetBytes as an input to HashData.
                        string.Join("\n", canonical)))) // Use the value computed by Join as an input to GetBytes.
            .ToLowerInvariant(); // Read or invoke the to lower invariant member on the value produced above.
    } // Complete the calculation before returning to the surrounding algorithm.
} // End the scope of the members that make up ScientificReferenceIntegrity.
