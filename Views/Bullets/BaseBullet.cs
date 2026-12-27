using System;
using Godot;
using Views.Collisions;

namespace Views.Bullets;

/// <summary>
/// 子弹基类
/// </summary>
[GlobalClass]
public partial class BaseBullet : Area2D
{

    /// <summary>
    /// 碰撞形状对象
    /// </summary>
    [Export]
    public CollisionShape2D CollisionShape { get; set; }

    /// <summary>
    /// 子弹速度
    /// </summary>
    [Export]
    public float Speed { get; set; } = 180;

    /// <summary>
    /// 速度向量
    /// </summary>
    [Export]
    public Vector2 Velocity { get; set; } = Vector2.Zero;

    /// <summary>
    /// 打击血量，默认：10
    /// </summary>
    [Export]
    public float HitBlood { get; set; } = 10;

    /// <summary>
    /// 子弹绘制的半径
    /// </summary>
    [Export]
    public virtual float Radius
    {
        get;
        set
        {
            field = value;
            CollisionShape?.Shape = new CircleShape2D
            {
                Radius = value,
            };
        }
    } = 4;

    /// <summary>
    /// 子弹绘制的颜色
    /// </summary>
    [Export]
    public virtual Color Color { get; set; } = Colors.White;

    /// <summary>
    /// 子弹的拥有者
    /// </summary>
    [Export]
    public BulletOwner BulletOwner { get; set; } = BulletOwner.Player;

    public override void _Ready()
    {
        base._Ready();
        #region 设置碰撞层信息
        SetCollisionLayerValue(
            GlobalCollisionLayer.FLOOR, false);
        SetCollisionLayerValue(
            GlobalCollisionLayer.FLOOR, false);
        SetCollisionLayerValue(
            GlobalCollisionLayer.BULLET, true);
        SetCollisionMaskValue(
            BulletOwner == BulletOwner.Player ?
            GlobalCollisionLayer.ENEMY :
            GlobalCollisionLayer.PLAYER, true);
        SetCollisionMaskValue(GlobalCollisionLayer.FLOOR, false);
        #endregion
        BodyEntered += OnBodyEntered; //处理Body和子弹发生碰撞的逻辑
        #region 添加子弹的碰撞形状对象
        CollisionShape = new CollisionShape2D
        {
            Shape = new CircleShape2D
            {
                Radius = Radius
            }
        };
        AddChild(CollisionShape);
        #endregion
        #region 添加子弹离开屏幕后的处理
        var visibleOnScreenNotifier
            = new VisibleOnScreenNotifier2D();
        visibleOnScreenNotifier.ScreenExited += () =>
        {
            Velocity = Vector2.Zero;
            QueueFree();
        };
        AddChild(visibleOnScreenNotifier);
        #endregion
    }

    /// <summary>
    /// Body进入子弹的Area的范围，发生碰撞处理
    /// </summary>
    /// <param name="node"></param>
    public virtual void OnBodyEntered(Node2D node)
    {
        if (node is PlayerCharacter &&
            BulletOwner == BulletOwner.Enemy)
        {
            ShowBulletImpactEffect(); //显示子弹撞击效果
            GD.Print("敌人子弹与玩家发生碰撞💥");
        }
        else if (BulletOwner == BulletOwner.Player)
        {
            var power = this is PowerBullet
                ? BulletPower.Double : BulletPower.Base;
            var hurtValue =
                BulletPowerUtility.GetHurtValue(power: power);
            switch (node)
            {
                case EnemyCharacter enemyNode:
                    enemyNode.Hurt(hurtValue); //显示死亡效果
                    break;
                case EnemyTurretCharacter turretNode:
                    turretNode.Hurt(hurtValue); //显示死亡效果
                    break;
            }
            ShowBulletImpactEffect(); //显示子弹撞击效果
            GD.Print("玩家子弹与敌人发生碰撞💥");
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        GlobalPosition += Velocity * (float)delta * (float)Speed;
    }

    public override void _Draw()
    {
        base._Draw();
        DrawCircle(Vector2.Zero, Radius, Color, antialiased: true);
    }

    /// <summary>
    /// 显示子弹撞击效果
    /// </summary>
    public void ShowBulletImpactEffect()
    {
        var rootNode = GetTree().Root;
        var targetPosition = GlobalPosition;
        Velocity = Vector2.Zero;
        SetDeferred("monitoring", false);
        SetDeferred("monitorable", false);
        CollisionShape
            ?.SetDeferred("Disabled", true);
        QueueFree(); //下帧从节点中删除
        var animatedSprite = new AnimatedSprite2D
        {
            GlobalPosition = targetPosition,
            SpriteFrames = ResourceLoader
                .Load("res://Assets/Resources/bullet_impact.tres") as SpriteFrames
        };
        rootNode.AddChild(animatedSprite);
        animatedSprite.Animation = "default";
        animatedSprite.AnimationFinished += () =>
        {
            //动画结束就删除这个节点
            animatedSprite.QueueFree();
        };
        animatedSprite.Play(); //开始播放动画
    }

}
