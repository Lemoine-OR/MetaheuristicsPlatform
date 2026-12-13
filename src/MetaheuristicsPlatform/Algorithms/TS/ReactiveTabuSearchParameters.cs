using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.TS; // Keep tabu search policies and trajectory implementations in the same family.

/// <summary>
/// Parameters for the Battiti-Tecchiolli Reactive Tabu Search implementation.
/// </summary>
public sealed class ReactiveTabuSearchParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through ReactiveTabuSearchParameters.
{ // Keep the implementation and owned state for ReactiveTabuSearchParameters within this type.
    /// <summary>Gets the configured initial tabu tenure for the search.</summary>
    /// <remarks>The property initializer supplies <c>1</c>.</remarks>
    public int InitialTabuTenure { get; init; } = 1; // Gets the configured initial tabu tenure for the search.
    /// <summary>Lower bound of the configured tabu tenure.</summary>
    public int MinimumTabuTenure { get; init; } = 1; // Lower bound of the configured tabu tenure.
    /// <summary>Upper bound of the configured tabu tenure.</summary>
    public int MaximumTabuTenure { get; init; } = 128; // Upper bound of the configured tabu tenure.

    /// <summary>Gets the configured tenure increase factor for the search.</summary>
    /// <remarks>The property initializer supplies <c>1.3</c>.</remarks>
    public double TenureIncreaseFactor { get; init; } = 1.3; // Gets the configured tenure increase factor for the search.
    /// <summary>Gets the configured tenure decrease factor for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.9</c>.</remarks>
    public double TenureDecreaseFactor { get; init; } = 0.9; // Gets the configured tenure decrease factor for the search.
    /// <summary>Gets the configured tenure decrease after iterations without repetition for the search.</summary>
    /// <remarks>The property initializer supplies <c>100</c>.</remarks>
    public int TenureDecreaseAfterIterationsWithoutRepetition { get; init; } = 100; // Gets the configured tenure decrease after iterations without repetition for the search.

    /// <summary>Gets the configured cycle length moving average alpha for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.1</c>.</remarks>
    public double CycleLengthMovingAverageAlpha { get; init; } = 0.1; // Gets the configured cycle length moving average alpha for the search.
    /// <summary>Gets the configured diversification repetition threshold for the search.</summary>
    /// <remarks>The property initializer supplies <c>3</c>.</remarks>
    public int DiversificationRepetitionThreshold { get; init; } = 3; // Gets the configured diversification repetition threshold for the search.
    /// <summary>Gets the configured diversification cycle multiplier for the search.</summary>
    /// <remarks>The property initializer supplies <c>1.0</c>.</remarks>
    public double DiversificationCycleMultiplier { get; init; } = 1.0; // Gets the configured diversification cycle multiplier for the search.
    /// <summary>Gets the configured maximum diversification moves for the search.</summary>
    /// <remarks>The property initializer supplies <c>10_000</c>.</remarks>
    public int MaximumDiversificationMoves { get; init; } = 10_000; // Gets the configured maximum diversification moves for the search.

    /// <summary>
    /// Linear penalty applied to long-term candidate-attribute frequency.
    /// Zero preserves pure objective ranking.
    /// </summary>
    public double FrequencyPenaltyWeight { get; init; } // Expose the frequency penalty weight through this member.

    /// <summary>
    /// Optional elite restart after this many iterations without a new global best.
    /// Zero disables this generic intensification mechanism.
    /// </summary>
    public int IntensificationAfterIterationsWithoutImprovement { get; init; } // Expose the intensification after iterations without improvement through this member.

    /// <summary>Selects the default aspiration policy when a custom one is absent.</summary>
    public TabuAspirationCriterionKind AspirationCriterionKind { get; init; } = // Expose the aspiration criterion kind through this member.
        TabuAspirationCriterionKind.BestSoFar; // Expose the aspiration criterion kind through the property's declared accessors.

    /// <summary>Optional aspiration policy supplied by the caller.</summary>
    public ITabuAspirationCriterion? CustomAspirationCriterion { get; init; } // Optional aspiration policy supplied by the caller.

    /// <summary>An optional override for the reactive tenure policy.</summary>
    public IReactiveTabuTenurePolicy? CustomReactiveTenurePolicy { get; init; } // An optional override for the reactive tenure policy.

    /// <summary>Initial storage capacity requested for the search memory.</summary>
    public int MemoryInitialCapacity { get; init; } = 256; // Initial storage capacity requested for the search memory.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (MinimumTabuTenure <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(MinimumTabuTenure)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (MaximumTabuTenure < MinimumTabuTenure) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(MaximumTabuTenure)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (InitialTabuTenure < MinimumTabuTenure || // Reject the invalid input or state before the remaining operation can use it.
            InitialTabuTenure > MaximumTabuTenure) // Allow this final alternative to satisfy the branch condition.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(InitialTabuTenure)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(TenureIncreaseFactor) || // Reject the invalid input or state before the remaining operation can use it.
            TenureIncreaseFactor <= 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(TenureIncreaseFactor)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(TenureDecreaseFactor) || // Reject the invalid input or state before the remaining operation can use it.
            TenureDecreaseFactor <= 0.0 || // Allow this condition as an alternative to the preceding predicate.
            TenureDecreaseFactor >= 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(TenureDecreaseFactor)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.

        if (TenureDecreaseAfterIterationsWithoutRepetition <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(TenureDecreaseAfterIterationsWithoutRepetition)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(CycleLengthMovingAverageAlpha) || // Reject the invalid input or state before the remaining operation can use it.
            CycleLengthMovingAverageAlpha <= 0.0 || // Allow this condition as an alternative to the preceding predicate.
            CycleLengthMovingAverageAlpha > 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(CycleLengthMovingAverageAlpha)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (DiversificationRepetitionThreshold <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(DiversificationRepetitionThreshold)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(DiversificationCycleMultiplier) || // Reject the invalid input or state before the remaining operation can use it.
            DiversificationCycleMultiplier <= 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(DiversificationCycleMultiplier)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (MaximumDiversificationMoves <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MaximumDiversificationMoves)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(FrequencyPenaltyWeight) || // Reject the invalid input or state before the remaining operation can use it.
            FrequencyPenaltyWeight < 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(FrequencyPenaltyWeight)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.

        if (IntensificationAfterIterationsWithoutImprovement < 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(IntensificationAfterIterationsWithoutImprovement)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (MemoryInitialCapacity < 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(MemoryInitialCapacity)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (!Enum.IsDefined(AspirationCriterionKind)) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(AspirationCriterionKind)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.

    /// <summary>Resolves the tenure policy used to react to repeated configurations.</summary>
    /// <returns>The selected reactive tenure policy.</returns>
    public IReactiveTabuTenurePolicy CreateReactiveTenurePolicy() => // Resolves the tenure policy used to react to repeated configurations.
        CustomReactiveTenurePolicy ?? // Produce the result of CreateReactiveTenurePolicy from this expression.
        new ReactiveTabuTenurePolicy( // Supply the fallback when the preferred value is unavailable.
            InitialTabuTenure, // Supply InitialTabuTenure as input 1 to ReactiveTabuTenurePolicy.
            MinimumTabuTenure, // Supply MinimumTabuTenure as input 2 to ReactiveTabuTenurePolicy.
            MaximumTabuTenure, // Supply MaximumTabuTenure as input 3 to ReactiveTabuTenurePolicy.
            TenureIncreaseFactor, // Supply TenureIncreaseFactor as input 4 to ReactiveTabuTenurePolicy.
            TenureDecreaseFactor, // Supply TenureDecreaseFactor as input 5 to ReactiveTabuTenurePolicy.
            TenureDecreaseAfterIterationsWithoutRepetition, // Supply TenureDecreaseAfterIterationsWithoutRepetition as input 6 to ReactiveTabuTenurePolicy.
            CycleLengthMovingAverageAlpha, // Supply CycleLengthMovingAverageAlpha as input 7 to ReactiveTabuTenurePolicy.
            DiversificationRepetitionThreshold, // Supply DiversificationRepetitionThreshold as input 8 to ReactiveTabuTenurePolicy.
            DiversificationCycleMultiplier, // Supply DiversificationCycleMultiplier as input 9 to ReactiveTabuTenurePolicy.
            MaximumDiversificationMoves); // Supply MaximumDiversificationMoves as input 10 to ReactiveTabuTenurePolicy.

    /// <summary>Resolves the condition under which a tabu move can be admitted.</summary>
    /// <returns>The aspiration criterion for the search.</returns>
    public ITabuAspirationCriterion CreateAspirationCriterion() => // Resolves the condition under which a tabu move can be admitted.
        CustomAspirationCriterion ?? // Produce the result of CreateAspirationCriterion from this expression.
        (AspirationCriterionKind switch // Supply the fallback when the preferred value is unavailable.
        { // Choose an outcome according to the incoming mode or category.
            TabuAspirationCriterionKind.BestSoFar => // Resolve the result for this explicit selection case.
                new BestSoFarAspirationCriterion(), // Select the case or result associated with the current selector value.
            TabuAspirationCriterionKind.None => // Resolve the result for this explicit selection case.
                new NoTabuAspirationCriterion(), // Select the case or result associated with the current selector value.
            _ => throw new ArgumentOutOfRangeException( // Use this fallback for modes that have no more specific branch.
                nameof(AspirationCriterionKind)) // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        }); // Expose the result of create aspiration criterion through the ITabuAspirationCriterion contract.
} // End the scope of the members that make up ReactiveTabuSearchParameters.
