using Godot;
using Jojo.Utilities;
using System;
using System.Collections.Generic;
using Utilities;
using Views.Characters;

/// <summary>
/// 敌人坦克角色
/// </summary>
public partial class EnemyTurretCharacter : EnemyCharacterBody2D
{

    /// <summary>
    /// 瞄准方向
    /// </summary>
    /// <value></value>
    [Export]
    public AimDirection AimDir { get; private set; } = AimDirection.Left;

    /// <summary>
    /// 方向信息对应精灵动画
    /// </summary>
    [Export]

    public Godot.Collections.Dictionary<AimDirection, string> SpriteFrames = new()
    {
        { AimDirection.Up, "up" },
        { AimDirection.Down, "down" },
        { AimDirection.Left, "left" },
        { AimDirection.Right, "right" },
        { AimDirection.LeftUp, "left_up"},
        { AimDirection.LeftDown, "left_down"},
        { AimDirection.RightUp, "right_up"},
        { AimDirection.RightDown, "right_down"},
    };


    public override void _Ready()
    {
        base._Ready();
        PerceptionTargets = []; //默认没有观测的对象
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        UpdateSprite(); //更新精灵图片
    }

    /// <summary>
    /// 更新精灵图片
    /// </summary>
    private void UpdateSprite()
    {
        AnimatedSprite.PlayAnimation(SpriteFrames[AimDir]);
    }

}
