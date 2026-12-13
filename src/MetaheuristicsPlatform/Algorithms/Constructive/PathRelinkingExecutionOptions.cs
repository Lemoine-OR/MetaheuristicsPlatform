namespace MetaheuristicsPlatform.Algorithms.Constructive; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Constructive namespace.

/// <summary>Direction policy used to connect two elite solutions.</summary>
public enum PathRelinkingDirectionStrategy // Direction policy used to connect two elite solutions.
{ // Group the supported values of PathRelinkingDirectionStrategy.
    /// <summary>Start at the newly generated solution and move toward the elite guide.</summary>
    Forward = 0, // Start at the newly generated solution and move toward the elite guide.

    /// <summary>Start at the elite guide and move toward the newly generated solution.</summary>
    Backward = 1, // Start at the elite guide and move toward the newly generated solution.

    /// <summary>Traverse a backward path and then a forward path.</summary>
    BackAndForward = 2, // Traverse a backward path and then a forward path.

    /// <summary>Alternately advance the two endpoints until the paths meet.</summary>
    Mixed = 3 // Alternately advance the two endpoints until the paths meet.
} // Close the set of named values used by this enumeration.

/// <summary>Move-selection policy inside a target-directed restricted neighborhood.</summary>
public enum PathRelinkingMoveSelectionStrategy // Move-selection policy inside a target-directed restricted neighborhood.
{ // Group the supported values of PathRelinkingMoveSelectionStrategy.
    /// <summary>Select the best objective move at each path position.</summary>
    Greedy = 0, // Select the best objective move at each path position.

    /// <summary>
    /// Build a GRASP-style restricted candidate list from probed move objectives and
    /// sample one eligible move uniformly.
    /// </summary>
    GreedyRandomizedAdaptive = 1 // Represent the greedy randomized adaptive case with this enum value.
} // Close the set of named values used by this enumeration.

/// <summary>
/// Orthogonal execution policies for path relinking. Truncation is represented by
/// <see cref="PathFraction"/> because the literature applies it to multiple directions.
/// </summary>
public readonly record struct PathRelinkingExecutionOptions( // Keep the supplied values together in the PathRelinkingExecutionOptions record.
    PathRelinkingDirectionStrategy Direction, // Receive the direction through the PathRelinkingDirectionStrategy contract.
    PathRelinkingMoveSelectionStrategy MoveSelection, // Receive the move selection through the PathRelinkingMoveSelectionStrategy contract.
    double PathFraction, // Receive the path fraction through the double contract.
    double GreedyRandomizedAlpha) // Receive the greedy randomized alpha through the double contract.
{ // Keep the implementation and owned state for PathRelinkingExecutionOptions within this type.
    /// <summary>Canonical v0.30.x behavior.</summary>
    public static PathRelinkingExecutionOptions CanonicalForward { get; } = // Expose the canonical forward through this member.
        new( // Assemble the target-typed result using the ordered inputs below.
            PathRelinkingDirectionStrategy.Forward, // Read the forward value for the enclosing constructor.
            PathRelinkingMoveSelectionStrategy.Greedy, // Read the greedy value for the enclosing constructor.
            PathFraction: 1.0, // Set the path fraction input explicitly for the target-typed constructor.
            GreedyRandomizedAlpha: 0.2); // Set the greedy randomized alpha input explicitly for the target-typed constructor.

    /// <summary>Whether this configuration is exactly the v0.30.x greedy forward policy.</summary>
    public bool IsCanonicalGreedyForward => // Expose the is canonical greedy forward through this member.
        Direction == PathRelinkingDirectionStrategy.Forward && // Resolve the value returned as the is canonical greedy forward.
        MoveSelection == PathRelinkingMoveSelectionStrategy.Greedy && // Require this check together with the preceding predicate.
        PathFraction == 1.0; // Expose the is canonical greedy forward through the property's declared accessors.

    /// <summary>Validates the execution policy.</summary>
    public void Validate() // Validates the execution policy.
    { // Check the preconditions handled by Validate.
        if (!Enum.IsDefined(Direction)) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(Direction)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (!Enum.IsDefined(MoveSelection)) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(MoveSelection)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(PathFraction) || // Reject the invalid input or state before the remaining operation can use it.
            PathFraction <= 0.0 || // Allow this condition as an alternative to the preceding predicate.
            PathFraction > 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(PathFraction)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(GreedyRandomizedAlpha) || // Reject the invalid input or state before the remaining operation can use it.
            GreedyRandomizedAlpha < 0.0 || // Allow this condition as an alternative to the preceding predicate.
            GreedyRandomizedAlpha > 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(GreedyRandomizedAlpha)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up PathRelinkingExecutionOptions.