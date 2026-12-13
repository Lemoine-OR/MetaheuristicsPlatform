using MetaheuristicsPlatform.Algorithms.PSO.Social; // Bring the algorithm family under evaluation into scope.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class PsoSocialDescriptorTests
{ // Keep scenario setup and checks for PsoSocialDescriptorTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void FipsDescriptor_ContainsOriginalDoi()
    { // Set up the input and exercise the contract under test.
        var fips =
            new FullyInformedInfluencePolicy(4.1);

        Assert.True(
            fips.Descriptor.IsPublishedExactStructure);

        Assert.Contains(
            fips.Descriptor.References,
            reference =>
                reference.Doi ==
                "10.1109/TEVC.2004.826074");
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void GenericWeightedPolicy_IsNotClaimedAsExactSfipso()
    { // Set up the input and exercise the contract under test.
        var policy =
            new WeightedFullyInformedInfluencePolicy(
                4.1,
                EqualInformerWeightProvider.Instance);

        Assert.False(
            policy.Descriptor.IsPublishedExactStructure);

        Assert.DoesNotContain(
            "sfipso",
            policy.Descriptor.Id,
            StringComparison.OrdinalIgnoreCase);
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for PsoSocialDescriptorTests.