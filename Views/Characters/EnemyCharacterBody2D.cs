using System.Collections.Generic;
using Jojo.Agents.Enemies;
using Godot;

namespace Jojo.Views.Characters;

/// <summary>
/// 敌人CharacterBody2D
/// </summary>
[GlobalClass]
public partial class EnemyCharacterBody2D : CharacterBody2D, IEnemyActorBase
{

    [Export]
    public AnimatedSprite2D AnimatedSprite { get; set; }

    [Export]
    public CollisionShape2D BodyCollisionShape { get; set; }

    [Export]
    public Area2D PerceptionArea { get; set; }

    [Export]
    public NavigationAgent2D NavigationAgent { get; set; }

    [Export]
    public CollisionShape2D PerceptionAreaShape { get; set; }

    public List<Node2D> PerceptionTargets { get; set; }

    [Export]
    public double PerceptionRadius { get; set; } = 200;

    public Node2D ChaseTarget { get; set; }

    [Export]
    public double ChaseRadius { get; set; } = 150;

    public Vector2 InvestigatePosition { get; set; }

    public Node2D AttackTarget { get; set; }

    [Export]
    public double AttackRadius { get; set; } = 120;

    [Export]
    public double Speed { get; set; } = 50;

    [Export]
    public double Gravity { get; set; }

    public Vector2 PatrolPosition { get; set; }

    [Export]
    public double PatrolRadius { get; set; } = 30;

    public override void _Ready()
    {
        base._Ready();
        PatrolPosition = GlobalPosition;
    }

    /// <summary>
    /// 更新精灵朝向向量
    /// </summary>
    /// <param name="direction"></param>
    public virtual void UpdateFacingDirection(Vector2 direction)
    {
    }

    /// <summary>
    /// 更新精灵动画
    /// </summary>
    /// <param name="targetAnimName"></param>
    public virtual void UpdateAnimatedSprite(string targetAnimName = null)
    {
    }
}
