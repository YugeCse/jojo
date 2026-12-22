using System;
using System.Numerics;
using Godot;

namespace Jojo.Utilities;

/// <summary>
/// 瞄准方向枚举
/// </summary>
public enum EightDirection
{

    Up,

    Left,

    Right,

    Down,

    LeftUp,

    LeftDown,

    RightUp,

    RightDown
}

/// <summary>
/// 对弧度处理转化为8个方向
/// </summary>
public static class EightDirectionUtility
{

    /// <summary>
    /// 弧度转为8个方向信息
    /// </summary>
    /// <param name="angle">弧度值</param>
    /// <returns></returns>
    public static EightDirection ToEightDirVector2(this float angle)
    {
        var dir = EightDirection.Left;
        switch (angle) //右边
        {
            case >= -MathF.PI / 8f and < MathF.PI / 8f:
                dir = EightDirection.Right;
                break;
            case >= MathF.PI / 8f and < MathF.PI / 8f * 3f:
                dir = EightDirection.RightDown;
                break;
            case >= MathF.PI / 8f * 3f and < MathF.PI / 8f * 5f:
                dir = EightDirection.Down;
                break;
            case >= MathF.PI / 8f * 5f and < MathF.PI / 8f * 7f:
                dir = EightDirection.LeftDown;
                break;
            case >= MathF.PI / 8f * 7f and < MathF.PI:
            case >= -MathF.PI and < -MathF.PI / 8f * 7f:
                dir = EightDirection.Left;
                break;
            case >= -MathF.PI / 8f * 7f and < -MathF.PI / 8f * 5f:
                dir = EightDirection.LeftUp;
                break;
            case >= -MathF.PI / 8f * 5f and < -MathF.PI / 8f * 3f:
                dir = EightDirection.Up;
                break;
            case >= -MathF.PI / 8f * 3f and < -MathF.PI / 8f:
                dir = EightDirection.RightUp;
                break;
        }
        return dir;
    }

    /// <summary>
    /// 从8个方向中获取向量信息
    /// </summary>
    /// <param name="dir">方向</param>
    /// <returns>对应的向量</returns>
    /// <exception cref="NotImplementedException"></exception>
    public static Godot.Vector2 ToVector2(this EightDirection dir)
    {
        return dir switch
        {
            EightDirection.Up => Godot.Vector2.Up,
            EightDirection.Right => Godot.Vector2.Right,
            EightDirection.Down => Godot.Vector2.Down,
            EightDirection.Left => Godot.Vector2.Left,
            EightDirection.LeftUp => new Godot.Vector2(-1f, -1f),
            EightDirection.RightUp => new Godot.Vector2(1f, -1f),
            EightDirection.RightDown => new Godot.Vector2(1f, 1f),
            EightDirection.LeftDown => new Godot.Vector2(-1f, 1f),
            _ => throw new NotImplementedException(),
        };
    }

}
