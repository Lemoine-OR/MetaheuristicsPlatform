namespace MetaheuristicsPlatform.ReferenceGrade;

/// <summary>Groups the records required by the reference-grade stability gate.</summary>
/// <param name="Provenance">Scientific provenance supplied to the gate.</param>
/// <param name="Reproducibility">Reproducibility manifest supplied to the gate.</param>
/// <param name="ParameterSchemas">Parameter schemas supplied to the gate.</param>
/// <param name="BenchmarkProtocol">Benchmarking protocol supplied to the gate.</param>
/// <param name="Composition">Cross-family composition supplied to the gate.</param>
/// <param name="RandomTrace">Random-stream trace supplied to the gate.</param>
/// <param name="References">Locked scientific references supplied to the gate.</param>
public sealed record ReferenceGradeGateInput(
    ScientificProvenanceRecord Provenance, // Scientific provenance supplied to the gate.
    ReproducibilityManifest Reproducibility, // Reproducibility manifest supplied to the gate.
    ParameterSchemaRegistry ParameterSchemas, // Parameter schemas supplied to the gate.
    BenchmarkProtocol BenchmarkProtocol, // Benchmarking protocol supplied to the gate.
    CrossFamilyCompositionContract Composition, // Cross-family composition supplied to the gate.
    ReferenceRandomStreamTrace RandomTrace, // Random-stream trace supplied to the gate.
    IReadOnlyList<LockedScientificReference> References); // Locked scientific references supplied to the gate.

/// <summary>Records the outcome and fingerprints of the reference-grade checks.</summary>
/// <param name="IsGreen">Whether the reference-grade checks passed.</param>
/// <param name="Checks">Labels of the checks recorded by the gate.</param>
/// <param name="ProvenanceFingerprint">Canonical fingerprint of the scientific provenance record.</param>
/// <param name="ReproducibilityFingerprint">Canonical fingerprint of the reproducibility manifest.</param>
/// <param name="ReferenceFingerprint">Canonical fingerprint of the locked references.</param>
public sealed record ReferenceGradeGateReport(
    bool IsGreen, // Whether the reference-grade checks passed.
    IReadOnlyList<string> Checks, // Labels of the checks recorded by the gate.
    string ProvenanceFingerprint, // Canonical fingerprint of the scientific provenance record.
    string ReproducibilityFingerprint, // Canonical fingerprint of the reproducibility manifest.
    string ReferenceFingerprint); // Canonical fingerprint of the locked references.

/// <summary>Runs consistency checks over scientific provenance, reproducibility, and reference records.</summary>
public static class ReferenceGradeStabilityGate // Runs consistency checks over scientific provenance, reproducibility, and reference records.
{ // Keep the implementation and owned state for ReferenceGradeStabilityGate within this type.
    /// <summary>Checks the supplied evidence against the reference-grade stability rules.</summary>
    /// <param name="input">The evidence and criteria evaluated by the gate.</param>
    /// <returns>The gate report with the result of the checks.</returns>
    public static ReferenceGradeGateReport Evaluate( // Checks the supplied evidence against the reference-grade stability rules.
        ReferenceGradeGateInput input) // The evidence and criteria evaluated by the gate.
    { // Keep the evaluation state and temporary results scoped to this call.
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(input.Provenance);
        ArgumentNullException.ThrowIfNull(input.Reproducibility);
        ArgumentNullException.ThrowIfNull(input.ParameterSchemas);
        ArgumentNullException.ThrowIfNull(input.BenchmarkProtocol);
        ArgumentNullException.ThrowIfNull(input.Composition);
        ArgumentNullException.ThrowIfNull(input.RandomTrace);
        ArgumentNullException.ThrowIfNull(input.References);

        input.Provenance.Validate();
        input.Reproducibility.Validate();
        input.BenchmarkProtocol.Validate();
        input.Composition.ValidateAcyclic();

        if (input.ParameterSchemas.AlgorithmIds.Count == 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Reference-grade gate requires at least one parameter schema."); // Supply this fixed value at argument 1 of InvalidOperationException.
        if (input.RandomTrace.Entries.Count == 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Reference-grade gate requires at least one derived random stream."); // Supply this fixed value at argument 1 of InvalidOperationException.
        if (input.References.Count == 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Reference-grade gate requires at least one locked scientific reference."); // Supply this fixed value at argument 1 of InvalidOperationException.

        string provenance = input.Provenance.ComputeFingerprint();
        string reproducibility = input.Reproducibility.CanonicalFingerprint();
        string references = ScientificReferenceIntegrity.ComputeReferenceSetFingerprint(input.References);

        string[] checks =
        { // Initialize array storage in representation order.
            "scientific-provenance",
            "reproducibility-manifest",
            "parameter-schema-registry",
            "benchmark-protocol",
            "cross-family-composition",
            "random-stream-trace",
            "scientific-reference-integrity"
        }; // Complete the initialized value before exposing it to subsequent work.

        return new ReferenceGradeGateReport( // Package this path's result using ReferenceGradeGateReport.
            true, // Supply this fixed value at argument 1 of ReferenceGradeGateReport.
            checks,
            provenance,
            reproducibility,
            references);
    } // Finish this evaluation path before returning control to the caller.
} // End the scope of the members that make up ReferenceGradeStabilityGate.
