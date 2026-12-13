using System.Security.Cryptography; // Bring the System.Security.Cryptography contracts into scope for this file.
using System.Text; // Bring the System.Text contracts into scope for this file.

namespace MetaheuristicsPlatform.ReferenceGrade; // Keep the following types in the MetaheuristicsPlatform.ReferenceGrade namespace.

/// <summary>Describes the scientific source and adaptation boundary of an algorithm.</summary>
/// <param name="StableId">Stable catalog identifier associated with the entry.</param>
/// <param name="LibraryVersion">Library version associated with the record.</param>
/// <param name="PrimaryIdentifier">Primary scientific identifier recorded for the entry.</param>
/// <param name="ReproductionMode">Mode declared for reproducing the scientific method.</param>
/// <param name="AdaptationBoundary">Description of the boundaries of the implementation&apos;s adaptation.</param>
public sealed record ScientificProvenanceRecord( // Keep the supplied values together in the ScientificProvenanceRecord record.
    string StableId, // Stable catalog identifier associated with the entry.
    string LibraryVersion, // Library version associated with the record.
    string PrimaryIdentifier, // Primary scientific identifier recorded for the entry.
    string ReproductionMode, // Mode declared for reproducing the scientific method.
    string AdaptationBoundary) // Description of the boundaries of the implementation's adaptation.
{ // Keep the implementation and owned state for ScientificProvenanceRecord within this type.
    /// <summary>Checks the scientific provenance record for consistency.</summary>
    public void Validate() // Checks the scientific provenance record for consistency.
    { // Check the preconditions handled by Validate.
        Require(StableId, nameof(StableId)); // Enforce the constraint checked by Require before using the value below.
        Require(LibraryVersion, nameof(LibraryVersion)); // Enforce the constraint checked by Require before using the value below.
        Require(PrimaryIdentifier, nameof(PrimaryIdentifier)); // Enforce the constraint checked by Require before using the value below.
        Require(ReproductionMode, nameof(ReproductionMode)); // Enforce the constraint checked by Require before using the value below.
        Require(AdaptationBoundary, nameof(AdaptationBoundary)); // Enforce the constraint checked by Require before using the value below.

        if (AdaptationBoundary.Trim().Length < 20) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Adaptation boundary is underspecified.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(AdaptationBoundary)); // Use the value computed by nameof as an input to ArgumentException.
    } // Return normally once the applicable validation checks have passed.

    /// <summary>Derives a fingerprint from the scientific provenance fields.</summary>
    /// <returns>The fingerprint of the provenance record.</returns>
    public string ComputeFingerprint() // Derives a fingerprint from the scientific provenance fields.
    { // Perform this calculation using local intermediate values.
        Validate(); // Check the preconditions enforced by Validate before continuing.

        string canonical = // Keep the canonical local to the operation that uses it below.
            string.Join( // Compute canonical from the inputs supplied in the following call.
                "\n", // Supply the literal text used by Join on this path.
                StableId.Trim(), // Use the value computed by Trim as an input to Join.
                LibraryVersion.Trim(), // Use the value computed by Trim as an input to Join.
                PrimaryIdentifier.Trim(), // Use the value computed by Trim as an input to Join.
                ReproductionMode.Trim(), // Use the value computed by Trim as an input to Join.
                AdaptationBoundary.Trim()); // Use the value computed by Trim as an input to Join.

        return Convert.ToHexString( // Return the result of the operation configured by the following arguments.
                SHA256.HashData( // Use the value computed by HashData as an input to ToHexString.
                    Encoding.UTF8.GetBytes(canonical))) // Use the value computed by GetBytes as an input to HashData.
            .ToLowerInvariant(); // Read or invoke the to lower invariant member on the value produced above.
    } // Complete the calculation before returning to the surrounding algorithm.

    private static void Require( // Perform require using the supplied inputs.
        string value, // Receive the value through the string contract.
        string parameterName) // Receive the parameter name through the string contract.
    { // Limit intermediate state for Require to the current operation.
        if (string.IsNullOrWhiteSpace(value)) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Reference-grade provenance fields must not be empty.", // Supply this fixed value at argument 1 of ArgumentException.
                parameterName); // Supply parameterName as input 2 to ArgumentException.
    } // Return control to the caller after Require completes.
} // End the scope of the members that make up ScientificProvenanceRecord.
