using System;
using System.Linq;
using Agents.Enemies;
using Godot;
using Utilities;
using Views.Bullets;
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
        if (PerceptionTargets == null)
            PerceptionTargets = [];
        QueueRedraw(); //重新绘制界面
        SetProcessInput(true);
        Agent = new EnemyDefaultAgent<EnemyCharacter>(this);
        PerceptionArea?.BodyEntered += OnBodyEnteredPerceptionArea;
        PerceptionArea?.BodyExited += OnBodyExitedPerceptionArea;
        VisibleOnScreenNotifier.ScreenEntered += OnEnterScreenVisibleRect;
        VisibleOnScreenNotifier.ScreenExited += OnExitScreenVisibleRect;
    }

    /// <summary>
    /// 进入感知区域
    /// </summary>
    /// <param name="node"></param>
    private void OnBodyEnteredPerceptionArea(Node2D node)
    {
        if (node is PlayerCharacter player)
        {
            PerceptionTargets?.Add(player);
            GD.Print("玩家进入敌人可视范围");
        }
    }

    /// <summary>
    /// 退出感知区域
    /// </summary>
    /// <param name="node"></param>
    private void OnBodyExitedPerceptionArea(Node2D node)
    {
        if (node is PlayerCharacter player)
        {
            if (AttackTarget == player)
                AttackTarget = null;
            PerceptionTargets?.Remove(player);
            GD.Print("玩家退出敌人可视范围");
        }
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
        var closedTarget = GetClosedPerceptionTarget();
        if (AttackTarget == null && closedTarget != null)
            AttackTarget = closedTarget;
    }

    public override void _Draw()
    {
        base._Draw();
        if (IsDead) return; //不再绘制血条
        var hpWidthPx = 20f;
        var hpHeightPx = 2f;
        var currentHP = _CurrentHP / HP * hpWidthPx;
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
    /// 获取最近的一个观察对象
    /// </summary>
    /// <returns></returns>
    private Node2D GetClosedPerceptionTarget()
    {
        if (PerceptionTargets == null ||
           PerceptionTargets.Count == 0)
            return null;
        var distance = float.MaxValue;
        Node2D resultNode = null;
        foreach (var node in PerceptionTargets)
        {
            var dist =
                node.GlobalPosition.DistanceTo(GlobalPosition);
            if (dist < distance && dist < AttackRadius)
            {
                resultNode = node;
            }
        }
        return resultNode;
    }

    /// <summary>
    /// 发起攻击
    /// </summary>
    /// <param name="shootDir">射击方向</param>
    public void Shoot(Vector2 shootDir)
    {
        var offset =
            new Vector2(Math.Sign(shootDir.X) * 12f, 4f);
        GetTree().Root.AddChild(new BaseBullet
        {
            Radius = 1f,
            Speed = 120f,
            BulletOwner = BulletOwner.Enemy,
            Velocity = shootDir,
            GlobalPosition = GlobalPosition + offset,
        });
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
