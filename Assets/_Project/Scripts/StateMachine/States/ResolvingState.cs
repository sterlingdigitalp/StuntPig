using StuntPig.Core.Core;
using StuntPig.Core.Events;

namespace StuntPig.Core.StateMachine.States
{
    public sealed class ResolvingState : IGameState
    {
        public GameStateType StateType => GameStateType.Resolving;

        public void Enter(GameContext context)
        {
            var session = context.StuntSession;
            var resolution = context.StuntResolver.Resolve(session);

            session.SetResolvedOutcome(resolution.Outcome);
            context.ScoreService.ApplyAward(resolution.ScoreAwarded, resolution.ComboMultiplier);
            context.ChaosService.ApplyAward(resolution.ChaosAwarded);

            context.EventBus.Publish(new StuntResolvedEvent(
                resolution.Outcome,
                resolution.ScoreAwarded,
                resolution.ComboMultiplier));

            context.EventBus.Publish(new StuntResolutionDetailsEvent(
                resolution.Outcome,
                resolution.ScoreAwarded,
                resolution.ChaosAwarded,
                resolution.ComboMultiplier,
                resolution.ComboMultiplierAfter,
                session.GestureConfidence,
                session.GestureQuality,
                session.GestureDurationSeconds,
                session.GestureIntensity,
                resolution.LuckyChance,
                resolution.NearMiss,
                resolution.LuckyTriggered,
                resolution.MiracleRecoveryTriggered,
                resolution.StreakProtectionTriggered,
                resolution.FailStreak,
                resolution.ScoreBreakdown.ToString()));

            if (context.LuckyEngine != null)
            {
                context.LuckyEngine.ForceLucky = false;
            }

            context.StateMachine.RequestTransition(GameStateType.Result);
        }

        public void Exit(GameContext context)
        {
        }

        public void Tick(GameContext context, float deltaTime)
        {
        }
    }
}
