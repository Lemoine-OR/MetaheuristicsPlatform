using MetaheuristicsPlatform.Algorithms.DE.Random;

namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive;

/// <summary>
/// SHADE 1.1 success-history parameter adaptation used by L-SHADE.
/// </summary>
/// <remarks>
/// Both successful CR and F values use improvement-weighted Lehmer means.
/// M_CR also supports the terminal value described in SHADE 1.1.
///
/// DOI: 10.1109/CEC.2014.6900380.
/// </remarks>
public sealed class LShadeParameterAdaptationPolicy :
    IDeParameterAdaptationPolicy
{
    private readonly LShadeSuccessHistoryMemory _memory;

    /// <summary>Creates the policy with the supplied configuration.</summary>
    /// <param name="memorySize">Number of entries in the adaptation memory.</param>
    /// <param name="initialMemoryValue">Value assigned to the adaptation memory before any feedback.</param>
    /// <param name="distributionScale">Scale of the sampling distribution used by the policy.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public LShadeParameterAdaptationPolicy( // Creates the policy with the supplied configuration.
        int memorySize = 6, // Number of entries in the adaptation memory.
        double initialMemoryValue = 0.5, // Value assigned to the adaptation memory before any feedback.
        double distributionScale = 0.1) // Scale of the sampling distribution used by the policy.
    { // Establish the initial state of LShadeParameterAdaptationPolicy.
        if (!double.IsFinite(distributionScale) ||
            distributionScale <= 0.0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(distributionScale));
        }

        _memory =
            new LShadeSuccessHistoryMemory(
                memorySize,
                initialMemoryValue);

        DistributionScale =
            distributionScale;
    } // Complete LShadeParameterAdaptationPolicy construction after its initialization steps.

    /// <summary>Gets the stable identifier of the adaptation policy.</summary>
    public string Id =>
        "lshade-success-history-2014";

    /// <summary>Gets the adaptation strategy category.</summary>
    public DeParameterAdaptationKind Kind =>
        DeParameterAdaptationKind.SuccessHistory;

    /// <summary>Number of entries in the adaptation memory.</summary>
    public int MemorySize =>
        _memory.Capacity;

    /// <summary>Current index in the adaptation memory.</summary>
    public int MemoryPosition =>
        _memory.Position;

    /// <summary>Scale of the configured sampling distribution.</summary>
    public double DistributionScale { get; } // Scale of the configured sampling distribution.

    /// <summary>The success-history memory used to sample control parameters.</summary>
    public LShadeSuccessHistoryMemory Memory =>
        _memory;

    /// <summary>Initializes adaptation for a new run.</summary>
    /// <param name="buffers">Workspace for target-specific control parameters.</param>
    /// <param name="activePopulationSize">Number of active targets when the run starts.</param>
    public void Initialize( // Initializes adaptation for a new run.
        DeParameterBuffers buffers, // Workspace for target-specific control parameters.
        int activePopulationSize) // Number of active targets when the run starts.
    {
        ArgumentNullException.ThrowIfNull(buffers);

        ValidateActivePopulation(
            buffers,
            activePopulationSize);

        var initial =
            new DeControlParameters(
                _memory.GetDifferentialWeight(0),
                _memory.GetCrossoverProbability(0));

        for (int target = 0;
             target < activePopulationSize;
             target++)
        {
            buffers.SetParent(
                target,
                in initial);

            buffers.SetTrial(
                target,
                in initial);
        }
    }

    /// <summary>Prepares control parameters for the active targets of the upcoming generation.</summary>
    /// <param name="context">Generation state used by the adaptation policy.</param>
    /// <param name="buffers">Workspace receiving the control parameters.</param>
    /// <param name="randomStreams">Target-owned random streams available to the policy.</param>
    public void PrepareGeneration( // Prepares control parameters for the active targets of the upcoming generation.
        in DeGenerationAdaptationContext context, // Generation state used by the adaptation policy.
        DeParameterBuffers buffers, // Workspace receiving the control parameters.
        DeTargetRandomStreams randomStreams) // Target-owned random streams available to the policy.
    {
        ArgumentNullException.ThrowIfNull(buffers);
        ArgumentNullException.ThrowIfNull(randomStreams);

        ValidateActivePopulation(
            buffers,
            context.ActivePopulationSize);

        for (int target = 0;
             target < context.ActivePopulationSize;
             target++)
        {
            var random =
                randomStreams.Get(target);

            int memoryIndex =
                random.NextInt32(
                    _memory.Capacity);

            double cr;

            if (_memory.IsCrossoverTerminal(
                    memoryIndex))
            {
                cr = 0.0;
            }
            else
            { // Handle the complementary case after the preceding condition failed.
                cr =
                    Math.Clamp(
                        DeRandomDistributions.SampleNormal(
                            random,
                            _memory.GetCrossoverProbability(
                                memoryIndex),
                            DistributionScale),
                        0.0,
                        1.0);
            }

            double f;

            do
            {
                f =
                    DeRandomDistributions.SampleCauchy(
                        random,
                        _memory.GetDifferentialWeight(
                            memoryIndex),
                        DistributionScale);
            }
            while (f <= 0.0 ||
                   double.IsNaN(f));

            if (f > 1.0 ||
                double.IsPositiveInfinity(f))
            {
                f = 1.0;
            }

            var trial =
                new DeControlParameters(
                    f,
                    cr);

            buffers.SetTrial(
                target,
                in trial);
        }
    }

    /// <summary>Consumes selection feedback after a generation finishes.</summary>
    /// <param name="context">State of the completed generation.</param>
    /// <param name="buffers">Control-parameter workspace associated with this run.</param>
    /// <param name="feedback">Selection feedback for the processed targets.</param>
    public void CompleteGeneration( // Consumes selection feedback after a generation finishes.
        in DeGenerationAdaptationContext context, // State of the completed generation.
        DeParameterBuffers buffers, // Control-parameter workspace associated with this run.
        ReadOnlySpan<DeSelectionFeedback> feedback) // Selection feedback for the processed targets.
    {
        ArgumentNullException.ThrowIfNull(buffers);

        ValidateActivePopulation(
            buffers,
            context.ActivePopulationSize);

        if (feedback.Length <
            context.ActivePopulationSize)
        {
            throw new ArgumentException(
                "Feedback must cover the active population.",
                nameof(feedback));
        }

        int successCount = 0;
        double totalImprovement = 0.0;
        double maximumSuccessfulCr = 0.0;

        for (int target = 0;
             target < context.ActivePopulationSize;
             target++)
        {
            ref readonly DeSelectionFeedback item =
                ref feedback[target];

            if (item.TargetIndex != target)
            {
                throw new ArgumentException(
                    "Selection feedback must be ordered by target index.",
                    nameof(feedback));
            }

            if (!item.Accepted)
            {
                continue;
            }

            if (!double.IsFinite(item.Improvement) ||
                item.Improvement <= 0.0)
            {
                throw new ArgumentException(
                    "Strict successful trials require positive finite improvement.",
                    nameof(feedback));
            }

            DeControlParameters successful =
                buffers.GetTrial(
                    target);

            totalImprovement +=
                item.Improvement;

            maximumSuccessfulCr =
                Math.Max(
                    maximumSuccessfulCr,
                    successful.CrossoverProbability);

            successCount++;
        }

        if (successCount == 0)
        {
            return;
        }

        if (_memory.IsCrossoverTerminal(
                _memory.Position) ||
            maximumSuccessfulCr == 0.0)
        {
            _memory.UpdateTerminalCrossover();
            return;
        }

        double weightedCrSquared = 0.0;
        double weightedCr = 0.0;
        double weightedFSquared = 0.0;
        double weightedF = 0.0;

        for (int target = 0;
             target < context.ActivePopulationSize;
             target++)
        {
            ref readonly DeSelectionFeedback item =
                ref feedback[target];

            if (!item.Accepted)
            {
                continue;
            }

            double weight =
                item.Improvement /
                totalImprovement;

            DeControlParameters successful =
                buffers.GetTrial(
                    target);

            double cr =
                successful.CrossoverProbability;

            double f =
                successful.DifferentialWeight;

            weightedCrSquared +=
                weight * cr * cr;

            weightedCr +=
                weight * cr;

            weightedFSquared +=
                weight * f * f;

            weightedF +=
                weight * f;
        }

        double weightedLehmerCr =
            weightedCrSquared /
            weightedCr;

        double weightedLehmerF =
            weightedFSquared /
            weightedF;

        _memory.Update(
            Math.Clamp(
                weightedLehmerCr,
                double.Epsilon,
                1.0),
            Math.Clamp(
                weightedLehmerF,
                double.Epsilon,
                1.0));
    }

    private static void ValidateActivePopulation(
        DeParameterBuffers buffers,
        int activePopulationSize)
    { // Check the preconditions handled by ValidateActivePopulation.
        if (activePopulationSize <= 0 ||
            activePopulationSize > buffers.Capacity)
        {
            throw new ArgumentOutOfRangeException(
                nameof(activePopulationSize));
        }
    } // Return normally once the applicable validation checks have passed.
}