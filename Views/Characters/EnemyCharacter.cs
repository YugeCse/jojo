using System;
using Agents.Enemies;
using Godot;
using Utilities;
using Views.Characters;

// namespace Views.Characters;

/// <summary>
/// 敌人角色对象类
/// </summary>
public partial class EnemyCharacter : EnemyCharacterBody2D
{
    /// <summary>
    /// 在屏幕上是否可见的检测节点
    /// </summary>
    [Export]
    public VisibleOnScreenNotifier2D VisibleOnScreenNotifier;

    /// <summary>
    /// 敌人代理对象
    /// </summary>
    public EnemyDefaultAgent<EnemyCharacter> Agent;

    /// <summary>
    /// 血量-HP
    /// </summary>
    public float HP { get; set; } = 100;

    /// <summary>
    /// 当前血量
    /// </summary>
    private float _CurrentHP = 0;

    /// <summary>
    /// 是否已经死亡
    /// </summary>
    public bool IsDead { get; set; } = false;

    public override void _Ready()
    {
        base._Ready();
        _CurrentHP = HP; //赋值当前的总血量
        if (Speed <= 0) Speed = 80.0;
        if (Gravity <= 0) Gravity = 98.0;
        SetProcessInput(true);
        Agent = new EnemyDefaultAgent<EnemyCharacter>(this);
        VisibleOnScreenNotifier.ScreenEntered += OnEnterScreenVisibleRect;
        VisibleOnScreenNotifier.ScreenExited += OnExitScreenVisibleRect;
    }

    /// <summary>
    /// 进入屏幕可见区域
    /// </summary>
    private void OnEnterScreenVisibleRect()
    {
        SetProcess(true);
        SetPhysicsProcess(true);
        BodyCollisionShape?.Disabled = false;
        PerceptionAreaShape?.Disabled = false;
    }

    /// <summary>
    /// 离开屏幕可见区域
    /// </summary>
    private void OnExitScreenVisibleRect()
    {
        SetProcess(false);
        SetPhysicsProcess(false);
        BodyCollisionShape?.Disabled = true;
        PerceptionAreaShape?.Disabled = true;
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        if (IsDead || IsDamage()) return;
        Agent?.Update(delta);
        Velocity = new Vector2(Velocity.X,
            !IsOnFloor() ? Velocity.Y + (float)(Gravity * delta) : Velocity.Y);
        UpdateAnimatedSprite(); //更新动画精灵
        MoveAndSlide();
    }

    public override void _Draw()
    {
        base._Draw();
        if (IsDead) return; //不再绘制血条
        var hpWidthPx = 20f;
        var hpHeightPx = 2f;
        var currentHP = _CurrentHP / HP * hpWidthPx;
        GD.Print($"CurrentHP = {currentHP}");
        var hpPosition = Vector2.Zero + new Vector2(-hpWidthPx / 2f, -16f);
        DrawRect(new Rect2(hpPosition, new Vector2(currentHP, hpHeightPx - 1)), Colors.DarkRed);
        DrawRect(new Rect2(hpPosition, new Vector2(hpWidthPx, hpHeightPx)), Colors.Black, filled: false);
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
            !IsInstanceValid(AnimatedSprite))
        {
            return;
        }
        string animName = targetAnimName ??
             Agent.AiState switch
             {
                 EnemyAiState.None => "idle",
                 EnemyAiState.Patrol => "run",
                 EnemyAiState.Investigate => "run",
                 EnemyAiState.Attack => "shoot",
                 _ => "idle"
             };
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

    /// <summary>
    /// 被攻击，收到伤害
    /// </summary>
    /// <param name="hurtHP">血量</param>
    public void Hurt(float hurtHP)
    {
        if (IsDead)
        {
            _CurrentHP = 0f;
            QueueRedraw();
            return;
        }
        var leftHP = _CurrentHP - hurtHP;
        _CurrentHP = leftHP < 0f ? 0f : leftHP;
        QueueRedraw(); //重新绘制界面
        if (_CurrentHP > 0f) return;
        IsDead = true;
        ShowDeadEffect(); //显示死亡效果
    }

    /// <summary>
    /// 显示死亡效果
    /// </summary>
    public void ShowDeadEffect()
    {
        if (Agent != null) Agent = null;
        Velocity = Vector2.Zero; //清空速度
        PerceptionArea?.ActiveMonitor(false);
        BodyCollisionShape?.SetDeferred("Disabled", false);
        AnimatedSprite.AnimationFinished += QueueFree;
        AnimatedSprite.PlayAnimation("dead"); //播放死亡动画
    }
}
