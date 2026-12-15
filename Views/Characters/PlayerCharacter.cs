using System;
using Godot;
using Jojo.Agents.Base;
using Utilities;

/// <summary>
/// 玩家对象
/// </summary>
public partial class PlayerCharacter : CharacterBody2D, IActor
{
    /// <summary>
    /// 动画精灵
    /// </summary>
    [Export]
    public AnimatedSprite2D AnimatedSprite;

    /// <summary>
    /// 身体碰撞形状
    /// </summary>
    [Export]
    public CollisionShape2D BodyCollisionShape;

    /// <summary>
    /// 移动速度
    /// </summary>
    [Export]
    public double Speed { get; set; } = 70;

    /// <summary>
    /// 地球重力
    /// </summary>
    [Export]
    public double Gravity { get; set; } = 98;

    /// <summary>
    /// 跳跃速度
    /// </summary>
    [Export]
    public float JumpForce = 90;

    /// <summary>
    /// 最大跳跃次数
    /// </summary>
    [Export]
    public int MaxJumpCount = 2;

    /// <summary>
    /// 已跳跃次数
    /// </summary>
    private int _jumpCount;

    /// <summary>
    /// 朝向信息
    /// </summary>
    private Vector2 _facingDir = Vector2.Right;

    public override void _Ready()
    {
        base._Ready();
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        var inputDir = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
        bool jumpJustPressed = Input.IsActionJustPressed("ui_jump");
        bool onFloor = IsOnFloor();
        // 落地重置跳跃次数
        if (onFloor) _jumpCount = 0;
        // 跳跃判定
        if (jumpJustPressed && _jumpCount < MaxJumpCount)
        {
            _jumpCount++;
            Velocity = new Vector2(Velocity.X, -JumpForce);
        }
        // 重力
        if (!onFloor)
        {
            Velocity += new Vector2(0, (float)Gravity * (float)delta);
        }
        // 水平移动
        Velocity = new Vector2(inputDir.X * (float)Speed, Velocity.Y);
        MoveAndSlide();
        var dir4Vector = inputDir.To4DirectionVector2();
        if (dir4Vector == Vector2.Left ||
            dir4Vector == Vector2.Right)
        {
            _facingDir = dir4Vector;
        }
        UpdateAnimatedSprite(); //更新精灵动画
    }

    /// <summary>
    /// 更新精灵动画
    /// </summary>
    public void UpdateAnimatedSprite()
    {
        if (_jumpCount > 0 && _jumpCount < MaxJumpCount)
        {
            if (AnimatedSprite.Animation != "jump")
            {
                AnimatedSprite.Animation = "jump";
                AnimatedSprite.Play();
            }
        }
        else if (MathF.Abs(Velocity.X) > 0.001f)
        {
            if (AnimatedSprite.Animation != "run")
            {
                AnimatedSprite.Animation = "run";
                AnimatedSprite.Play();
            }
        }
        else
        {
            if (AnimatedSprite.Animation != "idle")
            {
                AnimatedSprite.Animation = "idle";
                AnimatedSprite.Play();
            }
        }
        AnimatedSprite.FlipH = _facingDir == Vector2.Left;
    }

}
