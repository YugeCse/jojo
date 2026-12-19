using System;
using Godot;
using Jojo.Agents.Base;
using Utilities;
using Views.Bullets;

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
    /// 是否正在发射子弹
    /// </summary>
    private bool _isShooting = false;

    /// <summary>
    /// 朝向信息
    /// </summary>
    private Vector2 _facingDir = Vector2.Right;

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        var inputDir = Input.GetVector(
            "ui_left", "ui_right", "ui_up", "ui_down");
        bool jumpJustPressed = Input.IsActionJustPressed("ui_jump");
        _isShooting = Input.IsActionJustPressed("ui_shoot");
        bool onFloor = IsOnFloor();
        if (onFloor) _jumpCount = 0; // 落地重置跳跃次数
        if (jumpJustPressed && _jumpCount < MaxJumpCount) // 跳跃判定
        {
            _jumpCount++;
            Velocity = new Vector2(Velocity.X, -JumpForce);
        }
        if (!onFloor)
            Velocity += new Vector2(0, (float)Gravity * (float)delta);
        adjustFacingDir(input: inputDir); //调整面朝方向
        Velocity = new Vector2(inputDir.X * (float)Speed, Velocity.Y);
        UpdateAnimatedSprite(); //更新精灵动画
        MoveAndSlide();
        if (_isShooting) Shoot(); //发起射击
    }

    /// <summary>
    /// 调整面朝方向
    /// </summary>
    /// <param name="input">输入的方向</param>
    public void adjustFacingDir(Vector2 input)
    {
        var output = input.To4DirectionVector2();
        if (output == Vector2.Left || output == Vector2.Right)
        {
            _facingDir = output;
        }
    }

    /// <summary>
    /// 更新精灵动画
    /// </summary>
    public void UpdateAnimatedSprite()
    {
        var isOnFloor = IsOnFloor();
        if (_jumpCount > 0 && _jumpCount < MaxJumpCount)
        {
            AnimatedSprite.PlayAnimation("jump");
        }
        else if (MathF.Abs(Velocity.X) > 0.001f)
        {
            if (!_isShooting)
                AnimatedSprite.PlayAnimation("run");
            else AnimatedSprite.PlayAnimation("run_shoot");
        }
        else if (isOnFloor && Velocity.Y > 0f)
        {
            GD.Print("crouch state");
            if (!_isShooting)
                AnimatedSprite.PlayAnimation("crouch");
            else AnimatedSprite.PlayAnimation("crouch_shoot");
        }
        else
        {
            if (!_isShooting)
                AnimatedSprite.PlayAnimation("idle");
            else AnimatedSprite.PlayAnimation("stand_shooting");
        }
        AnimatedSprite.FlipH = _facingDir == Vector2.Left;
    }

    /// <summary>
    /// 发起射击
    /// </summary>
    public void Shoot()
    {
        var offset = new Vector2(_facingDir.X * 12f, 4.5f);
        var bullet = new BaseBullet
        {
            Radius = 1f,
            Speed = 120f,
            BulletOwner = BulletOwner.Player,
            Velocity = _facingDir,
            GlobalPosition = GlobalPosition + offset,
        };
        GetTree().Root.AddChild(bullet);
    }

}
