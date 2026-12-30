using System;
using Godot;
using Jojo.Agents.Base;
using Jojo.Views.Characters;

namespace Jojo.Agents.Enemies;

#region EnemeyNoneBehavior

/// <summary>
/// 敌人无行为
/// </summary>
/// <typeparam name="A"></typeparam>
public class EnemyNoneBehavior<A> : IBehavior<A> where A : IEnemyActorBase
{

    private float _RestTime = 0;

    private readonly RandomNumberGenerator _Random = new();

    public void Enter(A actor)
    {
        actor.Velocity = Vector2.Zero;
        _Random.Randomize();
        _RestTime = _Random.RandfRange(0.5f, 2f);
        // GD.Print("开始执行: EnemyNoneBehavior");
    }

    public BehaviorResult Execute(A Actor, double delta)
    {
        _RestTime -= (float)delta;
        if (_RestTime > 0f)
            return BehaviorResult.Running();
        return BehaviorResult.Success();
    }

    public void Exit(A actor)
    {
        _RestTime = 0;
        actor.Velocity = Vector2.Zero;
        // GD.Print("执行完成: EnemyNoneBehavior");
    }
}

#endregion


#region EnemyPatrolBehavior

/// <summary>
/// 敌人巡逻行为
/// </summary>
/// <typeparam name="A"></typeparam>
public class EnemyPatrolBehavior<A> : IBehavior<A> where A : IEnemyActorBase
{
    /// <summary>
    /// 休息时长
    /// </summary>
    private double _StuckTime = 0;

    /// <summary>
    /// 尝试次数
    /// </summary>
    private int _TryCount = 0;

    /// <summary>
    /// 上次的坐标数据
    /// </summary>
    private Vector2? _LastPosition;

    /// <summary>
    /// 下一个巡逻的点位
    /// </summary>
    private Vector2 _NextPosition;

    /// <summary>
    /// 随机数对象
    /// </summary>
    private readonly RandomNumberGenerator _Random = new();

    public void Enter(A actor)
    {
        actor.Velocity = Vector2.Zero;
        _Random.Randomize();
        SelectNextPosition(actor); //选择下一个点位
        // GD.Print("执行巡逻行为...");
    }

    public BehaviorResult Execute(A actor, double delta)
    {
        var dist = MathF.Abs(_NextPosition.X - actor.GlobalPosition.X);
        if (dist < 5.0f)
        {
            return BehaviorResult.Success();
        }
        // 初始化上一帧位置
        if (!_LastPosition.HasValue)
        {
            _LastPosition = actor.GlobalPosition;
        }
        var distance = actor.GlobalPosition.DistanceTo(_LastPosition.Value);
        if (distance <= 0.001f)
        {
            _StuckTime += delta;
            if (_StuckTime > 1.0f)
            {
                _StuckTime = 0;
                _TryCount += 1;
                // GD.Print("执行巡逻时，被卡住...");
                if (_TryCount > 3)
                {
                    _StuckTime = 0;
                    _TryCount = 0;
                    SelectNextPosition(actor);
                }
                return BehaviorResult.Running();
            }
        }
        else
        {
            // 正常移动，重置卡住状态
            _StuckTime = 0;
            _TryCount = 0;
        }
        // 超过重试次数，巡逻失败
        if (_TryCount >= 3)
        {
            // GD.Print("执行巡逻时，被卡住...多次尝试失败");
            actor.UpdateAnimatedSprite("idle");
            return BehaviorResult.Failed("尝试多次，无法继续巡逻");
        }
        var offset = _NextPosition - actor.GlobalPosition;
        var dir = new Vector2(offset.Normalized().X, 0);
        actor.UpdateFacingDirection(dir);
        actor.Velocity = dir * (float)actor.Speed;
        _LastPosition = actor.GlobalPosition;
        return BehaviorResult.Running();
    }


    public void Exit(A actor)
    {
        _StuckTime = 0;
        _LastPosition = null;
        actor.Velocity = Vector2.Zero;
        // GD.Print("执行巡逻行为完成");
    }

    /// <summary>
    /// 选择下一个点位
    /// </summary>
    private void SelectNextPosition(A actor)
    {
        var radius = (float)actor.PatrolRadius;
        _NextPosition = new Vector2(
            actor.PatrolPosition.X +
                _Random.RandfRange(-radius, radius),
            actor.PatrolPosition.Y);
    }

}

#endregion


#region EnemyAttackBehavior

/// <summary>
/// 敌人攻击行为
/// </summary>
/// <typeparam name="A"></typeparam>
public class EnemyAttackBehavior<A> : IBehavior<A> where A : IEnemyActorBase
{

    private float _waitTime = 0f;

    private readonly float CoolDownTime = 1.0f;

    public void Enter(A actor)
    {
        _waitTime = 0f;
        actor.Velocity = Vector2.Zero;
    }

    public BehaviorResult Execute(A actor, double delta)
    {
        if (actor.AttackTarget == null)
            return BehaviorResult.Cancelled();
        _waitTime -= (float)delta;
        var targetPosition =
            actor.AttackTarget.GlobalPosition;
        var distance =
            targetPosition.DistanceTo(actor.GlobalPosition);
        var distanceY =
            Math.Abs(targetPosition.Y - actor.GlobalPosition.Y);
        if (distance > actor.AttackRadius || distanceY > 32f)
            return BehaviorResult.Cancelled();
        var offset =
            targetPosition - actor.GlobalPosition;
        if (_waitTime <= 0f &&
            actor is EnemyCharacter enemyCharacter)
        {
            var facingDir =
                new Vector2(Math.Sign(offset.X), 0f);
            _waitTime = CoolDownTime;
            actor.UpdateFacingDirection(facingDir);
            var shootDir = facingDir;
            enemyCharacter.Shoot(shootDir);
            return BehaviorResult.Success();
        }
        return BehaviorResult.Cancelled();
    }

    public void Exit(A actor)
    {
        _waitTime = 0f;
        actor.Velocity = Vector2.Zero;
    }
}

#endregion
