using System.Security.Cryptography; // Bring the System.Security.Cryptography contracts into scope for this file.
using System.Text; // Bring the System.Text contracts into scope for this file.
using System.Text.Json; // Bring the System.Text.Json contracts into scope for this file.

namespace MetaheuristicsPlatform.ReferenceGrade; // Keep the following types in the MetaheuristicsPlatform.ReferenceGrade namespace.

/// <summary>Records the settings and fingerprints needed to identify an optimization run.</summary>
/// <param name="AlgorithmId">Stable identifier of the algorithm associated with the record.</param>
/// <param name="LibraryVersion">Library version associated with the record.</param>
/// <param name="Seed">Seed recorded for the optimization run.</param>
/// <param name="ParameterFingerprint">Fingerprint of the recorded parameter configuration.</param>
/// <param name="DatasetFingerprint">Fingerprint of the recorded dataset.</param>
/// <param name="ProvenanceFingerprint">Canonical fingerprint of the scientific provenance record.</param>
/// <param name="RuntimeId">Identifier of the runtime associated with the run.</param>
public sealed record ReproducibilityManifest( // Keep the supplied values together in the ReproducibilityManifest record.
    string AlgorithmId, // Stable identifier of the algorithm associated with the record.
    string LibraryVersion, // Library version associated with the record.
    ulong Seed, // Seed recorded for the optimization run.
    string ParameterFingerprint, // Fingerprint of the recorded parameter configuration.
    string DatasetFingerprint, // Fingerprint of the recorded dataset.
    string ProvenanceFingerprint, // Canonical fingerprint of the scientific provenance record.
    string RuntimeId) // Identifier of the runtime associated with the run.
{ // Keep the implementation and owned state for ReproducibilityManifest within this type.
    /// <summary>Checks that the reproducibility manifest contains consistent run metadata.</summary>
    public void Validate() // Checks that the reproducibility manifest contains consistent run metadata.
    { // Check the preconditions handled by Validate.
        Require(AlgorithmId, nameof(AlgorithmId)); // Enforce the constraint checked by Require before using the value below.
        Require(LibraryVersion, nameof(LibraryVersion)); // Enforce the constraint checked by Require before using the value below.
        Require(ParameterFingerprint, nameof(ParameterFingerprint)); // Enforce the constraint checked by Require before using the value below.
        Require(DatasetFingerprint, nameof(DatasetFingerprint)); // Enforce the constraint checked by Require before using the value below.
        Require(ProvenanceFingerprint, nameof(ProvenanceFingerprint)); // Enforce the constraint checked by Require before using the value below.
        Require(RuntimeId, nameof(RuntimeId)); // Enforce the constraint checked by Require before using the value below.
    } // Return normally once the applicable validation checks have passed.

    /// <summary>Derives a fingerprint from the manifest&apos;s canonical representation.</summary>
    /// <returns>The fingerprint of the reproducibility manifest.</returns>
    public string CanonicalFingerprint() // Derives a fingerprint from the manifest's canonical representation.
    { // Prepare the local state needed to produce the result of CanonicalFingerprint.
        Validate(); // Check the preconditions enforced by Validate before continuing.

        var canonical = new SortedDictionary<string, string>(StringComparer.Ordinal) // Keep the canonical local to the operation that uses it below.
        { // Supply the configuration values before the constructed object is used.
            ["algorithmId"] = AlgorithmId.Trim(), // Set this named entry before the object is used by subsequent operations.
            ["datasetFingerprint"] = DatasetFingerprint.Trim(), // Set this named entry before the object is used by subsequent operations.
            ["libraryVersion"] = LibraryVersion.Trim(), // Set this named entry before the object is used by subsequent operations.
            ["parameterFingerprint"] = ParameterFingerprint.Trim(), // Set this named entry before the object is used by subsequent operations.
            ["provenanceFingerprint"] = ProvenanceFingerprint.Trim(), // Set this named entry before the object is used by subsequent operations.
            ["runtimeId"] = RuntimeId.Trim(), // Set this named entry before the object is used by subsequent operations.
            ["seed"] = Seed.ToString(System.Globalization.CultureInfo.InvariantCulture) // Supply the final input to ToString before using its outcome.
        }; // Complete the initialized value before exposing it to subsequent work.

        byte[] payload = // Keep the payload local to the operation that uses it below.
            JsonSerializer.SerializeToUtf8Bytes(canonical); // Use the result of SerializeToUtf8Bytes as the payload for subsequent work.

        return Convert.ToHexString( // Return the result of the operation configured by the following arguments.
                SHA256.HashData(payload)) // Use the value computed by HashData as an input to ToHexString.
            .ToLowerInvariant(); // Read or invoke the to lower invariant member on the value produced above.
    } // End CanonicalFingerprint after resolving its result or failure path.

    private static void Require(string value, string name) // Perform require using the supplied inputs.
    { // Limit intermediate state for Require to the current operation.
        if (string.IsNullOrWhiteSpace(value)) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Reproducibility manifest fields must not be empty.", // Supply this fixed value at argument 1 of ArgumentException.
                name); // Supply name as input 2 to ArgumentException.
    } // Return control to the caller after Require completes.
} // End the scope of the members that make up ReproducibilityManifest.
