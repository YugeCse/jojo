using System;
using Agents.Enemies;
using Godot;
using Utilities;
using Views.Characters;

/// <summary>
/// 敌人角色对象类
/// </summary>
public partial class EnemyCharacter : EnemyCharacterBody2D
{
    EnemyDefaultAgent<EnemyCharacter> Agent;

    public override void _Ready()
    {
        base._Ready();
        if (Speed <= 0) Speed = 80.0;
        if (Gravity <= 0) Gravity = -98.0;
        SetProcessInput(true);
        Agent = new EnemyDefaultAgent<EnemyCharacter>(this);
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        Agent?.Update(delta);
        var dir = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down")
            .To4DirectionVector2();
        var newDir = new Vector2(dir.X, 0f);
        if (!IsOnFloor())
            newDir.Y = -1.0f * (float)Gravity;
        else newDir.Y = dir.Y;
        Velocity = new Vector2(newDir.X * (float)Speed, newDir.Y);
        MoveAndSlide();
    }

}
