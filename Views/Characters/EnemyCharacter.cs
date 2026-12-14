using System;
using Agents.Enemies;
using Godot;
using Utilities;
using Views.Characters;

/// <summary>
/// 敌人角色对象类
/// </summary>
public partial class EnemyCharacter : EnemyCharacterBody2D
{
    EnemyDefaultAgent<EnemyCharacter> Agent;

    public override void _Ready()
    {
        base._Ready();
        if (Speed <= 0) Speed = 80.0;
        if (Gravity <= 0) Gravity = -98.0;
        SetProcessInput(true);
        Agent = new EnemyDefaultAgent<EnemyCharacter>(this);
    }

    public override void _PhysicsProcess(double delta)
    {
        if (IsDamage()) return;
        base._PhysicsProcess(delta);
        Agent?.Update(delta);
        Velocity = new Vector2(Velocity.X,
            !IsOnFloor() ? (float)Gravity * -1f : Velocity.Y);
        UpdateAnimatedSprite(); //更新动画精灵
        MoveAndSlide();
    }

    public override void UpdateFacingDirection(Vector2 direction)
    {
        base.UpdateFacingDirection(direction);
        AnimatedSprite.FlipH = direction.X <= 0.0f;
    }

    /// <summary>
    /// 更新动画精灵
    /// </summary>
    public override void UpdateAnimatedSprite(string targetAnimName = null)
    {
        if (Agent == null ||
            !IsInstanceValid(AnimatedSprite)) return;
        string animName;
        if (targetAnimName == null)
        {
            animName = Agent.AiState switch
            {
                EnemyAiState.None => "idle",
                EnemyAiState.Patrol => "run",
                EnemyAiState.Investigate => "run",
                EnemyAiState.Attack => "shoot",
                _ => "idle"
            };
        }
        else animName = targetAnimName;
        if (animName != AnimatedSprite.Animation)
        {
            AnimatedSprite.Animation = animName;
            AnimatedSprite.Play(); //播放新动画
        }
    }

    /// <summary>
    /// 获取是否被摧毁
    /// </summary>
    /// <returns></returns>
    private bool IsDamage()
    {
        if (BodyCollisionShape == null) return false;
        var rect = GetViewport().GetVisibleRect();
        var bodyShape = BodyCollisionShape.Shape;
        var bodyShapeSize = bodyShape.GetRect().Size;
        if (GlobalPosition.Y > rect.Size.Y + bodyShapeSize.Y)
        {
            QueueFree();
            return true;
        }
        return false;
    }

}
