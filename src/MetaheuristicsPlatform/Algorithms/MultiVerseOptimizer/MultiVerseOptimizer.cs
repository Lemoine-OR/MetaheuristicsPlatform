using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.MultiVerseOptimizer; // Keep the following types in the MetaheuristicsPlatform.Algorithms.MultiVerseOptimizer namespace.

/// <summary>Implements Multi-Verse Optimizer for the platform.</summary>
/// <remarks>Catalog applicability: Non-negative-cost bounded continuous minimization using white-hole exchange and best-universe wormholes</remarks>
public sealed class MultiVerseOptimizer : IMetaheuristic<double[], MultiVerseOptimizerParameters> // Provide the IMetaheuristic<double[], MultiVerseOptimizerParameters> contract through MultiVerseOptimizer.
{ // Keep the implementation and owned state for MultiVerseOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; }=new(){Id=MetaheuristicAlgorithmIds.MultiVerseOptimizer,Name="Multi-Verse Optimizer",Acronym="MVO",SolutionModel=MetaheuristicSolutionModel.Population,Families=MetaheuristicFamily.Other,Mechanisms=MetaheuristicMechanism.Adaptive,SearchSpaces=SearchSpaceKind.Continuous,IsStochastic=true,References=[MultiVerseOptimizerReferences.MirjaliliMirjaliliHatamlou2016]}; // Expose the metadata used to identify the optimizer in catalog and run results.
    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public MultiVerseOptimizerParameters CreateDefaultParameters()=>new(); // Expose the default configuration separately from the active run.
    /// <summary>Runs this optimizer against the supplied problem using the configured search and stopping policies.</summary>
    /// <param name="problem">Problem that supplies the objective and its optimization direction.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="solutionCloner">Cloner used to capture independent solution snapshots.</param>
    /// <param name="stoppingCriterion">Criterion evaluated at the checkpoints defined by the implementation.</param>
    /// <param name="options">Optional run-wide settings such as the random seed.</param>
    /// <param name="callback">Optional observer of the optimization lifecycle.</param>
    /// <param name="cancellationToken">Token the run can observe when cancellation is requested.</param>
    /// <returns>The optimization result, including the best solution tracked by the run.</returns>
    public OptimizationResult<double[]> Optimize(IOptimizationProblem<double[]> problem,MultiVerseOptimizerParameters parameters,ISolutionCloner<double[]> solutionCloner,IStoppingCriterion stoppingCriterion,OptimizationOptions? options=null,IOptimizationCallback<double[]>? callback=null,CancellationToken cancellationToken=default) // Start the platform lifecycle with the problem and policies chosen by the caller.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(problem);ArgumentNullException.ThrowIfNull(parameters);ArgumentNullException.ThrowIfNull(solutionCloner);ArgumentNullException.ThrowIfNull(stoppingCriterion);parameters.Validate(); // Apply the ThrowIfNull guard before using the current inputs.
        if(problem.Sense != OptimizationSense.Minimize)throw new NotSupportedException("Canonical MVO preserves the original minimization-oriented inflation-rate roulette and requires minimization."); // Reject the invalid input or state before the remaining operation can use it.
        if(problem is not ISpanContinuousOptimizationProblem continuousProblem)throw new NotSupportedException("MVO requires ISpanContinuousOptimizationProblem."); // Reject the invalid input or state before the remaining operation can use it.
        IBoundedContinuousSearchSpace searchSpace=continuousProblem.SearchSpace;int d=searchSpace.Dimension;if(d<=0)throw new InvalidOperationException("MVO requires a positive dimension."); // Keep the search space local to the operation that uses it below.
        int n=parameters.PopulationSize;double[][] u=CreatePopulation(n,d);double[] f=new double[n];var context=new OptimizationContext<double[]>(Descriptor,problem,solutionCloner,stoppingCriterion,options,callback,cancellationToken);var state=new MultiVerseOptimizerState(0,MultiVerseOptimizerPhase.Initialization,parameters.WormholeExistenceProbabilityMinimum,1.0,null);context.Start(state); // Keep the n local to the operation that uses it below.
        for(int i=0;i<n;i++){searchSpace.Sample(context.Random,u[i]);f[i]=context.Evaluate(u[i],state);RequireNonNegative(f[i]);var stop=context.EvaluateStopping(state);if(stop.ShouldStop)return context.Complete(stop,state);} // Process the indexed range using i to select the current entry.
        double[] best=new double[d]; // Allocate storage for the best solution retained so far before filling its entries.
        for(int iteration=1;iteration<=parameters.MaximumIterations;iteration++) // Index this pass using the configured iteration limit as its boundary.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested();int[] order=Enumerable.Range(0,n).OrderBy(i=>f[i]).ToArray();Array.Copy(u[order[0]],best,d);double bestFitness=f[order[0]]; // Observe cancellation before doing more work at this point.
            double norm=Math.Sqrt(order.Sum(i=>f[i]*f[i]));double[] ni=new double[n];if(norm>0.0)for(int rank=0;rank<n;rank++)ni[rank]=f[order[rank]]/norm; // Keep the norm local to the operation that uses it below.
            double wep=parameters.WormholeExistenceProbabilityMinimum+(double)iteration/parameters.MaximumIterations*(parameters.WormholeExistenceProbabilityMaximum-parameters.WormholeExistenceProbabilityMinimum);double tdr=1.0-Math.Pow((double)iteration/parameters.MaximumIterations,1.0/parameters.ExploitationAccuracy); // Keep the wep local to the operation that uses it below.
            double[][] next=CreatePopulation(n,d);Array.Copy(best,next[0],d);ReadOnlySpan<double> lo=searchSpace.LowerBounds,hi=searchSpace.UpperBounds; // Keep the next local to the operation that uses it below.
            for(int rank=1;rank<n;rank++) // Process the indexed range using rank to select the current entry.
            { // Process the current item selected by the rank index.
                int sourceIndex=order[rank];Array.Copy(u[sourceIndex],next[rank],d); // Record the source index for later lookup or update.
                for(int j=0;j<d;j++) // Process the indexed range using j to select the current entry.
                { // Process the current item selected by the j index.
                    if(context.Random.NextDouble()<ni[rank]){int donorRank=OriginalRoulette(ni,context.Random);next[rank][j]=u[order[donorRank]][j];} // Enter this case when the value reaches the lower side of the comparison boundary.
                    if(context.Random.NextDouble()<wep){double step=tdr*((hi[j]-lo[j])*context.Random.NextDouble()+lo[j]);next[rank][j]=context.Random.NextDouble()<0.5?best[j]+step:best[j]-step;} // Enter this case when the value reaches the lower side of the comparison boundary.
                } // Finish the current indexed update before advancing j.
                searchSpace.Clamp(next[rank]); // Perform the clamp operation before continuing with this path.
            } // Finish the current indexed update before advancing rank.
            state=new MultiVerseOptimizerState(iteration-1,MultiVerseOptimizerPhase.WhiteHoleAndWormhole,wep,tdr,bestFitness); // Update the current algorithm state for the current search step.
            for(int rank=0;rank<n;rank++){u[rank]=next[rank];f[rank]=context.Evaluate(u[rank],state);RequireNonNegative(f[rank]);var stop=context.EvaluateStopping(state);if(stop.ShouldStop)return context.Complete(stop,state);} // Process the indexed range using rank to select the current entry.
            int bi=BestIndex(f);state=new MultiVerseOptimizerState(iteration,MultiVerseOptimizerPhase.CompletedIteration,wep,tdr,f[bi]);context.CompleteIteration(state.BestInflationRate,state);var itStop=context.EvaluateStopping(state);if(itStop.ShouldStop)return context.Complete(itStop,state); // Keep the bi local to the operation that uses it below.
        } // Finish the current indexed update before advancing iteration.
        return context.Complete(StoppingDecision.Stop("MaximumMVOIterations","The configured MVO iteration limit was reached."),state); // Finalize optimization through the shared context so its accounting is retained.
    } // End the run after its result or stopping path has been resolved.
    private static int OriginalRoulette(double[] normalizedRates,IRandomSource random){double total=0;for(int i=0;i<normalizedRates.Length;i++)total-=normalizedRates[i];if(total==0.0)return 0;double p=random.NextDouble()*total,c=0;for(int i=0;i<normalizedRates.Length;i++){c-=normalizedRates[i];if(c>p)return i;}return 0;} // Keep this compact implementation of OriginalRoulette within its method scope.
    private static int BestIndex(ReadOnlySpan<double> f){int b=0;for(int i=1;i<f.Length;i++)if(f[i]<f[b])b=i;return b;} // Locate the candidate with the best score under the requested objective direction.
    private static double[][] CreatePopulation(int n,int d){var x=new double[n][];for(int i=0;i<n;i++)x[i]=new double[d];return x;} // Construct the population consumed by the caller.
    private static void RequireNonNegative(double v){if(!double.IsFinite(v)||v<0.0)throw new InvalidOperationException("Canonical MVO requires finite non-negative inflation rates.");} // Keep this compact implementation of RequireNonNegative within its method scope.
} // End the scope of the members that make up MultiVerseOptimizer.
