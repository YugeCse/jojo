using Godot;
using Jojo.Views.Huds;

namespace Jojo.Views.Scenes;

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

    /// <summary>
    /// 道具容器
    /// </summary>
    [Export]
    Node2D PropsContainer;

    /// <summary>
    /// 玩家HUD显示面板
    /// </summary>
    [Export]
    HeroHud PlayerHudDisplay;

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        if (PlayerCharacter != null &&
            IsInstanceValid(PlayerCharacter))
        {
            Camera.GlobalPosition =
                PlayerCharacter.GlobalPosition;
        }
        PlayerHudDisplay?.UpdateLifeCount(2);
    }

    /// <summary>
    /// 添加道具节点到容器
    /// </summary>
    /// <param name="child">道具节点</param>
    private void AddChildToPropsContainer(Node2D child) => PropsContainer?.AddChild(child);

}
