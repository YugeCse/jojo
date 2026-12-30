
using System;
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
/// Vector2扩展类
/// </summary>
public static class Vector2Extensions
{
    extension(Vector2 vector)
    {

        /// <summary>
        /// 转移成四向Vector2
        /// </summary>
        /// <param name="vector"></param>
        /// <returns>对应四向的Vector2</returns>
        public Vector2 To4DirVector2()
        {
            var dir = vector;
            if (!dir.IsNormalized())
                dir = dir.Normalized();
            if (!(dir == Vector2.Left ||
                  dir == Vector2.Right ||
                  dir == Vector2.Up ||
                  dir == Vector2.Down))
            {
                dir = (dir.X > dir.Y) ?
                    new Vector2(dir.X, 0f) : new Vector2(0f, dir.Y);
            }
            return dir;
        }

    }

    extension(float angle)
    {

        /// <summary>
        /// 弧度转为8个方向信息
        /// </summary>
        /// <param name="angle">弧度值</param>
        /// <returns></returns>
        public EightDirection ToEightDirVector2()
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
    }

    extension(EightDirection dir)
    {

        /// <summary>
        /// 从8个方向中获取向量信息
        /// </summary>
        /// <param name="dir">方向</param>
        /// <returns>对应的向量</returns>
        /// <exception cref="NotImplementedException"></exception>
        public Vector2 ToVector2()
        {
            return dir switch
            {
                EightDirection.Up => Vector2.Up,
                EightDirection.Right => Vector2.Right,
                EightDirection.Down => Vector2.Down,
                EightDirection.Left => Vector2.Left,
                EightDirection.LeftUp => new Vector2(-1f, -1f),
                EightDirection.RightUp => new Vector2(1f, -1f),
                EightDirection.RightDown => new Vector2(1f, 1f),
                EightDirection.LeftDown => new Vector2(-1f, 1f),
                _ => throw new NotImplementedException(),
            };
        }

    }

}
