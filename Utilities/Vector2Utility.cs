
using Godot;

namespace Utilities;

/// <summary>
/// Vector2工具类
/// </summary>
public static class Vector2Utility
{

    /// <summary>
    /// 转移成四向Vector2
    /// </summary>
    /// <param name="vector"></param>
    /// <returns>对应四向的Vector2</returns>
    public static Vector2 To4DirectionVector2(this Vector2 vector)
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