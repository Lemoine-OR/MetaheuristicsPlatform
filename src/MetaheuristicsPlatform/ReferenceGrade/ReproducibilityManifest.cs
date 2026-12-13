using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace MetaheuristicsPlatform.ReferenceGrade;

/// <summary>Records the settings and fingerprints needed to identify an optimization run.</summary>
/// <param name="AlgorithmId">Stable identifier of the algorithm associated with the record.</param>
/// <param name="LibraryVersion">Library version associated with the record.</param>
/// <param name="Seed">Seed recorded for the optimization run.</param>
/// <param name="ParameterFingerprint">Fingerprint of the recorded parameter configuration.</param>
/// <param name="DatasetFingerprint">Fingerprint of the recorded dataset.</param>
/// <param name="ProvenanceFingerprint">Canonical fingerprint of the scientific provenance record.</param>
/// <param name="RuntimeId">Identifier of the runtime associated with the run.</param>
public sealed record ReproducibilityManifest(
    string AlgorithmId,
    string LibraryVersion,
    ulong Seed,
    string ParameterFingerprint,
    string DatasetFingerprint,
    string ProvenanceFingerprint,
    string RuntimeId)
{
    /// <summary>Checks that the reproducibility manifest contains consistent run metadata.</summary>
    public void Validate()
    { // Check the preconditions handled by Validate.
        Require(AlgorithmId, nameof(AlgorithmId));
        Require(LibraryVersion, nameof(LibraryVersion));
        Require(ParameterFingerprint, nameof(ParameterFingerprint));
        Require(DatasetFingerprint, nameof(DatasetFingerprint));
        Require(ProvenanceFingerprint, nameof(ProvenanceFingerprint));
        Require(RuntimeId, nameof(RuntimeId));
    } // Return normally once the applicable validation checks have passed.

    /// <summary>Derives a fingerprint from the manifest&apos;s canonical representation.</summary>
    /// <returns>The fingerprint of the reproducibility manifest.</returns>
    public string CanonicalFingerprint()
    {
        Validate();

        var canonical = new SortedDictionary<string, string>(StringComparer.Ordinal)
        {
            ["algorithmId"] = AlgorithmId.Trim(),
            ["datasetFingerprint"] = DatasetFingerprint.Trim(),
            ["libraryVersion"] = LibraryVersion.Trim(),
            ["parameterFingerprint"] = ParameterFingerprint.Trim(),
            ["provenanceFingerprint"] = ProvenanceFingerprint.Trim(),
            ["runtimeId"] = RuntimeId.Trim(),
            ["seed"] = Seed.ToString(System.Globalization.CultureInfo.InvariantCulture)
        };

        byte[] payload =
            JsonSerializer.SerializeToUtf8Bytes(canonical);

        return Convert.ToHexString(
                SHA256.HashData(payload))
            .ToLowerInvariant();
    }

    private static void Require(string value, string name)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException(
                "Reproducibility manifest fields must not be empty.",
                name);
    }
}
