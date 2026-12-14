using System;
using Godot;

public partial class MainScene : Node2D
{

    [Export]
    Camera2D Camera;

    [Export]
    Node2D EnemyNode;

    [Export]
    Parallax2D ParallaxBg;

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        if (EnemyNode != null &&
            IsInstanceValid(EnemyNode))
        {
            Camera.GlobalPosition = EnemyNode.GlobalPosition;
        }
    }

}
