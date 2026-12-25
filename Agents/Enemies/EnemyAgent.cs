using System.Collections.Generic;
using System.Linq;
using Jojo.Agents.Base;
using Views.Characters;

namespace Agents.Enemies;

/// <summary>
/// 敌人默认的Agent类
/// </summary>
public class EnemyDefaultAgent<A> : IAgent<A, EnemyAiState> where A : EnemyActorBase
{

    public EnemyDefaultAgent(A actor)
    {
        Actor = actor;
        ActorStrategy = new EnemyDefaultStrategy<A>();
    }

    public A Actor { get; private set; }

    public EnemyAiState AiState { get; private set; } = EnemyAiState.None;

    public IBehavior<A> CurrentBehavior { get; set; } = new EnemyNoneBehavior<A>();

    private BehaviorResult? lastBehaviorResult;

    public Dictionary<EnemyAiState, IBehavior<A>> Behaviors = new()
    {
        [EnemyAiState.None] = new EnemyNoneBehavior<A>(),
        [EnemyAiState.Patrol] = new EnemyPatrolBehavior<A>(),
        [EnemyAiState.Attack] = new EnemyAttackBehavior<A>(),
    };

    public IStrategy<A, EnemyAiState> ActorStrategy { get; protected set; }

    public void Update(double delta)
    {
        if (CurrentBehavior == null)
        {
            AiState = EnemyAiState.None;
            CurrentBehavior = new EnemyNoneBehavior<A>();
            CurrentBehavior?.Enter(Actor);
        }
        lastBehaviorResult = CurrentBehavior?.Execute(Actor, delta);
        if (lastBehaviorResult.Value.Status == BehaviorStatus.Running) return;
        var ctx = new StrategyContext<A, EnemyAiState>(
            Actor, AiState, lastBehaviorResult);
        var result = ActorStrategy?.Decide(ctx, delta)
            ?? AgentResult.Failed("错误：ActorStrategy未完成初始化");
        if (result.IsSuccess)
        {
            var newAiState = result.Context as EnemyAiState? ?? EnemyAiState.None;
            if (newAiState != AiState)
            {
                AiState = newAiState;
                CurrentBehavior?.Exit(Actor);
                if (Behaviors.ContainsKey(newAiState))
                {
                    CurrentBehavior = Behaviors[AiState];
                    CurrentBehavior?.Enter(Actor);
                }
            }
        }
    }
}
