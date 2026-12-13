namespace MetaheuristicsPlatform.ReferenceGrade; // Keep the following types in the MetaheuristicsPlatform.ReferenceGrade namespace.

/// <summary>Defines the dataset, seeds, repetition counts, and time limit for a benchmark protocol.</summary>
/// <param name="ProtocolId">Identifier of the benchmarking protocol.</param>
/// <param name="DatasetId">Identifier of the dataset used by the protocol.</param>
/// <param name="Seeds">Sequence of random seeds specified by the protocol.</param>
/// <param name="WarmupRuns">Number of warm-up runs before measurement.</param>
/// <param name="MeasuredRuns">Number of runs designated for measurement.</param>
/// <param name="PerRunTimeout">Time budget specified for each run.</param>
public sealed record BenchmarkProtocol( // Keep the supplied values together in the BenchmarkProtocol record.
    string ProtocolId, // Identifier of the benchmarking protocol.
    string DatasetId, // Identifier of the dataset used by the protocol.
    IReadOnlyList<ulong> Seeds, // Sequence of random seeds specified by the protocol.
    int WarmupRuns, // Number of warm-up runs before measurement.
    int MeasuredRuns, // Number of runs designated for measurement.
    TimeSpan PerRunTimeout) // Time budget specified for each run.
{ // Keep the implementation and owned state for BenchmarkProtocol within this type.
    /// <summary>Checks that the benchmark protocol specifies a valid experimental design.</summary>
    public void Validate() // Checks that the benchmark protocol specifies a valid experimental design.
    { // Check the preconditions handled by Validate.
        if (string.IsNullOrWhiteSpace(ProtocolId) || // Reject the invalid input or state before the remaining operation can use it.
            string.IsNullOrWhiteSpace(DatasetId)) // Allow this alternative condition to satisfy the check.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Benchmark protocol identifiers must not be empty."); // Supply this fixed value at argument 1 of ArgumentException.

        if (Seeds is null || Seeds.Count == 0 || // Reject the invalid input or state before the remaining operation can use it.
            Seeds.Distinct().Count() != Seeds.Count) // Allow this final alternative to satisfy the branch condition.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Benchmark seeds must be non-empty and unique.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(Seeds)); // Use the value computed by nameof as an input to ArgumentException.

        if (WarmupRuns < 0 || // Reject the invalid input or state before the remaining operation can use it.
            MeasuredRuns <= 0 || // Allow this condition as an alternative to the preceding predicate.
            PerRunTimeout <= TimeSpan.Zero) // Allow this final alternative to satisfy the branch condition.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MeasuredRuns)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up BenchmarkProtocol.

/// <summary>Stores one named benchmark measurement and its unit.</summary>
/// <param name="Name">Name used to identify the entry.</param>
/// <param name="Value">Numeric value recorded for the metric.</param>
/// <param name="Unit">Unit in which the recorded metric is expressed.</param>
public sealed record BenchmarkMetric( // Keep the supplied values together in the BenchmarkMetric record.
    string Name, // Name used to identify the entry.
    double Value, // Numeric value recorded for the metric.
    string Unit) // Unit in which the recorded metric is expressed.
{ // Keep the implementation and owned state for BenchmarkMetric within this type.
    /// <summary>Checks the benchmark metric definition for consistency.</summary>
    public void Validate() // Checks the benchmark metric definition for consistency.
    { // Check the preconditions handled by Validate.
        if (string.IsNullOrWhiteSpace(Name) || // Reject the invalid input or state before the remaining operation can use it.
            string.IsNullOrWhiteSpace(Unit) || // Allow this alternative condition to satisfy the check.
            !double.IsFinite(Value)) // Allow this alternative condition to satisfy the check.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Benchmark metrics require a name, unit and finite value."); // Supply this fixed value at argument 1 of ArgumentException.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up BenchmarkMetric.

/// <summary>Associates a benchmark result with its protocol and reproducibility information.</summary>
/// <param name="ProtocolId">Identifier of the benchmarking protocol.</param>
/// <param name="AlgorithmId">Stable identifier of the algorithm associated with the record.</param>
/// <param name="LibraryVersion">Library version associated with the record.</param>
/// <param name="Seed">Seed recorded for the optimization run.</param>
/// <param name="Metrics">Metrics recorded for the benchmark outcome.</param>
/// <param name="ReproducibilityFingerprint">Canonical fingerprint of the reproducibility manifest.</param>
public sealed record BenchmarkResultEnvelope( // Keep the supplied values together in the BenchmarkResultEnvelope record.
    string ProtocolId, // Identifier of the benchmarking protocol.
    string AlgorithmId, // Stable identifier of the algorithm associated with the record.
    string LibraryVersion, // Library version associated with the record.
    ulong Seed, // Seed recorded for the optimization run.
    IReadOnlyList<BenchmarkMetric> Metrics, // Metrics recorded for the benchmark outcome.
    string ReproducibilityFingerprint) // Canonical fingerprint of the reproducibility manifest.
{ // Keep the implementation and owned state for BenchmarkResultEnvelope within this type.
    /// <summary>Checks the result envelope and its benchmark metadata for consistency.</summary>
    public void Validate() // Checks the result envelope and its benchmark metadata for consistency.
    { // Check the preconditions handled by Validate.
        if (string.IsNullOrWhiteSpace(ProtocolId) || // Reject the invalid input or state before the remaining operation can use it.
            string.IsNullOrWhiteSpace(AlgorithmId) || // Allow this alternative condition to satisfy the check.
            string.IsNullOrWhiteSpace(LibraryVersion) || // Allow this alternative condition to satisfy the check.
            string.IsNullOrWhiteSpace(ReproducibilityFingerprint)) // Allow this alternative condition to satisfy the check.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Benchmark result identity fields must not be empty."); // Supply this fixed value at argument 1 of ArgumentException.

        if (Metrics is null || Metrics.Count == 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Benchmark result must expose at least one metric.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(Metrics)); // Use the value computed by nameof as an input to ArgumentException.

        foreach (BenchmarkMetric metric in Metrics) // Process each metric from the supplied sequence.
            metric.Validate(); // Check the preconditions enforced by Validate before continuing.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up BenchmarkResultEnvelope.
