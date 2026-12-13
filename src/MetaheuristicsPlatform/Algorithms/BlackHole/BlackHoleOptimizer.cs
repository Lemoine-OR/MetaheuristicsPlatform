using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.BlackHole; // Keep the following types in the MetaheuristicsPlatform.Algorithms.BlackHole namespace.

/// <summary>Implements Black Hole Algorithm for the platform.</summary>
/// <remarks>Catalog applicability: Positive-cost bounded continuous minimization using attraction to the current black hole and event-horizon replacement</remarks>
public sealed class BlackHoleOptimizer : IMetaheuristic<double[], BlackHoleParameters> // Provide the IMetaheuristic<double[], BlackHoleParameters> contract through BlackHoleOptimizer.
{ // Keep the implementation and owned state for BlackHoleOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id = MetaheuristicAlgorithmIds.BlackHoleAlgorithm, Name = "Black Hole Algorithm", Acronym = "BH", // Set the id for later work on this path.
        SolutionModel = MetaheuristicSolutionModel.Population, Families = MetaheuristicFamily.Other, // Set the constructed object's solution model before using it.
        Mechanisms = MetaheuristicMechanism.Adaptive, SearchSpaces = SearchSpaceKind.Continuous, IsStochastic = true, // Set the constructed object's mechanisms before using it.
        References = [BlackHoleReferences.Hatamlou2013] // Set the constructed object's references before using it.
    }; // Complete the initialized value before exposing it to subsequent work.
    /// <summary>Creates the default configuration for this optimizer.</summary>
    /// <returns>Algorithm-specific parameters initialized with this implementation's defaults.</returns>
    public BlackHoleParameters CreateDefaultParameters() => new(); // Expose the default configuration separately from the active run.

    /// <summary>Runs this optimizer against the supplied problem using the configured search and stopping policies.</summary>
    /// <param name="problem">Problem that supplies the objective and its optimization direction.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="solutionCloner">Cloner used to capture independent solution snapshots.</param>
    /// <param name="stoppingCriterion">Criterion evaluated at the checkpoints defined by the implementation.</param>
    /// <param name="options">Optional run-wide settings such as the random seed.</param>
    /// <param name="callback">Optional observer of the optimization lifecycle.</param>
    /// <param name="cancellationToken">Token the run can observe when cancellation is requested.</param>
    /// <returns>The optimization result, including the best solution tracked by the run.</returns>
    public OptimizationResult<double[]> Optimize(IOptimizationProblem<double[]> problem, BlackHoleParameters parameters, ISolutionCloner<double[]> solutionCloner, IStoppingCriterion stoppingCriterion, OptimizationOptions? options=null, IOptimizationCallback<double[]>? callback=null, CancellationToken cancellationToken=default) // Start the platform lifecycle with the problem and policies chosen by the caller.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(problem); ArgumentNullException.ThrowIfNull(parameters); ArgumentNullException.ThrowIfNull(solutionCloner); ArgumentNullException.ThrowIfNull(stoppingCriterion); parameters.Validate(); // Apply the ThrowIfNull guard before using the current inputs.
        if (problem.Sense != OptimizationSense.Minimize) throw new NotSupportedException("Canonical Black Hole Algorithm requires minimization because the published event-horizon radius uses raw objective values."); // Reject the invalid input or state before the remaining operation can use it.
        if (problem is not ISpanContinuousOptimizationProblem continuousProblem) throw new NotSupportedException("Black Hole Algorithm requires ISpanContinuousOptimizationProblem."); // Reject the invalid input or state before the remaining operation can use it.
        IBoundedContinuousSearchSpace searchSpace=continuousProblem.SearchSpace; int dimension=searchSpace.Dimension; if(dimension<=0) throw new InvalidOperationException("Black Hole Algorithm requires a positive dimension."); // Keep the search space local to the operation that uses it below.
        int n=parameters.PopulationSize; double[][] stars=CreatePopulation(n,dimension); double[] f=new double[n]; // Keep the n local to the operation that uses it below.
        var context=new OptimizationContext<double[]>(Descriptor,problem,solutionCloner,stoppingCriterion,options,callback,cancellationToken); // Keep the context local to the operation that uses it below.
        var state=new BlackHoleState(0,BlackHolePhase.Initialization,n,null,null); context.Start(state); // Keep the state local to the operation that uses it below.
        for(int i=0;i<n;i++){ searchSpace.Sample(context.Random,stars[i]); f[i]=context.Evaluate(stars[i],state); RequirePositive(f[i]); var stop=context.EvaluateStopping(state); if(stop.ShouldStop) return context.Complete(stop,state); } // Process the indexed range using i to select the current entry.
        int bh=BestIndex(f); // Keep the bh local to the operation that uses it below.
        for(int iteration=1;iteration<=parameters.MaximumIterations;iteration++) // Index this pass using the configured iteration limit as its boundary.
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); state=new BlackHoleState(iteration-1,BlackHolePhase.Attraction,n,f[bh],null); // Observe cancellation before doing more work at this point.
            for(int i=0;i<n;i++) // Process the indexed range using i to select the current entry.
            { // Process the current item selected by the i index.
                if(i==bh) continue; double r=context.Random.NextDouble(); // Apply the case that requires these values to match.
                for(int d=0;d<dimension;d++) stars[i][d]=stars[i][d]+r*(stars[bh][d]-stars[i][d]); // Index this pass using the number of decision coordinates as its boundary.
                searchSpace.Clamp(stars[i]); f[i]=context.Evaluate(stars[i],state); RequirePositive(f[i]); // Perform the clamp operation before continuing with this path.
                if(f[i]<f[bh]) Swap(stars,f,i,bh); // Enter this case when the value reaches the lower side of the comparison boundary.
                var stop=context.EvaluateStopping(state); if(stop.ShouldStop) return context.Complete(stop,state); // Compute the checkpoint decision once for the operations that follow.
            } // Finish the current indexed update before advancing i.
            double sum=0.0; for(int i=0;i<n;i++) sum+=f[i]; if(!(sum>0.0)||!double.IsFinite(sum)) throw new InvalidOperationException("Black Hole event-horizon denominator must be finite and positive."); // Initialize the running sum before accumulating contributions.
            double radius=Math.Abs(f[bh]/sum); state=new BlackHoleState(iteration-1,BlackHolePhase.EventHorizon,n,f[bh],radius); // Keep the radius local to the operation that uses it below.
            for(int i=0;i<n;i++) // Process the indexed range using i to select the current entry.
            { // Process the current item selected by the i index.
                if(i==bh) continue; if(Distance(stars[i],stars[bh])>=radius) continue; // Apply the case that requires these values to match.
                searchSpace.Sample(context.Random,stars[i]); f[i]=context.Evaluate(stars[i],state); RequirePositive(f[i]); if(f[i]<f[bh]) Swap(stars,f,i,bh); // Perform the sample operation before continuing with this path.
                var stop=context.EvaluateStopping(state); if(stop.ShouldStop) return context.Complete(stop,state); // Compute the checkpoint decision once for the operations that follow.
            } // Finish the current indexed update before advancing i.
            state=new BlackHoleState(iteration,BlackHolePhase.CompletedIteration,n,f[bh],radius); context.CompleteIteration(state.BlackHoleFitness,state); var itStop=context.EvaluateStopping(state); if(itStop.ShouldStop) return context.Complete(itStop,state); // Update the current algorithm state for the current search step.
        } // Finish the current indexed update before advancing iteration.
        return context.Complete(StoppingDecision.Stop("MaximumBlackHoleIterations","The configured Black Hole iteration limit was reached."),state); // Finalize optimization through the shared context so its accounting is retained.
    } // End the run after its result or stopping path has been resolved.
    private static double Distance(double[] a,double[] b){double s=0;for(int d=0;d<a.Length;d++){double q=a[d]-b[d];s+=q*q;}return Math.Sqrt(s);} // Keep this compact implementation of Distance within its method scope.
    private static int BestIndex(ReadOnlySpan<double> f){int b=0;for(int i=1;i<f.Length;i++)if(f[i]<f[b])b=i;return b;} // Locate the candidate with the best score under the requested objective direction.
    private static void Swap(double[][] x,double[] f,int a,int b){(x[a],x[b])=(x[b],x[a]);(f[a],f[b])=(f[b],f[a]);} // Keep this compact implementation of Swap within its method scope.
    private static double[][] CreatePopulation(int n,int d){var x=new double[n][];for(int i=0;i<n;i++)x[i]=new double[d];return x;} // Construct the population consumed by the caller.
    private static void RequirePositive(double value){if(!double.IsFinite(value)||value<=0.0)throw new InvalidOperationException("Canonical Black Hole Algorithm requires strictly positive finite objective values.");} // Keep this compact implementation of RequirePositive within its method scope.
} // End the scope of the members that make up BlackHoleOptimizer.
