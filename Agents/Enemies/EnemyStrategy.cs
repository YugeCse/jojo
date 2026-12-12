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
        if (ctx.LastExecResult.Value.Status == BehaviorStatus.Running)
        {
            return AgentResult.Success(ctx.CurrentState);
        }
        else if (ctx.CurrentState == EnemyAiState.None)
        {
            return AgentResult.Success(EnemyAiState.Patrol);
        }
        else if (ctx.CurrentState == EnemyAiState.Patrol)
        {
            var index = _Random.RandiRange(0, 1);
            List<EnemyAiState> states = [EnemyAiState.Patrol, EnemyAiState.None];
            return AgentResult.Success(states[index]);
        }
        return AgentResult.Success();
    }
}