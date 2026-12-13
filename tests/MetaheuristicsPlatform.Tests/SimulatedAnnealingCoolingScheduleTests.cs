using MetaheuristicsPlatform.Algorithms.SA; // Bring the algorithm family under evaluation into scope.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class SimulatedAnnealingCoolingScheduleTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for SimulatedAnnealingCoolingScheduleTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void GeometricScheduleMultipliesTemperature()
    { // Set up the input and exercise the contract under test.
        var schedule =
            new GeometricCoolingSchedule(
                alpha: 0.9);

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new SimulatedAnnealingCoolingContext(
                CompletedTemperatureLevels: 1,
                AttemptedTransitions: 100,
                AcceptedTransitions: 50,
                InitialTemperature: 10.0,
                CurrentTemperature: 10.0);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            9.0, // Supply the expected value from the fixture's contract.
            schedule.GetNextTemperature( // Read the observed result to compare against the expectation.
                in context), // Pass the context carrying run state and services to GetNextTemperature.
            precision: 12); // Use this decimal precision when comparing the expected floating-point values.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void LundyMeesUsesPublishedRecurrence()
    { // Set up the input and exercise the contract under test.
        var schedule =
            new LundyMeesCoolingSchedule(
                beta: 0.01);

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new SimulatedAnnealingCoolingContext(
                CompletedTemperatureLevels: 1,
                AttemptedTransitions: 100,
                AcceptedTransitions: 50,
                InitialTemperature: 10.0,
                CurrentTemperature: 10.0);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            10.0 / 1.1, // Supply the expected value from the fixture's contract.
            schedule.GetNextTemperature( // Read the observed result to compare against the expectation.
                in context), // Pass the context carrying run state and services to GetNextTemperature.
            precision: 12); // Use this decimal precision when comparing the expected floating-point values.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for SimulatedAnnealingCoolingScheduleTests.