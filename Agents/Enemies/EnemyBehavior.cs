using Godot;
using Jojo.Agents.Base;

namespace Agents.Enemies;

#region EnemeyNoneBehavior

/// <summary>
/// 敌人无行为
/// </summary>
/// <typeparam name="A"></typeparam>
public class EnemyNoneBehavior<A> : IBehavior<A> where A : EnemyActorBase
{

    private float _RestTime = 0;

    private readonly RandomNumberGenerator _Random = new();

    public void Enter(A actor)
    {
        actor.Velocity = Vector2.Zero;
        _Random.Randomize();
        _RestTime = _Random.RandfRange(0.5f, 2f);
    }

    public BehaviorResult Execute(A Actor, double delta)
    {
        GD.Print("正在执行: EnemyNoneBehavior");
        _RestTime -= (float)delta;
        if (_RestTime > 0)
            return BehaviorResult.Running();
        return BehaviorResult.Success();
    }

    public void Exit(A actor)
    {
        _RestTime = 0;
        actor.Velocity = Vector2.Zero;
    }
}

#endregion


#region EnemyPatrolBehavor 

/// <summary>
/// 敌人巡逻行为
/// </summary>
/// <typeparam name="A"></typeparam>
public class EnemyPatrolBehavior<A> : IBehavior<A> where A : EnemyActorBase
{
    private float _RestTime = 0;

    private readonly RandomNumberGenerator _Random = new();

    public void Enter(A actor)
    {
        actor.Velocity = Vector2.Zero;
        _Random.Randomize();
        _RestTime = _Random.RandfRange(0.5f, 2f);
    }

    public BehaviorResult Execute(A Actor, double delta)
    {
        GD.Print("正在执行: EnemyPatrolBehavior");
        _RestTime -= (float)delta;
        if (_RestTime > 0)
            return BehaviorResult.Running();
        return BehaviorResult.Success();
    }

    public void Exit(A actor)
    {
        _RestTime = 0;
        actor.Velocity = Vector2.Zero;
    }

}

#endregion

