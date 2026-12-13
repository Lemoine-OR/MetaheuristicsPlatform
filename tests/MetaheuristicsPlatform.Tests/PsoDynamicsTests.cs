using MetaheuristicsPlatform.Algorithms.PSO.Dynamics; // Bring the algorithm family under evaluation into scope.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class PsoDynamicsTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for PsoDynamicsTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void ClercKennedy_DefaultPhi_HasExpectedConstriction() // Verify the scenario for clerc kennedy default phi has expected constriction.
    { // Set up the input and exercise the contract under test.
        double chi = // Keep the chi local to the operation that uses it below.
            PsoConstrictionFactor.Compute(4.10); // Use the result of Compute as the chi for subsequent work.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.7298437881283576, // Supply the expected value from the fixture's contract.
            chi, // Read the observed result to compare against the expectation.
            12); // Use this fixed numeric input at argument 3 of Equal.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ConstantInertia_ReturnsExpectedMultipliers() // Verify the scenario for constant inertia returns expected multipliers.
    { // Set up the input and exercise the contract under test.
        var dynamics = // Keep the dynamics local to the operation that uses it below.
            new ConstantInertiaDynamics(0.7); // Construct the value used for dynamics before invoking its consumers.

        PsoVelocityCoefficients coefficients = // Keep the coefficients local to the operation that uses it below.
            dynamics.GetCoefficients(100); // Use the result of GetCoefficients as the coefficients for subsequent work.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.7, // Supply the expected value from the fixture's contract.
            coefficients.PreviousVelocityMultiplier); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            1.0, // Supply the expected value from the fixture's contract.
            coefficients.AttractionMultiplier); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void LinearInertia_InterpolatesAndClamps() // Verify the scenario for linear inertia interpolates and clamps.
    { // Set up the input and exercise the contract under test.
        var dynamics = // Keep the dynamics local to the operation that uses it below.
            new LinearInertiaDynamics( // Construct the value used for dynamics before invoking its consumers.
                0.9, // Supply this fixed value at argument 1 of LinearInertiaDynamics.
                0.4, // Supply this fixed value at argument 2 of LinearInertiaDynamics.
                100); // Supply this fixed value at argument 3 of LinearInertiaDynamics.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.9, // Supply the expected value from the fixture's contract.
            dynamics.GetCoefficients(0) // Read the observed result to compare against the expectation.
                .PreviousVelocityMultiplier, // Read or invoke the previous velocity multiplier member on the value produced above.
            12); // Use this fixed numeric input at argument 3 of Equal.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.65, // Supply the expected value from the fixture's contract.
            dynamics.GetCoefficients(50) // Read the observed result to compare against the expectation.
                .PreviousVelocityMultiplier, // Read or invoke the previous velocity multiplier member on the value produced above.
            12); // Use this fixed numeric input at argument 3 of Equal.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.4, // Supply the expected value from the fixture's contract.
            dynamics.GetCoefficients(200) // Read the observed result to compare against the expectation.
                .PreviousVelocityMultiplier, // Read or invoke the previous velocity multiplier member on the value produced above.
            12); // Use this fixed numeric input at argument 3 of Equal.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for PsoDynamicsTests.