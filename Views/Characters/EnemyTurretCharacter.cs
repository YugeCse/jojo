using Godot;
using Jojo.Utilities;
using System;
using System.Collections.Generic;
using Utilities;
using Views.Bullets;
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
    public EightDirection AimDir { get; private set; } = EightDirection.Left;

    /// <summary>
    /// 方向信息对应精灵动画
    /// </summary>
    [Export]

    public Godot.Collections.Dictionary<EightDirection, string> SpriteFrames = new()
    {
        { EightDirection.Up, "up" },
        { EightDirection.Down, "down" },
        { EightDirection.Left, "left" },
        { EightDirection.Right, "right" },
        { EightDirection.LeftUp, "left_up"},
        { EightDirection.LeftDown, "left_down"},
        { EightDirection.RightUp, "right_up"},
        { EightDirection.RightDown, "right_down"},
    };


    public override void _Ready()
    {
        base._Ready();
        PerceptionTargets = []; //默认没有观测的对象
        PerceptionArea?.BodyEntered += OnBodyEnteredPerceptionArea;
        PerceptionArea?.BodyExited += OnBodyExitedPerceptionArea;
    }

    /// <summary>
    /// 有Body进入可视区域
    /// </summary>
    /// <param name="node"></param>
    private void OnBodyEnteredPerceptionArea(Node2D node)
    {
        PerceptionTargets.Add(node);
    }

    /// <summary>
    /// 有Body退出可视区域
    /// </summary>
    /// <param name="node"></param>
    private void OnBodyExitedPerceptionArea(Node2D node)
    {
        PerceptionTargets.Add(node);
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        UpdateSprite(); //更新精灵图片
        Shoot();
    }

    /// <summary>
    /// 获取最近的一个观测对象
    /// </summary>
    /// <returns>观测对象</returns>
    private Node2D GetClosedPerceptionTarget()
    {
        if (PerceptionTargets.Count == 0)
        {
            return null;
        }
        var distance = int.MaxValue;
        Node2D selectedNode = null;
        foreach (var item in PerceptionTargets)
        {
            var dist = item.GlobalPosition
                .DistanceTo(GlobalPosition);
            if (dist < distance) selectedNode = item;
        }
        return selectedNode;
    }

    /// <summary>
    /// 更新精灵图片
    /// </summary>
    private void UpdateSprite()
    {
        var closedNode = GetClosedPerceptionTarget();
        if (closedNode != null)
        {
            var angle =
                (closedNode.GlobalPosition - GlobalPosition).Angle();
            AimDir = angle.ToEightDirVector2();
        }
        AnimatedSprite.PlayAnimation(SpriteFrames[AimDir]); //更新当前显示的精灵帧图像
    }

    /// <summary>
    /// 发起射击
    /// </summary>
    public void Shoot()
    {
        var shootDir = AimDir.ToVector2();
        var offset = shootDir * 13f;
        var bullet = new BaseBullet
        {
            Radius = 1f,
            Speed = 120f,
            BulletOwner = BulletOwner.Enemy,
            Velocity = shootDir,
            GlobalPosition = GlobalPosition + offset,
        };
        GetTree().Root.AddChild(bullet);
    }

}
