using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.Neighborhood; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Neighborhood namespace.

/// <summary>Parameters for canonical Guided Local Search.</summary>
public sealed class GuidedLocalSearchParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through GuidedLocalSearchParameters.
{ // Keep the implementation and owned state for GuidedLocalSearchParameters within this type.
    /// <summary>
    /// Penalty weight lambda in the augmented objective.
    /// For maximization the implementation subtracts the penalty term so that
    /// penalized features remain unattractive under the common optimization sense.
    /// </summary>
    public double PenaltyWeight { get; init; } = 1.0; // Expose the penalty weight through this member.

    /// <summary>Maximum number of canonical feature-penalty updates.</summary>
    public int MaximumPenaltyUpdates { get; init; } = 100; // Maximum number of canonical feature-penalty updates.

    /// <summary>
    /// Safety cap on accepted augmented-objective moves between two penalty updates.
    /// </summary>
    public int MaximumAcceptedMovesPerPenaltyPhase { get; init; } = int.MaxValue; // Expose the maximum accepted moves per penalty phase through this member.

    /// <summary>First- or best-improvement selection under the augmented objective.</summary>
    public LocalSearchSelectionPolicy SelectionPolicy { get; init; } = // Expose the selection policy through this member.
        LocalSearchSelectionPolicy.BestImprovement; // Expose the selection policy through the property's declared accessors.

    /// <inheritdoc />
    public void Validate() // Check the supplied state or options before letting downstream operations use them.
    { // Check the preconditions handled by Validate.
        if (!double.IsFinite(PenaltyWeight) || PenaltyWeight <= 0.0) // Reject the invalid input or state before the remaining operation can use it.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(PenaltyWeight)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.

        if (MaximumPenaltyUpdates <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(MaximumPenaltyUpdates)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (MaximumAcceptedMovesPerPenaltyPhase <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MaximumAcceptedMovesPerPenaltyPhase)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (!Enum.IsDefined(SelectionPolicy)) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(SelectionPolicy)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up GuidedLocalSearchParameters.
