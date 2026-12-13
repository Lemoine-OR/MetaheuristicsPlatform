using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.GeneticAlgorithm;

/// <summary>
/// Uniformly selects one parent from the best configured fraction of the population.
/// </summary>
public sealed class TruncationGeneticParentSelectionMethod<TSolution> :
    IGeneticParentSelectionMethod<TSolution>
{ // Keep the implementation and owned state for TruncationGeneticParentSelectionMethod within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="selectedFraction">Fraction of ranked candidates eligible for truncation selection.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public TruncationGeneticParentSelectionMethod( // Initializes the component with the supplied settings.
        double selectedFraction = 0.5) // Fraction of ranked candidates eligible for truncation selection.
    { // Establish the initial state of TruncationGeneticParentSelectionMethod.
        if (!double.IsFinite(selectedFraction) ||
            selectedFraction <= 0.0 ||
            selectedFraction > 1.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(selectedFraction));
        } // Keep the validation failure inside the guard condition.

        SelectedFraction = selectedFraction;
    } // Complete TruncationGeneticParentSelectionMethod construction after its initialization steps.

    /// <summary>Fraction of ranked candidates eligible for selection.</summary>
    public double SelectedFraction { get; } // Fraction of ranked candidates eligible for selection.

    /// <summary>Selects a parent from the current genetic population.</summary>
    /// <param name="population">Population from which candidates may be selected.</param>
    /// <param name="sense">Direction in which objective values are compared.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The selected parent.</returns>
    public int SelectParent( // Selects a parent from the current genetic population.
        IReadOnlyList<GeneticPopulationMember<TSolution>> population, // Population from which candidates may be selected.
        OptimizationSense sense, // Direction in which objective values are compared.
        IRandomSource random) // Run-owned random source available to the operation.
    {
        GeneticSelectionUtilities.ValidatePopulation(population, random);

        int[] ranked =
            GeneticSelectionUtilities.RankBestFirst(
                population,
                sense);

        int eligible =
            Math.Max(
                1,
                (int)Math.Ceiling(
                    population.Count * SelectedFraction));

        return ranked[random.NextInt32(eligible)];
    }
} // End the scope of the members that make up TruncationGeneticParentSelectionMethod.

/// <summary>
/// Linear rank selection with selective pressure in [1,2].
/// Rank zero is best and receives probability s/N.
/// </summary>
public sealed class LinearRankingGeneticParentSelectionMethod<TSolution> :
    IGeneticParentSelectionMethod<TSolution>
{ // Keep the implementation and owned state for LinearRankingGeneticParentSelectionMethod within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="selectivePressure">Ranking parameter controlling the bias toward higher-ranked candidates.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public LinearRankingGeneticParentSelectionMethod( // Initializes the component with the supplied settings.
        double selectivePressure = 1.5) // Ranking parameter controlling the bias toward higher-ranked candidates.
    { // Establish the initial state of LinearRankingGeneticParentSelectionMethod.
        if (!double.IsFinite(selectivePressure) ||
            selectivePressure < 1.0 ||
            selectivePressure > 2.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(selectivePressure));
        } // Keep the validation failure inside the guard condition.

        SelectivePressure = selectivePressure;
    } // Complete LinearRankingGeneticParentSelectionMethod construction after its initialization steps.

    /// <summary>Ranking parameter controlling the bias toward higher-ranked candidates.</summary>
    public double SelectivePressure { get; } // Ranking parameter controlling the bias toward higher-ranked candidates.

    /// <summary>Selects a parent from the current genetic population.</summary>
    /// <param name="population">Population from which candidates may be selected.</param>
    /// <param name="sense">Direction in which objective values are compared.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The selected parent.</returns>
    public int SelectParent( // Selects a parent from the current genetic population.
        IReadOnlyList<GeneticPopulationMember<TSolution>> population, // Population from which candidates may be selected.
        OptimizationSense sense, // Direction in which objective values are compared.
        IRandomSource random) // Run-owned random source available to the operation.
    {
        GeneticSelectionUtilities.ValidatePopulation(population, random);

        if (population.Count == 1)
            return 0;

        int[] ranked =
            GeneticSelectionUtilities.RankBestFirst(
                population,
                sense);

        double[] weights =
            new double[population.Count];

        for (int rank = 0;
             rank < weights.Length;
             rank++)
        { // Process the current item selected by the rank index.
            weights[rank] =
                SelectivePressure -
                (2.0 * (SelectivePressure - 1.0) * rank /
                 (weights.Length - 1));
        } // Finish the current indexed update before advancing rank.

        int rankedIndex =
            GeneticSelectionUtilities.SampleWeights(
                weights,
                random); // Continue sampling from the stream supplied by the caller.

        return ranked[rankedIndex];
    }
} // End the scope of the members that make up LinearRankingGeneticParentSelectionMethod.

/// <summary>
/// Exponential rank selection with weights exp(-decay * rank), rank zero being best.
/// </summary>
public sealed class ExponentialRankingGeneticParentSelectionMethod<TSolution> :
    IGeneticParentSelectionMethod<TSolution>
{ // Keep the implementation and owned state for ExponentialRankingGeneticParentSelectionMethod within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="decay">Decay factor used to downweight lower ranks.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public ExponentialRankingGeneticParentSelectionMethod( // Initializes the component with the supplied settings.
        double decay = 0.25) // Decay factor used to downweight lower ranks.
    { // Establish the initial state of ExponentialRankingGeneticParentSelectionMethod.
        if (!double.IsFinite(decay) || decay <= 0.0)
            throw new ArgumentOutOfRangeException(nameof(decay));

        Decay = decay;
    } // Complete ExponentialRankingGeneticParentSelectionMethod construction after its initialization steps.

    /// <summary>The decay factor applied across ranks when weighting parents.</summary>
    public double Decay { get; } // The decay factor applied across ranks when weighting parents.

    /// <summary>Selects a parent from the current genetic population.</summary>
    /// <param name="population">Population from which candidates may be selected.</param>
    /// <param name="sense">Direction in which objective values are compared.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The selected parent.</returns>
    public int SelectParent( // Selects a parent from the current genetic population.
        IReadOnlyList<GeneticPopulationMember<TSolution>> population, // Population from which candidates may be selected.
        OptimizationSense sense, // Direction in which objective values are compared.
        IRandomSource random) // Run-owned random source available to the operation.
    {
        GeneticSelectionUtilities.ValidatePopulation(population, random);

        int[] ranked =
            GeneticSelectionUtilities.RankBestFirst(
                population,
                sense);

        double[] weights =
            new double[population.Count];

        for (int rank = 0;
             rank < weights.Length;
             rank++)
        { // Process the current item selected by the rank index.
            weights[rank] =
                Math.Exp(-Decay * rank);
        } // Finish the current indexed update before advancing rank.

        int rankedIndex =
            GeneticSelectionUtilities.SampleWeights(
                weights,
                random); // Continue sampling from the stream supplied by the caller.

        return ranked[rankedIndex];
    }
} // End the scope of the members that make up ExponentialRankingGeneticParentSelectionMethod.

/// <summary>
/// Fitness-proportionate parent selection using explicit user-supplied non-negative weights.
/// Objective values are never silently assumed to already be valid roulette-wheel fitnesses.
/// </summary>
public sealed class ExplicitFitnessProportionateGeneticParentSelectionMethod<TSolution> :
    IGeneticParentSelectionMethod<TSolution>
{ // Keep the implementation and owned state for ExplicitFitnessProportionateGeneticParentSelectionMethod within this type.
    private readonly Func<GeneticPopulationMember<TSolution>,OptimizationSense,double> _weightSelector;

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="weightSelector">Function used to obtain a selection weight for a candidate.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public ExplicitFitnessProportionateGeneticParentSelectionMethod( // Initializes the component with the supplied settings.
        Func<GeneticPopulationMember<TSolution>,OptimizationSense,double> weightSelector) // Function used to obtain a selection weight for a candidate.
    { // Establish the initial state of ExplicitFitnessProportionateGeneticParentSelectionMethod.
        _weightSelector =
            weightSelector ??
            throw new ArgumentNullException(nameof(weightSelector));
    } // Complete ExplicitFitnessProportionateGeneticParentSelectionMethod construction after its initialization steps.

    /// <summary>Selects a parent from the current genetic population.</summary>
    /// <param name="population">Population from which candidates may be selected.</param>
    /// <param name="sense">Direction in which objective values are compared.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The selected parent.</returns>
    public int SelectParent( // Selects a parent from the current genetic population.
        IReadOnlyList<GeneticPopulationMember<TSolution>> population, // Population from which candidates may be selected.
        OptimizationSense sense, // Direction in which objective values are compared.
        IRandomSource random) // Run-owned random source available to the operation.
    {
        GeneticSelectionUtilities.ValidatePopulation(population, random);

        double[] weights =
            new double[population.Count];

        for (int index = 0;
             index < population.Count;
             index++)
        { // Process the current item selected by the index index.
            double weight =
                _weightSelector(
                    population[index],
                    sense);

            if (!double.IsFinite(weight) || weight < 0.0)
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Fitness-proportionate selection requires finite non-negative explicit weights.");
            } // Keep the validation failure inside the guard condition.

            weights[index] = weight;
        } // Finish the current indexed update before advancing index.

        return GeneticSelectionUtilities.SampleWeights(
            weights,
            random); // Continue sampling from the stream supplied by the caller.
    }
} // End the scope of the members that make up ExplicitFitnessProportionateGeneticParentSelectionMethod.

internal static class GeneticSelectionUtilities
{ // Keep the implementation and owned state for GeneticSelectionUtilities within this type.
    public static void ValidatePopulation<TSolution>(
        IReadOnlyList<GeneticPopulationMember<TSolution>> population,
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Check the preconditions handled by ValidatePopulation.
        ArgumentNullException.ThrowIfNull(population); // Require the current candidate set before selecting or updating members.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (population.Count == 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Parent selection requires a non-empty population.",
                nameof(population));
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.

    public static int[] RankBestFirst<TSolution>(
        IReadOnlyList<GeneticPopulationMember<TSolution>> population,
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    {
        int[] indices =
            Enumerable
                .Range(0, population.Count)
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        Array.Sort(
            indices,
            (left, right) =>
            {
                double leftObjective =
                    population[left].Objective;
                double rightObjective =
                    population[right].Objective;

                if (sense.IsBetter(leftObjective, rightObjective))
                    return -1;

                if (sense.IsBetter(rightObjective, leftObjective))
                    return 1;

                return left.CompareTo(right);
            });

        return indices;
    }

    public static int SampleWeights(
        IReadOnlyList<double> weights,
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Draw the values required by the sampling operation.
        double total = 0.0;

        for (int index = 0;
             index < weights.Count;
             index++)
        { // Process the current item selected by the index index.
            double weight = weights[index];

            if (!double.IsFinite(weight) || weight < 0.0)
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Selection weights must be finite and non-negative.");
            } // Keep the validation failure inside the guard condition.

            total += weight;
        } // Finish the current indexed update before advancing index.

        if (!double.IsFinite(total) || total <= 0.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "At least one strictly positive selection weight is required.");
        } // Keep the validation failure inside the guard condition.

        double threshold =
            random.NextDouble() * total;

        double cumulative = 0.0;
        int lastPositive = -1;

        for (int index = 0;
             index < weights.Count;
             index++)
        { // Process the current item selected by the index index.
            double weight = weights[index];

            if (weight > 0.0)
                lastPositive = index;

            cumulative += weight;

            if (threshold < cumulative)
                return index;
        } // Finish the current indexed update before advancing index.

        if (lastPositive >= 0)
            return lastPositive;

        throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
            "Weighted selection failed despite a positive total weight.");
    } // End the sampling operation with the resulting value or output slots.
} // End the scope of the members that make up GeneticSelectionUtilities.
