using MetaheuristicsPlatform.Graphs; // Bring the MetaheuristicsPlatform.Graphs contracts into scope for this file.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Topologies namespace.

/// <summary>
/// Toroidal two-dimensional Von Neumann neighborhood:
/// north, south, east and west.
/// </summary>
public sealed class ToroidalVonNeumannTopology : IPsoTopology // Provide the IPsoTopology contract through ToroidalVonNeumannTopology.
{ // Keep the implementation and owned state for ToroidalVonNeumannTopology within this type.
    /// <summary>Creates the communication topology with the supplied structure.</summary>
    /// <param name="rows">Number of rows in the toroidal grid.</param>
    /// <param name="columns">Number of columns in the toroidal grid.</param>
    /// <param name="includeSelf">Whether particles can appear in their own neighborhoods.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public ToroidalVonNeumannTopology( // Creates the communication topology with the supplied structure.
        int? rows = null, // Number of rows in the toroidal grid.
        int? columns = null, // Number of columns in the toroidal grid.
        bool includeSelf = true) // Whether particles can appear in their own neighborhoods.
    { // Establish the initial state of ToroidalVonNeumannTopology.
        if (rows <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(rows)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (columns <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(columns)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        Rows = rows; // Set the rows for later work on this path.
        Columns = columns; // Set the columns for later work on this path.
        IncludeSelf = includeSelf; // Set the include self for later work on this path.
    } // Complete ToroidalVonNeumannTopology construction after its initialization steps.

    /// <summary>The explicit row count for arranging particles on a toroidal grid, if supplied.</summary>
    public int? Rows { get; } // The explicit row count for arranging particles on a toroidal grid, if supplied.
    /// <summary>The explicit column count for arranging particles on a toroidal grid, if supplied.</summary>
    public int? Columns { get; } // The explicit column count for arranging particles on a toroidal grid, if supplied.
    /// <summary>Whether particles can appear in their own neighborhoods.</summary>
    public bool IncludeSelf { get; } // Whether particles can appear in their own neighborhoods.

    /// <summary>Gets scientific and structural topology metadata.</summary>
    public PsoTopologyDescriptor Descriptor { get; } = new() // Expose the descriptor through this member.
    { // Supply the configuration values before the constructed object is used.
        Id = "toroidal-von-neumann", // Set the id for later work on this path.
        Name = "Toroidal Von Neumann", // Set the constructed object's name before using it.
        Aliases = new[] { "von Neumann", "square (Mendes et al. 2004)" }, // Set the constructed object's aliases before using it.
        Dynamics = PsoTopologyDynamics.Static, // Set the constructed object's dynamics before using it.
        IsPublishedExactVariant = true, // Set the constructed object's is published exact variant before using it.
        References = new[] // Set the constructed object's references before using it.
        { // List the values in the order expected by the receiving operation.
            PsoTopologyReferences.KennedyMendes2002, // Set entry 0 in the ordered data supplied by this initializer.
            PsoTopologyReferences.MendesKennedyNeves2004 // Set entry 1 in the ordered data supplied by this initializer.
        } // Keep the array entries together as one ordered input.
    }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Constructs or rebuilds the topology for the supplied swarm state.</summary>
    public NeighborhoodGraph CreateGraph( // Constructs or rebuilds the topology for the supplied swarm state.
        PsoTopologyContext context, // Use the context carrying run state and services supplied by the caller.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Prepare the inputs and configuration assembled by CreateGraph.
        ArgumentNullException.ThrowIfNull(context); // Require the run state that accounts for evaluations and progress.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        (int rows, int columns) = ResolveDimensions(context.SwarmSize); // Store the updated value for later work in this operation.

        var builder = new UndirectedGraphBuilder(context.SwarmSize); // Keep the builder local to the operation that uses it below.

        for (int row = 0; row < rows; row++) // Process the indexed range using row to select the current entry.
        { // Process the current item selected by the row index.
            for (int column = 0; column < columns; column++) // Process the indexed range using column to select the current entry.
            { // Process the current item selected by the column index.
                int node = Index(row, column, columns); // Keep the node local to the operation that uses it below.

                builder.AddEdge( // Perform the add edge operation before continuing with this path.
                    node, // Supply node as input 1 to AddEdge.
                    Index(Mod(row - 1, rows), column, columns)); // Use the value computed by Index as an input to AddEdge.

                builder.AddEdge( // Perform the add edge operation before continuing with this path.
                    node, // Supply node as input 1 to AddEdge.
                    Index(Mod(row + 1, rows), column, columns)); // Use the value computed by Index as an input to AddEdge.

                builder.AddEdge( // Perform the add edge operation before continuing with this path.
                    node, // Supply node as input 1 to AddEdge.
                    Index(row, Mod(column - 1, columns), columns)); // Use the value computed by Index as an input to AddEdge.

                builder.AddEdge( // Perform the add edge operation before continuing with this path.
                    node, // Supply node as input 1 to AddEdge.
                    Index(row, Mod(column + 1, columns), columns)); // Use the value computed by Index as an input to AddEdge.
            } // Finish the current indexed update before advancing column.
        } // Finish the current indexed update before advancing row.

        PsoTopologyUtilities.AddOptionalSelfLoops(builder, IncludeSelf); // Perform the add optional self loops operation before continuing with this path.
        return builder.Build(); // Return the result produced by Build directly to the caller.
    } // Finish construction before returning the requested component or value.

    private (int Rows, int Columns) ResolveDimensions(int swarmSize) // Expose the result of resolve dimensions through the (int Rows, int Columns) contract.
    { // Resolve the requested value from the available inputs and state.
        if (Rows.HasValue && Columns.HasValue) // Require all the stated predicates before taking this branch.
        { // Keep the work that depends on this condition within the guarded path.
            if (Rows.Value * Columns.Value != swarmSize) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "rows * columns must equal swarm size."); // Supply this fixed value at argument 1 of ArgumentException.
            } // Continue into the operation only when the guard permits it.

            return (Rows.Value, Columns.Value); // Return the result of this expression to the caller.
        } // Rejoin the enclosing operation after handling this condition.

        if (Rows.HasValue) // Use the completed condition to select whether this branch may proceed.
        { // Keep the work that depends on this condition within the guarded path.
            if (swarmSize % Rows.Value != 0) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "Swarm size must be divisible by rows."); // Supply this fixed value at argument 1 of ArgumentException.
            } // Continue into the operation only when the guard permits it.

            return (Rows.Value, swarmSize / Rows.Value); // Return the result of this expression to the caller.
        } // Rejoin the enclosing operation after handling this condition.

        if (Columns.HasValue) // Use the completed condition to select whether this branch may proceed.
        { // Keep the work that depends on this condition within the guarded path.
            if (swarmSize % Columns.Value != 0) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "Swarm size must be divisible by columns."); // Supply this fixed value at argument 1 of ArgumentException.
            } // Continue into the operation only when the guard permits it.

            return (swarmSize / Columns.Value, Columns.Value); // Return the result of this expression to the caller.
        } // Rejoin the enclosing operation after handling this condition.

        int rows = (int)Math.Floor(Math.Sqrt(swarmSize)); // Keep the rows local to the operation that uses it below.

        while (rows > 1 && swarmSize % rows != 0) // Recheck the continuation condition before performing another pass.
        { // Perform one pass while the loop condition still permits progress.
            rows--; // Reduce the rows after the current step.
        } // Return to the condition before attempting another pass.

        return (rows, swarmSize / rows); // Return the result of this expression to the caller.
    } // End the lookup after resolving the requested value or its failure path.

    private static int Index(int row, int column, int columns) => // Expose the result of index through the int contract.
        (row * columns) + column; // Produce the result of Index from this expression.

    private static int Mod(int value, int modulus) // Expose the result of mod through the int contract.
    { // Prepare the local state needed to produce the result of Mod.
        int result = value % modulus; // Keep the result local to the operation that uses it below.
        return result < 0 ? result + modulus : result; // Choose the caller-visible result according to the condition below.
    } // End Mod after resolving its result or failure path.
} // End the scope of the members that make up ToroidalVonNeumannTopology.