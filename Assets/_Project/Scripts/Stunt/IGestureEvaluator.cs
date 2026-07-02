namespace StuntPig.Core.Stunt
{
    /// <summary>
    /// Evaluates player gesture input during an active stunt session.
    /// </summary>
    public interface IGestureEvaluator
    {
        bool IsEvaluating { get; }
        void BeginEvaluation(int gestureId);
        void UpdateEvaluation(float normalizedProgress);
        GestureEvaluationResult CompleteEvaluation();
        void CancelEvaluation();
    }

    public readonly struct GestureEvaluationResult
    {
        public bool Succeeded { get; }
        public float Accuracy { get; }
        public string FailureReason { get; }

        public GestureEvaluationResult(bool succeeded, float accuracy, string failureReason = null)
        {
            Succeeded = succeeded;
            Accuracy = accuracy;
            FailureReason = failureReason;
        }

        public static GestureEvaluationResult Success(float accuracy)
        {
            return new GestureEvaluationResult(true, accuracy);
        }

        public static GestureEvaluationResult Failure(string reason, float accuracy = 0f)
        {
            return new GestureEvaluationResult(false, accuracy, reason);
        }
    }
}