#nullable enable

using Godot;
using System;

/// <summary>
/// 动态地块
/// </summary>
public partial class MovableFloor : StaticBody2D
{

    /// <summary>
    /// 移动速度
    /// </summary>
    [Export]
    public float MoveSpeed { get; private set; } = 60;

    /// <summary>
    /// 移动方向
    /// </summary>
    [Export]
    public Vector2 MoveDir { get; private set; } = Vector2.Left;

    /// <summary>
    /// 目标位置标记点位
    /// </summary>
    [Export]
    private Marker2D? TargetMarker;

    private bool _isAttackTarget = false;

    private Vector2 _targetPosition = Vector2.Zero;

    private Vector2 _initialPosition = Vector2.Zero;

    public override void _Ready()
    {
        base._Ready();
        _initialPosition = GlobalPosition;
        _targetPosition = TargetMarker?.GlobalPosition ?? Vector2.Zero;
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        if (TargetMarker == null) return;
        var targetPosition =
            TargetMarker.GlobalPosition;
        GlobalPosition += MoveDir * MoveSpeed * (float)delta;
        _isAttackTarget = MoveDir == Vector2.Left
            ? GlobalPosition <= _initialPosition
            : GlobalPosition >= targetPosition;
        if (_isAttackTarget)
        {
            _isAttackTarget = false;
            _targetPosition = MoveDir == Vector2.Left
                ? _initialPosition : targetPosition;
            MoveDir = -MoveDir; //方向往反方向执行
        }
    }

}
