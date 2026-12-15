using System;
using Godot;

/// <summary>
/// 主场景
/// </summary>
public partial class MainScene : Node2D
{

    /// <summary>
    /// 相机对象
    /// </summary>
    [Export]
    Camera2D Camera;

    /// <summary>
    /// 玩家对象
    /// </summary>
    [Export]
    Node2D PlayerCharacter;

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        if (PlayerCharacter != null &&
            IsInstanceValid(PlayerCharacter))
        {
            Camera.GlobalPosition = PlayerCharacter.GlobalPosition;
        }
    }

}
