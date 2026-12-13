namespace MetaheuristicsPlatform.ReferenceGrade; // Keep the following types in the MetaheuristicsPlatform.ReferenceGrade namespace.

/// <summary>Groups the records required by the reference-grade stability gate.</summary>
/// <param name="Provenance">Scientific provenance supplied to the gate.</param>
/// <param name="Reproducibility">Reproducibility manifest supplied to the gate.</param>
/// <param name="ParameterSchemas">Parameter schemas supplied to the gate.</param>
/// <param name="BenchmarkProtocol">Benchmarking protocol supplied to the gate.</param>
/// <param name="Composition">Cross-family composition supplied to the gate.</param>
/// <param name="RandomTrace">Random-stream trace supplied to the gate.</param>
/// <param name="References">Locked scientific references supplied to the gate.</param>
public sealed record ReferenceGradeGateInput( // Keep the supplied values together in the ReferenceGradeGateInput record.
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
public sealed record ReferenceGradeGateReport( // Keep the supplied values together in the ReferenceGradeGateReport record.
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
        ArgumentNullException.ThrowIfNull(input); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(input.Provenance); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(input.Reproducibility); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(input.ParameterSchemas); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(input.BenchmarkProtocol); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(input.Composition); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(input.RandomTrace); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(input.References); // Apply the ThrowIfNull guard before using the current inputs.

        input.Provenance.Validate(); // Check the preconditions enforced by Validate before continuing.
        input.Reproducibility.Validate(); // Check the preconditions enforced by Validate before continuing.
        input.BenchmarkProtocol.Validate(); // Check the preconditions enforced by Validate before continuing.
        input.Composition.ValidateAcyclic(); // Check the preconditions enforced by ValidateAcyclic before continuing.

        if (input.ParameterSchemas.AlgorithmIds.Count == 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Reference-grade gate requires at least one parameter schema."); // Supply this fixed value at argument 1 of InvalidOperationException.
        if (input.RandomTrace.Entries.Count == 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Reference-grade gate requires at least one derived random stream."); // Supply this fixed value at argument 1 of InvalidOperationException.
        if (input.References.Count == 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Reference-grade gate requires at least one locked scientific reference."); // Supply this fixed value at argument 1 of InvalidOperationException.

        string provenance = input.Provenance.ComputeFingerprint(); // Keep the provenance local to the operation that uses it below.
        string reproducibility = input.Reproducibility.CanonicalFingerprint(); // Keep the reproducibility local to the operation that uses it below.
        string references = ScientificReferenceIntegrity.ComputeReferenceSetFingerprint(input.References); // Keep the references local to the operation that uses it below.

        string[] checks = // Keep the checks local to the operation that uses it below.
        { // Initialize array storage in representation order.
            "scientific-provenance", // Set entry 0 in the ordered data supplied by this initializer.
            "reproducibility-manifest", // Set entry 1 in the ordered data supplied by this initializer.
            "parameter-schema-registry", // Set entry 2 in the ordered data supplied by this initializer.
            "benchmark-protocol", // Set entry 3 in the ordered data supplied by this initializer.
            "cross-family-composition", // Set entry 4 in the ordered data supplied by this initializer.
            "random-stream-trace", // Set entry 5 in the ordered data supplied by this initializer.
            "scientific-reference-integrity" // Set entry 6 in the ordered data supplied by this initializer.
        }; // Complete the initialized value before exposing it to subsequent work.

        return new ReferenceGradeGateReport( // Package this path's result using ReferenceGradeGateReport.
            true, // Supply this fixed value at argument 1 of ReferenceGradeGateReport.
            checks, // Supply checks as input 2 to ReferenceGradeGateReport.
            provenance, // Supply provenance as input 3 to ReferenceGradeGateReport.
            reproducibility, // Supply reproducibility as input 4 to ReferenceGradeGateReport.
            references); // Supply references as input 5 to ReferenceGradeGateReport.
    } // Finish this evaluation path before returning control to the caller.
} // End the scope of the members that make up ReferenceGradeStabilityGate.
