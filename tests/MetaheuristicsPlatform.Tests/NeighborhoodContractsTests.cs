using MetaheuristicsPlatform.Neighborhoods;

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class NeighborhoodContractsTests
{ // Keep scenario setup and checks for NeighborhoodContractsTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void EnumeratedNeighborhoodCanUseStructCursor()
    { // Set up the input and exercise the contract under test.
        var neighborhood =
            new IntegerNeighborhood();

        int solution = 3;

        IntegerMoveEnumerator cursor =
            neighborhood.GetEnumerator(
                in solution);

        Assert.True(
            cursor.MoveNext(
                out int first));

        Assert.True(
            cursor.MoveNext(
                out int second));

        Assert.False(
            cursor.MoveNext(
                out _));

        Assert.Equal(
            -1,
            first);

        Assert.Equal(
            +1,
            second);
    } // End the scenario after all assertions have been evaluated.

    private sealed class IntegerNeighborhood :
        IEnumeratedNeighborhood<
            int,
            int,
            IntegerMoveEnumerator>
    { // Keep scenario setup and checks for IntegerNeighborhood together.
        public IntegerMoveEnumerator GetEnumerator(
            in int solution) =>
            new();
    } // End the fixture scope for IntegerNeighborhood.

    private struct IntegerMoveEnumerator :
        INeighborhoodEnumerator<int>
    { // Keep scenario setup and checks for IntegerMoveEnumerator together.
        private int _position;

        public bool MoveNext(
            out int move)
        {
            switch (_position++)
            {
                case 0:
                    move = -1;
                    return true;

                case 1:
                    move = +1;
                    return true;

                default:
                    move = default;
                    return false;
            }
        }
    } // End the fixture scope for IntegerMoveEnumerator.
} // End the fixture scope for NeighborhoodContractsTests.