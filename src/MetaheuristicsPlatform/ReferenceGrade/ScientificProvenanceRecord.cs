using System.Security.Cryptography;
using System.Text;

namespace MetaheuristicsPlatform.ReferenceGrade;

/// <summary>Describes the scientific source and adaptation boundary of an algorithm.</summary>
/// <param name="StableId">Stable catalog identifier associated with the entry.</param>
/// <param name="LibraryVersion">Library version associated with the record.</param>
/// <param name="PrimaryIdentifier">Primary scientific identifier recorded for the entry.</param>
/// <param name="ReproductionMode">Mode declared for reproducing the scientific method.</param>
/// <param name="AdaptationBoundary">Description of the boundaries of the implementation&apos;s adaptation.</param>
public sealed record ScientificProvenanceRecord(
    string StableId, // Stable catalog identifier associated with the entry.
    string LibraryVersion, // Library version associated with the record.
    string PrimaryIdentifier, // Primary scientific identifier recorded for the entry.
    string ReproductionMode, // Mode declared for reproducing the scientific method.
    string AdaptationBoundary) // Description of the boundaries of the implementation's adaptation.
{ // Keep the implementation and owned state for ScientificProvenanceRecord within this type.
    /// <summary>Checks the scientific provenance record for consistency.</summary>
    public void Validate() // Checks the scientific provenance record for consistency.
    { // Check the preconditions handled by Validate.
        Require(StableId, nameof(StableId));
        Require(LibraryVersion, nameof(LibraryVersion));
        Require(PrimaryIdentifier, nameof(PrimaryIdentifier));
        Require(ReproductionMode, nameof(ReproductionMode));
        Require(AdaptationBoundary, nameof(AdaptationBoundary));

        if (AdaptationBoundary.Trim().Length < 20)
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Adaptation boundary is underspecified.",
                nameof(AdaptationBoundary));
    } // Return normally once the applicable validation checks have passed.

    /// <summary>Derives a fingerprint from the scientific provenance fields.</summary>
    /// <returns>The fingerprint of the provenance record.</returns>
    public string ComputeFingerprint() // Derives a fingerprint from the scientific provenance fields.
    { // Perform this calculation using local intermediate values.
        Validate();

        string canonical =
            string.Join( // Compute canonical from the inputs supplied in the following call.
                "\n",
                StableId.Trim(),
                LibraryVersion.Trim(),
                PrimaryIdentifier.Trim(),
                ReproductionMode.Trim(),
                AdaptationBoundary.Trim());

        return Convert.ToHexString( // Return the result of the operation configured by the following arguments.
                SHA256.HashData(
                    Encoding.UTF8.GetBytes(canonical)))
            .ToLowerInvariant();
    } // Complete the calculation before returning to the surrounding algorithm.

    private static void Require(
        string value,
        string parameterName)
    { // Limit intermediate state for Require to the current operation.
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Reference-grade provenance fields must not be empty.",
                parameterName);
    } // Return control to the caller after Require completes.
} // End the scope of the members that make up ScientificProvenanceRecord.
