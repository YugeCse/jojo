using System;
using Agents.Enemies;
using Godot;
using Views.Characters;

public partial class EnemyCharacter : EnemyCharacterBody2D
{
    EnemyDefaultAgent<EnemyCharacter> Agent;

    public override void _Ready()
    {
        base._Ready();
        Agent = new EnemyDefaultAgent<EnemyCharacter>(this);
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        Agent?.Update(delta);
        var dir = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
        Velocity = dir * 200f;
        MoveAndSlide();
    }

}
