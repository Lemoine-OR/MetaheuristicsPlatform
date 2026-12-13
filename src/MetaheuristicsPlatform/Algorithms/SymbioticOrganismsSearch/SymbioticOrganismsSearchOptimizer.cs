using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.SymbioticOrganismsSearch; // Keep the following types in the MetaheuristicsPlatform.Algorithms.SymbioticOrganismsSearch namespace.

/// <summary>Implements Symbiotic Organisms Search for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous derivative-free optimization with parameter-free mutualism, commensalism and parasitism phases</remarks>
public sealed class SymbioticOrganismsSearchOptimizer : IMetaheuristic<double[], SymbioticOrganismsSearchParameters> // Provide the IMetaheuristic<double[], SymbioticOrganismsSearchParameters> contract through SymbioticOrganismsSearchOptimizer.
{ // Keep the implementation and owned state for SymbioticOrganismsSearchOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id=MetaheuristicAlgorithmIds.SymbioticOrganismsSearch, Name="Symbiotic Organisms Search", Acronym="SOS", // Set the id for later work on this path.
        SolutionModel=MetaheuristicSolutionModel.Population, Families=MetaheuristicFamily.SwarmIntelligence, // Set the constructed object's solution model before using it.
        Mechanisms=MetaheuristicMechanism.Swarm, SearchSpaces=SearchSpaceKind.Continuous, IsStochastic=true, // Set the constructed object's mechanisms before using it.
        References=[SymbioticOrganismsSearchReferences.ChengPrayogo2014] // Set the constructed object's references before using it.
    }; // Complete the initialized value before exposing it to subsequent work.
    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public SymbioticOrganismsSearchParameters CreateDefaultParameters()=>new(); // Expose the default configuration separately from the active run.
    /// <summary>Runs this optimizer against the supplied problem using the configured search and stopping policies.</summary>
    /// <param name="problem">Problem that supplies the objective and its optimization direction.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="solutionCloner">Cloner used to capture independent solution snapshots.</param>
    /// <param name="stoppingCriterion">Criterion evaluated at the checkpoints defined by the implementation.</param>
    /// <param name="options">Optional run-wide settings such as the random seed.</param>
    /// <param name="callback">Optional observer of the optimization lifecycle.</param>
    /// <param name="cancellationToken">Token the run can observe when cancellation is requested.</param>
    /// <returns>The optimization result, including the best solution tracked by the run.</returns>
    public OptimizationResult<double[]> Optimize(IOptimizationProblem<double[]> problem, SymbioticOrganismsSearchParameters parameters, ISolutionCloner<double[]> solutionCloner, IStoppingCriterion stoppingCriterion, OptimizationOptions? options=null, IOptimizationCallback<double[]>? callback=null, CancellationToken cancellationToken=default) // Start the platform lifecycle with the problem and policies chosen by the caller.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(problem);ArgumentNullException.ThrowIfNull(parameters);ArgumentNullException.ThrowIfNull(solutionCloner);ArgumentNullException.ThrowIfNull(stoppingCriterion);parameters.Validate(); // Apply the ThrowIfNull guard before using the current inputs.
        if(problem is not ISpanContinuousOptimizationProblem continuousProblem)throw new NotSupportedException("SOS requires ISpanContinuousOptimizationProblem."); // Reject the invalid input or state before the remaining operation can use it.
        IBoundedContinuousSearchSpace searchSpace=continuousProblem.SearchSpace; int d=searchSpace.Dimension;if(d<=0)throw new InvalidOperationException("SOS requires a positive dimension."); // Keep the search space local to the operation that uses it below.
        int n=parameters.PopulationSize; double[][] x=CreatePopulation(n,d); double[] f=new double[n]; double[] best=new double[d], oldI=new double[d], oldJ=new double[d], ci=new double[d], cj=new double[d], parasite=new double[d]; // Keep the n local to the operation that uses it below.
        var context=new OptimizationContext<double[]>(Descriptor,problem,solutionCloner,stoppingCriterion,options,callback,cancellationToken); var state=new SymbioticOrganismsSearchState(0,SymbioticOrganismsSearchPhase.Initialization,-1,null);context.Start(state); // Keep the context local to the operation that uses it below.
        for(int i=0;i<n;i++){searchSpace.Sample(context.Random,x[i]);f[i]=context.Evaluate(x[i],state);RequireFinite(f[i]);var stop=context.EvaluateStopping(state);if(stop.ShouldStop)return context.Complete(stop,state);} // Process the indexed range using i to select the current entry.
        for(int iteration=1;iteration<=parameters.MaximumIterations;iteration++) // Index this pass using the configured iteration limit as its boundary.
        { // Process the current item selected by the iteration index.
            for(int i=0;i<n;i++) // Process the indexed range using i to select the current entry.
            { // Process the current item selected by the i index.
                cancellationToken.ThrowIfCancellationRequested(); int bi=BestIndex(f,problem.Sense);Array.Copy(x[bi],best,d); // Observe cancellation before doing more work at this point.
                int j=OtherIndex(i,n,context.Random.NextInt32(n-1));Array.Copy(x[i],oldI,d);Array.Copy(x[j],oldJ,d);int bf1=1+context.Random.NextInt32(2),bf2=1+context.Random.NextInt32(2); // Keep the j local to the operation that uses it below.
                for(int k=0;k<d;k++){double mv=0.5*(oldI[k]+oldJ[k]);ci[k]=oldI[k]+context.Random.NextDouble()*(best[k]-mv*bf1);cj[k]=oldJ[k]+context.Random.NextDouble()*(best[k]-mv*bf2);} searchSpace.Clamp(ci);searchSpace.Clamp(cj); // Process the indexed range using k to select the current entry.
                state=new SymbioticOrganismsSearchState(iteration-1,SymbioticOrganismsSearchPhase.Mutualism,i,f[bi]); double fi=context.Evaluate(ci,state),fj=context.Evaluate(cj,state);RequireFinite(fi);RequireFinite(fj);if(problem.Sense.IsBetter(fi,f[i])){Array.Copy(ci,x[i],d);f[i]=fi;}if(problem.Sense.IsBetter(fj,f[j])){Array.Copy(cj,x[j],d);f[j]=fj;} var stop=context.EvaluateStopping(state);if(stop.ShouldStop)return context.Complete(stop,state); // Update the current algorithm state for the current search step.
                bi=BestIndex(f,problem.Sense);Array.Copy(x[bi],best,d);j=OtherIndex(i,n,context.Random.NextInt32(n-1));for(int k=0;k<d;k++)ci[k]=x[i][k]+(2.0*context.Random.NextDouble()-1.0)*(best[k]-x[j][k]);searchSpace.Clamp(ci);state=new SymbioticOrganismsSearchState(iteration-1,SymbioticOrganismsSearchPhase.Commensalism,i,f[bi]);fi=context.Evaluate(ci,state);RequireFinite(fi);if(problem.Sense.IsBetter(fi,f[i])){Array.Copy(ci,x[i],d);f[i]=fi;}stop=context.EvaluateStopping(state);if(stop.ShouldStop)return context.Complete(stop,state); // Replace the bi with the value returned by BestIndex.
                j=OtherIndex(i,n,context.Random.NextInt32(n-1));Array.Copy(x[i],parasite,d);bool changed=false;ReadOnlySpan<double> lo=searchSpace.LowerBounds,hi=searchSpace.UpperBounds;for(int k=0;k<d;k++){if(context.Random.NextDouble()<0.5){parasite[k]=lo[k]+context.Random.NextDouble()*(hi[k]-lo[k]);changed=true;}}if(!changed){int k=context.Random.NextInt32(d);parasite[k]=lo[k]+context.Random.NextDouble()*(hi[k]-lo[k]);}state=new SymbioticOrganismsSearchState(iteration-1,SymbioticOrganismsSearchPhase.Parasitism,i,f[BestIndex(f,problem.Sense)]);double fp=context.Evaluate(parasite,state);RequireFinite(fp);if(problem.Sense.IsBetter(fp,f[j])){Array.Copy(parasite,x[j],d);f[j]=fp;}stop=context.EvaluateStopping(state);if(stop.ShouldStop)return context.Complete(stop,state); // Replace the j with the value returned by OtherIndex.
            } // Finish the current indexed update before advancing i.
            int bestIndex=BestIndex(f,problem.Sense);state=new SymbioticOrganismsSearchState(iteration,SymbioticOrganismsSearchPhase.CompletedIteration,-1,f[bestIndex]);context.CompleteIteration(state.BestFitness,state);var iterStop=context.EvaluateStopping(state);if(iterStop.ShouldStop)return context.Complete(iterStop,state); // Keep the best index available while comparing subsequent candidates.
        } // Finish the current indexed update before advancing iteration.
        return context.Complete(StoppingDecision.Stop("MaximumSOSIterations","The configured SOS iteration limit was reached."),state); // Finalize optimization through the shared context so its accounting is retained.
    } // End the run after its result or stopping path has been resolved.
    private static int OtherIndex(int i,int n,int draw)=>draw>=i?draw+1:draw; // Expose the result of other index through the int contract.
    private static int BestIndex(ReadOnlySpan<double> f,OptimizationSense sense){int b=0;for(int i=1;i<f.Length;i++)if(sense.IsBetter(f[i],f[b]))b=i;return b;} // Locate the candidate with the best score under the requested objective direction.
    private static double[][] CreatePopulation(int n,int d){var x=new double[n][];for(int i=0;i<n;i++)x[i]=new double[d];return x;} // Construct the population consumed by the caller.
    private static void RequireFinite(double v){if(!double.IsFinite(v))throw new InvalidOperationException("SOS requires finite objective values.");} // Keep this compact implementation of RequireFinite within its method scope.
} // End the scope of the members that make up SymbioticOrganismsSearchOptimizer.
