#nullable enable

using Godot;
using System;

namespace Jojo.Views.MapTiles;

/// <summary>
/// 动态地块
/// </summary>
public partial class MovableFloor : AnimatableBody2D
{

    /// <summary>
    /// 移动速度
    /// </summary>
    [Export]
    public float MoveSpeed { get; private set; } = 60;

    /// <summary>
    /// 目标位置标记点位
    /// </summary>
    [Export]
    private Marker2D? TargetMarker;

    /// <summary>
    /// 是否往前移动
    /// </summary>
    private bool _movingForward = true;

    /// <summary>
    /// 起始点
    /// </summary>
    private Vector2 _startPosition = Vector2.Zero;

    /// <summary>
    /// 目标点位
    /// </summary>
    private Vector2 _targetPosition = Vector2.Zero;

    /// <summary>
    /// 移动方向
    /// </summary>
    [Export]
    public Vector2 MoveDir { get; private set; } = Vector2.Right;

    public override void _Ready()
    {
        base._Ready();
        _startPosition = GlobalPosition;
        _targetPosition =
            TargetMarker?.GlobalPosition ?? Vector2.Zero;
        var offset = _targetPosition - _startPosition;
        MoveDir = offset.X > 0f ? Vector2.Right : Vector2.Left;
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        if (TargetMarker == null) return;
        float distance = MoveSpeed * (float)delta;
        GlobalPosition = GlobalPosition.MoveToward(
            _movingForward ? _targetPosition : _startPosition,
            distance
        );
        if (GlobalPosition.IsEqualApprox(_movingForward
                                              ? _targetPosition
                                              : _startPosition))
        {
            _movingForward = !_movingForward;
        }
    }

}
