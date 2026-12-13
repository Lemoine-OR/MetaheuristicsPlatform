using MetaheuristicsPlatform.Algorithms.PSO.Social; // Bring the algorithm family under evaluation into scope.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class PsoSocialDescriptorTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for PsoSocialDescriptorTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void FipsDescriptor_ContainsOriginalDoi() // Verify the scenario for fips descriptor contains original doi.
    { // Set up the input and exercise the contract under test.
        var fips = // Keep the fips local to the operation that uses it below.
            new FullyInformedInfluencePolicy(4.1); // Construct the value used for fips before invoking its consumers.

        Assert.True( // Require the predicate below to hold for the resulting state.
            fips.Descriptor.IsPublishedExactStructure); // Read the is published exact structure value for True.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            fips.Descriptor.References, // Supply the value or collection used by this containment assertion.
            reference => // Match scientific reference evidence using the predicate that follows.
                reference.Doi == // Compare the recorded DOI against the publication identifier expected by this test.
                "10.1109/TEVC.2004.826074"); // Compare the preceding value against this reference.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void GenericWeightedPolicy_IsNotClaimedAsExactSfipso() // Verify the scenario for generic weighted policy is not claimed as exact sfipso.
    { // Set up the input and exercise the contract under test.
        var policy = // Keep the policy local to the operation that uses it below.
            new WeightedFullyInformedInfluencePolicy( // Construct the value used for policy before invoking its consumers.
                4.1, // Supply this fixed value at argument 1 of WeightedFullyInformedInfluencePolicy.
                EqualInformerWeightProvider.Instance); // Read the instance value for WeightedFullyInformedInfluencePolicy.

        Assert.False( // Require the scenario's rejection or negative predicate to hold.
            policy.Descriptor.IsPublishedExactStructure); // Read the is published exact structure value for False.

        Assert.DoesNotContain( // Check that the excluded evidence is absent from the returned sequence or text.
            "sfipso", // Supply the fixture text expected by DoesNotContain.
            policy.Descriptor.Id, // Read the id value for DoesNotContain.
            StringComparison.OrdinalIgnoreCase); // Use StringComparison's ordinal ignore case as an input to DoesNotContain.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for PsoSocialDescriptorTests.