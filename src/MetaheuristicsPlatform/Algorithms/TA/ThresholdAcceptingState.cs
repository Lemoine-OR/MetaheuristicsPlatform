namespace MetaheuristicsPlatform.Algorithms.TA; // Keep the following types in the MetaheuristicsPlatform.Algorithms.TA namespace.

/// <summary>Observable runtime state for Threshold Accepting.</summary>
public readonly record struct ThresholdAcceptingState( // Keep the supplied values together in the ThresholdAcceptingState record.
    double CurrentObjective, // Receive the current objective through the double contract.
    double BestObjective, // Receive the best objective through the double contract.
    double Threshold, // Receive the threshold through the double contract.
    long ThresholdLevel, // Receive the threshold level through the long contract.
    int TransitionsInCurrentLevel, // Receive the transitions in current level through the int contract.
    long AttemptedTransitions, // Receive the attempted transitions through the long contract.
    long AcceptedTransitions, // Receive the accepted transitions through the long contract.
    long ImprovingTransitions, // Receive the improving transitions through the long contract.
    long EqualTransitions, // Receive the equal transitions through the long contract.
    long WorseningTransitions, // Receive the worsening transitions through the long contract.
    long DeltaEvaluations, // Receive the delta evaluations through the long contract.
    long FullEvaluations, // Receive the full evaluations through the long contract.
    int ConsecutiveSamplingFailures); // Receive the consecutive sampling failures through the int contract.