using MetaheuristicsPlatform.Neighborhoods; // Use the shared neighborhood definition and candidate enumeration contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class NeighborhoodContractsTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for NeighborhoodContractsTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void EnumeratedNeighborhoodCanUseStructCursor()
    { // Set up the input and exercise the contract under test.
        var neighborhood =
            new IntegerNeighborhood(); // Construct the value used for neighborhood before invoking its consumers.

        int solution = 3;

        IntegerMoveEnumerator cursor =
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
                out _));

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            -1, // Supply the expected value from the fixture's contract.
            first); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            +1, // Supply the expected value from the fixture's contract.
            second); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    private sealed class IntegerNeighborhood :
        IEnumeratedNeighborhood<
            int,
            int,
            IntegerMoveEnumerator>
    { // Keep scenario setup and checks for IntegerNeighborhood together.
        public IntegerMoveEnumerator GetEnumerator(
            in int solution) => // Use the solution representation supplied by the caller.
            new(); // Start with a freshly constructed value using its default configuration.
    } // End the fixture scope for IntegerNeighborhood.

    private struct IntegerMoveEnumerator :
        INeighborhoodEnumerator<int>
    { // Keep scenario setup and checks for IntegerMoveEnumerator together.
        private int _position;

        public bool MoveNext(
            out int move) // Return the move through this output parameter.
        { // Prepare the local state needed to produce the result of MoveNext.
            switch (_position++)
            { // Dispatch the work using the requested mode or representation.
                case 0:
                    move = -1;
                    return true;

                case 1:
                    move = +1;
                    return true;

                default: // Handle values not matched by any explicit case.
                    move = default;
                    return false;
            } // Rejoin the common path after the selected case finishes.
        } // End MoveNext after resolving its result or failure path.
    } // End the fixture scope for IntegerMoveEnumerator.
} // End the fixture scope for NeighborhoodContractsTests.