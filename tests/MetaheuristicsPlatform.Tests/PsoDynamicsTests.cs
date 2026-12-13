using MetaheuristicsPlatform.Algorithms.PSO.Dynamics; // Bring the algorithm family under evaluation into scope.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class PsoDynamicsTests
{ // Keep scenario setup and checks for PsoDynamicsTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void ClercKennedy_DefaultPhi_HasExpectedConstriction()
    { // Set up the input and exercise the contract under test.
        double chi =
            PsoConstrictionFactor.Compute(4.10);

        Assert.Equal(
            0.7298437881283576,
            chi,
            12);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ConstantInertia_ReturnsExpectedMultipliers()
    { // Set up the input and exercise the contract under test.
        var dynamics =
            new ConstantInertiaDynamics(0.7);

        PsoVelocityCoefficients coefficients =
            dynamics.GetCoefficients(100);

        Assert.Equal(
            0.7,
            coefficients.PreviousVelocityMultiplier);

        Assert.Equal(
            1.0,
            coefficients.AttractionMultiplier);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void LinearInertia_InterpolatesAndClamps()
    { // Set up the input and exercise the contract under test.
        var dynamics =
            new LinearInertiaDynamics(
                0.9,
                0.4,
                100);

        Assert.Equal(
            0.9,
            dynamics.GetCoefficients(0)
                .PreviousVelocityMultiplier,
            12);

        Assert.Equal(
            0.65,
            dynamics.GetCoefficients(50)
                .PreviousVelocityMultiplier,
            12);

        Assert.Equal(
            0.4,
            dynamics.GetCoefficients(200)
                .PreviousVelocityMultiplier,
            12);
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for PsoDynamicsTests.