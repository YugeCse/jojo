using System.Collections.Generic;
using Agents.Enemies;
using Godot;

namespace Views.Characters;

/// <summary>
/// 敌人CharacterBody2D
/// </summary>
[GlobalClass]
public partial class EnemyCharacterBody2D : CharacterBody2D, EnemyActorBase
{

    [Export]
    public AnimatedSprite2D AnimatedSprite { get; set; }

    [Export]
    public CollisionShape2D BodyCollisionShape { get; set; }

    public Area2D PerceptionArea { get; set; }

    [Export]
    public NavigationAgent2D NavigationAgent { get; set; }

    [Export]
    public CollisionShape2D PerceptionAreaShape { get; set; }

    public List<Node2D> PerceptionTargets { get; set; }

    public double PerceptionRadius { get; set; }

    public Node2D ChaseTarget { get; set; }

    public double ChaseRadius { get; set; }

    public Vector2 InvestigatePosition { get; set; }

    public Node2D AttackTarget { get; set; }

    public double AttackRaidus { get; set; }

    public void UpdateFacingDirection(Vector2 direction)
    {
    }

}