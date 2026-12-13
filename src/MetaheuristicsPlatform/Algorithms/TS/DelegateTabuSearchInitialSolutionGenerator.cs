using MetaheuristicsPlatform.Core;
using MetaheuristicsPlatform.Random;

namespace MetaheuristicsPlatform.Algorithms.TS;

public delegate TSolution TabuSearchInitialSolutionFactory<TSolution>(
    IOptimizationProblem<TSolution> problem,
    IRandomSource random);

public sealed class DelegateTabuSearchInitialSolutionGenerator<TSolution> :
    ITabuSearchInitialSolutionGenerator<TSolution>
{
    private readonly TabuSearchInitialSolutionFactory<TSolution> _factory;

    public DelegateTabuSearchInitialSolutionGenerator(
        TabuSearchInitialSolutionFactory<TSolution> factory)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
    }

    /// <summary>Produces the solution used to start the tabu trajectory.</summary>
    /// <param name="problem">Problem whose domain and objective define the search.</param>
    /// <param name="random">Run-owned source available for stochastic initialization.</param>
    /// <returns>The candidate used as the trajectory's starting point.</returns>
    public TSolution Create(
        IOptimizationProblem<TSolution> problem,
        IRandomSource random)
    {
        ArgumentNullException.ThrowIfNull(problem);
        ArgumentNullException.ThrowIfNull(random);
        return _factory(problem, random);
    }
}
