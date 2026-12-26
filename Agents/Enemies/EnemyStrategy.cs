using System;
using System.Collections.Generic;
using Godot;
using Jojo.Agents.Base;
using Views.Characters;

namespace Agents.Enemies;

public class EnemyDefaultStrategy<A> :
    IStrategy<A, EnemyAiState> where A : EnemyActorBase
{
    private bool _IsRandomInit = false;

    private readonly RandomNumberGenerator _Random = new();

    public AgentResult Decide(
        StrategyContext<A, EnemyAiState> ctx,
        double delta)
    {
        if (!_IsRandomInit)
        {
            _IsRandomInit = true;
            _Random.Randomize();
        }
        var lastAiState = ctx.CurrentState;
        var lastExecStatus = ctx.LastExecResult.Value.Status;
        if (ctx.Actor.AttackTarget != null)
        {
            var distance = ctx.Actor.GlobalPosition
                .DistanceTo(ctx.Actor.AttackTarget.GlobalPosition);
            var distanceY =
                Math.Abs(ctx.Actor.GlobalPosition.Y -
                                     ctx.Actor.AttackTarget.GlobalPosition.Y);
            if (distance <= ctx.Actor.AttackRadius && distanceY <= 32f)
            {
                return AgentResult.Success(EnemyAiState.Attack);
            }
        }
        if (lastExecStatus == BehaviorStatus.Running)
        {
            return AgentResult.Success(lastAiState);
        }
        bool lastBehaviorComplete =
            lastExecStatus == BehaviorStatus.Success ||
                lastExecStatus == BehaviorStatus.Failed ||
                lastExecStatus == BehaviorStatus.Cancelled;
        if (lastBehaviorComplete &&
            (lastAiState == EnemyAiState.Patrol ||
             lastAiState == EnemyAiState.Attack))
        {
            var index = _Random.RandiRange(0, 1);
            List<EnemyAiState> states =
                [EnemyAiState.Patrol, EnemyAiState.None];
            return AgentResult.Success(states[index]);
        }
        else if (lastBehaviorComplete &&
            lastAiState == EnemyAiState.None)
        {
            return AgentResult.Success(EnemyAiState.Patrol);
        }
        return AgentResult.Failed("决策失败☹️ 等待下次处理");
    }
}
