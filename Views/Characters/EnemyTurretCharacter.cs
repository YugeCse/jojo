using Godot;
using Jojo.Utilities;
using Jojo.Views.Bullets;

namespace Jojo.Views.Characters;

/// <summary>
/// 敌人坦克角色
/// </summary>
public partial class EnemyTurretCharacter : EnemyCharacterBody2D
{

    /// <summary>
    /// 在屏幕上是否可见的通知组建
    /// </summary>
    [Export]
    public VisibleOnScreenNotifier2D VisibleOnScreenNotifier;

    /// <summary>
    /// 当前是否已经死亡
    /// </summary>
    private bool _isDead = false;

    /// <summary>
    /// 是否已经死亡
    /// </summary>
    /// <value></value>
    public bool IsDead { get => _isDead; }

    /// <summary>
    /// 当前血量
    /// </summary>
    private float _currentHP = 200f;

    /// <summary>
    /// 射击冷却时间
    /// </summary>
    [Export]
    public float CooldownTime = 0.8f;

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

    /// <summary>
    /// 射击冷却时间记录变量
    /// </summary>
    private float shootTimeRecord = 0f;

    public override void _Ready()
    {
        base._Ready();
        PerceptionTargets = []; //默认没有观测的对象
        PerceptionArea?.Visible = true;
        PerceptionArea?.BodyEntered += OnBodyEnteredPerceptionArea;
        PerceptionArea?.BodyExited += OnBodyExitedPerceptionArea;
        VisibleOnScreenNotifier?.ScreenEntered += OnScreenEntered;
        VisibleOnScreenNotifier?.ScreenExited += OnScreenExited;
    }

    /// <summary>
    /// 有Body进入可视区域
    /// </summary>
    /// <param name="node"></param>
    private void OnBodyEnteredPerceptionArea(Node2D node) =>
        PerceptionTargets.Add(node);

    /// <summary>
    /// 有Body退出可视区域
    /// </summary>
    /// <param name="node"></param>
    private void OnBodyExitedPerceptionArea(Node2D node) =>
        PerceptionTargets.Remove(node);

    /// <summary>
    /// 进入屏幕可见区域
    /// </summary>
    private void OnScreenEntered()
    {
        SetProcess(true);
        SetPhysicsProcess(true);
    }

    /// <summary>
    /// 离开屏幕可见区域
    /// </summary>
    private void OnScreenExited()
    {
        SetProcess(false);
        SetPhysicsProcess(false);
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        UpdateSprite(delta: delta); //更新精灵图片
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
    private void UpdateSprite(double delta)
    {
        if (_isDead) return; //如果Die了，无需执行下面的逻辑
        shootTimeRecord -= (float)delta;
        var closedNode = GetClosedPerceptionTarget();
        if (closedNode != null)
        {
            var dist =
                closedNode.GlobalPosition.DistanceTo(GlobalPosition);
            if (shootTimeRecord <= 0f && dist <= AttackRadius)
            {
                Shoot(); //发起射击
                shootTimeRecord = CooldownTime;
                return;
            }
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
        var shootSpeed = Speed;
        var bullet = new BaseBullet
        {
            Radius = 1f,
            Speed = (float)shootSpeed,
            BulletOwner = BulletOwner.Enemy,
            Velocity = shootDir,
            GlobalPosition = GlobalPosition + offset,
        };
        GetTree().Root.AddChild(bullet);
    }

    /// <summary>
    /// 被攻击，收到伤害
    /// </summary>
    /// <param name="hurtHP">血量</param>
    public void Hurt(float hurtHP)
    {
        if (_isDead)
        {
            _currentHP = 0f;
            QueueRedraw();
            return;
        }
        var leftHP = _currentHP - hurtHP;
        _currentHP = leftHP < 0f ? 0f : leftHP;
        QueueRedraw(); //重新绘制界面
        if (_currentHP > 0f) return;
        _isDead = true;
        BodyCollisionShape
            ?.SetDeferred("disabled", true);
        PerceptionArea
            ?.SetDeferred("monitoring", false);
        PerceptionArea
            ?.SetDeferred("monitorable", false);
        AnimatedSprite.PlayAnimation("broken"); //更新当前显示的精灵帧图像
    }

}
