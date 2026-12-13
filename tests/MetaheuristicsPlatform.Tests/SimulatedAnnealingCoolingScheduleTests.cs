using MetaheuristicsPlatform.Algorithms.SA; // Bring the algorithm family under evaluation into scope.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class SimulatedAnnealingCoolingScheduleTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for SimulatedAnnealingCoolingScheduleTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void GeometricScheduleMultipliesTemperature() // Verify the scenario for geometric schedule multiplies temperature.
    { // Set up the input and exercise the contract under test.
        var schedule = // Keep the schedule local to the operation that uses it below.
            new GeometricCoolingSchedule( // Construct the value used for schedule before invoking its consumers.
                alpha: 0.9); // Set the alpha input explicitly for GeometricCoolingSchedule.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new SimulatedAnnealingCoolingContext( // Construct the value used for the context carrying run state and services before invoking its consumers.
                CompletedTemperatureLevels: 1, // Set the completed temperature levels input explicitly for SimulatedAnnealingCoolingContext.
                AttemptedTransitions: 100, // Set the attempted transitions input explicitly for SimulatedAnnealingCoolingContext.
                AcceptedTransitions: 50, // Set the accepted transitions input explicitly for SimulatedAnnealingCoolingContext.
                InitialTemperature: 10.0, // Set the initial temperature input explicitly for SimulatedAnnealingCoolingContext.
                CurrentTemperature: 10.0); // Set the current temperature input explicitly for SimulatedAnnealingCoolingContext.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            9.0, // Supply the expected value from the fixture's contract.
            schedule.GetNextTemperature( // Read the observed result to compare against the expectation.
                in context), // Pass the context carrying run state and services to GetNextTemperature.
            precision: 12); // Use this decimal precision when comparing the expected floating-point values.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void LundyMeesUsesPublishedRecurrence() // Verify the scenario for lundy mees uses published recurrence.
    { // Set up the input and exercise the contract under test.
        var schedule = // Keep the schedule local to the operation that uses it below.
            new LundyMeesCoolingSchedule( // Construct the value used for schedule before invoking its consumers.
                beta: 0.01); // Set the beta input explicitly for LundyMeesCoolingSchedule.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new SimulatedAnnealingCoolingContext( // Construct the value used for the context carrying run state and services before invoking its consumers.
                CompletedTemperatureLevels: 1, // Set the completed temperature levels input explicitly for SimulatedAnnealingCoolingContext.
                AttemptedTransitions: 100, // Set the attempted transitions input explicitly for SimulatedAnnealingCoolingContext.
                AcceptedTransitions: 50, // Set the accepted transitions input explicitly for SimulatedAnnealingCoolingContext.
                InitialTemperature: 10.0, // Set the initial temperature input explicitly for SimulatedAnnealingCoolingContext.
                CurrentTemperature: 10.0); // Set the current temperature input explicitly for SimulatedAnnealingCoolingContext.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            10.0 / 1.1, // Supply the expected value from the fixture's contract.
            schedule.GetNextTemperature( // Read the observed result to compare against the expectation.
                in context), // Pass the context carrying run state and services to GetNextTemperature.
            precision: 12); // Use this decimal precision when comparing the expected floating-point values.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for SimulatedAnnealingCoolingScheduleTests.