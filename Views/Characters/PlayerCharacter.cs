using System;
using Godot;
using Jojo.Agents.Base;
using Jojo.Globals;
using Jojo.Utilities;
using Jojo.Views.Bullets;

namespace Jojo.Views.Characters;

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
    public double Gravity { get; set; } = 120;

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
    /// 是否已经死亡
    /// </summary>
    private bool _isDead = false;

    /// <summary>
    /// 获取是否已经死亡
    /// </summary>
    /// <value></value>
    public bool IsDead { get => _isDead; }

    /// <summary>
    /// 弹药火力
    /// </summary>
    private BulletPower BulletPower = BulletPower.Base;

    /// <summary>
    /// 玩家状态字段
    /// </summary>
    public PlayerCharacterState PlayerState { get; set; } = PlayerCharacterState.Idle;

    /// <summary>
    /// 是否使用NG，默认：false
    /// </summary>
    /// <value></value>
    public bool UseNG { get => BulletPower == BulletPower.Double; }

    /// <summary>
    /// 玩家已经死亡
    /// </summary>
    public event Action DeadCallback = null;

    /// <summary>
    /// 血量收到伤害
    /// </summary>
    public event Action BloodHurtCallback = null;

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        if (_isDead) return; //如果已经死亡，就直接返回了
        BulletPower = GameConfig.PlayerBulletPower;
        bool onFloor = IsOnFloor();
        var inputDir = Input.GetVector(
            "ui_left", "ui_right", "ui_up", "ui_down");
        var isActionDownPressed = Input.IsActionPressed("ui_down");
        if (!isActionDownPressed) _isCrouching = false;
        if (onFloor &&
            isActionDownPressed &&
            !_isCrouching &&
            PlayerState != PlayerCharacterState.Jump)
        {
            _isCrouching = true;
            PlayerState = PlayerCharacterState.Crouch;
        }
        _isActionDownPressed = onFloor && isActionDownPressed;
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
            var eightDir = inputAngle.ToEightDirVector2();
            switch (eightDir)
            {
                case EightDirection.Right: //右边
                    shootDir = Vector2.Right;
                    newInputFacingDir = Vector2.Right;
                    PlayerState = PlayerCharacterState.Run;
                    break;
                case EightDirection.RightDown: //右下
                    shootDir = new Vector2(1f, 1f);
                    newInputFacingDir = Vector2.Right;
                    PlayerState = PlayerCharacterState.StandDiagDown;
                    break;
                case EightDirection.Down:
                    if (IsOnFloor())
                        PlayerState = PlayerCharacterState.Crouch;
                    break;
                case EightDirection.LeftDown:
                    shootDir = new Vector2(-1f, 1f);
                    newInputFacingDir = Vector2.Left;
                    PlayerState = PlayerCharacterState.StandDiagDown;
                    break;
                case EightDirection.Left:
                    shootDir = Vector2.Left;
                    newInputFacingDir = Vector2.Left;
                    PlayerState = PlayerCharacterState.Run;
                    break;
                case EightDirection.LeftUp:
                    shootDir = new Vector2(-1f, -1f);
                    newInputFacingDir = Vector2.Left;
                    PlayerState = PlayerCharacterState.StandDiagUp;
                    break;
                case EightDirection.Up:
                    shootDir = new Vector2(0f, -1f);
                    PlayerState = PlayerCharacterState.StandLookUp;
                    break;
                case EightDirection.RightUp:
                    shootDir = new Vector2(1f, -1f);
                    newInputFacingDir = Vector2.Right;
                    PlayerState = PlayerCharacterState.StandDiagUp;
                    break;
            }
        }
        switch (PlayerState)
        {
            case PlayerCharacterState.Run:
                AnimatedSprite.PlayAnimation(
                    !_isShootingPressed ? "run" : "run_shoot");
                break;
            case PlayerCharacterState.Jump:
                AnimatedSprite.PlayAnimation("jump", repeat: true);
                break;
            case PlayerCharacterState.Crouch:
                AnimatedSprite.PlayAnimation("crouch_shoot");
                break;
            case PlayerCharacterState.StandLookUp:
                AnimatedSprite.PlayAnimation(
                    !_isShootingPressed ?
                    "stand_looking_up" :
                    "stand_shooting_up");
                break;
            case PlayerCharacterState.StandDiagUp:
                AnimatedSprite.PlayAnimation(
                    !_isShootingPressed ?
                    "stand_looking_up_diag" :
                    (MathF.Abs(input.X) > 0.001f ?
                        "run_shoot_up_diag" : "stand_shooting_up_diag"));
                break;
            case PlayerCharacterState.StandDiagDown:
                AnimatedSprite.PlayAnimation(
                    !_isShootingPressed ?
                    "stand_looking_down_diag" :
                    "stand_shooting_down_diag");
                break;
            case PlayerCharacterState.Idle:
            default:
                AnimatedSprite.PlayAnimation(
                    !_isShootingPressed ? "idle" : "stand_shooting");
                break;
        }
        if (shootDir != Vector2.Zero)
            _shootDir = shootDir;
        _facingDir = newInputFacingDir;
        var isFlipH =
            newInputFacingDir == Vector2.Left;
        AnimatedSprite.FlipH = isFlipH;//更新精灵的朝向问题
        if (_isShootingPressed) Shoot(); //发起射击
    }

    /// <summary>
    /// 发起射击
    /// </summary>
    public void Shoot()
    {
        var offset = Vector2.Zero;
        if (_shootDir == Vector2.Up)
        {
            offset = new Vector2(Math.Sign(_facingDir.X) * 1f, -10f);
        }
        else if (_shootDir == Vector2.Left ||
                 _shootDir == Vector2.Right)
        {
            offset = new Vector2(_facingDir.X * 12f, 4.5f);
        }
        else if (_shootDir == new Vector2(-1, -1) ||
                 _shootDir == new Vector2(1, -1))
        {
            offset = new Vector2(_shootDir.X * 11.8f, _shootDir.Y * 11.5f);
        }
        else if (_shootDir == new Vector2(1, 1) ||
                _shootDir == new Vector2(-1, 1))
        {
            offset = new Vector2(_shootDir.X * 11.8f, _shootDir.Y * 8f);
        }
        if (_isActionDownPressed) offset += new Vector2(0, 6f);
        var bullet = BulletFactory.Create(
            speed: 120f,
            shootDir: _shootDir,
            power: BulletPower,
            owner: BulletOwner.Player,
            position: GlobalPosition + offset
        );
        GetTree().Root.AddChild(bullet);
    }

    /// <summary>
    /// 受到伤害
    /// </summary>
    /// <param name="hurtValue">伤害值</param>
    public void Hurt(float hurtValue)
    {
        var blood = GameConfig.PlayerLifeBlood;
        if (blood > hurtValue)
        {
            // 玩家收到伤害
            GameConfig.PlayerLifeBlood -= hurtValue;
            if (GameConfig.PlayerLifeBlood < 0f)
                GameConfig.PlayerLifeBlood = 0f;
            BloodHurtCallback?.Invoke();
        }
        else
        {
            var currentPosition = GlobalPosition;
            ShowDeadEffect(() =>
            {
                GameConfig.PlayerLifeCount -= 1;
                GameConfig.PlayerLifeBlood = 0f;
                DeadCallback?.Invoke();
                if (GameConfig.PlayerLifeCount <= 0)
                {
                    GD.Print("Game Over");
                    return;
                }
                GameConfig.ResetPlayerLifeBlood();
                _isDead = false;
                PlayerState = PlayerCharacterState.Idle;
                GlobalPosition =
                    new Vector2(currentPosition.X, 0f);
                BodyCollisionShape
                    ?.SetDeferred("Disabled", false);
                AnimatedSprite?.PlayAnimation("idle");
            }); //显示死亡效果
        }
    }

    /// <summary>
    /// 显示死亡效果
    /// </summary>
    public void ShowDeadEffect(Action finish = null)
    {
        if (_isDead) return;
        _isDead = true;
        // PlayerState = PlayerCharacterState.Dead;
        BodyCollisionShape
            ?.SetDeferred("Disabled", true);
        if (finish != null)
            AnimatedSprite?.AnimationFinished += finish;
        AnimatedSprite?.PlayAnimation("dead");
    }
}
