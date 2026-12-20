using System;
using Godot;
using Jojo.Agents.Base;
using Utilities;
using Views.Bullets;
using Views.Characters;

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
    private bool _isShootingPressed = false;

    /// <summary>
    /// 朝向信息
    /// </summary>
    private Vector2 _facingDir = Vector2.Right;

    /// <summary>
    /// 射击方向
    /// </summary>
    private Vector2 _shootDir = Vector2.Zero;

    /// <summary>
    /// 是否按下了下方向键盘
    /// </summary>
    private bool _isActionDownPressed = false;

    /// <summary>
    /// 是否已经趴下身子
    /// </summary>
    private bool _isCrouching = false;

    /// <summary>
    /// 玩家状态字段
    /// </summary>
    public PlayerCharacterState PlayerState { get; set; } = PlayerCharacterState.Idle;

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        bool onFloor = IsOnFloor();
        var inputDir = Input.GetVector(
            "ui_left", "ui_right", "ui_up", "ui_down");
        var isActionDownPressed = Input.IsActionPressed("ui_down");
        if (!isActionDownPressed) _isCrouching = false;
        if (isActionDownPressed &&
            !_isCrouching &&
            PlayerState != PlayerCharacterState.Jump)
        {
            _isCrouching = true;
            PlayerState = PlayerCharacterState.Crouch;
        }
        _isActionDownPressed = isActionDownPressed;
        _isShootingPressed = Input.IsActionJustPressed("ui_shoot");
        bool jumpJustPressed = Input.IsActionJustPressed("ui_jump");
        if (onFloor) _jumpCount = 0; // 落地重置跳跃次数
        if (jumpJustPressed && _jumpCount < MaxJumpCount) // 跳跃判定
        {
            PlayerState = PlayerCharacterState.Jump;
            _jumpCount++;
            Velocity = new Vector2(Velocity.X, -JumpForce);
        }
        if (_isActionDownPressed) Velocity = Vector2.Zero;
        else
        {
            if (!onFloor)
                Velocity += new Vector2(0, (float)Gravity * (float)delta);
            Velocity = new Vector2(inputDir.X * (float)Speed, Velocity.Y);
        }
        MoveAndSlide();
        UpdateSpriteState(input: inputDir); //更新精灵状态
    }

    /// <summary>
    /// 更新精灵状态
    /// </summary>
    public void UpdateSpriteState(Vector2 input)
    {
        var shootDir = Vector2.Zero;
        var newInputFacingDir = _facingDir;
        if (input.LengthSquared() < 0.001f)
        {
            _shootDir = _facingDir;
            PlayerState = PlayerCharacterState.Idle;
        }
        else
        {
            var inputAngle = input.Angle();
            if (inputAngle >= -MathF.PI / 8 && inputAngle < MathF.PI / 8) //右边
            {
                shootDir = Vector2.Right;
                newInputFacingDir = Vector2.Right;
                PlayerState = PlayerCharacterState.Run;
            }
            else if (inputAngle >= MathF.PI / 8 && inputAngle < 3 * MathF.PI / 8) //右下
            {
                shootDir = new Vector2(1f, 1f);
                newInputFacingDir = Vector2.Right;
                PlayerState = PlayerCharacterState.StandDiagDown;
            }
            else if (inputAngle >= 3 * MathF.PI / 8 && inputAngle < 5 * MathF.PI / 8) //下
            {
                PlayerState = PlayerCharacterState.Crouch;
            }
            else if (inputAngle >= 5 * MathF.PI / 8 && inputAngle < 7 * MathF.PI / 8) //左下
            {
                shootDir = new Vector2(-1f, 1f);
                newInputFacingDir = Vector2.Left;
                PlayerState = PlayerCharacterState.StandDiagDown;
            }
            else if ((inputAngle >= 7 * MathF.PI / 8 && inputAngle < MathF.PI) ||
                (inputAngle >= -MathF.PI && inputAngle < -7 * MathF.PI / 8)) //左
            {
                shootDir = Vector2.Left;
                newInputFacingDir = Vector2.Left;
                PlayerState = PlayerCharacterState.Run;
            }
            else if (inputAngle >= -7 * MathF.PI / 8 && inputAngle < -5 * MathF.PI / 8) //左上
            {
                shootDir = new Vector2(-1f, -1f);
                newInputFacingDir = Vector2.Left;
                PlayerState = PlayerCharacterState.StandDiagUp;
            }
            else if (inputAngle >= -5 * MathF.PI / 8 && inputAngle < -3 * MathF.PI / 8) //上
            {
                shootDir = new Vector2(0f, -1f);
                PlayerState = PlayerCharacterState.StandLookUp;
            }
            else if (inputAngle >= -3 * MathF.PI / 8 && inputAngle < -MathF.PI / 8) //右上
            {
                shootDir = new Vector2(1f, -1f);
                newInputFacingDir = Vector2.Right;
                PlayerState = PlayerCharacterState.StandDiagUp;
            }
        }
        switch (PlayerState)
        {
            case PlayerCharacterState.Run:
                if (!_isShootingPressed)
                    AnimatedSprite.PlayAnimation("run");
                else AnimatedSprite.PlayAnimation("run_shoot");
                break;
            case PlayerCharacterState.Jump:
                AnimatedSprite.PlayAnimation("jump");
                break;
            case PlayerCharacterState.Crouch:
                AnimatedSprite.PlayAnimation("crouch_shoot");
                break;
            case PlayerCharacterState.StandLookUp:
                if (!_isShootingPressed)
                    AnimatedSprite.PlayAnimation("stand_looking_up");
                else AnimatedSprite.PlayAnimation("stand_shooting_up");
                break;
            case PlayerCharacterState.StandDiagUp:
                if (!_isShootingPressed)
                    AnimatedSprite.PlayAnimation("stand_looking_up_diag");
                else AnimatedSprite.PlayAnimation("stand_shooting_up_diag");
                break;
            case PlayerCharacterState.StandDiagDown:
                if (!_isShootingPressed)
                    AnimatedSprite.PlayAnimation("stand_looking_down_diag");
                else AnimatedSprite.PlayAnimation("stand_shooting_down_diag");
                break;
            case PlayerCharacterState.Idle:
            default:
                if (!_isShootingPressed)
                    AnimatedSprite.PlayAnimation("idle");
                else AnimatedSprite.PlayAnimation("stand_shooting");
                break;
        }
        if (shootDir != Vector2.Zero)
            _shootDir = shootDir;
        _facingDir = newInputFacingDir;
        AnimatedSprite.FlipH = newInputFacingDir == Vector2.Left; //更新精灵的朝向问题
        if (_isShootingPressed) Shoot(); //发起射击
    }

    /// <summary>
    /// 发起射击
    /// </summary>
    public void Shoot()
    {
        var offset = new Vector2(_facingDir.X * 12f, 4.5f);
        if (_isActionDownPressed)
            offset += new Vector2(0, 6f);
        var bullet = new BaseBullet
        {
            Radius = 1f,
            Speed = 120f,
            BulletOwner = BulletOwner.Player,
            Velocity = _shootDir,
            GlobalPosition = GlobalPosition + offset,
        };
        GetTree().Root.AddChild(bullet);
    }

}
