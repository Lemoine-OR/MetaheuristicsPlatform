using MetaheuristicsPlatform.Neighborhoods; // Use the shared neighborhood definition and candidate enumeration contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class NeighborhoodContractsTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for NeighborhoodContractsTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void EnumeratedNeighborhoodCanUseStructCursor() // Verify the scenario for enumerated neighborhood can use struct cursor.
    { // Set up the input and exercise the contract under test.
        var neighborhood = // Keep the neighborhood local to the operation that uses it below.
            new IntegerNeighborhood(); // Construct the value used for neighborhood before invoking its consumers.

        int solution = 3; // Keep the solution local to the operation that uses it below.

        IntegerMoveEnumerator cursor = // Keep the cursor local to the operation that uses it below.
            neighborhood.GetEnumerator( // Compute cursor from the inputs supplied in the following call.
                in solution); // Pass the solution representation to GetEnumerator.

        Assert.True( // Require the predicate below to hold for the resulting state.
            cursor.MoveNext( // Use the value computed by MoveNext as an input to True.
                out int first)); // Receive the first produced by MoveNext in this scope.

        Assert.True( // Require the predicate below to hold for the resulting state.
            cursor.MoveNext( // Use the value computed by MoveNext as an input to True.
                out int second)); // Receive the second produced by MoveNext in this scope.

        Assert.False( // Require the scenario's rejection or negative predicate to hold.
            cursor.MoveNext( // Use the value computed by MoveNext as an input to False.
                out _)); // Supply _ as input 1 to MoveNext.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            -1, // Supply the expected value from the fixture's contract.
            first); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            +1, // Supply the expected value from the fixture's contract.
            second); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    private sealed class IntegerNeighborhood : // Keep the fixture inputs and operations supplied by IntegerNeighborhood together.
        IEnumeratedNeighborhood< // Supply the type arguments used by IEnumeratedNeighborhood.
            int, // Bind IEnumeratedNeighborhood's generic slot 1 to int.
            int, // Bind IEnumeratedNeighborhood's generic slot 2 to int.
            IntegerMoveEnumerator> // Bind IEnumeratedNeighborhood's generic slot 3 to IntegerMoveEnumerator.
    { // Keep scenario setup and checks for IntegerNeighborhood together.
        public IntegerMoveEnumerator GetEnumerator( // Expose the result of get enumerator through the IntegerMoveEnumerator contract.
            in int solution) => // Use the solution representation supplied by the caller.
            new(); // Start with a freshly constructed value using its default configuration.
    } // End the fixture scope for IntegerNeighborhood.

    private struct IntegerMoveEnumerator : // Keep the fixture inputs and operations supplied by IntegerMoveEnumerator together.
        INeighborhoodEnumerator<int> // Provide the INeighborhoodEnumerator<int> contract through this implementation.
    { // Keep scenario setup and checks for IntegerMoveEnumerator together.
        private int _position; // Retain the fixture's position for use across its operations.

        public bool MoveNext( // Expose the result of move next through the bool contract.
            out int move) // Return the move through this output parameter.
        { // Prepare the local state needed to produce the result of MoveNext.
            switch (_position++) // Select the case or result associated with the current selector value.
            { // Dispatch the work using the requested mode or representation.
                case 0: // Select this branch when the selector matches the specified value.
                    move = -1; // Set the move for later work on this path.
                    return true; // Report the affirmative outcome for this path.

                case 1: // Select this branch when the selector matches the specified value.
                    move = +1; // Set the move for later work on this path.
                    return true; // Report the affirmative outcome for this path.

                default: // Handle values not matched by any explicit case.
                    move = default; // Set the move for later work on this path.
                    return false; // Report the negative outcome for this path.
            } // Rejoin the common path after the selected case finishes.
        } // End MoveNext after resolving its result or failure path.
    } // End the fixture scope for IntegerMoveEnumerator.
} // End the fixture scope for NeighborhoodContractsTests.