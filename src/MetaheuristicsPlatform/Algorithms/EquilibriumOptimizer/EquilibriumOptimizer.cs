using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.EquilibriumOptimizer; // Keep the following types in the MetaheuristicsPlatform.Algorithms.EquilibriumOptimizer namespace.

/// <summary>Implements Equilibrium Optimizer for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous derivative-free optimization using an equilibrium pool, exponential turnover and generation-rate control</remarks>
public sealed class EquilibriumOptimizer : IMetaheuristic<double[], EquilibriumOptimizerParameters> // Provide the IMetaheuristic<double[], EquilibriumOptimizerParameters> contract through EquilibriumOptimizer.
{ // Keep the implementation and owned state for EquilibriumOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; }=new(){Id=MetaheuristicAlgorithmIds.EquilibriumOptimizer,Name="Equilibrium Optimizer",Acronym="EO",SolutionModel=MetaheuristicSolutionModel.Population,Families=MetaheuristicFamily.Other,Mechanisms=MetaheuristicMechanism.Adaptive,SearchSpaces=SearchSpaceKind.Continuous,IsStochastic=true,References=[EquilibriumOptimizerReferences.FaramarziHeidarinejadStephensMirjalili2020]}; // Expose the metadata used to identify the optimizer in catalog and run results.
    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public EquilibriumOptimizerParameters CreateDefaultParameters()=>new(); // Expose the default configuration separately from the active run.
    /// <summary>Runs this optimizer against the supplied problem using the configured search and stopping policies.</summary>
    /// <param name="problem">Problem that supplies the objective and its optimization direction.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="solutionCloner">Cloner used to capture independent solution snapshots.</param>
    /// <param name="stoppingCriterion">Criterion evaluated at the checkpoints defined by the implementation.</param>
    /// <param name="options">Optional run-wide settings such as the random seed.</param>
    /// <param name="callback">Optional observer of the optimization lifecycle.</param>
    /// <param name="cancellationToken">Token the run can observe when cancellation is requested.</param>
    /// <returns>The optimization result, including the best solution tracked by the run.</returns>
    public OptimizationResult<double[]> Optimize(IOptimizationProblem<double[]> problem,EquilibriumOptimizerParameters parameters,ISolutionCloner<double[]> solutionCloner,IStoppingCriterion stoppingCriterion,OptimizationOptions? options=null,IOptimizationCallback<double[]>? callback=null,CancellationToken cancellationToken=default) // Start the platform lifecycle with the problem and policies chosen by the caller.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(problem);ArgumentNullException.ThrowIfNull(parameters);ArgumentNullException.ThrowIfNull(solutionCloner);ArgumentNullException.ThrowIfNull(stoppingCriterion);parameters.Validate();if(problem is not ISpanContinuousOptimizationProblem continuousProblem)throw new NotSupportedException("EO requires ISpanContinuousOptimizationProblem.");IBoundedContinuousSearchSpace searchSpace=continuousProblem.SearchSpace;int d=searchSpace.Dimension;if(d<=0)throw new InvalidOperationException("EO requires a positive dimension.");int n=parameters.PopulationSize;double[][] x=CreatePopulation(n,d);double[] f=new double[n];var context=new OptimizationContext<double[]>(Descriptor,problem,solutionCloner,stoppingCriterion,options,callback,cancellationToken);var state=new EquilibriumOptimizerState(0,EquilibriumOptimizerPhase.Initialization,null);context.Start(state); // Apply the ThrowIfNull guard before using the current inputs.
        for(int i=0;i<n;i++){searchSpace.Sample(context.Random,x[i]);f[i]=context.Evaluate(x[i],state);RequireFinite(f[i]);var stop=context.EvaluateStopping(state);if(stop.ShouldStop)return context.Complete(stop,state);} // Process the indexed range using i to select the current entry.
        double[][] eq=CreatePopulation(4,d);double[] eqF=Enumerable.Repeat(problem.Sense==OptimizationSense.Minimize?double.PositiveInfinity:double.NegativeInfinity,4).ToArray();UpdatePool(x,f,eq,eqF,problem.Sense);double[] avg=new double[d],candidate=new double[d],old=new double[d]; // Keep the eq local to the operation that uses it below.
        for(int iteration=1;iteration<=parameters.MaximumIterations;iteration++) // Index this pass using the configured iteration limit as its boundary.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested();UpdatePool(x,f,eq,eqF,problem.Sense);for(int k=0;k<d;k++)avg[k]=0.25*(eq[0][k]+eq[1][k]+eq[2][k]+eq[3][k]);double tau=iteration-1.0;double time=Math.Pow(1.0-tau/parameters.MaximumIterations,parameters.ExploitationConstant*tau/parameters.MaximumIterations);state=new EquilibriumOptimizerState(iteration-1,EquilibriumOptimizerPhase.Search,Best(eqF,problem.Sense)); // Observe cancellation before doing more work at this point.
            for(int i=0;i<n;i++) // Process the indexed range using i to select the current entry.
            { // Process the current item selected by the i index.
                Array.Copy(x[i],old,d);double oldF=f[i];int pool=context.Random.NextInt32(5);double[] ceq=pool<4?eq[pool]:avg;double r1=context.Random.NextDouble(),r2=context.Random.NextDouble();double gcp=r2>=parameters.GenerationProbability?0.5*r1:0.0; // Perform the copy operation before continuing with this path.
                for(int k=0;k<d;k++){double lambda=context.Random.NextDouble();if(lambda<=0.0)lambda=double.Epsilon;double r=context.Random.NextDouble();double F=parameters.ExplorationConstant*Math.Sign(r-0.5)*(Math.Exp(-lambda*time)-1.0);double g0=gcp*(ceq[k]-lambda*x[i][k]);double g=g0*F;candidate[k]=ceq[k]+(x[i][k]-ceq[k])*F+(g/lambda)*(1.0-F);}searchSpace.Clamp(candidate);double cf=context.Evaluate(candidate,state);RequireFinite(cf);if(problem.Sense.IsBetter(cf,oldF)){Array.Copy(candidate,x[i],d);f[i]=cf;}else{Array.Copy(old,x[i],d);f[i]=oldF;}var stop=context.EvaluateStopping(state);if(stop.ShouldStop)return context.Complete(stop,state); // Process the indexed range using k to select the current entry.
            } // Finish the current indexed update before advancing i.
            UpdatePool(x,f,eq,eqF,problem.Sense);state=new EquilibriumOptimizerState(iteration,EquilibriumOptimizerPhase.CompletedIteration,Best(eqF,problem.Sense));context.CompleteIteration(state.BestFitness,state);var itStop=context.EvaluateStopping(state);if(itStop.ShouldStop)return context.Complete(itStop,state); // Apply the change through UpdatePool before the following search work.
        } // Finish the current indexed update before advancing iteration.
        return context.Complete(StoppingDecision.Stop("MaximumEOIterations","The configured EO iteration limit was reached."),state); // Finalize optimization through the shared context so its accounting is retained.
    } // End the run after its result or stopping path has been resolved.
    private static void UpdatePool(double[][] x,double[] f,double[][] eq,double[] eqF,OptimizationSense sense) // Apply the next pool update within this operation.
    { // Keep the intermediate state for UpdatePool local to this update.
        for(int i=0;i<x.Length;i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            int slot=-1; // Keep the slot local to the operation that uses it below.
            if(sense.IsBetter(f[i],eqF[0])) slot=0; // Use the predicate's outcome to decide whether to enter the guarded work.
            else if(IsWorse(f[i],eqF[0],sense)&&sense.IsBetter(f[i],eqF[1])) slot=1; // Store the updated value for later work in this operation.
            else if(IsWorse(f[i],eqF[0],sense)&&IsWorse(f[i],eqF[1],sense)&&sense.IsBetter(f[i],eqF[2])) slot=2; // Store the updated value for later work in this operation.
            else if(IsWorse(f[i],eqF[0],sense)&&IsWorse(f[i],eqF[1],sense)&&IsWorse(f[i],eqF[2],sense)&&sense.IsBetter(f[i],eqF[3])) slot=3; // Store the updated value for later work in this operation.
            if(slot<0) continue; // Enter this case when the value reaches the lower side of the comparison boundary.
            for(int q=3;q>slot;q--){eqF[q]=eqF[q-1];Array.Copy(eq[q-1],eq[q],eq[q].Length);} // Process the indexed range using q to select the current entry.
            eqF[slot]=f[i];Array.Copy(x[i],eq[slot],eq[slot].Length); // Store this step's value in the selected entry of eqF.
        } // Finish the current indexed update before advancing i.
    } // Finish the update before the next search step observes the resulting state.
    private static bool IsWorse(double value,double reference,OptimizationSense sense)=>sense.IsBetter(reference,value); // Expose the result of is worse through the bool contract.
    private static double Best(ReadOnlySpan<double> f,OptimizationSense sense){double b=f[0];for(int i=1;i<f.Length;i++)if(sense.IsBetter(f[i],b))b=f[i];return b;} // Keep this compact implementation of Best within its method scope.
    private static double[][] CreatePopulation(int n,int d){var x=new double[n][];for(int i=0;i<n;i++)x[i]=new double[d];return x;} // Construct the population consumed by the caller.
    private static void RequireFinite(double v){if(!double.IsFinite(v))throw new InvalidOperationException("EO requires finite objective values.");} // Keep this compact implementation of RequireFinite within its method scope.
} // End the scope of the members that make up EquilibriumOptimizer.
