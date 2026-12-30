using Godot;
using Jojo.Views.Characters;

namespace Jojo.Views.Props;

/// <summary>
/// 弹药道具
/// </summary>
public partial class AmmoProp : PropArea2D
{

    public override void OnBodyEntered(Node2D node)
    {
        if (node is PlayerCharacter)
        {
            GD.Print("与玩家发生了碰撞");
        }
    }

}
