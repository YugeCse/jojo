using System.Collections.Generic;
using Godot;
using Jojo.Agents.Base;

namespace Agents.Enemies;

/// <summary>
/// 敌人角色基类
/// </summary>
public interface EnemyActorBase : IActor
{

    /// <summary>
    /// 移动速度
    /// </summary>
    public double Speed { get; set; }

    /// <summary>
    /// 物理重力
    /// </summary>
    public double Gravity { get; set; }

    /// <summary>
    /// 动画图帧对象
    /// </summary>
    public AnimatedSprite2D AnimatedSprite { get; set; }

    /// <summary>
    /// 巡逻点位
    /// </summary>
    public Vector2 PatrolPostion { get; set; }

    /// <summary>
    /// 巡逻半径
    /// </summary>
    public double PatrolRadius { get; set; }

    /// <summary>
    /// 感知目标
    /// </summary>
    public List<Node2D> PerceptionTargets { get; set; }

    /// <summary>
    /// 感知范围半径
    /// </summary>
    public double PerceptionRadius { get; set; }

    /// <summary>
    /// 追击目标
    /// </summary>
    public Node2D ChaseTarget { get; set; }

    /// <summary>
    /// 追击半径
    /// </summary>
    public double ChaseRadius { get; set; }

    /// <summary>
    /// 调查坐标
    /// </summary>
    public Vector2 InvestigatePosition { get; set; }

    /// <summary>
    /// 攻击目标
    /// </summary>
    public Node2D AttackTarget { get; set; }

    /// <summary>
    /// 攻击半径
    /// </summary>
    public double AttackRaidus { get; set; }

    /// <summary>
    /// 主体碰撞区形状
    /// </summary>
    public CollisionShape2D BodyCollisionShape { get; set; }

    /// <summary>
    /// 感知Area对象
    /// </summary>
    public Area2D PerceptionArea { get; set; }

    /// <summary>
    /// 感知范围形状对象
    /// </summary>
    public CollisionShape2D PerceptionAreaShape { get; set; }

    /// <summary>
    /// 导航对象
    /// </summary>
    public NavigationAgent2D NavigationAgent { get; set; }

    /// <summary>
    /// 更新朝向向量
    /// </summary>
    /// <param name="direction"></param>
    public void UpdateFacingDirection(Vector2 direction);

    /// <summary>
    /// 更新精灵动画
    /// </summary>
    /// <param name="targetAnimName"></param>
    public void UpdateAnimatedSprite(string targetAnimName = null);

}