using MetaheuristicsPlatform.ReferenceGrade; // Bring the MetaheuristicsPlatform.ReferenceGrade contracts into scope for this file.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ReferenceGradeStabilityGateTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for ReferenceGradeStabilityGateTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void Evaluate_ReturnsGreen_WhenAllReferenceContractsAreSatisfied() // Verify the scenario for evaluate returns green when all reference contracts are satisfied.
    { // Set up the input and exercise the contract under test.
        var provenance = new ScientificProvenanceRecord( // Keep the provenance local to the operation that uses it below.
            "algorithm-id", "0.173.0", "10.1000/example", // Supply this fixed value at argument 1 of ScientificProvenanceRecord.
            "mechanism-preserving-platform-adaptation", // Supply this fixed value at argument 4 of ScientificProvenanceRecord.
            "The literature mechanism is preserved while lifecycle integration is adapted explicitly."); // Supply this fixed value at argument 5 of ScientificProvenanceRecord.
        var reproducibility = new ReproducibilityManifest( // Keep the reproducibility local to the operation that uses it below.
            "algorithm-id", "0.173.0", 7UL, // Supply this fixed value at argument 1 of ReproducibilityManifest.
            "params", "dataset", provenance.ComputeFingerprint(), "net10.0"); // Supply this fixed value at argument 4 of ReproducibilityManifest.
        ParameterSchemaRegistry registry = new(); // Keep the registry local to the operation that uses it below.
        registry.Register( // Perform the register operation before continuing with this path.
            "algorithm-id", // Supply the fixture text expected by Register.
            new[] { new ReferenceParameterDescriptor("iterations", "System.Int32", "10", "Maximum iterations.", 1, 100) }); // Supply the ordered entries as one input to the enclosing operation.
        var protocol = new BenchmarkProtocol( // Keep the protocol local to the operation that uses it below.
            "protocol", "dataset", new ulong[] { 7 }, 0, 1, TimeSpan.FromSeconds(10)); // Supply this fixed value at argument 1 of BenchmarkProtocol.
        var composition = new CrossFamilyCompositionContract( // Keep the composition local to the operation that uses it below.
            new[] { new ReferenceCompositionNode("search", "algorithm-id", ReferenceCompositionRole.PrimarySearch) }, // Supply the ordered entries as one input to the enclosing operation.
            Array.Empty<ReferenceCompositionEdge>()); // Use the value computed by Empty as an input to CrossFamilyCompositionContract.
        ReferenceRandomStreamTrace trace = new(7UL); // Keep the trace local to the operation that uses it below.
        trace.DeriveSeed("main"); // Perform the derive seed operation before continuing with this path.
        var references = new[] // Keep the references local to the operation that uses it below.
        { // List the values in the order expected by the receiving operation.
            new LockedScientificReference("algorithm-id", "10.1000/example", "Example reference.") // Set entry 0 in the ordered data supplied by this initializer.
        }; // Complete the ordered fixture data before the next operation.

        ReferenceGradeGateReport report = ReferenceGradeStabilityGate.Evaluate( // Keep the report local to the operation that uses it below.
            new ReferenceGradeGateInput( // Construct the value consumed as input 1 to Evaluate.
                provenance, reproducibility, registry, protocol, // Supply provenance as input 1 to ReferenceGradeGateInput.
                composition, trace, references)); // Supply composition as input 5 to ReferenceGradeGateInput.

        Assert.True(report.IsGreen); // Require the predicate for this scenario to hold.
        Assert.Equal(7, report.Checks.Count); // Compare the observed result with the fixture's expectation.
        Assert.Equal(64, report.ProvenanceFingerprint.Length); // Compare the observed result with the fixture's expectation.
        Assert.Equal(64, report.ReproducibilityFingerprint.Length); // Compare the observed result with the fixture's expectation.
        Assert.Equal(64, report.ReferenceFingerprint.Length); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for ReferenceGradeStabilityGateTests.
