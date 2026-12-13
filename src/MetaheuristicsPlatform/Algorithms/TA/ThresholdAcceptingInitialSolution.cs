using MetaheuristicsPlatform.Core;
using MetaheuristicsPlatform.Random;

namespace MetaheuristicsPlatform.Algorithms.TA;

/// <summary>Creates the starting solution of a Threshold Accepting trajectory.</summary>
public interface IThresholdAcceptingInitialSolutionGenerator<TSolution>
{
    /// <summary>Produces a starting solution for the supplied problem.</summary>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The starting solution.</returns>
    TSolution Create(
        IOptimizationProblem<TSolution> problem,
        IRandomSource random);
}

/// <summary>Delegate-backed Threshold Accepting initial-solution generator.</summary>
public sealed class DelegateThresholdAcceptingInitialSolutionGenerator<TSolution> :
    IThresholdAcceptingInitialSolutionGenerator<TSolution>
{
    private readonly Func<
        IOptimizationProblem<TSolution>,
        IRandomSource,
        TSolution> _factory;

    /// <summary>Creates an adapter around a caller-supplied callback.</summary>
    /// <param name="factory">Callback or factory used to create the requested run component.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public DelegateThresholdAcceptingInitialSolutionGenerator(
        Func<
            IOptimizationProblem<TSolution>,
            IRandomSource,
            TSolution> factory)
    {
        _factory =
            factory ?? throw new ArgumentNullException(nameof(factory));
    }

    /// <summary>Produces a starting solution for the supplied problem.</summary>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The starting solution.</returns>
    public TSolution Create(
        IOptimizationProblem<TSolution> problem,
        IRandomSource random)
    {
        ArgumentNullException.ThrowIfNull(problem);
        ArgumentNullException.ThrowIfNull(random);

        return
            _factory(
                problem,
                random);
    }
}